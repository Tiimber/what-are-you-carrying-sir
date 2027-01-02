using System.Collections.Generic;

namespace Wayc.Rules
{
    public static partial class Lines
    {
        private static readonly Dictionary<Threat, string[]> Hidden = new Dictionary<Threat, string[]>
        {
            [Threat.Weapon] = new[] { "That's for opening letters. Long letters.", "It must have been there when I bought it.", "I've been looking for a sharp end to this trip." },
            [Threat.Drugs] = new[] { "That's flour. I bake. In small amounts.", "I was told it was foot powder.", "So that's why it was so expensive." },
            [Threat.Cash] = new[] { "I don't trust banks. Or pockets.", "It's monopoly money. Don't count it.", "Half of that is yours. Hypothetically.", "That's my mother's. She doesn't know." },
            [Threat.Animal] = new[] { "He isn't mine. He just lives there.", "Shh. He's sleeping. He was sleeping.", "He's an emotional support hamster. He's very emotional.", "He paid for the seat himself." },
            [Threat.None] = new[] { "That's for emergencies.", "I hid that from myself. I'm on a diet.", "Well, now everybody knows." }
        };

        private static readonly string[] Empty = { "There's nothing in there. I got scared and ate it.", "I know. I was hoping for something too." };

        /// <summary>When you have found what they thought nobody would.</summary>
        /// <param name="found">Null when there was nothing at all.</param>
        public static string[] Hiding(Threat? found) => found.HasValue ? Hidden[found.Value] : Empty;
    }
}
