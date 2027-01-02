using System.Collections.Generic;
using System.Linq;

namespace Wayc.Rules
{
    /// <summary>Something that makes one passenger different from the last ten.</summary>
    public enum Encounter
    {
        None,
        /// <summary>The first of two who travel together. They may have shared more than the ticket.</summary>
        Couple,
        /// <summary>The second of them, right behind.</summary>
        Partner,
        /// <summary>Has found something in a bin.</summary>
        Finder,
        /// <summary>Has packed perfectly, and would like somebody to see it.</summary>
        Perfect
    }

    /// <summary>
    /// Decides where in a shift something unusual happens: once or twice, and never on the first day, when everything is unusual. What they say gives nothing away,
    /// since most couples have shared nothing but a ticket, and not everybody who is proud of their packing should be.
    /// </summary>
    public static class Encounters
    {
        public const float SharedWeapon = .5f, PerfectlyHonest = .75f;
        /// <summary>Nothing can be found in the bin before there is something in it.</summary>
        private const int FirstFinder = 5;

        /// <param name="anybody">For each place in the queue, whether it is for somebody without a name of their own.</param>
        /// <returns>What happens at which place.</returns>
        public static Dictionary<int, Encounter> Plan(IReadOnlyList<bool> anybody, SeededRandom random)
        {
            var plan = new Dictionary<int, Encounter>();
            var kinds = new List<Encounter> { Encounter.Couple, Encounter.Finder, Encounter.Perfect };
            int wanted = 1 + random.Index(2);
            while (plan.Values.Count(e => e != Encounter.Partner) < wanted && kinds.Count > 0)
            {
                Encounter kind = kinds[random.Index(kinds.Count)];
                kinds.Remove(kind);
                bool Free(int i) => i < anybody.Count && anybody[i] && !plan.ContainsKey(i);
                int[] places = Enumerable.Range(0, anybody.Count).Where(i => Free(i) && (kind != Encounter.Couple || Free(i + 1)) && (kind != Encounter.Finder || i >= FirstFinder)).ToArray();
                if (places.Length == 0) continue;
                int place = places[random.Index(places.Length)];
                plan[place] = kind;
                if (kind == Encounter.Couple) plan[place + 1] = Encounter.Partner;
            }
            return plan;
        }
    }
}
