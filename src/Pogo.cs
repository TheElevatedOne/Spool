using HarmonyLib;
using UnityEngine;

namespace Spool
{
    /// <summary>
    /// Pogo angle on a stick. Vanilla down-attacks once the stick's down value reaches 0.5, which at full tilt is 60°
    /// to either side of straight down. The setting maps 0..1 to 45°..90° (anywhere below horizontal); 1/3 = 60° is
    /// the default and leaves the game's own check in charge. Any other value decides up/down/side itself, so it can
    /// narrow the window as well as widen it.
    /// </summary>
    [HarmonyPatch]
    internal static class WidePogo
    {
        internal const float Vanilla = 1f / 3f;
        private const float MinStick = 0.3f;
        private const float BelowHorizontal = 0.03f;

        /// <summary>Half-width of the down-attack zone, measured from straight down.</summary>
        internal static float ZoneDegrees(float setting) => 45f + 45f * Mathf.Clamp01(setting);

        internal static bool InZone(Vector2 stick, float setting)
        {
            if (stick.sqrMagnitude < MinStick * MinStick || stick.y > -BelowHorizontal)
                return false;
            return Vector2.Angle(Vector2.down, stick) <= ZoneDegrees(setting) + 0.01f;
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(HeroController), nameof(HeroController.DoAttack))]
        private static bool DoAttackPrefix(HeroController __instance)
        {
            float setting = Settings.PogoAngle.Value;
            if (Mathf.Abs(setting - Vanilla) < 0.005f || !__instance.inputHandler)
                return true;
            HeroActions actions = __instance.inputHandler.inputActions;
            // Up keeps its vanilla meaning; pogos only happen in the air (or when cancelling a downspike's recovery).
            if (actions == null || actions.Up.IsPressed)
                return true;
            if (__instance.cState.onGround && !__instance.allowAttackCancellingDownspikeRecovery)
                return true;

            Vector2 stick = actions.MoveVector.Vector;
            bool down = InZone(stick, setting);
            // A Down binding with no stick behind it (should not happen, but never lose a vanilla pogo to it).
            if (!down && actions.Down.IsPressed && stick.sqrMagnitude < MinStick * MinStick)
                down = true;

            // Vanilla DoAttack, with the direction decided above.
            __instance.queuedWallJumpInterrupt = false;
            __instance.ResetLook();
            if (__instance.cState.dashing || __instance.dashingDown)
                __instance.CancelDash();
            __instance.cState.recoiling = false;
            __instance.Attack(down ? GlobalEnums.AttackDirection.downward : GlobalEnums.AttackDirection.normal);
            return false;
        }
    }
}
