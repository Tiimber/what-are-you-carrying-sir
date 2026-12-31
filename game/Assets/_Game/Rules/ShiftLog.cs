using System;
using System.Collections.Generic;

namespace Wayc.Rules
{
    public readonly struct Consequence
    {
        public readonly Mistake Mistake;
        /// <summary>1 the first time this kind of thing happens, then 2, then 3 for the rest of the shift.</summary>
        public readonly int Severity;
        /// <summary>The whole airport hears about what got through. Everything else is between the officer and the boss.</summary>
        public bool IsAnnounced => Mistake.Kind == MistakeKind.LetThrough;

        public Consequence(Mistake mistake, int severity) { Mistake = mistake; Severity = severity; }
    }

    /// <summary>Points and mistakes over a whole shift. Repeating a mistake makes it worse.</summary>
    public sealed class ShiftLog
    {
        public const int MaxSeverity = 3;

        private readonly Dictionary<(MistakeKind, Threat), int> counts = new Dictionary<(MistakeKind, Threat), int>();

        public int Points { get; private set; }
        public int Passengers { get; private set; }

        public event Action<Consequence> Happened;

        public void Add(InspectionResult result)
        {
            Passengers++;
            Points += result.Points;
            foreach (Mistake mistake in result.Mistakes)
            {
                var key = (mistake.Kind, mistake.Kind == MistakeKind.LetThrough ? mistake.Threat : Threat.None);
                counts.TryGetValue(key, out int count);
                counts[key] = ++count;
                Happened?.Invoke(new Consequence(mistake, Math.Min(count, MaxSeverity)));
            }
        }

        public int CountLetThrough(Threat threat) => counts.TryGetValue((MistakeKind.LetThrough, threat), out int count) ? count : 0;

        public int Count(MistakeKind kind)
        {
            int total = 0;
            foreach (var pair in counts) if (pair.Key.Item1 == kind) total += pair.Value;
            return total;
        }
    }
}
