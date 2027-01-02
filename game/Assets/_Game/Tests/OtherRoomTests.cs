using NUnit.Framework;

namespace Wayc.Rules.Tests
{
    public class OtherRoomTests
    {
        private static Inspection Bag(params Threat[] threats)
        {
            var specs = new ItemSpec[threats.Length];
            for (int i = 0; i < specs.Length; i++) specs[i] = new ItemSpec("Item" + i, 1, 1, 1, threats[i]);
            return new Inspection(specs, new Protocol(new[] { new Rule(Threat.Weapon, Verdict.Police, "", ""), new Rule(Threat.Drugs, Verdict.Police, "", ""), new Rule(Threat.Replica, Verdict.Bin, "", "") }, false));
        }

        [Test]
        public void TheyOnlyKeepThoseThePoliceWants()
        {
            Assert.IsTrue(OtherRoom.Wants(Bag(Threat.None, Threat.Weapon)));
            Assert.IsFalse(OtherRoom.Wants(Bag(Threat.None, Threat.Replica)));
        }

        [Test]
        public void WhatIsHiddenIsFoundThere()
        {
            Inspection bag = Bag(Threat.None);
            bag.Hide(bag.Items[0], Threat.Drugs);
            Assert.IsTrue(OtherRoom.Wants(bag));
            bag.HandOver();
            Assert.IsTrue(bag.PoliceCalled);
            Assert.IsEmpty(bag.Finish().Mistakes);
        }

        [Test]
        public void BeingWrongCostsMoreTimeEveryTimeUpToALimit()
        {
            var room = new OtherRoom();
            Assert.AreEqual(Temper.ToldOff, room.Apologise(0));
            float first = room.Hold;
            Assert.AreEqual(Temper.Storming, room.Apologise(1));
            Assert.Greater(room.Hold, first);
            for (int i = 0; i < 20; i++) room.Apologise(1);
            Assert.AreEqual(OtherRoom.LongestHold, room.Hold);
        }

        [Test]
        public void TheyAreDoneOnce()
        {
            var room = new OtherRoom();
            Assert.IsFalse(room.Search(100));
            room.Enter();
            Assert.IsFalse(room.Search(OtherRoom.Seconds - 1));
            Assert.IsTrue(room.Search(2));
            Assert.IsFalse(room.Search(100));
        }
    }
}
