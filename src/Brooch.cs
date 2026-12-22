using GlobalEnums;
using GlobalSettings;
using HarmonyLib;

namespace Spool
{
    /// <summary>Magnetite Brooch: also pulls shell shards, and can pick loot up instantly instead of pulling it.</summary>
    [HarmonyPatch]
    internal static class Brooch
    {
        private static bool BroochEquipped()
        {
            ToolItem magnet = Tools.RosaryMagnet;
            return magnet && magnet.IsEquipped;
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(CurrencyObjectBase), nameof(CurrencyObjectBase.MagnetToolIsEquipped))]
        private static bool MagnetToolIsEquippedPrefix(CurrencyObjectBase __instance, ref bool __result)
        {
            if (__instance is not ShellShard || !Settings.BroochShellShards.Value)
                return true;
            __result = BroochEquipped();
            return false;
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(CurrencyObjectBase), nameof(CurrencyObjectBase.OnFixedUpdate))]
        private static void OnFixedUpdatePostfix(CurrencyObjectBase __instance)
        {
            if (Settings.BroochAutoPickup.Value && __instance.MagnetToolIsEquipped())
                __instance.DoCollect();
        }
    }
}
