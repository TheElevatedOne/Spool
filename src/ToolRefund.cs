using System.Collections.Generic;
using GlobalEnums;
using GlobalSettings;
using HarmonyLib;
using UnityEngine;

namespace Spool
{
    /// <summary>
    /// Refund on death: remembers how full every tool was after the last bench rest. When you die, tools used since
    /// then are refilled to that level for free before the respawn.
    /// </summary>
    [HarmonyPatch]
    internal static class ToolRefund
    {
        private static readonly Dictionary<string, int> restedAmounts = new Dictionary<string, int>();
        private static int restedProfile = -1;
        private static bool diedSinceRest;

        private static int CurrentProfile => GameManager.instance ? GameManager.instance.profileID : -1;

        private static void TakeSnapshot()
        {
            PlayerData pd = PlayerData.instance;
            if (pd == null)
                return;
            restedAmounts.Clear();
            foreach (ToolItem tool in ToolItemManager.GetAllTools())
            {
                if (!tool || !tool.IsUnlocked)
                    continue;
                restedAmounts[tool.name] = pd.GetToolData(tool.name).AmountLeft;
            }
            restedProfile = CurrentProfile;
            diedSinceRest = false;
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(ToolItemManager), nameof(ToolItemManager.TryReplenishTools))]
        private static void TryReplenishToolsPostfix(bool doReplenish, ToolItemManager.ReplenishMethod method)
        {
            if (doReplenish && method != ToolItemManager.ReplenishMethod.QuickCraft)
                TakeSnapshot();
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(GameManager), nameof(GameManager.PlayerDead))]
        private static void PlayerDeadPrefix() => diedSinceRest = true;

        [HarmonyPrefix]
        [HarmonyPatch(typeof(HeroController), nameof(HeroController.Respawn))]
        private static void RespawnPrefix()
        {
            if (!diedSinceRest)
                return;
            diedSinceRest = false;
            if (!Settings.RefundOnDeath.Value || restedProfile != CurrentProfile || restedAmounts.Count == 0)
                return;

            PlayerData pd = PlayerData.instance;
            bool changed = false;
            foreach (ToolItem tool in ToolItemManager.GetAllTools())
            {
                if (!tool || !restedAmounts.TryGetValue(tool.name, out int rested))
                    continue;
                ToolItemsData.Data data = pd.GetToolData(tool.name);
                int target = Mathf.Min(rested, ToolItemManager.GetToolStorageAmount(tool));
                if (data.AmountLeft >= target)
                    continue;
                SpoolPlugin.Log.LogDebug($"Refund {tool.name}: {data.AmountLeft} -> {target}");
                data.AmountLeft = target;
                pd.SetToolData(tool.name, data);
                changed = true;
            }
            if (changed)
                ToolItemManager.ReportAllBoundAttackToolsUpdated();
        }
    }

    /// <summary>
    /// Replenish when idle: once no tool has been used for the set time (moving, fighting and everything else don't
    /// matter), equipped tools refill, either a percentage every interval or all at once, for free or for the shell
    /// shards a bench would charge. Using any tool restarts the wait for all of them.
    /// </summary>
    [HarmonyPatch]
    internal static class ToolReplenish
    {
        private static float lastToolUse = -1f;
        private static readonly Dictionary<string, float> nextRefill = new Dictionary<string, float>();

        private static void MarkUsed(ToolItem tool)
        {
            if (!tool)
                return;
            lastToolUse = Time.time;
            nextRefill.Clear();
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(HeroController), nameof(HeroController.DidUseAttackTool))]
        private static void DidUseAttackToolPrefix(HeroController __instance) => MarkUsed(__instance.willThrowTool);

        [HarmonyPostfix]
        [HarmonyPatch(typeof(ToolItem), nameof(ToolItem.CustomUsage))]
        private static void CustomUsagePostfix(ToolItem __instance) => MarkUsed(__instance);

        public static void Tick()
        {
            if (!Settings.ReplenishEnabled.Value)
                return;
            HeroController hero = HeroController.instance;
            PlayerData pd = PlayerData.instance;
            if (!hero || pd == null || string.IsNullOrEmpty(pd.CurrentCrestID))
                return;
            if (ToolItemManager.ActiveState != ToolsActiveStates.Active || ToolItemManager.IsCursed)
                return;
            if (hero.cState.dead || GameManager.instance == null || GameManager.instance.isPaused)
                return;

            List<ToolItem> tools = ToolItemManager.GetCurrentEquippedTools();
            if (tools == null)
                return;

            float now = Time.time;
            bool changed = false;
            foreach (ToolItem tool in tools)
            {
                if (!tool || !tool.IsAutoReplenished() || tool.ReplenishUsage == ToolItem.ReplenishUsages.OneForOne)
                    continue;
                if (tool is ToolItemStatesLiquid)
                    continue;

                ToolItemsData.Data data = pd.GetToolData(tool.name);
                int storage = ToolItemManager.GetToolStorageAmount(tool);
                if (data.AmountLeft >= storage)
                {
                    nextRefill.Remove(tool.name);
                    continue;
                }

                if (lastToolUse < 0f)
                    lastToolUse = now;
                if (!nextRefill.TryGetValue(tool.name, out float due))
                    due = lastToolUse + Settings.ReplenishIdleSeconds.Value;
                if (now < due)
                    continue;
                nextRefill[tool.name] = now + Settings.ReplenishInterval.Value;

                int missing = storage - data.AmountLeft;
                int want = Settings.ReplenishAmountMode.Value == ReplenishAmount.AllAtOnce
                    ? missing
                    : Mathf.Min(missing, Mathf.Max(1, Mathf.CeilToInt(storage * Settings.ReplenishPercent.Value / 100f)));

                int added = Refill(tool, want);
                if (added <= 0)
                    continue;
                data.AmountLeft += added;
                pd.SetToolData(tool.name, data);
                changed = true;
            }
            if (changed)
                ToolItemManager.ReportAllBoundAttackToolsUpdated();
        }

        /// <summary>Pays for up to <paramref name="want"/> uses the way the bench does and returns how many were paid.</summary>
        private static int Refill(ToolItem tool, int want)
        {
            if (Settings.ReplenishCostMode.Value == ReplenishCost.Free || tool.ReplenishResource == ToolItem.ReplenishResources.None)
                return want;

            float unitCost = tool.ReplenishUsage switch
            {
                ToolItem.ReplenishUsages.Percentage => 1f / tool.BaseStorageAmount * Gameplay.ToolReplenishCost,
                ToolItem.ReplenishUsages.OneForOne => 1f,
                _ => 0f,
            } * tool.ReplenishUsageMultiplier;

            var currency = (CurrencyType)tool.ReplenishResource;
            float available = CurrencyManager.GetCurrencyAmount(currency);
            float total = 0f;
            int count = 0;
            while (count < want && available - (total + unitCost) > -0.5f)
            {
                total += unitCost;
                count++;
            }
            int pay = Mathf.RoundToInt(total);
            if (pay > 0)
                CurrencyManager.TakeCurrency(pay, currency, true);
            return count;
        }
    }
}
