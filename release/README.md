# Lategame Research

**Your upgrades, earned with scrap, not bought with credits.**

Lategame Upgrades gives you 60+ ship and crew upgrades, but late in a run you buy them all and the money stops
meaning anything. Lategame Research turns every one of them into a **Company R&D research project**: bring the right scrap
to the R&D bench and research Bigger Lungs, Stimpack, Hunter or Night Vision level by level, for the whole crew.

- **Every upgrade is research.** All of Lategame Upgrades' upgrades show up at the Company R&D bench and on the RND
  terminal pages. Each level researched is one level of the upgrade, for everyone.
- **No level cap.** Keep researching Stimpack for more and more health, Running Shoes, Strong Legs and dozens more. Upgrades
  that would break past a point (a damage cut over 100%) stop there, and those already maxed stop wasting your scrap.
  Prefer the original caps? One setting.
- **Scrap matters.** Which scrap feeds which upgrade is spread evenly by Company R&D, so finding the right junk becomes a
  reason to visit a moon.
- **No double upgrades.** Company R&D projects that a Lategame Upgrade already does (Featherfall and Reinforced Boots both
  cut fall damage) are hidden. Every pair has its own switch.
- **The `lgu` store** says it plainly: "Lategame Upgrades are researched through Company R&D now", and how to get
  there. Upgrades you leave in the store are still sold there. Want the full list, or both ways? A setting each.
- **Research is the only way up.** Nothing else of Lategame Upgrades' (another player's store, its scrap progression)
  takes a researched upgrade past its researched level.
- **Credits matter again.** Spend them on Company R&D's scrap store, moons and gear instead.

## Good to know

- Needs Lethal Company v81, [Company R&D](https://thunderstore.io/c/lethal-company/p/9_7_8/CompanyRnD/) 0.14.0 or newer and
  [Lategame Upgrades](https://thunderstore.io/c/lethal-company/p/malco/Lategame_Upgrades/).
- Everyone in the lobby needs the mod. The host's research and settings count.
- Every setting is in the config file and in LethalConfig.
- If you let players buy in the store as well (`AlsoBuyInStore`), keep that setting the same for everyone.

![The lgu store says it's researched at Company R&D](https://raw.githubusercontent.com/9-7-8/LC_LategameResearch/main/docs/lgu-researched-here.png)

For mod makers: a public API (`LategameResearch.Api`) to see which upgrades are research projects and their caps, and to take
an upgrade out altogether. See the [developer notes](https://github.com/9-7-8/LC_LategameResearch/blob/HEAD/DEVELOPERS.md).

## Testing
Tested with automated in-game self-tests, alone and with two copies of the game over LAN. Not yet played by two people.

<details><summary>Every test run</summary>

| Date | Run | Setup | Result |
|---|---|---|---|
| 2026-12-09 | Self-test (Experimentation) | One player; Core essentials (with Lategame Upgrades 3.14.3), Blame Finder 0.2.2, Company R&D 0.14.0 | 34/34 checks; 0 errors from this mod |
| 2026-12-09 | Two players, LAN (Experimentation) | Same, two copies of the game | 9/9: the joiner gets the host's researched levels past the cap with their effect, the hidden pairs and the store block; 0 differences between the two games |
| 2026-12-12 | Self-test, 0.1.1 (Experimentation) | One player; Core essentials (Lategame Upgrades 3.14.3), Blame Finder, Company R&D 0.18.0, Swimming Lessons 0.2.0 | 35/35 checks; Swimming and Sand Lessons stay Swimming Lessons' projects (no second one here); 0 errors from this mod |

</details>

Licence: [GPL-3.0](https://github.com/9-7-8/LC_LategameResearch/blob/HEAD/LICENSE). No code from Lategame Upgrades (by malco); it
calls Lategame Upgrades' public API.
