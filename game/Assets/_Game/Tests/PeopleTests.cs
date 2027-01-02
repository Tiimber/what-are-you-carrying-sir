using System.Linq;
using NUnit.Framework;

namespace Wayc.Rules.Tests
{
    public class PeopleTests
    {
        private static readonly ItemSpec Shirt = new ItemSpec("Shirt", 2, .3f, 2);
        private static readonly ItemSpec Soda = new ItemSpec("SodaCan", 1, .6f, .6f, Threat.Liquid);

        [Test]
        public void SameSeedGivesTheSamePerson()
        {
            for (int seed = 0; seed < 30; seed++)
            {
                Person a = Person.Random(new SeededRandom(seed)), b = Person.Random(new SeededRandom(seed));
                Assert.AreEqual(a.Name + a.DateOfBirth + a.IdPhrase, b.Name + b.DateOfBirth + b.IdPhrase);
                foreach (var field in typeof(Appearance).GetFields().Where(f => !f.IsLiteral))
                    Assert.AreEqual(field.GetValue(a.Appearance), field.GetValue(b.Appearance), field.Name);
            }
        }

        [Test]
        public void FacesStayDrawable()
        {
            for (int seed = 0; seed < 500; seed++)
            {
                Appearance a = Appearance.Random(new SeededRandom(seed));
                foreach (var field in typeof(Appearance).GetFields().Where(f => f.FieldType == typeof(float)))
                    Assert.That((float)field.GetValue(a), Is.InRange(.35f, 1.65f), field.Name);
                Assert.Less(a.skin, Appearance.SkinTones);
                Assert.Less(a.hair, Appearance.HairColours);
            }
        }

        [Test]
        public void CountriesAreComplete()
        {
            Assert.Greater(Country.All.Count, 60);
            Assert.AreEqual(Country.All.Count, Country.All.Select(c => c.Code).Distinct().Count());
            foreach (Country c in Country.All)
            {
                Assert.AreEqual(3, c.Code.Length, c.Nationality);
                Assert.That(Country.Dyes.IndexOf(c.CoverColour), Is.GreaterThanOrEqualTo(0), c.Nationality);
                Assert.That(c.LightestSkin, Is.LessThanOrEqualTo(c.DarkestSkin), c.Nationality);
                Assert.Less(c.DarkestSkin, Appearance.SkinTones, c.Nationality);
                foreach (FlagShape shape in c.Flag)
                {
                    Assert.That(shape.Colours.All(d => Country.Dyes.IndexOf(d) >= 0), c.Nationality);
                    int numbers = shape.Numbers.Length;
                    Assert.That(shape.Kind == 'r' ? numbers == 4 : shape.Kind == 'c' || shape.Kind == 's' ? numbers == 3 : shape.Kind == 'p' ? numbers >= 6 && numbers % 2 == 0 : numbers == 0 && "hv".IndexOf(shape.Kind) >= 0, c.Nationality);
                }
            }
        }

        [Test]
        public void PeopleAreRarelyCalledTheSame()
        {
            var random = new SeededRandom(1);
            Person[] crowd = Enumerable.Range(0, 1000).Select(_ => Person.Random(random)).ToArray();
            Assert.Greater(crowd.Select(p => p.Name).Distinct().Count(), 800);
            Assert.Greater(crowd.Select(p => p.Nationality).Distinct().Count(), 55);
            Assert.AreEqual(Appearance.SkinTones * Appearance.Undertones, crowd.Select(p => (p.Appearance.skin, p.Appearance.undertone)).Distinct().Count());
            Assert.That(crowd.Where(p => p.Woman).All(p => p.Appearance.beard == BeardStyle.None));
            Assert.That(crowd.All(p => p.Woman == (Voice.For(p.Appearance.voicePitch).Id is "alto" or "soprano")));
        }

        [Test]
        public void MostMenAndWomenCanBeToldApart()
        {
            var random = new SeededRandom(4);
            Person[] crowd = Enumerable.Range(0, 1000).Select(_ => Person.Random(random)).ToArray();
            float Share(bool women, System.Func<Appearance, bool> has) => (float)crowd.Count(p => p.Woman == women && has(p.Appearance)) / crowd.Count(p => p.Woman == women);
            foreach (System.Func<Appearance, bool> sign in new System.Func<Appearance, bool>[] { a => a.shoulders < .94f, a => a.neck < .9f, a => a.lashes > 1.1f })
            {
                Assert.Greater(Share(true, sign), .9f);
                Assert.Less(Share(false, sign), .2f);
            }
        }

        [Test]
        public void MachinesCanReadEveryPassport()
        {
            var random = new SeededRandom(2);
            foreach (Country c in Country.All)
                foreach (bool woman in new[] { true, false })
                    foreach (string line in c.MachineLines(c.NameFor(random, woman), "1980-02-03", woman))
                    {
                        Assert.AreEqual(34, line.Length);
                        Assert.That(line.All(l => l == '<' || l >= 'A' && l <= 'Z' || l >= '0' && l <= '9'), line);
                    }
            Country sweden = Country.All.First(c => c.Code == "SWE");
            StringAssert.StartsWith("P<SWESODERLUND<<LINNEA<<", sweden.MachineLines("Linnéa Söderlund", "1980-02-03", true)[0]);
        }

        [Test]
        public void EveryDateOfBirthExists()
        {
            for (int seed = 0; seed < 300; seed++)
                Assert.IsTrue(System.DateTime.TryParse(Person.Random(new SeededRandom(seed)).DateOfBirth, out _));
        }

        [Test]
        public void OwnBooksComeFirstAndNoneTwice()
        {
            var own = new[] { new Book("A", "Me"), new Book("B", "Me") };
            var generic = new[] { new Book("C", "They"), new Book("D", "They") };
            var pile = new BookPile(own, generic, new SeededRandom(3));
            string[] titles = Enumerable.Range(0, 5).Select(_ => pile.Take().title).ToArray();
            CollectionAssert.AreEquivalent(new[] { "A", "B" }, titles.Take(2));
            CollectionAssert.AreEquivalent(new[] { "C", "D" }, titles.Skip(2).Take(2));
            Assert.AreEqual("Untitled", titles[4]);
        }

        [Test]
        public void MoodFollowsTreatment()
        {
            var mood = new Mood(0);
            mood.Judged(false, Verdict.Ok);
            Assert.Greater(mood.Value, 0);
            float before = mood.Value;
            mood.Judged(false, Verdict.Bin);
            float unfair = before - mood.Value;
            before = mood.Value;
            mood.Judged(true, Verdict.Bin);
            Assert.Greater(unfair, before - mood.Value, "losing something harmless should hurt more");
            mood.Judged(false, Verdict.Police);
            Assert.AreEqual(-1, mood.Value);
        }

        [Test]
        public void MoodStaysInRange()
        {
            var mood = new Mood(.5f);
            for (int i = 0; i < 20; i++) mood.Judged(true, Verdict.Ok);
            Assert.AreEqual(1, mood.Value);
            mood.Wait(100000);
            Assert.AreEqual(-1, mood.Value);
        }

        [Test]
        public void EveryThreatHasThreeDifferentAnnouncements()
        {
            foreach (Threat threat in new[] { Threat.Liquid, Threat.Replica, Threat.Drugs, Threat.Weapon, Threat.Piracy, Threat.Food, Threat.Dummy })
                Assert.AreEqual(3, Enumerable.Range(1, 3).Select(s => Lines.Announcement(threat, s)).Distinct().Count());
        }
    }
}
