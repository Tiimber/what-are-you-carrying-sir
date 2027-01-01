using UnityEngine;

namespace Wayc.Game
{
    /// <summary>Tested by the officer, one mouthful at a time. What is left in it changes nothing: it is still the bottle it was.</summary>
    public sealed class Drink : Gadget
    {
        [Tooltip("What is put to the lips.")]
        [SerializeField] private Transform vessel;
        [SerializeField] private int mouthfuls = 4;
        [Tooltip("A cup that has to be taken off and filled first. Where it is then, and how it is turned.")]
        [SerializeField] private bool poured;
        [SerializeField] private Vector3 filledAt, filledTurn;
        [Tooltip("How it moves towards your mouth.")]
        [SerializeField] private Vector3 lift = new Vector3(0, .7f, .35f), tip = new Vector3(-75, 0, 0);
        [Tooltip("Keeps you awake for a week.")]
        [SerializeField] private bool strong;
        [Tooltip("Gives way when it is empty.")]
        [SerializeField] private float crumples;
        private Vector3 home;
        private Quaternion upright;
        private float tipped, filled, crumpled;
        private bool full;

        private void Awake() { home = vessel.localPosition; upright = vessel.localRotation; }

        public override void Use(Sounds sounds)
        {
            if (poured && !full)
            {
                full = IsOn = true;
                sounds.Play(Noise.Pour);
                return;
            }
            IsOn = false;
            if (mouthfuls == 0) { sounds.Play(crumples > 0 ? Noise.Crunch : Noise.Clunk); crumpled = Mathf.Min(1, crumpled + .25f); return; }
            mouthfuls--;
            tipped = 1;
            Cause(mouthfuls > 0 ? strong ? Effect.Sipped : Effect.Drunk : strong ? Effect.Wired : Effect.Emptied);
        }

        private void Update()
        {
            tipped = Mathf.MoveTowards(tipped, 0, Time.deltaTime / 1.1f);
            filled = Mathf.MoveTowards(filled, full ? 1 : 0, Time.deltaTime * 2);
            if (mouthfuls == 0 && tipped <= 0) crumpled = Mathf.Max(crumpled, Mathf.MoveTowards(crumpled, .4f, Time.deltaTime));
            float up = Mathf.SmoothStep(0, 1, Mathf.Sin(tipped * Mathf.PI) * 1.4f), aside = Mathf.SmoothStep(0, 1, filled);
            vessel.SetLocalPositionAndRotation(home + filledAt * aside + lift * up, Quaternion.Euler(tip * up) * Quaternion.Slerp(Quaternion.identity, Quaternion.Euler(filledTurn), aside) * upright);
            float give = crumples * crumpled;
            vessel.localScale = new Vector3(1 + give * .3f, 1 - give, 1 - give * .5f);
        }
    }
}
