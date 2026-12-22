using System.Linq;
using BepInEx.Configuration;
using GlobalEnums;
using GlobalSettings;
using HarmonyLib;
using UnityEngine;

namespace Spool
{
    /// <summary>Tools by internal name, for the ones Gameplay has no property for.</summary>
    internal static class Tools
    {
        public const string RosaryMagnetName = "Rosary Magnet";
        public const string InjectorBandName = "Quickbind";
        public const string FlintslateName = "Flintstone";
        public const string FleaBrewName = "Flea Brew";

        private static ToolItem rosaryMagnet;

        public static ToolItem RosaryMagnet
        {
            get
            {
                if (!rosaryMagnet)
                    rosaryMagnet = Find(RosaryMagnetName);
                return rosaryMagnet;
            }
        }

        public static ToolItem Find(string name) =>
            ToolItemManager.GetAllTools().FirstOrDefault(t => t && t.name == name);
    }

    /// <summary>
    /// Tools that count as equipped without a crest slot, once owned or (optionally) before. Only the "Active" read source is changed, so the
    /// inventory still shows the real crest layout and the tool can still be put into a slot.
    /// </summary>
    [HarmonyPatch]
    internal static class AutoEquip
    {
        private static bool Wants(ToolItem tool)
        {
            (ConfigEntry<bool> owned, ConfigEntry<bool> unowned) = SettingsFor(tool);
            if (owned == null)
                return false;
            return unowned.Value || (owned.Value && tool.IsUnlocked);
        }

        private static (ConfigEntry<bool>, ConfigEntry<bool>) SettingsFor(ToolItem tool)
        {
            if (tool == Gameplay.CompassTool) return (Settings.CompassAutoEquip, Settings.CompassWithoutOwning);
            if (tool == Gameplay.LongNeedleTool) return (Settings.LongclawAutoEquip, Settings.LongclawWithoutOwning);
            if (tool == Gameplay.SprintmasterTool) return (Settings.AnkletsAutoEquip, Settings.AnkletsWithoutOwning);
            if (tool == Gameplay.ScuttleCharmTool) return (Settings.ScuttlebraceAutoEquip, Settings.ScuttlebraceWithoutOwning);
            if (tool.name == Tools.RosaryMagnetName) return (Settings.BroochAutoEquip, Settings.BroochWithoutOwning);
            if (tool.name == Tools.InjectorBandName) return (Settings.InjectorBandAutoEquip, Settings.InjectorBandWithoutOwning);
            if (tool == Gameplay.MaggotCharm) return (Settings.WreathAutoEquip, Settings.WreathWithoutOwning);
            return (null, null);
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(ToolItemManager), nameof(ToolItemManager.IsToolEquipped),
            typeof(ToolItem), typeof(ToolEquippedReadSource))]
        private static void IsToolEquippedPostfix(ToolItem tool, ToolEquippedReadSource readSource, ref bool __result)
        {
            if (__result || readSource != ToolEquippedReadSource.Active || !tool)
                return;
            if (ToolItemManager.IsCursed || ToolItemManager.ActiveState != ToolsActiveStates.Active)
                return;
            if (CollectableItemManager.IsInHiddenMode())
                return;
            if (Wants(tool))
                __result = true;
        }

        /// <summary>A newly bought tool must invalidate cached ToolStatus values.</summary>
        [HarmonyPostfix]
        [HarmonyPatch(typeof(ToolItem), nameof(ToolItem.Unlock))]
        private static void UnlockPostfix() => Refresh();

        public static void Refresh()
        {
            ToolItemManager.IncrementVersion();
        }
    }

    /// <summary>Compass, Magnetite Brooch and Scuttlebrace cost nothing in shops.</summary>
    [HarmonyPatch]
    internal static class FreeShop
    {
        private static bool IsFree(ToolItem tool)
        {
            if (tool == Gameplay.CompassTool) return Settings.CompassFree.Value;
            if (tool == Gameplay.ScuttleCharmTool) return Settings.ScuttlebraceFree.Value;
            if (tool.name == Tools.RosaryMagnetName) return Settings.BroochFree.Value;
            return false;
        }

        [HarmonyPostfix]
        [HarmonyPriority(Priority.Low)]
        [HarmonyPatch(typeof(ShopItem), nameof(ShopItem.Cost), MethodType.Getter)]
        private static void CostPostfix(ShopItem __instance, ref int __result)
        {
            if (__instance.Item is ToolItem tool && tool && IsFree(tool))
                __result = 0;
        }
    }

    /// <summary>Longclaw range: scales the game's own Longclaw multiplier.</summary>
    [HarmonyPatch]
    internal static class Longclaw
    {
        private const float VanillaRange = 1.25f;
        private static Vector2? vanillaMultiplier;

        public static void ApplyRange()
        {
            Gameplay gameplay = Gameplay.Get();
            if (!gameplay)
                return;
            vanillaMultiplier ??= gameplay.longNeedleMultiplier;
            gameplay.longNeedleMultiplier = vanillaMultiplier.Value * (Settings.LongclawRange.Value / VanillaRange);
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(HeroController), nameof(HeroController.Start))]
        private static void HeroStartPostfix() => ApplyRange();
    }
}
