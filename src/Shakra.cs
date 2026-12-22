using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace Spool
{
    /// <summary>
    /// Shakra always onsite (port): Shakra normally leaves a spot once you have seen her elsewhere. Her "left" and
    /// "seen" flags are cleared whenever time passes or a scene is entered, and her objects are not hidden by them.
    /// </summary>
    [HarmonyPatch]
    internal static class Shakra
    {
        private static List<FieldInfo> flags;

        private static void Reset()
        {
            PlayerData pd = PlayerData.instance;
            if (!Settings.ShakraAlwaysOnsite.Value || pd == null)
                return;
            if (flags == null)
            {
                flags = new List<FieldInfo>();
                foreach (FieldInfo field in typeof(PlayerData).GetFields(BindingFlags.Instance | BindingFlags.Public))
                    if (field.FieldType == typeof(bool) && (field.Name.StartsWith("MapperLeft") || field.Name.StartsWith("SeenMapper")))
                        flags.Add(field);
            }
            pd.mapperAway = false;
            foreach (FieldInfo field in flags)
                field.SetValue(pd, false);
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(GameManager), nameof(GameManager.TimePasses))]
        private static void TimePassesPostfix() => Reset();

        [HarmonyPostfix]
        [HarmonyPatch(typeof(GameManager), nameof(GameManager.MapperLeavePreviousLocations))]
        private static void MapperLeavePostfix() => Reset();

        [HarmonyPostfix]
        [HarmonyPatch(typeof(HutongGames.PlayMaker.Actions.SceneTravelerTempEval), nameof(HutongGames.PlayMaker.Actions.SceneTravelerTempEval.OnEnter))]
        private static void SceneTravelerPostfix() => Reset();

        [HarmonyPostfix]
        [HarmonyPatch(typeof(PlayerData), nameof(PlayerData.MapperLeaveAll))]
        private static void MapperLeaveAllPostfix() => Reset();

        [HarmonyPostfix]
        [HarmonyPatch(typeof(GameManager), nameof(GameManager.FinishedEnteringScene))]
        private static void FinishedEnteringScenePostfix() => Reset();

        [HarmonyPrefix]
        [HarmonyPatch(typeof(DeactivateIfPlayerdataTrue), nameof(DeactivateIfPlayerdataTrue.ForceEvaluate))]
        private static bool ForceEvaluatePrefix(DeactivateIfPlayerdataTrue __instance)
        {
            if (!Settings.ShakraAlwaysOnsite.Value || string.IsNullOrEmpty(__instance.boolName) || !__instance.boolName.StartsWith("MapperLeft"))
                return true;
            GameObject target = __instance.objectToDeactivate ? __instance.objectToDeactivate : __instance.gameObject;
            if (target && !target.activeSelf)
                target.SetActive(true);
            return false;
        }
    }

    /// <summary>No random world rumbles (port of ShutUpGMS): the rumble is skipped and retried in 9 seconds.</summary>
    [HarmonyPatch]
    internal static class WorldRumble
    {
        [HarmonyPrefix]
        [HarmonyPatch(typeof(WorldRumbleManager), nameof(WorldRumbleManager.DoNewRumble))]
        private static bool DoNewRumblePrefix(ref float __result)
        {
            if (!Settings.NoWorldRumble.Value)
                return true;
            __result = 9f;
            return false;
        }
    }
}
