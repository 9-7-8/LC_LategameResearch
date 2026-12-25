using HarmonyLib;
using MoreShipUpgrades.Managers;
using MoreShipUpgrades.UI.TerminalNodes;
using Unity.Netcode;
using Crd = CompanyRnD.Api;

namespace LategameResearch
{
    /// <summary>Research is the only way up for a researched upgrade. Lategame Upgrades has other ways to level an
    /// upgrade besides its store screen: a player's game asking the host directly (HandleUpgradeServerRpc, which any client
    /// may call), and its scrap progression mode (ItemProgressionManager: apparatus, chance per scrap, scrap contributions,
    /// nearest value at a new quota). Left alone, they give levels on top of what was researched. So (requests on the host,
    /// scrap progression wherever it runs), while <c>AlsoBuyInStore</c> is off, a researched upgrade only goes up while
    /// Lategame Upgrades' level is below the researched level, which is exactly when the host loop raises it. Taking levels
    /// away (downgrades) is left alone.</summary>
    internal static class SingleSource
    {
        /// <summary>May this upgrade go up one level now? (Company R&amp;D sends the host's research levels to everyone.)</summary>
        internal static bool MayGoUp(CustomTerminalNode node, string how)
        {
            if (node == null) return true;
            if (Upgrades.IsExcluded(node.OriginalName))
            {
                Plugin.Log.LogInfo($"{node.OriginalName}: {how} refused, it's taken out ({Upgrades.ExcludedBecause(node.OriginalName)})");
                return false;
            }
            if (Plugin.BuyInStore.Value) return true;
            var e = Upgrades.ForNode(node);
            if (e?.Node == null) return true;                 // not researched here: Lategame Upgrades' own rules
            int have = Upgrades.LguLevel(e), researched = Crd.GetLevel(e.Id);
            if (have < researched) return true;               // the host loop's own level up (or anything that matches it)
            Plugin.Log.LogInfo($"{e.Name}: {how} refused, it's researched at Company R&D (level {have}, researched {researched})");
            return false;
        }

        static bool IsHostSide(NetworkBehaviour b) => b != null && b.IsServer;

        const int ServerStage = 1;   // Netcode's __rpc_exec_stage while the RPC's body is running on the host

        // Patched because this is how a player's game asks for a level (the store, Lategame Upgrades' API, or another mod).
        // Only the host's run of the RPC is stopped; its handler resets the stage afterwards either way
        [HarmonyPatch(typeof(LguStore), nameof(LguStore.HandleUpgradeServerRpc))]
        static class Asked
        {
            static bool Prefix(LguStore __instance, string name, bool downgrade)
            {
                if (downgrade || (int)__instance.__rpc_exec_stage != ServerStage || !IsHostSide(__instance)) return true;
                return MayGoUp(UpgradeBus.Instance?.GetUpgradeNode(name), "a level up asked for by a player");
            }
        }

        // Patched because Lategame Upgrades' scrap progression (apparatus, chance per scrap, scrap contributions) levels the
        // upgrade right there and tells the others, so it's stopped in whichever game runs it (research levels reach every player)
        [HarmonyPatch(typeof(ItemProgressionManager), "RankUpUpgrade")]
        static class Progression
        {
            static bool Prefix(CustomTerminalNode node) => MayGoUp(node, "a level from scrap progression");
        }

        // Patched because the "nearest value" progression picks one upgrade at a new quota and levels it straight away: pick none instead
        [HarmonyPatch(typeof(ItemProgressionManager), nameof(ItemProgressionManager.SelectNearestValueUpgrade))]
        static class NearestValue
        {
            static void Postfix(ref CustomTerminalNode __result)
            {
                if (__result != null && !MayGoUp(__result, "a level from a met quota")) __result = null;
            }
        }
    }
}
