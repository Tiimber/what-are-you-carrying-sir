using System;

namespace Wayc.Rules
{
    /// <summary>What you do with somebody's things that has nothing to do with security.</summary>
    public enum Antic { None, Again, Encore, Noticed, Shaken, Stared }

    /// <summary>Keeps an eye on the officer while something is held up. Starts over with the next thing.</summary>
    public sealed class Antics
    {
        /// <summary>How many times something is used before its owner sighs, before it gives in, and before the whole airport knows.</summary>
        public const int AgainAt = 3, EncoreAt = 5, NoticedAt = 8;
        private const int Shakes = 5;
        private const float ShakeTime = 1.6f, StareTime = 15, Firm = .012f;

        private int uses, turns;
        private float alone, sinceTurn, lastX, lastY;
        private bool shaken, stared;

        public Antic Use()
        {
            alone = 0;
            return ++uses switch { AgainAt => Antic.Again, EncoreAt => Antic.Encore, NoticedAt => Antic.Noticed, _ => Antic.None };
        }

        /// <summary>It is turned around by this much, as a part of the screen. Back and forth quickly is shaking.</summary>
        public Antic Turn(float x, float y)
        {
            alone = 0;
            if (x * x + y * y < Firm * Firm) return Antic.None;
            if (x * lastX + y * lastY < 0)
            {
                turns = sinceTurn < ShakeTime / Shakes ? turns + 1 : 1;
                sinceTurn = 0;
            }
            (lastX, lastY) = (x, y);
            if (shaken || turns < Shakes) return Antic.None;
            shaken = true;
            return Antic.Shaken;
        }

        public Antic Wait(float seconds)
        {
            sinceTurn += seconds;
            alone += seconds;
            if (stared || alone < StareTime) return Antic.None;
            stared = true;
            return Antic.Stared;
        }
    }
}
