using System.Collections;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using TeamCherry.Localization;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Spool
{
    /// <summary>
    /// Return to Bench (port): a copy of the pause menu's Continue button that, after unpausing, respawns Hornet at
    /// her bench the way a death does, without the death's rosary loss. Boss fights in the room are aborted.
    /// </summary>
    [HarmonyPatch]
    internal static class ReturnToBench
    {
        private static GameObject button;
        private static MenuButtonList.Entry entry;
        private static bool returning;

        public static void Init() => SceneManager.activeSceneChanged += (_, current) =>
        {
            if (returning && current.name == "Menu_Title")
                returning = false;
        };

        public static void Tick()
        {
            bool want = Settings.ReturnToBench.Value;
            if (want && !button)
                Create();
            else if (!want && button)
                Remove();
        }

        private static void Create()
        {
            MenuScreen pause = UIManager._instance ? UIManager._instance.pauseMenuScreen : null;
            if (!pause)
                return;
            Transform controls = pause.transform.Find("Container/Controls");
            Transform cont = controls ? controls.Find("ContinueButton") : null;
            Transform exit = controls ? controls.Find("ExitButton") : null;
            if (!cont || !exit)
                return;
            button = Object.Instantiate(cont.gameObject, cont.parent);
            button.name = "SpoolReturnToBench";
            button.transform.SetSiblingIndex(exit.GetSiblingIndex());
            exit.SetSiblingIndex(exit.GetSiblingIndex() + 1);
            var list = pause.GetComponent<MenuButtonList>();
            if (list)
            {
                entry = new MenuButtonList.Entry { selectable = button.GetComponent<PauseMenuButton>() };
                var entries = list.entries.ToList();
                entries.Insert(entries.Count - 1, entry);
                list.entries = entries.ToArray();
            }
            var label = button.GetComponentInChildren<AutoLocalizeTextUI>();
            if (label)
                label.Text = new LocalisedString(SpoolPlugin.LanguageSheet, "PAUSE_BENCH");
        }

        private static void Remove()
        {
            if (entry != null && UIManager._instance && UIManager._instance.pauseMenuScreen)
            {
                var list = UIManager._instance.pauseMenuScreen.GetComponent<MenuButtonList>();
                if (list)
                    list.entries = list.entries.Where(e => e != entry).ToArray();
            }
            entry = null;
            Object.Destroy(button);
            button = null;
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(PauseMenuButton), nameof(PauseMenuButton.OnSubmit))]
        private static void OnSubmitPostfix(PauseMenuButton __instance)
        {
            returning = button && __instance.gameObject == button && __instance.interactable && __instance.ih.PauseAllowed &&
                        !UIManager.instance.ignoreUnpause;
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(HeroController), nameof(HeroController.CanTakeDamage))]
        private static void CanTakeDamagePostfix(ref bool __result)
        {
            if (returning)
                __result = false;
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(HeroController), nameof(HeroController.CanTakeDamageIgnoreInvul))]
        private static void CanTakeDamageIgnoreInvulPostfix(ref bool __result)
        {
            if (returning)
                __result = false;
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(GameManager), nameof(GameManager.PauseGameToggleByMenu))]
        private static IEnumerator PauseToggleByMenuPostfix(IEnumerator __result, GameManager __instance)
        {
            HeroController hero = HeroController.instance;
            bool acceptingInput = hero ? hero.acceptingInput : false;
            bool dead = hero ? hero.cState.dead : false;
            while (__result.MoveNext())
            {
                if (returning && hero)
                {
                    hero.acceptingInput = false;
                    hero.cState.dead = true;
                }
                yield return __result.Current;
            }
            if (!returning || !hero)
                yield break;
            if (__instance.IsInSceneTransition || __instance.IsLoadingSceneTransition)
            {
                hero.acceptingInput = acceptingInput;
                hero.cState.dead = dead;
                returning = false;
                yield break;
            }
            HeroBox.Inactive = true;
            hero.heroBox.HeroBoxOff();
            hero.Body.bodyType = RigidbodyType2D.Kinematic;
            hero.gameObject.layer = 2;
            AbortBossBattle();
            StopMusic(__instance);
            __instance.needFirstFadeIn = true;
            hero.playerData.disablePause = true;
            __instance.StartCoroutine(__instance.PlayerDead(0f));
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(HeroController), nameof(HeroController.FinishedEnteringScene))]
        private static void FinishedEnteringScenePostfix(HeroController __instance)
        {
            if (!returning)
                return;
            returning = false;
            PlayerData pd = __instance.playerData;
            if (!pd.HasBoundCrestUpgrader)
            {
                pd.silk = 0;
                pd.silkParts = 0;
            }
            __instance.MaxRegenSilkInstant();
            var spool = GameCameras.instance ? GameCameras.instance.silkSpool : null;
            if (spool)
                spool.RefreshSilk();
            Scene active = SceneManager.GetActiveScene();
            foreach (var fsm in Object.FindObjectsByType<PlayMakerFSM>(FindObjectsSortMode.None))
            {
                if (!fsm || fsm.gameObject.scene != active)
                    continue;
                var flag = fsm.FsmVariables.FindFsmBool("Hornet Is Dead");
                if (flag != null)
                    flag.Value = false;
            }
            __instance.proxyFSM.SendEvent("HeroCtrl-EnteringScene");
        }

        private static bool InBossBattle()
        {
            if (BossSceneController.IsBossScene || Object.FindObjectsByType<BattleScene>(FindObjectsSortMode.None).Length > 0)
                return true;
            if (Object.FindObjectsByType<PlayMakerFSM>(FindObjectsSortMode.None).Any(f => f && f.FsmName == "BG Control"))
                return true;
            return Object.FindObjectsByType<EventRegister>(FindObjectsSortMode.None).Any(e => e && e.SubscribedEvent == "HORNET DEATH");
        }

        private static void AbortBossBattle()
        {
            if (!InBossBattle())
                return;
            EventRegister.SendEvent(EventRegisterEvents.HeroDeath);
            EventRegister.SendEvent("HORNET DEATH");
            EventRegister.SendEvent(EventRegisterEvents.FsmCancel);
            foreach (var fsm in Object.FindObjectsByType<PlayMakerFSM>(FindObjectsSortMode.None))
                if (fsm && fsm.FsmName == "BG Control")
                    fsm.SendEvent("BG QUICK OPEN");
        }

        private static void StopMusic(GameManager gm)
        {
            gm.AudioManager.StopAndClearMusic();
            gm.AudioManager.StopAndClearAtmos();
            Transform music = gm.AudioManager.transform.Find("Music");
            if (!music)
                return;
            StopFsm(music.Find("RestArea"), "REST AREA MUSIC STOP FAST");
            StopFsm(music.Find("FleaCaravan"), "FLEA MUSIC STOP FAST");
        }

        private static void StopFsm(Transform t, string evt)
        {
            var fsm = t ? t.GetComponent<PlayMakerFSM>() : null;
            if (!fsm)
                return;
            fsm.SendEvent(evt);
        }
    }

    /// <summary>
    /// Extra save pages (port of ExtraSaves): the four save slots show page N, i.e. slots 4N-3 to 4N. [ and ] change
    /// the page on the save select screen.
    /// </summary>
    [HarmonyPatch]
    internal static class ExtraSaves
    {
        private const int MaxPage = 99;
        private static int page = 1;
        private static float cooldown;

        private static int Page => Settings.ExtraSavePages.Value ? page : 1;

        public static void Tick()
        {
            if (cooldown > 0f)
            {
                cooldown -= Time.unscaledDeltaTime;
                return;
            }
            if (!Settings.ExtraSavePages.Value)
            {
                if (page != 1)
                {
                    page = 1;
                    Reload();
                }
                return;
            }
            UIManager ui = UIManager._instance;
            if (!ui || !ui.saveProfileScreen || !ui.saveProfileScreen.isActiveAndEnabled)
                return;
            if (Input.GetKeyDown(KeyCode.LeftBracket) && page > 1)
            {
                page--;
                Reload();
            }
            else if (Input.GetKeyDown(KeyCode.RightBracket) && page < MaxPage)
            {
                page++;
                Reload();
            }
        }

        internal static void Reload()
        {
            cooldown = 0.25f;
            UIManager ui = UIManager._instance;
            if (!ui || !ui.saveProfileScreen)
                return;
            foreach (var slot in new[] { ui.slotOne, ui.slotTwo, ui.slotThree, ui.slotFour })
                if (slot)
                    slot.ResetButton(GameManager.instance, true, true);
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(Platform), nameof(Platform.IsSaveSlotIndexValid))]
        private static bool IsSaveSlotIndexValidPrefix(int slotIndex, ref bool __result)
        {
            if (!Settings.ExtraSavePages.Value)
                return true;
            __result = slotIndex >= 0;
            return false;
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(SaveSlotButton), nameof(SaveSlotButton.SaveSlotIndex), MethodType.Getter)]
        private static void SaveSlotIndexPostfix(SaveSlotButton __instance, ref int __result)
        {
            int p = Page;
            if (p <= 1 && !Settings.ExtraSavePages.Value)
                return;
            __result += 4 * (p - 1);
            if (!__instance.slotNumberText)
                return;
            var text = __instance.slotNumberText.GetComponent<Text>();
            var rect = __instance.slotNumberText.GetComponent<RectTransform>();
            if (rect)
                rect.sizeDelta = new Vector2(120f, 154f);
            if (text)
                text.text = $"{__result}.";
        }
    }
}
