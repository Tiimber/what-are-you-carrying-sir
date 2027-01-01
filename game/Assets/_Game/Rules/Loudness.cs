using System;

namespace Wayc.Rules
{
    /// <summary>How loud a sound is to a person. Speech from the voice studio is at -19 dB, and nothing may drown it.</summary>
    public static class Loudness
    {
        /// <summary>The loudest tenth of a second, in dB. Ears hear hiss and squeaks better than rumble.</summary>
        public static float Of(float[] sound, int rate)
        {
            int window = Math.Max(1, rate / 10);
            float lowKeep = (float)Math.Exp(-2 * Math.PI * 90 / rate), highKeep = (float)Math.Exp(-2 * Math.PI * 1500 / rate), rumble = 0, dull = 0;
            double sum = 0, top = 0;
            var heard = new double[window];
            for (int i = 0; i < sound.Length; i++)
            {
                rumble += (1 - lowKeep) * (sound[i] - rumble);
                float clear = sound[i] - rumble;
                dull += (1 - highKeep) * (clear - dull);
                double now = clear + .6 * (clear - dull);
                int at = i % window;
                sum -= heard[at];
                sum += heard[at] = now * now;
                top = Math.Max(top, sum);
            }
            return (float)(10 * Math.Log10(top / window + 1e-10));
        }

        /// <summary>Makes it exactly that loud, unless its peaks would be cut.</summary>
        public static void Level(float[] sound, int rate, float wanted)
        {
            float by = (float)Math.Pow(10, (wanted - Of(sound, rate)) / 20), peak = 0;
            foreach (float s in sound) peak = Math.Max(peak, Math.Abs(s));
            by = Math.Min(by, .8f / Math.Max(peak, 1e-6f));
            for (int i = 0; i < sound.Length; i++) sound[i] *= by;
        }
    }
}
