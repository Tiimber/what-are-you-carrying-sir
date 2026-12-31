using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Wayc.Rules;

namespace Wayc.Tests
{
    public sealed class GuideTests
    {
        private static readonly ItemSpec Laptop = new ItemSpec(Lessons.Computer, 3, .2f, 2, requiresTray: true),
            Water = new ItemSpec(Lessons.Drink, .7f, .7f, 2, Threat.Liquid), Shirt = new ItemSpec("Shirt", 2, .3f, 2),
            Pistol = new ItemSpec(Lessons.Smuggled, 2, .3f, 1, Threat.Weapon);

        private static Guide Tutorial() => new Guide(Lessons.Tutorial, Array.Empty<string>());

        private static void ReadAll(Guide guide) { while (guide.Current?.Until == Signal.Acknowledged) guide.Acknowledge(); }

        [Test]
        public void AStepStaysUntilItIsDone()
        {
            Guide guide = Tutorial();
            guide.Tell(Signal.Arrived, 0);
            ReadAll(guide);
            Assert.That(guide.Current.Until, Is.EqualTo(Signal.Scanned));
            guide.Acknowledge();
            Assert.That(guide.Current.Until, Is.EqualTo(Signal.Scanned));
            guide.Tell(Signal.Scanned, 0);
            Assert.That(guide.Current.Spot, Is.EqualTo(Spot.Monitor));
        }

        [Test]
        public void TheWholeTutorialCanBeFollowed()
        {
            Guide guide = Tutorial();
            var steps = new (Signal signal, int passenger, ItemSpec item)[]
            {
                (Signal.Arrived, 0, null), (Signal.Scanned, 0, null), (Signal.Filtered, 0, null), (Signal.Zoomed, 0, null), (Signal.AtDesk, 0, null), (Signal.Opened, 0, null),
                (Signal.Picked, 0, Shirt), (Signal.LookedAt, 0, Shirt), (Signal.Approved, 0, Shirt), (Signal.Left, 0, null),
                (Signal.Arrived, 1, null), (Signal.Scanned, 1, null), (Signal.Opened, 1, null), (Signal.Picked, 1, Laptop), (Signal.SentToTray, 1, Laptop),
                (Signal.Picked, 1, Water), (Signal.Binned, 1, Water), (Signal.TrayAtDesk, 1, null), (Signal.Approved, 1, Laptop), (Signal.Left, 1, null),
                (Signal.Arrived, 2, null), (Signal.Scanned, 2, null), (Signal.Opened, 2, null), (Signal.Picked, 2, Pistol), (Signal.Police, 2, Pistol), (Signal.Left, 2, null)
            };
            foreach ((Signal signal, int passenger, ItemSpec item) in steps)
            {
                ReadAll(guide);
                if (signal != Signal.Arrived && !(signal == Signal.Left && passenger == 2))
                    Assert.That(guide.Current?.Until, Is.EqualTo(signal), $"passenger {passenger}, waiting for {signal}");
                guide.Tell(signal, passenger, item);
            }
            Assert.That(guide.Current, Is.Null);
        }

        [Test]
        public void ThingsCanBeDoneInAnotherOrder()
        {
            Guide guide = Tutorial();
            guide.Tell(Signal.Opened, 1);
            guide.Tell(Signal.Picked, 1, Water);
            guide.Tell(Signal.Binned, 1, Water);
            Assert.That(guide.Current.Item, Is.EqualTo(Lessons.Computer));
            guide.Tell(Signal.Picked, 1, Laptop);
            guide.Tell(Signal.SentToTray, 1, Laptop);
            Assert.That(guide.Current.Until, Is.EqualTo(Signal.TrayAtDesk));
        }

        [Test]
        public void WhoeverRunsAheadIsNotHeldBack()
        {
            Guide guide = Tutorial();
            guide.Tell(Signal.Arrived, 0);
            guide.Tell(Signal.Scanned, 0);
            guide.Tell(Signal.AtDesk, 0);
            Assert.That(guide.Current.Until, Is.EqualTo(Signal.Opened));
        }

        [Test]
        public void ARepeatedPassengerIsExplainedAgain()
        {
            Guide guide = Tutorial();
            guide.Tell(Signal.Arrived, 0);
            string first = guide.Current.Text;
            guide.Tell(Signal.Left, 0);
            guide.Repeat(0);
            guide.Tell(Signal.Arrived, 0);
            Assert.That(guide.Current.Text, Is.EqualTo(first));
        }

        [Test]
        public void NewThingsAreExplainedOnceAndWaitForTheirTurn()
        {
            var learned = new List<string>();
            var guide = new Guide(Lessons.Introductions, new[] { "liquid" });
            guide.Learned += learned.Add;
            guide.Tell(Signal.Picked, 4, Water);
            Assert.That(guide.Current, Is.Null, "already known");
            guide.Tell(Signal.Picked, 4, Laptop);
            string laptop = guide.Current.Text;
            guide.Tell(Signal.Picked, 4, Pistol);
            Assert.That(guide.Current.Text, Is.EqualTo(laptop));
            guide.Acknowledge();
            Assert.That(guide.Current.Text, Does.Contain("turn it on"));
            guide.Acknowledge();
            Assert.That(guide.Current.Spot, Is.EqualTo(Spot.Police));
            guide.Acknowledge();
            guide.Tell(Signal.Picked, 5, Laptop);
            Assert.That(guide.Current, Is.Null);
            Assert.That(learned, Is.EquivalentTo(new[] { "laptop", "screens", "weapon" }));
        }

        [Test]
        public void EveryPromptIsShortEnoughToRead() =>
            Assert.That(Lessons.Tutorial.Concat(Lessons.Introductions).SelectMany(l => l.Prompts).Select(p => p.Text.Length), Is.All.LessThan(150));

        [Test]
        public void AdviceThatTheMissionDisagreesWithIsLeftOut()
        {
            bool Mentions(Verdict replicas) => Guide.Agreeing(Lessons.Introductions, new Protocol(new[] { new Rule(Threat.Replica, replicas, "Toys", "") }, true)).Any(l => l.Topic == "replica");
            Assert.IsTrue(Mentions(Verdict.Bin));
            Assert.IsFalse(Mentions(Verdict.Ok));
        }
    }
}
