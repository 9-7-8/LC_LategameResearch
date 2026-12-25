using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace LategameResearch
{
    /// <summary>Lategame Research: every Lategame Upgrades upgrade becomes a Company R&amp;D research project. Scrap researched
    /// at the R&amp;D bench levels the upgrade up for the whole crew; the <c>lgu</c> store no longer sells them (it says so). Company R&amp;D
    /// projects that a Lategame Upgrade does better are hidden (one setting per pair), and upgrades can be researched past
    /// Lategame Upgrades' cap. Her words (QUEUE 5hj): "instead of purchasing late game upgrades through the terminal, all of
    /// them are turned into company R&amp;D research projects".</summary>
    [BepInPlugin(Guid, Name, Version)]
    [BepInDependency(CrdGuid, BepInDependency.DependencyFlags.HardDependency)]
    [BepInDependency(LguGuid, BepInDependency.DependencyFlags.HardDependency)]
    [BepInDependency(LethalConfigSupport.Guid, BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency(LobbyCompat.Guid, BepInDependency.DependencyFlags.SoftDependency)]
    public class Plugin : BaseUnityPlugin
    {
        /// <summary>The plugin's GUID, for [BepInDependency].</summary>
        public const string Guid = "nine78.lategameresearch";
        /// <summary>The plugin's name as BepInEx shows it.</summary>
        public const string Name = "Lategame Research";
        /// <summary>The plugin's version.</summary>
        public const string Version = "0.1.5";
        internal const string CrdGuid = "nine78.companyrnd", LguGuid = "com.malco.lethalcompany.moreshipupgrades";
        internal const string Description = "Lategame Upgrades' upgrades are researched with scrap at Company R&D instead of bought, with no level cap.";
        internal static ManualLogSource Log;

        /// <summary>How far research can take an upgrade: as far as is safe, or Lategame Upgrades' own number of levels.</summary>
        public enum CapMode { Unlimited, LategameUpgrades }
        internal static ConfigEntry<bool> BuyInStore, StoreNotice;
        internal static ConfigEntry<CapMode> Caps;
        internal static ConfigEntry<string> Skip, KeepCap;

        void Awake()
        {
            Log = Logger;
            if (!Upgrades.CrdIsNewEnough(out var crdVersion))
            {
                Log.LogError($"Company R&D {crdVersion} is too old: this needs 0.14.0 or newer. Nothing was changed; Lategame Upgrades works as usual.");
                return;
            }

            BuyInStore = Config.Bind("General", "AlsoBuyInStore", false,
                "Also let players buy the upgrades in Lategame Upgrades' store (lgu) as usual. Off: they're only researched at Company R&D, and no other way of Lategame Upgrades' (a player's game asking the host, its scrap progression) raises them past the researched level. Set it the same for every player: the host's setting decides what's refused.");
            StoreNotice = Config.Bind("General", "StoreNotice", true,
                "The lgu store leaves the researched upgrades out of its list; when nothing is left, it shows a short page saying Lategame Upgrades are researched through Company R&D now and how to get there. Off: the store lists them as before, and choosing one says it's researched. Only while AlsoBuyInStore is off. Each player's own setting.");
            Caps = Config.Bind("General", "Caps", CapMode.Unlimited,
                "Unlimited: research every upgrade as far as you like, like Company R&D's own projects (her words: \"removes the caps so that you can research all of these infinitely\"). Upgrades that would break past some level stop there, and upgrades whose best part only comes at Lategame Upgrades' top level keep that level as their cap (both listed in the README). LategameUpgrades: every upgrade keeps Lategame Upgrades' own number of levels. The host's setting counts.");
            Skip = Config.Bind("Upgrades", "LeaveInStore", "",
                "Upgrades to leave out: they stay in Lategame Upgrades' store and aren't research projects. Their names as Lategame Upgrades' menu shows them, separated by commas, e.g. \"Hunter, Sick Beats\". Needs a restart.");
            KeepCap = Config.Bind("Upgrades", "KeepLategameUpgradesCap", "",
                "Upgrades that keep Lategame Upgrades' own number of levels even when Caps is Unlimited. Names separated by commas.");
            Pairs.Bind(Config);

            Upgrades.Register();
            new Harmony(Guid).PatchAll(typeof(Upgrades).Assembly);
            var host = new GameObject("LategameResearch");
            DontDestroyOnLoad(host);
            host.hideFlags = HideFlags.HideAndDontSave;
            host.AddComponent<Upgrades.Sync>();
#if DEBUG
            SelfTest.Init(host);
#endif
            // the settings that take effect without a restart
            LethalConfigSupport.TryRegister(Config, Description, Logger,
                "General/AlsoBuyInStore", "General/StoreNotice", "General/Caps", "Upgrades/KeepLategameUpgradesCap",
                "Superseded/HideFeatherfall", "Superseded/HideHoardingExoskeleton", "Superseded/HideLockpickerUpgrades", "Superseded/HideZapGunUpgrades",
                "Superseded/HideTzpInhalantUpgrades", "Superseded/HideShovelUpgrades", "Superseded/HideShotgunUpgrades", "Superseded/HideJetpackUpgrades",
                "Superseded/HideFloatVest", "Superseded/HideTrapJammer", "Superseded/HideHushedSteps");
            LobbyCompat.TryRegister(Logger);
            Caps.SettingChanged += (_, __) => Upgrades.Apply();
            KeepCap.SettingChanged += (_, __) => Upgrades.Apply();
            Log.LogInfo($"{Name} {Version} loaded: {Upgrades.Count} Lategame Upgrades upgrades are Company R&D projects");
        }
    }
}
