using NUnit.Framework;

namespace Wayc.Rules.Tests
{
    public class WaitingLineTests
    {
        [Test]
        public void GrowsWhileYouWorkAndShrinksWithEverybodyWhoLeaves()
        {
            var line = new WaitingLine(10);
            int first = line.Length;
            Assert.AreEqual(0, line.Wait(9));
            Assert.AreEqual(first, line.Length);
            line.Wait(1);
            Assert.AreEqual(first + 1, line.Length);
            line.Next();
            Assert.AreEqual(first, line.Length);
        }

        [Test]
        public void SomebodyMissesTheirFlightOnlyWhenItIsFull()
        {
            var line = new WaitingLine(10);
            Assert.AreEqual(0, line.Wait(10 * (WaitingLine.Most - line.Length)));
            Assert.AreEqual(1, line.Pressure);
            Assert.AreEqual(2, line.Wait(20));
            Assert.AreEqual(WaitingLine.Most, line.Length);
        }

        [Test]
        public void AnOrdinaryQueueIrritatesNobody()
        {
            var line = new WaitingLine(10);
            Assert.AreEqual(0, line.Irritation);
            for (int i = 0; i < 20; i++) line.Next();
            Assert.AreEqual((0, 0f), (line.Length, line.Irritation));
            line.Wait(1000);
            Assert.AreEqual(1, line.Irritation);
        }

        [Test]
        public void AFullQueueAndAnOpenBagCostPatience()
        {
            float After(float irritation, bool open) { var mood = new Mood(0); mood.Wait(30, irritation, open); return mood.Value; }
            Assert.Greater(After(0, false), After(1, false));
            Assert.Greater(After(1, false), After(1, true));
        }
    }
}
