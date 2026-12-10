using System.Linq;
using BepInEx.Configuration;
using Crd = CompanyRnD.Api;

namespace LategameResearch
{
    /// <summary>Company R&amp;D projects that a Lategame Upgrade does the same as (her words: "hides the research projects that
    /// are superseded by superior late game upgrades researches"). One setting per pair; the defaults are her picks of
    /// 2026-12-09: Featherfall, Hoarding Exoskeleton, Lockpicker upgrades and Zap gun upgrades are hidden, the rest kept
    /// (their effects then add up). A pair only hides while its Lategame Upgrade is a research project here.</summary>
    internal static class Pairs
    {
        internal class Pair
        {
            public string Key, CrdId, CrdName, Why; public string[] Lgu; public bool Default;
            public ConfigEntry<bool> Hide;
        }

        internal static readonly Pair[] All =
        {
            new Pair { Key = "HideFeatherfall", CrdId = "featherfall", CrdName = "Featherfall", Lgu = new[] { "Reinforced Boots" }, Default = true, Why = "both cut fall damage" },
            new Pair { Key = "HideHoardingExoskeleton", CrdId = "exo", CrdName = "Hoarding Exoskeleton", Lgu = new[] { "Back Muscles" }, Default = true, Why = "both make what you carry lighter" },
            new Pair { Key = "HideLockpickerUpgrades", CrdId = "v_lockpicker", CrdName = "Lockpicker upgrades", Lgu = new[] { "Smarter Lockpick" }, Default = true, Why = "both make the lockpicker faster" },
            new Pair { Key = "HideZapGunUpgrades", CrdId = "v_zap", CrdName = "Zap gun upgrades", Lgu = new[] { "Aluminium Coils" }, Default = true, Why = "Aluminium Coils also makes the zap gun easier, longer-ranged and quicker" },
            new Pair { Key = "HideTzpInhalantUpgrades", CrdId = "v_tzp", CrdName = "TZP-Inhalant upgrades", Lgu = new[] { "TZP Buffer" }, Default = false, Why = "Company R&D makes each can last longer; TZP Buffer makes the buff stronger" },
            new Pair { Key = "HideShovelUpgrades", CrdId = "v_shovel", CrdName = "Shovel upgrades", Lgu = new[] { "Protein Powder" }, Default = false, Why = "both make it hit harder; Company R&D also swings faster" },
            new Pair { Key = "HideShotgunUpgrades", CrdId = "v_shotgun", CrdName = "Shotgun upgrades", Lgu = new[] { "Hollow Point", "Long Barrel" }, Default = false, Why = "both add damage; Company R&D also adds shells and faster reloads, Lategame Upgrades range" },
            new Pair { Key = "HideJetpackUpgrades", CrdId = "v_jetpack", CrdName = "Jetpack upgrades", Lgu = new[] { "Jet Fuel", "Jetpack Thrusters" }, Default = false, Why = "Company R&D adds thrust and fuel, Lategame Upgrades speed-up and top speed" },
            new Pair { Key = "HideFloatVest", CrdId = "floatvest", CrdName = "Float Vest", Lgu = new[] { "Oxygen Canisters" }, Default = false, Why = "both let you hold your breath longer; the vest also makes you sink slower" },
            new Pair { Key = "HideTrapJammer", CrdId = "jammer", CrdName = "Trap Jammer", Lgu = new[] { "Malware Broadcaster" }, Default = false, Why = "the jammer is carried; Malware Broadcaster blows traps up from the terminal" },
            new Pair { Key = "HideHushedSteps", CrdId = "hushed", CrdName = "Hushed Steps", Lgu = new[] { "Running Shoes" }, Default = false, Why = "Running Shoes only quiets footsteps at its last level" },
        };

        internal static void Bind(ConfigFile c)
        {
            foreach (var p in All)
            {
                p.Hide = c.Bind("Superseded", p.Key, p.Default,
                    $"Hide Company R&D's {p.CrdName} while {string.Join(" and ", p.Lgu)} {(p.Lgu.Length > 1 ? "are" : "is")} researched here ({p.Why}). Off: keep both, and their effects add up. The host's setting counts.");
                p.Hide.SettingChanged += (_, __) => Apply();
            }
        }

        /// <summary>Hides or shows each pair's Company R&amp;D project (the host's call counts; Company R&amp;D sends it on).</summary>
        internal static void Apply()
        {
            foreach (var p in All)
                Crd.TurnOff(p.CrdId, p.Hide.Value && p.Lgu.Any(Upgrades.IsProject));
        }
    }
}
