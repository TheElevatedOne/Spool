# Spool

![Static Badge](https://img.shields.io/badge/CLAUDE-VIBECODED?style=for-the-badge&logo=claude&label=VIBECODED&labelColor=%23333333&color=%23de7356)

![Icon](https://raw.githubusercontent.com/TheElevatedOne/Spool/refs/heads/main/icon.png)

Many small quality-of-life mods for Hollow Knight: Silksong in one package, so you install one mod instead of fifty.
Every feature can be turned on or off in-game under **Options → Mods → Spool**, and **every setting starts off**,
so the game plays vanilla until you turn something on.
**Active Features** at the top of the menu lists everything you have changed from its default, with its value.

## Features

The sections below follow the in-game menu, and the **bold** names are the option names you see there.

### Tools

**Compass**, **Magnetite Brooch**, **Longclaw**, **Silkspeed Anklets**, **Scuttlebrace**, **Injector Band** and
**Wreath of Purity** each have their own screen with:

- **Auto Equip**: the tool works without a crest slot once you own it. You can still put it in a slot; it just
  doesn't need one.
- **Equip Without Owning**: the same, even before you have found or bought it.
- **Free to Buy** (Compass, Magnetite Brooch and Scuttlebrace): it costs nothing in the shop.

Some screens have more:

| Screen | Option | What it does |
| --- | --- | --- |
| Magnetite Brooch | **Shell Shard Magnet** | Also pulls shell shards, not only rosaries. |
| Magnetite Brooch | **Auto Pickup** | Picks loot up instantly instead of pulling it. |
| Longclaw | **Longclaw Range** | x1.00 to x2.50 (the game uses x1.25). |
| Silkspeed Anklets | **No Silk Cost** | Sprinting no longer drains silk. |
| Wreath of Purity | **No Decay** | It no longer wears out over time. Maggot hits still break it. |
| Flea Brew | **Longer Flea Brew** | Flea Brew lasts **Flea Brew Duration**: 60 s by default, 5–300 s (the game uses 10 s). |
| Flea Brew | **No Flea Brew Flashing** | Hornet no longer flashes while Flea Brew is active. |
| Flintslate | **Longer Needle Coating** | Fire and poison coatings (also the Pollip Pouch's) last **Coating Duration**: 60 s by default, 5–300 s. |
| Flintslate | **No Coating Flashing** | Hornet no longer flashes while her needle is on fire or poisoned. |

**Throw Tools While Sprinting**: any tool can be thrown while sprinting.

**Tool Refund & Replenish**

- **Refund on Death**: tools you used since your last bench rest come back for free when you die.
- **Refill When Not Using Tools**: equipped tools refill once you haven't used any tool for a while. Moving and
  needle attacks don't matter; using any tool restarts the wait.
    - **Refill After Idle**: how long to wait, 5–120 s (default 30 s).
    - **Replenish Cost**: `Free`, or `Shell Shards` (what a bench would charge).
    - **Replenish Amount**: `Percentage` refills **Percent per Refill** (5–100 %, default 25 %) every
      **Refill Interval** (1–30 s, default 5 s); `All at Once` refills everything.

**All Tools Unlockable** (each option separately)

- **Silkshots**: owning one Silkshot unlocks the other two.
- **Purse or Satchel**: owning Dead Bug's Purse or the Shell Satchel unlocks the other.
- **Curveclaw**, **Druid's Eye** and **Claw Mirror**: you keep the tool after upgrading it.
- **Snare Setter**: comes back in Act 3.
- **Needle Phial**: comes back once you have the Plasmium Gland.

### Crests

- **Witch Bind Size** and **Longclaw Bind Size**: the Witch Crest's bind tendrils grow up to x3.00, without and
  with the Longclaw.
- **Any-Colour Slots**: when all slots of a blue or yellow tool's colour are full, it goes into an empty slot of the
  other colour.
- **Critical Hits with Every Crest**: the Wanderer Crest's critical hits work with any crest while you have 9 or more
  silk.
    - **Crit Chance Bonus**: 0–100 % (default +25 %).
- **Pogo Angle**: how far to the side of straight down the stick can point and still pogo in the air. 33 % (60°) is
  vanilla and the default. Lower narrows it down to 45° (0 %); higher widens it, so you can keep moving while you pogo:
  50 % is 67.5° and 100 % is anywhere below horizontal. A picture of the stick zone shows next to the slider.
- **Shaman Crest Dive Bind**: the falling bind has no height limit, falls twice as fast with the Injector Band, and
  hits enemies on the way down and with a shockwave on landing.

### Healing

Bind, silk and masks are on one screen.

#### Bind

- **Bind Heals to Full**: binding heals all your masks instead of 3. The Beast Crest's rage and the Witch Crest's
  tendrils heal without their usual cap.
    - **Extra Masks per Bind**: 0 heals to full; any other number (1–10) heals that many masks on top of a normal
      bind.
- **Bind Silk Cost**: binding needs 1–9 silk (the game uses 9). Silk above the cost is kept.
- **Silk Suture**: a healing bind gives 1 mask the moment it starts and the rest when it completes, so an interrupted
  bind still heals 1. Total healing stays the same.
    - **Multibinder Split**: how the Multibinder's 4 masks are split after the first: `1 + 1 + 2` or `1 + 2 + 1`.
    - **Witch Crest Suture**, **Beast Crest Suture**, **Shaman Crest Suture**, **Suture While Maggoted** and
      **Suture with Lifeblood**: the same for those binds.

#### Silk

- **Silk per Hit**: 1–5 silk for each needle hit (default 1, the game's value).
- **Extra Silk Hearts**: 0–10 more Silk Hearts on top of yours, each regenerating one more silk (default 0).
- **Silk on Needle Parry**: 0–9 silk when your needle clashes with an attack (default 0).
- **Cross Stitch Refund**: silk back after a `Successful Parry` or after a `Missed Parry` with Cross Stitch.
    - **Cross Stitch Silk**: 1–9 silk (default 4).
- **Free Clawline**: the Clawline costs no silk.

#### Masks

- **Mask Regen**: masks come back while you aren't hit.
    - **Mask Regen Delay**: time without being hit before the first mask, 5–120 s (default 20 s).
    - **Mask Regen Interval**: then one mask every 1–60 s (default 15 s).
- **No Double Damage**: every enemy hit takes one mask at most.

### Collectibles

#### Rosaries

- **Rosary Multiplier**: x1.0 to x10.0 in steps of 0.1. Fractions round up or down at random, so x1.5 gives 1.5 times
  as many on average. Rosary strings in shops cost the same multiple, so buying and breaking them gains nothing.
- **Rosaries Never Lost**: if you die again before reaching your cocoon, the rosaries aren't lost.
    - **Rosaries Kept**: the cocoon keeps 1–100 % of them (default 100 %).
    - **Cocoon Location**: the cocoon stays at the `Previous Death`, moves to the `Last Death`, or appears
      `Near Respawn` at the bench.
- **All Enemies Drop Rosaries**: enemies without their own rosary drop drop some.
    - **Enemy HP per Rosary**: one rosary per 1–50 points of the enemy's health (default 5).

#### Shell Shards

- **Shard Multiplier**: x1.0 to x10.0, like the rosary multiplier.
- **Uncapped Shards**: no limit on how many shell shards you can carry.
- **All Enemies Drop Shards** and **Enemy HP per Shard**: like the rosary options above.

### Wishes

- **Unbreakable Deliveries**: delivery packages no longer break from hits, walls, death or fast travel.
- **No Delivery Timer**: timed deliveries, like the Courier's Rasher, no longer run out.
- **Gather and Hunt Wishes**: `Auto-Complete` fills a wish's targets when you accept it, `One Pickup` fills a target
  with one item or kill, `Multiplier` counts each item or kill several times.
    - **Wish Item Multiplier**: 2–10 (default 2).

#### Journal

- **One Kill per Journal Entry**: one kill completes an enemy's Hunter's Journal entry.
- **Always Own the Farsight**: you have the completed Farsight, which shows completion in the inventory. Turning it
  off takes it back on saves where Spool gave it.

#### Flea Festival

- **Juggling Scores**, **Bouncing Scores** and **Dodging Scores**: x0.1 to x3.0 for the scores to beat (default x1.0).
- **Juggling Speed**, **Bouncing Speed** and **Dodging Speed**: x0.25 to x3.00 for the fleas' speed; applies when you
  enter the festival.

### Map

- **Auto Map Rooms**: rooms appear on your map as you enter them, no bench rest needed.
    - **Map Without Region Map**: rooms are mapped even before you buy that area's map from Shakra.
- **Reveal Region Outline**: shows the outline of the area you are in, even without its map.
- **Map Without Quill**: both options above work even before you have a quill. Your save keeps its real quill and
  maps.
- **Shakra Stays Onsite**: Shakra, the mapper, stays at every spot she visits instead of moving on.

### HUD

- **Auto-Hide HUD** (its own screen): the HUD fades out while you explore and comes back when an enemy is near and on
  screen, in boss and arena fights, when you are hit, when health, silk, rosaries or shards change, and while health
  or silk is low.
    - **Hidden HUD Opacity**: 0–100 % (default 0 %).
    - **Fade-Out Time**: 0.1–3 s (default 0.5 s).
    - **Linger Time**: how long the HUD stays after a fight, hit or pickup, 0–30 s (default 5 s).
    - **Enemy Show Distance**: 5–100 (default 25, about one screen).
    - **Show at Low Health** and **Show at Low Silk**: below this share, 0–100 % (defaults 50 % and 0 %).
- **Recent Items**: the last items you picked up are listed in the top right. The list is not saved.
    - **Recent Items Shown**: 1–15 (default 5).

### Menus and Saves

- **Return to Bench**: a pause menu button that takes you to your bench like a death, without the rosary loss.
- **No Right-Stick Slider Snap**: the right stick no longer throws volume and other sliders to 0 or 10.
- **Skip Intro**: the logo animation at game start plays instantly.
- **Extra Save Pages**: up to 99 pages of 4 save slots; <kbd>[</kbd> and <kbd>]</kbd> change the page on the save
  select screen.
- **Show Save Names**: shows your own names for saves on the save select screen.
- **Saves** (its own screen): **Name of Slot 1**, **2**, … set those names. **Move Save from Slot**,
  **Move Save to Slot** and **Move Save** move a save to another slot (1–40; a save already there swaps places).
  Slots above 4 need **Extra Save Pages** to be seen. Moving only works from the main menu.

### Visual Effects

- **Background Blur**: `Vanilla`, `Off`, or a smoother, higher-resolution `Medium`, `High` or `Very High`
  (default `Vanilla`).
- **No Vignette**: removes the dark vignette around Hornet.
- **No Flashes**: removes the white flashes when you are hit, rest at a bench or fail a bind.
- **No World Rumbles**: stops the random world rumbles (screen shake and sound).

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

Made for Hollow Knight: Silksong 1.1 and tested on version 1.1.33502.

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

Report bugs on [GitHub issues](https://github.com/TheElevatedOne/Spool/issues) with the steps to reproduce and your
`BepInEx/LogOutput.log`.

[bepinex]: https://thunderstore.io/c/hollow-knight-silksong/p/silksong_modding/BepInExPack_Silksong/
[i18n]: https://thunderstore.io/c/hollow-knight-silksong/p/silksong_modding/I18N/
[modmenu]: https://thunderstore.io/c/hollow-knight-silksong/p/silksong_modding/ModMenu/
[modlist]: https://thunderstore.io/c/hollow-knight-silksong/p/silksong_modding/Modlist/
