using System.Linq;
using NUnit.Framework;
using Wayc.Rules;

namespace Wayc.Tests
{
    public sealed class MedicineTests
    {
        private static readonly Medicine[] Strict = Enumerable.Range(0, 800).Select(i => new Medicine(new SeededRandom(i), "Norma Lee Honest", i % 4 == 0, true)).ToArray();
        private static readonly ItemSpec Bottle = new ItemSpec("PillBottle", 1, 1, 1), Syrup = new ItemSpec("CoughSyrup", 1, 1, 1, Threat.Liquid);
        private static readonly Protocol Caring = new Protocol(new[] { new Rule(Threat.Forged, Verdict.Police, "Medicine", "..."), new Rule(Threat.Undocumented, Verdict.Bin, null, null), new Rule(Threat.Liquid, Verdict.Bin, "Drinks", "...") }, false);
        private static readonly Protocol Careless = new Protocol(new[] { new Rule(Threat.Liquid, Verdict.Bin, "Drinks", "...") }, false);

        private static InspectionResult Judge(ItemSpec item, Medicine medicine, Protocol protocol, Verdict verdict)
        {
            var inspection = new Inspection(new[] { item }, protocol);
            inspection.Prescribe(inspection.Items[0], medicine);
            inspection.Judge(inspection.Items[0], verdict);
            return inspection.Finish();
        }

        [Test]
        public void EverythingThatCanBeWrongIsWrongSometimes() =>
            Assert.That(Strict.Select(m => m.Paperwork).Distinct().Count(), Is.EqualTo(7));

        [Test]
        public void WhatIsWrongCanBeSeen()
        {
            foreach (Medicine m in Strict)
            {
                Assert.That(m.Patient != "Norma Lee Honest" || m.NotePatient != "Norma Lee Honest", Is.EqualTo(m.Paperwork == Paperwork.SomebodyElse));
                Assert.That(m.NoteFirst != m.First && m.NoteSecond != m.Second, Is.EqualTo(m.Paperwork == Paperwork.OtherPills));
                Assert.That(m.Amount != m.PerDay * m.NoteDays, Is.EqualTo(m.Paperwork == Paperwork.FarTooMany));
                Assert.That(m.ValidUntil < 2027, Is.EqualTo(m.Paperwork == Paperwork.Expired));
                Assert.That(m.First, Is.Not.EqualTo(m.Second));
            }
        }

        [Test]
        public void TheWrongPillsShareNoColourWithTheNote()
        {
            foreach (Medicine m in Strict.Where(m => m.Paperwork == Paperwork.OtherPills))
                Assert.That(new[] { m.First, m.Second }.Intersect(new[] { m.NoteFirst, m.NoteSecond }), Is.Empty);
        }

        [Test]
        public void OnlyWhatCanBeTestedIsSwapped()
        {
            Medicine[] tested = Enumerable.Range(0, 400).Select(i => new Medicine(new SeededRandom(i), "Norma Lee Honest", false, true, false, true)).ToArray();
            Medicine swapped = tested.First(m => m.Paperwork == Paperwork.Swapped);
            Assert.That((swapped.NotePatient, swapped.NoteFirst, swapped.Amount), Is.EqualTo(("Norma Lee Honest", swapped.First, swapped.PerDay * swapped.NoteDays)), "nothing can be seen");
            Assert.That(swapped.Threat, Is.EqualTo(Threat.Drugs));
            Assert.That(Strict.Any(m => m.Paperwork == Paperwork.Swapped), Is.False);
        }

        [TestCase(Paperwork.Fine, Verdict.Ok), TestCase(Paperwork.Missing, Verdict.Bin), TestCase(Paperwork.Expired, Verdict.Bin), TestCase(Paperwork.SomebodyElse, Verdict.Police), TestCase(Paperwork.NotADoctor, Verdict.Police)]
        public void TheNoteDecides(Paperwork paperwork, Verdict right)
        {
            foreach (ItemSpec item in new[] { Bottle, Syrup })
                foreach (Verdict verdict in new[] { Verdict.Ok, Verdict.Bin, Verdict.Police })
                    Assert.That(Judge(item, Strict.First(m => m.Paperwork == paperwork), Caring, verdict).Mistakes.Count, Is.EqualTo(verdict == right ? 0 : 1));
        }

        [Test]
        public void WhereNobodyCaresALiquidIsALiquid()
        {
            Assert.That(Judge(Syrup, Strict.First(m => m.Paperwork == Paperwork.Fine), Careless, Verdict.Bin).Mistakes, Is.Empty);
            Assert.That(Judge(Bottle, Strict.First(m => m.Paperwork == Paperwork.NotADoctor), Careless, Verdict.Ok).Mistakes, Is.Empty);
        }

        [Test]
        public void ARuleWithoutATitleIsNotOnTheTv() => Assert.That(Caring.Briefing.Select(n => n.Title), Is.EqualTo(new[] { "Medicine", "Drinks" }));

        [Test]
        public void WhatIsHiddenCountsMoreThanWhatHidesIt()
        {
            var protocol = new Protocol(new[] { new Rule(Threat.Weapon, Verdict.Police, "Weapons", "...") }, false);
            var inspection = new Inspection(new[] { Bottle, Bottle }, protocol);
            inspection.Hide(inspection.Items[0], Threat.Weapon);
            inspection.Hide(inspection.Items[1], Threat.Cash);
            InspectionResult result = inspection.Finish();
            Assert.That(result.Grade, Is.EqualTo(Grade.F));
            Assert.That(result.Mistakes.Count, Is.EqualTo(1));
        }

        [Test]
        public void HonestPeopleHaveTheirPapersInOrder() =>
            Assert.That(Enumerable.Range(0, 200).All(i => new Medicine(new SeededRandom(i), "Norma Lee Honest", i % 4 == 0, true, true).Threat == Threat.None));

        [Test]
        public void AHatIsWornOnTheHead()
        {
            var packed = new[] { Bottle, new ItemSpec("Hat", 2, .9f, 2, isHat: true) }.ToList();
            var pockets = Pockets.Fill(packed, 3, new SeededRandom(1));
            Assert.That(pockets[0].place, Is.EqualTo(BodyPlace.Hat));
            Assert.That(pockets[0].item.Id, Is.EqualTo("Hat"));
        }

        [Test]
        public void EverythingHiddenIsTalkedAbout()
        {
            foreach (Threat threat in new[] { Threat.None, Threat.Weapon, Threat.Drugs, Threat.Cash, Threat.Animal }) Assert.That(Lines.Hiding(threat), Is.Not.Empty);
            Assert.That(Lines.Hiding(null), Is.Not.Empty);
            foreach (Threat threat in new[] { Threat.Undocumented, Threat.Forged, Threat.Cash, Threat.Animal })
                Assert.That(Enumerable.Range(1, 3).Select(s => Lines.Announcement(threat, s)).Distinct().Count(), Is.EqualTo(3));
        }
    }
}
