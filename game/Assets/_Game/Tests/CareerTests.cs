using System;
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
        /// <summary>Two airports for the trainee, the first for two days, and two for the officer.</summary>
        private static Career New => new Career(new[] { (2, 0), (1, 0), (1, 1), (1, 1) });

        [Test]
        public void GoesFromAirportToAirport()
        {
            Career career = New;
            Assert.AreEqual(DayResult.Passed, career.Finish(Perfect));
            Assert.AreEqual(DayResult.Moved, career.Finish(Perfect));
            Assert.AreEqual(DayResult.Promoted, career.Finish(Perfect));
            Assert.AreEqual((2, 1, 2), (career.Stop, career.Rank, career.Farthest));
        }

        [Test]
        public void GoesRoundAgainAtTheHighestRank()
        {
            Career career = New;
            for (int i = 0; i < 4; i++) career.Finish(Perfect);
            Assert.AreEqual(DayResult.Finished, career.Finish(Perfect));
            Assert.AreEqual((0, 1, 1), (career.Stop, career.Rank, career.Laps));
            Assert.IsTrue(career.IsOpen(3));
        }

        [Test]
        public void OneMistakePerPassengerIsTolerated() => Assert.AreEqual(DayResult.Passed, New.Finish(Shift(Threat.Liquid, Threat.Liquid)));

        [Test]
        public void AWeaponIsWorseThanADrink()
        {
            Career career = New;
            Assert.AreEqual(DayResult.Repeat, career.Finish(Shift(Threat.Weapon, Threat.None)));
            Assert.AreEqual((0, 1), (career.Day, career.Warnings));
        }

        [Test]
        public void ThreeBadDaysLeadBackToWhereTheRankBegan()
        {
            Career career = New;
            for (int i = 0; i < 4; i++) career.Finish(Perfect);
            Assert.AreEqual(3, career.Stop);
            career.Finish(Terrible);
            career.Finish(Terrible);
            Assert.AreEqual(DayResult.Demoted, career.Finish(Terrible));
            Assert.AreEqual((2, 1, 0), (career.Stop, career.Rank, career.Warnings));
            Assert.IsTrue(career.IsOpen(3), "what has been reached stays open");
        }

        [Test]
        public void APerfectDayRemovesAWarning()
        {
            var career = new Career(new[] { (5, 0) });
            career.Finish(Terrible);
            career.Finish(Perfect);
            Assert.AreEqual(0, career.Warnings);
        }

        [Test]
        public void IsTheSameAfterSaving()
        {
            Career career = New, loaded = New;
            foreach (ShiftLog log in new[] { Perfect, Perfect, Terrible }) career.Finish(log);
            loaded.Load(career.Save());
            Assert.AreEqual(career.Save(), loaded.Save());
            Assert.AreEqual((1, 1, 1), (loaded.Stop, loaded.Warnings, loaded.Farthest));
        }

        [TestCase(null), TestCase(""), TestCase("nonsense"), TestCase("9;0;0;0;0;0;0"), TestCase("0;7;0;0;0;0;0"), TestCase("0;0;-1;0;0;0;0"), TestCase("1;0;0;4;9000")]
        public void ABrokenSaveMeansStartingOver(string saved)
        {
            Career career = New;
            career.Load(saved);
            Assert.AreEqual("0;0;0;0;0;0;0", career.Save());
        }

        [Test]
        public void RanksNeverGoDown() => Assert.Throws<ArgumentException>(() => new Career(new[] { (1, 1), (1, 0) }));
    }
}
