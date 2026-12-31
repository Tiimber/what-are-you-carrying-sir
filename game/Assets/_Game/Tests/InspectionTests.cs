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
        private static readonly ItemSpec Soda = new ItemSpec("soda", 1, .6f, .6f, Verdict.Bin, Threat.Liquid);
        private static readonly ItemSpec Knife = new ItemSpec("knife", 3, .2f, .5f, Verdict.Police, Threat.Weapon);

        private static InspectionResult Result(ItemSpec spec, Verdict verdict)
        {
            var inspection = new Inspection(new[] { spec });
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
            Assert.AreEqual(expected == null ? Inspection.PointsPerItem : 0, result.Points);
        }

        [Test]
        public void LaptopInTrayIsFine()
        {
            var inspection = new Inspection(new[] { Laptop });
            inspection.SendToTray(inspection.Items[0]);
            Assert.IsEmpty(inspection.Finish().Mistakes);
        }

        [Test]
        public void TrayDoesNotExcuseAKnife()
        {
            var inspection = new Inspection(new[] { Knife });
            inspection.SendToTray(inspection.Items[0]);
            Assert.AreEqual(MistakeKind.LetThrough, inspection.Finish().Mistakes.Single().Kind);
        }

        [Test]
        public void PoliceTakeOverWhatWasNotJudged()
        {
            var inspection = new Inspection(new[] { Shirt, Knife, Soda });
            inspection.Judge(inspection.Items[0], Verdict.Bin);
            inspection.Judge(inspection.Items[1], Verdict.Police);
            Assert.Throws<InvalidOperationException>(() => inspection.Judge(inspection.Items[2], Verdict.Bin));
            InspectionResult result = inspection.Finish();
            Assert.AreEqual(MistakeKind.WrongConfiscation, result.Mistakes.Single().Kind);
            Assert.AreEqual(Inspection.PointsPerItem, result.Points);
        }

        [Test]
        public void MindCanBeChangedUntilTheBagLeaves()
        {
            var inspection = new Inspection(new[] { Shirt });
            inspection.Judge(inspection.Items[0], Verdict.Bin);
            inspection.Judge(inspection.Items[0], Verdict.Ok);
            Assert.IsEmpty(inspection.Finish().Mistakes);
            Assert.Throws<InvalidOperationException>(() => inspection.Finish());
        }

        [Test]
        public void RepeatedMistakesEscalatePerThreat()
        {
            var log = new ShiftLog();
            var heard = new List<(Threat, int, bool)>();
            log.Happened += c => heard.Add((c.Mistake.Item.Threat, c.Severity, c.IsAnnounced));
            for (int i = 0; i < 4; i++) log.Add(Result(Knife, Verdict.Ok));
            log.Add(Result(Soda, Verdict.Ok));
            log.Add(Result(Shirt, Verdict.Bin));
            CollectionAssert.AreEqual(new[]
            {
                (Threat.Weapon, 1, true), (Threat.Weapon, 2, true), (Threat.Weapon, 3, true), (Threat.Weapon, 3, true),
                (Threat.Liquid, 1, true), (Threat.None, 1, false)
            }, heard);
            Assert.AreEqual(5, log.Count(MistakeKind.LetThrough));
            Assert.AreEqual(6, log.Passengers);
        }

        [Test]
        public void ProhibitedItemNeedsAThreat()
        {
            Assert.Throws<ArgumentException>(() => new ItemSpec("x", 1, 1, 1, Verdict.Bin));
            Assert.Throws<ArgumentException>(() => new ItemSpec("x", 1, 1, 1, Verdict.Ok, Threat.Weapon));
        }
    }
}
