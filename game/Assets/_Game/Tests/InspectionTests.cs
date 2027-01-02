using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace Wayc.Rules.Tests
{
    public class InspectionTests
    {
        private static readonly ItemSpec Shirt = new ItemSpec("shirt", 2, .3f, 2);
        private static readonly ItemSpec Laptop = new ItemSpec("laptop", 3, .2f, 2, requiresTray: true);
        private static readonly ItemSpec Soda = new ItemSpec("soda", 1, .6f, .6f, Threat.Liquid);
        private static readonly ItemSpec Knife = new ItemSpec("knife", 3, .2f, .5f, Threat.Weapon);

        private static readonly Protocol Ordinary = new Protocol(new[] { new Rule(Threat.Weapon, Verdict.Police, "Weapons", ""), new Rule(Threat.Liquid, Verdict.Bin, "Drinks", "") }, true);

        private static InspectionResult Result(ItemSpec spec, Verdict verdict)
        {
            var inspection = new Inspection(new[] { spec }, Ordinary);
            if (verdict != Verdict.Undecided) inspection.Judge(inspection.Items[0], verdict);
            return inspection.Finish();
        }

        private static IEnumerable<TestCaseData> Verdicts()
        {
            yield return new TestCaseData(Shirt, Verdict.Undecided, null);
            yield return new TestCaseData(Shirt, Verdict.Ok, null);
            yield return new TestCaseData(Shirt, Verdict.Bin, MistakeKind.WrongConfiscation);
            yield return new TestCaseData(Shirt, Verdict.Police, MistakeKind.FalseArrest);
            yield return new TestCaseData(Soda, Verdict.Undecided, MistakeKind.LetThrough);
            yield return new TestCaseData(Soda, Verdict.Ok, MistakeKind.LetThrough);
            yield return new TestCaseData(Soda, Verdict.Bin, null);
            yield return new TestCaseData(Soda, Verdict.Police, MistakeKind.FalseArrest);
            yield return new TestCaseData(Knife, Verdict.Undecided, MistakeKind.LetThrough);
            yield return new TestCaseData(Knife, Verdict.Bin, MistakeKind.NotReported);
            yield return new TestCaseData(Knife, Verdict.Police, null);
            yield return new TestCaseData(Laptop, Verdict.Ok, MistakeKind.SkippedTray);
        }

        [TestCaseSource(nameof(Verdicts))]
        public void VerdictIsGraded(ItemSpec spec, Verdict verdict, MistakeKind? expected)
        {
            InspectionResult result = Result(spec, verdict);
            Assert.AreEqual(expected, result.Mistakes.Count == 0 ? (MistakeKind?)null : result.Mistakes.Single().Kind);
            Assert.AreEqual(expected == null, result.Grade == Grade.A);
        }

        [Test]
        public void AMissionCanAddReplaceAndRemoveRules()
        {
            Protocol today = Ordinary.With(new[] { new Rule(Threat.Food, Verdict.Bin, "Fruit", ""), new Rule(Threat.Liquid, Verdict.Police, "Drinks", "") }, new[] { Threat.Weapon }, false);
            Assert.AreEqual(Verdict.Bin, today.For(Threat.Food), "added");
            Assert.AreEqual(Verdict.Police, today.For(Threat.Liquid), "replaced");
            Assert.AreEqual(Verdict.Ok, today.For(Threat.Weapon), "removed");
            CollectionAssert.AreEqual(new[] { "Fruit", "Drinks" }, today.Briefing.Select(n => n.Title));
            Assert.AreEqual(Verdict.Bin, Ordinary.For(Threat.Liquid), "the airport itself has not changed");
        }

        [Test]
        public void LaptopInTrayIsFine()
        {
            var inspection = new Inspection(new[] { Laptop }, Ordinary);
            inspection.SendToTray(inspection.Items[0]);
            Assert.IsEmpty(inspection.Finish().Mistakes);
        }

        [Test]
        public void EachMistakeCostsAGradeAndAMissedWeaponCostsAllOfThem()
        {
            Grade Of(params ItemSpec[] letThrough) => new Inspection(letThrough, Ordinary).Finish().Grade;
            Assert.AreEqual(Grade.A, Of(Shirt, Shirt));
            Assert.AreEqual(Grade.B, Of(Shirt, Soda));
            Assert.AreEqual(Grade.C, Of(Soda, Soda));
            Assert.AreEqual(Grade.D, Of(Soda, Soda, Soda, Soda, Soda));
            Assert.AreEqual(Grade.F, Of(Shirt, Shirt, Knife));
            Assert.AreEqual(Grade.F, Result(Shirt, Verdict.Police).Grade);
            Assert.AreEqual(Grade.B, Result(Knife, Verdict.Bin).Grade, "at least it did not fly");
        }

        [Test]
        public void TrayDoesNotExcuseAKnife()
        {
            var inspection = new Inspection(new[] { Knife }, Ordinary);
            inspection.SendToTray(inspection.Items[0]);
            Assert.AreEqual(MistakeKind.LetThrough, inspection.Finish().Mistakes.Single().Kind);
        }

        [Test]
        public void NothingElseInTheBagMattersWhenThePoliceTakeOver()
        {
            Inspection Called(int guilty)
            {
                var inspection = new Inspection(new[] { Shirt, Knife, Soda, Laptop, Soda }, Ordinary);
                inspection.Judge(inspection.Items[0], guilty == 0 ? Verdict.Undecided : Verdict.Bin);
                inspection.Judge(inspection.Items[2], Verdict.Ok);
                inspection.Judge(inspection.Items[3], Verdict.Ok);
                inspection.Judge(inspection.Items[guilty], Verdict.Police);
                Assert.Throws<InvalidOperationException>(() => inspection.Judge(inspection.Items[4], Verdict.Bin));
                return inspection;
            }
            Assert.AreEqual(Grade.A, Called(1).Finish().Grade);
            Assert.AreEqual(MistakeKind.FalseArrest, Called(0).Finish().Mistakes.Single().Kind, "but they must have been called for a reason");
        }

        [Test]
        public void MindCanBeChangedUntilTheBagLeaves()
        {
            var inspection = new Inspection(new[] { Shirt }, Ordinary);
            inspection.Judge(inspection.Items[0], Verdict.Bin);
            inspection.Judge(inspection.Items[0], Verdict.Ok);
            Assert.IsEmpty(inspection.Finish().Mistakes);
            Assert.Throws<InvalidOperationException>(() => inspection.Finish());
        }

        [Test]
        public void RepeatedMistakesEscalatePerThreat()
        {
            var log = new ShiftLog();
            var heard = new List<(MistakeKind, Threat, int)>();
            void Add(InspectionResult result) { foreach (Consequence c in log.Add(result)) heard.Add((c.Mistake.Kind, c.Mistake.Threat, c.Severity)); }
            for (int i = 0; i < 4; i++) Add(Result(Knife, Verdict.Ok));
            Add(Result(Soda, Verdict.Ok));
            Add(Result(Shirt, Verdict.Bin));
            CollectionAssert.AreEqual(new[]
            {
                (MistakeKind.LetThrough, Threat.Weapon, 1), (MistakeKind.LetThrough, Threat.Weapon, 2), (MistakeKind.LetThrough, Threat.Weapon, 3), (MistakeKind.LetThrough, Threat.Weapon, 4),
                (MistakeKind.LetThrough, Threat.Liquid, 1), (MistakeKind.WrongConfiscation, Threat.None, 1)
            }, heard);
            Assert.AreEqual(5, log.Count(MistakeKind.LetThrough));
            Assert.AreEqual((6, 4, 2), (log.Passengers, log.Count(Grade.F), log.Count(Grade.B)));
        }

        [Test]
        public void OnlyTheWorstIsAnnouncedAndNothingTwice()
        {
            var log = new ShiftLog();
            var inspection = new Inspection(new[] { Shirt, Soda, Soda, Laptop, Knife }, Ordinary);
            inspection.Judge(inspection.Items[0], Verdict.Bin);
            IReadOnlyList<Consequence> news = log.Add(inspection.Finish(), "Somebody");
            Assert.AreEqual(ShiftLog.MostAnnounced, news.Count);
            Assert.AreEqual(Threat.Weapon, news[0].Mistake.Threat);
            Assert.AreEqual(("Somebody", 5), (log.Handled[0].Who, log.Handled[0].Result.Mistakes.Count), "the log has everything");
        }

        [TestCase(Verdict.Ok, false)]
        [TestCase(Verdict.Police, true)]
        public void PiratedFilmsMatterOnlyWhereTheRulesSaySo(Verdict rule, bool isMistake)
        {
            var protocol = new Protocol(new[] { new Rule(Threat.Piracy, rule, "Films", "") }, false);
            foreach (bool pirated in new[] { false, true })
            {
                var inspection = new Inspection(new[] { Laptop }, protocol);
                inspection.Store(inspection.Items[0], Disk.Create(new SeededRandom(1), pirated));
                Assert.AreEqual(isMistake && pirated, inspection.IsForbidden(inspection.Items[0]));
                IReadOnlyList<Mistake> mistakes = inspection.Finish().Mistakes;
                Assert.AreEqual(isMistake && pirated ? 1 : 0, mistakes.Count);
                if (mistakes.Count > 0) Assert.AreEqual(Threat.Piracy, mistakes[0].Threat);
            }
        }

        [Test]
        public void DisksHoldPiratedFilmsOnlyWhenTheyShould()
        {
            for (int seed = 0; seed < 50; seed++)
            {
                Assert.AreEqual(3, Disk.Create(new SeededRandom(seed), true).Everything.Count(f => f.IsPirated));
                Assert.AreEqual(0, Disk.Create(new SeededRandom(seed), false).Everything.Count(f => f.IsPirated));
            }
        }

        [Test]
        public void RulesMustMakeSense()
        {
            var rule = new Rule(Threat.Weapon, Verdict.Police, "Weapons", "");
            Assert.Throws<ArgumentException>(() => new Protocol(new[] { rule, rule }, false));
            Assert.Throws<ArgumentException>(() => new Protocol(new[] { new Rule(Threat.None, Verdict.Bin, "", "") }, false));
            Assert.Throws<ArgumentException>(() => new Protocol(new[] { new Rule(Threat.Food, Verdict.Undecided, "", "") }, false));
        }

        [Test]
        public void BriefingListsEveryRuleAndLaptops() =>
            CollectionAssert.AreEqual(new[] { Stamp.Police, Stamp.Bin, Stamp.Tray }, Ordinary.Briefing.Select(n => n.Stamp));
    }
}
