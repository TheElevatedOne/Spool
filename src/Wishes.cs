using HarmonyLib;

namespace Spool
{
    /// <summary>Easy deliveries: packages never break and timed deliveries never run out.</summary>
    [HarmonyPatch]
    internal static class Deliveries
    {
        [HarmonyPrefix]
        [HarmonyPatch(typeof(DeliveryQuestItem), nameof(DeliveryQuestItem.BreakAllInternal))]
        private static bool BreakAllInternalPrefix() => !Settings.DeliveryNoDamage.Value;

        [HarmonyPrefix]
        [HarmonyPatch(typeof(DeliveryQuestItem), nameof(DeliveryQuestItem.TakeHitForItem),
            typeof(DeliveryQuestItem.ActiveItem), typeof(bool), typeof(int))]
        private static bool TakeHitForItemPrefix() => !Settings.DeliveryNoDamage.Value;

        [HarmonyPrefix]
        [HarmonyPatch(typeof(HeroController), nameof(HeroController.TickDeliveryItems))]
        private static bool TickDeliveryItemsPrefix() => !Settings.DeliveryNoTimer.Value;
    }
}
