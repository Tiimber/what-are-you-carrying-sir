using System;
using System.Collections.Generic;
using System.Linq;

namespace Wayc.Rules
{
    /// <summary>What is remembered about one player.</summary>
    public sealed class Profile
    {
        private readonly HashSet<string> topics = new HashSet<string>();

        /// <summary>See <see cref="Career.Save"/>.</summary>
        public string Career { get; set; } = "";
        /// <summary>What has been explained, so that it is only said once.</summary>
        public IReadOnlyCollection<string> Topics => topics;
        /// <summary>Whether there is nothing to lose.</summary>
        public bool IsEmpty => topics.Count == 0 && Career.Split(';').Take(5).All(n => n == "" || n == "0");

        /// <summary>People who have met this officer, the latest last. Those there is only one of are never forgotten, and come first.</summary>
        public IReadOnlyList<Regular> Regulars { get; private set; } = Array.Empty<Regular>();

        public void Meet(IEnumerable<Regular> people)
        {
            List<Regular> all = people.ToList();
            List<Regular> strangers = all.Where(r => !r.IsSomebody).ToList();
            Regulars = all.Where(r => r.IsSomebody).GroupBy(r => r.Name).Select(g => g.Last()).Concat(strangers.Skip(Math.Max(0, strangers.Count - Regular.Most))).ToList();
        }

        public void Learn(IEnumerable<string> learned) => topics.UnionWith(learned.Where(t => t.Length > 0));

        public void Clear()
        {
            Career = "";
            topics.Clear();
            Regulars = Array.Empty<Regular>();
        }
    }

    /// <summary>The players who share a game, each with a career of their own, and who played last.</summary>
    public sealed class Profiles
    {
        public const int Count = 3;
        private const string Heading = "What are you carrying, sir? Profiles, version 1";

        private readonly Profile[] all = Enumerable.Range(0, Count).Select(_ => new Profile()).ToArray();
        private int chosen;

        public Profile this[int number] => all[number];
        public Profile Current => all[chosen];
        public int Chosen
        {
            get => chosen;
            set => chosen = value >= 0 && value < Count ? value : throw new ArgumentOutOfRangeException(nameof(value));
        }

        public string Save() => string.Join("\n", new[] { Heading, chosen.ToString() }.Concat(all.Select(p => p.Career + "|" + string.Join(",", p.Topics) + "|" + Regular.Save(p.Regulars)))) + "\n";

        /// <summary>Null when it is not something that was saved, or only a part of it.</summary>
        public static Profiles Load(string saved)
        {
            string[] lines = (saved ?? "").Replace("\r", "").Split('\n');
            if (lines.Length < Count + 3 || lines[0] != Heading || !int.TryParse(lines[1], out int last) || last < 0 || last >= Count) return null;
            var profiles = new Profiles { Chosen = last };
            for (int i = 0; i < Count; i++)
            {
                string[] parts = lines[i + 2].Split('|');
                // There were no regulars at first.
                if (parts.Length is < 2 or > 3) return null;
                profiles.all[i].Career = parts[0];
                profiles.all[i].Learn(parts[1].Split(','));
                if (parts.Length == 3) profiles.all[i].Meet(Regular.Load(parts[2]));
            }
            return profiles;
        }
    }
}
