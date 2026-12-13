# Lategame Research (Lethal Company v81)

Every [Lategame Upgrades](https://thunderstore.io/c/lethal-company/p/malco/Lategame_Upgrades/) upgrade becomes a
[Company R&D](https://github.com/9-7-8/company-rnd) research project. Instead of buying an upgrade in the `lgu` store, the
crew researches it with scrap at the R&D bench; each level researched is one level of the upgrade, for the whole crew.
Upgrades can be researched past Lategame Upgrades' own cap, and Company R&D projects that a Lategame Upgrade does the same
as are hidden.

Needs Company R&D 0.14.0 or newer and Lategame Upgrades (built against 3.14.3). Everyone in the lobby needs it
(LobbyCompatibility knows). The host's research and settings count.

## What it does
- **One project per upgrade.** Every upgrade Lategame Upgrades has (its own list of upgrade types, so upgrades other mods
  add to it count too, if they load first) is a Company R&D project with the upgrade's name and a one-line description.
  With Company R&D 0.18.0+, an upgrade another mod already made a Company R&D project of (Swimming Lessons' lessons) is
  left to that mod (`Api.HasProject`), so load order no longer decides whether there are two projects for it.
  Upgrades turned off in Lategame Upgrades' settings are turned off in Company R&D as well.
- **Which scrap feeds which upgrade:** nothing hand-made. Company R&D's even scrap spread gives every project without a
  recipe its share (the average number of kinds of scrap per project), from the scrap that feeds the fewest projects.
- **Research = levels.** Level 1 is the first purchase. One-time upgrades have one level.
- **The `lgu` store** (0.1.2) leaves the researched upgrades out of its list. With all of them researched here, typing
  `lgu` shows a short page in the store's own box: "Lategame Upgrades are researched through Company R&D now", where to
  take the scrap, and `RND PROJECTS` (`RND ITEMS` before Company R&D 0.18.0) to see which scrap researches what. Upgrades
  left in the store (`LeaveInStore`) are listed and sold as usual. Setting `StoreNotice` (each player's own, on by default)
  off: the store lists them as before, and choosing one says it's researched at Company R&D and shows its level. Setting
  `AlsoBuyInStore` lets players buy them as well. The `lgu` command itself stays: hidden, typing it would only get the
  terminal's "not a word" reply.
- **Research is the only way up** (0.1.2). Lategame Upgrades can level an upgrade in other ways than its store screen: a
  player's game asking the host directly (`HandleUpgradeServerRpc`, open to any client) and its scrap progression mode
  (apparatus, chance per scrap, scrap contributions, nearest value at a new quota). Those never added to research, but they
  could take an upgrade above its researched level. With `AlsoBuyInStore` off, a researched upgrade now only goes up while
  its level is below the researched one: the host refuses other requests, and scrap progression skips researched upgrades
  (a met quota in nearest-value mode then levels nothing). Levels a save already had are kept, and nothing goes down.
  Keep `AlsoBuyInStore` the same for every player: with it on for a player but off for the host, that player's store
  would take the credits and the host would refuse the level.
- **Caps** (`Caps`): `Unlimited` (default) lets you research as far as you like, except where more levels would break
  something or do nothing (below). `LategameUpgrades` keeps Lategame Upgrades' own number of levels. A list keeps the cap
  for single upgrades.
- **Superseded pairs** (one setting each): hidden by default are Featherfall (Reinforced Boots), Hoarding Exoskeleton
  (Back Muscles), Lockpicker upgrades (Smarter Lockpick) and Zap gun upgrades (Aluminium Coils). Kept by default: TZP,
  shovel, shotgun and jetpack upgrades, Float Vest, Trap Jammer, Hushed Steps. A pair only hides while its upgrade is
  researched here.

### Where Unlimited stops
From reading each tier upgrade's code (Lategame Upgrades 3.14.3, default settings). Levels count from 1 = first purchase.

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

## How it works
- **At start** (`Plugin.Awake`, after both dependencies): reads `UpgradeBus.upgradeTypes` (filled in Lategame Upgrades'
  Awake) and each type's `UPGRADE_NAME`, and adds a project per upgrade with `CompanyRnD.Api.AddLevels` (id
  `lgu_<name>`).
- **`UpgradeBus.BuildCustomNodes` postfix** (every game, when Lategame Upgrades builds its upgrade list, after the host's
  settings arrive): matches each project to its node; `CompanyRnD.Api.TurnOff` for upgrades with no node; sets
  `SharedUpgrade = true` on every node (research is crew-wide); `CompanyRnD.Api.SetMaxLevel` for the caps; the pairs
  (`TurnOff` on Company R&D's own projects; Company R&D sends the host's choice to everyone).
- **Host loop** (once a second, from 8 s after `LguStore.Awake`, when Lategame Upgrades has put its saved levels back):
  an upgrade whose node is below `CompanyRnD.Api.GetLevel` goes up one level through
  `MoreShipUpgrades.API.UpgradeApi.TriggerUpgradeRankup`, Lategame Upgrades' own path for a purchase: it reaches every
  player and Lategame Upgrades saves it. It waits for each level to land before asking again, and never takes a level away.
- **`UpgradeStoreApplication.Initialization` prefix/postfix and `UpgradeApi.GetPurchaseableUpgradeNodes` postfix**
  (`StoreNotice.cs`): only while the store builds its pages, the researched upgrades are taken out of the list; if that
  empties it, the text of Lategame Upgrades' own "There are no upgrades for purchase." page is swapped for the notice
  (its title, box and Leave stay).
- **`LguStore.HandleUpgradeServerRpc` prefix** (host's run of the RPC only), **`ItemProgressionManager.RankUpUpgrade`
  prefix** and **`ItemProgressionManager.SelectNearestValueUpgrade` postfix** (`SingleSource.cs`): a researched upgrade
  goes up only while Lategame Upgrades' level is below `CompanyRnD.Api.GetLevel`; downgrades pass.
- **`UpgradeStoreApplication.BuyUpgrade` prefix:** for a researched upgrade, shows Lategame Upgrades' own error screen
  ("Researched at the Company R&D bench with scrap, not bought here. Level 2 (no cap).") instead of the purchase menu.
  **`UpgradeStoreApplication.CanBuyUpgrade` prefix:** reports it as not buyable. Both also refuse an upgrade past Lategame
  Upgrades' cap even with `AlsoBuyInStore` (its refund price there would be `int.MaxValue`).

Game methods patched: `MoreShipUpgrades.Managers.UpgradeBus.BuildCustomNodes` (postfix),
`MoreShipUpgrades.Managers.LguStore.Awake` (postfix, records the time),
`MoreShipUpgrades.UI.Application.UpgradeStoreApplication.BuyUpgrade` and `.CanBuyUpgrade` (prefixes), `.Initialization`
(prefix, postfix, finalizer), `MoreShipUpgrades.API.UpgradeApi.GetPurchaseableUpgradeNodes` (postfix),
`MoreShipUpgrades.Managers.LguStore.HandleUpgradeServerRpc` (prefix), `MoreShipUpgrades.Managers.ItemProgressionManager.RankUpUpgrade`
(prefix) and `.SelectNearestValueUpgrade` (postfix). Nothing in the base game.

## Public API
`LategameResearch.Api` (depend on `nine78.lategameresearch`): `GetResearchedUpgrades()`, `GetProjectId(upgradeName)` (for
`CompanyRnD.Api.GetLevel`), `IsResearchProject(upgradeName)`, `GetCap(upgradeName)`.
`ExcludeUpgrade(upgradeName, reason)`, `IncludeUpgrade(upgradeName, reason)`, `IsExcluded(upgradeName)` (0.1.3): take an
upgrade out altogether. It isn't a research project (`CompanyRnD.Api.TurnOff` on its project, so not in `CRD PROJECTS`),
`GetPurchaseableUpgradeNodes` leaves it out while the store builds its pages (whatever `StoreNotice` and `AlsoBuyInStore`
say), `BuyUpgrade`/`CanBuyUpgrade` refuse it ("Not available: <reason>."), and `SingleSource` refuses every level up.
Levels a save already has stay. Each mod's reason is kept on its own; it's out while any reason is left. Every player's
game needs to call it (the store and the patches run on each game). Used by No Locked Doors (Locksmith, Smarter Lockpick). Best effort stability: documented,
may change before 1.0.

## Testing
See the table below. Every run: Modpack Builder's smoke test with the Core essentials and Blame Finder.

What the self-tests check: all 63 upgrades are projects, on, crew-wide, and each has scrap that feeds it (2 kinds each
after the spread); her four pairs hidden and the other seven kept, and a pair setting switched off and on; the caps in
both modes and the keep-cap list; the `lgu` store refusing to sell a researched upgrade (and selling it with
AlsoBuyInStore), opened through the real terminal; research to level 2 giving Stimpack level 2 and 40 more health; research
to level 6 going past Lategame Upgrades' 4 with 120 more health, and not going further on its own; a lower research level
never taking a level away; Beekeeper held at its cap; a one-time upgrade (Walkie GPS) unlocked once; Lategame Upgrades'
save holding the level past its cap; and over LAN, the joiner getting the host's levels with the health, the unlock, the
hidden pairs and the store block. Not yet played by two people. 0.1.2 adds two checks (the store's page names Company R&D;
asking Lategame Upgrades directly buys nothing); 0.1.2 is built and checked in code, not run in the game yet.

![The lgu store says it's researched at Company R&D](docs/lgu-researched-here.png)

<details><summary>Every test run</summary>

| Date | Run | Setup | Result |
|---|---|---|---|
| 2026-12-09 | Self-test (Experimentation) | One player; Core essentials (with Lategame Upgrades 3.14.3), Blame Finder 0.2.2, Company R&D 0.14.0 | 34/34 checks; 0 errors from this mod |
| 2026-12-09 | Two players, LAN (Experimentation) | Same, two copies of the game | 9/9: the joiner gets the host's researched levels past the cap with their effect, the hidden pairs and the store block; 0 differences between the two games |
| 2026-12-12 | Self-test, 0.1.1 (Experimentation) | One player; Core essentials (Lategame Upgrades 3.14.3), Blame Finder, Company R&D 0.18.0, Swimming Lessons 0.2.0 | 35/35 checks; Swimming and Sand Lessons stay Swimming Lessons' projects (no second one here); 0 errors from this mod |

</details>

## Credits
Code: GPL-3.0. No code from Lategame Upgrades; it calls Lategame Upgrades' public API and patches nine of its methods.
