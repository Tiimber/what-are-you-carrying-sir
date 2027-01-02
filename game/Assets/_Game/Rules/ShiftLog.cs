using System;
using System.Collections.Generic;
using System.Linq;

namespace Wayc.Rules
{
    public readonly struct Consequence
    {
        public readonly Mistake Mistake;
        /// <summary>1 the first time this kind of thing happens, then 2, then 3. After that there is nothing new to say about it.</summary>
        public readonly int Severity;

        public Consequence(Mistake mistake, int severity) { Mistake = mistake; Severity = severity; }
    }

    /// <summary>A passenger who has left, and how that went.</summary>
    public sealed class Handled
    {
        public string Who { get; }
        public InspectionResult Result { get; }

        public Handled(string who, InspectionResult result) { Who = who; Result = result; }
    }

    /// <summary>Everybody who was handled during a shift, and the mistakes. Repeating a mistake makes it worse.</summary>
    public sealed class ShiftLog
    {
        public const int MaxSeverity = 3;
        /// <summary>Nobody listens to more than this about one passenger. The rest can be read in the log.</summary>
        public const int MostAnnounced = 2;

        private readonly Dictionary<(MistakeKind, Threat), int> counts = new Dictionary<(MistakeKind, Threat), int>();
        private readonly List<Handled> handled = new List<Handled>();

        public IReadOnlyList<Handled> Handled => handled;
        public int Passengers => handled.Count;
        /// <summary>How much went wrong. Some things are worse than others.</summary>
        public int Trouble => handled.Sum(h => h.Result.Trouble) + MissedFlights;
        /// <summary>People who never got as far as to the checkpoint, because of those who did. Each is as bad as an ordinary mistake.</summary>
        public int MissedFlights { get; private set; }

        public void Miss() => MissedFlights++;

        /// <summary>Writes it down.</summary>
        /// <returns>What the whole airport should hear about: the worst first, and each kind of thing once.</returns>
        public IReadOnlyList<Consequence> Add(InspectionResult result, string who = "")
        {
            handled.Add(new Handled(who, result));
            var news = new List<Consequence>();
            foreach (var same in result.Mistakes.GroupBy(KeyOf))
            {
                counts.TryGetValue(same.Key, out int before);
                counts[same.Key] = before + same.Count();
                news.Add(new Consequence(same.First(), before + 1));
            }
            return news.OrderByDescending(n => n.Mistake.Trouble).Take(MostAnnounced).ToList();
        }

        public int Count(Grade grade) => handled.Count(h => h.Result.Grade == grade);

        public int Count(MistakeKind kind) => counts.Where(c => c.Key.Item1 == kind).Sum(c => c.Value);

        private static (MistakeKind, Threat) KeyOf(Mistake mistake) => (mistake.Kind, mistake.Kind == MistakeKind.LetThrough ? mistake.Threat : Threat.None);
    }
}
