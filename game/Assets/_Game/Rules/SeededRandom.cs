namespace Wayc.Rules
{
    /// <summary>SplitMix64. Unlike System.Random, the sequence for a seed is ours and can never change with the runtime.</summary>
    public sealed class SeededRandom
    {
        private ulong state;

        public SeededRandom(int seed) => state = unchecked((ulong)seed * 0x9E3779B97F4A7C15UL + 0x632BE59BD9B4E019UL);

        private ulong Next()
        {
            unchecked
            {
                ulong z = state += 0x9E3779B97F4A7C15UL;
                z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
                z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
                return z ^ (z >> 31);
            }
        }

        /// <summary>A number from 0 up to, but not including, 1.</summary>
        public float Value() => (Next() >> 40) / 16777216f;

        public float Range(float min, float max) => min + (max - min) * Value();

        /// <summary>A whole number from 0 up to, but not including, count.</summary>
        public int Index(int count) => (int)(Next() % (ulong)count);

        public bool Chance(float probability) => Value() < probability;
    }
}
