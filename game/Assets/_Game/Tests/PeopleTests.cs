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
