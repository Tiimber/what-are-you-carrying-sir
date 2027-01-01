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
        /// <summary>Speakers in the VCTK corpus (see CREDITS.md).</summary>
        public string Man { get; }
        public string Woman { get; }
        private readonly string[] countries;

        private Accent(string id, string man, string woman, params string[] countries) { Id = id; Man = man; Woman = woman; this.countries = countries; }

        public static readonly IReadOnlyList<Accent> All = new[]
        {
            new Accent("indian", "p251", "p248", "IND", "PAK", "BGD", "LKA", "NPL"),
            new Accent("british", "p232", "p228", "GBR"),
            new Accent("irish", "p245", "p335", "IRL"),
            new Accent("american", "p334", "p294", "USA", "CAN"),
            new Accent("australian", "p374", "p335", "AUS", "NZL"),
            new Accent("southafrican", "p347", "p336", "ZAF")
        };

        /// <summary>Null when people from there simply have one of the usual voices.</summary>
        public static Accent Of(Country country) => country == null ? null : All.FirstOrDefault(a => a.countries.Contains(country.Code));

        public string VoiceOf(bool woman) => Id + (woman ? "-woman" : "-man");
    }
}
