using System.Linq;
using HarmonyLib;
using HutongGames.PlayMaker;

namespace Spool
{
    /// <summary>
    /// Longer Flea Brew and Flintslate (ports of Longer Flea Brew and FlintSlatePlus): the timers are set to the
    /// configured duration when the effect starts, and the repeating flash can be cancelled.
    /// </summary>
    [HarmonyPatch]
    internal static class ToolBuffs
    {
        [HarmonyPostfix]
        [HarmonyPatch(typeof(HeroController), nameof(HeroController.ActivateQuickening))]
        private static void ActivateQuickeningPostfix(HeroController __instance)
        {
            if (Settings.FleaBrewLonger.Value)
                __instance.quickeningTimeLeft = Settings.FleaBrewSeconds.Value;
            if (Settings.FleaBrewNoFlash.Value && __instance.spriteFlash)
                __instance.spriteFlash.CancelRepeatingFlash(__instance.quickeningFlash);
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(HeroNailImbuement), nameof(HeroNailImbuement.SetElement))]
        private static void SetElementPostfix(HeroNailImbuement __instance, NailElements element, bool setPrimary)
        {
            // 1.1: SetElement also re-applies the Salt tool's element (setPrimary false) and mixes it with Flintslate
            // into FireSalt/PoisonSalt. Only a Flintslate use sets a primary Fire/Poison element.
            if (!setPrimary || (element != NailElements.Fire && element != NailElements.Poison))
                return;
            if (Settings.FlintslateLonger.Value)
                __instance.imbuementTimeLeft = Settings.FlintslateSeconds.Value;
            if (Settings.FlintslateNoFlash.Value && __instance.spriteFlash)
                __instance.spriteFlash.CancelRepeatingFlash(__instance.flashingHandle);
        }

        /// <summary>Throw while sprinting (port of SprintAndThrow): the Sprint FSM's "Can Throw Tool" flag.</summary>
        [HarmonyPostfix]
        [HarmonyPatch(typeof(PlayMakerFSM), "Start")]
        private static void FsmStartPostfix(PlayMakerFSM __instance)
        {
            if (__instance.FsmName == "Sprint" && __instance.name == "Hero_Hornet(Clone)")
                ApplySprintThrow(__instance);
        }

        private static PlayMakerFSM sprint;
        private static bool? originalThrow;

        private static void ApplySprintThrow(PlayMakerFSM fsm)
        {
            FsmBool flag = fsm.FsmVariables.BoolVariables.FirstOrDefault(v => v.Name == "Can Throw Tool");
            if (flag == null)
                return;
            if (sprint != fsm)
            {
                sprint = fsm;
                originalThrow = flag.Value;
            }
            flag.Value = Settings.ThrowWhileSprinting.Value || originalThrow == true;
        }

        public static void Refresh()
        {
            if (sprint)
                ApplySprintThrow(sprint);
        }
    }
}
