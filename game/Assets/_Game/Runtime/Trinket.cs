using System;
using UnityEngine;

namespace Wayc.Game
{
    public enum TrinketKind { Blower, Lights, Music, Alarm, Squeeze, Rattle, Cover, Lid, Twist, Snow, Swing, Buzz, Comb, Click, Stretch, Tumble, Water }

    /// <summary>Anything with one simple trick.</summary>
    public sealed class Trinket : Gadget
    {
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor"), EmissionColor = Shader.PropertyToID("_EmissionColor");

        [SerializeField] private TrinketKind kind;
        [Tooltip("What moves: it shakes, is squeezed, swings open or turns.")]
        [SerializeField] private Transform part;
        [Tooltip("Blown out of it, or lit one after the other.")]
        [SerializeField] private Transform[] bits = new Transform[0];
        [Tooltip("Falls out of it, or flies off it.")]
        [SerializeField] private Bits loose;
        [Tooltip("How far it opens, in degrees.")]
        [SerializeField] private float opens = 150;
        [Tooltip("How far a button goes in.")]
        [SerializeField] private Vector3 pushed = new Vector3(0, 0, -.05f);
        private Vector3 home;
        private Vector3[] settled;
        private float angle, target, squeezed, litSince = -10;

        private void Awake()
        {
            if (part != null) home = part.localPosition;
            if (kind == TrinketKind.Snow) settled = System.Array.ConvertAll(bits, bit => bit.localPosition);
            if (kind == TrinketKind.Blower) foreach (Transform bit in bits) bit.gameObject.SetActive(false);
        }

        public override void Use(Sounds sounds)
        {
            IsOn = !IsOn;
            switch (kind)
            {
                case TrinketKind.Blower: Loop(sounds, Noise.Blow); break;
                case TrinketKind.Music: Loop(sounds, Noise.Music); break;
                case TrinketKind.Alarm: Loop(sounds, Noise.Ring); break;
                case TrinketKind.Lights: litSince = Time.time; sounds.Play(Noise.Beep); break;
                case TrinketKind.Squeeze: squeezed = 1; sounds.Play(Noise.Squeak); break;
                case TrinketKind.Rattle: squeezed = 1; sounds.Play(Noise.Rattle); break;
                case TrinketKind.Snow: squeezed = 1; sounds.Play(Noise.Clunk); break;
                case TrinketKind.Cover: case TrinketKind.Lid: target = IsOn ? opens : 0; sounds.Click(); break;
                case TrinketKind.Twist: target += 90; sounds.Play(Noise.Clunk); break;
                case TrinketKind.Swing: squeezed = 1; sounds.Play(Noise.Jingle); break;
                case TrinketKind.Buzz: Loop(sounds, Noise.Buzz); break;
                case TrinketKind.Comb: squeezed = 1; sounds.Play(Noise.Rustle); break;
                case TrinketKind.Click: squeezed = 1; sounds.Click(); break;
                case TrinketKind.Stretch: squeezed = 1; sounds.Play(Noise.Twang); break;
                case TrinketKind.Tumble: target = IsOn ? 180 : 0; sounds.Play(IsOn ? Noise.Pour : Noise.Clunk); break;
                case TrinketKind.Water: squeezed = 1; sounds.Play(Noise.Squirt); break;
            }
            if (loose != null && (kind != TrinketKind.Tumble || IsOn)) loose.Burst();
        }

        /// <summary>Put down, or taken away.</summary>
        public override void Stop(Sounds sounds)
        {
            base.Stop(sounds);
            sounds.Loop(null);
            if (kind is TrinketKind.Cover or TrinketKind.Lid or TrinketKind.Tumble) target = 0;
            if (loose != null) loose.Stop();
        }

        private void Loop(Sounds sounds, Noise noise) => sounds.Loop(IsOn ? noise : (Noise?)null);

        private void Update()
        {
            float t = Time.time;
            switch (kind)
            {
                case TrinketKind.Blower:
                    part.localPosition = home + (IsOn ? new Vector3(0, Mathf.Sin(t * 47), Mathf.Cos(t * 41)) * .008f : Vector3.zero);
                    for (int i = 0; i < bits.Length; i++)
                    {
                        bits[i].gameObject.SetActive(IsOn);
                        float along = Mathf.Repeat(t * 2.2f + (float)i / bits.Length, 1);
                        bits[i].localPosition = new Vector3(-along * 1.5f, Mathf.Sin(i * 2.4f) * (.08f + along * .2f), Mathf.Cos(i * 2.4f) * (.08f + along * .2f));
                        bits[i].localScale = Vector3.one * Mathf.Sin(along * Mathf.PI);
                    }
                    break;
                case TrinketKind.Music:
                case TrinketKind.Alarm:
                    bool ringing = kind == TrinketKind.Alarm ? t % 1 < .5f : true;
                    part.localPosition = home + (IsOn && ringing ? new Vector3(Mathf.Sin(t * 50), 0, Mathf.Cos(t * 43)) * (kind == TrinketKind.Alarm ? .025f : .008f) : Vector3.zero);
                    break;
                case TrinketKind.Lights:
                    // Counts up as if it was full, and then remembers.
                    float since = t - litSince;
                    for (int i = 0; i < bits.Length; i++)
                    {
                        bool lit = since < 1.8f ? since > i * .3f : i == 0 && t % 1 < .6f;
                        Paint(bits[i], !lit ? Palette.Shadow : since < 1.8f ? Palette.LiquidLamp : Palette.SodaRed, lit);
                    }
                    break;
                case TrinketKind.Squeeze:
                case TrinketKind.Rattle:
                    squeezed = Mathf.MoveTowards(squeezed, 0, Time.deltaTime * 3);
                    float press = Mathf.Sin(squeezed * Mathf.PI) * .16f;
                    part.localScale = new Vector3(1 + press, 1 - press, 1 + press);
                    break;
                case TrinketKind.Snow:
                    // Takes a while to settle, like the weather.
                    squeezed = Mathf.MoveTowards(squeezed, 0, Time.deltaTime * .25f);
                    for (int i = 0; i < bits.Length; i++)
                    {
                        float up = .04f + .32f * Mathf.Sin(i * 1.7f + t * .9f), around = i * 2.4f + t * (1.2f + i % 4 * .35f);
                        float out_ = .42f * Mathf.Sqrt(1 - up * up / .18f) * (.35f + .6f * Mathf.Repeat(i * .618f, 1));
                        var flying = new Vector3(Mathf.Cos(around) * out_, up, Mathf.Sin(around) * out_);
                        bits[i].localPosition = Vector3.Lerp(settled[i], flying, Mathf.SmoothStep(0, 1, squeezed * 2.2f - i % 5 * .2f));
                    }
                    break;
                case TrinketKind.Lid:
                    angle = Mathf.Lerp(angle, target, 1 - Mathf.Exp(-7 * Time.deltaTime));
                    part.localRotation = Quaternion.Euler(angle, 0, 0);
                    break;
                case TrinketKind.Cover:
                    angle = Mathf.Lerp(angle, target, 1 - Mathf.Exp(-8 * Time.deltaTime));
                    part.localRotation = Quaternion.Euler(0, 0, angle);
                    break;
                case TrinketKind.Swing:
                    // Every key at its own pace.
                    squeezed = Mathf.MoveTowards(squeezed, 0, Time.deltaTime * .8f);
                    for (int i = 0; i < bits.Length; i++) bits[i].localRotation = Quaternion.Euler(0, Mathf.Sin(t * (17 + i * 3.1f) + i) * squeezed * squeezed * 26, 0);
                    break;
                case TrinketKind.Buzz:
                    part.localPosition = home + (IsOn ? new Vector3(Mathf.Sin(t * 53), Mathf.Cos(t * 47), 0) * .008f : Vector3.zero);
                    break;
                case TrinketKind.Comb:
                    squeezed = Mathf.MoveTowards(squeezed, 0, Time.deltaTime * .7f);
                    part.localPosition = home + new Vector3(0, .2f, .35f) * (Mathf.Sin(squeezed * Mathf.PI * 4) * squeezed);
                    part.localRotation = Quaternion.Euler(Mathf.Cos(squeezed * Mathf.PI * 4) * squeezed * 22, 0, 0);
                    break;
                case TrinketKind.Click:
                    squeezed = Mathf.MoveTowards(squeezed, 0, Time.deltaTime * 6);
                    part.localPosition = home + pushed * Mathf.Sin(squeezed * Mathf.PI);
                    break;
                case TrinketKind.Stretch:
                    // Pulled out, let go, and never quite the same size again.
                    squeezed = Mathf.MoveTowards(squeezed, 0, Time.deltaTime * 1.1f);
                    float pull = squeezed > .7f ? Mathf.InverseLerp(1, .7f, squeezed) * .55f : Mathf.Cos((.7f - squeezed) * 60) * squeezed * squeezed * .5f;
                    part.localScale = new Vector3(1 + pull, 1, 1 - pull * .3f);
                    break;
                case TrinketKind.Tumble:
                    angle = Mathf.Lerp(angle, target, 1 - Mathf.Exp(-5 * Time.deltaTime));
                    part.localRotation = Quaternion.Euler(0, angle * .97f, IsOn ? Mathf.Sin(t * 19) * 4 * Mathf.Clamp01(1.6f - (t % 3)) : 0);
                    break;
                case TrinketKind.Water:
                    squeezed = Mathf.MoveTowards(squeezed, 0, Time.deltaTime * .9f);
                    part.localRotation = Quaternion.Euler(0, Mathf.Sin(t * 14) * squeezed * 5, 0);
                    break;
                case TrinketKind.Twist:
                    angle = Mathf.Lerp(angle, target, 1 - Mathf.Exp(-11 * Time.deltaTime));
                    part.localRotation = Quaternion.Euler(0, angle, 0);
                    break;
            }
        }

        private static void Paint(Transform bit, Color colour, bool glows)
        {
            var look = new MaterialPropertyBlock();
            look.SetColor(BaseColor, colour);
            look.SetColor(EmissionColor, glows ? colour.linear : Color.black);
            bit.GetComponent<Renderer>().SetPropertyBlock(look);
        }
    }
}
