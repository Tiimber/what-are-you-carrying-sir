using System;
using System.Linq;
using NUnit.Framework;

namespace Wayc.Rules.Tests
{
    public class AnticsTests
    {
        [Test]
        public void PatienceRunsOutStepByStep()
        {
            var antics = new Antics();
            Antic[] all = Enumerable.Range(0, 12).Select(_ => antics.Use()).ToArray();
            CollectionAssert.AreEqual(new[] { Antic.Again, Antic.Encore, Antic.Noticed }, all.Where(a => a != Antic.None));
            Assert.AreEqual(Antic.Encore, all[Antics.EncoreAt - 1]);
        }

        [Test]
        public void BackAndForthIsShakingButOnlyOnce()
        {
            var antics = new Antics();
            int shaken = 0;
            for (int i = 0; i < 40; i++) { antics.Wait(.1f); if (antics.Turn(i % 2 == 0 ? .05f : -.05f, 0) == Antic.Shaken) shaken++; }
            Assert.AreEqual(1, shaken);
        }

        [Test]
        public void TurningItAroundCalmlyIsNot()
        {
            var antics = new Antics();
            for (int i = 0; i < 60; i++) { antics.Wait(.1f); Assert.AreEqual(Antic.None, antics.Turn(i / 15 % 2 == 0 ? .05f : -.05f, .01f)); }
        }

        [Test]
        public void StaringIsNoticedOnceAndNotWhileSomethingIsBeingDone()
        {
            var antics = new Antics();
            for (int i = 0; i < 30; i++) { Assert.AreEqual(Antic.None, antics.Wait(1)); if (i % 5 == 0) antics.Turn(.05f, 0); }
            Assert.AreEqual(1, Enumerable.Range(0, 60).Count(_ => antics.Wait(1) == Antic.Stared));
        }

        [Test]
        public void EveryGruntCanBeRecorded()
        {
            Grunt[] all = (Grunt[])Enum.GetValues(typeof(Grunt));
            Assert.AreEqual(all.Length, all.Select(Manners.HowTo).Distinct().Count());
            Assert.AreEqual("grunt-mhm", SpokenLine.IdOf(Grunt.Mhm));
            Assert.IsTrue(Manners.IsVoiced(Grunt.Mhm));
            Assert.IsFalse(Manners.IsVoiced(Grunt.Chew));
        }
    }
}
