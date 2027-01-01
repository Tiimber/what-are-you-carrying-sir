using System.Collections.Generic;

namespace Wayc.Rules
{
    /// <summary>
    /// A passenger voice. Every line is acted by one person and converted to somebody else's voice, so the timing and the
    /// temper are kept but nobody hears who it was. Noises without any voice in them are disguised with
    /// another pitch and another size of head instead, both in semitones.
    /// Women speak in alto or soprano, and men in the ones below.
    /// </summary>
    public readonly struct Voice
    {
        /// <summary>The officer never says a word, but makes noises. There are two to choose from, and it is the same one for a whole shift.</summary>
        public static readonly IReadOnlyList<string> Officers = new[] { "officer", "officer-2" };

        public string Id { get; }
        /// <summary>Whose voice it is converted to: a speaker in the VCTK corpus (see CREDITS.md).</summary>
        public string Speaker { get; }
        /// <summary>How much lighter than the speaker, in semitones.</summary>
        public float Tune { get; }
        public float Pitch { get; }
        public float HeadSize { get; }
        private readonly float upTo;

        private Voice(string id, float upTo, string speaker, float tune, float pitch, float headSize)
        { Id = id; this.upTo = upTo; Speaker = speaker; Tune = tune; Pitch = pitch; HeadSize = headSize; }

        public static readonly IReadOnlyList<Voice> All = new[]
        {
            new Voice("huge", .75f, "p347", -3, -6.5f, -4.5f),
            new Voice("deep", .9f, "p334", -1.5f, -5, -4),
            new Voice("middle", 1.01f, "p232", 0, -4, 3),
            new Voice("light", 1.04f, "p245", 1, 4, 5),
            new Voice("alto", 1.22f, "p336", 0, 8.5f, 2.8f),
            new Voice("soprano", 1.42f, "p294", 1, 10.5f, 3.4f),
            new Voice("tiny", float.MaxValue, "p294", 4, 8, 5)
        };

        /// <param name="pitch">As in <see cref="Appearance.voicePitch"/>: 1 is average, higher is lighter.</param>
        public static Voice For(float pitch)
        {
            foreach (Voice voice in All) if (pitch < voice.upTo) return voice;
            return All[All.Count - 1];
        }
    }
}
