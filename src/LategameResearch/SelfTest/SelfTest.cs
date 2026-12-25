using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BepInEx;
using GameNetcodeStuff;
using HarmonyLib;
using MoreShipUpgrades.API;
using MoreShipUpgrades.Managers;
using MoreShipUpgrades.UI.Application;
using MoreShipUpgrades.UI.TerminalNodes;
using UnityEngine;
using Crd = CompanyRnD.Api;
using Object = UnityEngine.Object;

namespace LategameResearch
{
    /// <summary>Debug builds only (never in a release). With --lr-test, during Modpack Builder's smoke test once the ship has
    /// landed: every upgrade is a project with scrap that feeds it, her four pairs are hidden and the rest kept, the lgu store
    /// refuses to sell a researched upgrade (and sells it with AlsoBuyInStore), research levels an upgrade up in Lategame
    /// Upgrades with its real effect (Stimpack's health), past Lategame Upgrades' cap when unlimited, held at it when the cap
    /// is kept, one-time upgrades, never down, both cap modes, and Lategame Upgrades' save holding the levels. LAN
    /// (--mb-lan-host / --mb-lan-join): the host researches, the joiner checks its own game got the levels and the effect.
    /// Lines start "LR FACT" / "LR PASS" / "LR FAIL"; pictures BepInEx/lr-N-*.png.</summary>
    internal static class SelfTest
    {
        static string[] Args => Environment.GetCommandLineArgs();
        static bool Has(string a) => Args.Contains(a);
        static int passes, fails, pictures;
        static string firstFail;
        static bool guard;

        internal static void Init(GameObject host)
        {
            if (!Has("--lr-test")) return;
            host.AddComponent<Runner>();
            var h = new Harmony(Plugin.Guid + ".test");
            h.Patch(AccessTools.Method(typeof(PlayerControllerB), nameof(PlayerControllerB.DamagePlayer)), prefix: new HarmonyMethod(typeof(SelfTest), nameof(NoHurt)) { priority = Priority.First });
            h.Patch(AccessTools.Method(typeof(PlayerControllerB), nameof(PlayerControllerB.KillPlayer)), prefix: new HarmonyMethod(typeof(SelfTest), nameof(NoHurt)) { priority = Priority.First });
            Fact("test = on");
        }

        static bool NoHurt() => !guard;

        static void Fact(string s) => Plugin.Log.LogInfo("LR FACT " + s);
        static void Check(bool ok, string name, string detail = "")
        {
            if (ok) passes++; else { fails++; firstFail ??= name; }
            Plugin.Log.LogInfo($"LR {(ok ? "PASS" : "FAIL")} {name}{(detail != "" ? ": " + detail : "")}");
            File.WriteAllText(Path.Combine(Paths.BepInExRootPath, "lr-selftest.txt"), $"passed {passes}\nfailed {fails}\n");
        }

        /// <summary>The one last line the harness reads.</summary>
        static void Result()
        {
            Plugin.Log.LogInfo(fails == 0 && passes > 0 ? $"LR RESULT PASSED ({passes} checks)"
                : $"LR RESULT FAILED: {(fails == 0 ? "no checks ran" : $"{fails} of {passes + fails} failed, first: {firstFail}")}");
        }

        // ---------------- Company R&D's research, set by hand ----------------
        // Company R&D 0.18.0+: its Api (SetLevel, ProjectsFedBy; api review A3). Older: reflection into its internals.
        static object Progress(string id)
        {
            var store = typeof(Crd).Assembly.GetType("CompanyRnD.Store");
            var s = AccessTools.Field(store, "S").GetValue(null);
            return AccessTools.Method(s.GetType(), "Progress").Invoke(s, new object[] { id });
        }
        static void Research(string id, int level)
        {
            if (CrdApi.Has018) { if (!CrdApi.SetLevel(id, level)) Fact($"Company R&D's SetLevel refused {id} {level}"); return; }
            var p = Progress(id);
            Traverse.Create(p).Field("Unlocked").SetValue(level > 0);
            Traverse.Create(p).Field("EffectLevel").SetValue(Math.Max(1, level));
        }

        /// <summary>How many kinds of scrap feed each project, after Company R&amp;D's spread.</summary>
        static Dictionary<string, int> Feeds()
        {
            var count = new Dictionary<string, int>();
            void Count(string id) => count[id] = count.TryGetValue(id, out var n) ? n + 1 : 1;
            if (CrdApi.Has018)
            {
                // every kind of scrap, as Company R&D counts it (not players' bodies)
                var scrap = StartOfRound.Instance.allItemsList.itemsList
                    .Where(i => i != null && i.isScrap && !string.IsNullOrEmpty(i.itemName) && i.itemName != "Body"
                        && (i.spawnPrefab == null || i.spawnPrefab.GetComponent<RagdollGrabbableObject>() == null))
                    .Select(i => i.itemName).Distinct();
                foreach (var item in scrap.ToList()) foreach (var id in CrdApi.ProjectsFedBy(item)) Count(id);
                return count;
            }
            var asm = typeof(Crd).Assembly;
            var all = (IEnumerable<string>)AccessTools.Method(asm.GetType("CompanyRnD.ScrapMatch"), "All").Invoke(null, null);
            var fedBy = AccessTools.Method(asm.GetType("CompanyRnD.Catalog"), "GearFedBy");
            foreach (var item in all.ToList())
                foreach (var g in (IEnumerable<object>)fedBy.Invoke(null, new object[] { item }))
                    Count((string)Traverse.Create(g).Field("Id").GetValue());
            return count;
        }

        static Upgrades.Entry E(string name) => Upgrades.Find(name);
        static int Lgu(string name) => Upgrades.LguLevel(E(name));
        static int Saved(string name) => UpgradeBus.Instance.upgradeLevels.GetValueOrDefault(name, -1);
        static bool CanBuy(CustomTerminalNode n) => (bool)AccessTools.Method(typeof(UpgradeStoreApplication), "CanBuyUpgrade").Invoke(null, new object[] { n });

        class Runner : MonoBehaviour
        {
            bool started;

            void Update()
            {
                var sor = StartOfRound.Instance;
                if (started || sor == null || sor.localPlayerController == null || !sor.shipHasLanded || RoundManager.Instance == null || !RoundManager.Instance.dungeonCompletedGenerating) return;
                started = true;
                guard = true;
                StartCoroutine(Has("--mb-lan-join") ? Joiner() : Has("--mb-lan-host") ? LanHost() : Solo());
            }

            static PlayerControllerB Me => StartOfRound.Instance.localPlayerController;

            IEnumerator Picture(string name)
            {
                yield return new WaitForEndOfFrame();
                var path = Path.Combine(Paths.BepInExRootPath, $"lr-{++pictures}-{name}.png");
                ScreenCapture.CaptureScreenshot(path);
                Fact($"picture = {Path.GetFileName(path)}");
                yield return new WaitForSeconds(0.3f);
            }

            static IEnumerator Until(Func<bool> f, float secs)
            {
                for (float end = Time.time + secs; Time.time < end && !f();) yield return null;
            }

            /// <summary>Lategame Upgrades has put its saved levels back and our host loop is running.</summary>
            static IEnumerator Ready()
            {
                yield return Until(() => LguStore.Instance != null && Upgrades.All.Any(e => e.Node != null), 30f);
                yield return new WaitForSeconds(10f);
            }

            IEnumerator Solo()
            {
                yield return Ready();
                // ---- the projects ----
                var nodes = UpgradeApi.GetUpgradeNodes();
                var mine = Upgrades.All.Where(e => e.Node != null).ToList();
                // an upgrade another mod put in Lategame Upgrades' menu and made a Company R&D project of itself (Swimming Lessons'
                // lessons) stays that mod's (0.1.1, api review A5): leave it out of the count, and check it isn't a second project here
                var others = CrdApi.Has018 ? nodes.Where(n => Upgrades.ForNode(n) == null && CrdApi.HasProject(n.OriginalName)).ToList() : new List<CustomTerminalNode>();
                if (others.Count > 0)
                {
                    Fact("left to the mod that made them: " + string.Join(", ", others.Select(n => n.OriginalName)));
                    Check(others.All(n => Upgrades.Find(n.OriginalName) == null), "another mod's project isn't made a second time here", string.Join(", ", others.Select(n => n.OriginalName)));
                    nodes = nodes.Except(others).ToList();
                }
                Fact($"Lategame Upgrades nodes = {nodes.Count}, projects here = {Upgrades.Count}, with a node = {mine.Count}");
                // the mapped list isn't empty (62 projects in the D24 smoke)
                Check(Upgrades.Count > 0 && mine.Count > 0 && Api.GetResearchedUpgrades().Length > 0, "upgrades mapped to research projects", $"{Upgrades.Count} projects, {mine.Count} with a node");
                // No Locked Doors (soft) takes Locksmith and Smarter Lockpick out through Api.ExcludeUpgrade
                var nld = new[] { "Locksmith", "Smarter Lockpick" };
                if (BepInEx.Bootstrap.Chainloader.PluginInfos.ContainsKey("nine78.nolockeddoors"))
                    Check(nld.All(n => Api.IsExcluded(n) && !Api.IsResearchProject(n) && !Api.GetResearchedUpgrades().Contains(n)),
                        "No Locked Doors excludes Locksmith and Smarter Lockpick", string.Join(", ", nld.Select(n => $"{n} excluded={Api.IsExcluded(n)} project={Api.IsResearchProject(n)}")));
                else Fact("No Locked Doors not loaded: its exclusion check skipped");
                // excluded upgrades have no node here, so they're left out of the next count
                nodes = nodes.Where(n => !Upgrades.IsExcluded(n.OriginalName)).ToList();
                Check(nodes.Count > 40 && nodes.All(n => Upgrades.ForNode(n)?.Node == n), "every Lategame Upgrades upgrade is a Company R&D project", $"{mine.Count}/{nodes.Count}");
                Check(mine.All(e => Crd.IsOn(e.Id)), "every project is on in Company R&D");
                Check(mine.All(e => e.Node.SharedUpgrade), "every upgrade is crew-wide");
                var feeds = Feeds();
                var counts = mine.Select(e => feeds.TryGetValue(e.Id, out var n) ? n : 0).ToList();
                Fact($"scrap kinds per upgrade project: min {counts.Min()}, max {counts.Max()}, average {counts.Average():0.0}; Company R&D's own average {feeds.Where(kv => !kv.Key.StartsWith("lgu_")).Select(kv => kv.Value).DefaultIfEmpty(0).Average():0.0}");
                var none = mine.Where(e => !feeds.ContainsKey(e.Id)).Select(e => e.Name).ToList();
                Check(none.Count == 0, "every upgrade project has scrap that feeds it (the even spread)", none.Count == 0 ? "" : string.Join(", ", none));

                // ---- her pairs ----
                foreach (var p in Pairs.All)
                    Check(Crd.IsOn(p.CrdId) == !p.Default, $"{p.CrdName} is {(p.Default ? "hidden" : "kept")} by default");
                var fe = Pairs.All[0];
                fe.Hide.Value = false;
                Check(Crd.IsOn("featherfall"), "turning HideFeatherfall off brings Featherfall back");
                fe.Hide.Value = true;
                Check(!Crd.IsOn("featherfall"), "and on hides it again");

                // ---- caps ----
                foreach (var e in mine) Fact($"cap {e.Name} = {Upgrades.Cap(e)} (Lategame Upgrades: {e.Node.MaxUpgrade + 1}{(e.Tier ? "" : ", one-time")})");
                var stim = E("Stimpack");
                Check(Upgrades.Cap(stim) == 0, "Stimpack has no cap when Caps is Unlimited", Upgrades.Cap(stim).ToString());
                Plugin.Caps.Value = Plugin.CapMode.LategameUpgrades;
                Check(Upgrades.Cap(stim) == stim.Node.MaxUpgrade + 1 && Api.GetCap("Stimpack") == stim.Node.MaxUpgrade + 1, "Caps = LategameUpgrades gives Stimpack Lategame Upgrades' own levels", Upgrades.Cap(stim).ToString());
                Plugin.Caps.Value = Plugin.CapMode.Unlimited;
                Plugin.KeepCap.Value = "stimpack";
                Check(Upgrades.Cap(stim) == stim.Node.MaxUpgrade + 1, "KeepLategameUpgradesCap keeps Stimpack's cap");
                Plugin.KeepCap.Value = "";
                Check(Upgrades.Cap(stim) == 0, "and emptying it lifts it again");

                // ---- the lgu store ----
                var term = Object.FindObjectOfType<Terminal>();
                term.groupCredits = 100000;
                Check(!CanBuy(stim.Node), "the lgu store won't sell Stimpack (researched instead)");
                Plugin.BuyInStore.Value = true;
                Check(CanBuy(stim.Node), "with AlsoBuyInStore it can be bought again");
                Plugin.BuyInStore.Value = false;
                Me.TeleportPlayer(term.terminalTrigger.transform.position + Vector3.up * 0.1f);
                yield return new WaitForSeconds(0.5f);
                try { term.terminalTrigger.Interact(Me.transform); } catch (Exception x) { Fact("terminal not opened: " + x.Message); }
                yield return new WaitForSeconds(2.5f);
                term.screenText.text += "lgu"; term.textAdded = "lgu".Length;
                var node = term.ParsePlayerSentence();
                if (node != null) term.LoadNewNode(node);
                yield return new WaitForSeconds(1.5f);
                var app = InteractiveTerminalAPI.UI.InteractiveTerminalManager.Instance?.mainApplication as UpgradeStoreApplication;
                Check(app != null, "typing LGU opens Lategame Upgrades' store");
                yield return Picture("lgu-store");
                if (app != null)
                {
                    // 0.1.2: every upgrade is researched here, so the store's page says so instead of listing them
                    string page = app.GetApplicationText() ?? "";
                    Check(System.Text.RegularExpressions.Regex.Replace(page, @"[\s\u2500-\u257F]+", " ").Contains("researched through Company R&D now") && page.IndexOf("error", StringComparison.OrdinalIgnoreCase) < 0 && page.IndexOf("exception", StringComparison.OrdinalIgnoreCase) < 0,
                        "the store's page is the StoreNotice (researched through Company R&D), not an error", page.Length > 200 ? page.Substring(0, 200).Replace('\n', ' ') : page.Replace('\n', ' '));
                    app.BuyUpgrade(stim.Node, () => { });
                    yield return new WaitForSeconds(1f);
                    Check(Lgu("Stimpack") == 0, "choosing Stimpack in the store buys nothing");
                    LguStore.Instance.HandleUpgrade(stim.Node);
                    yield return new WaitForSeconds(1f);
                    Check(Lgu("Stimpack") == 0, "asking Lategame Upgrades directly (HandleUpgrade, the host's ServerRpc) buys nothing either");
                    yield return Picture("lgu-researched-here");
                    Object.Destroy(InteractiveTerminalAPI.UI.InteractiveTerminalManager.Instance.gameObject);
                    yield return new WaitForSeconds(0.5f);
                }
                try { term.QuitTerminal(); } catch (Exception) { /* closing is only tidying up: the checks after it don't need it */ }
                yield return new WaitForSeconds(1f);

                // ---- research levels it up, past Lategame Upgrades' cap ----
                int hp = Me.health, lguMax = stim.Node.MaxUpgrade + 1;
                Check(Lgu("Stimpack") <= Crd.GetLevel(stim.Id), "Stimpack's Lategame Upgrades level isn't above its research level before research", $"lgu {Lgu("Stimpack")}, research {Crd.GetLevel(stim.Id)}");
                Research(stim.Id, 2);
                yield return Until(() => Lgu("Stimpack") >= 2, 15f);
                Check(Lgu("Stimpack") == 2 && Saved("Stimpack") == 1, "research to level 2 gives Stimpack level 2 in Lategame Upgrades", $"level {Lgu("Stimpack")}, saved {Saved("Stimpack")}");
                Check(Me.health == hp + 40, "and 40 more health (20 + 20)", $"{hp} -> {Me.health}");
                yield return new WaitForSeconds(3f);
                Check(Lgu("Stimpack") <= Crd.GetLevel(stim.Id), "Stimpack's Lategame Upgrades level never goes above its research level", $"lgu {Lgu("Stimpack")}, research {Crd.GetLevel(stim.Id)}");
                Research(stim.Id, lguMax + 2);
                yield return Until(() => Lgu("Stimpack") >= lguMax + 2, 25f);
                Check(Lgu("Stimpack") == lguMax + 2, $"research to level {lguMax + 2} goes past Lategame Upgrades' {lguMax}", Lgu("Stimpack").ToString());
                Check(Me.health == hp + 20 + 20 * (lguMax + 1), "and every level adds its health", $"{hp} -> {Me.health}");
                yield return new WaitForSeconds(3f);
                Check(Lgu("Stimpack") == lguMax + 2, "and doesn't go further on its own");
                Research(stim.Id, 1);
                yield return new WaitForSeconds(3f);
                Check(Lgu("Stimpack") == lguMax + 2, "a lower research level never takes a level away");

                // ---- a kept cap, and a one-time upgrade ----
                var keep = Upgrades.All.FirstOrDefault(e => e.Node != null && e.Tier && Limits.For(e.Name).KeepCap);
                if (keep != null)
                {
                    int cap = keep.Node.MaxUpgrade + 1;
                    Research(keep.Id, cap + 3);
                    yield return Until(() => Lgu(keep.Name) >= cap, 30f);
                    yield return new WaitForSeconds(3f);
                    Check(Lgu(keep.Name) == cap && Crd.GetLevel(keep.Id) == cap, $"{keep.Name} stops at Lategame Upgrades' top level {cap}", $"lgu {Lgu(keep.Name)}, research {Crd.GetLevel(keep.Id)}");
                }
                var once = E("Walkie GPS") ?? Upgrades.All.First(e => e.Node != null && !e.Tier);
                Research(once.Id, 3);
                yield return Until(() => once.Node.Unlocked, 15f);
                yield return new WaitForSeconds(2f);
                Check(once.Node.Unlocked && once.Node.CurrentUpgrade == 0 && Crd.GetLevel(once.Id) == 1, $"one-time {once.Name}: research unlocks it once", $"unlocked {once.Node.Unlocked}, level {once.Node.CurrentUpgrade}");

                // ---- Lategame Upgrades' save ----
                var save = LguStore.Instance.SaveInfo;
                Check(save != null && save.upgradeLevels.GetValueOrDefault("Stimpack", -1) == lguMax + 1 && save.activeUpgrades.GetValueOrDefault("Stimpack"),
                    "Lategame Upgrades' save holds Stimpack's level past its cap", save == null ? "none" : save.upgradeLevels.GetValueOrDefault("Stimpack", -1).ToString());
                Fact("solo part done");
                Result();
                guard = false;
            }

            // ---------------- two copies over LAN ----------------
            IEnumerator LanHost()
            {
                yield return Ready();
                yield return Until(() => StartOfRound.Instance.connectedPlayersAmount >= 1, 60f);
                yield return new WaitForSeconds(5f);
                var stim = E("Stimpack");
                Research(stim.Id, stim.Node.MaxUpgrade + 3);
                Research(E("Walkie GPS").Id, 1);
                yield return Until(() => Lgu("Stimpack") == stim.Node.MaxUpgrade + 3, 30f);
                Check(Lgu("Stimpack") == stim.Node.MaxUpgrade + 3, "host: Stimpack levelled past its cap", Lgu("Stimpack").ToString());
                Check(!Crd.IsOn("featherfall") && Crd.IsOn("v_tzp"), "host: pairs as she picked");
                yield return new WaitForSeconds(40f);
                Fact("host part done");
                Result();
                guard = false;
            }

            IEnumerator Joiner()
            {
                yield return Ready();
                int hp = Me.health;
                var stim = E("Stimpack");
                int want = stim.Node.MaxUpgrade + 3;
                yield return Until(() => Lgu("Stimpack") >= want && E("Walkie GPS").Node.Unlocked, 60f);
                Check(Lgu("Stimpack") == want && Saved("Stimpack") == want - 1, "joiner: Stimpack arrived at the host's research level", $"level {Lgu("Stimpack")}, saved {Saved("Stimpack")}");
                Check(Me.health == hp + 20 + 20 * (want - 1), "joiner: and the joiner has the health", $"{hp} -> {Me.health}");
                Check(E("Walkie GPS").Node.Unlocked, "joiner: Walkie GPS unlocked");
                Check(!Crd.IsOn("featherfall") && !Crd.IsOn("exo") && Crd.IsOn("v_tzp"), "joiner: the host's hidden pairs arrived");
                Check(!CanBuy(stim.Node), "joiner: the lgu store won't sell it");
                Fact("joiner part done");
                Result();
                guard = false;
            }
        }
    }
}
