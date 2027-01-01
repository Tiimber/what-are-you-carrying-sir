namespace Wayc.Rules
{
    /// <summary>The small things about somebody's belongings that matter to nobody, and never to the score.</summary>
    public sealed class Quirks
    {
        /// <summary>Rare enough to be told about afterwards.</summary>
        public const float SurpriseChance = 1 / 10f;
        private const float FlawChance = .55f, PrintChance = .85f;

        /// <summary>Something turns up in it that should not be there.</summary>
        public bool Surprising { get; }
        /// <summary>Which of its flaws a garment has. -1 is none that anybody would admit to.</summary>
        public int Flaw { get; }

        /// <summary>Which print is on the front. -1 is a shirt without opinions.</summary>
        public int Design { get; }

        private Quirks(bool surprising, int flaw, int design) { Surprising = surprising; Flaw = flaw; Design = design; }

        /// <param name="flaws">How many different ones there are for this kind of thing.</param>
        public static Quirks Roll(SeededRandom random, int flaws, int designs = 0)
        {
            bool surprising = random.Chance(SurpriseChance), flawed = random.Chance(FlawChance);
            int flaw = flawed && flaws > 0 ? random.Index(flaws) : -1;
            return new Quirks(surprising, flaw, designs > 0 && random.Chance(PrintChance) ? random.Index(designs) : -1);
        }
    }
}
