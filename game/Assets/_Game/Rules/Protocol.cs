using System;
using System.Collections.Generic;
using System.Linq;

namespace Wayc.Rules
{
    /// <summary>What this airport wants done with one kind of thing.</summary>
    [Serializable]
    public struct Rule
    {
        public Threat kind;
        public Verdict verdict;
        public string title, details;

        public Rule(Threat kind, Verdict verdict, string title, string details)
        {
            this.kind = kind; this.verdict = verdict; this.title = title; this.details = details;
        }
    }

    public enum Stamp { Ok, Tray, Bin, Police, Check }

    /// <summary>One line in the briefing before a mission.</summary>
    public readonly struct Notice
    {
        public readonly string Title, Details;
        public readonly Stamp Stamp;

        public Notice(string title, string details, Stamp stamp) { Title = title; Details = details; Stamp = stamp; }
    }

    /// <summary>
    /// The instructions at an airport, or for a mission there. The same thing can be a crime at one airport and nobody's business at the next.
    /// Whatever the instructions do not mention is allowed.
    /// </summary>
    public sealed class Protocol
    {
        private readonly IReadOnlyList<Rule> rules;

        public bool LaptopsAlone { get; }

        public Protocol(IEnumerable<Rule> rules, bool laptopsAlone)
        {
            this.rules = rules.ToList();
            LaptopsAlone = laptopsAlone;
            foreach (Rule rule in this.rules)
            {
                if (rule.kind == Threat.None) throw new ArgumentException($"\"{rule.title}\" is about nothing.");
                if (rule.verdict == Verdict.Undecided) throw new ArgumentException($"\"{rule.title}\" does not say what to do.");
                if (this.rules.Count(r => r.kind == rule.kind) > 1) throw new ArgumentException($"There are two rules about {rule.kind}.");
            }
        }

        /// <summary>The same instructions with changes for today. A new rule replaces the usual one about the same kind.</summary>
        /// <param name="removed">Kinds that nobody cares about today.</param>
        /// <param name="alone">Whether laptops are scanned alone. Null is as usual.</param>
        public Protocol With(IEnumerable<Rule> added, IEnumerable<Threat> removed, bool? alone = null)
        {
            List<Rule> today = added.ToList();
            var gone = new HashSet<Threat>(removed);
            gone.UnionWith(today.Select(r => r.kind));
            // What is new today is what people need to hear first.
            return new Protocol(today.Concat(rules.Where(r => !gone.Contains(r.kind))), alone ?? LaptopsAlone);
        }

        /// <summary>Whether anybody here reads doctors' notes.</summary>
        public bool ChecksMedicine => For(Threat.Undocumented) != Verdict.Ok;

        public Verdict For(Threat kind)
        {
            foreach (Rule rule in rules) if (rule.kind == kind) return rule.verdict;
            return Verdict.Ok;
        }

        /// <summary>What to look out for, in the order it was written.</summary>
        public IEnumerable<Notice> Briefing
        {
            get
            {
                // A rule without a title belongs to the one that it came with, and is explained there.
                foreach (Rule rule in rules.Where(r => !string.IsNullOrEmpty(r.title)))
                    yield return new Notice(rule.title, rule.details, rule.kind == Threat.Forged ? Stamp.Check : rule.verdict == Verdict.Police ? Stamp.Police : rule.verdict == Verdict.Bin ? Stamp.Bin : Stamp.Ok);
                if (LaptopsAlone)
                    yield return new Notice("Laptops", "Scanned alone. Pick it up, press Tray and run the belt until it comes back. A laptop hides whatever is under it.", Stamp.Tray);
            }
        }
    }
}
