# Changelog

## 0.1.5
- Code clean-up; no change in behaviour.

## 0.1.4
Released as a pre-release on 2026-12-19.
- While a lobby is closing, the host no longer asks Lategame Upgrades for a level up (it threw a KeyNotFoundException in
  `LguStore.UpdateUpgrades` as its store was taken down). Levels still owed are asked for again in the next lobby.

## 0.1.3
- For other mods: `Api.ExcludeUpgrade(upgradeName, reason)` takes an upgrade out altogether. It isn't a research project
  (not in `CRD PROJECTS`), the `lgu` store doesn't list or sell it, and nothing else levels it up. `Api.IncludeUpgrade`
  brings it back; `Api.IsExcluded` asks. No Locked Doors uses it for Locksmith and Smarter Lockpick.

## 0.1.2
- The `lgu` store leaves the researched upgrades out. When that's all of them, typing `lgu` shows a short page in the
  store's own style: "Lategame Upgrades are researched through Company R&D now", where to take the scrap, and which
  terminal page lists what researches what. Upgrades left in the store are still sold. New setting `StoreNotice` (on;
  each player's own) to list them as before.
- Research is the only way up: with `AlsoBuyInStore` off, a researched upgrade no longer goes past its researched level
  through Lategame Upgrades' other paths (a player's game asking the host directly, its scrap progression modes). Before,
  those could level it on top of research.

## 0.1.1
- With Company R&D 0.18.0 or newer: an upgrade that another mod has already made a Company R&D project of (Swimming
  Lessons' Swimming and Sand Lessons) is left to that mod instead of becoming a second project, whichever mod loads first.
  With an older Company R&D nothing changes.

## 0.1.0
- First release. Every Lategame Upgrades upgrade is a Company R&D research project; the `lgu` store no longer sells them
  (setting AlsoBuyInStore). No level cap by default, except where more levels would break or do nothing (setting Caps,
  and a list to keep single caps). Four Company R&D projects that a Lategame Upgrade does the same as are hidden
  (Featherfall, Hoarding Exoskeleton, Lockpicker and Zap gun upgrades), seven more can be. Public API. Needs Company R&D
  0.14.0+.
