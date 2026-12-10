using System.Collections.Generic;

namespace LategameResearch
{
    /// <summary>How far each upgrade can go when Caps is Unlimited (from reading Lategame Upgrades 3.14.3's code with its
    /// default numbers; work/level-audit.md has the formula for each).
    /// - KeepCap: its best part only comes at exactly Lategame Upgrades' top level, or more levels do nothing: it keeps that cap.
    /// - StopAt: more levels help until this Company R&amp;D level (1 = first purchase); past it something would break, or
    ///   Lategame Upgrades clamps the effect so more research would only waste scrap.
    /// - Neither: research it forever.</summary>
    internal static class Limits
    {
        internal struct Limit { public bool KeepCap; public int StopAt; }

        static readonly Dictionary<string, Limit> table = new Dictionary<string, Limit>
        {
            ["Beekeeper"] = new Limit { KeepCap = true },      // the hive value bonus needs exactly its top level
            ["Better Scanner"] = new Limit { KeepCap = true }, // scanning through walls needs exactly level 3
            ["Lithium Batteries"] = new Limit { StopAt = 10 },
            ["Bullet Resistance"] = new Limit { StopAt = 4 },
            ["Explosion Resistance"] = new Limit { StopAt = 4 },
            ["Protein Powder"] = new Limit { StopAt = 3 },
            ["Running Shoes"] = new Limit { StopAt = 5 },
            ["Hunter"] = new Limit { StopAt = 4 },
            ["Fusion Matter"] = new Limit { StopAt = 3 },
            ["Aluminium Coils"] = new Limit { StopAt = 10 },
            ["Baby Pacifier"] = new Limit { StopAt = 7 },
            ["Back Muscles"] = new Limit { StopAt = 6 },
            ["Bigger Lungs"] = new Limit { StopAt = 22 },
            ["Carbon Kneejoints"] = new Limit { StopAt = 5 },
            ["Charging Booster"] = new Limit { StopAt = 10 },
            ["Deeper Pockets"] = new Limit { StopAt = 3 },
            ["Efficient Engines"] = new Limit { StopAt = 18 },
            ["Hiking Boots"] = new Limit { StopAt = 4 },
            ["Item Duplicator"] = new Limit { StopAt = 6 },
            ["Life Insurance"] = new Limit { StopAt = 5 },
            ["Market Influence"] = new Limit { StopAt = 17 },
            ["Medical Nanobots"] = new Limit { StopAt = 8 },
            ["NV Headset Batteries"] = new Limit { StopAt = 7 },
            ["Oxygen Canisters"] = new Limit { StopAt = 5 },
            ["Particle Infuser"] = new Limit { StopAt = 9 },
            ["Quantum Disruptor"] = new Limit { StopAt = 9 },
            ["Reinforced Boots"] = new Limit { StopAt = 9 },
            ["Rubber Boots"] = new Limit { StopAt = 5 },
            ["Scrap Keeper"] = new Limit { StopAt = 4 },
            ["Sleight of Hand"] = new Limit { StopAt = 8 },
            ["TZP Buffer"] = new Limit { StopAt = 7 },
        };

        internal static Limit For(string name) => table.TryGetValue(name, out var l) ? l : default;
    }
}
