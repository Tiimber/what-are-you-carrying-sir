using UnityEngine;

namespace Wayc.Game
{
    /// <summary>A belt that rolls out, cracks like a whip and rolls up again.</summary>
    public sealed class Strap : Gadget
    {
        [SerializeField] private MeshFilter leather;
        [Tooltip("Hangs on to the end of it.")]
        [SerializeField] private Transform buckle;
        [Tooltip("Lies along X, from 0.")]
        [SerializeField] private Mesh flat;
        [SerializeField] private float length = 6;
        [SerializeField] private Vector3 start;
        [SerializeField] private Bounds opened;
        private const int Steps = 90;
        private readonly Vector3[] spine = new Vector3[Steps + 1];
        private readonly float[] heading = new float[Steps + 1];
        private SoftMesh soft;
        private float open;
        private bool cracked;

        public override Bounds? Spread => IsOn ? opened : (Bounds?)null;

        public static float Radius(float along) => .24f + along * .44f;

        /// <summary>Fills in where the strap is when it is rolled out a certain part of the way, from its inner end.</summary>
        public static void Lay(Vector3[] spine, float[] heading, float length, Vector3 start, float open, float wave)
        {
            int steps = spine.Length - 1;
            float angle = Mathf.PI / 2, each = length / steps;
            Vector3 at = start + new Vector3(Radius(0), 0, 0) * (1 - open) + new Vector3(-length * .5f, 0, .5f) * open;
            for (int i = 0; i <= steps; i++)
            {
                float t = (float)i / steps;
                heading[i] = Mathf.Lerp(angle, Mathf.Sin(t * 9 - wave * 7) * wave * .7f + Mathf.Cos(t * 5) * .12f, open);
                spine[i] = at;
                at += new Vector3(Mathf.Cos(heading[i]), 0, Mathf.Sin(heading[i])) * each;
                angle += each / Radius(t);
            }
        }

        /// <param name="p">X along the strap, Y across its thickness and Z its width.</param>
        public static Vector3 Place(Vector3 p, Vector3[] spine, float[] heading, float length)
        {
            float t = Mathf.Clamp01(p.x / length) * (spine.Length - 1);
            int i = Mathf.Min((int)t, spine.Length - 2);
            float turn = Mathf.Lerp(heading[i], heading[i + 1], t - i);
            return Vector3.Lerp(spine[i], spine[i + 1], t - i) + new Vector3(-Mathf.Sin(turn) * p.y, p.z, Mathf.Cos(turn) * p.y);
        }

        public override void Use(Sounds sounds)
        {
            soft ??= new SoftMesh(leather, flat, leather.transform);
            IsOn = !IsOn;
            sounds.Play(IsOn ? Noise.Whoosh : Noise.Rustle);
            if (IsOn) sounds.Play(Noise.Crack);
        }

        public override void Stop(Sounds sounds)
        {
            base.Stop(sounds);
            open = 0;
            if (soft != null) Lie();
        }

        private void Update()
        {
            if (soft == null || open == (IsOn ? 1 : 0) && !cracked) return;
            open = Mathf.MoveTowards(open, IsOn ? 1 : 0, Time.deltaTime * 1.7f);
            cracked = open > 0;
            Lie();
        }

        private void Lie()
        {
            Lay(spine, heading, length, start, Mathf.SmoothStep(0, 1, open), open * .16f * (1 + Mathf.Sin(Time.time * 1.3f)) + Mathf.Sin(open * Mathf.PI));
            soft.Bend(p => Place(p, spine, heading, length));
            buckle.SetLocalPositionAndRotation(Place(new Vector3(length, 0, 0), spine, heading, length), Quaternion.Euler(0, -heading[Steps] * Mathf.Rad2Deg, 0));
        }

        private void OnDestroy() => soft?.Dispose();
    }
}
