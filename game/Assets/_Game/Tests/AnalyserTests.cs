using System;
using NUnit.Framework;

namespace Wayc.Rules.Tests
{
    public class AnalyserTests
    {
        private static InspectedItem Item(string id, Threat threat = Threat.None, Threat? hidden = null)
        {
            var inspection = new Inspection(new[] { new ItemSpec(id, 1, 1, 1, threat) }, new Protocol(new Rule[0], false));
            if (hidden.HasValue) inspection.Hide(inspection.Items[0], hidden.Value);
            return inspection.Items[0];
        }

        /// <summary>A bottle with these papers, where there is something to test it with.</summary>
        private static InspectedItem Bottle(Paperwork paperwork)
        {
            var inspection = new Inspection(new[] { new ItemSpec("PillBottle", 1, 1, 1) }, new Protocol(new[] { new Rule(Threat.Undocumented, Verdict.Bin, "", "") }, false));
            for (int seed = 1; seed < 5000; seed++)
            {
                var bottle = new Medicine(new SeededRandom(seed), "Somebody", false, true, false, true);
                if (bottle.Paperwork != paperwork) continue;
                inspection.Prescribe(inspection.Items[0], bottle);
                return inspection.Items[0];
            }
            throw new InvalidOperationException("No such bottle.");
        }

        [Test]
        public void TakesOneSampleAtATimeAndAnswersOnce()
        {
            var analyser = new Analyser();
            analyser.Begin(new Report("Cheese", "Cheese."));
            Assert.Throws<InvalidOperationException>(() => analyser.Begin(new Report("Hat", "Felt.")));
            Assert.IsNull(analyser.Think(Analyser.Thorough - 1));
            Assert.AreEqual("Cheese", analyser.Think(2).Sample);
            Assert.IsFalse(analyser.IsBusy);
            Assert.IsNull(analyser.Think(100));
        }

        [Test]
        public void NeverTellsThatSomethingIsHidden()
        {
            foreach (string id in new[] { "TeddyBear", "HollowBook", "ThermosFlask", "Lining" })
                foreach (Question question in Enum.GetValues(typeof(Question)))
                {
                    Report empty = Analyser.Ask(question, Item(id), id), full = Analyser.Ask(question, Item(id, Threat.None, Threat.Drugs), id);
                    Assert.AreEqual(empty.Finding, full.Finding);
                    Assert.AreEqual(empty.Answer, full.Answer);
                    Assert.IsFalse(full.Unclear);
                }
        }

        [Test]
        public void OnlyTheThoroughTestKnowsEverySubstance()
        {
            foreach (Substance substance in Substance.All)
            {
                Report Ask(Question question) => Analyser.Ask(question, Item("TeddyBear"), "Bear", substance);
                Assert.AreEqual(substance.IsForbidden, Ask(Question.Everything).Forbidden, substance.Id);
                Assert.AreEqual(substance.IsDrug, Ask(Question.Drug).Forbidden, substance.Id);
                Assert.AreEqual(substance.IsExplosive, Ask(Question.Explosive).Forbidden, substance.Id);
                Assert.Less(Ask(Question.Drug).Seconds, Ask(Question.Everything).Seconds);
                // A no is never an all clear.
                foreach (Question quick in new[] { Question.Drug, Question.Explosive, Question.Label }) Assert.AreNotEqual(Answer.Fine, Ask(quick).Answer);
            }
        }

        [Test]
        public void ASwappedPillIsNotWhatTheLabelSays()
        {
            Assert.IsTrue(Analyser.Ask(Question.Label, Bottle(Paperwork.Swapped), "Pills").Forbidden);
            Assert.AreEqual(Answer.Fine, Analyser.Ask(Question.Label, Bottle(Paperwork.Fine), "Pills").Answer);
        }

        [Test]
        public void ThereIsOneQuickQuestionForEachThing()
        {
            var analyser = new Analyser();
            InspectedItem bear = Item("TeddyBear");
            analyser.Asked(Question.Drug, bear, Substance.Sugar);
            foreach (Question quick in new[] { Question.Drug, Question.Explosive, Question.Label }) Assert.IsFalse(analyser.CanAsk(quick, bear, Substance.Sugar));
            Assert.IsTrue(analyser.CanAsk(Question.Everything, bear, Substance.Sugar));
            Assert.IsTrue(analyser.CanAsk(Question.Drug, Item("TeddyBear"), Substance.Sugar));
            // What is found in it is something else than the bear.
            analyser.Asked(Question.Label, bear, null);
            Assert.IsFalse(analyser.CanAsk(Question.Drug, bear, null));
        }

        [Test]
        public void OnlyPowdersAndPillsCanBeUnclear()
        {
            Assert.IsFalse(Analyser.Ask(Question.Drug, Item("Socks"), "Socks").Unclear);
            Assert.IsTrue(Analyser.Ask(Question.Drug, Item("TeddyBear"), "Bear", Substance.Sparklers).Unclear);
            Assert.IsFalse(Analyser.Ask(Question.Explosive, Item("TeddyBear"), "Bear", Substance.Sparklers).Unclear);
            Assert.IsFalse(Analyser.Ask(Question.Everything, Item("TeddyBear"), "Bear", Substance.Sugar).Unclear);
            Assert.IsTrue(Analyser.Ask(Question.Explosive, Bottle(Paperwork.Swapped), "Pills").Unclear);
        }

        [Test]
        public void HasSomethingToSayAboutAnything()
        {
            foreach (Question question in Enum.GetValues(typeof(Question))) Assert.IsNotEmpty(Analyser.Ask(question, Item("Anything"), "Anything").Finding);
        }
    }
}
