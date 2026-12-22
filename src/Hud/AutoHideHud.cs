using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Spool.Hud
{
    /// <summary>
    /// Auto-hide HUD. Everything under the game's HudCanvas fades out while exploring and fades back in when:
    /// a threatening enemy is near and on screen, a boss or arena fight runs, Hornet is hit, health / silk / rosaries /
    /// shell shards change, or health or silk is low. The fade multiplies each renderer's own alpha, so the game's
    /// own HUD animations keep working.
    /// </summary>
    internal sealed class AutoHideHud : MonoBehaviour
    {
        private const float ScanInterval = 0.25f;
        private const float MaxDepth = 3f;

        private Transform root;
        private float nextRootSearch;
        private float nextScan;
        private float showUntil;
        private float alpha = 1f;
        private bool enemyNear;
        private HeroController hookedHero;
        private int lastHealth = -1, lastSilk = -1, lastRosaries = -1, lastShards = -1;

        /// <summary>Alpha the game last set, and the alpha we wrote, per component.</summary>
        private readonly Dictionary<Component, (float game, float written)> faded = new Dictionary<Component, (float, float)>();
        private readonly List<Component> parts = new List<Component>();
        private float nextPartsRefresh;

        private void LateUpdate()
        {
            HeroController hero = HeroController.instance;
            bool active = Settings.AutoHideHud.Value && hero && GameCameras.instance;
            if (!active)
            {
                if (alpha < 1f)
                {
                    alpha = 1f;
                    Apply();
                }
                Unhook();
                return;
            }

            GameManager gm = GameManager.instance;
            PlayerData pd = PlayerData.instance;
            if ((gm && gm.isPaused) || (pd != null && pd.isInventoryOpen))
                return;

            Hook(hero);
            FindRoot();
            WatchValues(pd);
            if (Time.time >= nextScan)
            {
                nextScan = Time.time + ScanInterval;
                enemyNear = EnemyNear(hero) || InFight(hero);
            }
            if (enemyNear)
                Reveal();

            bool show = Time.time < showUntil || Low(pd);
            float target = show ? 1f : Settings.AutoHideOpacity.Value;
            float fade = Mathf.Max(0.01f, show ? 0.15f : Settings.AutoHideFadeSeconds.Value);
            alpha = Mathf.MoveTowards(alpha, target, Time.unscaledDeltaTime / fade);
            Apply();
        }

        private void Reveal() => showUntil = Mathf.Max(showUntil, Time.time + Settings.AutoHideLinger.Value);

        private void Hook(HeroController hero)
        {
            if (hookedHero == hero)
                return;
            Unhook();
            hero.OnTakenDamage += Reveal;
            hookedHero = hero;
            lastHealth = lastSilk = lastRosaries = lastShards = -1;
            Reveal();
        }

        private void Unhook()
        {
            if (hookedHero)
                hookedHero.OnTakenDamage -= Reveal;
            hookedHero = null;
        }

        private void FindRoot()
        {
            if (root || Time.unscaledTime < nextRootSearch)
                return;
            nextRootSearch = Time.unscaledTime + 2f;
            var canvas = FindFirstObjectByType<HudCanvas>(FindObjectsInactive.Include);
            root = canvas ? canvas.transform : null;
            faded.Clear();
            nextPartsRefresh = 0f;
        }

        private void WatchValues(PlayerData pd)
        {
            if (pd == null)
                return;
            if (Changed(ref lastHealth, pd.health) | Changed(ref lastSilk, pd.silk) |
                Changed(ref lastRosaries, pd.geo) | Changed(ref lastShards, pd.ShellShards))
                Reveal();
        }

        private static bool Changed(ref int last, int now)
        {
            bool changed = last >= 0 && last != now;
            last = now;
            return changed;
        }

        private static bool Low(PlayerData pd)
        {
            if (pd == null)
                return false;
            int maxHealth = Mathf.Max(1, pd.CurrentMaxHealth);
            int maxSilk = Mathf.Max(1, pd.CurrentSilkMax);
            return pd.health * 100f / maxHealth < Settings.AutoHideHealthPercent.Value ||
                   pd.silk * 100f / maxSilk < Settings.AutoHideSilkPercent.Value;
        }

        /// <summary>A living enemy that can hurt or notice Hornet, on her plane, within range and on screen.</summary>
        private static bool EnemyNear(HeroController hero)
        {
            Vector3 heroPos = hero.transform.position;
            float range = Settings.AutoHideEnemyDistance.Value;
            Camera cam = GameCameras.instance ? GameCameras.instance.mainCamera : null;
            foreach (HealthManager enemy in HealthManager.EnumerateActiveEnemies())
            {
                if (!enemy || enemy.isDead || enemy.hp <= 0)
                    continue;
                Vector3 pos = enemy.transform.position;
                if (Mathf.Abs(pos.z - heroPos.z) > MaxDepth || ((Vector2)(pos - heroPos)).sqrMagnitude > range * range)
                    continue;
                if (!enemy.GetComponentInChildren<DamageHero>() && !enemy.GetComponentInChildren<AlertRange>())
                    continue;
                if (cam)
                {
                    Vector3 view = cam.WorldToViewportPoint(pos);
                    if (view.z <= 0f || view.x < -0.1f || view.x > 1.1f || view.y < -0.1f || view.y > 1.1f)
                        continue;
                }
                return true;
            }
            return false;
        }

        private static bool InFight(HeroController hero)
        {
            if (BossSceneController.IsBossScene)
                return true;
            foreach (BattleScene battle in FindObjectsByType<BattleScene>(FindObjectsSortMode.None))
                if (battle && battle.isActiveAndEnabled && battle.started && !battle.completed)
                    return true;
            return false;
        }

        private void Apply()
        {
            if (!root)
                return;
            if (Time.unscaledTime >= nextPartsRefresh)
            {
                nextPartsRefresh = Time.unscaledTime + 1f;
                parts.Clear();
                parts.AddRange(root.GetComponentsInChildren<SpriteRenderer>(true));
                parts.AddRange(root.GetComponentsInChildren<tk2dBaseSprite>(true));
                parts.AddRange(root.GetComponentsInChildren<Graphic>(true));
            }
            foreach (Component part in parts)
            {
                if (!part)
                    continue;
                float current = GetAlpha(part);
                float game = faded.TryGetValue(part, out var state) && Mathf.Approximately(current, state.written) ? state.game : current;
                if (alpha >= 1f)
                {
                    if (faded.Remove(part))
                        SetAlpha(part, game);
                    continue;
                }
                float written = game * alpha;
                SetAlpha(part, written);
                faded[part] = (game, written);
            }
        }

        private static float GetAlpha(Component c) => c switch
        {
            SpriteRenderer s => s.color.a,
            tk2dBaseSprite t => t.color.a,
            Graphic g => g.color.a,
            _ => 1f,
        };

        private static void SetAlpha(Component c, float a)
        {
            switch (c)
            {
                case SpriteRenderer s:
                {
                    Color col = s.color;
                    col.a = a;
                    s.color = col;
                    break;
                }
                case tk2dBaseSprite t:
                {
                    Color col = t.color;
                    col.a = a;
                    t.color = col;
                    break;
                }
                case Graphic g:
                {
                    Color col = g.color;
                    col.a = a;
                    g.color = col;
                    break;
                }
            }
        }
    }
}
