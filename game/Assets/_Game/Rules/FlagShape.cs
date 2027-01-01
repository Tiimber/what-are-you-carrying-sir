using System;
using System.Globalization;
using System.Linq;

namespace Wayc.Rules
{
    /// <summary>
    /// A part of a flag that is three wide and two high, counted from the top left corner. Written as one letter for the
    /// kind, numbers, and last the colour:
    /// r (left, top, width, height), c (circle: middle and radius), s (star: middle and radius), p (corner after corner).
    /// A colour alone fills everything. h: and v: are stripes, from the top or from the left.
    /// </summary>
    public readonly struct FlagShape
    {
        public char Kind { get; }
        public float[] Numbers { get; }
        /// <summary>Of <see cref="Country.Dyes"/>: one, or for stripes one for each.</summary>
        public string Colours { get; }

        public FlagShape(string text)
        {
            if (text.Length == 1) { Kind = 'h'; Numbers = Array.Empty<float>(); Colours = text; }
            else if (text[1] == ':') { Kind = text[0]; Numbers = Array.Empty<float>(); Colours = text.Substring(2); }
            else
            {
                string[] parts = text.Substring(1).Split(',');
                Kind = text[0];
                Numbers = parts.Take(parts.Length - 1).Select(n => float.Parse(n, CultureInfo.InvariantCulture)).ToArray();
                Colours = parts[parts.Length - 1];
            }
        }
    }
}
