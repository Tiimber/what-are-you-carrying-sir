using System;

namespace Wayc.Rules
{
    /// <summary>
    /// Everybody who stands behind whoever is being checked. It grows while you work and gets shorter with everybody who leaves,
    /// so what you spend on one bag is paid for by all the others. When there is no more room, somebody misses their flight.
    /// </summary>
    public sealed class WaitingLine
    {
        public const int Most = 8;
        private const int AtFirst = 3;
        private readonly float pace;
        private float since;

        public int Length { get; private set; } = AtFirst;
        /// <summary>From 0, when nobody waits, to 1.</summary>
        public float Pressure => (float)Length / Most;
        /// <summary>How much of it can be seen in people's faces. An ordinary queue is what everybody expects.</summary>
        public float Irritation => Math.Max(0, Pressure - (float)AtFirst / Most) / (1 - (float)AtFirst / Most);

        /// <param name="pace">Seconds of work between two people who join.</param>
        public WaitingLine(float pace) => this.pace = pace > 0 ? pace : throw new ArgumentOutOfRangeException(nameof(pace));

        /// <summary>To begin with they come about as fast as a beginner works. They come closer together at every airport, until they come as they do everywhere.</summary>
        public static float Pace(int stop) => 66 - 3.2f * Math.Min(Math.Max(stop, 0), 10);

        /// <summary>Time that is spent on somebody's bag.</summary>
        /// <returns>How many missed their flight meanwhile.</returns>
        public int Wait(float seconds)
        {
            int missed = 0;
            for (since += seconds; since >= pace; since -= pace)
                if (Length < Most) Length++;
                else missed++;
            return missed;
        }

        /// <summary>The next one, please.</summary>
        public void Next() => Length = Math.Max(0, Length - 1);
    }
}
