# Lategame Research (Lethal Company v81)

Every [Lategame Upgrades](https://thunderstore.io/c/lethal-company/p/malco/Lategame_Upgrades/) upgrade becomes a
[Company R&D](https://github.com/9-7-8/company-rnd) research project. Instead of buying an upgrade in the `lgu` store, the
crew researches it with scrap at the R&D bench. Each level researched is one level of the upgrade, for the whole crew.

## What you get

- **One project per upgrade.** Every upgrade Lategame Upgrades has is a Company R&D project with the upgrade's name and a
  one-line description. Upgrades turned off in Lategame Upgrades' settings are off here too.
- **Research is levels.** Level 1 is the first purchase. One-time upgrades have one level.
- **No level cap by default.** Research as far as you like, except where more levels would break something or do nothing
  (table below). One setting brings back Lategame Upgrades' own caps.
- **Scrap matters.** Company R&D spreads the kinds of scrap evenly over the upgrades.
- **No double upgrades.** Company R&D projects that a Lategame Upgrade also does are hidden: Featherfall (Reinforced Boots),
  Hoarding Exoskeleton (Back Muscles), Lockpicker upgrades (Smarter Lockpick) and Zap gun upgrades (Aluminium Coils). Seven
  more pairs are kept by default. Each pair has its own switch.
- **The `lgu` store** leaves researched upgrades out. With all of them researched here, typing `lgu` shows a short page:
  "Lategame Upgrades are researched through Company R&D now", and where to take the scrap.
- **Research is the only way up.** Nothing else in Lategame Upgrades (another player's store, its scrap progression) takes a
  researched upgrade past its researched level. Levels a save already had are kept.

## What it needs

- Lethal Company v81, BepInEx 5, Company R&D 0.14.0 or newer and Lategame Upgrades (built against 3.14.3).
- **Everyone in the lobby needs it** (LobbyCompatibility knows). The host's research and settings count.
- Works with LethalConfig, Swimming Lessons (its lessons stay its own projects) and No Locked Doors.

## Settings

In `BepInEx/config/nine78.lategameresearch.cfg`, or in game with LethalConfig.

| Setting | Default | What it does |
|---|---|---|
| `General/Caps` | Unlimited | `Unlimited`, or `LategameUpgrades` to keep Lategame Upgrades' own number of levels |
| `General/StoreNotice` | on | Each player's own. Off: the `lgu` store lists the upgrades as before, and choosing one says it is researched |
| `General/AlsoBuyInStore` | off | Lets players buy researched upgrades in the store as well. Keep it the same for every player |
| `Upgrades/LeaveInStore` | empty | Upgrades that stay in the store and are not research projects |
| `Upgrades/KeepLategameUpgradesCap` | empty | Upgrades that keep Lategame Upgrades' cap |
| `Superseded/Hide...` | 4 on, 7 off | One switch per pair |

<details><summary>Where Unlimited stops</summary>

Levels count from 1 = first purchase.

| Upgrade | Stops at | Why |
|---|---|---|
| Bullet Resistance, Explosion Resistance | 4 | Damage is fully blocked at 4; past it the cut goes over 100% and a hit would heal |
| Lithium Batteries | 10 | Past it the battery drain turns negative and items charge forever |
| Beekeeper, Better Scanner | Lategame Upgrades' cap | Their best part (hive value, scanning through walls) needs exactly the top level |
| Protein Powder | 3 | Its crit only works at exactly this level (Lategame Upgrades' own prices never reach it) |
| Running Shoes | 5 | Quieter footsteps only at exactly this level (same) |
| Hunter | 4 | Its last sample tier (Forest Keeper); more levels add nothing |
| Fusion Matter | 3 | Every item category is allowed by then |
| Aluminium Coils 10, Baby Pacifier 7, Back Muscles 6, Bigger Lungs 22, Carbon Kneejoints 5, Charging Booster 10, Deeper Pockets 3, Efficient Engines 18, Hiking Boots 4, Item Duplicator 6, Life Insurance 5, Market Influence 17, Medical Nanobots 8, NV Headset Batteries 7, Oxygen Canisters 5, Particle Infuser 9, Quantum Disruptor 9, Reinforced Boots 9, Rubber Boots 5, Scrap Keeper 4, Sleight of Hand 8, TZP Buffer 7 | as listed | Lategame Upgrades caps the effect there, so more research would only use up scrap |

Every other tier upgrade keeps getting better forever (for example Stimpack: 20 more health a level).

</details>

## Install

Download the zip from [Releases](https://github.com/9-7-8/LC_LategameResearch/releases) and import it in your mod manager, with
Company R&D and Lategame Upgrades.

## Known limits

- With `AlsoBuyInStore` on for a player but off for the host, that player's store takes the credits and the host refuses the
  level. Keep it the same for everyone.
- Upgrades other mods add to Lategame Upgrades count only if those mods load first.
- A pair only hides while its upgrade is researched here.

## Testing

Pre-release. Tested with automated self-tests in the game, alone and with two copies of the game over LAN. Not yet played by
two people. Details in [DEVELOPERS.md](DEVELOPERS.md#testing).

![The lgu store says it's researched at Company R&D](docs/lgu-researched-here.png)

## Licence and credits

Code: GPL-3.0, see [LICENSE](LICENSE). No code from Lategame Upgrades; it calls Lategame Upgrades' public API and patches nine
of its methods. Lategame Upgrades is by malco; Company R&D is ours.

For developers (how it works, patched methods, public API, test runs): [DEVELOPERS.md](DEVELOPERS.md).
