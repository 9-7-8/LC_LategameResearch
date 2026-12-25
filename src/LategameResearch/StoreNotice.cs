using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using InteractiveTerminalAPI.UI;
using InteractiveTerminalAPI.UI.Screen;
using MoreShipUpgrades.API;
using MoreShipUpgrades.UI.Application;
using MoreShipUpgrades.UI.TerminalNodes;

namespace LategameResearch
{
    /// <summary>The <c>lgu</c> store (queue, 2026-12-12: the owner saw the store and thought this mod was missing). With
    /// <c>StoreNotice</c> on (the default) and <c>AlsoBuyInStore</c> off, the store leaves the researched upgrades out of
    /// its list. When that leaves nothing, its own "no upgrades" page (title, box and Leave, Lategame Upgrades' style) says
    /// they're researched at Company R&amp;D now and how to get there. Upgrades left in the store (<c>LeaveInStore</c>) are
    /// still listed and sold as usual. The <c>lgu</c> command itself stays: hiding it would leave typing it to the
    /// terminal's "not a word" reply, which explains nothing.</summary>
    internal static class StoreNotice
    {
        // only while the store builds its pages: GetPurchaseableUpgradeNodes is public API other mods may call too
        [ThreadStatic] static bool building, notice;
        [ThreadStatic] static int removed;

        static bool On => Plugin.StoreNotice.Value && !Plugin.BuyInStore.Value;

        internal static IEnumerable<string> Lines()
        {
            yield return "Lategame Upgrades are researched through Company R&D now.";
            yield return " ";
            yield return "Take scrap to a research robot's bench outside the ship at the Company. Each level researched is one level of the upgrade, for the whole crew.";
            yield return " ";
            yield return "Type " + (CrdApi.Has018 ? "RND PROJECTS" : "RND ITEMS") + " to see which scrap researches what.";
        }

        // Patched because this is where the store builds its pages: the list is only trimmed in between, and the "no upgrades"
        // page it then builds gets the notice. The finalizer makes sure a failed build doesn't leave the trimming on
        [HarmonyPatch(typeof(UpgradeStoreApplication), nameof(UpgradeStoreApplication.Initialization))]
        static class Build
        {
            static void Prefix() { building = true; notice = On; removed = 0; }

            static void Postfix(UpgradeStoreApplication __instance)
            {
                bool all = building && notice && removed > 0;
                building = false;
                // nothing left to sell: Lategame Upgrades built its "There are no upgrades for purchase." page; say why
                if (!all || !(__instance.currentScreen is BoxedScreen box) || box.elements == null || box.elements.Length == 0) return;
                var leave = box.elements[box.elements.Length - 1];
                box.elements = Lines().Select(t => (ITextElement)new TextElement { Text = t })
                    .Concat(new[] { (ITextElement)new TextElement { Text = " " }, leave }).ToArray();
            }

            static Exception Finalizer(Exception __exception) { building = false; return __exception; }
        }

        // Patched because the store takes its list from here: researched and taken-out upgrades are left out of it
        [HarmonyPatch(typeof(UpgradeApi), nameof(UpgradeApi.GetPurchaseableUpgradeNodes))]
        static class Listed
        {
            static void Postfix(List<CustomTerminalNode> __result)
            {
                if (!building || __result == null) return;
                // upgrades another mod took out (Api.ExcludeUpgrade) are never listed, whatever the settings
                __result.RemoveAll(n => n != null && Upgrades.IsExcluded(n.OriginalName));
                if (notice) removed += __result.RemoveAll(n => Upgrades.ForNode(n)?.Node != null);
            }
        }
    }
}
