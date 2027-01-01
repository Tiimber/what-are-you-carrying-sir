using System;
using System.Linq;
using UnityEngine;

namespace Wayc.Game
{
    /// <summary>A book that is opened, and leafed through one page at a time until it is closed again.</summary>
    public sealed class Pages : Gadget
    {
        [Serializable]
        public sealed class Leaf
        {
            [Tooltip("Hinged at its origin, and lies along its X axis.")]
            public Transform hinge;
            public MeshFilter[] parts;
            [NonSerialized] public SoftMesh[] soft;
            [NonSerialized] public float angle, speed, home;
        }

        [Tooltip("Stiff, unlike the pages. Null for things without one.")]
        [SerializeField] private Transform cover;
        [SerializeField] private Leaf[] leaves = new Leaf[0];
        [SerializeField] private float width = 1;
        [SerializeField] private Bounds opened;
        private float coverAngle;
        private int turned;
        private bool awake;

        private int Most => leaves.Length + (cover != null ? 1 : 0);
        public override Bounds? Spread => IsOn ? opened : (Bounds?)null;

        public override void Use(Sounds sounds)
        {
            awake = true;
            foreach (Leaf leaf in leaves)
            {
                if (leaf.soft != null) continue;
                leaf.soft = leaf.parts.Select(p => new SoftMesh(p, null, leaf.hinge)).ToArray();
                leaf.home = leaf.hinge.localPosition.y;
            }
            turned = turned == Most ? 0 : turned + 1;
            IsOn = turned > 0;
            sounds.Play(Noise.Rustle);
        }

        public override void Stop(Sounds sounds)
        {
            base.Stop(sounds);
            turned = 0;
        }

        private void Update()
        {
            if (!awake) return;
            int lid = cover != null ? 1 : 0;
            bool moves = false;
            if (cover != null)
            {
                float want = turned > 0 ? 180 : 0;
                coverAngle = Mathf.Lerp(coverAngle, want, 1 - Mathf.Exp(-6 * Time.deltaTime));
                cover.localRotation = Quaternion.Euler(0, 0, coverAngle);
                moves |= Mathf.Abs(coverAngle - want) > .2f;
            }
            for (int i = 0; i < leaves.Length; i++)
            {
                Leaf leaf = leaves[i];
                // Stands up at the spine and lies down towards the edge, on top of what was turned before it.
                float rest = Mathf.PI * (.79f - i * .02f), want = turned > i + lid ? rest : 0;
                if (cover != null) want = Mathf.Min(want, coverAngle * Mathf.Deg2Rad);
                float before = leaf.angle;
                leaf.angle = Mathf.SmoothDamp(leaf.angle, want, ref leaf.speed, .16f);
                // What was on top of the pile is at the bottom of it once it has been turned.
                Vector3 at = leaf.hinge.localPosition;
                at.y = Mathf.Lerp(leaf.home, leaves[leaves.Length - 1 - i].home, leaf.angle / rest);
                leaf.hinge.localPosition = at;
                // The air holds back the free edge, and what has been turned lies down in an arch.
                float curl = Mathf.Clamp(-leaf.speed * .17f, -1.5f, 1.5f) + .78f * Mathf.Pow(leaf.angle / rest, 2);
                if (Mathf.Abs(leaf.angle - before) > 1e-5f) foreach (SoftMesh part in leaf.soft) part.Bend(p => Bending.Curl(p, leaf.angle, curl, width));
                moves |= Mathf.Abs(leaf.angle - want) > .002f;
            }
            if (moves || turned > 0) return;
            awake = false;
            if (cover != null) cover.localRotation = Quaternion.identity;
            foreach (Leaf leaf in leaves) { leaf.angle = leaf.speed = 0; leaf.hinge.localPosition = new Vector3(leaf.hinge.localPosition.x, leaf.home, leaf.hinge.localPosition.z); foreach (SoftMesh part in leaf.soft) part.Rest(); }
        }

        private void OnDestroy()
        {
            foreach (Leaf leaf in leaves) if (leaf.soft != null) foreach (SoftMesh part in leaf.soft) part.Dispose();
        }
    }
}
