using System;
using System.Linq;
using NUnit.Framework;

namespace Wayc.Rules.Tests
{
    public class ProfilesTests
    {
        private static Profiles Used()
        {
            var profiles = new Profiles { Chosen = 1 };
            profiles[0].Career = "4;1;9;4;0";
            profiles[1].Learn(new[] { "belt", "small liquid" });
            return profiles;
        }

        [Test]
        public void AreTheSameAfterSaving()
        {
            Profiles loaded = Profiles.Load(Used().Save());
            Assert.AreEqual(1, loaded.Chosen);
            Assert.AreEqual("4;1;9;4;0", loaded[0].Career);
            CollectionAssert.AreEquivalent(new[] { "belt", "small liquid" }, loaded[1].Topics);
            Assert.AreEqual(new[] { false, false, true }, Enumerable.Range(0, Profiles.Count).Select(i => loaded[i].IsEmpty));
        }

        [Test]
        public void ClearingOneLeavesTheOthersAlone()
        {
            Profiles profiles = Used();
            profiles[1].Clear();
            Assert.IsTrue(profiles[1].IsEmpty);
            Assert.AreEqual("4;1;9;4;0", Profiles.Load(profiles.Save())[0].Career);
        }

        [Test]
        public void ACareerThatNeverBeganIsNothingToLose()
        {
            Assert.IsTrue(new Profile { Career = "0;0;0;0;0" }.IsEmpty);
            Assert.IsTrue(new Profile { Career = "0;0;0;0;0;15" }.IsEmpty);
            Assert.IsFalse(new Profile { Career = "0;1;1;0;0;15" }.IsEmpty);
        }

        [Test]
        public void AFileFromBeforeThereWereRegularsIsFine() =>
            Assert.AreEqual("4;1;9;4;0", Profiles.Load("What are you carrying, sir? Profiles, version 1\n0\n4;1;9;4;0|belt\n|\n|\n")[0].Career);

        [Test]
        public void OnlyTheLatestAreRemembered()
        {
            Profiles profiles = Used();
            profiles[0].Meet(Enumerable.Range(0, 20).Select(i => new Regular(i, Past.Binned, "Malmo", "Water")));
            Profile loaded = Profiles.Load(profiles.Save())[0];
            Assert.AreEqual(Regular.Most, loaded.Regulars.Count);
            Regular last = loaded.Regulars.Last();
            Assert.AreEqual((19, Past.Binned, "Malmo", "Water"), (last.Seed, last.Past, last.Where, last.What));
        }

        [Test]
        public void HalfAFileIsNoFile()
        {
            string whole = Used().Save();
            for (int length = 0; length < whole.Length; length++) Assert.IsNull(Profiles.Load(whole.Substring(0, length)), "after " + length);
            Assert.IsNull(Profiles.Load(null));
            Assert.IsNull(Profiles.Load(whole.Replace("\n1\n", "\n7\n")));
        }

        [Test]
        public void ThereAreOnlyThree() => Assert.Throws<ArgumentOutOfRangeException>(() => new Profiles().Chosen = Profiles.Count);
    }
}
