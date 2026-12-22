using System.Collections.Generic;
using System.Globalization;
using GlobalSettings;
using BepInEx.Configuration;
using Silksong.ModMenu.Elements;
using Silksong.ModMenu.Models;
using Silksong.ModMenu.Plugin;
using Silksong.ModMenu.Screens;
using TeamCherry.Localization;

namespace Spool
{
    /// <summary>
    /// Builds the "Mods > Spool" menu. Texts come from languages/*.json (loaded by I18N into the sheet
    /// "Mods.&lt;plugin GUID&gt;"); the key of a setting is SECTION_KEY with dots turned into underscores.
    /// </summary>
    internal static class Menu
    {
        private static LocalizedText L(string key) => new LocalisedString(SpoolPlugin.LanguageSheet, key);

        private static string KeyOf(ConfigEntryBase entry) =>
            (entry.Definition.Section + "_" + entry.Definition.Key).Replace('.', '_').ToUpperInvariant();

        public static AbstractMenuScreen Build()
        {
            shown.Clear();
            Dependents.Clear();
            // Equippable tools first, then refund/replenish, then unlockables (user order, 2026-12-13).
            var tools = Screen("SCREEN_TOOLS",
                ToolButton(Screen("SCREEN_COMPASS",
                    Toggle(Settings.CompassFree),
                    Toggle(Settings.CompassAutoEquip),
                    Toggle(Settings.CompassWithoutOwning)),
                    () => Gameplay.CompassTool),
                ToolButton(Screen("SCREEN_BROOCH",
                    Toggle(Settings.BroochFree),
                    Toggle(Settings.BroochAutoEquip),
                    Toggle(Settings.BroochWithoutOwning),
                    Toggle(Settings.BroochShellShards),
                    Toggle(Settings.BroochAutoPickup)),
                    () => MenuIcons.Tool(Tools.RosaryMagnetName, "Magnetite Brooch")),
                ToolButton(Screen("SCREEN_LONGCLAW",
                    Toggle(Settings.LongclawAutoEquip),
                    Toggle(Settings.LongclawWithoutOwning),
                    FloatSlider(Settings.LongclawRange, 1f, 2.5f, 0.05f, "x{0:0.00}")),
                    () => Gameplay.LongNeedleTool),
                ToolButton(Screen("SCREEN_ANKLETS",
                    Toggle(Settings.AnkletsAutoEquip),
                    Toggle(Settings.AnkletsWithoutOwning),
                    Toggle(Settings.AnkletsNoSilk)),
                    () => Gameplay.SprintmasterTool),
                ToolButton(Screen("SCREEN_SCUTTLEBRACE",
                    Toggle(Settings.ScuttlebraceFree),
                    Toggle(Settings.ScuttlebraceAutoEquip),
                    Toggle(Settings.ScuttlebraceWithoutOwning)),
                    () => Gameplay.ScuttleCharmTool),
                ToolButton(Screen("SCREEN_INJECTOR_BAND",
                    Toggle(Settings.InjectorBandAutoEquip),
                    Toggle(Settings.InjectorBandWithoutOwning)),
                    () => MenuIcons.Tool(Tools.InjectorBandName, "Injector Band")),
                ToolButton(Screen("SCREEN_WREATH",
                    Toggle(Settings.WreathAutoEquip),
                    Toggle(Settings.WreathWithoutOwning),
                    Toggle(Settings.WreathNoDecay)),
                    () => Gameplay.MaggotCharm),
                ToolButton(Screen("SCREEN_FLEA_BREW",
                    Toggle(Settings.FleaBrewLonger),
                    Sub(FloatSlider(Settings.FleaBrewSeconds, 5f, 300f, 5f, "{0:0} s"), () => Settings.FleaBrewLonger.Value),
                    Toggle(Settings.FleaBrewNoFlash)),
                    () => MenuIcons.Tool(Tools.FleaBrewName, "Flea Brew")),
                ToolButton(Screen("SCREEN_FLINTSLATE",
                    Toggle(Settings.FlintslateLonger),
                    Sub(FloatSlider(Settings.FlintslateSeconds, 5f, 300f, 5f, "{0:0} s"), () => Settings.FlintslateLonger.Value),
                    Toggle(Settings.FlintslateNoFlash)),
                    () => MenuIcons.Tool(Tools.FlintslateName, "Flintslate")),
                Toggle(Settings.ThrowWhileSprinting),
                Button(Screen("SCREEN_REFUND",
                    Toggle(Settings.RefundOnDeath),
                    Toggle(Settings.ReplenishEnabled),
                    Sub(FloatSlider(Settings.ReplenishIdleSeconds, 5f, 120f, 5f, "{0:0} s"), () => Settings.ReplenishEnabled.Value),
                    Sub(Choice(Settings.ReplenishCostMode,
                        (ReplenishCost.Free, "CHOICE_FREE"),
                        (ReplenishCost.ShellShards, "CHOICE_SHELL_SHARDS")), () => Settings.ReplenishEnabled.Value),
                    Sub(Choice(Settings.ReplenishAmountMode,
                        (ReplenishAmount.Percentage, "CHOICE_PERCENTAGE"),
                        (ReplenishAmount.AllAtOnce, "CHOICE_ALL_AT_ONCE")), () => Settings.ReplenishEnabled.Value),
                    Sub(IntSlider(Settings.ReplenishPercent, 5, 100, 5, "{0}%"),
                        () => Settings.ReplenishEnabled.Value && Settings.ReplenishAmountMode.Value == ReplenishAmount.Percentage),
                    Sub(FloatSlider(Settings.ReplenishInterval, 1f, 30f, 1f, "{0:0} s"), () => Settings.ReplenishEnabled.Value))),
                Button(Screen("SCREEN_UNLOCKABLE",
                    Toggle(Settings.UnlockSilkshots),
                    Toggle(Settings.UnlockPurseOrSatchel),
                    Toggle(Settings.UnlockCurveclaw),
                    Toggle(Settings.UnlockDruidsEye),
                    Toggle(Settings.UnlockClawMirror),
                    Toggle(Settings.UnlockSnareSetter),
                    Toggle(Settings.UnlockNeedlePhial))));

            var crests = Screen("SCREEN_CRESTS",
                FloatSlider(Settings.WitchBindSize, 1f, 3f, 0.02f, "x{0:0.00}"),
                FloatSlider(Settings.WitchBindSizeLongclaw, 1f, 3f, 0.02f, "x{0:0.00}"),
                Toggle(Settings.AnyColourSlots),
                Toggle(Settings.CritAllCrests),
                Sub(FloatSlider(Settings.CritChanceBonus, 0f, 1f, 0.05f, "+{0:0%}"), () => Settings.CritAllCrests.Value),
                PogoSlider(),
                Toggle(Settings.ShamanDiveBind));

            // Bind, silk and masks in one place (user request 2026-12-13): binding heals and costs silk.
            System.Func<bool> suture = () => Settings.BindSuture.Value;
            var healing = Screen("SCREEN_HEALING",
                Header("SCREEN_BIND"),
                Toggle(Settings.BindFullHeal),
                Sub(IntSlider(Settings.BindExtraMasks, 0, 10, 1, "+{0}"), () => Settings.BindFullHeal.Value),
                IntSlider(Settings.BindSilkCost, 1, 9, 1, "{0}"),
                Toggle(Settings.BindSuture),
                Sub(Choice(Settings.SutureMultibind,
                    (MultibindSplit.OneOneTwo, "CHOICE_ONE_ONE_TWO"),
                    (MultibindSplit.OneTwoOne, "CHOICE_ONE_TWO_ONE")), suture),
                Sub(Toggle(Settings.SutureWitch), suture),
                Sub(Toggle(Settings.SutureBeast), suture),
                Sub(Toggle(Settings.SutureShaman), suture),
                Sub(Toggle(Settings.SutureMaggot), suture),
                Sub(Toggle(Settings.SutureLifeblood), suture),
                Header("SCREEN_SILK"),
                IntSlider(Settings.SilkPerHit, 1, 5, 1, "{0}"),
                IntSlider(Settings.ExtraSilkHearts, 0, 10, 1, "+{0}"),
                IntSlider(Settings.NeedleParrySilk, 0, 9, 1, "{0}"),
                Choice(Settings.CrossStitchMode,
                    (CrossStitchRefund.Off, "CHOICE_OFF"),
                    (CrossStitchRefund.OnSuccess, "CHOICE_ON_SUCCESS"),
                    (CrossStitchRefund.OnFail, "CHOICE_ON_FAIL")),
                Sub(IntSlider(Settings.CrossStitchSilk, 1, 9, 1, "{0}"), () => Settings.CrossStitchMode.Value != CrossStitchRefund.Off),
                Toggle(Settings.ClawlineNoSilk),
                Header("SCREEN_MASKS"),
                Toggle(Settings.MaskRegen),
                Sub(FloatSlider(Settings.MaskRegenDelay, 5f, 120f, 5f, "{0:0} s"), () => Settings.MaskRegen.Value),
                Sub(FloatSlider(Settings.MaskRegenInterval, 1f, 60f, 1f, "{0:0} s"), () => Settings.MaskRegen.Value),
                Toggle(Settings.NoDoubleDamage));

            // Few options each, so rosaries and shards are groups on one screen (user request 2026-12-13).
            var collectibles = Screen("SCREEN_COLLECTIBLES",
                IconHeader("SCREEN_ROSARIES", "I_rosary_icon_clean"),
                FloatSlider(Settings.RosaryMultiplier, 1f, 10f, 0.1f, "x{0:0.0}"),
                Toggle(Settings.RosariesNeverLost),
                Sub(IntSlider(Settings.RosariesKeepPercent, 1, 100, 1, "{0}%"), () => Settings.RosariesNeverLost.Value),
                Sub(Choice(Settings.CocoonPlacement,
                    (CocoonLocation.PreviousDeath, "CHOICE_PREVIOUS_DEATH"),
                    (CocoonLocation.LastDeath, "CHOICE_LAST_DEATH"),
                    (CocoonLocation.NearRespawn, "CHOICE_NEAR_RESPAWN")), () => Settings.RosariesNeverLost.Value),
                Toggle(Settings.EnemyRosaries),
                Sub(IntSlider(Settings.HealthPerRosary, 1, 50, 1, "{0}"), () => Settings.EnemyRosaries.Value),
                IconHeader("SCREEN_SHARDS", "Shell_shard_icon"),
                FloatSlider(Settings.ShardMultiplier, 1f, 10f, 0.1f, "x{0:0.0}"),
                Toggle(Settings.ShardsUncapped),
                Toggle(Settings.EnemyShards),
                Sub(IntSlider(Settings.HealthPerShard, 1, 50, 1, "{0}"), () => Settings.EnemyShards.Value));

            var festival = Screen("SCREEN_FLEA_FESTIVAL",
                FloatSlider(Settings.JuggleScore, 0.1f, 3f, 0.1f, "x{0:0.0}"),
                FloatSlider(Settings.BounceScore, 0.1f, 3f, 0.1f, "x{0:0.0}"),
                FloatSlider(Settings.DodgeScore, 0.1f, 3f, 0.1f, "x{0:0.0}"),
                FloatSlider(Settings.JuggleSpeed, 0.25f, 3f, 0.05f, "x{0:0.00}"),
                FloatSlider(Settings.BounceSpeed, 0.25f, 3f, 0.05f, "x{0:0.00}"),
                FloatSlider(Settings.DodgeSpeed, 0.25f, 3f, 0.05f, "x{0:0.00}"));

            // Journal options and the Flea Festival live under Wishes (user request 2026-12-13).
            var wishes = Screen("SCREEN_WISHES",
                Toggle(Settings.DeliveryNoDamage),
                Toggle(Settings.DeliveryNoTimer),
                Choice(Settings.QuestMode,
                    (QuestHelp.Off, "CHOICE_OFF"),
                    (QuestHelp.AutoComplete, "CHOICE_AUTO_COMPLETE"),
                    (QuestHelp.OnePickup, "CHOICE_ONE_PICKUP"),
                    (QuestHelp.Multiplier, "CHOICE_MULTIPLIER")),
                Sub(IntSlider(Settings.QuestMultiplier, 2, 10, 1, "x{0}"), () => Settings.QuestMode.Value == QuestHelp.Multiplier),
                Header("SCREEN_JOURNAL"),
                Toggle(Settings.JournalOneKill),
                Toggle(Settings.FarsightAlways),
                IconButton(festival, "QI_Flea"));

            System.Func<bool> autoMap = () => Settings.MapAutoMapScene.Value;
            var map = Screen("SCREEN_MAP",
                Toggle(Settings.MapAutoMapScene),
                Sub(Toggle(Settings.MapWithoutRegionMap), autoMap),
                Toggle(Settings.MapRevealRoughRegion),
                Sub(Toggle(Settings.MapWithoutQuill), () => Settings.MapAutoMapScene.Value || Settings.MapRevealRoughRegion.Value),
                Toggle(Settings.ShakraAlwaysOnsite));

            System.Func<bool> autoHide = () => Settings.AutoHideHud.Value;
            var hud = Screen("SCREEN_HUD",
                Button(Screen("SCREEN_AUTO_HIDE",
                    Toggle(Settings.AutoHideHud),
                    Sub(FloatSlider(Settings.AutoHideOpacity, 0f, 1f, 0.05f, "{0:0%}"), autoHide),
                    Sub(FloatSlider(Settings.AutoHideFadeSeconds, 0.1f, 3f, 0.1f, "{0:0.0} s"), autoHide),
                    Sub(FloatSlider(Settings.AutoHideLinger, 0f, 30f, 1f, "{0:0} s"), autoHide),
                    Sub(FloatSlider(Settings.AutoHideEnemyDistance, 5f, 100f, 5f, "{0:0}"), autoHide),
                    Sub(IntSlider(Settings.AutoHideHealthPercent, 0, 100, 5, "{0}%"), autoHide),
                    Sub(IntSlider(Settings.AutoHideSilkPercent, 0, 100, 5, "{0}%"), autoHide))),
                Toggle(Settings.RecentItems),
                Sub(IntSlider(Settings.RecentItemsCount, 1, 15, 1, "{0}"), () => Settings.RecentItems.Value));

            var menus = Screen("SCREEN_MENUS",
                Toggle(Settings.ReturnToBench),
                Toggle(Settings.NoSliderStickSnap),
                Toggle(Settings.SkipIntro),
                Toggle(Settings.ExtraSavePages),
                Toggle(Settings.SaveFileManager),
                Button(SavesScreen()));

            var effects = Screen("SCREEN_EFFECTS",
                Choice(Settings.Blur,
                    (BlurQuality.Vanilla, "CHOICE_VANILLA"),
                    (BlurQuality.Off, "CHOICE_OFF"),
                    (BlurQuality.Medium, "CHOICE_MEDIUM"),
                    (BlurQuality.High, "CHOICE_HIGH"),
                    (BlurQuality.VeryHigh, "CHOICE_VERY_HIGH")),
                Toggle(Settings.NoVignette),
                Toggle(Settings.NoFlashes),
                Toggle(Settings.NoWorldRumble));

            var active = ActiveScreen();
            var main = Screen("SCREEN_MAIN", Button(active),
                IconButton(tools, "Inv_0015_tool_pouch_original", "T_Compass"),
                // The crest sprites are dark silhouettes that vanish on the menu; the inventory's crest tab icon reads well.
                IconButton(crests, "Hornet_Inv_pane_icons_0001_crest"),
                IconButton(healing, "Hornet_Spool_Upgrade_Shop_Icon_Heart"),
                IconButton(collectibles, "I_rosary_icon_clean"),
                IconButton(wishes, "QI_gather", "Hornet_Inv_pane_icons_0002_wish"),
                IconButton(map, "I_map", "Hornet_Inv_pane_icons_0000_map"),
                IconButton(hud, "Inv_0029_spell_core"),
                IconButton(menus, "Hornet_icon_0002_R_weaver_record"),
                IconButton(effects, "I_white_flower"));
            Dependents.Watch();
            return main;
        }

        /// <summary>
        /// Save names and moving saves. One name field per slot (only slots with a save are shown), refreshed each time
        /// the screen opens, and a from/to pair with a Move button.
        /// </summary>
        private static AbstractMenuScreen SavesScreen()
        {
            var screen = new ScrollingMenuScreen(L("SCREEN_SAVES"));
            var rows = new List<(int slot, TextInput<string> input, ParserTextModel<string> model)>();
            var moveButton = new TextButton(L("SAVES_MOVE"), L("SAVES_MOVE_DESC"));
            var status = new TextLabel(string.Empty);
            bool loading = false;

            screen.Add(IntSlider(Settings.MoveFrom, 1, SaveManager.MaxSlot, 1, "{0}"));
            screen.Add(IntSlider(Settings.MoveTo, 1, SaveManager.MaxSlot, 1, "{0}"));
            screen.Add(moveButton);
            screen.Add(status);
            for (int i = 1; i <= SaveManager.MaxSlot; i++)
            {
                int slot = i;
                var model = TextModels.ForStrings();
                var input = new TextInput<string>(
                    string.Format(Language.Get("SAVES_SLOT", SpoolPlugin.LanguageSheet), slot), model, L("SAVES_SLOT_DESC"));
                model.OnValueChanged += value =>
                {
                    if (!loading)
                        SaveManager.SetName(slot, value);
                };
                rows.Add((slot, input, model));
                screen.Add(input);
            }

            void Refresh()
            {
                loading = true;
                foreach (var (slot, input, model) in rows)
                {
                    bool exists = SaveManager.Exists(slot);
                    input.Visibility.VisibleSelf = exists;
                    if (exists)
                        model.SetValue(SaveManager.GetName(slot));
                }
                loading = false;
                moveButton.Interactable = SaveManager.InMenu;
                status.Text.text = SaveManager.InMenu ? string.Empty : Language.Get("SAVES_IN_GAME", SpoolPlugin.LanguageSheet);
            }

            moveButton.OnSubmit = () =>
            {
                bool ok = SaveManager.Swap(Settings.MoveFrom.Value, Settings.MoveTo.Value);
                Refresh();
                status.Text.text = Language.Get(ok ? "SAVES_MOVED" : "SAVES_MOVE_FAILED", SpoolPlugin.LanguageSheet);
            };
            screen.OnShow += _ => Refresh();
            return screen;
        }

        /// <summary>A setting shown in the menu: its entry, the screen it sits on and how its value reads.</summary>
        private sealed class Shown
        {
            public ConfigEntryBase Entry;
            public MenuElement Element;
            public string ScreenKey;
            public System.Func<string> Value;
        }

        private static readonly List<Shown> shown = new List<Shown>();

        private static string Tr(string key) => Language.Get(key, SpoolPlugin.LanguageSheet);

        private static void Register(MenuElement element, ConfigEntryBase entry, System.Func<string> value) =>
            shown.Add(new Shown { Element = element, Entry = entry, Value = value });

        /// <summary>
        /// "Active features": every setting that differs from its default, grouped by the screen it is on. One label
        /// per setting is made up front and shown or hidden each time the screen opens.
        /// </summary>
        private static AbstractMenuScreen ActiveScreen()
        {
            var screen = new ScrollingMenuScreen(L("SCREEN_ACTIVE"));
            var none = new TextLabel(L("ACTIVE_NONE"));
            screen.Add(none);
            var rows = new List<(Shown item, TextButton label)>();
            foreach (Shown item in shown)
            {
                if (item.ScreenKey == null)
                    continue;
                // Buttons rather than labels: the scroll pane only follows the selected element.
                var label = new TextButton(string.Empty);
                rows.Add((item, label));
                screen.Add(label);
            }
            screen.OnShow += _ =>
            {
                bool any = false;
                foreach (var (item, label) in rows)
                {
                    bool changed = !Equals(item.Entry.BoxedValue, item.Entry.DefaultValue);
                    label.Visibility.VisibleSelf = changed;
                    if (!changed)
                        continue;
                    any = true;
                    string text = Tr(item.ScreenKey) + " › " + Tr(KeyOf(item.Entry));
                    string value = item.Value();
                    label.ButtonText.text = value == null ? text : text + ": " + value;
                }
                none.Visibility.VisibleSelf = !any;
            };
            return screen;
        }

        private static AbstractMenuScreen Screen(string titleKey, params MenuElement[] elements)
        {
            foreach (Shown item in shown)
                if (item.ScreenKey == null && System.Array.IndexOf(elements, item.Element) >= 0)
                    item.ScreenKey = titleKey;
            var screen = new ScrollingMenuScreen(L(titleKey));
            screen.AddRange(elements);
            return screen;
        }

        private static MenuElement Button(AbstractMenuScreen screen) => new TextButton(screen);

        private static MenuElement PogoSlider()
        {
            // 1/45 per step, so every step is one degree and the vanilla 60° (1/3) is reachable.
            MenuElement element = FloatSlider(Settings.PogoAngle, 0f, 1f, 1f / 45f,
                v => string.Format(CultureInfo.InvariantCulture, "{0:0%} {1:0}°", v, WidePogo.ZoneDegrees(v)));
            PogoPreview.Attach(element);
            return element;
        }

        private static MenuElement IconButton(AbstractMenuScreen screen, params string[] sprites) =>
            IconButton(screen, null, sprites);

        private static MenuElement IconButton(AbstractMenuScreen screen, System.Func<UnityEngine.Sprite> first, params string[] sprites)
        {
            var button = new TextButton(screen);
            MenuIcons.Attach(button.ButtonText, () => (first != null ? first() : null) ?? MenuIcons.Named(sprites));
            return button;
        }

        private static MenuElement IconHeader(string key, params string[] sprites)
        {
            var label = new TextLabel(L(key));
            MenuIcons.Attach(label.Text, () => MenuIcons.Named(sprites));
            return label;
        }

        /// <summary>A group title inside a screen (e.g. "Bind" inside Healing).</summary>
        private static MenuElement Header(string key) => new TextLabel(L(key));

        /// <summary>
        /// A sub-option: indented under the option above it and locked (greyed, unchangeable) while that option is off.
        /// </summary>
        private static MenuElement Sub(MenuElement element, System.Func<bool> enabled)
        {
            Dependents.Add(element, enabled);
            return element;
        }

        private static MenuElement ToolButton(AbstractMenuScreen screen, System.Func<ToolItem> tool) =>
            MenuIcons.WithToolIcon(new TextButton(screen), () => MenuIcons.Safe(tool));

        private static MenuElement Toggle(ConfigEntry<bool> entry)
        {
            string key = KeyOf(entry);
            var element = new ChoiceElement<bool>(L(key), ChoiceModels.ForBool(), L(key + "_DESC"));
            element.SynchronizeWith(entry);
            Register(element, entry, () => null);
            return element;
        }

        private static MenuElement Choice<T>(ConfigEntry<T> entry, params (T value, string key)[] values)
        {
            string key = KeyOf(entry);
            var list = new List<(T, LocalizedText)>();
            foreach (var (value, valueKey) in values)
                list.Add((value, L(valueKey)));
            var element = new ChoiceElement<T>(L(key), ChoiceModels.ForLocalizedValues(list), L(key + "_DESC"));
            element.SynchronizeWith(entry);
            Register(element, entry, () =>
            {
                foreach (var (value, valueKey) in values)
                    if (Equals(value, entry.Value))
                        return Tr(valueKey);
                return entry.Value.ToString();
            });
            return element;
        }

        private static MenuElement FloatSlider(ConfigEntry<float> entry, float min, float max, float step, string format) =>
            FloatSlider(entry, min, max, step, v => string.Format(CultureInfo.InvariantCulture, format, v));

        private static MenuElement FloatSlider(ConfigEntry<float> entry, float min, float max, float step, System.Func<float, string> display)
        {
            int ticks = (int)System.Math.Round((max - min) / step) + 1;
            var model = new LinearFloatSliderModel(min, max, ticks)
            {
                DisplayFn = (_, value) => display(value),
            };
            var element = new SliderElement<float>(L(KeyOf(entry)), model);
            NoWrap(element.ValueText);
            element.SynchronizeWith(entry);
            Register(element, entry, () => display(entry.Value));
            return element;
        }

        /// The value box is narrow; without this "x1.25" wraps its last digit onto a second line drawn over the first.
        private static void NoWrap(UnityEngine.UI.Text text)
        {
            text.horizontalOverflow = UnityEngine.HorizontalWrapMode.Overflow;
            text.verticalOverflow = UnityEngine.VerticalWrapMode.Overflow;
            // Right-aligned values grow left into the slider bar ("33% 60°"); start them just right of the bar.
            text.gameObject.AddComponent<SliderValueAlign>();
        }

        private static MenuElement IntSlider(ConfigEntry<int> entry, int min, int max, int step, string format)
        {
            var values = new List<(int, string)>();
            for (int v = min; v <= max; v += step)
                values.Add((v, string.Format(CultureInfo.InvariantCulture, format, v)));
            var model = SliderModels.ForNamedValues(values);
            var element = new SliderElement<int>(L(KeyOf(entry)), model);
            NoWrap(element.ValueText);
            element.SynchronizeWith(entry);
            Register(element, entry, () => string.Format(CultureInfo.InvariantCulture, format, entry.Value));
            return element;
        }
    }
}
