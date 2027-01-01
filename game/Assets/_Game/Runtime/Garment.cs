using System.Linq;
using UnityEngine;

namespace Wayc.Game
{
    /// <summary>Clothes that are folded in the bag and can be held up. What is wrong with them is on the inside.</summary>
    public sealed class Garment : Gadget
    {
        private const float Seconds = 1.15f;
        /// <summary>The first flaw is always the stain.</summary>
        public const int OldStain = 0;

        [SerializeField] private Bending.Fold[] folds = new Bending.Fold[0];
        [Tooltip("The folds are described in its axes. Lies on the front, which does not move when the rest is folded.")]
        [SerializeField] private Transform cloth;
        [SerializeField] private MeshFilter[] parts = new MeshFilter[0];
        [Tooltip("The same parts before they are folded.")]
        [SerializeField] private Mesh[] flat = new Mesh[0];
        [Tooltip("A stain, a hole, a slogan. At most one of them is there.")]
        [SerializeField] private GameObject[] flaws = new GameObject[0];
        [SerializeField] private Bounds unfolded;
        [SerializeField] private float frontHeight = .05f;
        private SoftMesh[] soft;
        private float open;
        private Quaternion before;
        private float swing, swinging;

        public override Bounds? Spread => IsOn ? unfolded : (Bounds?)null;
        public int Flaws => flaws.Length;

        private void Awake() => Show(-1);

        /// <summary>Decides what its owner hoped nobody would see. -1 is nothing.</summary>
        public void Show(int flaw)
        {
            for (int i = 0; i < flaws.Length; i++) flaws[i].SetActive(i == flaw);
        }

        /// <summary>Something has landed on the front. It will still be there when you look again.</summary>
        public void Stain(Material colour)
        {
            if (colour == null) return;
            var at = new Vector2(Random.Range(-.55f, .55f), Random.Range(-.7f, .5f));
            for (int i = 0; i < 4; i++)
            {
                var drop = new GameObject("Stain");
                float size = i == 0 ? .5f : Random.Range(.08f, .2f), phase = Random.value * 6;
                Vector2 off = i == 0 ? Vector2.zero : Random.insideUnitCircle.normalized * Random.Range(.33f, .5f);
                drop.transform.SetParent(cloth, false);
                drop.transform.localPosition = new Vector3(at.x + off.x, frontHeight + i * .002f, at.y + off.y);
                drop.AddComponent<MeshFilter>().sharedMesh = Shapes.Extrude(.02f, Enumerable.Range(0, 22).Select(k => k * Mathf.PI / 11)
                    .Select(a => new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (size / 2 * (1 + .18f * Mathf.Sin(a * 3 + phase) + .1f * Mathf.Sin(a * 5 + phase * 2)))).ToArray());
                drop.AddComponent<MeshRenderer>().sharedMaterial = colour;
            }
        }

        public override void Use(Sounds sounds)
        {
            soft ??= parts.Select((p, i) => new SoftMesh(p, flat[i], cloth)).ToArray();
            IsOn = !IsOn;
            before = transform.rotation;
            sounds.Play(Noise.Rustle);
        }

        public override void Stop(Sounds sounds)
        {
            base.Stop(sounds);
            open = 0;
            if (soft != null) foreach (SoftMesh part in soft) part.Rest();
        }

        private void Update()
        {
            if (soft == null || !IsOn && open <= 0) return;
            open = Mathf.MoveTowards(open, IsOn ? 1 : 0, Time.deltaTime / Seconds);
            if (open <= 0) { foreach (SoftMesh part in soft) part.Rest(); return; }
            // Swings a little after every movement, and never hangs completely still.
            float push = Mathf.DeltaAngle(before.eulerAngles.y, transform.rotation.eulerAngles.y) * .02f + (open < 1 ? Time.deltaTime * (IsOn ? 2.4f : -1) : 0);
            before = transform.rotation;
            swinging += push - swing * 60 * Time.deltaTime - swinging * 3.5f * Time.deltaTime;
            swing = Mathf.Clamp(swing + swinging * Time.deltaTime * 3, -.35f, .35f);
            float time = Time.time, hang = swing, top = unfolded.max.z;
            foreach (SoftMesh part in soft)
                part.Bend(p =>
                {
                    p = Bending.Unfold(p, folds, open);
                    float below = Mathf.Max(0, top - p.z - 1) * open;
                    p.y += below * (hang * .5f + .012f * Mathf.Sin(time * 1.9f + p.x * 1.3f)) + .03f * open * Mathf.Min(1, below) * Mathf.Sin(p.x * 2.6f + time * .8f);
                    return p;
                });
        }

        private void OnDestroy()
        {
            if (soft != null) foreach (SoftMesh part in soft) part.Dispose();
        }
    }
}
