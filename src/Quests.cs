using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace Spool
{
    /// <summary>
    /// Easy gather and hunt wishes (port of Easy Quests). Instead of the original's bundled quest list, the targets
    /// are read from the active wishes at runtime.
    /// </summary>
    [HarmonyPatch]
    internal static class EasyQuests
    {
        private static bool recording;

        private static bool IsGatherOrHunt(FullQuestBase quest)
        {
            if (!(quest is Quest q) || !q.QuestType)
                return false;
            string type = q.QuestType.name;
            return type == "Gather" || type == "Hunt";
        }

        private static IEnumerable<FullQuestBase> ActiveQuests()
        {
            IEnumerable<FullQuestBase> active;
            try
            {
                active = QuestManager.GetActiveQuests();
            }
            catch (Exception)
            {
                yield break;
            }
            foreach (var quest in active)
                if (quest && !quest.IsCompleted && IsGatherOrHunt(quest))
                    yield return quest;
        }

        /// <summary>Highest target count among active gather/hunt wishes for this counter, or 0.</summary>
        private static int TargetFor(QuestTargetCounter counter)
        {
            int best = 0;
            foreach (var quest in ActiveQuests())
                foreach (var target in quest.Targets)
                    if (target.Counter == counter && target.Count > best)
                        best = target.Count;
            return best;
        }

        public static void ApplyAutoComplete()
        {
            if (Settings.QuestMode.Value != QuestHelp.AutoComplete || !HeroController.instance)
                return;
            foreach (var quest in new List<FullQuestBase>(ActiveQuests()))
                Fill(quest);
        }

        private static void Fill(FullQuestBase quest)
        {
            foreach (var target in quest.Targets)
            {
                if (target.Counter is CollectableItem item)
                {
                    int missing = target.Count - item.CollectedAmount;
                    if (missing > 0)
                        CollectableItemManager.AddItem(item, missing);
                }
                else if (target.Counter is EnemyJournalRecord record)
                {
                    int missing = target.Count - record.KillCount;
                    recording = true;
                    try
                    {
                        for (int i = 0; i < missing; i++)
                            EnemyJournalManager.RecordKill(record, false, false);
                    }
                    finally
                    {
                        recording = false;
                    }
                }
            }
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(FullQuestBase), nameof(FullQuestBase.BeginQuest), typeof(Action), typeof(bool))]
        private static void BeginQuestPostfix(FullQuestBase __instance)
        {
            if (Settings.QuestMode.Value == QuestHelp.AutoComplete && __instance && IsGatherOrHunt(__instance))
                Fill(__instance);
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(HeroController), nameof(HeroController.Start))]
        private static void HeroStartPostfix() => ApplyAutoComplete();

        [HarmonyPrefix]
        [HarmonyPatch(typeof(CollectableItemManager), nameof(CollectableItemManager.AddItem), typeof(CollectableItem), typeof(int))]
        private static void AddItemPrefix(CollectableItem item, ref int amount)
        {
            QuestHelp mode = Settings.QuestMode.Value;
            if (amount <= 0 || !item || (mode != QuestHelp.OnePickup && mode != QuestHelp.Multiplier))
                return;
            int target = TargetFor(item);
            if (target <= 0)
                return;
            int missing = target - item.CollectedAmount;
            if (missing <= amount)
                return;
            amount = mode == QuestHelp.OnePickup ? missing : Mathf.Min(amount * Settings.QuestMultiplier.Value, missing);
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(EnemyJournalManager), nameof(EnemyJournalManager.RecordKill), typeof(EnemyJournalRecord), typeof(bool), typeof(bool))]
        private static void RecordKillPostfix(EnemyJournalRecord journalRecord)
        {
            QuestHelp mode = Settings.QuestMode.Value;
            if (recording || !journalRecord || (mode != QuestHelp.OnePickup && mode != QuestHelp.Multiplier))
                return;
            int target = TargetFor(journalRecord);
            if (target <= 0)
                return;
            int missing = target - journalRecord.KillCount;
            int extra = mode == QuestHelp.OnePickup ? missing : Mathf.Min(Settings.QuestMultiplier.Value - 1, missing);
            if (extra <= 0)
                return;
            recording = true;
            try
            {
                for (int i = 0; i < extra; i++)
                    EnemyJournalManager.RecordKill(journalRecord, false, false);
            }
            finally
            {
                recording = false;
            }
        }
    }
}
