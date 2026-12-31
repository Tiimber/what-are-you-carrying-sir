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

        public void Picked(ItemSpec item) => Change(item.Threat == Threat.None ? -0.04f : -0.1f);

        public void Judged(ItemSpec item, Verdict verdict)
        {
            switch (verdict)
            {
                case Verdict.Ok: Change(item.Threat == Threat.None ? 0.15f : 0.5f); break;
                // Losing something is worse when you were allowed to have it.
                case Verdict.Bin: Change(item.Threat == Threat.None ? -0.6f : -0.3f); break;
                case Verdict.Police: Value = -1; break;
            }
        }

        public void SentToTray() => Change(-0.15f);

        public void Leaving() => Change(0.35f);

        private void Change(float amount) => Value = Clamp(Value + amount);

        private static float Clamp(float value) => Math.Max(-1, Math.Min(1, value));
    }
}
