using System;
using System.Collections.Generic;
using System.Linq;

namespace Wayc.Rules
{
    /// <summary>Things to say in a random order. Everything is said once before anything is said again, and nothing twice in a row.</summary>
    public sealed class Deck
    {
        private readonly List<string> left = new List<string>();
        private readonly string[] all;
        private string last;

        public Deck(IEnumerable<string> lines) => all = lines.ToArray();

        /// <param name="random">Gives a whole number from 0 up to, but not including, the one it gets.</param>
        public string Draw(Func<int, int> random)
        {
            if (left.Count == 0) left.AddRange(all.Length > 1 ? all.Where(line => line != last) : all);
            int place = random(left.Count);
            last = left[place];
            left.RemoveAt(place);
            return last;
        }
    }
}
