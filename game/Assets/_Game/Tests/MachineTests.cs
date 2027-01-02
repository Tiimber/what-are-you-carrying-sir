using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace Wayc.Rules.Tests
{
    public class MachineTests
    {
        private static readonly ItemSpec Pen = new ItemSpec("Pen", 1.4f, .1f, .1f), Knife = new ItemSpec("Knife", 1.5f, .2f, .3f, Threat.Weapon),
            Laptop = new ItemSpec("Laptop", 1.5f, .2f, 1.5f, requiresTray: true), Towel = new ItemSpec("Towel", 3, .6f, 2);

        [Test]
        public void EveryMachineCanDoWhatTheOnesBeforeItCould()
        {
            Assert.IsFalse(Machine.Can(1, MachineFeature.Print));
            Assert.IsTrue(Machine.Can(2, MachineFeature.Print));
            Assert.IsFalse(Machine.Can(7, MachineFeature.BodyScanner));
            foreach (MachineFeature feature in System.Enum.GetValues(typeof(MachineFeature))) Assert.IsTrue(Machine.Can(Machine.Levels, feature));
        }

        [Test]
        public void TheAnalyserTheWaitingAndTheOtherRoomComeOneAtATime()
        {
            int analyser = (int)MachineFeature.Analyser;
            Assert.IsFalse(Machine.LetsAside(analyser));
            Assert.IsTrue(Machine.LetsAside(analyser + 1));
            Assert.IsFalse(Machine.HasOtherRoom(analyser + 1));
            Assert.IsTrue(Machine.HasOtherRoom(analyser + 2));
        }

        [Test]
        public void OnlyTheLastMachineInstallsUpdates()
        {
            Assert.IsFalse(Enumerable.Range(0, 20).Any(p => Machine.UpdatesDuring(10, p)));
            Assert.AreEqual(2, Enumerable.Range(0, 20).First(p => Machine.UpdatesDuring(Machine.Levels, p)));
        }

        [Test]
        public void TheAssistantIsWrongOneTimeInFiveAndNeverInDoubt()
        {
            var random = new SeededRandom(4);
            var names = new[] { "Banana", "Pistol", "Shirt" };
            var looks = Enumerable.Range(0, 4000).Select(_ => Assistant.Look("Banana", names, random)).ToList();
            Assert.That(looks.Count(l => l.name != "Banana") / 4000f, Is.EqualTo(.2f).Within(.03f));
            Assert.IsTrue(looks.All(l => l.certainty >= 97));
        }

        [Test]
        public void WhatIsInAPocketIsNotInTheBag()
        {
            for (int seed = 0; seed < 50; seed++)
            {
                var packed = new List<ItemSpec> { Pen, Knife, Laptop, Towel };
                var pockets = Pockets.Fill(packed, 3, new SeededRandom(seed));
                Assert.AreEqual(4, packed.Count + pockets.Count);
                CollectionAssert.IsSubsetOf(new[] { Laptop, Towel }, packed);
                Assert.AreEqual(pockets.Count, pockets.Select(p => p.place).Distinct().Count());
            }
        }
    }
}
