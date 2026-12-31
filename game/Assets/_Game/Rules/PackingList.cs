using System;
using System.Collections.Generic;

namespace Wayc.Rules
{
    /// <summary>What a passenger tends to pack.</summary>
    public sealed class PackingList
    {
        public readonly struct Entry
        {
            public readonly ItemSpec Item;
            public readonly float Probability;
            public readonly int MaxAmount;

            public Entry(ItemSpec item, float probability, int maxAmount)
            {
                Item = item ?? throw new ArgumentNullException(nameof(item));
                Probability = probability;
                MaxAmount = maxAmount;
            }
        }

        public IReadOnlyList<Entry> Belongings { get; }
        public IReadOnlyList<ItemSpec> Contraband { get; }
        public float ContrabandChance { get; }

        public PackingList(IReadOnlyList<Entry> belongings, IReadOnlyList<ItemSpec> contraband, float contrabandChance)
        {
            Belongings = belongings;
            Contraband = contraband;
            ContrabandChance = contrabandChance;
        }

        /// <summary>Each unit is rolled on its own, so a probability of 0.5 and a maximum of 4 gives two on average.</summary>
        public List<ItemSpec> Roll(SeededRandom random)
        {
            var items = new List<ItemSpec>();
            foreach (Entry entry in Belongings)
                for (int i = 0; i < entry.MaxAmount; i++)
                    if (random.Chance(entry.Probability)) items.Add(entry.Item);
            if (Contraband.Count > 0 && random.Chance(ContrabandChance))
                items.Add(Contraband[random.Index(Contraband.Count)]);
            return items;
        }
    }
}
