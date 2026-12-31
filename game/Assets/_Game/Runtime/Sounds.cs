using System;
using UnityEngine;
using Wayc.Rules;

namespace Wayc.Game
{
    /// <summary>Every sound. Voices are clips made by the voice studio, everything else is calculated.</summary>
    public sealed class Sounds : MonoBehaviour
    {
        private const int Rate = 22050;
        private const string Voices = "Voices/";
        private AudioSource effects, voice, loudspeaker, belt;
        private AudioClip click, thud, good, bad, chime, alarm, syllable;
        private float talkUntil, nextSyllable, pitch = 1;

        private void Awake()
        {
            effects = gameObject.AddComponent<AudioSource>();
            voice = gameObject.AddComponent<AudioSource>();
            loudspeaker = gameObject.AddComponent<AudioSource>();
            belt = gameObject.AddComponent<AudioSource>();
            var noise = new System.Random(1);
            float Noise() => (float)noise.NextDouble() * 2 - 1;
            click = Make(.05f, t => Wave(900 - 6000 * t, t) * Fade(t, .05f) * .4f);
            thud = Make(.22f, t => (Wave(110 - 200 * t, t) + Noise() * .25f) * Fade(t, .22f) * .7f);
            good = Make(.28f, t => Wave(t < .1f ? 660 : 880, t) * Fade(t, .28f) * .3f);
            bad = Make(.4f, t => Mathf.Sign(Wave(t < .18f ? 190 : 140, t)) * Fade(t, .4f) * .13f);
            chime = Make(1.5f, t => (Wave(659, t) * Fade(t, .8f) + (t > .45f ? Wave(523, t) * Fade(t - .45f, 1.05f) : 0)) * .3f);
            alarm = Make(1.2f, t => Wave(t % .4f < .2f ? 740 : 560, t) * .16f * Fade(t, 1.4f));
            syllable = Make(.1f, t => (Wave(170, t) + .5f * Wave(340, t) + .3f * Wave(850, t)) * Mathf.Sin(Mathf.PI * t / .1f) * .22f);
            // A whole number of waves, so the loop has no seam.
            belt.clip = Make(1, t => (Wave(55, t) + .4f * Wave(110, t) + .2f * Wave(331, t)) * (.8f + .2f * Wave(12, t)) * .3f);
            belt.loop = true;
            belt.volume = 0;
            belt.Play();
        }

        public void Click() => effects.PlayOneShot(click);
        public void Thud() => effects.PlayOneShot(thud);
        public void Good() => effects.PlayOneShot(good);
        public void Bad() => effects.PlayOneShot(bad);
        public void Chime() => effects.PlayOneShot(chime);
        public void Alarm() => effects.PlayOneShot(alarm);

        /// <summary>Says a line in someone's voice, or mumbles it when it has not been recorded.</summary>
        /// <returns>For how many seconds the mouth moves.</returns>
        public float Speak(string text, float voicePitch, float readingTime)
        {
            voice.Stop();
            talkUntil = 0;
            var clip = Resources.Load<AudioClip>($"{Voices}{Voice.For(voicePitch).Id}/{SpokenLine.IdOf(text)}");
            if (clip != null)
            {
                voice.pitch = 1;
                voice.PlayOneShot(clip);
                return clip.length;
            }
            float seconds = readingTime * .7f;
            talkUntil = Time.time + seconds;
            pitch = voicePitch;
            return seconds;
        }

        /// <summary>Chimes and reads an announcement.</summary>
        /// <returns>How long it takes, or 0 when there is only the chime.</returns>
        public float Announce(string text)
        {
            Chime();
            var clip = Resources.Load<AudioClip>($"{Voices}loudspeaker/{SpokenLine.IdOf(text)}");
            if (clip == null) return 0;
            loudspeaker.clip = clip;
            loudspeaker.PlayDelayed(1.1f);
            return clip.length + 1.1f;
        }

        /// <summary>Everything but the clicks, which menus need too.</summary>
        public void Pause(bool pause)
        {
            foreach (AudioSource source in new[] { voice, loudspeaker, belt })
                if (pause) source.Pause(); else source.UnPause();
        }

        /// <param name="speed">0 is still, 1 is full speed.</param>
        public void Hum(float speed)
        {
            belt.volume = Mathf.Lerp(belt.volume, Mathf.Clamp01(speed) * .5f, 1 - Mathf.Exp(-12 * Time.deltaTime));
            belt.pitch = .7f + .35f * Mathf.Clamp01(speed);
        }

        private void Update()
        {
            if (Time.time > talkUntil || Time.time < nextSyllable) return;
            nextSyllable = Time.time + UnityEngine.Random.Range(.09f, .19f);
            voice.pitch = pitch * UnityEngine.Random.Range(.85f, 1.25f);
            voice.PlayOneShot(syllable);
        }

        private static float Wave(float frequency, float time) => Mathf.Sin(2 * Mathf.PI * frequency * time);
        private static float Fade(float time, float length) => Mathf.Clamp01(time * 200) * Mathf.Pow(Mathf.Clamp01(1 - time / length), 2);

        private static AudioClip Make(float seconds, Func<float, float> sample)
        {
            var data = new float[Mathf.RoundToInt(seconds * Rate)];
            for (int i = 0; i < data.Length; i++) data[i] = sample((float)i / Rate);
            AudioClip clip = AudioClip.Create("Calculated", data.Length, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
