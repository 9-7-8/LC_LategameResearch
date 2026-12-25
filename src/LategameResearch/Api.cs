using System.Linq;

namespace LategameResearch
{
    /// <summary>For other mods (her standard for our content mods, 2026-12-08): which Lategame Upgrades upgrades are researched
    /// at Company R&amp;D, and their projects. Read-only. Names are Lategame Upgrades' own (a node's OriginalName). Best effort
    /// stability: may change before 1.0.</summary>
    public static class Api
    {
        // the reason kept for a mod that gave none; shown in the store ("Not available: another mod.")
        const string NoReason = "another mod";

        /// <summary>Every upgrade that is a Company R&amp;D project here (and on in Lategame Upgrades, once it has built its list).</summary>
        public static string[] GetResearchedUpgrades() => Upgrades.All.Where(e => e.Node != null).Select(e => e.Name).ToArray();

        /// <summary>The Company R&amp;D project id for this upgrade (for CompanyRnD.Api.GetLevel), or null if it isn't one.</summary>
        public static string GetProjectId(string upgradeName) => Upgrades.Find(upgradeName)?.Id;

        /// <summary>Is this upgrade researched at Company R&amp;D instead of bought?</summary>
        public static bool IsResearchProject(string upgradeName) => Upgrades.IsProject(upgradeName);

        /// <summary>For another mod: takes an upgrade out, giving the reason (your mod's name and why, e.g. "No Locked
        /// Doors: no locked doors"). It isn't a research project any more (its Company R&amp;D project is turned off, so it's
        /// not in CRD PROJECTS), the lgu store doesn't list it or sell it (whatever AlsoBuyInStore says), and Lategame
        /// Upgrades' other ways (scrap progression, a player's game asking the host) don't level it up. Levels a save already
        /// has are kept. Each mod's reason is kept on its own: it stays out while any mod still has one. Call it from your
        /// Awake (depend softly on nine78.lategameresearch so this loads first) or later; each game decides for itself, so
        /// every player's game needs to call it. True if the name is accepted.</summary>
        public static bool ExcludeUpgrade(string upgradeName, string reason)
        {
            if (string.IsNullOrEmpty(upgradeName)) return false;
            reason = string.IsNullOrEmpty(reason) ? NoReason : reason;
            if (Upgrades.SetExcluded(upgradeName, reason, true)) Plugin.Log.LogInfo($"{upgradeName} taken out: {reason}");
            return true;
        }

        /// <summary>Takes back one reason given to <see cref="ExcludeUpgrade"/> (the same text); the upgrade comes back once no
        /// mod has a reason left.</summary>
        public static bool IncludeUpgrade(string upgradeName, string reason)
        {
            if (string.IsNullOrEmpty(upgradeName)) return false;
            if (Upgrades.SetExcluded(upgradeName, string.IsNullOrEmpty(reason) ? NoReason : reason, false)) Plugin.Log.LogInfo($"{upgradeName} is back");
            return true;
        }

        /// <summary>Has another mod taken this upgrade out (<see cref="ExcludeUpgrade"/>)?</summary>
        public static bool IsExcluded(string upgradeName) => Upgrades.IsExcluded(upgradeName);

        /// <summary>The highest level research can take it to (1 = first purchase); 0 = no cap.</summary>
        public static int GetCap(string upgradeName)
        {
            var e = Upgrades.Find(upgradeName);
            return e == null ? 0 : Upgrades.Cap(e);
        }
    }
}
