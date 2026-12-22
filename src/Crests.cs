using System.Collections.Generic;
using System.Linq;
using GlobalSettings;
using HarmonyLib;
using UnityEngine;

namespace Spool
{
    /// <summary>Witch Crest: bigger bind tendrils, with their own size while the Longclaw is active.</summary>
    [HarmonyPatch]
    internal static class WitchBind
    {
        private const float SearchInterval = 0.1f;
        private static GameObject witchBind;
        private static float applied = 1f;
        private static float nextSearch;

        [HarmonyPostfix]
        [HarmonyPatch(typeof(HeroController), nameof(HeroController.Start))]
        private static void HeroStartPostfix()
        {
            witchBind = null;
            applied = 1f;
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(HeroController), nameof(HeroController.Update))]
        private static void HeroUpdatePostfix()
        {
            ToolCrest witch = Gameplay.WitchCrest;
            if (!witch || !witch.IsEquipped)
                return;
            float size = Gameplay.LongNeedleTool && Gameplay.LongNeedleTool.IsEquipped
                ? Settings.WitchBindSizeLongclaw.Value
                : Settings.WitchBindSize.Value;
            if (witchBind && Mathf.Approximately(applied, size))
                return;

            if (!witchBind)
            {
                // The tendrils only exist while a bind plays, so look for them a few times a second.
                if (Time.time < nextSearch)
                    return;
                nextSearch = Time.time + SearchInterval;
                GameObject found = GameObject.Find("Witch Bind");
                if (!found)
                    return;
                witchBind = found;
                applied = 1f;
            }

            foreach (Transform child in witchBind.transform)
            {
                if (child.name.Contains("Damager") || child.name.Contains("Tendril"))
                    child.localScale = child.localScale / applied * size;
            }
            applied = size;
        }
    }

    /// <summary>Any-colour slots: blue and yellow tools use an empty slot of the other colour when their own is full.</summary>
    [HarmonyPatch]
    internal static class AnyColourSlots
    {
        private static bool IsBlueOrYellow(ToolItemType type) => type == ToolItemType.Blue || type == ToolItemType.Yellow;

        private static IEnumerable<InventoryToolCrestSlot> SlotsOf(InventoryItemToolManager manager)
        {
            IEnumerable<InventoryToolCrestSlot> slots = Enumerable.Empty<InventoryToolCrestSlot>();
            if (manager.crestList)
                slots = slots.Concat(manager.crestList.GetSlots());
            if (manager.extraSlots)
                slots = slots.Concat(manager.extraSlots.GetSlots());
            return slots.Where(s => s && !s.IsLocked);
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(InventoryItemToolManager), nameof(InventoryItemToolManager.TryPickupOrPlaceTool))]
        private static bool TryPickupOrPlaceToolPrefix(InventoryItemToolManager __instance, ToolItem tool, ref bool __result)
        {
            if (!Settings.AnyColourSlots.Value || !tool || !IsBlueOrYellow(tool.Type))
                return true;
            List<InventoryToolCrestSlot> slots = SlotsOf(__instance).ToList();
            if (slots.Any(s => s.Type == tool.Type && !s.EquippedItem))
                return true;
            InventoryToolCrestSlot other = slots.FirstOrDefault(s => IsBlueOrYellow(s.Type) && s.Type != tool.Type && !s.EquippedItem);
            if (!other)
                return true;

            other.SetEquipped(tool, true, true);
            __instance.PickedUpTool = null;
            __instance.EquipState = InventoryItemToolManager.EquipStates.None;
            __instance.RefreshTools();
            __result = true;
            return false;
        }
    }

    /// <summary>Wreath of Purity: no longer wears out over time.</summary>
    [HarmonyPatch]
    internal static class Wreath
    {
        [HarmonyPrefix]
        [HarmonyPatch(typeof(HeroController), nameof(HeroController.AddToMaggotCharmTimer))]
        private static bool AddToMaggotCharmTimerPrefix() => !Settings.WreathNoDecay.Value;
    }
}
