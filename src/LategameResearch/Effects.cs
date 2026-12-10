using System.Collections.Generic;

namespace LategameResearch
{
    /// <summary>One line per upgrade for Company R&amp;D's pages (the RND pages and the bench list), in our words, after
    /// Lategame Upgrades' README. An upgrade not listed (a newer Lategame Upgrades, or another mod's) gets a plain line.</summary>
    internal static class Effects
    {
        static readonly Dictionary<string, string> lines = new Dictionary<string, string>
        {
            ["Aluminium Coils"] = "The zap gun is easier to hold on target, reaches further, stuns longer and cools down faster.",
            ["Baby Pacifier"] = "A crying Maneater baby grows up more slowly.",
            ["Back Muscles"] = "What you carry weighs less.",
            ["Bargain Connections"] = "More store items can be on sale at once.",
            ["Beekeeper"] = "Circuit bees and Butler hornets hurt you less.",
            ["Better Scanner"] = "Scans reach further; then scan commands on the terminal; then scrap is scanned through walls.",
            ["Bigger Lungs"] = "Sprint for longer.",
            ["Bullet Resistance"] = "Bullets hurt you less.",
            ["Carbon Kneejoints"] = "Crouching slows you down less.",
            ["Charging Booster"] = "Radar boosters can charge items.",
            ["Clay Glasses"] = "See a Clay Surgeon from further away.",
            ["Climbing Gloves"] = "Climb ladders faster.",
            ["Deeper Pockets"] = "Carry more two-handed items.",
            ["Discombobulator"] = "Type initattack on the terminal to stun every enemy near the ship.",
            ["Drop Pod Thrusters"] = "The store's drop pod lands sooner and leaves once it's emptied.",
            ["Effective Bandaids"] = "Natural healing heals more each time.",
            ["Efficient Engines"] = "Flying to a moon costs less.",
            ["Explosion Resistance"] = "Explosions hurt you less.",
            ["Fast Encryption"] = "The signal translator sends faster and takes longer messages.",
            ["Fedora Suit"] = "Butlers don't attack you just for being alone with them.",
            ["Fusion Matter"] = "Teleport with some items still in your hands.",
            ["Hiking Boots"] = "Uphill slopes slow you down less.",
            ["Hollow Point"] = "The shotgun does more damage.",
            ["Hunter"] = "Killed monsters leave samples to sell; each level adds more kinds of monster.",
            ["Item Duplicator"] = "Store deliveries can come with a free copy.",
            ["Jet Fuel"] = "The jetpack speeds up faster.",
            ["Jetpack Thrusters"] = "The jetpack's top speed is higher.",
            ["Landing Thrusters"] = "The ship lands and takes off faster.",
            ["Lethal Deals"] = "At least one store item is always on sale.",
            ["Life Insurance"] = "Losing a crew member costs fewer credits.",
            ["Lightning Rod"] = "Lightning aimed at you or your metal can hit the ship instead.",
            ["Lithium Batteries"] = "Battery items use their charge more slowly.",
            ["Locksmith"] = "Pick locked doors by hand with a little pin game.",
            ["Long Barrel"] = "The shotgun reaches further.",
            ["Malware Broadcaster"] = "Turning off a turret or mine from the terminal destroys it instead.",
            ["Market Influence"] = "Items on sale are always at least this much off.",
            ["Mechanical Arms"] = "Reach items and switches from further away.",
            ["Medical Nanobots"] = "Natural healing heals you higher.",
            ["Midas Touch"] = "Scrap on the moons is worth more.",
            ["NV Headset Batteries"] = "The night vision headset's battery lasts longer and recharges faster.",
            ["Oxygen Canisters"] = "Use up air more slowly under water.",
            ["Particle Infuser"] = "Teleporters work faster.",
            ["Protein Powder"] = "Shovels and signs hit harder.",
            ["Quantum Disruptor"] = "Days on a moon last longer.",
            ["Quick Hands"] = "Interact with things faster.",
            ["Reinforced Boots"] = "Falls hurt you less.",
            ["Rubber Boots"] = "Water and quicksand slow you down less.",
            ["Running Shoes"] = "Run faster; at the last level your footsteps are quieter.",
            ["Scavenger Instincts"] = "More scrap on each moon.",
            ["Scrap Keeper"] = "When the whole crew dies, each piece of scrap may stay on the ship.",
            ["Shutter Batteries"] = "The ship's doors stay shut longer.",
            ["Sick Beats"] = "A playing boombox makes nearby crew faster, stronger and tougher.",
            ["Sigurd Access"] = "The Company sometimes pays more for scrap.",
            ["Silver Bullets"] = "The shotgun can kill a Ghost Girl.",
            ["Sleight of Hand"] = "Reload the shotgun faster.",
            ["Smarter Lockpick"] = "The lockpicker opens doors faster.",
            ["Stimpack"] = "More health.",
            ["Strong Legs"] = "Jump higher.",
            ["Stronger Beacon"] = "The radar keeps showing crew who go into caves.",
            ["TZP Buffer"] = "TZP-Inhalant helps more and makes you dizzy less.",
            ["Traction Boots"] = "Change direction more quickly.",
            ["Walkie GPS"] = "Holding a walkie-talkie shows where you are and the time.",
            ["Weed Genetic Manipulation"] = "Weed killer kills plants faster.",
        };

        internal static string For(string name) =>
            lines.TryGetValue(name, out var s) ? s : $"The Lategame Upgrades upgrade {name}.";
    }
}
