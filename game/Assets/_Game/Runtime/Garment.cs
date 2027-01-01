using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Wayc.Game
{
    /// <summary>Clothes that are folded in the bag and can be held up. What is wrong with them is on the inside.</summary>
    public sealed class Garment : Gadget
    {
        private static readonly int BaseMap = Shader.PropertyToID("_BaseMap_ST");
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
        [Tooltip("From the middle of the cloth to its surface.")]
        [SerializeField] private float frontHeight = .025f;
        [Tooltip("The field on the front that one of the prints is on. Nothing for clothes that are only one colour.")]
        [SerializeField] private Renderer printed;
        [Tooltip("How many prints there are, and how they lie next to each other in the picture.")]
        [SerializeField] private int designs;
        [SerializeField] private Vector2Int sheet = Vector2Int.one;
        [Tooltip("How far up (X), and from where to where (Y and Z) there is cloth, from the top down.")]
        [SerializeField] private Vector3[] outline = new Vector3[0];
        private readonly List<(MeshFilter part, Mesh flat)> added = new List<(MeshFilter, Mesh)>();
        private int stains;
        private List<SoftMesh> soft;
        private float open;
        private Quaternion before;
        private float swing, swinging;

        public override Bounds? Spread => IsOn ? unfolded : (Bounds?)null;
        public int Flaws => flaws.Length;
        public int Designs => designs;

        private void Awake() { Show(-1); Wear(-1); }

        /// <summary>Decides what its owner hoped nobody would see. -1 is nothing.</summary>
        public void Show(int flaw)
        {
            for (int i = 0; i < flaws.Length; i++) flaws[i].SetActive(i == flaw);
        }

        /// <summary>Decides which of the prints is on the front. -1 is none.</summary>
        public void Wear(int design)
        {
            if (printed == null) return;
            printed.gameObject.SetActive(design >= 0);
            if (design < 0) return;
            var look = new MaterialPropertyBlock();
            look.SetVector(BaseMap, new Vector4(1f / sheet.x, 1f / sheet.y, (float)(design % sheet.x) / sheet.x, 1 - (design / sheet.x + 1f) / sheet.y));
            printed.SetPropertyBlock(look);
        }

        /// <summary>Something has landed on the front. It will still be there when you look again.</summary>
        public void Stain(Material colour)
        {
            if (colour == null) return;
            float z = Random.Range(-.7f, .5f);
            (float from, float to) = Across(z);
            // On the part that is in front when it is folded, and with all of it on the cloth.
            var at = new Vector2(Random.Range(Mathf.Max(from + .3f, -.55f), Mathf.Min(to - .3f, .6f)), z);
            float above = .03f + stains++ % 24 * .0005f;
            for (int i = 0; i < 4; i++)
            {
                var drop = new GameObject("Stain");
                float size = i == 0 ? .5f : Random.Range(.08f, .2f), phase = Random.value * 6;
                Vector2 place = at + (i == 0 ? Vector2.zero : Random.insideUnitCircle.normalized * Random.Range(.33f, .5f));
                (from, to) = Across(place.y);
                place.x = Mathf.Clamp(place.x, from + size * .65f, to - size * .65f);
                drop.transform.SetParent(cloth, false);
                // Soaks into the cloth: it has the same creases, and is folded and unfolded with it.
                Mesh flatDrop = Bending.Drape(Shapes.Extrude(.006f, Enumerable.Range(0, 22).Select(k => k * Mathf.PI / 11)
                    .Select(a => new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (size / 2 * (1 + .18f * Mathf.Sin(a * 3 + phase) + .1f * Mathf.Sin(a * 5 + phase * 2)))).ToArray()), place, frontHeight + above + i * .0015f);
                drop.AddComponent<MeshRenderer>().sharedMaterial = colour;
                Soak(drop.AddComponent<MeshFilter>(), flatDrop);
            }
        }

        /// <summary>From where to where there is cloth, on the piece that is in front.</summary>
        private (float from, float to) Across(float z) => Bending.Across(outline, z);

        /// <summary>Folds something that is flat now in the same way as the cloth, and lets it follow along from then on.</summary>
        private void Soak(MeshFilter part, Mesh flatMesh)
        {
            Mesh folded = Instantiate(flatMesh);
            folded.vertices = flatMesh.vertices.Select(p => Bending.Unfold(p, folds, 0)).ToArray();
            if (folded.colors32.Length == 0) folded.RecalculateNormals();
            folded.RecalculateBounds();
            part.sharedMesh = folded;
            added.Add((part, flatMesh));
            soft?.Add(new SoftMesh(part, flatMesh, cloth));
        }

        public override void Use(Sounds sounds)
        {
            soft ??= parts.Select((p, i) => new SoftMesh(p, flat[i], cloth)).Concat(added.Select(s => new SoftMesh(s.part, s.flat, cloth))).ToList();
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
            {
                if (!part.Shown) continue;
                part.Bend(p =>
                {
                    p = Bending.Unfold(p, folds, open);
                    float below = Mathf.Max(0, top - p.z - 1) * open;
                    p.y += below * (hang * .5f + .012f * Mathf.Sin(time * 1.9f + p.x * 1.3f)) + .03f * open * Mathf.Min(1, below) * Mathf.Sin(p.x * 2.6f + time * .8f);
                    return p;
                });
            }
        }

        private void OnDestroy()
        {
            // Given back first, so that only what was made here is thrown away.
            if (soft != null) foreach (SoftMesh part in soft) { part.Rest(); part.Dispose(); }
            foreach ((MeshFilter part, Mesh flatMesh) in added) { Destroy(part.sharedMesh); Destroy(flatMesh); }
        }
    }
}
