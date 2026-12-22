using System.Collections.Generic;
using System.IO;
using BepInEx;
using HarmonyLib;

namespace Spool
{
    /// <summary>Hunter's Journal entries complete with one kill (port of Easy Journal).</summary>
    [HarmonyPatch]
    internal static class EasyJournal
    {
        [HarmonyPostfix]
        [HarmonyPatch(typeof(EnemyJournalRecord), nameof(EnemyJournalRecord.KillsRequired), MethodType.Getter)]
        private static void KillsRequiredPostfix(ref int __result)
        {
            if (Settings.JournalOneKill.Value && __result > 1)
                __result = 1;
        }
    }

    /// <summary>
    /// Always-owned Farsight. PlayerData.ConstructedFarsight is a plain saved field, so the save slots where the mod
    /// set it are remembered in a file next to the config; turning the setting off clears it only on those slots.
    /// </summary>
    [HarmonyPatch]
    internal static class Farsight
    {
        private static readonly string FilePath = Path.Combine(Paths.ConfigPath, SpoolPlugin.PluginGUID + ".farsight.txt");
        private static HashSet<string> granted;

        private static HashSet<string> Granted
        {
            get
            {
                if (granted == null)
                {
                    granted = new HashSet<string>();
                    if (File.Exists(FilePath))
                        foreach (string line in File.ReadAllLines(FilePath))
                            if (line.Trim().Length > 0)
                                granted.Add(line.Trim());
                }
                return granted;
            }
        }

        private static void Save()
        {
            try
            {
                File.WriteAllLines(FilePath, Granted);
            }
            catch (IOException e)
            {
                SpoolPlugin.Log.LogWarning($"Could not save {FilePath}: {e.Message}");
            }
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(HeroController), nameof(HeroController.Start))]
        private static void HeroStartPostfix() => Apply();

        public static void Apply()
        {
            GameManager gm = GameManager.instance;
            PlayerData pd = PlayerData.instance;
            if (!gm || pd == null || !HeroController.instance)
                return;
            string slot = gm.profileID.ToString();
            if (Settings.FarsightAlways.Value)
            {
                if (pd.ConstructedFarsight)
                    return;
                pd.ConstructedFarsight = true;
                if (Granted.Add(slot))
                    Save();
            }
            else if (Granted.Contains(slot))
            {
                pd.ConstructedFarsight = false;
                Granted.Remove(slot);
                Save();
            }
        }

        /// <summary>A new game in a slot starts without the mod's Farsight.</summary>
        [HarmonyPrefix]
        [HarmonyPatch(typeof(GameManager), nameof(GameManager.StartNewGame))]
        private static void StartNewGamePrefix(GameManager __instance)
        {
            if (Granted.Remove(__instance.profileID.ToString()))
                Save();
        }
    }
}
