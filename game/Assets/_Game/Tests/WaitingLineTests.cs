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

        [Test]
        public void BeginnersGetMoreTime()
        {
            Assert.Greater(WaitingLine.Pace(0), 60);
            for (int stop = 1; stop < 15; stop++) Assert.LessOrEqual(WaitingLine.Pace(stop), WaitingLine.Pace(stop - 1));
            Assert.Greater(WaitingLine.Pace(int.MaxValue), 30);
        }

        /// <summary>A minute for each, which is what somebody new needs when one bag of two is opened. Nobody has to miss a flight on the first day.</summary>
        [Test]
        public void TheFirstShiftDoesNotFillUp()
        {
            var line = new WaitingLine(WaitingLine.Pace(0));
            int missed = 0;
            for (int i = 0; i < 12; i++) { line.Next(); missed += line.Wait(60); }
            Assert.AreEqual(0, missed);
            Assert.Less(line.Length, WaitingLine.Most);
        }

        [Test]
        public void TheSameJokeWearsOff()
        {
            var crowd = new Crowd();
            Assert.AreEqual(Stir.Laugh, crowd.Laugh("squirt"));
            float first = crowd.Cheer;
            Assert.AreEqual(Stir.None, crowd.Laugh("squirt"), "the same moment");
            crowd.Pass(Crowd.LaughTime);
            Assert.AreEqual(0, crowd.Cheer);
            crowd.Laugh("squirt");
            Assert.Less(crowd.Cheer, first);
            crowd.Pass(Crowd.LaughTime);
            crowd.Laugh("squirt");
            crowd.Pass(Crowd.LaughTime);
            Assert.AreEqual(Stir.Bored, crowd.Laugh("squirt"));
            Assert.AreEqual(Stir.Laugh, crowd.Laugh("foam"), "another joke");
        }

        [Test]
        public void ALaughEasesTheIrritationForAWhile()
        {
            var crowd = new Crowd();
            Assert.AreEqual(1, crowd.Ease(1));
            crowd.Laugh("foam");
            Assert.Less(crowd.Ease(1), .5f);
            crowd.Pass(Crowd.LaughTime);
            Assert.AreEqual(1, crowd.Ease(1));
        }

        [Test]
        public void TheySighAtLongSearchesWhateverIsFound()
        {
            var crowd = new Crowd();
            for (int i = 1; i < Crowd.PatientFor; i++) Assert.AreEqual(Stir.None, crowd.Search());
            Assert.AreEqual(Stir.Sigh, crowd.Search());
            crowd.Next();
            Assert.AreEqual(Stir.None, crowd.Search());
        }

        [Test]
        public void NobodyLaughsWhenThePoliceHaveBeenThere()
        {
            var crowd = new Crowd();
            crowd.Arrest();
            Assert.AreEqual(Stir.None, crowd.Laugh("foam"));
            Assert.Less(crowd.Ease(1), 1);
            crowd.Pass(Crowd.HushTime);
            Assert.AreEqual(Stir.Laugh, crowd.Laugh("kiss"));
        }
    }
}
