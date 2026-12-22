using System.Runtime.CompilerServices;
using HarmonyLib;

namespace Spool
{
    /// <summary>
    /// All enemies drop rosaries and shell shards: an enemy without its own drop of that kind drops one per
    /// N points of its highest health.
    /// </summary>
    [HarmonyPatch]
    internal static class EnemyDrops
    {
        private sealed class MaxHealth
        {
            public int Value;
        }

        private static readonly ConditionalWeakTable<HealthManager, MaxHealth> maxHealth = new ConditionalWeakTable<HealthManager, MaxHealth>();

        [HarmonyPrefix]
        [HarmonyPatch(typeof(HealthManager), nameof(HealthManager.TakeDamage))]
        private static void TakeDamagePrefix(HealthManager __instance)
        {
            MaxHealth tracked = maxHealth.GetOrCreateValue(__instance);
            if (__instance.hp > tracked.Value)
                tracked.Value = __instance.hp;
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(HealthManager), nameof(HealthManager.SpawnCurrency))]
        private static void SpawnCurrencyPrefix(HealthManager __instance, ref int smallGeoCount, ref int mediumGeoCount,
            int largeGeoCount, int largeSmoothGeoCount, bool shouldGeoFlash, ref int shellShardCount, bool shouldShardsFlash)
        {
            // The flashing calls are the extra drops (e.g. from tools); the regular drop comes without them.
            if (shouldGeoFlash || shouldShardsFlash)
                return;
            int health = maxHealth.TryGetValue(__instance, out MaxHealth tracked) && tracked.Value > __instance.initHp
                ? tracked.Value
                : __instance.initHp;
            if (health <= 0)
                return;

            if (Settings.EnemyShards.Value && shellShardCount <= 0)
                shellShardCount += health / Settings.HealthPerShard.Value;

            if (Settings.EnemyRosaries.Value && smallGeoCount + mediumGeoCount + largeGeoCount + largeSmoothGeoCount <= 0)
            {
                int rosaries = health / Settings.HealthPerRosary.Value;
                mediumGeoCount += rosaries / 5;
                smallGeoCount += rosaries % 5;
            }
        }
    }
}
