using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Silksong.ModMenu.Plugin;
using Silksong.ModMenu.Screens;


namespace Spool
{
    [BepInPlugin(PluginGUID, PluginName, PluginVersion)]
    [BepInDependency("org.silksong-modding.modmenu")]
    [BepInDependency("org.silksong-modding.i18n")]
    public class SpoolPlugin : BaseUnityPlugin, IModMenuCustomMenu
    {
        public const string PluginGUID = "com.elevated.Spool";
        public const string PluginName = "Spool";
        public const string PluginVersion = "1.0.0";

        /// <summary>I18N loads languages/*.json into this sheet.</summary>
        public const string LanguageSheet = "Mods." + PluginGUID;

        internal static ManualLogSource Log;
        internal static BepInEx.Configuration.ConfigFile ConfigFile;

        private void Awake()
        {
            Log = Logger;
            ConfigFile = Config;
            Settings.Bind(Config);
            Settings.Changed += AutoEquip.Refresh;
            Settings.Changed += Longclaw.ApplyRange;
            Settings.Changed += Vignette.Apply;
            Settings.Changed += ShamanDive.Refresh;
            Settings.Changed += ShamanDive.ApplyDescription;
            Settings.Changed += ToolBuffs.Refresh;
            Settings.Changed += Farsight.Apply;
            Settings.Changed += EasyQuests.ApplyAutoComplete;
            var harmony = new Harmony(PluginGUID);
            harmony.PatchAll(typeof(SpoolPlugin).Assembly);
            FleaFestival.Init(harmony);
            ReturnToBench.Init();
            gameObject.AddComponent<Hud.AutoHideHud>();
            Hud.RecentItems.Init();
            Settings.Changed += Hud.RecentItems.Refresh;
            Log.LogInfo($"{PluginName} {PluginVersion} loaded");
        }

        private void Update()
        {
            ToolReplenish.Tick();
            MaskRegen.Tick();
            CrossStitch.Tick();
            BindCost.Tick();
            ReturnToBench.Tick();
            ExtraSaves.Tick();
        }

        public AbstractMenuScreen BuildCustomMenu() => Menu.Build();
    }
}
