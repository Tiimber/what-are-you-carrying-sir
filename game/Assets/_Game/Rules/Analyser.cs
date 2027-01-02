using System;
using System.Collections.Generic;

namespace Wayc.Rules
{
    /// <summary>What to ask the machine. A narrow question gets a quick answer, and a no only rules out that one thing.</summary>
    public enum Question { Label, Explosive, Drug, Everything }

    /// <summary>Nothing wrong, one thing less to worry about, or something for the police.</summary>
    public enum Answer { Fine, Open, Forbidden }

    /// <summary>What the machine has to say about a sample.</summary>
    public sealed class Report
    {
        public string Sample { get; }
        public string Finding { get; }
        public Answer Answer { get; }
        /// <summary>It is on the list of things that nobody may have.</summary>
        public bool Forbidden => Answer == Answer.Forbidden;
        /// <summary>It is a powder or a pill, and nobody knows yet whether it is allowed. Only then does the other room want to hear about it.</summary>
        public bool Unclear { get; }
        /// <summary>How long it takes to find out.</summary>
        public float Seconds { get; }

        public Report(string sample, string finding, Answer answer = Answer.Fine, float seconds = Analyser.Thorough, bool unclear = false) { Unclear = unclear; Sample = sample; Finding = finding; Answer = answer; Seconds = seconds; }
    }

    /// <summary>
    /// Takes one sample at a time and thinks about it, while the officer goes on with something else. It knows powders and pills. About everything
    /// else it says what it is made of, and never that there is something in it: for that you have to look.
    /// </summary>
    public sealed class Analyser
    {
        /// <summary>Seconds for a question that can be answered with yes or no, and for finding out what it is.</summary>
        public const float Quick = 3, Thorough = 12;
        private readonly HashSet<(InspectedItem, Substance)> asked = new HashSet<(InspectedItem, Substance)>();
        private Report report;
        private float spent;

        public bool IsBusy => report != null;
        /// <summary>What is being tested, or null.</summary>
        public string Sample => report?.Sample;
        public float Progress => IsBusy ? Math.Min(1, spent / report.Seconds) : 0;

        public void Begin(Report sample)
        {
            if (IsBusy) throw new InvalidOperationException("There is a sample in it already.");
            report = sample ?? throw new ArgumentNullException(nameof(sample));
            spent = 0;
        }

        /// <summary>There is one quick question for each thing, so it has to be the right one. Everything can always be asked.</summary>
        /// <param name="inside">What can be seen in it: when it has been opened, it is another thing to ask about.</param>
        public bool CanAsk(Question question, InspectedItem item, Substance inside) => question == Question.Everything || !asked.Contains((item, inside));

        /// <summary>That was the quick question about this.</summary>
        public void Asked(Question question, InspectedItem item, Substance inside) { if (question != Question.Everything) asked.Add((item, inside)); }

        /// <returns>The report, once, when it is ready. Null otherwise.</returns>
        public Report Think(float seconds)
        {
            if (!IsBusy || (spent += seconds) < report.Seconds) return null;
            Report ready = report;
            report = null;
            return ready;
        }

        public void Stop() => report = null;

        /// <param name="name">What it says on the label.</param>
        /// <param name="inside">The powder or the pills that lie open in it. Null when there are none to be seen.</param>
        /// <param name="otherwise">About anything else that lies open in it.</param>
        public static Report Ask(Question question, InspectedItem item, string name, Substance inside = null, string otherwise = null)
        {
            if (question == Question.Everything) return About(item, name, inside, otherwise);
            Report Say(string finding, Answer answer) => new Report(name, finding, answer, Quick, answer == Answer.Open && (inside != null || item.Medicine != null));
            bool drug = inside?.IsDrug ?? item.Medicine is { IsDrug: true }, explosive = inside?.IsExplosive ?? false;
            switch (question)
            {
                case Question.Drug:
                    return drug ? Say("Yes. That is a drug, and not one from a chemist.", Answer.Forbidden) : Say("Not a drug. It can still be anything else.", Answer.Open);
                case Question.Explosive:
                    return explosive ? Say("Yes. Explosive. Please put it down the way you picked it up.", Answer.Forbidden) : Say("Not explosive. It can still be anything else.", Answer.Open);
                default:
                    if (inside != null) return Say("There is no label on it. I cannot agree with nothing.", Answer.Open);
                    if (item.Medicine == null) return Say("More or less what it says. I do powders and pills.", Answer.Open);
                    return item.Medicine.Paperwork == Paperwork.Swapped ? Say($"No. That is not {item.Medicine.Name}.", Answer.Forbidden) : Say($"Yes. {item.Medicine.Name}. I have not read the note.", Answer.Fine);
            }
        }

        private static Report About(InspectedItem item, string name, Substance inside, string otherwise)
        {
            if (inside != null) return new Report(name, inside.Finding, inside.IsForbidden ? Answer.Forbidden : Answer.Fine);
            if (otherwise != null) return new Report(name, otherwise);
            if (item.Medicine != null)
                return item.Medicine.Paperwork == Paperwork.Swapped
                    ? new Report(name, $"Not {item.Medicine.Name}. Whatever it is, it was not meant for a cough or a headache.", Answer.Forbidden)
                    : new Report(name, $"{item.Medicine.Name}, as it says on the bottle. I have not read the note.");
            if (item.Spec.Threat == Threat.Weapon) return new Report(name, "Mostly steel. I only do powders and pills. Use your eyes.");
            foreach ((string id, string text) in Known) if (item.Spec.Id.StartsWith(id, StringComparison.Ordinal)) return new Report(name, text);
            return new Report(name, Others[item.Spec.Id.Length % Others.Length]);
        }

        /// <summary>By the beginning of the id, so that what hides something is described like what does not.</summary>
        private static readonly (string, string)[] Known =
        {
            ("Cheese", "Cheese. It is alive, but not in a way that needs a ticket."), ("SodaCan", "Sugar, 106 percent. I have checked twice."),
            ("WaterBottle", "Water. I could have told you that from here."), ("Shampoo", "Soap, and a smell called Ocean. No ocean was found."),
            ("Toothpaste", "Mint, chalk and good intentions."), ("Banana", "Banana. Please do not put it back in me."), ("Sandwich", "Bread, butter and regret."),
            ("Socks", "Wool and feet. I would like to lie down."), ("Underpants", "I am not going to print this one."), ("Knickers", "I am not going to print this one."),
            ("TeddyBear", "Fluff, and many years of secrets."), ("Sneakers", "Rubber, and a beach somewhere."), ("Thermos", "Steel. I was only given the outside."),
            ("Hat", "Felt, and a little shampoo."), ("Lining", "Cloth. It is holding something back. Cloth often does."), ("Book", "Paper. I did not understand the ending."),
            ("HollowBook", "Paper. I did not understand the ending."), ("Crisps", "Salt, fat and air. Mostly air."), ("Chocolate", "Chocolate. I kept some, for quality reasons."),
            ("Lipstick", "Wax. It suits me."), ("PotPlant", "Plant. It has taken a sample of me."), ("Blister", "Painkillers. The ordinary kind, for the ordinary pain."),
            ("Deodorant", "Alcohol and confidence."), ("BakingTin", "Steel, and the ghosts of many muffins.")
        };

        private static readonly string[] Others =
        {
            "Nothing that is on the list. It is a long list.", "Dust. A little of everything, and mostly of you.", "Harmless, or very new.", "Not explosive. Not interesting either."
        };
    }
}
