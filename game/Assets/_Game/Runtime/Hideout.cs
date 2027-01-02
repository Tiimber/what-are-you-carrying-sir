using System;
using System.Linq;
using UnityEngine;
using Wayc.Rules;

namespace Wayc.Game
{
    /// <summary>Something that opens where it should not, with something in it that should not be there. The machine has seen it all along.</summary>
    public sealed class Hideout : Gadget
    {
        [Serializable]
        public struct Content
        {
            public GameObject thing;
            public Threat kind;
            [Tooltip("As in: trainers, with this.")]
            public string name;
            public bool alive;
            [Tooltip("What its owner says it is, which is the same for two things that look the same.")]
            public Threat looks;
            [Tooltip("What the analyser says about it.")]
            [TextArea] public string report;
            [Tooltip("Looks just like something forbidden, so it is only there where it can be tested.")]
            public bool onlyTested;
        }

        [SerializeField] private Transform hatch;
        [SerializeField] private Vector3 openTurn, openShift;
        [SerializeField] private Content[] contents;
        [Tooltip("Where it ends up when it has been found.")]
        [SerializeField] private Vector3 outside;
        [SerializeField] private float sizeInside = .7f, sizeOutside = 1.2f;
        [SerializeField] private Bounds opened;
        [Tooltip("Lies flat under everything else in a bag.")]
        [SerializeField] private bool lining;
        private Vector3 hatchHome, inside;
        private Quaternion hatchTurn, thingTurn;
        private float open, out_, age;
        private int chosen = -1;

        public bool IsLining => lining;
        public int Choices => contents.Length;
        /// <summary>Everything that can be in it.</summary>
        /// <param name="tested">Whether there is anything to test it with.</param>
        public int[] Possible(bool tested) => Enumerable.Range(0, contents.Length).Where(i => tested || !contents[i].onlyTested).ToArray();
        /// <summary>Null when it is empty.</summary>
        public Content? Inside => chosen < 0 ? (Content?)null : contents[chosen];
        public override Bounds? Spread => IsOn ? opened : (Bounds?)null;

        private void Awake()
        {
            hatchHome = hatch.localPosition;
            hatchTurn = hatch.localRotation;
        }

        /// <param name="which">-1 leaves it empty.</param>
        public void Hide(int which)
        {
            chosen = which;
            // Two of them may be the same thing.
            foreach (Content content in contents) content.thing.SetActive(false);
            if (which < 0) return;
            contents[which].thing.SetActive(true);
            inside = contents[which].thing.transform.localPosition;
            thingTurn = contents[which].thing.transform.localRotation;
            contents[which].thing.transform.localScale = Vector3.one * sizeInside;
        }

        public override void Use(Sounds sounds)
        {
            IsOn = !IsOn;
            age = 0;
            sounds.Play(!IsOn ? Noise.Clunk : Inside?.alive == true ? Noise.Squeak : Noise.Rustle);
        }

        private void Update()
        {
            if (!IsOn && open <= 0 && out_ <= 0) return;
            age += Time.deltaTime;
            open = Mathf.MoveTowards(open, IsOn || out_ > .3f ? 1 : 0, Time.deltaTime * 3);
            out_ = Mathf.MoveTowards(out_, IsOn && open > .6f ? 1 : 0, Time.deltaTime * 2.2f);
            float hinge = Mathf.SmoothStep(0, 1, open), t = Mathf.SmoothStep(0, 1, out_);
            hatch.SetLocalPositionAndRotation(hatchHome + openShift * hinge, hatchTurn * Quaternion.Euler(openTurn * hinge));
            if (chosen < 0) return;
            Transform thing = contents[chosen].thing.transform;
            Vector3 at = Vector3.Lerp(inside, outside, t) + Vector3.up * (Mathf.Sin(t * Mathf.PI) * .4f);
            Quaternion turn = thingTurn * Quaternion.Euler(0, (1 - t) * -80 * hinge, 0);
            if (contents[chosen].alive && out_ >= 1)
            {
                // Sniffs, looks around, and is not impressed.
                float look = Mathf.Sin(age * 1.3f) * Mathf.Sin(age * .7f);
                turn *= Quaternion.Euler(Mathf.Sin(age * 17) * 2.5f, look * 55, 0);
                at += Vector3.up * (Mathf.Max(0, Mathf.Sin(age * 2.9f)) * .05f);
            }
            // Turns towards whoever woke it up.
            if (contents[chosen].alive) turn = Quaternion.Euler(-65 * t, 0, 0) * turn;
            thing.SetLocalPositionAndRotation(at, turn);
            thing.localScale = Vector3.one * Mathf.Lerp(sizeInside, sizeOutside, t);
        }
    }
}
