using System;
using System.Collections.Generic;
using System.Linq;

namespace Wayc.Rules
{
    /// <summary>What the boss made of a day at work.</summary>
    public enum DayResult { Passed, Repeat, Moved, Promoted, Finished, Demoted }

    /// <summary>
    /// A job that goes from airport to airport. Every stop has a number of days and belongs to a rank. A day that went
    /// well enough leads to the next, and the last one at a stop to another airport. Too many bad ones lead back to
    /// where the rank began. After the last stop it all goes round again, without an end.
    /// </summary>
    public sealed class Career
    {
        public const int MaxWarnings = 3;

        private readonly int[] days, ranks;

        public int Stop { get; private set; }
        /// <summary>From 0, at this stop.</summary>
        public int Day { get; private set; }
        public int Warnings { get; private set; }
        /// <summary>Days worked in total, good and bad.</summary>
        public int Worked { get; private set; }
        public int Points { get; private set; }
        /// <summary>The last stop that has been reached, also when it was lost again.</summary>
        public int Farthest { get; private set; }
        /// <summary>How many times the whole journey has been made.</summary>
        public int Laps { get; private set; }
        public int Rank => Laps > 0 ? ranks[ranks.Length - 1] : ranks[Stop];

        /// <param name="stops">How many days there are at each stop, and the rank it belongs to. Ranks only go up.</param>
        public Career(IEnumerable<(int days, int rank)> stops)
        {
            (int days, int rank)[] all = stops.ToArray();
            days = all.Select(s => s.days).ToArray();
            ranks = all.Select(s => s.rank).ToArray();
            if (days.Length == 0 || days.Any(d => d < 1)) throw new ArgumentException("Every stop needs at least one day.");
            for (int i = 1; i < ranks.Length; i++) if (ranks[i] < ranks[i - 1]) throw new ArgumentException("Nobody is sent to a stop below their rank.");
        }

        /// <summary>How much went wrong. Some things are worse than others.</summary>
        public static int Trouble(ShiftLog log) =>
            log.Count(MistakeKind.LetThrough) + log.CountLetThrough(Threat.Weapon) * 2 + log.Count(MistakeKind.FalseArrest) * 2 +
            log.Count(MistakeKind.NotReported) + log.Count(MistakeKind.WrongConfiscation) + log.Count(MistakeKind.SkippedTray);

        /// <summary>One mistake per passenger is what the airport can live with.</summary>
        public static int Tolerated(ShiftLog log) => log.Passengers;

        public bool IsOpen(int stop) => stop <= Farthest;

        public DayResult Finish(ShiftLog log)
        {
            Worked++;
            Points += log.Points;
            int trouble = Trouble(log);
            if (trouble > Tolerated(log))
            {
                if (++Warnings < MaxWarnings) return DayResult.Repeat;
                Stop = Array.IndexOf(ranks, Rank);
                Day = Warnings = 0;
                return DayResult.Demoted;
            }
            // A perfect day makes them forget something.
            if (trouble == 0 && Warnings > 0) Warnings--;
            if (++Day < days[Stop]) return DayResult.Passed;
            int rank = Rank;
            Day = Warnings = 0;
            if (++Stop == days.Length)
            {
                Stop = 0;
                return ++Laps == 1 ? DayResult.Finished : DayResult.Moved;
            }
            Farthest = Math.Max(Farthest, Stop);
            return Rank > rank ? DayResult.Promoted : DayResult.Moved;
        }

        public void Restart() => Stop = Day = Warnings = Worked = Points = Farthest = Laps = 0;

        public string Save() => string.Join(";", Stop, Day, Warnings, Worked, Points, Farthest, Laps);

        /// <summary>Anything that cannot be understood, or no longer exists, means starting over.</summary>
        public void Load(string saved)
        {
            Restart();
            int[] n = (saved ?? "").Split(';').Select(s => int.TryParse(s, out int number) ? number : -1).ToArray();
            if (n.Length != 7 || n.Any(v => v < 0) || n[0] >= days.Length || n[1] >= days[n[0]] || n[2] >= MaxWarnings || n[5] >= days.Length) return;
            (Stop, Day, Warnings, Worked, Points, Farthest, Laps) = (n[0], n[1], n[2], n[3], n[4], n[5], n[6]);
        }
    }
}
