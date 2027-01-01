using System.Linq;
using NUnit.Framework;
using Wayc.Rules;

namespace Wayc.Tests
{
    public sealed class QuirksTests
    {
        [Test]
        public void SurprisesAreRare()
        {
            var random = new SeededRandom(4);
            int surprises = Enumerable.Range(0, 3000).Count(_ => Quirks.Roll(random, 0).Surprising);
            Assert.That(surprises, Is.InRange(130, 270));
        }

        [Test]
        public void OnlyClothesHaveFlaws()
        {
            var random = new SeededRandom(4);
            Assert.That(Enumerable.Range(0, 200).All(_ => Quirks.Roll(random, 0).Flaw == -1));
            int[] flaws = Enumerable.Range(0, 300).Select(_ => Quirks.Roll(random, 3).Flaw).Distinct().OrderBy(f => f).ToArray();
            Assert.That(flaws, Is.EqualTo(new[] { -1, 0, 1, 2 }));
        }

        [Test]
        public void TheSameSeedGivesTheSameQuirks()
        {
            SeededRandom a = new SeededRandom(9), b = new SeededRandom(9);
            for (int i = 0; i < 50; i++)
            {
                Quirks first = Quirks.Roll(a, 3), second = Quirks.Roll(b, 3);
                Assert.That((first.Surprising, first.Flaw), Is.EqualTo((second.Surprising, second.Flaw)));
            }
        }

        [Test]
        public void EverySurpriseHasSomethingToBeSaidAboutIt() => Assert.That(Lines.SurpriseIds.All(id => Lines.Surprise(id).Length > 1));
    }
}
