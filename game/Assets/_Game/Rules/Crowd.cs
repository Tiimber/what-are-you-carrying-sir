using System;
using System.Collections.Generic;

namespace Wayc.Rules
{
    /// <summary>What can be heard from the queue.</summary>
    public enum Stir { None, Laugh, Bored, Sigh, Hush }

    /// <summary>
    /// Those who wait can see what you do. A laugh makes them forget the time for a while, but no joke is as good the second time,
    /// so nobody can keep a queue happy with a water pistol. They only know what they see, and never whether you are right.
    /// </summary>
    public sealed class Crowd
    {
        /// <summary>How long a really good laugh lasts, and how long nobody dares to say anything after the police have been there.</summary>
        public const float LaughTime = 50, HushTime = 20;
        /// <summary>How many things from the same bag they watch in silence, and how many more before they sigh again.</summary>
        public const int PatientFor = 7, ThenEvery = 4;
        private const float Funny = .8f, OldAt = .15f, SameMoment = 6, Quiet = .5f;
        private readonly Dictionary<string, (int times, float last)> jokes = new Dictionary<string, (int, float)>();
        private float clock, hush;
        private int picked;

        /// <summary>From 0 to 1.</summary>
        public float Cheer { get; private set; }
        public bool IsHushed => hush > 0;

        public void Pass(float seconds)
        {
            clock += seconds;
            hush = Math.Max(0, hush - seconds);
            Cheer = Math.Max(0, Cheer - seconds / LaughTime);
        }

        /// <summary>Something silly has happened.</summary>
        /// <param name="joke">What kind of thing it was. The same again is half as funny.</param>
        public Stir Laugh(string joke)
        {
            bool heard = jokes.TryGetValue(joke, out (int times, float last) before);
            // Three squirts in a row are one joke.
            if (heard && clock - before.last < SameMoment) return Stir.None;
            jokes[joke] = (before.times + 1, clock);
            if (IsHushed) return Stir.None;
            float worth = Funny * (float)Math.Pow(.5, before.times);
            if (worth < OldAt) { Cheer *= .5f; return Stir.Bored; }
            Cheer = Math.Min(1, Cheer + worth);
            return Stir.Laugh;
        }

        /// <summary>One more thing is held up from the same bag.</summary>
        public Stir Search()
        {
            if (++picked < PatientFor || (picked - PatientFor) % ThenEvery != 0 || IsHushed) return Stir.None;
            Cheer *= .5f;
            return Stir.Sigh;
        }

        /// <summary>Somebody is taken away. Whoever was about to complain can wait.</summary>
        public Stir Arrest() { hush = HushTime; return Stir.Hush; }

        /// <summary>The next one, please.</summary>
        public void Next() => picked = 0;

        /// <summary>What is left of their irritation.</summary>
        public float Ease(float irritation) => irritation * (1 - Math.Max(Cheer, IsHushed ? Quiet : 0));
    }
}
