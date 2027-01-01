using UnityEngine;

namespace Wayc.Game
{
    /// <summary>Something comes out of it when you press. It always lands on something.</summary>
    public sealed class Squirter : Gadget
    {
        [SerializeField] private Bits bits;
        [Tooltip("What is pressed together.")]
        [SerializeField] private Transform body;
        [SerializeField] private Noise noise = Noise.Squirt;
        [SerializeField] private Effect lands = Effect.Stain;
        [Tooltip("How long it takes to land.")]
        [SerializeField] private float after = .5f;
        [Tooltip("For the colour of the stain.")]
        [SerializeField] private Renderer colour;
        private float pressed, due = -1;

        public Material Colour => colour != null ? colour.sharedMaterial : null;

        public override void Use(Sounds sounds)
        {
            IsOn = !IsOn;
            pressed = 1;
            due = after;
            bits.Burst();
            sounds.Play(noise);
        }

        private void Update()
        {
            pressed = Mathf.MoveTowards(pressed, 0, Time.deltaTime * 2.5f);
            float press = Mathf.Sin(pressed * Mathf.PI) * .22f;
            body.localScale = new Vector3(1 + press * .5f, 1 - press, 1);
            if (due < 0) return;
            due -= Time.deltaTime;
            if (due < 0) Cause(lands);
        }
    }
}
