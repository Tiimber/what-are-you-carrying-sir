using System.Collections.Generic;

namespace Wayc.Rules
{
    /// <summary>
    /// A passenger voice. All of them are the same recorded voice with another pitch and another size of head, both in
    /// semitones, so a new line is spoken once and then fits everybody. None of them is the recorded voice as it is.
    /// </summary>
    public readonly struct Voice
    {
        public string Id { get; }
        public float Pitch { get; }
        public float HeadSize { get; }
        private readonly float upTo;

        private Voice(string id, float upTo, float pitch, float headSize) { Id = id; this.upTo = upTo; Pitch = pitch; HeadSize = headSize; }

        public static readonly IReadOnlyList<Voice> All = new[]
        {
            new Voice("huge", .75f, -5, -4),
            new Voice("deep", .9f, -3, -2),
            new Voice("middle", 1.05f, -1.5f, 1.5f),
            new Voice("light", 1.2f, 3, 1.5f),
            new Voice("high", 1.32f, 6, 2.5f),
            new Voice("tiny", float.MaxValue, 8, 5)
        };

        /// <param name="pitch">As in <see cref="Appearance.voicePitch"/>: 1 is average, higher is lighter.</param>
        public static Voice For(float pitch)
        {
            foreach (Voice voice in All) if (pitch < voice.upTo) return voice;
            return All[All.Count - 1];
        }
    }
}
