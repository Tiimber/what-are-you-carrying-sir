using System;
using NUnit.Framework;

namespace Wayc.Rules.Tests
{
    public class RegularTests
    {
        private static readonly Protocol Rules = new Protocol(new[] { new Rule(Threat.Liquid, Verdict.Bin, "Drinks", ""), new Rule(Threat.Weapon, Verdict.Police, "Weapons", "") }, false);

        private static Regular After(Threat threat, Verdict? verdict)
        {
            var inspection = new Inspection(new[] { new ItemSpec("Thing", 1, 1, 1, threat) }, Rules);
            if (verdict.HasValue) inspection.Judge(inspection.Items[0], verdict.Value);
            return Regular.Of(7, inspection, inspection.Finish(), "Malmo", spec => "Their " + spec.Id);
        }

        [TestCase(Threat.None, null, Past.Fine), TestCase(Threat.Liquid, null, Past.LetThrough), TestCase(Threat.Liquid, Verdict.Bin, Past.Binned), TestCase(Threat.None, Verdict.Police, Past.Arrested), TestCase(Threat.Weapon, Verdict.Police, Past.Jailed)]
        public void RemembersHowItWent(Threat threat, Verdict? verdict, Past past) => Assert.AreEqual(past, After(threat, verdict).Past);

        [Test]
        public void RemembersWhatTheyLost() => Assert.That(After(Threat.Liquid, Verdict.Bin).Stamp, Does.Contain("Their Thing"));

        [Test]
        public void WhatCannotBeReadIsForgotten() => Assert.AreEqual(1, Regular.Load("nonsense;1,99,Malmo,;5,1,Malmo,Water;;x,1,a,b").Count);

        [Test]
        public void EverybodyHasSomethingToSay()
        {
            foreach (Past past in Enum.GetValues(typeof(Past))) Assert.IsNotEmpty(Lines.MetBefore(past));
        }
    }
}
