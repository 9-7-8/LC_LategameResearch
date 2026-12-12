using System;
using System.Runtime.CompilerServices;
using BepInEx.Bootstrap;
using Crd = CompanyRnD.Api;

namespace LategameResearch
{
    /// <summary>Company R&amp;D's API calls that came in 0.18.0 (api review A3 and A5). This mod still runs with 0.14.0 and up,
    /// so each call sits in its own method that's only compiled when it runs: ask <see cref="Has018"/> first. With an older
    /// Company R&amp;D the callers keep their old way.</summary>
    internal static class CrdApi
    {
        static readonly Version needed = new Version(0, 18, 0);

        /// <summary>Is the installed Company R&amp;D 0.18.0 or newer?</summary>
        internal static bool Has018 => Chainloader.PluginInfos.TryGetValue(Plugin.CrdGuid, out var info) && info.Metadata.Version >= needed;

        /// <summary>Is there a project with this id or name (another mod's, e.g. Swimming Lessons' "Swimming Lessons")?</summary>
        [MethodImpl(MethodImplOptions.NoInlining)] internal static bool HasProject(string idOrName) => Crd.HasProject(idOrName);

        /// <summary>The projects this item researches at a bench.</summary>
        [MethodImpl(MethodImplOptions.NoInlining)] internal static string[] ProjectsFedBy(string itemName) => Crd.ProjectsFedBy(itemName);

        /// <summary>Host: sets how far a project is researched (0 = locked, 1 = unlocked, more = levels).</summary>
        [MethodImpl(MethodImplOptions.NoInlining)] internal static bool SetLevel(string id, int level) => Crd.SetLevel(id, level);
    }
}
