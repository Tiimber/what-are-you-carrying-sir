using System;
using System.Collections.Generic;
using System.Linq;

namespace Wayc.Rules
{
    /// <summary>
    /// What a powder or a loose pill really is. Each has a look, and the look is a hint: for everything forbidden there is something innocent that can look
    /// the same, and the other way around.
    /// </summary>
    public sealed class Substance
    {
        public string Id { get; }
        public string Finding { get; }
        public bool IsDrug { get; }
        public bool IsExplosive { get; }
        public bool IsPill => Id is "party" or "sweets" or "plain" or "vitamins";
        public bool IsForbidden => IsDrug || IsExplosive;

        private Substance(string id, string finding, bool drug = false, bool explosive = false) { Id = id; Finding = finding; IsDrug = drug; IsExplosive = explosive; }

        /// <summary>White and dull is flour, until it is not.</summary>
        public static readonly Substance Flour = new Substance("flour", "Flour. Plain, white and innocent. Somebody bakes."),
            /// <summary>Just as white, and just as dull.</summary>
            Dull = new Substance("dull", "Forbidden. It is not flour, whatever they say. I have tasted flour.", drug: true),
            /// <summary>White, with grains that shine.</summary>
            Crystals = new Substance("crystals", "Forbidden. It glitters, and it is not sugar.", drug: true),
            Sugar = new Substance("sugar", "Sugar. Somebody has a sweet tooth, and will soon have none."),
            /// <summary>Glitters as well. So one quick question is not enough to be sure about a powder that does.</summary>
            Sparklers = new Substance("sparklers", "Forbidden. It glitters, and then it goes off. It is somebody's birthday. Not here.", explosive: true),
            /// <summary>White, with blue specks.</summary>
            Washing = new Substance("washing", "Washing powder. It is cleaner than both of us."),
            Mixed = new Substance("mixed", "Forbidden. Somebody has hidden it in washing powder. It is very clean, and very illegal.", drug: true),
            /// <summary>Grey and coarse.</summary>
            Fireworks = new Substance("fireworks", "Forbidden. It goes up, and then it goes off. Please do not shake me.", explosive: true),
            Pepper = new Substance("pepper", "Pepper. I have sneezed, and would like a moment."),
            /// <summary>In three colours, with a crown on.</summary>
            Party = new Substance("party", "Forbidden. Nobody has prescribed this, and nobody should.", drug: true),
            Sweets = new Substance("sweets", "Sweets. The crown is from the sweet shop."),
            /// <summary>The same colours, and nothing on them.</summary>
            Plain = new Substance("plain", "Forbidden. They have filed the crowns off.", drug: true),
            Vitamins = new Substance("vitamins", "Vitamin C, and a little fluff from a pocket.");

        public static readonly IReadOnlyList<Substance> All = new[] { Flour, Dull, Crystals, Sugar, Sparklers, Washing, Mixed, Fireworks, Pepper, Party, Sweets, Plain, Vitamins };

        /// <summary>Null for everything that is not a powder or a pill.</summary>
        public static Substance Of(string id) => All.FirstOrDefault(s => string.Equals(s.Id, id, StringComparison.Ordinal));
    }
}
