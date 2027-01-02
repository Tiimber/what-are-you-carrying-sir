using System;
using System.Collections.Generic;
using System.Linq;

namespace Wayc.Rules
{
    /// <summary>What the boss made of a day at work.</summary>
    public enum DayResult { Repeat, Moved, Promoted, Finished, Demoted }

    /// <summary>
    /// A job that goes from airport to airport, one long shift at each. Every stop belongs to a rank. A shift that went
    /// well enough leads to the next airport. Too many bad ones lead back to where the rank began. After the last stop
    /// it all goes round again, without an end.
    /// </summary>
    public sealed class Career
    {
        public const int MaxWarnings = 3;

        private readonly int[] ranks;

        public int Stop { get; private set; }
        public int Warnings { get; private set; }
        /// <summary>Days worked in total, good and bad.</summary>
        public int Worked { get; private set; }
        /// <summary>The last stop that has been reached, also when it was lost again.</summary>
        public int Farthest { get; private set; }
        /// <summary>How many times the whole journey has been made.</summary>
        public int Laps { get; private set; }
        public int Rank => Laps > 0 ? ranks[ranks.Length - 1] : ranks[Stop];

        /// <param name="ranks">The rank that each stop belongs to. Ranks only go up.</param>
        public Career(IEnumerable<int> ranks)
        {
            this.ranks = ranks.ToArray();
            if (this.ranks.Length == 0) throw new ArgumentException("There has to be somewhere to work.");
            for (int i = 1; i < this.ranks.Length; i++) if (this.ranks[i] < this.ranks[i - 1]) throw new ArgumentException("Nobody is sent to a stop below their rank.");
        }

        /// <summary>One mistake for every second passenger is what the airport can live with. Most passengers have nothing to hide.</summary>
        public static int Tolerated(ShiftLog log) => (log.Passengers + 1) / 2;

        public bool IsOpen(int stop) => stop <= Farthest;

        public DayResult Finish(ShiftLog log)
        {
            Worked++;
            if (log.Trouble > Tolerated(log))
            {
                if (++Warnings < MaxWarnings) return DayResult.Repeat;
                Stop = Array.IndexOf(ranks, Rank);
                Warnings = 0;
                return DayResult.Demoted;
            }
            int rank = Rank;
            Warnings = 0;
            if (++Stop == ranks.Length)
            {
                Stop = 0;
                return ++Laps == 1 ? DayResult.Finished : DayResult.Moved;
            }
            Farthest = Math.Max(Farthest, Stop);
            return Rank > rank ? DayResult.Promoted : DayResult.Moved;
        }

        public void Restart() => Stop = Warnings = Worked = Farthest = Laps = 0;

        /// <summary>The last number is how many stops there are, so that the journey can be changed without anybody losing their job.</summary>
        public string Save() => string.Join(";", Stop, Warnings, Worked, Farthest, Laps, ranks.Length);

        /// <summary>How long the journey was before that was saved.</summary>
        private const int StopsAtFirst = 50;

        /// <summary>Anything that cannot be understood means starting over. When the journey has another length now, you are as far along it as you were.</summary>
        public void Load(string saved)
        {
            Restart();
            int[] n = (saved ?? "").Split(';').Select(s => int.TryParse(s, out int number) ? number : -1).ToArray();
            // From when a stop had several days, and there were points.
            if (n.Length == 7) n = new[] { n[0], n[2], n[3], n[5], n[6] };
            if (n.Length == 5) n = n.Append(StopsAtFirst).ToArray();
            if (n.Length != 6 || n.Any(v => v < 0) || n[5] == 0 || n[0] >= n[5] || n[1] >= MaxWarnings || n[3] >= n[5]) return;
            int Now(int stop) => (int)((long)stop * ranks.Length / n[5]);
            (Stop, Warnings, Worked, Farthest, Laps) = (Now(n[0]), n[1], n[2], Now(n[3]), n[4]);
        }
    }
}
