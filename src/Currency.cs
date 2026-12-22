using System;
using System.Linq;
using GlobalEnums;
using GlobalSettings;
using HarmonyLib;
using UnityEngine;

namespace Spool
{
    /// <summary>Rosary and shell shard multipliers, uncapped shell shards.</summary>
    [HarmonyPatch]
    internal static class Currency
    {
        private const int RosaryStringMachineCost = 80;
        private static readonly System.Random random = new System.Random();

        /// <summary>Rounds down or up at random so the average equals <paramref name="value"/>.</summary>
        private static int RoundRandomly(float value)
        {
            int floor = (int)Math.Floor(value);
            float fraction = value - floor;
            return fraction > 0f && fraction > random.NextDouble() ? floor + 1 : floor;
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(PlayerData), nameof(PlayerData.AddGeo))]
        private static void AddGeoPrefix(ref int amount)
        {
            float multiplier = Settings.RosaryMultiplier.Value;
            if (amount > 0 && multiplier != 1f)
                amount = RoundRandomly(amount * multiplier);
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(PlayerData), nameof(PlayerData.AddShards))]
        private static void AddShardsPrefix(ref int amount)
        {
            float multiplier = Settings.ShardMultiplier.Value;
            if (amount > 0 && multiplier != 1f)
                amount = RoundRandomly(amount * multiplier);
        }

        /// <summary>
        /// The cocoon gives back rosaries that were already multiplied when collected, so they are added without the
        /// multiplier. Since the 1.1 update the pool can be moved aside earlier (PrepareCocoonBreak, e.g. by an item
        /// that returns the cocoon), so the pool itself is left alone; the payout CocoonBroken queues is divided
        /// instead (the queue reaches PlayerData.AddGeo, and the multiplier, a frame later).
        /// </summary>
        private static bool returningCocoon;

        [HarmonyPrefix]
        [HarmonyPatch(typeof(HeroController), nameof(HeroController.CocoonBroken), typeof(bool), typeof(bool))]
        private static void CocoonBrokenPrefix() => returningCocoon = true;

        [HarmonyPostfix]
        [HarmonyPatch(typeof(HeroController), nameof(HeroController.CocoonBroken), typeof(bool), typeof(bool))]
        private static void CocoonBrokenPostfix() => returningCocoon = false;

        [HarmonyPrefix]
        [HarmonyPatch(typeof(CurrencyManager), nameof(CurrencyManager.AddCurrency))]
        private static void CocoonPayoutPrefix(ref int amount, CurrencyType type)
        {
            float multiplier = Settings.RosaryMultiplier.Value;
            if (returningCocoon && type == CurrencyType.Money && amount > 0 && multiplier != 1f)
                amount = (int)Math.Round(amount / multiplier);
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(Gameplay), nameof(Gameplay.GetCurrencyCap))]
        private static void GetCurrencyCapPostfix(CurrencyType type, ref int __result)
        {
            if (type == CurrencyType.Shard && Settings.ShardsUncapped.Value)
                __result = int.MaxValue;
        }

        /// <summary>Rosary strings cost the same multiple, so buying and breaking them gains nothing.</summary>
        [HarmonyPostfix]
        [HarmonyPatch(typeof(ShopItem), nameof(ShopItem.Cost), MethodType.Getter)]
        private static void CostPostfix(ShopItem __instance, ref int __result)
        {
            float multiplier = Settings.RosaryMultiplier.Value;
            if (multiplier == 1f || __instance.displayName.Key == null)
                return;
            if (__instance.displayName.Key.StartsWith("INV_NAME_COIN_SET", StringComparison.Ordinal))
                __result = (int)Math.Round(__result * multiplier);
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(PlayMakerNPC), nameof(PlayMakerNPC.SendEvent))]
        private static void NpcSendEventPrefix(PlayMakerNPC __instance, string eventName)
        {
            if (eventName != "INTERACT" || __instance.name != "rosary_string_machine" || !__instance.dialogueFsm)
                return;
            var costVar = __instance.dialogueFsm.FsmVariables.ObjectVariables.FirstOrDefault(o => o.Value is CostReference);
            if (costVar?.Value is CostReference cost)
                cost.value = (int)Math.Round(RosaryStringMachineCost * Settings.RosaryMultiplier.Value);
        }
    }

    /// <summary>
    /// Rosaries never permanently lost: dying again keeps part of the old cocoon, and the cocoon can stay where it
    /// was, move to the newest death, or appear next to the respawn bench.
    /// </summary>
    [HarmonyPatch]
    internal static class Cocoon
    {
        /// <summary>Stored as the death position when the cocoon has to be placed once the respawn scene loads.</summary>
        private static readonly Vector2 NearRespawnPending = new Vector2(-99999f, -99999f);

        private static string oldScene;
        private static byte[] oldGuid;
        private static Vector2 oldPos;
        private static Vector2 oldSize;
        private static int oldPool;
        private static HeroDeathCocoonTypes oldType;

        [HarmonyPrefix]
        [HarmonyPatch(typeof(HeroController), nameof(HeroController.Die))]
        private static void DiePrefix(HeroController __instance)
        {
            PlayerData pd = __instance.playerData;
            oldScene = pd.HeroCorpseScene;
            oldGuid = pd.HeroCorpseMarkerGuid;
            oldPos = pd.HeroDeathScenePos;
            oldSize = pd.HeroDeathSceneSize;
            oldPool = pd.HeroCorpseMoneyPool;
            oldType = pd.HeroCorpseType;
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(GameManager), nameof(GameManager.PlayerDead))]
        private static void PlayerDeadPrefix(GameManager __instance)
        {
            if (!Settings.RosariesNeverLost.Value)
                return;
            PlayerData pd = __instance.playerData;
            bool hadCocoon = !string.IsNullOrEmpty(oldScene);

            switch (Settings.CocoonPlacement.Value)
            {
                case CocoonLocation.PreviousDeath when hadCocoon:
                    pd.HeroCorpseScene = oldScene;
                    pd.HeroCorpseMarkerGuid = oldGuid;
                    pd.HeroDeathScenePos = oldPos;
                    pd.HeroDeathSceneSize = oldSize;
                    pd.HeroCorpseType |= oldType;
                    break;
                case CocoonLocation.NearRespawn:
                    __instance.GetRespawnInfo(out string scene, out _);
                    pd.HeroCorpseScene = scene;
                    pd.HeroCorpseMarkerGuid = null;
                    pd.HeroDeathScenePos = NearRespawnPending;
                    if (hadCocoon)
                        pd.HeroCorpseType |= oldType;
                    break;
            }

            if (hadCocoon && oldPool > 0)
                pd.HeroCorpseMoneyPool += Mathf.RoundToInt(oldPool * Settings.RosariesKeepPercent.Value / 100f);
            oldScene = null;
            SpoolPlugin.Log.LogInfo($"Death cocoon holds {pd.HeroCorpseMoneyPool} rosaries in {pd.HeroCorpseScene}");
        }

        /// <summary>Places a pending "near respawn" cocoon beside the respawn marker before the scene spawns it.</summary>
        [HarmonyPrefix]
        [HarmonyPatch(typeof(CustomSceneManager), nameof(CustomSceneManager.Start))]
        private static void SceneStartPrefix(CustomSceneManager __instance)
        {
            PlayerData pd = PlayerData.instance;
            if (pd == null || pd.HeroDeathScenePos != NearRespawnPending || pd.HeroCorpseScene != __instance.gameObject.scene.name)
                return;

            GameManager.instance.GetRespawnInfo(out _, out string markerName);
            RespawnMarker marker = RespawnMarker.Markers?.FirstOrDefault(m => m && m.name == markerName)
                ?? RespawnMarker.Markers?.FirstOrDefault(m => m && m.gameObject.scene == __instance.gameObject.scene);
            if (!marker)
            {
                SpoolPlugin.Log.LogWarning($"No respawn marker \"{markerName}\" in {pd.HeroCorpseScene}; cocoon stays at the scene origin");
                pd.HeroDeathScenePos = Vector2.zero;
                return;
            }

            Vector2 pos = marker.transform.position;
            pos.x += marker.respawnFacingRight ? 3f : -3f;
            pos.y += 1f;
            pd.HeroDeathScenePos = pos;
            pd.HeroCorpseMarkerGuid = null;
        }
    }
}
