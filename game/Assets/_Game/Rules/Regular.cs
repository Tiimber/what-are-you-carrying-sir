using System;
using System.Collections.Generic;
using System.Linq;

namespace Wayc.Rules
{
    /// <summary>How it went the last time.</summary>
    public enum Past { Fine, Binned, Arrested, Jailed, LetThrough }

    /// <summary>
    /// Somebody who has been through your checkpoint before, and has not forgotten it. Everything about a person comes from one number,
    /// so that is all that is needed to meet them again. Those there is only one of are known by their name instead.
    /// </summary>
    public sealed class Regular
    {
        /// <summary>Nobody remembers more strangers than this, and not more of them than that come back in one day.</summary>
        public const int Most = 12, PerShift = 3;
        public const float Chance = .25f;

        public int Seed { get; }
        public Past Past { get; }
        /// <summary>The airport.</summary>
        public string Where { get; }
        /// <summary>What they lost there. Empty when it was nothing.</summary>
        public string What { get; }
        /// <summary>Who it is, when there is only one of them. Empty for everybody else.</summary>
        public string Name { get; }
        public bool IsSomebody => Name != "";

        public Regular(int seed, Past past, string where, string what = "", string name = "") { Seed = seed; Past = past; Where = Clean(where); What = Clean(what); Name = Clean(name); }

        public bool Is(string name) => IsSomebody && Name == Clean(name);

        /// <summary>What there is to remember about a passenger.</summary>
        /// <param name="name">What an item is called.</param>
        /// <param name="who">Their name, when there is only one of them.</param>
        public static Regular Of(int seed, Inspection inspection, InspectionResult result, string where, Func<ItemSpec, string> name, string who = "")
        {
            if (inspection.PoliceCalled) return new Regular(seed, result.Mistakes.Any(m => m.Kind == MistakeKind.FalseArrest) ? Past.Arrested : Past.Jailed, where, "", who);
            InspectedItem lost = inspection.Items.FirstOrDefault(i => i.Verdict == Verdict.Bin);
            if (lost != null) return new Regular(seed, Past.Binned, where, name(lost.Spec), who);
            return new Regular(seed, result.Mistakes.Any(m => m.Kind == MistakeKind.LetThrough) ? Past.LetThrough : Past.Fine, where, "", who);
        }

        /// <summary>Added to how they feel when they see who it is.</summary>
        public float Grudge => Past switch { Past.Arrested => -.7f, Past.Jailed => -.4f, Past.Binned => -.45f, Past.LetThrough => .5f, _ => .2f };

        /// <summary>A note in their passport.</summary>
        public string Stamp => $"{Where}: " + Past switch
        {
            Past.Arrested => "arrested by you, by mistake", Past.Jailed => "arrested by you, and out again", Past.Binned => "you binned: " + What, Past.LetThrough => "waved through by you", _ => "checked by you"
        };

        public static string Save(IEnumerable<Regular> regulars) => string.Join(";", regulars.Select(r => $"{r.Seed},{(int)r.Past},{r.Where},{r.What}" + (r.IsSomebody ? "," + r.Name : "")));

        /// <summary>Leaves out whatever it cannot read.</summary>
        public static List<Regular> Load(string saved) => (saved ?? "").Split(';').Select(s => s.Split(','))
            .Where(p => p.Length is 4 or 5 && int.TryParse(p[0], out _) && int.TryParse(p[1], out int past) && Enum.IsDefined(typeof(Past), past))
            .Select(p => new Regular(int.Parse(p[0]), (Past)int.Parse(p[1]), p[2], p[3], p.Length > 4 ? p[4] : "")).ToList();

        private static string Clean(string text) => new string((text ?? "").Split(',')[0].Where(c => c != ';' && c != '|' && !char.IsControl(c)).ToArray());
    }
}
