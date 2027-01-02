using System;
using System.Linq;

namespace Wayc.Rules
{
    /// <summary>What happens when somebody did not belong in there.</summary>
    public enum Temper { Storming, ToldOff }

    /// <summary>
    /// Where people go when you are still suspicious. Another officer looks through everything. Being right saves the time it would have taken to find it, and being
    /// wrong costs time and nothing else: more of it for every time it happens.
    /// </summary>
    public sealed class OtherRoom
    {
        public const float Seconds = 14, ShortestHold = 7, LongestHold = 16;
        private const float More = 3, TellingOff = .4f;
        private float spent;

        public bool IsTaken { get; private set; }
        /// <summary>How many were sent there for nothing today.</summary>
        public int Wrong { get; private set; }
        /// <summary>For how long the last one holds up the belt.</summary>
        public float Hold => Math.Min(LongestHold, ShortestHold + More * Math.Max(0, Wrong - 1));

        public void Enter() { IsTaken = true; spent = 0; }

        /// <returns>Whether they are done with them in there.</returns>
        public bool Search(float seconds)
        {
            if (!IsTaken || (spent += seconds) < Seconds) return false;
            IsTaken = false;
            return true;
        }

        public void Empty() => IsTaken = false;

        /// <summary>It was nothing. Either they come back furious, or the officer from in there comes out instead.</summary>
        /// <param name="chance">From 0 to 1.</param>
        public Temper Apologise(float chance) { Wrong++; return chance < TellingOff ? Temper.ToldOff : Temper.Storming; }

        /// <summary>Whether there is anything for the police that nobody has told them about.</summary>
        public static bool Wants(Inspection inspection) => inspection.Items.Any(i => i.Verdict != Verdict.Police && inspection.Protocol.For(i.Threat) == Verdict.Police);
    }
}
