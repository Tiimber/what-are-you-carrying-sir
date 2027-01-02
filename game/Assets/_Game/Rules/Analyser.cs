using System;
using System.Collections.Generic;

namespace Wayc.Rules
{
    /// <summary>What the machine has to say about a sample.</summary>
    public sealed class Report
    {
        public string Sample { get; }
        public string Finding { get; }
        /// <summary>It is on the list of things that nobody may have.</summary>
        public bool Forbidden { get; }

        public Report(string sample, string finding, bool forbidden = false) { Sample = sample; Finding = finding; Forbidden = forbidden; }
    }

    /// <summary>
    /// Takes one sample at a time and thinks about it, while the officer goes on with the bag. It knows powders and pills. About everything
    /// else it says what it is made of, and never that there is something in it: for that you have to look.
    /// </summary>
    public sealed class Analyser
    {
        public const float Seconds = 12;
        private Report report;
        private float spent;

        public bool IsBusy => report != null;
        /// <summary>What is being tested, or null.</summary>
        public string Sample => report?.Sample;
        public float Progress => IsBusy ? Math.Min(1, spent / Seconds) : 0;

        public void Begin(Report sample)
        {
            if (IsBusy) throw new InvalidOperationException("There is a sample in it already.");
            report = sample ?? throw new ArgumentNullException(nameof(sample));
            spent = 0;
        }

        /// <returns>The report, once, when it is ready. Null otherwise.</returns>
        public Report Think(float seconds)
        {
            if (!IsBusy || (spent += seconds) < Seconds) return null;
            Report ready = report;
            report = null;
            return ready;
        }

        public void Stop() => report = null;

        /// <param name="name">What it says on the label.</param>
        /// <param name="inside">About what is lying open in it. Null when nothing is.</param>
        /// <param name="open">Whether it has been opened.</param>
        public static Report About(InspectedItem item, string name, string inside, bool open)
        {
            if (inside != null) return new Report(name, inside, item.Threat == Threat.Drugs);
            if (item.Spec.Id == "HollowBook" && open) return item.Threat == Threat.Drugs ? new Report(name, Powder, true) : new Report(name, Flour);
            if (item.Medicine != null)
                return item.Medicine.Paperwork == Paperwork.Swapped
                    ? new Report(name, $"Not {item.Medicine.Name}. Whatever it is, it was not meant for a cough or a headache.", true)
                    : new Report(name, $"{item.Medicine.Name}, as it says on the bottle. I have not read the note.");
            if (item.Spec.Threat == Threat.Weapon) return new Report(name, "Mostly steel. I only do powders and pills. Use your eyes.");
            foreach ((string id, string text) in Known) if (item.Spec.Id.StartsWith(id, StringComparison.Ordinal)) return new Report(name, text);
            return new Report(name, Others[item.Spec.Id.Length % Others.Length]);
        }

        public const string Powder = "Forbidden. It is not flour, whatever they say. I have tasted flour.", Flour = "Flour. Plain, white and innocent. Somebody bakes.",
            Pills = "Forbidden. Nobody has prescribed this, and nobody should.", Vitamins = "Vitamin C, and a little fluff from a pocket.";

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
            ("Deodorant", "Alcohol and confidence.")
        };

        private static readonly string[] Others =
        {
            "Nothing that is on the list. It is a long list.", "Dust. A little of everything, and mostly of you.", "Harmless, or very new.", "Not explosive. Not interesting either."
        };
    }
}
