using System;
using System.Collections.Generic;
using System.Linq;

namespace Wayc.Rules
{
    /// <summary>What the boss made of a day at work.</summary>
    public enum DayResult { Passed, Repeat, Promoted, Fired }

    /// <summary>
    /// A job that goes from airport to airport. Every rank has a number of days. A day that went well enough leads to
    /// the next, the last one leads to a promotion, and too many bad ones lead to the exit. The last rank never ends.
    /// </summary>
    public sealed class Career
    {
        public const int MaxWarnings = 3;

        private readonly int[] days;

        public int Rank { get; private set; }
        /// <summary>From 0, within the rank.</summary>
        public int Day { get; private set; }
        public int Warnings { get; private set; }
        /// <summary>Days worked in total, good and bad.</summary>
        public int Worked { get; private set; }
        public int Points { get; private set; }

        /// <param name="daysPerRank">How many days there are at each rank.</param>
        public Career(IEnumerable<int> daysPerRank)
        {
            days = daysPerRank.ToArray();
            if (days.Length == 0 || days.Any(d => d < 1)) throw new ArgumentException("Every rank needs at least one day.");
        }

        /// <summary>How much went wrong. Some things are worse than others.</summary>
        public static int Trouble(ShiftLog log) =>
            log.Count(MistakeKind.LetThrough) + log.CountLetThrough(Threat.Weapon) * 2 + log.Count(MistakeKind.FalseArrest) * 2 +
            log.Count(MistakeKind.NotReported) + log.Count(MistakeKind.WrongConfiscation) + log.Count(MistakeKind.SkippedTray);

        /// <summary>One mistake per passenger is what the airport can live with.</summary>
        public static int Tolerated(ShiftLog log) => log.Passengers;

        public DayResult Finish(ShiftLog log)
        {
            Worked++;
            Points += log.Points;
            int trouble = Trouble(log);
            if (trouble > Tolerated(log))
            {
                if (++Warnings < MaxWarnings) return DayResult.Repeat;
                Restart();
                return DayResult.Fired;
            }
            // A perfect day makes them forget something.
            if (trouble == 0 && Warnings > 0) Warnings--;
            if (++Day < days[Rank]) return DayResult.Passed;
            Day = 0;
            if (Rank == days.Length - 1) return DayResult.Passed;
            Rank++;
            Warnings = 0;
            return DayResult.Promoted;
        }

        public void Restart() => Rank = Day = Warnings = Worked = Points = 0;

        public string Save() => string.Join(";", Rank, Day, Warnings, Worked, Points);

        /// <summary>Anything that cannot be understood, or no longer exists, means starting over.</summary>
        public void Load(string saved)
        {
            Restart();
            int[] numbers = (saved ?? "").Split(';').Select(s => int.TryParse(s, out int n) ? n : -1).ToArray();
            if (numbers.Length != 5 || numbers.Any(n => n < 0) || numbers[0] >= days.Length || numbers[1] >= days[numbers[0]] || numbers[2] >= MaxWarnings) return;
            (Rank, Day, Warnings, Worked, Points) = (numbers[0], numbers[1], numbers[2], numbers[3], numbers[4]);
        }
    }
}
