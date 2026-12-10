using System.Collections.Generic;

namespace LategameResearch
{
    /// <summary>How far each upgrade can go when Caps is Unlimited (from reading Lategame Upgrades 3.14.3's code with its
    /// default numbers; work/level-audit.md has the formula for each).
    /// - KeepCap: its best part only comes at exactly Lategame Upgrades' top level, or more levels do nothing: it keeps that cap.
    /// - StopAt: more levels help until this Company R&amp;D level (1 = first purchase), then something would break.
    /// - Neither: research it forever.</summary>
    internal static class Limits
    {
        internal struct Limit { public bool KeepCap; public int StopAt; }

        static readonly Dictionary<string, Limit> table = new Dictionary<string, Limit>
        {
        };

        internal static Limit For(string name) => table.TryGetValue(name, out var l) ? l : default;
    }
}
