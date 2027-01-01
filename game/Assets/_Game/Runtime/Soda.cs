using UnityEngine;

namespace Wayc.Game
{
    /// <summary>Remembers every shake.</summary>
    public sealed class Soda : Gadget
    {
        private const int Patience = 3;

        [SerializeField] private Transform can;
        [SerializeField] private Bits bubbles, fountain;
        private int shakes;
        private float shaking;
        private Vector3 home;

        private void Awake() => home = can.localPosition;

        public override void Use(Sounds sounds)
        {
            IsOn = shakes < Patience;
            if (shakes > Patience) { sounds.Play(Noise.Clunk); return; }
            shakes++;
            shaking = 1;
            if (shakes <= Patience) { sounds.Play(Noise.Fizz); bubbles.Burst(shakes * .5f); return; }
            sounds.Play(Noise.Burst);
            fountain.Burst();
            Cause(Effect.Splash);
        }

        private void Update()
        {
            shaking = Mathf.MoveTowards(shaking, 0, Time.deltaTime * 1.6f);
            // Trembles by itself once it has had enough.
            float tremble = shaking * .1f + (shakes == Patience ? .012f : 0), t = Time.time;
            can.localPosition = home + new Vector3(Mathf.Sin(t * 41), Mathf.Sin(t * 53), Mathf.Cos(t * 47)) * tremble;
        }
    }
}
