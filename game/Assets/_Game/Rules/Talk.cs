namespace Wayc.Rules
{
    /// <summary>How much reason there is to say something.</summary>
    public enum Weight { SmallTalk, Reaction, Important }

    /// <summary>
    /// Somebody who finishes their sentences. What they would have said meanwhile is either dropped, or said afterwards if
    /// it matters and is not too old by then. Only the furious interrupt themselves.
    /// </summary>
    public sealed class Talk
    {
        private const float Breath = .25f;
        private readonly float patience;
        private string next;
        private float until, nextBefore;

        /// <param name="patience">For how many seconds something that matters is still worth saying.</param>
        public Talk(float patience = 5) => this.patience = patience;

        public bool IsBusy(float now) => now < until;

        /// <summary>How often people open their mouths. Most things are met with silence, and what you do with somebody's things
        /// is commented on more often than the weather.</summary>
        /// <param name="talkative">0 to 1.</param>
        public static float Chance(Weight weight, float talkative) =>
            weight switch { Weight.Important => 1, Weight.Reaction => .35f + .6f * talkative, _ => .7f * talkative };

        /// <summary>Seconds of silence before somebody who waits says something by themselves.</summary>
        public static float Silence(float talkative) => 45 - 30 * talkative;

        /// <returns>Whether to say it right away.</returns>
        public bool Wants(string line, float now, Weight weight, bool furious)
        {
            if (furious || !IsBusy(now)) { next = null; return true; }
            if (weight == Weight.Important) (next, nextBefore) = (line, now + patience);
            return false;
        }

        /// <summary>It takes this long, and a breath.</summary>
        public void Began(float now, float seconds) => until = now + seconds + Breath;

        /// <summary>What has been waiting, when it is time for it. Null otherwise.</summary>
        public string Due(float now)
        {
            if (next == null || IsBusy(now)) return null;
            string line = now <= nextBefore ? next : null;
            next = null;
            return line;
        }
    }
}
