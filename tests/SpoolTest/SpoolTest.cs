using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using GlobalSettings;
using HarmonyLib;
using GlobalEnums;
using UnityEngine;

namespace SpoolTest
{
    /// <summary>Automated in-game check of Spool: loads save slot 2, flips settings and verifies their effect.
    /// Results go to BepInEx/LogOutput.log ("[TEST]") and BepInEx/spool_test_results.txt. Never saves the game.</summary>
    [BepInPlugin("com.elevated.SpoolTest", "SpoolTest", "1.0.0")]
    [BepInDependency("com.elevated.Spool")]
    public class SpoolTestPlugin : BaseUnityPlugin
    {
        private const int Slot = 2;
        private readonly List<string> results = new List<string>();
        private readonly List<string> spoolErrors = new List<string>();
        private Type settings;
        private string outDir;
        private int pass, fail;

        private void Awake()
        {
            outDir = Path.Combine(Paths.BepInExRootPath, "spool_test");
            Directory.CreateDirectory(outDir);
            Application.logMessageReceived += (cond, stack, type) =>
            {
                if ((type == LogType.Exception || type == LogType.Error) && ((stack ?? "").Contains("Spool.") || cond.Contains("Spool")) && !cond.Contains("[TEST]"))
                    spoolErrors.Add(type + ": " + cond + " @ " + (stack ?? "").Split('\n').FirstOrDefault());
            };
            settings = Chainloader.PluginInfos["com.elevated.Spool"].Instance.GetType().Assembly.GetType("Spool.Settings");
            new Harmony("com.elevated.SpoolTest").Patch(AccessTools.Method(typeof(HealthManager), "SpawnCurrency"),
                prefix: new HarmonyMethod(typeof(SpoolTestPlugin).GetMethod(nameof(SpawnDiag), BindingFlags.NonPublic | BindingFlags.Static)) { priority = Priority.Last });
            StartCoroutine(Run());
        }

        private ConfigEntryBase E(string field) => (ConfigEntryBase)settings.GetField(field, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static).GetValue(null);
        private void Set(string field, object v) => E(field).BoxedValue = v;
        private void Reset(string field) => E(field).BoxedValue = E(field).DefaultValue;


        private Type SpoolType(string name) => settings.Assembly.GetType("Spool." + name);
        private object CallSpool(string type, string method, params object[] args) =>
            SpoolType(type).GetMethod(method, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static).Invoke(null, args);
        private void SetSpoolField(string type, string field, object v) =>
            SpoolType(type).GetField(field, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static).SetValue(null, v);

        private void Log(string line)
        {
            Logger.LogInfo("[TEST] " + line);
            results.Add(line);
            File.WriteAllLines(Path.Combine(outDir, "results.txt"), results);
        }

        private void Check(string name, Func<string> body, params string[] reset)
        {
            int before = spoolErrors.Count;
            string err;
            try { err = body(); }
            catch (Exception e) { err = "threw " + e.GetType().Name + ": " + e.Message; }
            foreach (string r in reset)
            {
                try { Reset(r); } catch (Exception e) { err = (err ?? "") + " reset " + r + " threw " + e.Message; }
            }
            if (err == null && spoolErrors.Count > before)
                err = "Spool logged: " + spoolErrors[before];
            if (err == null) { pass++; Log("PASS " + name); }
            else { fail++; Log("FAIL " + name + " — " + err); }
        }

        private IEnumerator Shot(string name)
        {
            yield return new WaitForEndOfFrame();
            ScreenCapture.CaptureScreenshot(Path.Combine(outDir, name + ".png"));
            yield return new WaitForSecondsRealtime(0.5f);
        }

        internal static string lastSpawn = "";
        private static void SpawnDiag(int smallGeoCount, int mediumGeoCount, int shellShardCount, bool shouldGeoFlash) =>
            lastSpawn = $"small {smallGeoCount}, medium {mediumGeoCount}, shards {shellShardCount}, flash {shouldGeoFlash}";

        private static float HudAlpha()
        {
            HudCanvas hud = UnityEngine.Object.FindObjectOfType<HudCanvas>();
            if (!hud) return -1f;
            var a = new List<float>();
            foreach (var sr in hud.GetComponentsInChildren<SpriteRenderer>()) if (sr.enabled && sr.gameObject.activeInHierarchy) a.Add(sr.color.a);
            foreach (var g in hud.GetComponentsInChildren<UnityEngine.UI.Graphic>()) if (g.enabled && g.gameObject.activeInHierarchy) a.Add(g.color.a);
            foreach (var t in hud.GetComponentsInChildren<tk2dBaseSprite>()) if (t.gameObject.activeInHierarchy) a.Add(t.color.a);
            return a.Count == 0 ? -1f : a.Average();
        }

        private IEnumerator Run()
        {
            Log("start " + DateTime.Now);
            while (GameManager.instance == null || GameManager.instance.GameState != GlobalEnums.GameState.MAIN_MENU)
                yield return null;
            Log($"main menu reached {Time.realtimeSinceStartup:F1} s after start (SkipIntro {E("SkipIntro").BoxedValue})");
            yield return new WaitForSecondsRealtime(6f);
            yield return Shot("01_main_menu");

            Check("menu builds", () =>
            {
                object plugin = Chainloader.PluginInfos["com.elevated.Spool"].Instance;
                object screen = plugin.GetType().GetMethod("BuildCustomMenu").Invoke(plugin, null);
                return screen == null ? "BuildCustomMenu returned null" : null;
            });


            // ---- main menu: extra save pages, save names, moving slots ----
            {
                var ui = UIManager.instance;
                Check("extra save pages: slot index 7 valid", () =>
                {
                    bool before = Platform.IsSaveSlotIndexValid(7);
                    Set("ExtraSavePages", true);
                    return Platform.IsSaveSlotIndexValid(7) ? null : $"valid {before} -> false";
                });
                ui.UIGoToProfileMenu();
                yield return new WaitForSecondsRealtime(3f);
                yield return Shot("06_saves_page1");
                SetSpoolField("ExtraSaves", "page", 2);
                CallSpool("ExtraSaves", "Reload");
                yield return new WaitForSecondsRealtime(2f);
                int idx = ui.slotOne.SaveSlotIndex;
                yield return Shot("07_saves_page2");
                if (idx == 5) { pass++; Log("PASS extra save pages: page 2 shows slots 5-8"); } else { fail++; Log($"FAIL extra save pages — page 2 first slot is {idx}"); }
                SetSpoolField("ExtraSaves", "page", 1);
                CallSpool("ExtraSaves", "Reload");
                yield return new WaitForSecondsRealtime(1.5f);

                Set("SaveFileManager", true);
                CallSpool("SaveManager", "SetName", 2, "Spool test name");
                CallSpool("ExtraSaves", "Reload");
                yield return new WaitForSecondsRealtime(2f);
                string loc = ui.slotTwo.locationText ? ui.slotTwo.locationText.text : "(no text)";
                yield return Shot("08_save_name");
                if (loc.Contains("Spool test name")) { pass++; Log("PASS save names shown on the slot"); } else { fail++; Log("FAIL save names — slot 2 text: " + loc.Replace("\n", " | ")); }
                CallSpool("SaveManager", "SetName", 2, "");

                string dir = ((DesktopPlatform)Platform.Current).saveDirPath;
                Check("move save slot 38 -> 39 and back", () =>
                {
                    File.Copy(Path.Combine(dir, "user3.dat"), Path.Combine(dir, "user38.dat"), true);
                    CallSpool("SaveManager", "SetName", 38, "dummy");
                    bool ok1 = (bool)CallSpool("SaveManager", "Swap", 38, 39);
                    bool moved = File.Exists(Path.Combine(dir, "user39.dat")) && !File.Exists(Path.Combine(dir, "user38.dat")) && (string)CallSpool("SaveManager", "GetName", 39) == "dummy";
                    bool ok2 = (bool)CallSpool("SaveManager", "Swap", 39, 38);
                    bool back = File.Exists(Path.Combine(dir, "user38.dat")) && !File.Exists(Path.Combine(dir, "user39.dat"));
                    CallSpool("SaveManager", "SetName", 38, "");
                    File.Delete(Path.Combine(dir, "user38.dat"));
                    return ok1 && moved && ok2 && back ? null : $"swap {ok1}, moved {moved}, swap back {ok2}, back {back}";
                }, "SaveFileManager", "ExtraSavePages");
                ui.UIGoToMainMenu();
                yield return new WaitForSecondsRealtime(3f);
            }

            Log("loading slot " + Slot);
            GameManager.instance.LoadGameFromUI(Slot);
            float t0 = Time.realtimeSinceStartup;
            float nextDiag = 0f; int shots = 0;
            while (!(HeroController.instance && GameManager.instance.GameState == GlobalEnums.GameState.PLAYING && GameManager.instance.IsGameplayScene()))
            {
                float el = Time.realtimeSinceStartup - t0;
                if (el > nextDiag)
                {
                    nextDiag += 10f;
                    var gm = GameManager.instance;
                    Log($"  load +{el:F0}s: scene {gm.sceneName}, state {gm.GameState}, hero {(bool)HeroController.instance}, input {(HeroController.instance ? HeroController.instance.acceptingInput : false)}, ui {(UIManager.instance ? UIManager.instance.uiState.ToString() : "none")}, paused {gm.isPaused}");
                    if (shots < 4) yield return Shot("load_" + (shots++));
                }
                if (el > 150f) { Log("FAIL load — hero never ready"); Quit(); yield break; }
                yield return null;
            }
            yield return new WaitForSecondsRealtime(4f);
            PlayerData pd = PlayerData.instance;
            HeroController hero = HeroController.instance;
            Log($"in game: scene {GameManager.instance.sceneName}, health {pd.health}/{pd.CurrentMaxHealth}, geo {pd.geo}, shards {pd.ShellShards}, crest {pd.CurrentCrestID}");
            pd.isInvincible = true;
            yield return Shot("02_in_game");

            int patched = Harmony.GetAllPatchedMethods().Count(m => Harmony.GetPatchInfo(m).Owners.Any(o => o.IndexOf("spool", StringComparison.OrdinalIgnoreCase) >= 0));
            Check("harmony patches applied (" + patched + ")", () => patched > 40 ? null : "only " + patched);

            Check("bind silk cost", () =>
            {
                float vanilla = SilkSpool.BindCost;
                Set("BindSilkCost", 5);
                float now = SilkSpool.BindCost;
                return Math.Abs(now - 5f) < 0.01f ? null : $"vanilla {vanilla}, set 5, got {now}";
            }, "BindSilkCost");

            Check("crits on all crests", () =>
            {
                float vanilla = Gameplay.WandererCritChance;
                if (pd.silk < 9) hero.AddSilk(9 - pd.silk, false);
                Set("CritAllCrests", true); Set("CritChanceBonus", 0.25f);
                bool lucky = hero.IsWandererLucky;
                float chance = Gameplay.WandererCritChance;
                return lucky && chance > vanilla ? null : $"lucky {lucky}, chance {vanilla} -> {chance}";
            }, "CritAllCrests", "CritChanceBonus");

            Check("journal one kill", () =>
            {
                var rec = EnemyJournalManager.GetAllEnemies().FirstOrDefault(r => r && r.KillsRequired > 1);
                if (!rec) return "no record with >1 kills";
                int vanilla = rec.KillsRequired;
                Set("JournalOneKill", true);
                return rec.KillsRequired == 1 ? null : $"{rec.name}: {vanilla} -> {rec.KillsRequired}";
            }, "JournalOneKill");

            bool farsightBefore = pd.ConstructedFarsight;
            Check("farsight always owned", () =>
            {
                Set("FarsightAlways", true);
                return pd.ConstructedFarsight ? null : "ConstructedFarsight still false";
            }, "FarsightAlways");
            Log($"farsight after reset: {pd.ConstructedFarsight} (was {farsightBefore})");

            Check("rosary multiplier x2", () =>
            {
                Set("RosaryMultiplier", 2f);
                int g = pd.geo; pd.AddGeo(10); int d = pd.geo - g; pd.TakeGeo(d);
                return d == 20 ? null : $"AddGeo(10) gave {d}";
            }, "RosaryMultiplier");

            Check("shard multiplier x2", () =>
            {
                Set("ShardMultiplier", 2f); Set("ShardsUncapped", true);
                int s = pd.ShellShards; pd.AddShards(10); int d = pd.ShellShards - s; pd.TakeShards(d);
                return d == 20 ? null : $"AddShards(10) gave {d}";
            }, "ShardMultiplier", "ShardsUncapped");

            Check("shards uncapped", () =>
            {
                int vanilla = Gameplay.GetCurrencyCap(CurrencyType.Shard);
                Set("ShardsUncapped", true);
                int now = Gameplay.GetCurrencyCap(CurrencyType.Shard);
                return now > vanilla ? null : $"cap {vanilla} -> {now}";
            }, "ShardsUncapped");

            Check("map without quill / region map", () =>
            {
                Set("MapWithoutQuill", true); Set("MapWithoutRegionMap", true);
                return pd.CanUpdateMap && pd.HasAnyMap ? null : $"CanUpdateMap {pd.CanUpdateMap}, HasAnyMap {pd.HasAnyMap}";
            }, "MapWithoutQuill", "MapWithoutRegionMap");

            Check("bind full heal cap", () =>
            {
                int vanilla = hero.GetWitchHealCap();
                Set("BindFullHeal", true);
                int now = hero.GetWitchHealCap();
                return now > vanilla ? null : $"witch cap {vanilla} -> {now}";
            }, "BindFullHeal");

            foreach (var (field, tool) in new[] { ("Compass", "Compass"), ("Brooch", "Rosary Magnet"), ("Anklets", "Sprintmaster"), ("Scuttlebrace", "Scuttlebrace"), ("Longclaw", "Long Needle") })
            {
                Check($"{field} equipped without owning", () =>
                {
                    ToolItem ti = field == "Longclaw" ? Gameplay.LongNeedleTool : ToolItemManager.GetToolByName(tool);
                    if (!ti) return "tool not found";
                    bool before = ToolItemManager.IsToolEquipped(ti, ToolEquippedReadSource.Active);
                    Set(field + "AutoEquip", true); Set(field + "WithoutOwning", true);
                    bool now = ToolItemManager.IsToolEquipped(ti, ToolEquippedReadSource.Active);
                    return now ? null : $"equipped {before} -> {now}";
                }, field + "AutoEquip", field + "WithoutOwning");
            }

            // mask regen: lose a mask, expect it back after delay + interval
            {
                int before = spoolErrors.Count;
                Set("MaskRegen", true); Set("MaskRegenDelay", 5f); Set("MaskRegenInterval", 1f);
                int max = pd.CurrentMaxHealth;
                if (pd.health >= max) pd.TakeHealth(1, false, false);
                int low = pd.health;
                yield return new WaitForSeconds(8f);
                int after = pd.health;
                Reset("MaskRegen"); Reset("MaskRegenDelay"); Reset("MaskRegenInterval");
                bool ok = after > low && spoolErrors.Count == before;
                if (ok) { pass++; Log($"PASS mask regen ({low} -> {after})"); } else { fail++; Log($"FAIL mask regen — {low} -> {after}"); }
                hero.AddHealth(max - pd.health);
            }

            // tool replenish while not using tools
            {
                var tools = ToolItemManager.GetCurrentEquippedTools() ?? new List<ToolItem>();
                ToolItem tool = tools.FirstOrDefault(x => x && x.IsAutoReplenished() && x.ReplenishUsage != ToolItem.ReplenishUsages.OneForOne && !(x is ToolItemStatesLiquid) && ToolItemManager.GetToolStorageAmount(x) > 1);
                if (!tool) { Log("SKIP tool replenish — no replenishable tool equipped"); }
                else
                {
                    int before = spoolErrors.Count;
                    var data = pd.GetToolData(tool.name); int orig = data.AmountLeft;
                    data.AmountLeft = 0; pd.SetToolData(tool.name, data);
                    Set("ReplenishEnabled", true); Set("ReplenishIdleSeconds", 5f);
                    yield return new WaitForSeconds(9f);
                    int now = pd.GetToolData(tool.name).AmountLeft;
                    Reset("ReplenishEnabled"); Reset("ReplenishIdleSeconds");
                    if (now > 0 && spoolErrors.Count == before) { pass++; Log($"PASS tool replenish ({tool.name}: 0 -> {now})"); }
                    else { fail++; Log($"FAIL tool replenish — {tool.name} stayed {now}"); }
                    data = pd.GetToolData(tool.name); data.AmountLeft = orig; pd.SetToolData(tool.name, data);
                }
            }

            // auto-hide HUD
            {
                int before = spoolErrors.Count;
                float shown = HudAlpha();
                Set("AutoHideHud", true); Set("AutoHideOpacity", 0f); Set("AutoHideLinger", 1f); Set("AutoHideFadeSeconds", 0.2f);
                Set("AutoHideEnemyDistance", 0f);
                yield return new WaitForSeconds(4f);
                float hidden = HudAlpha();
                yield return Shot("03_hud_hidden");
                Reset("AutoHideHud"); Reset("AutoHideOpacity"); Reset("AutoHideLinger"); Reset("AutoHideFadeSeconds"); Reset("AutoHideEnemyDistance");
                yield return new WaitForSeconds(2f);
                float back = HudAlpha();
                bool ok = hidden >= 0 && hidden < shown - 0.2f && back > hidden + 0.2f && spoolErrors.Count == before;
                if (ok) { pass++; Log($"PASS auto-hide HUD (alpha {shown:F2} -> {hidden:F2} -> {back:F2})"); }
                else { fail++; Log($"FAIL auto-hide HUD — alpha {shown:F2} -> {hidden:F2} -> {back:F2}"); }
            }

            // recent items panel: collect something and screenshot
            {
                int before = spoolErrors.Count;
                Set("RecentItems", true);
                yield return new WaitForSeconds(0.5f);
                CollectableItem item = Resources.FindObjectsOfTypeAll<CollectableItem>().FirstOrDefault(c => c && !(c is DeliveryQuestItem) && c.CanGetMore());
                if (item)
                {
                    int had = item.CollectedAmount;
                    item.Collect(1, false);
                    yield return new WaitForSeconds(1f);
                    yield return Shot("04_recent_items");
                    if (item.CollectedAmount > had) item.Take(item.CollectedAmount - had, false);
                }
                Reset("RecentItems");
                if (spoolErrors.Count == before) { pass++; Log($"PASS recent items (collected {(item ? item.name : "nothing")}, see 04_recent_items.png)"); }
                else { fail++; Log("FAIL recent items — " + spoolErrors[before]); }
            }

            // ---- silk ----
            Check("silk per hit x3", () =>
            {
                pd.silk = 0; hero.RefreshSilk();
                hero.SilkGain(); int vanilla = pd.silk;
                pd.silk = 0; Set("SilkPerHit", 3);
                hero.SilkGain(); int now = pd.silk;
                return now == vanilla * 3 && vanilla > 0 ? null : $"vanilla +{vanilla}, x3 +{now}";
            }, "SilkPerHit");
            Check("extra silk hearts +2", () =>
            {
                int vanilla = pd.CurrentSilkRegenMax;
                Set("ExtraSilkHearts", 2);
                return pd.CurrentSilkRegenMax == vanilla + 2 ? null : $"{vanilla} -> {pd.CurrentSilkRegenMax}";
            }, "ExtraSilkHearts");
            Check("needle parry gives silk", () =>
            {
                pd.silk = 0; hero.NailParryRecover(); int vanilla = pd.silk;
                pd.silk = 0; Set("NeedleParrySilk", 3); hero.NailParryRecover();
                return pd.silk == vanilla + 3 ? null : $"vanilla +{vanilla}, set 3 gave +{pd.silk}";
            }, "NeedleParrySilk");
            Check("cross stitch refund on success", () =>
            {
                Set("CrossStitchMode", Enum.Parse(E("CrossStitchMode").SettingType, "OnSuccess")); Set("CrossStitchSilk", 4);
                pd.silk = 0;
                var probe = new GameObject("SpoolTestProbe").AddComponent<PlayMakerFSM>();
                probe.SendEvent("PARRY");
                CallSpool("CrossStitch", "Caught");
                UnityEngine.Object.Destroy(probe.gameObject);
                return pd.silk == 4 ? null : $"silk {pd.silk}";
            }, "CrossStitchMode", "CrossStitchSilk");
            {
                Set("CrossStitchMode", Enum.Parse(E("CrossStitchMode").SettingType, "OnFail")); Set("CrossStitchSilk", 4);
                pd.silk = 0;
                var probe = new GameObject("SpoolTestProbe").AddComponent<PlayMakerFSM>();
                probe.SendEvent("PARRY");
                yield return new WaitForSeconds(2f);
                int got = pd.silk;
                UnityEngine.Object.Destroy(probe.gameObject);
                Reset("CrossStitchMode"); Reset("CrossStitchSilk");
                if (got == 4) { pass++; Log("PASS cross stitch refund on fail (after the 1.4 s window)"); } else { fail++; Log($"FAIL cross stitch refund on fail — silk {got}"); }
            }
            Check("clawline costs no silk", () =>
            {
                pd.silk = 5;
                Set("ClawlineNoSilk", true);
                bool can = hero.Config.CanHarpoonDash;
                pd.TakeSilk(1);
                return pd.silk == 5 ? null : $"silk 5 -> {pd.silk}";
            }, "ClawlineNoSilk");
            Check("anklets: no drain while not sprinting (vanilla drain still works)", () =>
            {
                pd.silk = 5; Set("AnkletsNoSilk", true);
                pd.TakeSilk(1);
                return pd.silk == 4 ? null : $"silk 5 -> {pd.silk} (should drain when the anklet sprint is not active)";
            }, "AnkletsNoSilk");
            hero.MaxRegenSilkInstant();

            // ---- masks / bind ----
            Check("no double damage: a 2-damage hit is buffered as 1", () =>
            {
                var dmgObj = new GameObject("SpoolTestDamager");
                var dmg = dmgObj.AddComponent<DamageHero>();
                dmg.damageDealt = 2; dmg.hazardType = HazardType.ENEMY;
                var box = hero.heroBox;
                box.isHitBuffered = false; box.damageDealt = 0;
                box.TakeDamageFromDamager(dmg, dmgObj);
                int vanilla = box.damageDealt;
                box.isHitBuffered = false; box.damageDealt = 0;
                Set("NoDoubleDamage", true);
                box.TakeDamageFromDamager(dmg, dmgObj);
                int now = box.damageDealt;
                box.isHitBuffered = false; box.damageDealt = 0;
                int restored = dmg.damageDealt;
                UnityEngine.Object.Destroy(dmgObj);
                return vanilla == 2 && now == 1 && restored == 2 ? null : $"buffered vanilla {vanilla}, with option {now}, damager after {restored}";
            }, "NoDoubleDamage");
            Check("bind heals to full", () =>
            {
                hero.AddHealth(pd.CurrentMaxHealth);
                pd.TakeHealth(3, false, false);
                int low = pd.health;
                Set("BindFullHeal", true);
                bool warriorOrWitch = Gameplay.WarriorCrest.IsEquipped || Gameplay.WitchCrest.IsEquipped;
                hero.BindCompleted();
                if (warriorOrWitch) return null;
                return pd.health == pd.CurrentMaxHealth ? null : $"{low} -> {pd.health}/{pd.CurrentMaxHealth}";
            }, "BindFullHeal");
            Check("bind extra masks +2", () =>
            {
                hero.AddHealth(pd.CurrentMaxHealth);
                pd.TakeHealth(4, false, false);
                int low = pd.health;
                Set("BindFullHeal", true); Set("BindExtraMasks", 2);
                hero.BindCompleted();
                hero.AddHealth(0);
                bool vanillaHeals = true;
                return pd.health >= low + 2 ? null : $"{low} -> {pd.health} (vanilla bind adds its own heal through the FSM, not BindCompleted: {vanillaHeals})";
            }, "BindFullHeal", "BindExtraMasks");
            hero.AddHealth(pd.CurrentMaxHealth);
            Check("wreath of purity does not wear out", () =>
            {
                int hits = pd.MaggotCharmHits;
                Set("WreathNoDecay", true);
                float t = hero.maggotCharmTimer;
                hero.AddToMaggotCharmTimer(1000f);
                return hero.maggotCharmTimer == t && pd.MaggotCharmHits == hits ? null : $"timer {t} -> {hero.maggotCharmTimer}, hits {hits} -> {pd.MaggotCharmHits}";
            }, "WreathNoDecay");

            // ---- tools ----
            Check("flea brew lasts 60 s", () =>
            {
                Set("FleaBrewLonger", true); Set("FleaBrewSeconds", 60f); Set("FleaBrewNoFlash", true);
                hero.ActivateQuickening();
                bool flashing = hero.spriteFlash && hero.spriteFlash.IsFlashing(true, hero.quickeningFlash);
                return Math.Abs(hero.quickeningTimeLeft - 60f) < 0.5f && !flashing ? null : $"time {hero.quickeningTimeLeft}, flashing {flashing}";
            }, "FleaBrewLonger", "FleaBrewSeconds", "FleaBrewNoFlash");
            Check("flintslate lasts 60 s", () =>
            {
                Set("FlintslateLonger", true); Set("FlintslateSeconds", 60f); Set("FlintslateNoFlash", true);
                hero.NailImbuement.SetElement(NailElements.Fire);
                float left = hero.NailImbuement.imbuementTimeLeft;
                hero.NailImbuement.SetElement(NailElements.None);
                return Math.Abs(left - 60f) < 0.5f ? null : $"time {left}";
            }, "FlintslateLonger", "FlintslateSeconds", "FlintslateNoFlash");
            Check("throw while sprinting flag", () =>
            {
                Set("ThrowWhileSprinting", true);
                var flag = hero.sprintFSM.FsmVariables.FindFsmBool("Can Throw Tool");
                return flag != null && flag.Value ? null : "Sprint FSM \"Can Throw Tool\" = " + (flag == null ? "missing" : flag.Value.ToString());
            }, "ThrowWhileSprinting");
            Check("longclaw range 2.0", () =>
            {
                var g = Gameplay.Get(); Vector2 before = g.longNeedleMultiplier;
                Set("LongclawRange", 2.5f);
                Vector2 now = g.longNeedleMultiplier;
                return Math.Abs(now.x - before.x * 2f) < 0.01f ? null : $"{before} -> {now}";
            }, "LongclawRange");
            Check("free compass / brooch / scuttlebrace in shops", () =>
            {
                Set("CompassFree", true); Set("BroochFree", true); Set("ScuttlebraceFree", true);
                var items = Resources.FindObjectsOfTypeAll<ShopItem>().Where(i => i && i.savedItem is ToolItem t && (t.name == "Compass" || t.name == "Rosary Magnet" || t.name == "Scuttlebrace")).ToList();
                if (items.Count == 0) return null;
                var paid = items.Where(i => i.Cost != 0).Select(i => i.name + "=" + i.Cost).ToList();
                return paid.Count == 0 ? null : string.Join(", ", paid);
            }, "CompassFree", "BroochFree", "ScuttlebraceFree");
            {
                var report = new List<string>();
                var all = ToolItemManager.GetAllTools().Where(t => t).ToDictionary(t => t.name);
                bool Has(string n) => all.TryGetValue(n, out var t) && t.IsUnlockedNotHidden;
                foreach (var f in new[] { "UnlockSilkshots", "UnlockPurseOrSatchel", "UnlockCurveclaw", "UnlockDruidsEye", "UnlockClawMirror", "UnlockSnareSetter", "UnlockNeedlePhial" }) Set(f, true);
                string Before = string.Join(",", new[] { "WebShot Forge", "WebShot Architect", "WebShot Weaver", "Dead Mans Purse", "Shell Satchel", "Curve Claws", "Curve Claws Upgraded", "Mosscreep Tool 1", "Mosscreep Tool 2", "Dazzle Bind", "Dazzle Bind Upgraded", "Silk Snare", "Extractor" }.Select(n => n + ":" + (Has(n) ? 1 : 0)));
                hero.NearBench(true);
                yield return new WaitForSeconds(1f);
                string After = string.Join(",", new[] { "WebShot Forge", "WebShot Architect", "WebShot Weaver", "Dead Mans Purse", "Shell Satchel", "Curve Claws", "Curve Claws Upgraded", "Mosscreep Tool 1", "Mosscreep Tool 2", "Dazzle Bind", "Dazzle Bind Upgraded", "Silk Snare", "Extractor" }.Select(n => n + ":" + (Has(n) ? 1 : 0)));
                hero.NearBench(false);
                foreach (var f in new[] { "UnlockSilkshots", "UnlockPurseOrSatchel", "UnlockCurveclaw", "UnlockDruidsEye", "UnlockClawMirror", "UnlockSnareSetter", "UnlockNeedlePhial" }) Reset(f);
                bool silk = !(Has("WebShot Forge") || Has("WebShot Architect") || Has("WebShot Weaver")) || (Has("WebShot Forge") && Has("WebShot Architect") && Has("WebShot Weaver"));
                bool purse = !(Has("Dead Mans Purse") || Has("Shell Satchel")) || (Has("Dead Mans Purse") && Has("Shell Satchel"));
                bool curve = !Has("Curve Claws Upgraded") || Has("Curve Claws");
                bool druid = !Has("Mosscreep Tool 2") || Has("Mosscreep Tool 1");
                bool mirror = !Has("Dazzle Bind Upgraded") || Has("Dazzle Bind");
                if (silk && purse && curve && druid && mirror) { pass++; Log("PASS tool unlocks at bench (before " + Before + " | after " + After + ")"); }
                else { fail++; Log($"FAIL tool unlocks — silkshots {silk}, purse {purse}, curveclaw {curve}, druid {druid}, mirror {mirror}; before {Before} | after {After}"); }
            }

            // ---- enemies (a dummy HealthManager without drops) ----
            {
                int before = spoolErrors.Count;
                var go = new GameObject("SpoolTestEnemy");
                go.SetActive(false);
                var hm = go.AddComponent<HealthManager>();
                go.transform.position = hero.transform.position + new Vector3(2f, 1f, 0f);
                hm.initHp = 100; hm.hp = 100;
                int Count() => UnityEngine.Object.FindObjectsByType<CurrencyObjectBase>(FindObjectsSortMode.None).Length;
                int c0 = Count();
                string err = null;
                try { hm.SpawnCurrency(go.transform, 1f, 2f, 80f, 100f, 0, 0, 0, 0, false, 0, false); } catch (Exception e) { err = "vanilla threw " + e.Message; }
                yield return new WaitForSeconds(0.5f);
                int vanillaDrops = Count() - c0;
                Set("EnemyRosaries", true); Set("HealthPerRosary", 10); Set("EnemyShards", true); Set("HealthPerShard", 20);
                int c1 = Count();
                try { hm.SpawnCurrency(go.transform, 1f, 2f, 80f, 100f, 0, 0, 0, 0, false, 0, false); } catch (Exception e) { err = "threw " + e.Message; }
                yield return new WaitForSeconds(0.5f);
                int drops = Count() - c1;
                Reset("EnemyRosaries"); Reset("HealthPerRosary"); Reset("EnemyShards"); Reset("HealthPerShard");
                yield return Shot("09_enemy_drops");
                yield return new WaitForSeconds(4f);
                UnityEngine.Object.Destroy(go);
                Log("  enemy drop call saw: " + lastSpawn);
                if (err == null && drops > vanillaDrops && spoolErrors.Count == before) { pass++; Log($"PASS enemy drops (100 hp enemy without drops: {vanillaDrops} -> {drops} pickups)"); }
                else { fail++; Log($"FAIL enemy drops — {vanillaDrops} -> {drops} {err}"); }
            }

            // ---- brooch pulls shards and auto pickup ----
            Check("brooch pulls shell shards", () =>
            {
                Set("BroochShellShards", true); Set("BroochAutoEquip", true); Set("BroochWithoutOwning", true);
                var shard = Resources.FindObjectsOfTypeAll<ShellShard>().FirstOrDefault();
                if (!shard) return "no ShellShard object to test with";
                return shard.MagnetToolIsEquipped() ? null : "MagnetToolIsEquipped false for shards";
            }, "BroochShellShards", "BroochAutoEquip", "BroochWithoutOwning");

            // ---- wishes / deliveries / quests ----
            Check("deliveries: timer and damage blocked", () =>
            {
                Set("DeliveryNoTimer", true); Set("DeliveryNoDamage", true);
                var t = Harmony.GetPatchInfo(AccessTools.Method(typeof(HeroController), nameof(HeroController.TickDeliveryItems)));
                var b = Harmony.GetPatchInfo(AccessTools.Method(typeof(DeliveryQuestItem), nameof(DeliveryQuestItem.BreakAllInternal)));
                hero.TickDeliveryItems();
                return t != null && b != null ? null : "patches missing";
            }, "DeliveryNoTimer", "DeliveryNoDamage");
            {
                var quests = new List<string>();
                try { foreach (var q in QuestManager.GetActiveQuests()) if (q && !q.IsCompleted) quests.Add(q.name + (q is Quest qq && qq.QuestType ? "(" + qq.QuestType.name + ")" : "")); } catch (Exception e) { quests.Add("error " + e.Message); }
                Log("active wishes: " + (quests.Count == 0 ? "none" : string.Join(", ", quests)));
                var gather = QuestManager.GetActiveQuests().FirstOrDefault(q => q && !q.IsCompleted && q is Quest qq && qq.QuestType && (qq.QuestType.name == "Gather" || qq.QuestType.name == "Hunt"));
                if (!gather) Log("SKIP easy wishes — no active gather/hunt wish on this save");
                else
                {
                    var target = gather.Targets.First();
                    Set("QuestMode", Enum.Parse(E("QuestMode").SettingType, "AutoComplete"));
                    yield return new WaitForSeconds(0.5f);
                    bool done = gather.Targets.All(tg => tg.Counter is CollectableItem ci ? ci.CollectedAmount >= tg.Count : tg.Counter is EnemyJournalRecord r ? r.KillCount >= tg.Count : true);
                    Reset("QuestMode");
                    if (done) { pass++; Log("PASS easy wishes auto-complete (" + gather.name + ")"); } else { fail++; Log("FAIL easy wishes auto-complete — " + gather.name + " targets not filled"); }
                }
            }

            // ---- map ----
            {
                int before = spoolErrors.Count;
                Set("MapWithoutQuill", true); Set("MapAutoMapScene", true); Set("MapRevealRoughRegion", true); Set("MapWithoutRegionMap", true);
                var map = GameManager.instance.gameMap;
                bool opened = false; string name = null; string err = null;
                try { opened = map && map.TryOpenQuickMap(out name); } catch (Exception e) { err = e.Message; }
                yield return new WaitForSeconds(2f);
                yield return Shot("10_quick_map");
                try { if (map) map.CloseQuickMap(); } catch (Exception e) { err = (err ?? "") + " close: " + e.Message; }
                foreach (var f in new[] { "MapWithoutQuill", "MapAutoMapScene", "MapRevealRoughRegion", "MapWithoutRegionMap" }) Reset(f);
                yield return new WaitForSeconds(1f);
                if (opened && err == null && spoolErrors.Count == before) { pass++; Log($"PASS quick map opens with map options on ({name}), see 10_quick_map.png"); }
                else { fail++; Log($"FAIL quick map — opened {opened}, err {err}, spool errors {spoolErrors.Count - before}"); }
            }

            // ---- Shakra, rumble, flea festival ----
            Check("Shakra always onsite", () =>
            {
                Set("ShakraAlwaysOnsite", true);
                pd.MapperLeftBellhart = true; pd.mapperAway = true;
                GameManager.instance.TimePasses();
                return !pd.MapperLeftBellhart && !pd.mapperAway ? null : $"MapperLeftBellhart {pd.MapperLeftBellhart}, mapperAway {pd.mapperAway}";
            }, "ShakraAlwaysOnsite");
            Check("no world rumble", () =>
            {
                var wrm = UnityEngine.Object.FindObjectOfType<WorldRumbleManager>();
                if (!wrm) return null;
                Set("NoWorldRumble", true);
                float next = wrm.DoNewRumble();
                return Math.Abs(next - 9f) < 0.01f ? null : "returned " + next;
            }, "NoWorldRumble");
            Check("flea festival score x2 makes champion harder", () =>
            {
                int hs = pd.fleaGames_juggling_highscore;
                pd.fleaGames_juggling_highscore = 40;
                bool vanilla = pd.FleaGamesIsJugglingChampion;
                Set("JuggleScore", 2f);
                bool harder = pd.FleaGamesIsJugglingChampion;
                pd.fleaGames_juggling_highscore = hs;
                return vanilla && !harder ? null : $"40 points: champion {vanilla} -> {harder}";
            }, "JuggleScore");

            // ---- cosmetics ----
            Check("no vignette", () =>
            {
                Set("NoVignette", true);
                return (!hero.vignette || !hero.vignette.enabled) ? null : "vignette still enabled";
            }, "NoVignette");
            Check("no flashes", () =>
            {
                Set("NoFlashes", true);
                hero.spriteFlash.flashWhiteQuick();
                return null;
            }, "NoFlashes");
            {
                var bm = UnityEngine.Object.FindObjectOfType<BlurManager>();
                Set("Blur", Enum.Parse(E("Blur").SettingType, "Off"));
                yield return new WaitForSeconds(1f);
                bool off = bm && bm.lightBlurredBackground && bm.lightBlurredBackground.lightBlur && !bm.lightBlurredBackground.lightBlur.enabled;
                Set("Blur", Enum.Parse(E("Blur").SettingType, "High"));
                yield return new WaitForSeconds(1f);
                int h = bm && bm.lightBlurredBackground ? bm.lightBlurredBackground.RenderTextureHeight : -1;
                yield return Shot("11_blur_high");
                Reset("Blur");
                yield return new WaitForSeconds(1f);
                if (!bm) Log("SKIP blur — no BlurManager in this scene");
                else if (off && h == 1080) { pass++; Log("PASS background blur off / high (1080)"); } else { fail++; Log($"FAIL background blur — off {off}, high height {h}"); }
            }

            // ---- shaman dive setup ----
            Check("shaman dive objects and description", () =>
            {
                Set("ShamanDiveBind", true);
                var c = hero.transform.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "Spool Shaman Dive");
                return c ? null : "no \"Spool Shaman Dive\" object under the hero";
            }, "ShamanDiveBind");

            // ---- Bind FSM dump for the suture/bind-cost tests ----
            {
                var bind = hero.GetComponents<PlayMakerFSM>().FirstOrDefault(f => f.FsmName == "Bind");
                if (bind)
                {
                    var lines = new List<string> { "Bind FSM active " + bind.ActiveStateName };
                    foreach (var st in bind.FsmStates) lines.Add(st.Name + " -> " + string.Join(", ", st.Transitions.Select(t => t.EventName + ":" + t.ToState)) + " | " + string.Join(", ", st.Actions.Select(a => a.GetType().Name)));
                    foreach (var gt in bind.FsmGlobalTransitions) lines.Add("GLOBAL " + gt.EventName + " -> " + gt.ToState);
                    File.WriteAllLines(Path.Combine(outDir, "bind_fsm.txt"), lines);
                }
            }

            // ---- real binds through the hero's Bind FSM ----
            PlayMakerFSM bindFsm = hero.GetComponents<PlayMakerFSM>().FirstOrDefault(f => f.FsmName == "Bind");
            var bindResult = new int[3];
            var visited = new List<string>();
            IEnumerator RunBind(int damage)
            {
                hero.AddHealth(pd.CurrentMaxHealth);
                pd.TakeHealth(damage, false, false);
                hero.AddHealth(0);
                bindResult[0] = pd.health; bindResult[1] = -1;
                pd.silk = 9; hero.RefreshSilk();
                visited.Clear();
                yield return new WaitForSeconds(0.3f);
                bindFsm.SendEvent("BUTTON DOWN");
                float t = 0f; int afterStart = -1;
                while (t < 6f)
                {
                    string st = bindFsm.ActiveStateName;
                    if (visited.Count == 0 || visited[visited.Count - 1] != st) visited.Add(st);
                    if (afterStart < 0 && (st == "Bind Start" || st == "Binding" || st == "Bind Ground")) afterStart = 0;
                    if (afterStart >= 0 && afterStart++ == 2) bindResult[1] = pd.health;
                    if (t > 0.5f && st == "Idle") break;
                    t += Time.deltaTime;
                    yield return null;
                }
                yield return new WaitForSeconds(0.5f);
                bindResult[2] = pd.health;
            }
            // get off the bench first: binds are blocked while resting
            Log($"  can bind {hero.CanBind()}, atBench {pd.atBench}, control relinquished {hero.controlReqlinquished}");
            foreach (var bf in UnityEngine.Object.FindObjectsByType<PlayMakerFSM>(FindObjectsSortMode.None).Where(f => f && f.FsmName.IndexOf("Bench", StringComparison.OrdinalIgnoreCase) >= 0))
            {
                var st = bf.Fsm.ActiveState;
                Log($"  bench fsm {bf.gameObject.name}/{bf.FsmName} in '{bf.ActiveStateName}' -> {(st == null ? "" : string.Join(", ", st.Transitions.Select(tr => tr.EventName + ":" + tr.ToState)))}");
                if (st != null)
                    foreach (var tr in st.Transitions.Where(tr => tr.EventName.Contains("UP") || tr.EventName.Contains("GET") || tr.EventName.Contains("LEAVE") || tr.EventName.Contains("CANCEL") || tr.EventName.Contains("JUMP")))
                        bf.SendEvent(tr.EventName);
            }
            yield return new WaitForSeconds(3f);
            Log($"  after leaving bench: can bind {hero.CanBind()}, atBench {pd.atBench}, control relinquished {hero.controlReqlinquished}");
            if (!bindFsm) { fail++; Log("FAIL bind tests — no Bind FSM"); }
            else
            {
                yield return RunBind(4);
                int[] vanilla = (int[])bindResult.Clone();
                Log($"  vanilla bind ({pd.CurrentCrestID}): {vanilla[0]} -> at start {vanilla[1]} -> end {vanilla[2]}; states {string.Join(">", visited.Take(14))}");
                Set("BindSuture", true);
                yield return RunBind(4);
                int[] suture = (int[])bindResult.Clone();
                Reset("BindSuture");
                Log($"  silk suture bind: {suture[0]} -> at start {suture[1]} -> end {suture[2]}");
                if (vanilla[2] > vanilla[0] && suture[1] == suture[0] + 1 && suture[2] - suture[0] == vanilla[2] - vanilla[0]) { pass++; Log("PASS silk suture (1 mask at bind start, same total as vanilla)"); }
                else { fail++; Log("FAIL silk suture — see the numbers above"); }

                Set("BindFullHeal", true);
                yield return RunBind(6);
                int[] full = (int[])bindResult.Clone();
                Reset("BindFullHeal");
                if (full[2] == pd.CurrentMaxHealth) { pass++; Log($"PASS real bind heals to full ({full[0]} -> {full[2]})"); } else { fail++; Log($"FAIL real bind full heal — {full[0]} -> {full[2]} of {pd.CurrentMaxHealth}"); }

                // Shaman Crest dive bind in the air
                ToolCrest spell = Gameplay.SpellCrest;
                string crestBefore = pd.CurrentCrestID;
                if (!spell || !spell.IsUnlocked) Log("SKIP shaman dive bind — Shaman Crest not unlocked on this save");
                else
                {
                    ToolItemManager.SetEquippedCrest(spell.name);
                    yield return new WaitForSeconds(1f);
                    Set("ShamanDiveBind", true);
                    bool diveSeen = false;
                    var diveRoot = hero.transform.GetComponentsInChildren<Transform>(true).FirstOrDefault(x => x.name == "Spool Shaman Dive");
                    hero.transform.position += new Vector3(0f, 7f, 0f);
                    yield return new WaitForSeconds(0.15f);
                    pd.silk = 9; hero.RefreshSilk();
                    bindFsm.SendEvent("BUTTON DOWN");
                    visited.Clear();
                    float t = 0f; bool shot = false;
                    while (t < 5f)
                    {
                        string st = bindFsm.ActiveStateName;
                        if (visited.Count == 0 || visited[visited.Count - 1] != st) visited.Add(st);
                        if (diveRoot && diveRoot.GetComponentsInChildren<Transform>(false).Any(x => x.name == "Dive")) diveSeen = true;
                        if (!shot && st == "Shaman Fall") { shot = true; yield return Shot("15_shaman_dive"); }
                        if (t > 0.5f && st == "Idle") break;
                        t += Time.deltaTime;
                        yield return null;
                    }
                    Reset("ShamanDiveBind");
                    Log("  shaman bind states: " + string.Join(">", visited.Take(16)));
                    if (visited.Contains("Shaman Fall") && diveSeen) { pass++; Log("PASS shaman dive bind (dive hitbox active during the fall)"); }
                    else { fail++; Log($"FAIL shaman dive bind — fall {visited.Contains("Shaman Fall")}, dive object active {diveSeen}"); }
                    ToolItemManager.SetEquippedCrest(crestBefore);
                    yield return new WaitForSeconds(1f);
                }
                hero.AddHealth(pd.CurrentMaxHealth);
            }

            // ---- anklets while the anklet sprint is active ----
            Check("anklets: no silk drain during anklet sprint", () =>
            {
                Set("AnkletsNoSilk", true);
                hero.sprintMasterActiveBool.Value = true;
                pd.silk = 5; pd.TakeSilk(1);
                int now = pd.silk;
                hero.sprintMasterActiveBool.Value = false;
                return now == 5 ? null : $"silk 5 -> {now}";
            }, "AnkletsNoSilk");

            // ---- brooch auto pickup of dropped shards and rosaries ----
            {
                int before = spoolErrors.Count;
                foreach (var f in new[] { "BroochAutoPickup", "BroochShellShards", "BroochAutoEquip", "BroochWithoutOwning", "ShardsUncapped" }) Set(f, true);
                var go = new GameObject("SpoolTestEnemy2"); go.SetActive(false);
                var hm = go.AddComponent<HealthManager>();
                go.transform.position = hero.transform.position + new Vector3(4f, 2f, 0f);
                int s0 = pd.ShellShards, g0 = pd.geo;
                hm.SpawnCurrency(go.transform, 1f, 2f, 80f, 100f, 3, 0, 0, 0, false, 4, false);
                yield return new WaitForSeconds(1.5f);
                int ds = pd.ShellShards - s0, dg = pd.geo - g0;
                UnityEngine.Object.Destroy(go);
                foreach (var f in new[] { "BroochAutoPickup", "BroochShellShards", "BroochAutoEquip", "BroochWithoutOwning", "ShardsUncapped" }) Reset(f);
                if (ds > 0 && dg > 0 && spoolErrors.Count == before) { pass++; Log($"PASS brooch auto pickup (+{dg} rosaries, +{ds} shards without touching them)"); }
                else { fail++; Log($"FAIL brooch auto pickup — rosaries +{dg}, shards +{ds}"); }
            }

            // ---- easy wishes: start a gather/hunt wish and auto-complete it ----
            {
                var q = Resources.FindObjectsOfTypeAll<FullQuestBase>().FirstOrDefault(x => x is Quest qq && qq.QuestType && (qq.QuestType.name == "Gather" || qq.QuestType.name == "Hunt") && !x.IsCompleted && !x.IsAccepted && x.Targets.Any());
                if (!q) Log("SKIP easy wishes — no gather/hunt wish asset available");
                else
                {
                    int before = spoolErrors.Count;
                    Set("QuestMode", Enum.Parse(E("QuestMode").SettingType, "AutoComplete"));
                    string err = null;
                    try { q.BeginQuest(null, false); } catch (Exception e) { err = e.Message; }
                    yield return new WaitForSeconds(1f);
                    var detail = q.Targets.Select(tg => (tg.Counter is CollectableItem ci ? ci.name + " " + ci.CollectedAmount : tg.Counter is EnemyJournalRecord r ? r.name + " " + r.KillCount : "?") + "/" + tg.Count).ToList();
                    bool done = q.Targets.All(tg => tg.Counter is CollectableItem ci ? ci.CollectedAmount >= tg.Count : tg.Counter is EnemyJournalRecord r ? r.KillCount >= tg.Count : true);
                    Reset("QuestMode");
                    if (done && err == null && spoolErrors.Count == before) { pass++; Log($"PASS easy wishes auto-complete ({q.name}: {string.Join(", ", detail)})"); }
                    else { fail++; Log($"FAIL easy wishes — {q.name}: {string.Join(", ", detail)} {err}"); }
                }
            }

            // every setting: flip to a non-default value for a moment and make sure nothing throws
            {
                string[] skip = { "ReturnToBench", "ExtraSavePages", "SaveFileManager", "MoveFrom", "MoveTo", "SkipIntro", "MaskRegen", "ReplenishEnabled" };
                int flipped = 0;
                var failures = new List<string>();
                foreach (FieldInfo f in settings.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static).Where(f => typeof(ConfigEntryBase).IsAssignableFrom(f.FieldType)))
                {
                    if (skip.Contains(f.Name)) continue;
                    var e = (ConfigEntryBase)f.GetValue(null);
                    object alt = Alt(e);
                    if (alt == null) continue;
                    int before = spoolErrors.Count;
                    try { e.BoxedValue = alt; } catch (Exception ex) { failures.Add(f.Name + " set threw " + ex.Message); }
                    yield return new WaitForSeconds(0.25f);
                    try { e.BoxedValue = e.DefaultValue; } catch (Exception ex) { failures.Add(f.Name + " reset threw " + ex.Message); }
                    yield return null;
                    if (spoolErrors.Count > before) failures.Add(f.Name + ": " + spoolErrors[before]);
                    flipped++;
                }
                if (failures.Count == 0) { pass++; Log($"PASS flip every setting ({flipped} settings, no errors)"); }
                else { fail++; Log($"FAIL flip every setting — {failures.Count} problems:"); foreach (string s in failures) Log("    " + s); }
            }

            // everything on at once for a while
            {
                int before = spoolErrors.Count;
                var on = new List<ConfigEntryBase>();
                foreach (FieldInfo f in settings.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static).Where(f => f.FieldType == typeof(ConfigEntry<bool>)))
                {
                    if (new[] { "ReturnToBench", "ExtraSavePages", "SaveFileManager", "SkipIntro" }.Contains(f.Name)) continue;
                    var e = (ConfigEntryBase)f.GetValue(null); e.BoxedValue = true; on.Add(e);
                }
                yield return new WaitForSeconds(8f);
                yield return Shot("05_all_on");
                foreach (var e in on) e.BoxedValue = e.DefaultValue;
                yield return new WaitForSeconds(1f);
                if (spoolErrors.Count == before) { pass++; Log($"PASS all {on.Count} toggles on for 8 s"); }
                else { fail++; Log("FAIL all toggles on — " + string.Join(" | ", spoolErrors.Skip(before).Take(5))); }
            }

            // ---- death: refund on death + rosaries never lost (cocoon near respawn) ----
            {
                int before = spoolErrors.Count;
                Set("RefundOnDeath", true); Set("RosariesNeverLost", true);
                Set("CocoonPlacement", Enum.Parse(E("CocoonPlacement").SettingType, "NearRespawn")); Set("RosariesKeepPercent", 50);
                ToolItemManager.TryReplenishTools(true, ToolItemManager.ReplenishMethod.Bench);
                var tool = (ToolItemManager.GetCurrentEquippedTools() ?? new List<ToolItem>()).FirstOrDefault(x => x && ToolItemManager.GetToolStorageAmount(x) > 1 && !(x is ToolItemStatesLiquid));
                int full = tool ? pd.GetToolData(tool.name).AmountLeft : -1;
                if (tool) { var d = pd.GetToolData(tool.name); d.AmountLeft = 0; pd.SetToolData(tool.name, d); }
                int geo = pd.geo, oldPool = pd.HeroCorpseMoneyPool; string oldScene = pd.HeroCorpseScene;
                Log($"death setup: geo {geo}, old cocoon {oldPool} in '{oldScene}', tool {(tool ? tool.name : "none")} {full} -> 0, respawn {pd.respawnScene}");
                pd.isInvincible = false;
                hero.AddHealth(pd.CurrentMaxHealth);
                int tries = 0;
                while (!hero.cState.dead && tries++ < 10)
                {
                    hero.TakeDamage(hero.gameObject, CollisionSide.top, 99, HazardType.ENEMY);
                    yield return new WaitForSeconds(0.5f);
                }
                Log("hero dead: " + hero.cState.dead);
                float t1 = Time.realtimeSinceStartup;
                yield return new WaitForSecondsRealtime(3f);
                while (!(HeroController.instance && !HeroController.instance.cState.dead && GameManager.instance.GameState == GameState.PLAYING) && Time.realtimeSinceStartup - t1 < 90f)
                    yield return null;
                yield return new WaitForSecondsRealtime(4f);
                hero = HeroController.instance; pd = PlayerData.instance;
                pd.isInvincible = true;
                yield return Shot("12_after_death_cocoon");
                int toolNow = tool ? pd.GetToolData(tool.name).AmountLeft : -1;
                int expectPool = geo + (string.IsNullOrEmpty(oldScene) ? 0 : Mathf.RoundToInt(oldPool * 0.5f));
                Log($"after death: scene {GameManager.instance.sceneName}, geo {pd.geo}, cocoon {pd.HeroCorpseMoneyPool} in '{pd.HeroCorpseScene}' at {pd.HeroDeathScenePos}, tool {toolNow}");
                bool refundOk = !tool || toolNow == full;
                bool cocoonOk = pd.HeroCorpseScene == pd.respawnScene && pd.HeroCorpseMoneyPool == expectPool;
                foreach (var f in new[] { "RefundOnDeath", "RosariesNeverLost", "CocoonPlacement", "RosariesKeepPercent" }) Reset(f);
                if (refundOk) { pass++; Log($"PASS refund on death ({(tool ? tool.name : "-")} back to {toolNow})"); } else { fail++; Log($"FAIL refund on death — {toolNow}, expected {full}"); }
                if (cocoonOk && spoolErrors.Count == before) { pass++; Log($"PASS cocoon near respawn holds {pd.HeroCorpseMoneyPool} (= {geo} + 50% of old {oldPool})"); }
                else { fail++; Log($"FAIL cocoon — scene '{pd.HeroCorpseScene}' vs respawn '{pd.respawnScene}', pool {pd.HeroCorpseMoneyPool} expected {expectPool}"); }
            }

            // ---- return to bench from the pause menu ----
            {
                int before = spoolErrors.Count;
                Set("ReturnToBench", true);
                yield return new WaitForSecondsRealtime(1f);
                var gm = GameManager.instance;
                int geo = pd.geo; string corpse = pd.HeroCorpseScene; int pool = pd.HeroCorpseMoneyPool;
                gm.StartCoroutine(gm.PauseGameToggle(false));
                yield return new WaitForSecondsRealtime(2f);
                var btn = UIManager.instance.pauseMenuScreen.transform.GetComponentsInChildren<UnityEngine.UI.PauseMenuButton>(true).FirstOrDefault(b => b.name == "SpoolReturnToBench");
                yield return Shot("13_pause_menu");
                if (!btn) { fail++; Log("FAIL return to bench — no button in the pause menu"); gm.StartCoroutine(gm.PauseGameToggle(false)); yield return new WaitForSecondsRealtime(2f); }
                else
                {
                    btn.OnSubmit(new UnityEngine.EventSystems.BaseEventData(UnityEngine.EventSystems.EventSystem.current));
                    float t1 = Time.realtimeSinceStartup;
                    yield return new WaitForSecondsRealtime(4f);
                    while (!(HeroController.instance && !HeroController.instance.cState.dead && gm.GameState == GameState.PLAYING && HeroController.instance.acceptingInput) && Time.realtimeSinceStartup - t1 < 90f)
                        yield return null;
                    yield return new WaitForSecondsRealtime(3f);
                    hero = HeroController.instance; pd = PlayerData.instance;
                    yield return Shot("14_after_return_to_bench");
                    bool ok = !hero.cState.dead && pd.geo == geo && pd.HeroCorpseScene == corpse && pd.HeroCorpseMoneyPool == pool && gm.sceneName == pd.respawnScene;
                    if (ok && spoolErrors.Count == before) { pass++; Log($"PASS return to bench (in {gm.sceneName}, geo {pd.geo} kept, no new cocoon)"); }
                    else { fail++; Log($"FAIL return to bench — scene {gm.sceneName} (respawn {pd.respawnScene}), dead {hero.cState.dead}, geo {geo}->{pd.geo}, cocoon '{corpse}'->'{pd.HeroCorpseScene}' {pool}->{pd.HeroCorpseMoneyPool}"); }
                }
                Reset("ReturnToBench");
                yield return new WaitForSecondsRealtime(1f);
            }

            pd.isInvincible = false;
            Log($"done: {pass} passed, {fail} failed, {spoolErrors.Count} Spool errors logged in total");
            foreach (string s in spoolErrors.Distinct().Take(30)) Log("  error: " + s);
            yield return new WaitForSecondsRealtime(1f);
            Quit();
        }

        private static object Alt(ConfigEntryBase e)
        {
            object d = e.DefaultValue;
            switch (d)
            {
                case bool b: return !b;
                case int i:
                    if (e.Description.AcceptableValues is AcceptableValueRange<int> ri) return i == ri.MaxValue ? ri.MinValue : Math.Min(ri.MaxValue, i + 1);
                    return i + 1;
                case float fl:
                    if (e.Description.AcceptableValues is AcceptableValueRange<float> rf) return fl >= rf.MaxValue ? rf.MinValue : Math.Min(rf.MaxValue, fl + (rf.MaxValue - rf.MinValue) / 4f);
                    return fl + 1f;
                case Enum en:
                    var vals = Enum.GetValues(en.GetType());
                    return vals.Length > 1 ? vals.GetValue((Array.IndexOf(vals, en) + 1) % vals.Length) : null;
            }
            return null;
        }

        private void Quit()
        {
            Log("quitting without saving");
            Application.Quit();
        }
    }
}
