using System;

namespace Wayc.Rules
{
    /// <summary>How a passenger feels about airport security, from -1 (furious) to 1 (delighted, which is rare).</summary>
    public sealed class Mood
    {
        private const float PatiencePerSecond = 0.006f;

        public float Value { get; private set; }

        public Mood(float start) => Value = Clamp(start);

        /// <param name="irritation">How long the queue behind them is, from 0 to 1. Everybody in it is looking at their back.</param>
        /// <param name="open">Somebody is going through their things meanwhile.</param>
        public void Wait(float seconds, float irritation = 0, bool open = false) => Change(-seconds * PatiencePerSecond * (1 + irritation) * (open ? 1.6f : 1));

        public void BagOpened() => Change(-0.12f);

        /// <param name="forbidden">They know what they have packed.</param>
        public void Picked(bool forbidden) => Change(forbidden ? -0.1f : -0.04f);

        /// <summary>Somebody is reading their files.</summary>
        public void Snooped() => Change(-0.08f);

        /// <summary>It will not come out in the wash.</summary>
        public void Stained() => Change(-0.15f);

        public void Soaked() => Change(-0.12f);

        /// <summary>Somebody is eating their lunch.</summary>
        public void Tasted() => Change(-0.07f);

        public void Judged(bool forbidden, Verdict verdict)
        {
            switch (verdict)
            {
                case Verdict.Ok: Change(forbidden ? 0.5f : 0.15f); break;
                // Losing something is worse when you were allowed to have it.
                case Verdict.Bin: Change(forbidden ? -0.3f : -0.6f); break;
                case Verdict.Police: Value = -1; break;
            }
        }

        /// <summary>They have been searched in another room, for nothing.</summary>
        public void Accused() => Change(-0.6f);

        /// <summary>All that folding, and nobody looked.</summary>
        public void Ignored() => Change(-0.3f);

        /// <summary>They have to stand in a corner.</summary>
        public void Parked() => Change(-0.1f);

        public void SentToTray() => Change(-0.15f);

        public void Leaving() => Change(0.35f);

        private void Change(float amount) => Value = Clamp(Value + amount);

        private static float Clamp(float value) => Math.Max(-1, Math.Min(1, value));
    }
}
