using System;
using System.Linq;
using HarmonyLib;
using UnityEngine;

namespace Spool
{
    /// <summary>Skip intro: the logo animation at game start plays instantly.</summary>
    [HarmonyPatch]
    internal static class NoSliderStickSnap
    {
        // Vanilla snaps any slider that was ever selected to its min/max when the right stick is past 0.7.
        [HarmonyPrefix]
        [HarmonyPatch(typeof(SliderRightStickInput), "Update")]
        private static bool Prefix() => !Settings.NoSliderStickSnap.Value;
    }

    [HarmonyPatch]
    internal static class SkipIntro
    {
        [HarmonyPrefix]
        [HarmonyPatch(typeof(StartManager), nameof(StartManager.Start))]
        private static void StartPrefix(StartManager __instance)
        {
            if (Settings.SkipIntro.Value && __instance.startManagerAnimator)
                __instance.startManagerAnimator.speed = float.MaxValue;
        }
    }

    /// <summary>Background blur: off, or rendered at a higher resolution with more passes.</summary>
    [HarmonyPatch]
    internal static class BackgroundBlur
    {
        private static BlurManager manager;
        private static BlurQuality? applied;

        [HarmonyPrefix]
        [HarmonyPatch(typeof(BlurManager), nameof(BlurManager.Update))]
        private static void UpdatePrefix(BlurManager __instance)
        {
            if (__instance != manager)
            {
                manager = __instance;
                applied = null;
            }
            LightBlurredBackground background = __instance.lightBlurredBackground;
            if (!background)
                return;

            BlurQuality quality = Settings.Blur.Value;
            if (quality == BlurQuality.Vanilla)
            {
                if (applied.HasValue && applied != BlurQuality.Vanilla)
                {
                    if (background.lightBlur)
                        background.lightBlur.enabled = true;
                    background.RenderTextureHeight = __instance.baseHeight;
                    Restart(background);
                    // An impossible value makes the game apply its own quality settings again this frame.
                    __instance.appliedShaderQuality = (ShaderQualities)(-1);
                }
                applied = BlurQuality.Vanilla;
                return;
            }

            // Keep the game from changing the blur back when it notices the shader quality.
            GameManager gm = GameManager.UnsafeInstance;
            if (gm)
                __instance.appliedShaderQuality = gm.gameSettings.shaderQuality;
            if (applied == quality)
                return;
            applied = quality;

            if (quality == BlurQuality.Off)
            {
                if (background.lightBlur)
                    background.lightBlur.enabled = false;
                return;
            }
            (int height, int passes) = quality switch
            {
                BlurQuality.Medium => (720, 4),
                BlurQuality.High => (1080, 6),
                _ => (1440, 8),
            };
            if (background.lightBlur)
                background.lightBlur.enabled = true;
            background.RenderTextureHeight = height;
            background.PassGroupCount = passes;
            Restart(background);
        }

        /// <summary>Re-enabling makes the background rebuild its render texture at the new size.</summary>
        private static void Restart(LightBlurredBackground background)
        {
            background.enabled = false;
            background.enabled = true;
        }
    }

    /// <summary>No vignette: hides the dark vignette around Hornet.</summary>
    [HarmonyPatch]
    internal static class Vignette
    {
        public static void Apply()
        {
            HeroController hero = HeroController.instance;
            if (!hero)
                return;
            bool show = !Settings.NoVignette.Value;
            if (hero.vignette)
                hero.vignette.enabled = show;
            Transform child = hero.transform.Find("Vignette");
            if (child)
                child.gameObject.SetActive(show);
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(HeroController), nameof(HeroController.Start))]
        private static void StartPostfix() => Apply();

        [HarmonyPostfix]
        [HarmonyPatch(typeof(HeroController), nameof(HeroController.Respawn))]
        private static void RespawnPostfix() => Apply();
    }

    /// <summary>No flashes: white sprite flashes, the bench flash, hit bursts and the skill prompt glow.</summary>
    [HarmonyPatch]
    internal static class NoFlashes
    {
        private static readonly string[] RecycledFlashes = { "ThreadedEnemy Hit Pt(Clone)", "standard_health_hit(Clone)", "Bind_Fail_Burst(Clone)" };
        private static readonly string[] FadedFlashes = { "White Flash R(Clone)", "White Flash" };

        private static bool On => Settings.NoFlashes.Value;

        [HarmonyPrefix]
        [HarmonyPatch(typeof(SpriteFlash), nameof(SpriteFlash.flashBenchRest))]
        private static bool BenchPrefix() => !On;

        [HarmonyPrefix]
        [HarmonyPatch(typeof(SpriteFlash), nameof(SpriteFlash.Flash), typeof(SpriteFlash.FlashConfig))]
        private static bool FlashConfigPrefix() => !On;

        [HarmonyPrefix]
        [HarmonyPatch(typeof(SpriteFlash), nameof(SpriteFlash.Flash), typeof(Color), typeof(float), typeof(float), typeof(float),
            typeof(float), typeof(float), typeof(bool), typeof(int), typeof(int), typeof(bool))]
        private static bool FlashColourPrefix() => !On;

        [HarmonyPrefix]
        [HarmonyPatch(typeof(ToolItemSkill), nameof(ToolItemSkill.PromptGlowSprite), MethodType.Getter)]
        private static bool PromptGlowPrefix(ref Sprite __result)
        {
            if (!On)
                return true;
            __result = null;
            return false;
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(AutoRecycleSelf), nameof(AutoRecycleSelf.Awake))]
        private static bool RecyclePrefix(AutoRecycleSelf __instance) => Keep(__instance, RecycledFlashes);

        [HarmonyPrefix]
        [HarmonyPatch(typeof(SimpleSpriteFade), nameof(SimpleSpriteFade.Awake))]
        private static bool FadePrefix(SimpleSpriteFade __instance) => Keep(__instance, FadedFlashes);

        private static bool Keep(Component component, string[] names)
        {
            if (!On || !names.Contains(component.gameObject.name, StringComparer.Ordinal))
                return true;
            UnityEngine.Object.Destroy(component.gameObject);
            return false;
        }
    }
}
