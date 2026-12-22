# Spool

![Static Badge](https://img.shields.io/badge/CLAUDE-VIBECODED?style=for-the-badge&logo=claude&label=VIBECODED&labelColor=%23333333&color=%23de7356)

Many small quality-of-life mods for Hollow Knight: Silksong in one package, so you install one mod instead of fifty.
Every feature can be turned on or off in-game under **Options → Mods → Spool**, and **every setting starts off**,
so the game plays vanilla until you turn something on.
**Active features** at the top of the menu lists everything you have changed from its default, with its value.

## Features

### Tools

| Tool | What changes |
| --- | --- |
| **Compass** | Free to buy. Once owned, it works **without a crest slot**. |
| **Magnetite Brooch** | Free to buy. Works **without a crest slot**. Also pulls **shell shards**, not only rosaries. Can **pick loot up instantly** instead of pulling it. |
| **Longclaw** | Works **without a crest slot**. Range is adjustable from **x1.00 to x2.50** (the game uses x1.25). |
| **Silkspeed Anklets** | Work **without a crest slot**. Sprinting **no longer drains silk**. |
| **Scuttlebrace** | Free to buy. Works **without a crest slot**. |
| **Injector Band** | Works **without a crest slot**. |
| **Wreath of Purity** | Works **without a crest slot**. **No longer wears out over time**. Maggot hits still break it. |
| **Flea Brew** | Lasts **60 s** (5–300 s; the game uses 10 s). Hornet no longer flashes while it is active. |
| **Flintslate** | Needle coatings (also Pollip Pouch) last **60 s** (5–300 s), without flashing. |
| **Any tool** | Can be **thrown while sprinting**. |

**Tool Refund & Replenish**

- **Refund on death**: tools you used since your last bench rest come back for free when you die.
- **Replenish when not using tools**: once you haven't used any tool for 5–120 s (default 30 s), equipped tools
  refill. Moving and needle attacks don't matter; using any tool restarts the wait.
    - **Cost**: free, or the shell shards a bench would charge for it.
    - **Amount**: a percentage (5–100 %, default 25 %) every interval (1–30 s, default 5 s), or everything at once.

**All Tools Unlockable** (each one separately)

- Owning one **Silkshot** unlocks the other two.
- Owning **Dead Bug's Purse** or the **Shell Satchel** unlocks the other.
- Upgrading still leaves you the **Curveclaw**, **Druid's Eye** and **Claw Mirror**.
- The **Snare Setter** comes back in Act 3, the **Needle Phial** once you have the Plasmium Gland.

"Without a crest slot" means the tool works as long as you own it. You can still put it in a slot; it just
doesn't need one. Each of these tools also has an **Equip Without Owning** option that makes it
work before you have found or bought it.

### Crests

- **Witch Crest bind size**: the bind tendrils grow up to x3.00, separately with and without the Longclaw.
- **Any-colour slots**: when all slots of a blue or yellow tool's colour are full, it goes into an empty slot of the
  other colour.
- **Critical hits with every crest**: the Wanderer Crest's critical hits work with any crest while you have 9 or more
  silk, with +25 % crit chance (0–100 %).
- **Pogo angle**: how far to the side of straight down the stick can point and still pogo in the air. 33 % (60°) is
  vanilla and the default. Lower narrows it down to 45° (0 %); higher widens it, so you can keep moving while you pogo:
  50 % is 67.5° and 100 % is anywhere below horizontal.
- **Shaman Crest dive bind**: the falling bind has no height limit, falls twice as fast with the Injector Band, and
  hits enemies on the way down and with a shockwave on landing.

### Healing

Bind, silk and masks are on one screen.

#### Bind

- **Bind heals to full**: every bind heals to full, or a set 1–10 extra masks. The Beast Crest's rage and the Witch
  Crest's tendrils heal without their usual cap.
- **Bind silk cost**: binding needs 1–9 silk (the game uses 9). Silk above the cost is kept.
- **Silk Suture**: a healing bind gives 1 mask the moment it starts and the rest when it completes, so an interrupted
  bind still heals 1. Total healing stays the same. Separate toggles for Witch, Beast and Shaman Crests, maggoted and
  lifeblood binds, and the Multibinder split (1 + 1 + 2 or 1 + 2 + 1).

#### Silk

- **Silk per hit**: 1–5 silk for each needle hit (default 1, the game's value).
- **Extra Silk Hearts**: 0–10 more Silk Hearts on top of yours, each regenerating one more silk (default 0).
- **Silk on needle parry**: 0–9 silk when your needle clashes with an attack (default 0).
- **Cross Stitch refund**: 1–9 silk (default 4) back after a **successful parry** with Cross Stitch, or
  after a **missed parry**.
- **Free Clawline**: the Clawline costs no silk.

#### Masks

- **Mask regen**: after 20 s (5–120 s) without being hit, one mask comes back every 15 s (1–60 s).
- **No double damage**: every enemy hit takes one mask at most.

### Collectibles

- **Rosary multiplier**: x1.0 to x10.0 in steps of 0.1. Fractions round up or down at random, so x1.5 gives 1.5 times
  as many on average. Rosary strings in shops cost the same multiple, so buying and breaking them gains nothing.
- **Rosaries never permanently lost**: if you die again before reaching your cocoon, it keeps 1–100 % (default
  100 %) of its rosaries. The cocoon can stay at the **previous death**, move to the **last death**, or appear **near
  the bench you respawn at**.
- **Shard multiplier**: x1.0 to x10.0, like the rosary multiplier.
- **Uncapped shell shards**: no limit on how many you can carry.
- **All enemies drop rosaries and shards**: an enemy without its own rosary or shard drop drops one per 5 points of
  its health (1–50, separately for each).

### Wishes

- **Unbreakable deliveries**: delivery packages no longer break from hits, walls, death or fast travel.
- **No delivery timer**: timed deliveries, like the Courier's Rasher, no longer run out.
- **Easy gather and hunt wishes**: `AutoComplete` fills a wish's targets when you accept it,
  `OnePickup` fills a target with one item or kill, `Multiplier` counts each item or kill 2–10 times.

#### Journal

- **One kill per journal entry**: one kill completes an enemy's Hunter's Journal entry.
- **Always own the Farsight**: you have the completed Farsight, which shows completion in the
  inventory. Turning it off takes it back on saves where Spool gave it.

#### Flea Festival

- **Score multipliers**: x0.1 to x3.0 for the scores to beat in Juggling, Bouncing and Dodging (default x1.0).
- **Speed multipliers**: x0.25 to x3.00 for the fleas' speed in each game; applies when you enter the festival.

### Map

- **Auto map rooms**: the room you are in is mapped when you open the map, without resting at a bench.
- **Without a quill** and **without the region map** let auto map work before you own a quill or buy the region's
  map. Your save keeps its real quill and maps.
- **Reveal region outline**: shows the rough map of the region you are in without buying it.
- **Shakra stays onsite**: Shakra, the mapper, stays at every spot she visits instead of moving on.

### HUD

- **Auto-hide HUD**: the HUD fades out while you explore (to 0–100 % opacity) and comes back when an enemy is near and
  on screen, in boss and arena fights, when you are hit, when health, silk, rosaries or shards change, and while health
  or silk is below a set share.
- **Recent items**: the last 5 (1–15) items you picked up are listed in the top right. The list is not saved.

### Menus and Saves

- **No right-stick slider snap**: the right stick no longer throws volume sliders to 0 or 10.
- **Return to Bench**: a pause menu button that takes you to your bench like a death, without the rosary loss.
- **Extra save pages**: 99 pages of 4 slots; <kbd>[</kbd> and <kbd>]</kbd> change the page on the save select screen.
- **Save names and moving saves**: under **Menus and Saves → Saves** you can name each save and move a save to
  another slot (1–40; a save already there swaps places). Names show on the save select screen. Slots above 4 need
  extra save pages to be seen. Moving only works from the main menu.
- **Skip intro**: the logo animation at game start plays instantly.

### Visual Effects

- **Background blur**: `Vanilla`, `Off`, or a smoother, higher-resolution `Medium`, `High` or `Very high` (default `Vanilla`).
- **No vignette**: removes the dark vignette around Hornet.
- **No flashes**: removes white flashes (hits, bench rest, failed bind, skill prompt glow).
- **No world rumbles**: stops the random world rumbles (screen shake and sound).

## Installation

Install with r2modman or the Thunderstore app; the dependencies are installed with it. To install manually, put the
contents of `plugins/` into `BepInEx/plugins/ELEVATED-Spool/`.

Requires [BepInExPack Silksong][bepinex], [I18N][i18n], [ModMenu][modmenu] and [Modlist][modlist].

## Configuration

Change the settings in **Options → Mods → Spool**; they apply right away. They are saved in
`BepInEx/config/com.elevated.Spool.cfg`, which appears after the first launch.

<details>
<summary>All settings</summary>

| Section | Key | Default | Description |
| --- | --- | --- | --- |
| Tools.Compass | FreeToBuy | false | The compass costs nothing in the shop. |
| Tools.Compass | AutoEquip | false | Works without a crest slot once owned. |
| Tools.Compass | WithoutOwning | false | Works without a crest slot even before you own it. |
| Tools.MagnetiteBrooch | FreeToBuy | false | The brooch costs nothing in the shop. |
| Tools.MagnetiteBrooch | AutoEquip | false | Works without a crest slot once owned. |
| Tools.MagnetiteBrooch | WithoutOwning | false | Works without a crest slot even before you own it. |
| Tools.MagnetiteBrooch | AttractShellShards | false | Also works on shell shards. |
| Tools.MagnetiteBrooch | AutoPickup | false | Picks loot up instantly instead of pulling it. |
| Tools.Longclaw | AutoEquip | false | Works without a crest slot once owned. |
| Tools.Longclaw | WithoutOwning | false | Works without a crest slot even before you own it. |
| Tools.Longclaw | Range | 1.25 | Needle range multiplier with the Longclaw, 1.0–2.5. |
| Tools.RefundAndReplenish | RefundOnDeath | false | Tools used since the last bench rest come back on death. |
| Tools.RefundAndReplenish | ReplenishWhenIdle | false | Equipped tools refill when unused. |
| Tools.RefundAndReplenish | IdleSeconds | 30 | Seconds unused before refilling starts, 5–120. |
| Tools.RefundAndReplenish | Cost | ShellShards | `Free` or `ShellShards` (bench price). |
| Tools.RefundAndReplenish | Amount | Percentage | `Percentage` or `AllAtOnce`. |
| Tools.RefundAndReplenish | Percent | 25 | Percent of capacity per refill, 5–100. |
| Tools.RefundAndReplenish | IntervalSeconds | 5 | Seconds between refills, 1–30. |
| Tools.AllToolsUnlockable | Silkshots, PurseOrSatchel, Curveclaw, DruidsEye, ClawMirror, SnareSetter, NeedlePhial | false | See above. |
| Tools.SilkspeedAnklets | AutoEquip | false | Work without a crest slot once owned. |
| Tools.SilkspeedAnklets | WithoutOwning | false | Work without a crest slot even before you own them. |
| Tools.SilkspeedAnklets | NoSilkCost | false | Sprinting doesn't drain silk. |
| Tools.Scuttlebrace | FreeToBuy | false | Costs nothing in the shop. |
| Tools.Scuttlebrace | AutoEquip | false | Works without a crest slot once owned. |
| Tools.Scuttlebrace | WithoutOwning | false | Works without a crest slot even before you own it. |
| Collectibles.Rosaries | Multiplier | 1.0 | 1.0–10.0. |
| Collectibles.Rosaries | NeverPermanentlyLost | false | Dying again keeps part of the old cocoon. |
| Collectibles.Rosaries | KeepPercent | 100 | 1–100. |
| Collectibles.Rosaries | CocoonLocation | PreviousDeath | `PreviousDeath`, `LastDeath` or `NearRespawn`. |
| Collectibles.ShellShards | Multiplier | 1.0 | 1.0–10.0. |
| Collectibles.ShellShards | Uncapped | false | No shell shard cap. |
| Collectibles.Rosaries | EnemyDrops | false | Enemies without rosaries drop some. |
| Collectibles.Rosaries | HealthPerRosary | 5 | Enemy health per rosary, 1–50. |
| Collectibles.ShellShards | EnemyDrops | false | Enemies without shards drop some. |
| Collectibles.ShellShards | HealthPerShard | 5 | Enemy health per shard, 1–50. |
| Tools.InjectorBand | AutoEquip | false | Works without a crest slot once owned. |
| Tools.InjectorBand | WithoutOwning | false | Works without a crest slot even before you own it. |
| Tools.WreathOfPurity | AutoEquip | false | Works without a crest slot once owned. |
| Tools.WreathOfPurity | WithoutOwning | false | Works without a crest slot even before you own it. |
| Tools.WreathOfPurity | NoDecay | false | No wear over time. |
| Crests.WitchCrest | BindSize | 1.0 | Tendril size, 1.0–3.0. |
| Crests.WitchCrest | BindSizeWithLongclaw | 1.0 | Tendril size with the Longclaw, 1.0–3.0. |
| Crests.Slots | AnyColour | false | Blue and yellow tools use the other colour's empty slots. |
| Silk.Regen | SilkPerHit | 1 | 1–5. |
| Silk.Regen | ExtraSilkHearts | 0 | 0–10. |
| Silk.Parry | NeedleParrySilk | 0 | 0–9. |
| Silk.Parry | CrossStitchRefund | Off | `Off`, `OnSuccess` (silk back after a successful parry) or `OnFail` (after a missed one). |
| Silk.Parry | CrossStitchSilk | 4 | 1–9. |
| Silk.Clawline | NoSilkCost | false | The Clawline costs no silk. |
| Masks.Regen | Enabled | false | Masks come back over time. |
| Masks.Regen | DelaySeconds | 20 | Seconds after a hit, 5–120. |
| Masks.Regen | IntervalSeconds | 15 | Seconds per mask, 1–60. |
| Masks.Damage | NoDoubleDamage | false | One mask per enemy hit at most. |
| Map | AutoMapScene | false | Map the current room without a bench. |
| Map | WithoutQuill | false | Auto map before owning a quill. |
| Map | WithoutRegionMap | false | Auto map before buying the region's map. |
| Map | RevealRoughRegion | false | Show the current region's outline. |
| Wishes.Deliveries | NoDamage | false | Packages never break. |
| Wishes.Deliveries | NoTimer | false | Timed deliveries never run out. |
| Cosmetics | SkipIntro | false | Instant logo animation. |
| Cosmetics | BackgroundBlur | Vanilla | `Vanilla`, `Off`, `Medium`, `High` or `VeryHigh`. |
| Cosmetics | NoVignette | false | No vignette. |
| Cosmetics | NoFlashes | false | No white flashes. |
| Cosmetics | NoWorldRumble | false | No random world rumbles. |
| Tools.FleaBrew | LongerDuration / DurationSeconds / NoFlashing | false / 60 / false | 5–300 s. |
| Tools.Flintslate | LongerDuration / DurationSeconds / NoFlashing | false / 60 / false | 5–300 s. |
| Tools.Throwing | WhileSprinting | false | Throw tools while sprinting. |
| Crests.AllCrests | CriticalHits | false | Wanderer crits with every crest. |
| Crests.AllCrests | CritChanceBonus | 0.25 | 0–1. |
| Crests.AllCrests | PogoAngle | 0.333 | 0–1: 0 = 45°, 0.333 = 60° (vanilla), 0.5 = 67.5°, 1 = anywhere below horizontal. |
| Crests.ShamanCrest | DiveBind | false | Shaman dive bind. |
| Bind | FullHeal | false | Binds heal to full. |
| Bind | ExtraMasks | 0 | 0 = full, else masks on top, 0–10. |
| Bind | SilkCost | 9 | 1–9. |
| Bind.SilkSuture | Enabled | false | 1 mask at bind start. |
| Bind.SilkSuture | MultibinderSplit | OneOneTwo | `OneOneTwo` or `OneTwoOne`. |
| Bind.SilkSuture | WitchCrest, BeastCrest, ShamanCrest, Maggoted | false | Per-case toggles. |
| Bind.SilkSuture | Lifeblood | false | Also with lifeblood masks. |
| Journal.HuntersJournal | OneKill | false | One kill completes an entry. |
| Journal.Farsight | AlwaysOwned | false | Completed Farsight. |
| Map.Shakra | AlwaysOnsite | false | Shakra stays. |
| Wishes.Quests | GatherAndHunt | Off | `Off`, `AutoComplete`, `OnePickup` or `Multiplier`. |
| Wishes.Quests | Multiplier | 2 | 2–10. |
| FleaFestival | JuggleScore, BounceScore, DodgeScore | 1.0 | 0.1–3.0. |
| FleaFestival | JuggleSpeed, BounceSpeed, DodgeSpeed | 1.0 | 0.25–3.0. |
| HUD.AutoHide | Enabled | false | Auto-hide HUD. |
| HUD.AutoHide | HiddenOpacity / FadeSeconds / LingerSeconds | 0 / 0.5 / 5 | 0–1, 0.1–3 s, 0–30 s. |
| HUD.AutoHide | EnemyDistance | 25 | 5–100. |
| HUD.AutoHide | ShowBelowHealthPercent / ShowBelowSilkPercent | 50 / 0 | 0–100. |
| HUD.RecentItems | Enabled / Count | false / 5 | 1–15. |
| Menus | ReturnToBench | false | Pause menu button. |
| Menus | NoSliderStickSnap | false | Right stick no longer snaps sliders to 0/10. |
| Menus | ExtraSavePages | false | 99 save pages. |
| Menus | SaveFileManager | false | Show save names. |
| Menus | MoveFrom / MoveTo | 1 / 5 | Slots for Move save, 1–40. |

</details>

## Compatibility

Spool replaces these mods. Uninstall them, or turn off the matching Spool setting, so the feature isn't
applied twice:
FreeCompass, MagnetiteBroochPlus, AutoLoot, AlwaysLongClaw, ToolRefund, ReplenishTools, AllToolsUnlockable,
double_rosaries, rosaries_never_permanently_lost, double_shards, NoShardCap, AnkletsNoCostSilk, ClawlineNoCostSilk,
AlwaysHaveQuickbindEffect, maggotCharmNoBreak, WitchBindExtended, FreeEquip, SilkRegenAdjuster, SilkOnNeedleParry,
ReturnSilkOnSuccessCrossStitch, SilksongHealthRegen, NoDoubleDamage, ExtraGeo, AutoMap, EasyDeliveries, FastGameLoad,
Disable Fog and Blur, BackgroundBlurImproved, NoVignettePlugin, NoFlashMod, Refund Silk On Failed Cross Stitch,
AllCrestWillCrit, ShamanDiveBind, BuffBind, CheapBind, SilkSuture, LongerFleaBrew, FlintSlatePlus, SprintAndThrow,
Easy_Journal, EasyQuests, ShakaraAlwaysOnsite, FleaFestivalDifficulty, IntelligentAutoHideHUD, RecentItemsDisplay,
Return_to_Bench, ExtraSaves, SaveFileManagerMod and ShutUpGMS.

## Translations

Menu texts are in `languages/en.json` next to the DLL. To translate, copy it to your language's code (`de.json`,
`fr.json`, …) and translate the text after the colons. See [I18N][i18n] for the language codes.

## Credits

The features are based on these mods; Spool is a fresh implementation:
FreeCompass (x753), MagnetiteBroochPlus (JonathanCordero), AutoLoot and NoShardCap (danielstegink),
AlwaysLongClaw (Arbaz9234), ToolRefund (pseudopulse), ReplenishTools (NarrowsProjects),
AllToolsUnlockable (tetriscat66), Scuttlebraced (Bergbok), double_rosaries, double_shards and
rosaries_never_permanently_lost (BlueRaja), AnkletsNoCostSilk and ClawlineNoCostSilk (CostMillion),
AlwaysHaveQuickbindEffect (kolplayone), maggotCharmNoBreak (remghoost), WitchBindExtended (danielstegink),
FreeEquip (Mhz), SilkRegenAdjuster, SilkOnNeedleParry (avatoxico), ReturnSilkOnSuccessCrossStitch (zenisoft),
SilksongHealthRegen (achintya), NoDoubleDamage (neko), ExtraGeo, AutoMap (whereswolfgang), EasyDeliveries (greg),
FastGameLoad (reinzer), Disable Fog and Blur (aZsfaf), BackgroundBlurImproved (alexkiri), NoVignettePlugin (Zekai),
NoFlashMod (BugWeldingInc), Refund Silk On Failed Cross Stitch and AllCrestWillCrit (Arbaz9234), ShamanDiveBind
(tetriscat66), BuffBind and CheapBind (Cuckson), SilkSuture (Fabulator_K), LongerFleaBrew (danielstegink),
FlintSlatePlus (Mhz), SprintAndThrow (al3ks1s), Easy_Journal (x753), EasyQuests (orthwade), ShakaraAlwaysOnsite
(elesanren), FleaFestivalDifficulty (BobbyTheCatfish), IntelligentAutoHideHUD (Scrimas), RecentItemsDisplay (flibber),
Return_to_Bench (DemoJameson), ExtraSaves (Voidlings), SaveFileManagerMod (mich101mich) and ShutUpGMS (tisawesomeness).

## Bugs

Report bugs with the steps to reproduce and your `BepInEx/LogOutput.log`.

[bepinex]: https://thunderstore.io/c/hollow-knight-silksong/p/silksong_modding/BepInExPack_Silksong/
[i18n]: https://thunderstore.io/c/hollow-knight-silksong/p/silksong_modding/I18N/
[modmenu]: https://thunderstore.io/c/hollow-knight-silksong/p/silksong_modding/ModMenu/
[modlist]: https://thunderstore.io/c/hollow-knight-silksong/p/silksong_modding/Modlist/
