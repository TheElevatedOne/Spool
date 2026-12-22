using System;
using System.Collections.Generic;
using GlobalSettings;
using HarmonyLib;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using UnityEngine;
using TeamCherry.SharedUtils;
using UnityEngine.Events;

namespace Spool
{
    /// <summary>
    /// Wanderer critical hits for every crest (port of All Crests Will Crit): the "lucky" check drops the Wanderer
    /// Crest requirement and the crit chance gets a bonus.
    /// </summary>
    [HarmonyPatch]
    internal static class CritAllCrests
    {
        [HarmonyPostfix]
        [HarmonyPatch(typeof(HeroController), nameof(HeroController.IsWandererLucky), MethodType.Getter)]
        private static void IsWandererLuckyPostfix(HeroController __instance, ref bool __result)
        {
            if (!Settings.CritAllCrests.Value || __instance.playerData == null)
                return;
            __result = !__instance.cState.isMaggoted && __instance.playerData.silk >= 9;
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(Gameplay), nameof(Gameplay.WandererCritChance), MethodType.Getter)]
        private static void CritChancePostfix(ref float __result)
        {
            if (Settings.CritAllCrests.Value && Settings.CritChanceBonus.Value > 0f)
                __result = Mathf.Clamp01(__result + Settings.CritChanceBonus.Value);
        }
    }

    /// <summary>
    /// Shaman Crest dive bind (port of Shaman Dive Bind): the falling bind has no height limit, falls twice as fast
    /// with the Injector Band, and hits enemies on the way down and with a shockwave on landing.
    /// </summary>
    [HarmonyPatch]
    internal static class ShamanDive
    {
        private static ToolItem injectorBand;
        private static GameObject dive;
        private static GameObject shockwave;
        private static GameObject burstFx;
        private static GameObject bonkFx;
        private static SpriteRenderer burstSprite;
        private static tk2dSprite bonkSprite;
        private static ParticleSystem zapParticles;
        private static FadeOut zapFade;
        private static ToolItemSkill diveTool;
        private static readonly HashSet<PlayMakerFSM> unlimited = new HashSet<PlayMakerFSM>();

        [HarmonyPostfix]
        [HarmonyPatch(typeof(HeroController), nameof(HeroController.GetMaxFallVelocity))]
        private static void MaxFallPostfix(HeroController __instance, ref float __result)
        {
            if (!Settings.ShamanDiveBind.Value || !injectorBand || !injectorBand.IsEquipped || __instance.spellControl == null)
                return;
            if (__instance.spellControl.ActiveStateName == "Shaman Fall")
                __result *= 2f;
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(PlayMakerFSM), "Start")]
        private static void FsmStartPostfix(PlayMakerFSM __instance)
        {
            if (__instance.FsmName == "Bind")
                ApplyHeightLimit(__instance);
        }

        /// <summary>The Shaman Fall state ends the fall after a set distance; copying lessThanBool over greaterThanBool removes that.</summary>
        public static void ApplyHeightLimit(PlayMakerFSM fsm)
        {
            var test = Fsm.Action<FloatTestToBool>(fsm, "Shaman Fall", 8);
            if (test == null)
                return;
            if (Settings.ShamanDiveBind.Value && !unlimited.Contains(fsm))
            {
                originalTargets[fsm] = test.greaterThanBool;
                test.greaterThanBool = test.lessThanBool;
                unlimited.Add(fsm);
            }
            else if (!Settings.ShamanDiveBind.Value && unlimited.Contains(fsm) && originalTargets.TryGetValue(fsm, out var original))
            {
                test.greaterThanBool = original;
                unlimited.Remove(fsm);
            }
        }

        private static readonly Dictionary<PlayMakerFSM, FsmBool> originalTargets = new Dictionary<PlayMakerFSM, FsmBool>();

        public static void Refresh()
        {
            unlimited.RemoveWhere(f => !f);
            foreach (var fsm in new List<PlayMakerFSM>(originalTargets.Keys))
                if (fsm)
                    ApplyHeightLimit(fsm);
            HeroController hero = HeroController.instance;
            if (hero)
                ApplyHeightLimit(Fsm.Find(hero.gameObject, "Bind"));
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(FsmState), nameof(FsmState.OnEnter))]
        private static void StateEnterPostfix(FsmState __instance)
        {
            if (!Settings.ShamanDiveBind.Value || !dive || __instance.Fsm == null || __instance.Fsm.Name != "Bind" || __instance.Name != "Shaman Impact")
                return;
            dive.SetActive(true);
            bool zap = Gameplay.ZapImbuementTool.IsEquipped;
            Color colour = zap ? Gameplay.ZapDamageTintColour : Color.white;
            if (burstSprite)
                burstSprite.color = colour;
            if (bonkSprite)
                bonkSprite.color = colour;
            if (bonkFx)
                bonkFx.SetActive(true);
            if (burstFx)
                burstFx.SetActive(true);
            if (zap && zapParticles)
            {
                var emission = zapParticles.emission;
                emission.enabled = true;
                if (zapFade)
                    zapFade.gameObject.SetActive(true);
            }
            HeroController.instance.parryInvulnTimer = 0.4f;
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(FsmState), nameof(FsmState.OnExit))]
        private static void StateExitPrefix(FsmState __instance)
        {
            if (!dive || !dive.activeSelf || __instance.Fsm == null || __instance.Fsm.Name != "Bind" || __instance.Name != "Bind Ground")
                return;
            dive.SetActive(false);
            shockwave.SetActive(true);
            if (zapParticles)
            {
                var emission = zapParticles.emission;
                emission.enabled = false;
            }
            if (zapFade)
                zapFade.StartFadeout();
        }

        private static TeamCherry.Localization.LocalisedString? spellDesc, spellPrompt;

        /// <summary>The Shaman Crest's description mentions the dive while the feature is on.</summary>
        public static void ApplyDescription()
        {
            var crest = Gameplay.SpellCrest;
            if (!crest)
                return;
            spellDesc ??= crest.description;
            spellPrompt ??= crest.getPromptDesc;
            var text = new TeamCherry.Localization.LocalisedString(SpoolPlugin.LanguageSheet, "CREST_SPELL_DESC");
            bool on = Settings.ShamanDiveBind.Value && text.Exists;
            crest.description = on ? text : spellDesc.Value;
            crest.getPromptDesc = on ? text : spellPrompt.Value;
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(ToolItemManager), nameof(ToolItemManager.Awake))]
        private static void ToolManagerAwakePostfix() => ApplyDescription();

        [HarmonyPostfix]
        [HarmonyPatch(typeof(HeroController), nameof(HeroController.Start))]
        private static void HeroStartPostfix(HeroController __instance)
        {
            injectorBand = ToolItemManager.GetToolByName(Tools.InjectorBandName);
            try
            {
                Setup(__instance);
            }
            catch (Exception e)
            {
                SpoolPlugin.Log.LogWarning($"Shaman dive bind setup failed: {e.Message}");
                dive = null;
            }
        }

        private static Transform FindPath(Transform root, string path)
        {
            Transform current = root;
            foreach (string part in path.Split('/'))
            {
                Transform next = null;
                foreach (Transform child in current)
                    if (child.name == part)
                    {
                        next = child;
                        break;
                    }
                if (!next)
                    return null;
                current = next;
            }
            return current;
        }

        private static GameObject Copy(Transform root, string path, bool active)
        {
            Transform source = FindPath(root, path);
            if (!source)
                throw new InvalidOperationException("missing " + path);
            GameObject copy = UnityEngine.Object.Instantiate(source.gameObject);
            copy.SetActive(active);
            copy.transform.parent = source.parent;
            copy.transform.position = source.position;
            copy.transform.rotation = source.rotation;
            copy.transform.localScale = source.localScale;
            return copy;
        }

        private static void Setup(HeroController hc)
        {
            Transform root = hc.transform;
            diveTool = ScriptableObject.CreateInstance<ToolItemSkill>();
            diveTool.type = ToolItemType.Skill;
            diveTool.zapDamageTicks = 1;
            diveTool.name = "Shaman Dive";

            var container = new GameObject("Spool Shaman Dive");
            container.transform.parent = FindPath(root, "Attacks");
            container.transform.localPosition = new Vector3(0f, -0.885f, 0f);
            container.layer = 17;

            burstFx = Copy(root, "Special Attacks/Silk Charge DashBurst", false);
            burstFx.name = "Dive Burst FX";
            burstFx.transform.localEulerAngles = new Vector3(0f, 0f, 90f);
            burstFx.transform.localPosition = new Vector3(-0.17f, 5f, 0f);
            burstFx.transform.GetChild(1).localPosition = new Vector3(0f, 0f, 0.003f);
            burstFx.transform.GetChild(0).localPosition = new Vector3(-3f, 0f, 0f);
            burstFx.transform.parent = container.transform;

            GameObject bonk = Copy(root, "Special Attacks/Silk Charge WallBonk", true);
            bonk.name = "Dive Bonk FX";
            bonk.transform.localEulerAngles = new Vector3(0f, 0f, 90f);
            bonk.transform.localPosition = new Vector3(0.125f, -0.7f, -0.008f);
            bonk.transform.localScale = Vector3.one;
            bonk.transform.parent = container.transform;
            bonkFx = bonk.transform.GetChild(0).gameObject;
            bonkFx.SetActive(false);

            dive = new GameObject("Dive");
            dive.transform.parent = container.transform;
            dive.transform.localPosition = Vector3.zero;
            dive.layer = 17;
            dive.SetActive(false);
            Collider(dive.AddComponent<PolygonCollider2D>(), 1f);
            Damager(dive.AddComponent<DamageEnemies>(), 0.75f);

            shockwave = new GameObject("Shockwave");
            shockwave.transform.parent = container.transform;
            shockwave.transform.localPosition = Vector3.zero;
            shockwave.layer = 17;
            shockwave.SetActive(false);
            Collider(shockwave.AddComponent<PolygonCollider2D>(), 1.5f);
            Damager(shockwave.AddComponent<DamageEnemies>(), 2.5f);
            var shockOff = shockwave.AddComponent<DisableAfterTime>();
            shockOff.waitTime = 0.2f;
            shockOff.isRealtime = false;

            GameObject bloom = Copy(root, "Special Attacks/Silk Charge Damager/Shaman Rune/Shaman Rune Camera Bloom", false);
            bloom.name = "Bloom Effect";
            bloom.transform.parent = container.transform;
            bloom.transform.localPosition = new Vector3(1f, 0f, -0.0017f);
            var bloomOff = bloom.AddComponent<DisableAfterTime>();
            bloomOff.waitTime = 1.25f;
            bloomOff.isRealtime = false;

            Rune(dive.AddComponent<HeroShamanRuneEffect>(), dive.GetComponent<DamageEnemies>(), bloom, bloom.GetComponent<SpriteRenderer>());
            Rune(shockwave.AddComponent<HeroShamanRuneEffect>(), shockwave.GetComponent<DamageEnemies>(), null, null);

            Transform burstChild = FindPath(burstFx.transform, "sprint_fall_dash_effect0002");
            burstSprite = burstChild ? burstChild.GetComponent<SpriteRenderer>() : null;
            bonkSprite = bonkFx.GetComponent<tk2dSprite>();

            GameObject zap = Copy(root, "Effects/Silk Charge Particles Zap", true);
            zap.name = "Zap Particles";
            zap.transform.parent = container.transform;
            zap.transform.localPosition = new Vector3(0f, -0.57f, 0.056f);
            zapParticles = zap.GetComponent<ParticleSystem>();
            var emission = zapParticles.emission;
            emission.enabled = false;
            emission.rateOverDistance = 0f;
            emission.rateOverTime = 100f;
            var main = zapParticles.main;
            main.playOnAwake = true;
            main.gravityModifier = 0f;
            var shape = zapParticles.shape;
            shape.angle = 0f;
            shape.arc = 180f;
            shape.radius = 2.6f;
            shape.shapeType = ParticleSystemShapeType.Circle;

            GameObject loop = Copy(root, "Special Attacks/Sphere Ball/Ball/thread_sphere_effect_zap/Zap Loop", false);
            loop.name = "Zap Loop";
            loop.transform.parent = container.transform;
            loop.transform.localPosition = Vector3.zero;
            loop.GetComponent<AudioSource>().pitch = 1.2f;
            zapFade = loop.AddComponent<FadeOut>();
            zapFade.speed = 3f;

            container.SetActive(true);
        }

        private static void Rune(HeroShamanRuneEffect rune, DamageEnemies damager, GameObject runeObject, SpriteRenderer sprite)
        {
            rune.damager = damager;
            rune.rune = runeObject;
            rune.zapTintSprites = new List<SpriteRenderer>();
            rune.zapTintParticles = new List<ParticleSystem>();
            if (sprite)
                rune.zapTintSprites.Add(sprite);
        }

        private static void Damager(DamageEnemies dmg, float mult)
        {
            dmg.attackType = (AttackTypes)16;
            dmg.useNailDamage = true;
            dmg.nailDamageMultiplier = mult;
            dmg.damageMultiplier = 1f;
            dmg.representingTool = diveTool;
            dmg.slashEffectOverrides = Array.Empty<GameObject>();
            dmg.damageFSMEvent = string.Empty;
            dmg.deathEvent = string.Empty;
            dmg.targetRecordedFSMEvent = string.Empty;
            dmg.contactFSMEvent = string.Empty;
            dmg.dealtDamageFSMEvent = string.Empty;
            dmg.silkGeneration = (HitSilkGeneration)2;
            dmg.specialType = (SpecialTypes)192;
            dmg.corpseDirection = new OverrideFloat();
            dmg.corpseMagnitudeMult = new OverrideFloat();
            dmg.currencyMagnitudeMult = new OverrideFloat();
            dmg.sourceIsHero = false;
            dmg.damageDealt = 15;
            dmg.damageMultPerHit = Array.Empty<float>();
            dmg.ignoreInvuln = false;
            dmg.magnitudeMult = 1.25f;
            dmg.DealtDamage = new UnityEvent();
            dmg.Tinked = new UnityEvent();
            dmg.allowedTinkFlags = (ITinkResponder.TinkFlags)2;
            dmg.doesNotTink = true;
            dmg.directionSourceOverride = (DamageEnemies.DirectionSourceOverrides)1;
            dmg.useHeroDamageAffectors = true;
            dmg.hitOnceUntilEnd = true;
        }

        private static void Collider(PolygonCollider2D col, float mult)
        {
            col.isTrigger = true;
            col.points = new[]
            {
                new Vector2(0f, 3.85f) * mult,
                new Vector2(-1.75f, 3.25f) * mult,
                new Vector2(-2.5f, 2.25f) * mult,
                new Vector2(-3f, -1f) * mult,
                new Vector2(-2.5f, -1.5f) * mult,
                new Vector2(2.5f, -1.5f) * mult,
                new Vector2(3f, -1f) * mult,
                new Vector2(2.5f, 2.25f) * mult,
                new Vector2(1.75f, 3.25f) * mult,
            };
        }

        /// <summary>Fades the zap loop sound out, then turns it off.</summary>
        private class FadeOut : MonoBehaviour
        {
            public float speed = 1f;
            private AudioSource source;
            private float volume;
            private bool fading;

            private void Awake()
            {
                source = GetComponent<AudioSource>();
                volume = source.volume;
            }

            private void OnEnable()
            {
                if (source)
                    source.volume = volume;
                fading = false;
            }

            private void Update()
            {
                if (!fading)
                    return;
                source.volume -= Time.deltaTime * speed;
                if (source.volume <= 0f)
                {
                    source.volume = 0f;
                    gameObject.SetActive(false);
                }
            }

            public void StartFadeout()
            {
                if (!source)
                    return;
                source.volume = volume;
                fading = true;
            }
        }
    }
}
