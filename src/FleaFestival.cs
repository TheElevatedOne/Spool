using System;
using System.Collections.Generic;
using HarmonyLib;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Spool
{
    /// <summary>
    /// Flea Festival difficulty (port of FleaFestivalDifficulty): the scores of the rivals and the champion checks are
    /// multiplied per game, and the fleas' speed values in the game FSMs are scaled when the festival scene loads.
    /// </summary>
    [HarmonyPatch]
    internal static class FleaFestival
    {
        private const string Scene = "Aqueduct_05_festival";

        private static float Juggle => Settings.JuggleScore.Value;
        private static float Dodge => Settings.DodgeScore.Value;
        private static float Bounce => Settings.BounceScore.Value;

        private static int Scale(int score, float mult) => Mathf.Max(1, Mathf.RoundToInt(score * mult));

        public static void Init(Harmony harmony)
        {
            var generic = AccessTools.Method(typeof(Constants), nameof(Constants.GetConstantValue)).MakeGenericMethod(typeof(int));
            harmony.Patch(generic, postfix: new HarmonyMethod(typeof(FleaFestival), nameof(ConstantPostfix)));
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private static void ConstantPostfix(string variableName, ref int __result)
        {
            if (variableName == null || !variableName.StartsWith("FLEA_FESTIVAL_"))
                return;
            if (variableName.EndsWith("_JUGGLE"))
                __result = Scale(__result, Juggle);
            else if (variableName.EndsWith("_DODGE"))
                __result = Scale(__result, Dodge);
            else if (variableName.EndsWith("_BOUNCE"))
                __result = Scale(__result, Bounce);
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(PlayerData), nameof(PlayerData.FleaGamesIsJugglingChampion), MethodType.Getter)]
        private static void JuggleChamp(PlayerData __instance, ref bool __result) => __result = __instance.fleaGames_juggling_highscore > Scale(30, Juggle);

        [HarmonyPostfix]
        [HarmonyPatch(typeof(PlayerData), nameof(PlayerData.FleaGamesIsJugglingSethChampion), MethodType.Getter)]
        private static void JuggleSeth(PlayerData __instance, ref bool __result) => __result = __instance.fleaGames_juggling_highscore > Scale(55, Juggle);

        [HarmonyPostfix]
        [HarmonyPatch(typeof(PlayerData), nameof(PlayerData.FleaGamesIsBouncingChampion), MethodType.Getter)]
        private static void BounceChamp(PlayerData __instance, ref bool __result) => __result = __instance.fleaGames_bouncing_highscore > Scale(42, Bounce);

        [HarmonyPostfix]
        [HarmonyPatch(typeof(PlayerData), nameof(PlayerData.FleaGamesIsBouncingSethChampion), MethodType.Getter)]
        private static void BounceSeth(PlayerData __instance, ref bool __result) => __result = __instance.fleaGames_bouncing_highscore > Scale(68, Bounce);

        [HarmonyPostfix]
        [HarmonyPatch(typeof(PlayerData), nameof(PlayerData.FleaGamesIsDodgingChampion), MethodType.Getter)]
        private static void DodgeChamp(PlayerData __instance, ref bool __result) => __result = __instance.fleaGames_dodging_highscore > Scale(65, Dodge);

        [HarmonyPostfix]
        [HarmonyPatch(typeof(PlayerData), nameof(PlayerData.FleaGamesIsDodgingSethChampion), MethodType.Getter)]
        private static void DodgeSeth(PlayerData __instance, ref bool __result) => __result = __instance.fleaGames_dodging_highscore > Scale(90, Dodge);

        /// <summary>Badges with a fixed score (the other fleas) are scaled by the column they sit in.</summary>
        [HarmonyPostfix]
        [HarmonyPatch(typeof(ScoreBoardUIBadge), nameof(ScoreBoardUIBadge.Score), MethodType.Getter)]
        private static void BadgeScorePostfix(ScoreBoardUIBadge __instance, ref int __result)
        {
            if (!string.IsNullOrWhiteSpace(__instance.constantsInt))
                return;
            var board = __instance.GetComponentInParent<ScoreBoardUI>();
            if (!board || board.columns == null)
                return;
            int column = Array.IndexOf(board.columns, __instance.transform.parent);
            float mult = column switch { 0 => Juggle, 1 => Bounce, 2 => Dodge, _ => 1f };
            if (mult != 1f)
                __result = Scale(__result, mult);
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.name != Scene)
                return;
            try
            {
                Speed(Find(scene, "Caravan_States/Flea Festival/Flea Game - Juggling"), JuggleSpeed, Settings.JuggleSpeed.Value);
                Speed(Find(scene, "Caravan_States/Flea Festival/Flea Game - Dodging"), DodgeSpeed, Settings.DodgeSpeed.Value);
                Speed(Find(scene, "Caravan_States/Flea Festival/Flea Game - Bouncing"), BounceSpeed, Settings.BounceSpeed.Value);
            }
            catch (Exception e)
            {
                SpoolPlugin.Log.LogWarning($"Flea Festival speed: {e.Message}");
            }
        }

        private static GameObject Find(Scene scene, string path)
        {
            string[] parts = path.Split('/');
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                if (root.name != parts[0])
                    continue;
                Transform t = root.transform;
                for (int i = 1; i < parts.Length && t; i++)
                    t = t.Find(parts[i]);
                if (t)
                    return t.gameObject;
            }
            return null;
        }

        private static void Speed(GameObject controller, Action<GameObject, Scaler> apply, float speed)
        {
            if (!controller || Mathf.Approximately(speed, 1f))
                return;
            apply(controller, new Scaler(Mathf.Max(0.01f, speed)));
        }

        private sealed class Scaler
        {
            private readonly float speed;
            public Scaler(float speed) => this.speed = speed;

            public void Mult(FsmFloat value, bool inverse = false)
            {
                if (value != null)
                    value.Value = inverse ? value.Value / speed : value.Value * speed;
            }

            public void Mult(FsmInt value, bool inverse = false)
            {
                if (value != null)
                    value.Value = (int)(inverse ? value.Value / speed : value.Value * speed);
            }

            public void Var(PlayMakerFSM fsm, string name, bool inverse = false) => Mult(fsm ? fsm.FsmVariables.FindFsmFloat(name) : null, inverse);

            public void SetFloat(PlayMakerFSM fsm, string state, int index, bool inverse = false) =>
                Mult(Fsm.Action<SetFloatValue>(fsm, state, index)?.floatValue, inverse);
        }

        private static void BounceSpeed(GameObject controller, Scaler s)
        {
            var fsm = Fsm.Find(controller, "Game Specific Control");
            s.Var(fsm, "Flea Speed");
            s.Var(fsm, "Flea Speed Initial");
            s.Var(fsm, "Spawn Frequency");
            s.SetFloat(fsm, "Start Pause", 2);
            s.SetFloat(fsm, "Increase Difficulty", 1);
            s.Mult(Fsm.Action<FloatClamp>(fsm, "Increase Difficulty", 3)?.maxValue);
            s.Mult(Fsm.Action<FloatAdd>(fsm, "Shorten Pause?", 1)?.add);
            s.Mult(Fsm.Action<FloatClamp>(fsm, "Shorten Pause?", 2)?.maxValue);
            s.Mult(Fsm.Action<FloatAdd>(fsm, "Lengthen Pause", 0)?.add);
            s.Mult(Fsm.Action<FloatClamp>(fsm, "Lengthen Pause", 1)?.minValue);
            s.Mult(Fsm.Action<FloatClamp>(fsm, "Lengthen Pause", 1)?.maxValue);
        }

        private static void DodgeSpeed(GameObject controller, Scaler s)
        {
            var fsm = Fsm.Find(controller, "Game Specific Control");
            s.Var(fsm, "Flea Speed");
            s.Var(fsm, "Flea Speed Initial");
            s.Var(fsm, "Max Difficulty Score", inverse: true);
            s.SetFloat(fsm, "Start Pause", 1);
            s.Mult(Fsm.Action<IntCompare>(fsm, "Quicken?", 1)?.integer2);
            s.Mult(Fsm.Action<IntCompare>(fsm, "Choice", 3)?.integer2);
            s.Mult(Fsm.Action<IntTestToBool>(fsm, "Choice", 4)?.int2);
            s.Mult(Fsm.Action<IntTestToBool>(fsm, "Choice", 5)?.int2);
            s.Mult(Fsm.Action<IntCompare>(fsm, "Choice", 3)?.integer2);
            Timings(fsm, s, 3, hasLate: true);
            Timings(fsm, s, 4, hasLate: false);
            Timings(fsm, s, 5, hasLate: false);
            s.SetFloat(fsm, "Min Difficulty", 0);
            s.SetFloat(fsm, "Max Difficulty", 0);
            if (controller.transform.childCount <= 5)
                return;
            Transform fleas = controller.transform.GetChild(5);
            for (int i = 0; i < fleas.childCount; i++)
            {
                var flea = Fsm.Find(fleas.GetChild(i).gameObject, "Control");
                s.Var(flea, "Charge Speed");
                s.Var(flea, "Max Difficulty Score", inverse: true);
                s.Mult(Fsm.Action<FloatOperator>(flea, "Set Speed", 6)?.float1);
                s.SetFloat(flea, "Min Speed", 0);
                s.SetFloat(flea, "Max Speed", 0);
            }
        }

        private static void Timings(PlayMakerFSM fsm, Scaler s, int count, bool hasLate)
        {
            for (int i = 0; i < count - 1; i++)
            {
                s.SetFloat(fsm, $"{count} Even", i, inverse: true);
                if (hasLate)
                {
                    s.SetFloat(fsm, $"{count} Early", i, inverse: true);
                    s.SetFloat(fsm, $"{count} Late", i, inverse: true);
                }
                else
                    s.SetFloat(fsm, $"{count} Split", i, inverse: true);
            }
        }

        private static void JuggleSpeed(GameObject controller, Scaler s)
        {
            var fsm = Fsm.Find(controller, "Game Specific Control");
            s.Var(fsm, "Bounce Time", inverse: true);
            foreach (string state in new[] { "Start Pause", "Single", "Double", "Triple", "Quad" })
                s.SetFloat(fsm, state, 1, inverse: true);
            s.Mult(Fsm.Action<SetFsmFloat>(fsm, "Quick Flea", 2)?.setValue, inverse: true);
            s.Mult(Fsm.Action<SetFsmFloat>(fsm, "Quick Flea", 4)?.setValue, inverse: true);
            foreach (int index in new[] { 1, 4, 6, 10, 12, 16, 18, 22, 24, 26, 30, 35 })
                s.SetFloat(fsm, "Stage Check", index, inverse: true);
            foreach (int child in new[] { 4, 5 })
            {
                if (controller.transform.childCount <= child)
                    continue;
                var special = Fsm.Find(controller.transform.GetChild(child).gameObject, "Control");
                s.Var(special, "Bounce Time", inverse: true);
                s.SetFloat(special, "Varga Setup", 15, inverse: true);
            }
            if (controller.transform.childCount > 10 && controller.transform.GetChild(10).childCount > 0)
            {
                var giant = Fsm.Find(controller.transform.GetChild(10).GetChild(0).gameObject, "Control");
                s.Var(giant, "Bounce Time", inverse: true);
                s.Mult(Fsm.Action<FloatMultiply>(giant, "BounceAway Start", 7)?.multiplyBy, inverse: true);
                s.Mult(Fsm.Action<FloatMultiply>(giant, "GiantAway Start", 4)?.multiplyBy, inverse: true);
            }
        }
    }
}
