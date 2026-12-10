using System.Linq;

namespace LategameResearch
{
    /// <summary>For other mods (her standard for our content mods, 2026-12-08): which Lategame Upgrades upgrades are researched
    /// at Company R&amp;D, and their projects. Read-only. Names are Lategame Upgrades' own (a node's OriginalName). Best effort
    /// stability: may change before 1.0.</summary>
    public static class Api
    {
        /// <summary>Every upgrade that is a Company R&amp;D project here (and on in Lategame Upgrades, once it has built its list).</summary>
        public static string[] GetResearchedUpgrades() => Upgrades.All.Where(e => e.Node != null).Select(e => e.Name).ToArray();

        /// <summary>The Company R&amp;D project id for this upgrade (for CompanyRnD.Api.GetLevel), or null if it isn't one.</summary>
        public static string GetProjectId(string upgradeName) => Upgrades.Find(upgradeName)?.Id;

        /// <summary>Is this upgrade researched at Company R&amp;D instead of bought?</summary>
        public static bool IsResearchProject(string upgradeName) => Upgrades.IsProject(upgradeName);

        /// <summary>The highest level research can take it to (1 = first purchase); 0 = no cap.</summary>
        public static int GetCap(string upgradeName)
        {
            var e = Upgrades.Find(upgradeName);
            return e == null ? 0 : Upgrades.Cap(e);
        }
    }
}
