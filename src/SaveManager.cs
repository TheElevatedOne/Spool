using System;
using System.Collections.Generic;
using System.IO;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace Spool
{
    /// <summary>
    /// Save names and moving saves between slots. Names are plain text files in the save folder under "Spool";
    /// the save select screen shows the name above the location. Moving renames the slot's files (save, backups,
    /// restore points, name) to the target slot, swapping with whatever is there.
    /// </summary>
    [HarmonyPatch]
    internal static class SaveManager
    {
        public const int MaxSlot = 40;

        private static string SaveDir => Platform.Current is DesktopPlatform desktop ? desktop.saveDirPath : null;

        private static string NamePath(int slot) => SaveDir == null ? null : Path.Combine(SaveDir, "Spool", $"name{slot}.txt");

        private static string SaveFile(int slot) => slot == 0 ? "user.dat" : $"user{slot}.dat";

        public static bool InMenu => !HeroController.instance;

        public static bool Exists(int slot)
        {
            string dir = SaveDir;
            return dir != null && File.Exists(Path.Combine(dir, SaveFile(slot)));
        }

        public static string GetName(int slot)
        {
            string path = NamePath(slot);
            try
            {
                return path != null && File.Exists(path) ? File.ReadAllText(path).Trim() : string.Empty;
            }
            catch (IOException)
            {
                return string.Empty;
            }
        }

        public static void SetName(int slot, string name)
        {
            string path = NamePath(slot);
            if (path == null)
                return;
            name = (name ?? string.Empty).Trim();
            try
            {
                if (name.Length == 0)
                {
                    if (File.Exists(path))
                        File.Delete(path);
                }
                else
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(path));
                    File.WriteAllText(path, name);
                }
            }
            catch (IOException e)
            {
                SpoolPlugin.Log.LogWarning($"Could not save the name of slot {slot}: {e.Message}");
            }
        }

        /// <summary>All paths that belong to a slot: userN.dat, userN_*.*, Restore_PointsN and the Spool name file.</summary>
        private static List<(string from, string to)> SlotPaths(int from, int to)
        {
            var list = new List<(string, string)>();
            string dir = SaveDir;
            string prefix = $"user{from}";
            foreach (string file in Directory.GetFiles(dir))
            {
                string name = Path.GetFileName(file);
                if (!name.StartsWith(prefix) || (name.Length > prefix.Length && char.IsDigit(name[prefix.Length])))
                    continue;
                list.Add((file, Path.Combine(dir, $"user{to}" + name.Substring(prefix.Length))));
            }
            list.Add((Path.Combine(dir, $"Restore_Points{from}"), Path.Combine(dir, $"Restore_Points{to}")));
            list.Add((NamePath(from), NamePath(to)));
            return list;
        }

        private static void Move(List<(string from, string to)> paths)
        {
            foreach (var (from, to) in paths)
            {
                if (Directory.Exists(from))
                    Directory.Move(from, to);
                else if (File.Exists(from))
                    File.Move(from, to);
            }
        }

        /// <summary>Moves slot a to slot b; if b holds a save, the two swap. Only from the main menu.</summary>
        public static bool Swap(int a, int b)
        {
            if (a == b || a < 1 || b < 1 || SaveDir == null || !InMenu)
                return false;
            try
            {
                const int temp = 99999;
                var aToTemp = SlotPaths(a, temp);
                var bToA = SlotPaths(b, a);
                Move(aToTemp);
                Move(bToA);
                Move(SlotPaths(temp, b));
                SpoolPlugin.Log.LogInfo($"Swapped save slots {a} and {b}");
            }
            catch (Exception e)
            {
                SpoolPlugin.Log.LogError($"Moving save slot {a} to {b} failed: {e}");
                return false;
            }
            ExtraSaves.Reload();
            return true;
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(SaveSlotButton), nameof(SaveSlotButton.PresentSaveSlot))]
        private static void PresentSaveSlotPostfix(SaveSlotButton __instance)
        {
            if (!Settings.SaveFileManager.Value || !__instance.locationText)
                return;
            string name = GetName(__instance.SaveSlotIndex);
            if (name.Length > 0)
                __instance.locationText.text = name + "\n" + __instance.locationText.text;
        }

        /// <summary>Clearing a save also clears its name.</summary>
        [HarmonyPrefix]
        [HarmonyPatch(typeof(SaveSlotButton), nameof(SaveSlotButton.ChangeSaveFileState))]
        private static void ChangeSaveFileStatePrefix(SaveSlotButton __instance, SaveSlotButton.SaveFileStates nextSaveFileState)
        {
            if (nextSaveFileState == SaveSlotButton.SaveFileStates.Empty)
                SetName(__instance.SaveSlotIndex, null);
        }
    }
}
