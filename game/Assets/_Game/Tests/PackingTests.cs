using System.Linq;
using NUnit.Framework;

namespace Wayc.Rules.Tests
{
    public class PackingTests
    {
        private const float Width = 5, Height = 1.6f, Depth = 3.3f;

        private static readonly ItemSpec Shirt = new ItemSpec("shirt", 2.2f, .36f, 2.6f);
        private static readonly ItemSpec Laptop = new ItemSpec("laptop", 3.1f, .2f, 2.1f, requiresTray: true);
        private static readonly ItemSpec Pills = new ItemSpec("pills", .5f, .5f, .9f);
        private static readonly ItemSpec Knife = new ItemSpec("knife", 3.1f, .2f, .5f, Threat.Weapon);

        private static PackingList List(float contrabandChance) => new PackingList(new[]
        {
            new PackingList.Entry(Shirt, .6f, 5), new PackingList.Entry(Laptop, .7f, 1), new PackingList.Entry(Pills, .5f, 3)
        }, new[] { Knife }, contrabandChance);

        private static PackedBag Pack(int seed, float contrabandChance = .5f)
        {
            var random = new SeededRandom(seed);
            return BagPacker.Pack(List(contrabandChance).Roll(random), Width, Height, Depth, random);
        }

        [Test]
        public void SameSeedGivesTheSameBag()
        {
            for (int seed = 0; seed < 50; seed++)
                CollectionAssert.AreEqual(Pack(seed).Placements, Pack(seed).Placements);
        }

        [Test]
        public void DifferentSeedsGiveDifferentBags()
        {
            int distinct = Enumerable.Range(0, 50)
                .Select(seed => string.Join("|", Pack(seed).Placements.Select(p => $"{p.Item.Id}{p.X}{p.Z}"))).Distinct().Count();
            Assert.Greater(distinct, 45);
        }

        /// <summary>Pins the sequence: if this fails, every saved seed in the game means something else.</summary>
        [Test]
        public void RandomSequenceNeverChanges()
        {
            var random = new SeededRandom(133713370);
            CollectionAssert.AreEqual(new[] { 200, 155, 940, 987, 841, 21 },
                Enumerable.Range(0, 6).Select(_ => random.Index(1000)).ToArray());
        }

        [Test]
        public void WhatIsImportantIsNeverLeftOut()
        {
            for (int seed = 0; seed < 200; seed++)
            {
                var random = new SeededRandom(seed);
                PackedBag bag = BagPacker.Pack(Enumerable.Repeat(Shirt, 12).Append(Pills), Width, Height, Depth, random, new[] { Pills });
                Assert.That(bag.LeftOut, Is.Not.Empty);
                Assert.That(bag.Placements.Any(p => p.Item == Pills), $"seed {seed}");
            }
        }

        [Test]
        public void ItemsStayInsideAndNeverOverlap()
        {
            for (int seed = 0; seed < 300; seed++)
            {
                var placements = Pack(seed).Placements;
                for (int i = 0; i < placements.Count; i++)
                {
                    Placement a = placements[i];
                    Assert.LessOrEqual(System.Math.Abs(a.X) + a.Width / 2, Width / 2 + 1e-3f, $"seed {seed}: {a.Item.Id} sticks out");
                    Assert.LessOrEqual(System.Math.Abs(a.Z) + a.Depth / 2, Depth / 2 + 1e-3f, $"seed {seed}: {a.Item.Id} sticks out");
                    Assert.LessOrEqual(a.Top, Height + 1e-3f, $"seed {seed}: the lid does not close over {a.Item.Id}");
                    for (int j = i + 1; j < placements.Count; j++)
                    {
                        Placement b = placements[j];
                        bool apart = !a.CoversSameFloorAs(b) || a.Top <= b.Y + 1e-3f || b.Top <= a.Y + 1e-3f;
                        Assert.IsTrue(apart, $"seed {seed}: {a.Item.Id} is inside {b.Item.Id}");
                    }
                }
            }
        }

        [Test]
        public void ContrabandIsNeverLeftOut()
        {
            for (int seed = 0; seed < 300; seed++)
                Assert.AreEqual(1, Pack(seed, 1f).Placements.Count(p => p.Item == Knife), $"seed {seed}");
        }

        [Test]
        public void HonestPassengersExist()
        {
            for (int seed = 0; seed < 100; seed++)
                Assert.IsFalse(Pack(seed, 0f).Placements.Any(p => p.Item.Threat != Threat.None));
        }

        [Test]
        public void WhatDoesNotFitIsReported()
        {
            var random = new SeededRandom(1);
            PackedBag bag = BagPacker.Pack(Enumerable.Repeat(Shirt, 40), Width, Height, Depth, random);
            Assert.AreEqual(40, bag.Placements.Count + bag.LeftOut.Count);
            Assert.Greater(bag.LeftOut.Count, 0);
        }

        [Test]
        public void NeighbouringSeedsHaveNothingInCommon()
        {
            for (int seed = 0; seed < 50; seed++)
            {
                SeededRandom a = new SeededRandom(seed), b = new SeededRandom(seed + 1);
                int[] first = Enumerable.Range(0, 20).Select(_ => a.Index(1000000)).ToArray();
                int[] second = Enumerable.Range(0, 20).Select(_ => b.Index(1000000)).ToArray();
                Assert.LessOrEqual(first.Intersect(second).Count(), 1);
            }
        }
    }
}
