using System;
using UnityEngine;

namespace Wayc.Game
{
    public enum GadgetKind { Blower, Lights, Music, Alarm, Squeeze, Rattle, Cover, Twist, Snow }

    /// <summary>Something without a screen that does something when you tap it in your hand.</summary>
    public sealed class Gadget : MonoBehaviour
    {
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor"), EmissionColor = Shader.PropertyToID("_EmissionColor");

        [SerializeField] private GadgetKind kind;
        [Tooltip("What moves: it shakes, is squeezed, swings open or turns.")]
        [SerializeField] private Transform part;
        [Tooltip("Blown out of it, or lit one after the other.")]
        [SerializeField] private Transform[] bits = new Transform[0];
        private Vector3 home;
        private float angle, target, squeezed, litSince = -10;

        public bool IsOn { get; private set; }

        private void Awake()
        {
            if (part != null) home = part.localPosition;
            if (kind == GadgetKind.Blower) foreach (Transform bit in bits) bit.gameObject.SetActive(false);
        }

        public void Use(Sounds sounds)
        {
            IsOn = !IsOn;
            switch (kind)
            {
                case GadgetKind.Blower: Loop(sounds, Noise.Blow); break;
                case GadgetKind.Music: Loop(sounds, Noise.Music); break;
                case GadgetKind.Alarm: Loop(sounds, Noise.Ring); break;
                case GadgetKind.Lights: litSince = Time.time; sounds.Play(Noise.Beep); break;
                case GadgetKind.Squeeze: squeezed = 1; sounds.Play(Noise.Squeak); break;
                case GadgetKind.Rattle: squeezed = 1; sounds.Play(Noise.Rattle); break;
                case GadgetKind.Snow: squeezed = 1; sounds.Play(Noise.Clunk); break;
                case GadgetKind.Cover: target = IsOn ? 150 : 0; sounds.Click(); break;
                case GadgetKind.Twist: target += 90; sounds.Play(Noise.Clunk); break;
            }
        }

        /// <summary>Put down, or taken away.</summary>
        public void Stop(Sounds sounds)
        {
            IsOn = false;
            sounds.Loop(null);
            if (kind == GadgetKind.Cover) target = 0;
        }

        private void Loop(Sounds sounds, Noise noise) => sounds.Loop(IsOn ? noise : (Noise?)null);

        private void Update()
        {
            float t = Time.time;
            switch (kind)
            {
                case GadgetKind.Blower:
                    part.localPosition = home + (IsOn ? new Vector3(0, Mathf.Sin(t * 90), Mathf.Cos(t * 77)) * .012f : Vector3.zero);
                    for (int i = 0; i < bits.Length; i++)
                    {
                        bits[i].gameObject.SetActive(IsOn);
                        float along = Mathf.Repeat(t * 2.2f + (float)i / bits.Length, 1);
                        bits[i].localPosition = new Vector3(-along * 1.5f, Mathf.Sin(i * 2.4f) * (.08f + along * .2f), Mathf.Cos(i * 2.4f) * (.08f + along * .2f));
                        bits[i].localScale = Vector3.one * Mathf.Sin(along * Mathf.PI);
                    }
                    break;
                case GadgetKind.Music:
                case GadgetKind.Alarm:
                    bool ringing = kind == GadgetKind.Alarm ? t % 1 < .5f : true;
                    part.localPosition = home + (IsOn && ringing ? new Vector3(Mathf.Sin(t * 70), 0, Mathf.Cos(t * 61)) * (kind == GadgetKind.Alarm ? .025f : .008f) : Vector3.zero);
                    break;
                case GadgetKind.Lights:
                    // Counts up as if it was full, and then remembers.
                    float since = t - litSince;
                    for (int i = 0; i < bits.Length; i++)
                    {
                        bool lit = since < 1.8f ? since > i * .3f : i == 0 && t % 1 < .6f;
                        Paint(bits[i], !lit ? Palette.Shadow : since < 1.8f ? Palette.LiquidLamp : Palette.SodaRed, lit);
                    }
                    break;
                case GadgetKind.Squeeze:
                case GadgetKind.Rattle:
                    squeezed = Mathf.MoveTowards(squeezed, 0, Time.deltaTime * 3);
                    float press = Mathf.Sin(squeezed * Mathf.PI) * .16f;
                    part.localScale = new Vector3(1 + press, 1 - press, 1 + press);
                    break;
                case GadgetKind.Snow:
                    // Takes a while to settle, like the weather.
                    squeezed = Mathf.MoveTowards(squeezed, 0, Time.deltaTime * .25f);
                    part.Rotate(squeezed * 160 * Time.deltaTime, squeezed * 420 * Time.deltaTime, 0);
                    break;
                case GadgetKind.Cover:
                    angle = Mathf.Lerp(angle, target, 1 - Mathf.Exp(-8 * Time.deltaTime));
                    part.localRotation = Quaternion.Euler(0, 0, angle);
                    break;
                case GadgetKind.Twist:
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
