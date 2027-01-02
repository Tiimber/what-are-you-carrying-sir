using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Wayc.Rules;

namespace Wayc.Game
{
    /// <summary>Every sound. Voices are clips made by the voice studio, everything else is calculated.</summary>
    public sealed class Sounds : MonoBehaviour
    {
        private const int Rate = 22050;
        private const string Voices = "Voices/";
        private readonly AudioClip[] noises = new AudioClip[System.Enum.GetValues(typeof(Noise)).Length];
        private readonly Dictionary<string, AudioClip[]> grunts = new Dictionary<string, AudioClip[]>();
        private readonly AudioSource[] crowd = new AudioSource[4];
        private string[] madeAccents;
        private AudioSource effects, officer, voice, loudspeaker, belt, gadget;
        private AudioClip click, thud, good, bad, chime, alarm, syllable;
        private float talkUntil, nextSyllable, pitch = 1;

        private void Awake()
        {
            effects = gameObject.AddComponent<AudioSource>();
            officer = gameObject.AddComponent<AudioSource>();
            voice = gameObject.AddComponent<AudioSource>();
            loudspeaker = gameObject.AddComponent<AudioSource>();
            belt = gameObject.AddComponent<AudioSource>();
            gadget = gameObject.AddComponent<AudioSource>();
            gadget.loop = true;
            for (int i = 0; i < crowd.Length; i++)
            {
                crowd[i] = gameObject.AddComponent<AudioSource>();
                crowd[i].volume = i == 3 ? .5f : .3f;
            }
            var noise = new System.Random(1);
            float Noise() => (float)noise.NextDouble() * 2 - 1;
            click = Make(-34, .05f, t => Wave(900 - 6000 * t, t) * Fade(t, .05f) * .4f);
            thud = Make(-29, .22f, t => (Wave(110 - 200 * t, t) + Noise() * .25f) * Fade(t, .22f) * .7f);
            good = Make(-32, .28f, t => Wave(t < .1f ? 660 : 880, t) * Fade(t, .28f) * .3f);
            bad = Make(-32, .4f, t => Mathf.Sign(Wave(t < .18f ? 190 : 140, t)) * Fade(t, .4f) * .13f);
            chime = Make(-27, 1.5f, t => (Wave(659, t) * Fade(t, .8f) + (t > .45f ? Wave(523, t) * Fade(t - .45f, 1.05f) : 0)) * .3f);
            alarm = Make(-28, 1.2f, t => Wave(t % .4f < .2f ? 740 : 560, t) * .16f * Fade(t, 1.4f));
            syllable = Make(-26, .1f, t => (Wave(170, t) + .5f * Wave(340, t) + .3f * Wave(850, t)) * Mathf.Sin(Mathf.PI * t / .1f) * .22f);
            noises[(int)Game.Noise.Jump] = Make(-34, .14f, t => Mathf.Sign(Wave(300 + 1500 * t, t)) * Fade(t, .14f) * .12f);
            noises[(int)Game.Noise.Lose] = Make(-33, .6f, t => Mathf.Sign(Wave(t < .2f ? 330 : t < .4f ? 262 : 196, t)) * Fade(t % .2f, .22f) * .13f);
            noises[(int)Game.Noise.Scream] = Make(-28, .9f, t => Mathf.Sign(Wave(620, t + .004f * Mathf.Sin(t * 55))) * Mathf.Clamp01(t * 12) * Fade(t, 1.4f) * .2f);
            noises[(int)Game.Noise.Shutter] = Make(-32, .16f, t => Noise() * (t < .03f || t > .09f ? Fade(t % .09f, .05f) : 0) * .5f);
            noises[(int)Game.Noise.Squeak] = Make(-33, .26f, t => Wave(1150, t + .0009f * Mathf.Sin(t * 24)) * Mathf.Sin(Mathf.PI * t / .26f) * .3f);
            noises[(int)Game.Noise.Rattle] = Make(-32, .4f, t => Noise() * Fade(t % .067f, .05f) * .35f);
            noises[(int)Game.Noise.Clunk] = Make(-32, .09f, t => (Wave(240, t) + Noise() * .4f) * Fade(t, .09f) * .4f);
            noises[(int)Game.Noise.Beep] = Make(-34, .09f, t => Mathf.Sign(Wave(880, t)) * Fade(t, .09f) * .12f);
            noises[(int)Game.Noise.Printer] = Make(-36, .7f, t => (Mathf.Sign(Wave(t % .12f < .06f ? 410 : 460, t)) * .05f + Noise() * .1f) * Mathf.Clamp01((.7f - t) * 12) * Mathf.Clamp01(t * 40));
            noises[(int)Game.Noise.Warning] = Make(-32, .5f, t => t % .18f < .1f ? Wave(1320, t) * .16f * Fade(t % .18f, .2f) : 0);
            // Soft noise: every sample is mostly the one before it.
            float soft = 0;
            float Hush(float dull) => soft = Mathf.Lerp(Noise(), soft, dull);
            noises[(int)Game.Noise.Rustle] = Make(-36, .45f, t => Hush(.55f) * (.5f + .5f * Wave(7.3f, t + .03f * Wave(3, t))) * Mathf.Sin(Mathf.PI * t / .45f) * .5f);
            noises[(int)Game.Noise.Crunch] = Make(-32, .5f, t => Noise() * (Noise() > .2f ? 1 : .2f) * Fade(t % .13f, .11f) * (1 - t) * .45f);
            // Three soft bites with the mouth closed, each a little smaller than the one before.
            noises[(int)Game.Noise.Munch] = Make(-35, .78f, t => (Hush(.9f) * 1.2f + Wave(95, t) * .1f) * Mathf.Pow(Mathf.Sin(Mathf.PI * (t % .26f) / .26f), 2) * (1 - t * .7f));
            noises[(int)Game.Noise.Squirt] = Make(-32, .38f, t => (Hush(.35f) * .5f + Wave(190 + 500 * t, t) * .12f) * Mathf.Sin(Mathf.PI * t / .38f) * .6f);
            noises[(int)Game.Noise.Spray] = Make(-34, .8f, t => Noise() * Mathf.Clamp01(t * 30) * Mathf.Clamp01((.8f - t) * 7) * .22f);
            noises[(int)Game.Noise.Fizz] = Make(-32, .9f, t => Noise() * (Noise() > .55f ? 1 : .15f) * Fade(t, .9f) * .35f);
            noises[(int)Game.Noise.Burst] = Make(-25, 1.5f, t => (Wave(120 - 50 * t, t) * Fade(t, .2f) + Noise() * (.6f + .4f * Noise()) * Fade(t, 1.5f) * .6f) * .8f);
            noises[(int)Game.Noise.Whoosh] = Make(-33, .4f, t => Hush(.75f) * Mathf.Sin(Mathf.PI * Mathf.Sqrt(t / .4f)) * 1.1f);
            noises[(int)Game.Noise.Jingle] = Make(-32, .8f, t => (Wave(2637, t) * Fade(t % .11f, .1f) + Wave(3520, t) * Fade((t + .05f) % .17f, .15f) + Wave(4186, t) * Fade((t + .02f) % .23f, .12f)) * (1 - t / .8f) * .13f);
            noises[(int)Game.Noise.Twang] = Make(-32, .6f, t => t < .22f ? Hush(.8f) * t * .8f : (Wave(170, t + .002f * Wave(21, t)) + .5f * Wave(340, t)) * Fade(t - .22f, .38f) * .5f);
            noises[(int)Game.Noise.Pour] = Make(-35, 1.6f, t => Noise() * (Noise() > 0 ? 1 : .3f) * Mathf.Clamp01(t * 5) * Mathf.Clamp01((1.6f - t) * 1.6f) * .2f);
            noises[(int)Game.Noise.Crack] = Make(-32, .5f, t => t < .24f ? 0 : Noise() * Fade(t - .24f, .09f) * .9f);
            noises[(int)Game.Noise.Sneeze] = Make(-28, .75f, t => t < .42f ? Wave(430 + 420 * t, t) * .1f * Mathf.Sin(Mathf.PI * t / .42f) : (Noise() * .5f + Wave(620 - 900 * (t - .42f), t) * .2f) * Fade(t - .42f, .33f));
            noises[(int)Game.Noise.Snip] = Make(-32, .16f, t => (Wave(2900, t) + Noise()) * Fade(t % .08f, .035f) * .3f);
            noises[(int)Game.Noise.Gulp] = Make(-32, .95f, t => Wave(150 + 420 * (t % .32f), t % .32f) * Mathf.Sin(Mathf.PI * Mathf.Min(1, t % .32f / .15f)) * (t % .32f < .15f ? .3f : 0) + Hush(.8f) * .03f);
            noises[(int)Game.Noise.Buzz] = Make(-36, 1, t => (Mathf.Sign(Wave(110, t)) * .07f + Wave(220, t) * .07f + Wave(1210, t) * .012f));
            noises[(int)Game.Noise.Blow] = Make(-34, 1, t => (Noise() * .22f + Wave(210, t) * .1f + Wave(420, t) * .05f) * .8f);
            // Heard from outside the headphones, where it is always the same song.
            var song = new[] { 523, 0, 523, 659, 784, 659, 523, 392 };
            noises[(int)Game.Noise.Music] = Make(-38, 2, t => (Mathf.Sign(Wave(song[(int)(t * 4) % 8], t)) * .05f * Fade(t % .25f, .25f)) + Noise() * .07f * Fade(t % .25f, .06f));
            noises[(int)Game.Noise.Ring] = Make(-32, 1, t => t < .5f ? Mathf.Sign(Wave(1950, t)) * (t % .125f < .07f ? .11f : 0) : 0);
            // A whole number of waves, so the loop has no seam.
            belt.clip = Make(-32, 1, t => (Wave(55, t) + .4f * Wave(110, t) + .2f * Wave(331, t)) * (.8f + .2f * Wave(12, t)) * .3f);
            belt.loop = true;
            belt.volume = 0;
            belt.Play();
        }

        public void Play(Noise noise) => effects.PlayOneShot(noises[(int)noise]);

        /// <summary>Keeps making a noise. Null is silence.</summary>
        public void Loop(Noise? noise)
        {
            gadget.Stop();
            if (!noise.HasValue) return;
            gadget.clip = noises[(int)noise.Value];
            gadget.Play();
        }

        public void Click() => effects.PlayOneShot(click);
        public void Thud() => effects.PlayOneShot(thud);
        public void Good() => effects.PlayOneShot(good);
        public void Bad() => effects.PlayOneShot(bad);
        public void Chime() => effects.PlayOneShot(chime);
        public void Alarm() => effects.PlayOneShot(alarm);

        /// <summary>Says a line in someone's voice, or mumbles it when it has not been recorded.</summary>
        /// <returns>For how many seconds the mouth moves.</returns>
        public float Speak(string text, Person who, float readingTime)
        {
            voice.Stop();
            talkUntil = 0;
            float voicePitch = who.Appearance.voicePitch;
            string line = SpokenLine.IdOf(text);
            AudioClip clip = Accent.Of(who.Country) is { } accent && IsMade(accent) ? Resources.Load<AudioClip>($"{Voices}{accent.VoiceOf(who.Woman)}/{line}") : null;
            if (clip == null) clip = Resources.Load<AudioClip>($"{Voices}{Voice.For(voicePitch).Id}/{line}");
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

        /// <summary>An accent is used when nearly all of its lines are made, or people would change voices halfway through.</summary>
        private bool IsMade(Accent accent) => (madeAccents ??= Resources.Load<TextAsset>(Voices + "accents") is { } list && list != null ? list.text.Split('\n') : Array.Empty<string>()).Contains(accent.Id);

        /// <summary>One of <see cref="Voice.Officers"/>.</summary>
        public string Officer { get; set; } = Voice.Officers[0];

        /// <summary>The officer makes a noise. Nothing is heard, and false returned, when it has not been recorded.</summary>
        public bool Mutter(Grunt grunt)
        {
            if (officer.isPlaying) return false;
            AudioClip clip = Any(Officer, grunt);
            if (clip == null) clip = Any(Voice.Officers[0], grunt);      // the other one has not been made yet
            if (clip == null) return false;
            officer.pitch = UnityEngine.Random.Range(.96f, 1.04f);
            officer.volume = .6f;
            officer.clip = clip;
            officer.Play();
            return true;
        }

        /// <summary>A passenger makes one.</summary>
        /// <returns>For how long, or 0 when there is none.</returns>
        public float React(Grunt grunt, string who)
        {
            if (Any(who, grunt) is not { } clip) return 0;
            voice.pitch = 1;
            voice.PlayOneShot(clip, .7f);
            return clip.length;
        }

        /// <summary>Several people in the queue, not quite at the same time and from further away.</summary>
        public void Murmur(Grunt grunt, int people)
        {
            for (int i = 0; i < Mathf.Min(people, 3); i++)
            {
                if (Any(Voice.All[UnityEngine.Random.Range(0, Voice.All.Count)].Id, grunt) is not { } clip) continue;
                crowd[i].clip = clip;
                crowd[i].PlayDelayed(i * UnityEngine.Random.Range(.08f, .3f));
            }
        }

        /// <summary>One of them says something. Only heard when it has been recorded.</summary>
        public void Heckle(string text)
        {
            var clip = Resources.Load<AudioClip>($"{Voices}{Voice.All[UnityEngine.Random.Range(0, Voice.All.Count)].Id}/{SpokenLine.IdOf(text)}");
            if (clip == null) return;
            crowd[3].clip = clip;
            crowd[3].PlayDelayed(.7f);
        }

        private AudioClip Any(string who, Grunt grunt)
        {
            string path = $"{Voices}{who}/{SpokenLine.IdOf(grunt)}";
            if (!grunts.TryGetValue(path, out AudioClip[] all))
            {
                var found = new List<AudioClip>();
                while (Resources.Load<AudioClip>($"{path}-{found.Count + 1}") is { } clip && clip != null) found.Add(clip);
                grunts[path] = all = found.ToArray();
            }
            return all.Length == 0 ? null : all[UnityEngine.Random.Range(0, all.Length)];
        }

        private float announceFrom, announceUntil, nextCrackle;

        /// <summary>Chimes and reads an announcement.</summary>
        /// <returns>How long it takes. What has not been recorded is mumbled, like at any airport.</returns>
        public float Announce(string text)
        {
            Chime();
            var clip = Resources.Load<AudioClip>($"{Voices}loudspeaker/{SpokenLine.IdOf(text)}");
            if (clip == null)
            {
                float seconds = Hud.ReadingTime(text);
                announceFrom = Time.time + 1.1f;
                announceUntil = announceFrom + seconds;
                return seconds + 1.1f;
            }
            loudspeaker.pitch = 1;
            loudspeaker.clip = clip;
            loudspeaker.PlayDelayed(1.1f);
            return clip.length + 1.1f;
        }

        /// <summary>Everything but the clicks, which menus need too.</summary>
        public void Pause(bool pause)
        {
            foreach (AudioSource source in new[] { officer, voice, loudspeaker, belt, gadget }.Concat(crowd))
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
            if (Time.time > announceFrom && Time.time < announceUntil && Time.time > nextCrackle)
            {
                nextCrackle = Time.time + UnityEngine.Random.Range(.12f, .2f);
                loudspeaker.pitch = UnityEngine.Random.Range(.8f, 1);
                loudspeaker.PlayOneShot(syllable);
            }
            if (Time.time > talkUntil || Time.time < nextSyllable) return;
            nextSyllable = Time.time + UnityEngine.Random.Range(.09f, .19f);
            voice.pitch = pitch * UnityEngine.Random.Range(.85f, 1.25f);
            voice.PlayOneShot(syllable);
        }

        private static float Wave(float frequency, float time) => Mathf.Sin(2 * Mathf.PI * frequency * time);
        private static float Fade(float time, float length) => Mathf.Clamp01(time * 200) * Mathf.Pow(Mathf.Clamp01(1 - time / length), 2);

        /// <param name="loud">In dB, as <see cref="Loudness"/> has it. Voices are at -19, so this is well below.</param>
        private static AudioClip Make(float loud, float seconds, Func<float, float> sample)
        {
            var data = new float[Mathf.RoundToInt(seconds * Rate)];
            for (int i = 0; i < data.Length; i++) data[i] = sample((float)i / Rate);
            Loudness.Level(data, Rate, loud);
            AudioClip clip = AudioClip.Create("Calculated", data.Length, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
