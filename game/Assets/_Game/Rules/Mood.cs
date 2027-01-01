using System;

namespace Wayc.Rules
{
    /// <summary>How a passenger feels about airport security, from -1 (furious) to 1 (delighted, which is rare).</summary>
    public sealed class Mood
    {
        private const float PatiencePerSecond = 0.006f;

        public float Value { get; private set; }

        public Mood(float start) => Value = Clamp(start);

        public void Wait(float seconds) => Change(-seconds * PatiencePerSecond);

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

        public void SentToTray() => Change(-0.15f);

        public void Leaving() => Change(0.35f);

        private void Change(float amount) => Value = Clamp(Value + amount);

        private static float Clamp(float value) => Math.Max(-1, Math.Min(1, value));
    }
}
