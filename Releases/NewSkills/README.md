# New Skills

Adds 13 new skills, a new negative trait and a new interest group for Duplicants —
fresh progression options that keep the vanilla feel of the game.

![New Skills](preview.png)

> ⚠️ **Safe to add to existing saves.** To remove it, first delete any Duplicant that
> has learned these skills or carries the *Mindless* trait, then remove the mod.
> Always back up your save before changing mods.

## Features

### New interest group: Mindset (Science)

| Skill | Effect |
|---|---|
| **Excavation: Long Arms** | Dig, build, supply and demolish at +1 range |
| **Excavation: Optimized Digging I** | +5% mass excavation efficiency |
| **Excavation: Optimized Digging II** | +5% mass excavation efficiency |
| **Excavation: Optimized Digging III** | +10% mass excavation efficiency |
| **Excavation: Demolish Neutronium** | Dig through Neutronium blocks (also applies to *Rocket Expanded* excavation mechanics) |
| **Supply: Carrying 3** | +1200 cargo capacity |
| **Suits: Suit Swimming Training** | Removes the swimming penalty while wearing an Atmosuit |
| **Mindset: Very Stylish** | +15 Duplicant decor |
| **Mindset: Stimulus** | +5 vigor (if bionic: −5 kg gear oil per cycle) |
| **Mindset: Joy Peaks** | Doubles the chance of becoming Overjoyed |
| **Mindset: Stay Calm** | −5% stress per cycle (if bionic: −10% per cycle) |
| **Mindset: Lead Skin** | Absorbs 25% less radiation |
| **Mindset: Atomic Metabolism** | Eliminates 120 rads per cycle |

### New traits

- **Positive** — grants starting skills to the Duplicant at no morale cost.
- **Negative: Mindless** — the Duplicant cannot learn skills from the *Mindset* interest group.

### Base game adjustments

| Change | Detail |
|---|---|
| Cooking III | Badge updated to the correct tier |
| Neutronium Dig | New icon for digging Neutronium |
| Mechatronics Engineer | Now requires Construction II |
| Suits | No longer require the Piloting skill |
| Excavation attribute | +1 excavated mass efficiency per 2 attribute points, capped at +15 at 30 points |

## Installation

**Steam Workshop** — subscribe and enable the mod in the Mods menu.

**Manual** — download the latest release and copy the `NewSkills` folder into
Documents\Klei\OxygenNotIncluded\mods\local\


then enable the mod in-game. The folder needs only `NewSkills.dll`, `mod.yaml`,
`mod_info.yaml` and `preview.png`.

## Compatibility

Tested on a full-DLC save with 200+ active mods.

**Works well with**
- Bionic Overclock
- Bionics Expanded
- Rocket Expanded

**Known incompatible**
- *Optimized Digging* — this mod already incorporates it (and adds ids for old-save
  compatibility), so it is not needed.
- *Rebalanced Skills* — no crash, but it reorders the same skills; not needed.
- *Demolish Neutronium* — edits the same lines.
- *Long Arms*, *Reach Extend* and any mod that increases range — edits the same game
  code lines and crashes.
- *In Atmo Suit Swim Penalty* — edits the same code lines.

## Translations

The mod is fully translatable through `.po` files in the `translations` folder.
Open an issue or send a pull request to submit a language.

| Language | Status |
|---|---|
| English | Native |
| Português (Brasil) | Done |

## Future plans

- More skills
- Configurable values via the in-game mod menu
- Custom hats

## Credits & inspiration

This mod incorporates the idea and code of the original
[Optimized Digging](https://steamcommunity.com/sharedfiles/filedetails/?id=3525432758)
mod, reworked to fix the *Demolish Neutronium* bug. All credit for the original idea
goes to its author; this part will be removed if the author requests it.

## Building from source

Requires the .NET SDK and an Oxygen Not Included installation.

dotnet build -c Release


The merged DLL is written to `bin\Release\netstandard2.1\NewSkills.dll`, and the
ready-to-ship folder to `..\Releases\NewSkills\`.

## License

MIT