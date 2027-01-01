using System.Collections.Generic;
using System.Linq;

namespace Wayc.Rules
{
    /// <summary>
    /// Who stands where in the queue. People with a name of their own come once in a shift, anywhere in it, and the rest
    /// of the places go to everybody else. The same seed gives the same queue.
    /// </summary>
    public static class Lineup
    {
        /// <summary>How many there are in an ordinary shift, and how long it takes before somebody comes back when there is no end.</summary>
        public const int Ordinary = 20;

        /// <param name="named">For each in the cast, whether there is only one of them.</param>
        /// <param name="length">How many come in all. 0 is without an end.</param>
        /// <returns>For each place in the queue, which one of the cast it is.</returns>
        public static int[] Of(IReadOnlyList<bool> named, int length, int seed)
        {
            var random = new SeededRandom(seed);
            int[] anybody = Enumerable.Range(0, named.Count).Where(i => !named[i]).ToArray(), known = Enumerable.Range(0, named.Count).Where(i => named[i]).ToArray();
            var queue = new int[length > 0 ? length : Ordinary];
            for (int i = 0; i < queue.Length; i++) queue[i] = anybody.Length > 0 ? anybody[random.Index(anybody.Length)] : known[i % known.Length];
            if (anybody.Length == 0) return queue;
            List<int> places = Enumerable.Range(0, queue.Length).ToList();
            foreach (int one in known)
            {
                if (places.Count == 0) break;
                int place = random.Index(places.Count);
                queue[places[place]] = one;
                places.RemoveAt(place);
            }
            return queue;
        }
    }
}
