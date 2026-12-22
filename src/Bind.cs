using GlobalSettings;
using HarmonyLib;
using HutongGames.PlayMaker;
using UnityEngine;

namespace Spool
{
    /// <summary>
    /// Bind heals to full (port of Buff Bind): every bind heals to full or a set number of extra masks; the Beast
    /// Crest's rage and the Witch Crest's tendrils heal without the usual cap.
    /// </summary>
    [HarmonyPatch]
    internal static class BindHeal
    {
        private static void Heal(HeroController hero)
        {
            int extra = Settings.BindExtraMasks.Value;
            if (extra > 0)
                hero.AddHealth(extra);
            else
                hero.RefillHealthToMax();
        }

        private static int Cap(int cap)
        {
            if (!Settings.BindFullHeal.Value)
                return cap;
            int extra = Settings.BindExtraMasks.Value;
            return extra > 0 ? cap + extra : 99;
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(HeroController), nameof(HeroController.BindCompleted))]
        private static void BindCompletedPostfix(HeroController __instance)
        {
            if (Settings.BindFullHeal.Value && !Gameplay.WarriorCrest.IsEquipped && !Gameplay.WitchCrest.IsEquipped)
                Heal(__instance);
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(HeroController), nameof(HeroController.GetWitchHealCap))]
        private static void WitchCapPostfix(ref int __result) => __result = Cap(__result);

        [HarmonyPostfix]
        [HarmonyPatch(typeof(HeroController), nameof(HeroController.GetRageModeHealCap))]
        private static void RageCapPostfix(ref int __result) => __result = Cap(__result);

        [HarmonyPostfix]
        [HarmonyPatch(typeof(WitchBindEffects), nameof(WitchBindEffects.OnDamagedEnemy))]
        private static void WitchDamagedPostfix()
        {
            HeroController hero = HeroController.instance;
            if (Settings.BindFullHeal.Value && hero)
                Heal(hero);
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(HeroController), nameof(HeroController.NailHitEnemy))]
        private static void NailHitEnemyPostfix(HeroController __instance)
        {
            if (Settings.BindFullHeal.Value && __instance.warriorState.IsInRageMode)
                Heal(__instance);
        }
    }

    /// <summary>
    /// Cheaper bind (port of Cheap Bind). The bind FSM always wants 9 silk, so when Bind is pressed with at least the
    /// set cost, the spool is topped up to 9 and the silk above the cost is given back once the bind took its 9.
    /// If no bind follows, the spool goes back to what it was.
    /// </summary>
    [HarmonyPatch]
    internal static class BindCost
    {
        private static int leftover;
        private static int toppedUpBy;
        private static float until = -1f;

        [HarmonyPostfix]
        [HarmonyPatch(typeof(SilkSpool), nameof(SilkSpool.BindCost), MethodType.Getter)]
        private static void BindCostPostfix(ref float __result)
        {
            if (__result < float.MaxValue && Settings.BindSilkCost.Value < 9)
                __result = Settings.BindSilkCost.Value;
        }

        public static void Tick()
        {
            HeroController hero = HeroController.instance;
            if (!hero || hero.playerData == null)
                return;
            PlayerData pd = hero.playerData;

            if (until >= 0f)
            {
                if (pd.silk < 9)
                {
                    pd.silk += leftover;
                    until = -1f;
                    hero.RefreshSilk();
                }
                else if (Time.time > until)
                {
                    pd.silk = Mathf.Max(0, pd.silk - toppedUpBy);
                    until = -1f;
                    hero.RefreshSilk();
                }
                return;
            }

            int cost = Settings.BindSilkCost.Value;
            if (cost >= 9 || pd.silk < cost || pd.silk >= 9 || pd.IsAnyCursed)
                return;
            if (ManagerSingleton<HeroChargeEffects>.Instance && ManagerSingleton<HeroChargeEffects>.Instance.IsCharging)
                return;
            if (hero.cState.casting || hero.inputHandler == null || !hero.inputHandler.inputActions.Cast.WasPressed || !hero.CanBind())
                return;

            leftover = pd.silk - cost;
            toppedUpBy = 9 - pd.silk;
            pd.silk = 9;
            until = Time.time + 1f;
            hero.RefreshSilk();
        }
    }

    /// <summary>
    /// Silk Suture (port): a healing bind gives 1 mask the moment it starts and the rest on completion, so the total
    /// stays vanilla. Done with actions inserted into the hero's Bind FSM.
    /// </summary>
    [HarmonyPatch]
    internal static class SilkSuture
    {
        internal static int advanceGranted;
        internal static int witchGranted;
        internal static int rageGranted;
        internal static bool maggotMultibindPending;
        private static PlayMakerFSM edited;

        [HarmonyPostfix]
        [HarmonyPatch(typeof(HeroController), nameof(HeroController.Start))]
        private static void HeroStartPostfix(HeroController __instance) => Edit(__instance);

        [HarmonyPostfix]
        [HarmonyPatch(typeof(HeroController), nameof(HeroController.CanBind))]
        private static void CanBindPostfix(HeroController __instance, bool __result)
        {
            if (!__result)
                return;
            witchGranted = 0;
            Edit(__instance);
        }

        private static void Edit(HeroController hero)
        {
            PlayMakerFSM fsm = Fsm.Find(hero.gameObject, "Bind");
            if (!fsm || fsm == edited)
                return;
            edited = fsm;
            var start = Fsm.State(fsm, "Bind Start");
            if (start != null)
                Fsm.Insert(start, new AdvanceHeal { fsm = fsm });
            var loop = Fsm.State(fsm, "Loop Bind Start");
            if (loop != null)
                Fsm.Insert(loop, new LoopAdjust { fsm = fsm });
            var warrior = Fsm.State(fsm, "Warrior Kickup");
            if (warrior != null)
                Fsm.Insert(warrior, new BeastAdvance());
        }

        internal static bool Blocked()
        {
            HeroController hero = HeroController.instance;
            if (!hero || !Settings.BindSuture.Value)
                return true;
            return hero.IsInLifebloodState && !Settings.SutureLifeblood.Value;
        }

        internal static bool Maggoted() => HeroController.instance && HeroController.instance.cState.isMaggoted;

        internal static int Grant(int amount)
        {
            PlayerData pd = PlayerData.instance;
            int before = pd.health;
            HeroController.instance.AddHealth(amount);
            return pd.health - before;
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(HeroController), nameof(HeroController.GetRageModeHealCap))]
        private static void RageCapPostfix(ref int __result)
        {
            if (Settings.BindSuture.Value && Settings.SutureBeast.Value)
                __result = Mathf.Max(0, __result - rageGranted);
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(HeroController), nameof(HeroController.GetWitchHealCap))]
        private static void WitchCapPostfix(ref int __result)
        {
            if (Settings.BindSuture.Value && Settings.SutureWitch.Value)
                __result = Mathf.Max(0, __result - witchGranted);
        }

        private class AdvanceHeal : FsmStateAction
        {
            public PlayMakerFSM fsm;

            public override void OnEnter()
            {
                advanceGranted = 0;
                witchGranted = 0;
                maggotMultibindPending = false;
                try
                {
                    Run();
                }
                catch (System.Exception e)
                {
                    SpoolPlugin.Log.LogError($"Silk Suture: {e}");
                }
                Finish();
            }

            private void Run()
            {
                if (Blocked())
                    return;
                bool maggoted = Maggoted();
                FsmBool witch = fsm.FsmVariables.FindFsmBool("Is Witch Equipped");
                if (witch != null && witch.Value)
                {
                    if (maggoted)
                    {
                        if (Settings.SutureMaggot.Value)
                            Grant(1);
                    }
                    else if (Settings.SutureWitch.Value)
                        witchGranted = Grant(1);
                    return;
                }

                FsmInt heal = fsm.FsmVariables.FindFsmInt("Heal Amount");
                if (heal == null || heal.Value <= 0)
                    return;
                FsmInt bindAmount = fsm.FsmVariables.FindFsmInt("Bind Amount");
                bool multibind = (bindAmount?.Value ?? 1) >= 2;

                if (maggoted)
                {
                    if (!Settings.SutureMaggot.Value)
                        return;
                    int got = Grant(1);
                    if (multibind && got > 0)
                    {
                        advanceGranted = got;
                        maggotMultibindPending = true;
                    }
                    return;
                }

                FsmBool shaman = fsm.FsmVariables.FindFsmBool("Is Shaman Equipped");
                if (shaman != null && shaman.Value && !Settings.SutureShaman.Value)
                    return;

                int granted = Grant(Mathf.Min(1, heal.Value));
                if (granted <= 0)
                    return;
                if (!multibind || Settings.SutureMultibind.Value == MultibindSplit.OneOneTwo)
                    heal.Value -= granted;
                advanceGranted = granted;
            }
        }

        private class LoopAdjust : FsmStateAction
        {
            public PlayMakerFSM fsm;

            public override void OnEnter()
            {
                int granted = advanceGranted;
                FsmBool witch = fsm.FsmVariables.FindFsmBool("Is Witch Equipped");
                FsmInt heal = fsm.FsmVariables.FindFsmInt("Heal Amount");
                if (Settings.BindSuture.Value && granted > 0 && (witch == null || !witch.Value) && heal != null)
                {
                    if (maggotMultibindPending)
                    {
                        heal.Value = Mathf.Max(0, heal.Value - granted);
                        maggotMultibindPending = false;
                    }
                    else if (Settings.SutureMultibind.Value == MultibindSplit.OneTwoOne)
                        heal.Value = Mathf.Max(0, heal.Value - granted);
                    else
                        heal.Value += granted;
                    advanceGranted = 0;
                }
                Finish();
            }
        }

        private class BeastAdvance : FsmStateAction
        {
            public override void OnEnter()
            {
                rageGranted = 0;
                if (!Blocked())
                {
                    if (Maggoted())
                    {
                        if (Settings.SutureMaggot.Value)
                            Grant(1);
                    }
                    else if (Settings.SutureBeast.Value)
                        rageGranted = Grant(1);
                }
                Finish();
            }
        }
    }
}
