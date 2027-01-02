using System.Linq;

namespace Wayc.Rules
{
    public enum PillColour { White, Red, Blue, Yellow, Green, Pink }

    /// <summary>What is wrong with the paperwork.</summary>
    public enum Paperwork { Fine, Missing, Expired, SomebodyElse, OtherPills, FarTooMany, NotADoctor, Swapped }

    /// <summary>What it says on a bottle, and what it says on the doctor's note that came with it. They should agree.</summary>
    public sealed class Medicine
    {
        public Paperwork Paperwork { get; private set; }
        public bool IsLiquid { get; }
        public string Name { get; }
        /// <summary>According to the bottle.</summary>
        public string Patient { get; }
        public int Amount { get; }
        public int PerDay { get; }
        public PillColour First { get; }
        public PillColour Second { get; }
        /// <summary>According to the note.</summary>
        public string NotePatient { get; }
        public int NoteDays { get; }
        public PillColour NoteFirst { get; }
        public PillColour NoteSecond { get; }
        public int ValidUntil { get; }
        public string Doctor { get; }

        /// <summary>Printed on every pill by whoever made it. Usually the first letter of the name. Empty when there is nothing on them, which is only cheap.</summary>
        public string Mark { get; } = "";
        /// <summary>What is in the bottle instead is a drug. Otherwise it is only not what it says.</summary>
        public bool IsDrug { get; }

        private const float Swapped = .2f;

        private string Spoons => PerDay == 1 ? "1 spoon" : PerDay + " spoons";

        public bool HasNote => Paperwork != Paperwork.Missing;

        /// <summary>No note or an old one is only a pity. A note that lies is a crime.</summary>
        public Threat Threat => Paperwork switch
        {
            Paperwork.Fine => Threat.None,
            Paperwork.Missing => Threat.Undocumented,
            Paperwork.Expired => Threat.Undocumented,
            // All the papers are right, and the bottle is full of something else.
            Paperwork.Swapped => Threat.Drugs,
            _ => Threat.Forged
        };

        public string Label => IsLiquid ? $"{Name}\n{Patient}\n200 ml\n{Spoons} a day" : $"{Name}\n{Patient}\n{Amount} pills\n{PerDay} a day";

        public string NoteText => (IsLiquid ? $"{Name}, 200 ml\nFor {NotePatient}\n{Spoons} a day" : $"{Name}, {Colours(NoteFirst, NoteSecond)}\nFor {NotePatient}\n{PerDay} a day for {NoteDays} days") + $"\nValid until {ValidUntil}";

        /// <param name="owner">The name in the passport.</param>
        /// <param name="strict">Somebody will check, so somebody has cheated.</param>
        /// <param name="honest">But not this one.</param>
        /// <param name="tested">There is a machine that can tell what is in the bottle, so now and then it is not what it says.</param>
        public Medicine(SeededRandom random, string owner, bool liquid, bool strict, bool honest = false, bool tested = false)
        {
            IsLiquid = liquid;
            Paperwork = honest ? Paperwork.Fine : strict ? tested && random.Chance(Swapped) ? Paperwork.Swapped : Roll(random) : random.Chance(.5f) ? Paperwork.Fine : Paperwork.Missing;
            if (liquid && Paperwork is Paperwork.OtherPills or Paperwork.FarTooMany) Paperwork = Paperwork.SomebodyElse;
            Name = Pick(random, liquid ? Syrups : Pills);
            PerDay = random.Index(3) + 1;
            NoteDays = (random.Index(3) + 1) * 7;
            Amount = PerDay * NoteDays * (Paperwork == Paperwork.FarTooMany ? 40 : 1);
            int colours = System.Enum.GetValues(typeof(PillColour)).Length, first = random.Index(colours), second = (first + 1 + random.Index(colours - 1)) % colours;
            First = NoteFirst = (PillColour)first;
            Second = NoteSecond = (PillColour)second;
            if (Paperwork == Paperwork.OtherPills)
            {
                // Neither colour is right, so that nobody has to argue about shades.
                int[] others = Enumerable.Range(0, colours).Where(c => c != first && c != second).ToArray();
                int one = random.Index(others.Length);
                NoteFirst = (PillColour)others[one];
                NoteSecond = (PillColour)others[(one + 1) % others.Length];
            }
            Patient = NotePatient = owner;
            if (Paperwork == Paperwork.SomebodyElse)
            {
                string other;
                do other = Person.Random(random).Name; while (other == owner);
                // Either it is somebody else's medicine, or only somebody else's note.
                NotePatient = other;
                if (random.Chance(.5f)) Patient = other;
            }
            ValidUntil = Paperwork == Paperwork.Expired ? 1962 + random.Index(50) : 2031 + random.Index(20);
            Doctor = Pick(random, Paperwork == Paperwork.NotADoctor ? Others : Doctors);
            // The mark is a hint and never a proof: real pills can be without one, and the others can have the right one.
            float mark = random.Value();
            string real = Name.Substring(0, 1);
            bool swapped = Paperwork == Paperwork.Swapped;
            IsDrug = swapped && random.Chance(.5f);
            if (!liquid) Mark = !tested || mark < (swapped ? .25f : .85f) ? real : mark < (swapped ? .6f : 1) ? "" : OtherMarks[random.Index(OtherMarks.Length)];
        }

        /// <summary>The note is not here after all.</summary>
        public void LoseNote() => Paperwork = Paperwork.Missing;

        private static Paperwork Roll(SeededRandom random)
        {
            float roll = random.Value();
            return roll < .46f ? Paperwork.Fine : roll < .6f ? Paperwork.Missing : roll < .71f ? Paperwork.Expired : roll < .82f ? Paperwork.SomebodyElse
                : roll < .9f ? Paperwork.OtherPills : roll < .95f ? Paperwork.FarTooMany : Paperwork.NotADoctor;
        }

        private static string Pick(SeededRandom random, string[] from) => from[random.Index(from.Length)];

        public static string Colours(PillColour first, PillColour second) => $"{first.ToString().ToLowerInvariant()} and {second.ToString().ToLowerInvariant()}";

        private static readonly string[] OtherMarks = { "X", "W", "Z", "?" };
        private static readonly string[] Pills = { "Placebex", "Nopain Forte", "Calmadown", "Sneezaway", "Snorblock", "Mostlyfine", "Hangoverol", "Antiqueue" };
        private static readonly string[] Syrups = { "Coughnomore", "Gargleen", "Throatex", "Bitterol" };
        private static readonly string[] Doctors = { "Dr. Payne", "Dr. Kay Lawes", "Dr. Ann Tibody", "Dr. Will Heale", "Dr. Bea Well", "Dr. Ada Dose" };
        private static readonly string[] Others = { "Mum", "Dr. Pepper-ish", "Dr. Me", "A doctor, honest", "My cousin", "The barman" };
    }
}
