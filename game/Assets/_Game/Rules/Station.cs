namespace Wayc.Rules
{
    /// <summary>
    /// A place where things on the belt stop by themselves on the way past. Not when the player has already stopped
    /// them there: then they have had their look.
    /// </summary>
    public sealed class Station
    {
        private readonly float at, reach;
        private bool done;

        /// <param name="reach">How far from the middle still counts as being there.</param>
        public Station(float at, float reach) { this.at = at; this.reach = reach; }

        /// <param name="stopped">The player is not running the belt, and it stands still.</param>
        /// <returns>Whether it should stop now.</returns>
        public bool Passes(float before, float now, bool stopped)
        {
            // Backed out again, so it is worth another look.
            if (now < at - reach) done = false;
            else if (stopped && now <= at + reach) done = true;
            if (done || before >= at || now < at) return false;
            done = true;
            return true;
        }
    }
}
