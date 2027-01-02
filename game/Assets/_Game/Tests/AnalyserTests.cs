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

        [Test]
        public void TakesOneSampleAtATimeAndAnswersOnce()
        {
            var analyser = new Analyser();
            analyser.Begin(new Report("Cheese", "Cheese."));
            Assert.Throws<InvalidOperationException>(() => analyser.Begin(new Report("Hat", "Felt.")));
            Assert.IsNull(analyser.Think(Analyser.Seconds - 1));
            Assert.AreEqual("Cheese", analyser.Think(2).Sample);
            Assert.IsFalse(analyser.IsBusy);
            Assert.IsNull(analyser.Think(100));
        }

        [Test]
        public void NeverTellsThatSomethingIsHidden()
        {
            foreach (string id in new[] { "TeddyBear", "HollowBook", "ThermosFlask", "Lining" })
                Assert.AreEqual(Analyser.About(Item(id), id, null, false).Finding, Analyser.About(Item(id, Threat.None, Threat.Drugs), id, null, false).Finding);
        }

        [Test]
        public void KnowsFlourFromTheOther()
        {
            Assert.IsTrue(Analyser.About(Item("TeddyBear", Threat.None, Threat.Drugs), "Bear", Analyser.Powder, true).Forbidden);
            Assert.IsFalse(Analyser.About(Item("TeddyBear", Threat.None, Threat.None), "Bear", Analyser.Flour, true).Forbidden);
            Assert.IsTrue(Analyser.About(Item("HollowBook", Threat.Drugs), "Book", null, true).Forbidden);
            Assert.IsFalse(Analyser.About(Item("HollowBook", Threat.Drugs, Threat.None), "Book", null, true).Forbidden);
        }

        [Test]
        public void HasSomethingToSayAboutAnything() => Assert.IsNotEmpty(Analyser.About(Item("Anything"), "Anything", null, false).Finding);
    }
}
