using NUnit.Framework;

namespace Wayc.Rules.Tests
{
    public class StationTests
    {
        private static Station Machine => new Station(0, 2);

        [Test]
        public void StopsOnceInTheMiddle()
        {
            Station machine = Machine;
            Assert.IsFalse(machine.Passes(-3, -1, false));
            Assert.IsTrue(machine.Passes(-1, .1f, false));
            Assert.IsFalse(machine.Passes(.1f, .2f, false));
        }

        [Test]
        public void DoesNotStopWhatThePlayerHasAlreadyStopped()
        {
            Station machine = Machine;
            machine.Passes(-1, -1, true);
            Assert.IsFalse(machine.Passes(-1, .1f, false));
        }

        [Test]
        public void StoppingSomewhereElseDoesNotCount()
        {
            Station machine = Machine;
            machine.Passes(-3, -3, true);
            Assert.IsTrue(machine.Passes(-1, .1f, false));
        }

        [Test]
        public void StopsAgainAfterBackingOut()
        {
            Station machine = Machine;
            Assert.IsTrue(machine.Passes(-1, .1f, false));
            machine.Passes(-1.9f, -2.1f, false);
            Assert.IsTrue(machine.Passes(-1, .1f, false));
        }
    }
}
