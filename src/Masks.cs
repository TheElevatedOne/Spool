using HarmonyLib;
using UnityEngine;

namespace Spool
{
    /// <summary>Mask regen: one mask comes back every interval once you have not been hit for a while.</summary>
    [HarmonyPatch]
    internal static class MaskRegen
    {
        private static float nextHeal = float.PositiveInfinity;

        private static void Delay() => nextHeal = Time.time + Settings.MaskRegenDelay.Value;

        [HarmonyPrefix]
        [HarmonyPatch(typeof(PlayerData), nameof(PlayerData.TakeHealth))]
        private static void TakeHealthPrefix() => Delay();

        [HarmonyPostfix]
        [HarmonyPatch(typeof(HeroController), nameof(HeroController.Start))]
        private static void HeroStartPostfix() => Delay();

        public static void Tick()
        {
            if (!Settings.MaskRegen.Value)
                return;
            HeroController hero = HeroController.instance;
            PlayerData pd = PlayerData.instance;
            if (!hero || pd == null || hero.cState.dead || GameManager.instance == null || GameManager.instance.isPaused)
                return;
            if (float.IsPositiveInfinity(nextHeal))
                Delay();
            if (pd.health >= pd.CurrentMaxHealth)
            {
                nextHeal = Mathf.Max(nextHeal, Time.time + Settings.MaskRegenInterval.Value);
                return;
            }
            if (Time.time < nextHeal)
                return;
            hero.AddHealth(1);
            nextHeal = Time.time + Settings.MaskRegenInterval.Value;
        }
    }

    /// <summary>No double damage: an enemy hit takes one mask at most.</summary>
    [HarmonyPatch]
    internal static class NoDoubleDamage
    {
        // No finalizer or __state: with MonoDetour's HarmonyX backend a finalizer here broke every hit
        // ("BadImageFormatException: Method has zero rva"), even with the setting off.
        private static DamageHero lowered;
        private static int original;

        [HarmonyPrefix]
        [HarmonyPatch(typeof(HeroBox), nameof(HeroBox.TakeDamageFromDamager))]
        private static void Prefix(DamageHero damageHero)
        {
            Restore();
            if (!Settings.NoDoubleDamage.Value || !damageHero || damageHero.damageDealt <= 1)
                return;
            lowered = damageHero;
            original = damageHero.damageDealt;
            damageHero.damageDealt = 1;
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(HeroBox), nameof(HeroBox.TakeDamageFromDamager))]
        private static void Postfix() => Restore();

        private static void Restore()
        {
            if (lowered)
                lowered.damageDealt = original;
            lowered = null;
        }
    }
}
