using System.Linq;
using NUnit.Framework;

namespace Wayc.Rules.Tests
{
    public class LineupTests
    {
        /// <summary>Two that could be anybody, and two that there is only one of.</summary>
        private static readonly bool[] Cast = { false, true, false, true };

        [Test]
        public void PeopleWithANameComeOnceAndNotAlwaysInTheSamePlace([Values(0, 20, 30)] int length)
        {
            int[][] queues = Enumerable.Range(0, 60).Select(seed => Lineup.Of(Cast, length, seed)).ToArray();
            foreach (int[] queue in queues)
            {
                Assert.AreEqual(length == 0 ? Lineup.Ordinary : length, queue.Length);
                Assert.AreEqual((1, 1), (queue.Count(i => i == 1), queue.Count(i => i == 3)));
                Assert.IsTrue(queue.Contains(0) && queue.Contains(2));
            }
            Assert.Greater(queues.Select(q => System.Array.IndexOf(q, 1)).Distinct().Count(), 10);
        }

        [Test]
        public void ShiftsBeginShortAndGrowSlowly()
        {
            int[] lengths = Enumerable.Range(0, 50).Select(stop => Lineup.Length(stop, Lineup.Ordinary)).ToArray();
            Assert.AreEqual((12, Lineup.Ordinary), (lengths[0], lengths[49]));
            for (int i = 1; i < 50; i++) Assert.That(lengths[i] - lengths[i - 1], Is.InRange(0, 1));
            Assert.Less(lengths[10], 17);
        }

        [Test]
        public void IsTheSameForTheSameSeed() => CollectionAssert.AreEqual(Lineup.Of(Cast, 20, 5), Lineup.Of(Cast, 20, 5));

        [Test]
        public void WorksWithOnlyKnownPeopleAndWithTooManyOfThem()
        {
            CollectionAssert.AreEqual(new[] { 0, 1, 0 }, Lineup.Of(new[] { true, true }, 3, 1));
            Assert.AreEqual(1, Lineup.Of(Cast, 1, 1).Length);
        }
    }
}
