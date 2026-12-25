# Lategame Research: developer notes

For players: [README.md](README.md). Changes by version: [release/CHANGELOG.md](release/CHANGELOG.md).

Plugin GUID `nine78.lategameresearch`. Hard dependencies: Company R&D 0.14.0 or newer and Lategame Upgrades (built against
3.14.3). Soft: LethalConfig, LobbyCompatibility. With Company R&D 0.18.0 or newer, an upgrade another mod already made a
Company R&D project of (Swimming Lessons' lessons) is left to that mod (`Api.HasProject`), so load order does not decide
whether there are two projects for it.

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
`ExcludeUpgrade(upgradeName, reason)`, `IncludeUpgrade(upgradeName, reason)`, `IsExcluded(upgradeName)`: take an
upgrade out altogether. It isn't a research project (`CompanyRnD.Api.TurnOff` on its project, so not in `CRD PROJECTS`),
`GetPurchaseableUpgradeNodes` leaves it out while the store builds its pages (whatever `StoreNotice` and `AlsoBuyInStore`
say), `BuyUpgrade`/`CanBuyUpgrade` refuse it ("Not available: <reason>."), and `SingleSource` refuses every level up.
Levels a save already has stay. Each mod's reason is kept on its own; it's out while any reason is left. Every player's
game needs to call it (the store and the patches run on each game). Used by No Locked Doors (Locksmith, Smarter Lockpick). Best effort stability: documented,
may change before 1.0.

## Where Unlimited stops
From reading each tier upgrade's code (Lategame Upgrades 3.14.3, default settings). The table is in
[README.md](README.md) (collapsed, under Settings); the numbers live in `Limits.cs`.

## Other ways Lategame Upgrades levels an upgrade
Lategame Upgrades can level an upgrade in other ways than its store screen: a player's game asking the host directly
(`HandleUpgradeServerRpc`, open to any client) and its scrap progression mode (apparatus, chance per scrap, scrap
contributions, nearest value at a new quota). With `AlsoBuyInStore` off, a researched upgrade only goes up while its level is
below the researched one: the host refuses other requests, and scrap progression skips researched upgrades (a met quota in
nearest-value mode then levels nothing). Levels a save already had are kept, and nothing goes down.

## Building
`python -I tools/package_release.py` builds Release and makes the zip in `release/`. `tools/make_icon.py` draws the icon.

## Testing
See the table below. Every run: Modpack Builder's smoke test with the Core essentials and Blame Finder.

What the self-tests check: all 63 upgrades are projects, on, crew-wide, and each has scrap that feeds it (2 kinds each
after the spread); her four pairs hidden and the other seven kept, and a pair setting switched off and on; the caps in
both modes and the keep-cap list; the `lgu` store refusing to sell a researched upgrade (and selling it with
AlsoBuyInStore), opened through the real terminal; research to level 2 giving Stimpack level 2 and 40 more health; research
to level 6 going past Lategame Upgrades' 4 with 120 more health, and not going further on its own; a lower research level
never taking a level away; Beekeeper held at its cap; a one-time upgrade (Walkie GPS) unlocked once; Lategame Upgrades'
save holding the level past its cap; and over LAN, the joiner getting the host's levels with the health, the unlock, the
hidden pairs and the store block. Not yet played by two people. Two more checks (the store's page names Company R&D;
asking Lategame Upgrades directly buys nothing) and the `ExcludeUpgrade` check have no passing run recorded in the table below.

![The lgu store says it's researched at Company R&D](docs/lgu-researched-here.png)

<details><summary>Every test run</summary>

| Date | Run | Setup | Result |
|---|---|---|---|
| 2026-12-09 | Self-test (Experimentation) | One player; Core essentials (with Lategame Upgrades 3.14.3), Blame Finder 0.2.2, Company R&D 0.14.0 | 34/34 checks; 0 errors from this mod |
| 2026-12-09 | Two players, LAN (Experimentation) | Same, two copies of the game | 9/9: the joiner gets the host's researched levels past the cap with their effect, the hidden pairs and the store block; 0 differences between the two games |
| 2026-12-12 | Self-test, 0.1.1 (Experimentation) | One player; Core essentials (Lategame Upgrades 3.14.3), Blame Finder, Company R&D 0.18.0, Swimming Lessons 0.2.0 | 35/35 checks; Swimming and Sand Lessons stay Swimming Lessons' projects (no second one here); 0 errors from this mod |

</details>

