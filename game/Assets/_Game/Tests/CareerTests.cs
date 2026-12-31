using System.Linq;
using NUnit.Framework;

namespace Wayc.Rules.Tests
{
    public class CareerTests
    {
        private static readonly Protocol Rules = new Protocol(new[] { new Rule(Threat.Weapon, Verdict.Police, "Weapons", ""), new Rule(Threat.Liquid, Verdict.Bin, "Drinks", "") }, true);

        /// <summary>One item per passenger, and nobody looks at any of them.</summary>
        private static ShiftLog Shift(params Threat[] letThrough)
        {
            var log = new ShiftLog();
            foreach (Threat threat in letThrough) log.Add(new Inspection(new[] { new ItemSpec("thing", 1, 1, 1, threat) }, Rules).Finish());
            return log;
        }

        private static ShiftLog Perfect => Shift(Threat.None, Threat.None);
        private static ShiftLog Terrible => Shift(Threat.Weapon);

        [Test]
        public void TheLastDayOfARankIsAPromotion()
        {
            var career = new Career(new[] { 2, 1 });
            Assert.AreEqual(DayResult.Passed, career.Finish(Perfect));
            Assert.AreEqual(DayResult.Promoted, career.Finish(Perfect));
            Assert.AreEqual((1, 0), (career.Rank, career.Day));
        }

        [Test]
        public void TheLastRankGoesOnForEver()
        {
            var career = new Career(new[] { 2 });
            for (int i = 0; i < 5; i++) Assert.AreEqual(DayResult.Passed, career.Finish(Perfect));
            Assert.AreEqual((0, 1, 5), (career.Rank, career.Day, career.Worked));
        }

        [Test]
        public void OneMistakePerPassengerIsTolerated()
        {
            Assert.AreEqual(DayResult.Passed, new Career(new[] { 2 }).Finish(Shift(Threat.Liquid, Threat.Liquid)));
        }

        [Test]
        public void AWeaponIsWorseThanADrink()
        {
            var career = new Career(new[] { 2 });
            Assert.AreEqual(DayResult.Repeat, career.Finish(Shift(Threat.Weapon, Threat.None)));
            Assert.AreEqual((0, 1), (career.Day, career.Warnings));
        }

        [Test]
        public void ThreeBadDaysAndYouAreOut()
        {
            var career = new Career(new[] { 1, 5 });
            career.Finish(Perfect);
            career.Finish(Terrible);
            career.Finish(Terrible);
            Assert.AreEqual(DayResult.Fired, career.Finish(Terrible));
            Assert.AreEqual((0, 0, 0), (career.Rank, career.Warnings, career.Points));
        }

        [Test]
        public void APerfectDayRemovesAWarning()
        {
            var career = new Career(new[] { 5 });
            career.Finish(Terrible);
            career.Finish(Perfect);
            Assert.AreEqual(0, career.Warnings);
        }

        [Test]
        public void IsTheSameAfterSaving()
        {
            var career = new Career(new[] { 1, 3 });
            foreach (ShiftLog log in new[] { Perfect, Perfect, Terrible }) career.Finish(log);
            var loaded = new Career(new[] { 1, 3 });
            loaded.Load(career.Save());
            Assert.AreEqual(career.Save(), loaded.Save());
            Assert.AreEqual((1, 1, 1), (loaded.Rank, loaded.Day, loaded.Warnings));
        }

        [TestCase(null), TestCase(""), TestCase("nonsense"), TestCase("9;0;0;0;0"), TestCase("0;7;0;0;0"), TestCase("0;0;-1;0;0")]
        public void ABrokenSaveMeansStartingOver(string saved)
        {
            var career = new Career(new[] { 2 });
            career.Load(saved);
            Assert.AreEqual("0;0;0;0;0", career.Save());
        }
    }
}
