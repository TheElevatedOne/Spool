using HarmonyLib;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using UnityEngine;

namespace Spool
{
    /// <summary>
    /// Free movement: Silkspeed Anklets and Clawline cost no silk. Both drain one silk at a time; the drain is
    /// skipped while the anklets' sprint is active, or right after the Clawline was fired.
    /// </summary>
    [HarmonyPatch]
    internal static class FreeMovement
    {
        private const float ClawlineWindow = 0.5f;
        private static float clawlineFiredAt = float.NegativeInfinity;

        [HarmonyPrefix]
        [HarmonyPatch(typeof(HeroControllerConfig), nameof(HeroControllerConfig.CanHarpoonDash), MethodType.Getter)]
        private static void CanHarpoonDashPrefix() => clawlineFiredAt = Time.time;

        [HarmonyPrefix]
        [HarmonyPatch(typeof(PlayerData), nameof(PlayerData.TakeSilk))]
        private static bool TakeSilkPrefix(int amount)
        {
            if (amount != 1)
                return true;
            HeroController hero = HeroController.instance;
            if (!hero)
                return true;
            if (Settings.AnkletsNoSilk.Value && hero.IsSprintMasterActive)
                return false;
            if (Settings.ClawlineNoSilk.Value && Time.time - clawlineFiredAt <= ClawlineWindow)
            {
                clawlineFiredAt = float.NegativeInfinity;
                return false;
            }
            return true;
        }

        /// <summary>Silk-taking FSM actions inside the sprint and Clawline FSMs.</summary>
        private static bool IsFreeMove(FsmStateAction action)
        {
            HeroController hero = HeroController.instance;
            if (!hero || action.Fsm == null)
                return false;
            if (Settings.AnkletsNoSilk.Value && hero.sprintFSM && action.Fsm == hero.sprintFSM.Fsm && hero.IsSprintMasterActive)
                return true;
            return Settings.ClawlineNoSilk.Value && hero.harpoonDashFSM && action.Fsm == hero.harpoonDashFSM.Fsm;
        }

        private static bool Skip(FsmStateAction action)
        {
            if (!IsFreeMove(action))
                return true;
            action.Finish();
            return false;
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(TakeSilk), nameof(TakeSilk.OnEnter))]
        private static bool TakeSilkActionPrefix(TakeSilk __instance) => Skip(__instance);

        [HarmonyPrefix]
        [HarmonyPatch(typeof(TakeSilkV2), nameof(TakeSilkV2.OnEnter))]
        private static bool TakeSilkV2ActionPrefix(TakeSilkV2 __instance) => Skip(__instance);
    }

    /// <summary>Silk per hit, extra Silk Hearts, silk from needle parries and Cross Stitch.</summary>
    [HarmonyPatch]
    internal static class SilkGain
    {
        private static bool inHitGain;

        [HarmonyPrefix]
        [HarmonyPatch(typeof(HeroController), nameof(HeroController.SilkGain), new System.Type[0])]
        private static void SilkGainPrefix() => inHitGain = true;

        [HarmonyPostfix]
        [HarmonyPatch(typeof(HeroController), nameof(HeroController.SilkGain), new System.Type[0])]
        private static void SilkGainPostfix() => inHitGain = false;

        [HarmonyPrefix]
        [HarmonyPatch(typeof(HeroController), nameof(HeroController.SilkGain), typeof(HitInstance))]
        private static void SilkGainHitPrefix() => inHitGain = true;

        [HarmonyPostfix]
        [HarmonyPatch(typeof(HeroController), nameof(HeroController.SilkGain), typeof(HitInstance))]
        private static void SilkGainHitPostfix() => inHitGain = false;

        [HarmonyPrefix]
        [HarmonyPatch(typeof(HeroController), nameof(HeroController.AddSilk), typeof(int), typeof(bool))]
        private static void AddSilkPrefix(ref int amount)
        {
            if (inHitGain && amount > 0)
                amount *= Settings.SilkPerHit.Value;
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(PlayerData), nameof(PlayerData.CurrentSilkRegenMax), MethodType.Getter)]
        private static void CurrentSilkRegenMaxPostfix(ref int __result) => __result += Settings.ExtraSilkHearts.Value;

        [HarmonyPostfix]
        [HarmonyPatch(typeof(HeroController), nameof(HeroController.NailParryRecover))]
        private static void NailParryRecoverPostfix(HeroController __instance)
        {
            int amount = Settings.NeedleParrySilk.Value;
            if (amount > 0)
                __instance.AddSilk(amount, false);
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(CallMethodProper), nameof(CallMethodProper.OnEnter))]
        private static void CallMethodProperPrefix(CallMethodProper __instance)
        {
            if (__instance.methodName != null && __instance.methodName.Value == "CrossStitchInvuln")
                CrossStitch.Caught();
        }
    }

    /// <summary>
    /// Cross Stitch refund. The parry starts with the FSM event PARRY; a catch calls CrossStitchInvuln.
    /// OnSuccess refunds on the catch, OnFail refunds when no catch came within the parry window.
    /// </summary>
    [HarmonyPatch]
    internal static class CrossStitch
    {
        private const float Window = 1.4f;
        private static float startedAt = -1f;

        [HarmonyPrefix]
        [HarmonyPatch(typeof(PlayMakerFSM), nameof(PlayMakerFSM.SendEvent), typeof(string))]
        private static void SendEventPrefix(string eventName)
        {
            if (eventName == "PARRY")
                startedAt = Time.time;
        }

        public static void Caught()
        {
            startedAt = -1f;
            if (Settings.CrossStitchMode.Value == CrossStitchRefund.OnSuccess)
                Refund();
        }

        public static void Tick()
        {
            if (startedAt < 0f || Time.time - startedAt < Window)
                return;
            startedAt = -1f;
            if (Settings.CrossStitchMode.Value == CrossStitchRefund.OnFail)
                Refund();
        }

        private static void Refund()
        {
            HeroController hero = HeroController.instance;
            if (hero)
                hero.AddSilk(Settings.CrossStitchSilk.Value, false);
        }
    }
}
