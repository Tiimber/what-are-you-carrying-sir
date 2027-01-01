namespace Wayc.Rules
{
    /// <summary>The small things about somebody's belongings that matter to nobody, and never to the score.</summary>
    public sealed class Quirks
    {
        /// <summary>Rare enough to be told about afterwards.</summary>
        public const float SurpriseChance = 1 / 15f;
        private const float FlawChance = .55f;

        /// <summary>Something turns up in it that should not be there.</summary>
        public bool Surprising { get; }
        /// <summary>Which of its flaws a garment has. -1 is none that anybody would admit to.</summary>
        public int Flaw { get; }

        private Quirks(bool surprising, int flaw) { Surprising = surprising; Flaw = flaw; }

        /// <param name="flaws">How many different ones there are for this kind of thing.</param>
        public static Quirks Roll(SeededRandom random, int flaws)
        {
            bool surprising = random.Chance(SurpriseChance), flawed = random.Chance(FlawChance);
            return new Quirks(surprising, flawed && flaws > 0 ? random.Index(flaws) : -1);
        }
    }
}
