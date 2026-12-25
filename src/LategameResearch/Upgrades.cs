using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using BepInEx.Bootstrap;
using HarmonyLib;
using MoreShipUpgrades.API;
using MoreShipUpgrades.Managers;
using MoreShipUpgrades.Misc.Upgrades;
using MoreShipUpgrades.UI.Application;
using MoreShipUpgrades.UI.TerminalNodes;
using Unity.Netcode;
using UnityEngine;
using Crd = CompanyRnD.Api;

namespace LategameResearch
{
    /// <summary>The upgrades as research projects, and keeping Lategame Upgrades' levels in step with Company R&amp;D's.
    /// - At start: one Company R&amp;D project per Lategame Upgrades upgrade type (Lategame Upgrades lists them in its Awake,
    ///   before ours), except ones another mod already made a project of (Company R&amp;D 0.18.0+: Api.HasProject). No recipe: Company R&amp;D's even scrap spread gives each its share (her Q46 pick).
    /// - When Lategame Upgrades builds its upgrade list (every game, after the host's settings arrive): the caps, upgrades
    ///   Lategame Upgrades has turned off, the superseded pairs, and every upgrade made crew-wide (research is crew-wide).
    /// - The host checks once a second: an upgrade below its researched level goes up one level through Lategame Upgrades'
    ///   own UpgradeApi, which sends it to everyone and saves it like a purchase. Nothing ever goes down.</summary>
    internal static class Upgrades
    {
        internal class Entry
        {
            public string Name, Id; public bool Tier;
            public CustomTerminalNode Node;   // null until Lategame Upgrades builds its list, or when it's turned off there
        }

        static readonly List<Entry> entries = new List<Entry>();
        internal static IReadOnlyList<Entry> All => entries;
        internal static int Count => entries.Count;

        static readonly Version oldestCrd = new Version(0, 14, 0);   // Api.AddLevels with no cap, SetMaxLevel, TurnOff and IsOn came in it
        const string IdPrefix = "lgu_";             // Company R&D saves research under the project id: never change it
        const float CheckEvery = 1f;                // seconds between the host's looks at the levels
        const float SavedLevelsWait = 8f;           // seconds after the store starts before the first look (see Sync.Update)
        const float LevelUpWait = 5f;               // seconds a level up gets to arrive before it's asked for again

        internal static bool CrdIsNewEnough(out Version v)
        {
            v = Chainloader.PluginInfos.TryGetValue(Plugin.CrdGuid, out var info) ? info.Metadata.Version : new Version(0, 0);
            return v >= oldestCrd;
        }

        internal static Entry Find(string name) => entries.FirstOrDefault(e => Same(e.Name, name));
        internal static Entry ForNode(CustomTerminalNode n) => n == null ? null : entries.FirstOrDefault(e => e.Node == n || Same(e.Name, n.OriginalName));

        /// <summary>Is this upgrade (Lategame Upgrades' name) a research project here, and on in Lategame Upgrades?</summary>
        internal static bool IsProject(string name) => Find(name)?.Node != null;

        static bool Same(string a, string b) => Norm(a) == Norm(b);

        // ---------------- upgrades other mods take out (Api.ExcludeUpgrade) ----------------
        // by name, with each mod's reason: out while any reason is left. An excluded upgrade isn't a research project (its
        // Company R&D project is turned off), isn't listed in the lgu store, can't be bought there, and nothing levels it up.
        static readonly Dictionary<string, HashSet<string>> excluded = new Dictionary<string, HashSet<string>>();

        internal static bool IsExcluded(string name) => name != null && excluded.ContainsKey(Norm(name));
        internal static string ExcludedBecause(string name) =>
            name != null && excluded.TryGetValue(Norm(name), out var why) ? string.Join("; ", why) : null;

        /// <summary>Adds or takes away one mod's reason. True if the upgrade's state changed.</summary>
        internal static bool SetExcluded(string name, string reason, bool exclude)
        {
            var key = Norm(name);
            if (key.Length == 0) return false;
            if (!excluded.TryGetValue(key, out var why))
            {
                if (!exclude) return false;
                excluded[key] = why = new HashSet<string>();
            }
            bool was = why.Count > 0;
            if (!(exclude ? why.Add(reason) : why.Remove(reason))) return false;
            if (why.Count == 0) excluded.Remove(key);
            if (was == why.Count > 0) return false;
            var e = Find(name);
            if (exclude && e != null) { e.Node = null; Crd.TurnOff(e.Id, true); }
            // once Lategame Upgrades has built its list, work it all out again (a shown upgrade gets its node back; pairs)
            if (Plugin.BuyInStore == null) return true;   // this mod didn't start (Company R&D too old): nothing more to do
            if (UpgradeBus.Instance != null && (UpgradeApi.GetUpgradeNodes()?.Count ?? 0) > 0) Apply();
            else if (e != null) Pairs.Apply();
            return true;
        }
        static string Norm(string s) => new string((s ?? "").Where(char.IsLetterOrDigit).Select(char.ToLowerInvariant).ToArray());
        static HashSet<string> List(string csv) => new HashSet<string>((csv ?? "").Split(',').Select(Norm).Where(s => s.Length > 0));

        // ---------------- start: the projects ----------------
        internal static void Register()
        {
            var skip = List(Plugin.Skip.Value);
            bool askCrd = CrdApi.Has018;
            foreach (var t in UpgradeBus.Instance.upgradeTypes)
            {
                var name = UpgradeName(t);
                if (name == null || skip.Contains(Norm(name)) || Find(name) != null) continue;
                // an upgrade another mod already made a Company R&D project of (Swimming Lessons adds its lessons
                // to Lategame Upgrades and to Company R&D) stays that mod's, whichever mod loaded first. Company R&D 0.18.0+.
                if (askCrd && CrdApi.HasProject(name)) { Plugin.Log.LogInfo($"{name} is already a Company R&D project (another mod's): left to that mod"); continue; }
                var e = new Entry { Name = name, Id = IdPrefix + Norm(name), Tier = typeof(TierUpgrade).IsAssignableFrom(t) };
                // no cap yet: the real one is set once Lategame Upgrades has built its list (Apply)
                if (Crd.AddLevels(e.Id, name, Effects.For(name), null, null, e.Tier ? 0 : 1, null)) entries.Add(e);
                else Plugin.Log.LogWarning($"Company R&D refused the project {name}: is the name taken?");
            }
        }

        /// <summary>The name Lategame Upgrades keys an upgrade by (its node's OriginalName): the type's UPGRADE_NAME.</summary>
        static string UpgradeName(Type t)
        {
            var f = t.GetField("UPGRADE_NAME", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
            return f != null && f.IsLiteral ? f.GetRawConstantValue() as string : null;
        }

        // ---------------- Lategame Upgrades built its list ----------------
        // Patched because the upgrade nodes only exist from here (every game, after the host's settings arrive)
        [HarmonyPatch(typeof(UpgradeBus), nameof(UpgradeBus.BuildCustomNodes))]
        static class AfterBuild { static void Postfix() => Apply(); }

        /// <summary>Caps, turned-off upgrades, pairs, crew-wide. Every game runs it; Company R&amp;D keeps the host's.</summary>
        internal static void Apply()
        {
            if (UpgradeBus.Instance == null) return;
            var nodes = UpgradeApi.GetUpgradeNodes() ?? new List<CustomTerminalNode>();
            var keep = List(Plugin.KeepCap.Value);
            foreach (var e in entries)
            {
                e.Node = IsExcluded(e.Name) ? null : nodes.FirstOrDefault(n => n.OriginalName == e.Name);
                Crd.TurnOff(e.Id, e.Node == null); // turned off in Lategame Upgrades' own settings (or taken out by a mod): nothing to research
                if (e.Node == null) continue;
                e.Node.SharedUpgrade = true;       // research is crew-wide
                Crd.SetMaxLevel(e.Id, Cap(e, keep));
            }
            Pairs.Apply();
        }

        /// <summary>A project's cap in Company R&amp;D's levels (1 = unlocked = Lategame Upgrades' first purchase). 0 = none.</summary>
        internal static int Cap(Entry e, HashSet<string> keep = null)
        {
            if (e.Node == null) return 1;
            int lgu = e.Node.MaxUpgrade + 1;
            if (!e.Tier || e.Node.MaxUpgrade == 0) return 1;
            keep = keep ?? List(Plugin.KeepCap.Value);
            if (Plugin.Caps.Value == Plugin.CapMode.LategameUpgrades || keep.Contains(Norm(e.Name))) return lgu;
            var limit = Limits.For(e.Name);
            if (limit.KeepCap) return lgu;
            return limit.StopAt > 0 ? Math.Max(lgu, limit.StopAt) : 0;
        }

        /// <summary>The level Lategame Upgrades has it at, in the same counting (0 = not bought).</summary>
        internal static int LguLevel(Entry e) => e.Node == null || !e.Node.Unlocked ? 0 : e.Node.CurrentUpgrade + 1;

        // ---------------- the host keeps them in step ----------------
        internal class Sync : MonoBehaviour
        {
            static float storeSince = -1f;
            float next;
            // a level up goes through RPCs: wait for it to land before asking again, so nothing is levelled twice
            readonly Dictionary<Entry, (int from, float until)> pending = new Dictionary<Entry, (int, float)>();

            // Patched to know when Lategame Upgrades' store started: its saved levels come back a few seconds later
            [HarmonyPatch(typeof(LguStore), "Awake")]
            static class StoreAwake { static void Postfix() => storeSince = Time.realtimeSinceStartup; }

            void Update()
            {
                if (Time.realtimeSinceStartup < next) return;
                next = Time.realtimeSinceStartup + CheckEvery;
                var nm = NetworkManager.Singleton;
                // Lategame Upgrades puts its saved levels back 4 s after the store starts (WaitForUpgradeObject); wait past that
                if (nm == null || !nm.IsHost || LguStore.Instance == null || storeSince < 0f || Time.realtimeSinceStartup - storeSince < SavedLevelsWait) return;
                // nothing while the lobby is closing (Lategame Upgrades' store is being taken down: a level up then throws
                // KeyNotFoundException in LguStore.UpdateUpgrades); levels still owed are asked for again in the next lobby
                if (nm.ShutdownInProgress || !nm.IsListening || GameNetworkManager.Instance == null || GameNetworkManager.Instance.isDisconnecting) { pending.Clear(); return; }
                if (StartOfRound.Instance == null || GameNetworkManager.Instance?.localPlayerController == null) return;
                foreach (var e in entries)
                {
                    if (e.Node == null || !Crd.IsOn(e.Id)) continue;
                    int want = Crd.GetLevel(e.Id), have = LguLevel(e);
                    if (want <= have) { pending.Remove(e); continue; }
                    if (pending.TryGetValue(e, out var p) && p.from == have && Time.realtimeSinceStartup < p.until) continue;
                    pending[e] = (have, Time.realtimeSinceStartup + LevelUpWait);
                    Plugin.Log.LogInfo($"{e.Name}: researched to level {want}, Lategame Upgrades has {have}; one level up");
                    UpgradeApi.TriggerUpgradeRankup(e.Node);
                }
            }
        }

        // ---------------- the lgu store doesn't sell them ----------------
        // past Lategame Upgrades' cap its store would price a refund at int.MaxValue (GetPreviousPrice): never let it
        static bool Blocked(CustomTerminalNode node) => node != null && (IsExcluded(node.OriginalName) ||
            ForNode(node)?.Node != null && (!Plugin.BuyInStore.Value || node.CurrentUpgrade > node.MaxUpgrade));

        internal static string StoreLine(CustomTerminalNode node)
        {
            var why = ExcludedBecause(node?.OriginalName);
            if (why != null) return "Not available: " + why + ".";
            var e = ForNode(node);
            int lvl = e != null ? Crd.GetLevel(e.Id) : 0, cap = e != null ? Cap(e) : 0;
            return $"Researched at the Company R&D bench with scrap, not bought here. Level {lvl}" + (cap > 0 ? $" of {cap}." : " (no cap).");
        }

        // Patched because choosing an upgrade in the store comes through here: a researched one gets the store's own error page
        [HarmonyPatch(typeof(UpgradeStoreApplication), nameof(UpgradeStoreApplication.BuyUpgrade))]
        static class NoBuying
        {
            static bool Prefix(UpgradeStoreApplication __instance, CustomTerminalNode node, Action backAction)
            {
                if (!Blocked(node)) return true;
                __instance.ErrorMessage(node.Name, node.Description, backAction, StoreLine(node));
                return false;
            }
        }

        // Patched because the store asks this before taking credits: a researched upgrade is never buyable
        [HarmonyPatch(typeof(UpgradeStoreApplication), "CanBuyUpgrade")]
        static class NotBuyable
        {
            static bool Prefix(CustomTerminalNode node, ref bool __result)
            {
                if (!Blocked(node)) return true;
                __result = false;
                return false;
            }
        }
    }
}
