using System.Collections.Generic;
using HarmonyLib;

namespace Spool
{
    /// <summary>
    /// All tools unlockable: sidegrades and downgraded tools that the game takes away stay or become available.
    /// Checked whenever a tool is unlocked and when you sit near a bench.
    /// </summary>
    [HarmonyPatch]
    internal static class ToolUnlocks
    {
        private static bool busy;

        [HarmonyPrefix]
        [HarmonyPatch(typeof(HeroController), nameof(HeroController.NearBench))]
        private static void NearBenchPrefix(bool isNearBench)
        {
            if (isNearBench)
                Apply();
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(ToolItem), nameof(ToolItem.Unlock))]
        private static void UnlockPostfix() => Apply();

        private static void Apply()
        {
            if (busy || PlayerData.instance == null)
                return;
            busy = true;
            try
            {
                var tools = new Dictionary<string, ToolItem>();
                foreach (ToolItem tool in ToolItemManager.GetAllTools())
                {
                    if (tool)
                        tools[tool.name] = tool;
                }

                if (Settings.UnlockSilkshots.Value)
                    UnlockAny(tools, "WebShot Forge", "WebShot Architect", "WebShot Weaver");
                if (Settings.UnlockPurseOrSatchel.Value)
                    UnlockAny(tools, "Dead Mans Purse", "Shell Satchel");
                if (Settings.UnlockCurveclaw.Value)
                    UnlockFrom(tools, "Curve Claws Upgraded", "Curve Claws");
                if (Settings.UnlockDruidsEye.Value)
                    UnlockFrom(tools, "Mosscreep Tool 2", "Mosscreep Tool 1");
                if (Settings.UnlockClawMirror.Value)
                    UnlockFrom(tools, "Dazzle Bind Upgraded", "Dazzle Bind");
                if (Settings.UnlockSnareSetter.Value && PlayerData.instance.act3_wokeUp)
                    Relock(tools, "Silk Snare");
                if (Settings.UnlockNeedlePhial.Value && PlayerData.instance.HasLifebloodSyringeGland)
                    Relock(tools, "Extractor");
            }
            finally
            {
                busy = false;
            }
        }

        /// <summary>Owning any one of the tools unlocks all of them.</summary>
        private static void UnlockAny(Dictionary<string, ToolItem> tools, params string[] names)
        {
            foreach (string owned in names)
                UnlockFrom(tools, owned, names);
        }

        /// <summary>Owning <paramref name="owned"/> unlocks <paramref name="targets"/>.</summary>
        private static void UnlockFrom(Dictionary<string, ToolItem> tools, string owned, params string[] targets)
        {
            if (!tools.TryGetValue(owned, out ToolItem source) || !source.IsUnlockedNotHidden)
                return;
            foreach (string name in targets)
            {
                if (name == owned || !tools.TryGetValue(name, out ToolItem target) || target.IsUnlockedNotHidden)
                    continue;
                Unlock(target);
            }
        }

        /// <summary>Gives back a tool the game unlocked once and then hid.</summary>
        private static void Relock(Dictionary<string, ToolItem> tools, string name)
        {
            if (tools.TryGetValue(name, out ToolItem tool) && tool.IsUnlocked && !tool.IsUnlockedNotHidden)
                Unlock(tool);
        }

        private static void Unlock(ToolItem tool)
        {
            SpoolPlugin.Log.LogInfo($"Unlocking tool \"{tool.name}\"");
            tool.SetUnlockedTestsComplete();
            tool.Unlock(null, ToolItem.PopupFlags.ItemGet | ToolItem.PopupFlags.Tutorial);
        }
    }
}
