using System.Collections.Generic;
using HutongGames.PlayMaker;
using UnityEngine;

namespace Spool
{
    /// <summary>Small PlayMaker helpers (lookup by name, insert and remove actions).</summary>
    internal static class Fsm
    {
        public static PlayMakerFSM Find(GameObject go, string fsmName)
        {
            if (!go)
                return null;
            foreach (var fsm in go.GetComponents<PlayMakerFSM>())
                if (fsm.FsmName == fsmName)
                    return fsm;
            return null;
        }

        public static FsmState State(PlayMakerFSM fsm, string name)
        {
            if (!fsm)
                return null;
            foreach (var state in fsm.FsmStates)
                if (state.Name == name)
                    return state;
            // A game update renamed or removed it; the feature that needs it quietly does nothing, so say so once.
            if (warned.Add(fsm.FsmName + "/" + name))
                SpoolPlugin.Log.LogWarning($"FSM {fsm.gameObject.name}/{fsm.FsmName} has no state \"{name}\"");
            return null;
        }

        private static readonly HashSet<string> warned = new HashSet<string>();

        public static T Action<T>(PlayMakerFSM fsm, string state, int index) where T : FsmStateAction
        {
            var s = State(fsm, state);
            if (s == null || index < 0 || index >= s.Actions.Length)
                return null;
            return s.Actions[index] as T;
        }

        public static void Insert(FsmState state, FsmStateAction action, int index = 0)
        {
            var list = new List<FsmStateAction>(state.Actions);
            list.Insert(Mathf.Clamp(index, 0, list.Count), action);
            state.Actions = list.ToArray();
        }

        public static void Remove(FsmState state, FsmStateAction action)
        {
            var list = new List<FsmStateAction>(state.Actions);
            if (list.Remove(action))
                state.Actions = list.ToArray();
        }
    }
}
