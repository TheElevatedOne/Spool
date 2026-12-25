# Spool

![Static Badge](https://img.shields.io/badge/CLAUDE-VIBECODED?style=for-the-badge&logo=claude&label=VIBECODED&labelColor=%23333333&color=%23de7356)

<p align="center"><img src="icon.png" alt="Spool icon: the game's silk spool wound with white silk, in the frame of the game's achievement icons" width="128"></p>

A BepInEx mod for Hollow Knight: Silksong that bundles many small quality-of-life mods into one, each toggleable in
**Options → Mods → Spool**.

The full feature list and settings are on the mod page: [README_MOD.md](README_MOD.md).

## Installation

Install it from [Thunderstore](https://thunderstore.io/c/hollow-knight-silksong/p/ELEVATED/Spool/) with r2modman or
the Thunderstore app; the dependencies come with it. To install by hand, download the zip from
[Releases](https://github.com/TheElevatedOne/Spool/releases), and put the contents of its `plugins/` folder into
`BepInEx/plugins/ELEVATED-Spool/`. It needs BepInExPack Silksong, I18N, ModMenu and Modlist.

## Building

Requirements: .NET SDK 8+, Silksong installed through Steam, and an r2modman profile with
BepInExPack_Silksong and ModMenu installed (the build references their DLLs).

```sh
make build      # bin/Release/Spool.dll
make install    # copy into the r2modman profile
make package    # dist/ELEVATED-Spool-<version>.zip for Thunderstore
make check      # after a game update: patch targets and names against the game, without starting it
```

Default paths are in the `Makefile`; override them with
`make install SILKSONG_DIR=/path/to/game PROFILE_DIR=/path/to/profile`.

Package settings (version, description, dependencies) are in `thunderstore.conf`. `package.sh` checks that the
version matches `PluginVersion` in `src/SpoolPlugin.cs` and that the icon is a 256×256 PNG.

## Layout

| Path | Contents |
| --- | --- |
| `src/Settings.cs` | All config entries |
| `src/Menu.cs` | The in-game ModMenu screens |
| `src/AutoEquip.cs` | Slotless tools, free shop items, Longclaw range |
| `src/Brooch.cs` | Magnetite Brooch shards and instant pickup |
| `src/Silk.cs` | Free Anklets and Clawline, silk per hit, Silk Hearts, parry silk, Cross Stitch refund |
| `src/Crests.cs` | Witch Crest bind size, any-colour slots, Wreath of Purity |
| `src/Masks.cs` | Mask regen, no double damage |
| `src/EnemyDrops.cs` | All enemies drop rosaries and shards |
| `src/Map.cs` | Auto map |
| `src/Wishes.cs` | Easy deliveries |
| `src/Cosmetics.cs` | Skip intro, blur, vignette, flashes |
| `src/ToolRefund.cs` | Refund on death, idle replenish |
| `src/ToolUnlocks.cs` | All Tools Unlockable |
| `src/Currency.cs` | Multipliers, shard cap, death cocoon |
| `src/Bind.cs` | Bind heal, bind cost, Silk Suture |
| `src/ShamanDive.cs` | Crits for every crest, Shaman Crest dive bind |
| `src/Pogo.cs` | Pogo angle |
| `src/ToolBuffs.cs` | Flea Brew, Flintslate, throw while sprinting |
| `src/Journal.cs` | Easy journal, Farsight |
| `src/Quests.cs` | Easy gather and hunt wishes |
| `src/Shakra.cs` | Shakra always onsite, no world rumbles |
| `src/FleaFestival.cs` | Flea Festival multipliers |
| `src/SaveMenus.cs` | Return to Bench, extra save pages |
| `src/Fsm.cs` | PlayMaker helpers |
| `src/MenuIcons.cs` | Tool and category icons in the menu, taken from the game's sprites |
| `src/MenuDependents.cs` | Indented sub-options, locked while their main option is off |
| `src/PogoPreview.cs` | The stick zone picture next to the Pogo Angle slider |
| `src/SliderValueAlign.cs` | Keeps slider values on one line, right of the slider |
| `src/Hud/AutoHideHud.cs` | Auto-hide HUD |
| `src/Hud/RecentItems.cs` | Recent items list |
| `src/SaveManager.cs` | Save names, moving saves |
| `languages/en.json` | Menu texts (I18N) |
| `icon.png` | A spool of silk: the game's HUD spool with its core relit as wound silk, in the game's achievement frame. Made by `tools/make_icon.py` from the extracted sprites |
| `tests/PatchCheck`, `tests/NameCheck` | `make check`: every Harmony target and every PlayMaker, object, tool and sprite name against the installed game |

## License

MIT, see [LICENSE](LICENSE).
