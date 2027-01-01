using System.Collections.Generic;
using System.Linq;

namespace Wayc.Rules
{
    /// <summary>
    /// How English is spoken somewhere. The lines are the same as everybody else's: an accent is where somebody is from,
    /// and never the joke. Converting keeps the accent of whoever acted the line, so these are spoken from the text.
    /// </summary>
    public sealed class Accent
    {
        public string Id { get; }
        /// <summary>Speakers in the VCTK corpus, or native speakers from FLEURS, chosen in speakers.py (see CREDITS.md).</summary>
        public string Man { get; }
        public string Woman { get; }
        /// <summary>English is read as if it were this language, which is what brings the accent out. Plain English for those who
        /// grew up with it, and for accents that would be too hard to understand.</summary>
        public string Reading { get; }
        private readonly string[] countries;

        private Accent(string id, string man, string woman, string reading, params string[] countries) { Id = id; Reading = reading; Man = man; Woman = woman; this.countries = countries; }

        public static readonly IReadOnlyList<Accent> All = new[]
        {
            new Accent("indian", "p251", "p248", "hi", "IND", "PAK", "BGD", "LKA", "NPL"),
            new Accent("british", "p232", "p228", "en", "GBR"),
            new Accent("irish", "p245", "p335", "en", "IRL"),
            new Accent("american", "p334", "p294", "en", "USA", "CAN"),
            new Accent("australian", "p374", "p335", "en", "AUS", "NZL"),
            new Accent("southafrican", "p347", "p336", "en", "ZAF"),
            new Accent("arabic", "arabic-man", "arabic-woman", "ar", "EGY", "LBN", "ARE", "MAR"),
            new Accent("chinese", "chinese-man", "chinese-woman", "zh", "CHN"),
            new Accent("french", "french-man", "french-woman", "fr", "FRA", "BEL"),
            new Accent("german", "german-man", "german-woman", "de", "DEU", "AUT", "CHE"),
            new Accent("italian", "italian-man", "italian-woman", "it", "ITA"),
            new Accent("japanese", "japanese-man", "japanese-woman", "ja", "JPN"),
            new Accent("eastern", "eastern-man", "eastern-woman", "ru", "UKR", "BGR", "SRB"),
            new Accent("spanish", "spanish-man", "spanish-woman", "es", "ESP", "MEX", "CUB", "COL", "PER", "ARG", "CHL"),
            new Accent("polish", "polish-man", "polish-woman", "en", "POL"),
            new Accent("swedish", "swedish-man", "swedish-woman", "en", "SWE")
        };

        /// <summary>Null when people from there simply have one of the usual voices.</summary>
        public static Accent Of(Country country) => country == null ? null : All.FirstOrDefault(a => a.countries.Contains(country.Code));

        public string VoiceOf(bool woman) => Id + (woman ? "-woman" : "-man");
    }
}
