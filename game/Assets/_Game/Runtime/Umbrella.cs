using UnityEngine;

namespace Wayc.Game
{
    /// <summary>Opened indoors. Every third time it opens the wrong way.</summary>
    public sealed class Umbrella : Gadget
    {
        private const float Shut = 5, Open = 72, InsideOut = 122;

        [Tooltip("Its mesh is the unit canopy: X is how far along a rib, Z is the angle around the stick and Y is the thickness.")]
        [SerializeField] private MeshFilter canopy;
        [SerializeField] private Mesh flat;
        [Tooltip("Keeps it together while it is shut.")]
        [SerializeField] private GameObject strap;
        [SerializeField] private float length = 1.75f;
        [SerializeField] private Bounds opened;
        private SoftMesh soft;
        private float angle = Shut, speed, target = Shut;
        private int times;

        public override Bounds? Spread => IsOn ? opened : (Bounds?)null;

        /// <summary>Where a point of the canopy is when the ribs stand out by an angle. The tip is the origin, and the stick goes along X.</summary>
        public static Vector3 Place(Vector3 p, float degrees, float length)
        {
            const int ribs = 8;
            float loose = Mathf.InverseLerp(60, 5, degrees), part = Mathf.Repeat(p.z * ribs / (2 * Mathf.PI), 1);
            // Between the ribs the cloth hangs in when there is too much of it, and is a little short when there is not.
            float between = Mathf.Sin(part * Mathf.PI), lean = degrees * Mathf.Deg2Rad * (1 - .22f * p.x * (1 - loose)) ;
            float out_ = p.x * length * Mathf.Sin(lean) * (1 - between * Mathf.Lerp(.07f, .45f, loose)) + (.05f + loose * .05f * p.x) + p.y, back = p.x * length * Mathf.Cos(lean) - between * .06f * p.x * (1 - loose);
            float around = p.z + loose * p.x * .35f * between;
            return new Vector3(back, out_ * Mathf.Cos(around), out_ * Mathf.Sin(around));
        }

        public override void Use(Sounds sounds)
        {
            soft ??= new SoftMesh(canopy, flat, canopy.transform);
            IsOn = !IsOn;
            if (IsOn) { times++; Cause(Effect.Flicker); }
            target = !IsOn ? Shut : times % 3 == 0 ? InsideOut : Open;
            strap.SetActive(!IsOn);
            sounds.Play(IsOn ? Noise.Whoosh : Noise.Rustle);
        }

        public override void Stop(Sounds sounds)
        {
            base.Stop(sounds);
            target = angle = Shut;
            speed = 0;
            strap.SetActive(true);
            soft?.Rest();
        }

        private void Update()
        {
            if (soft == null || angle == target && speed == 0) return;
            // Springs open, and overshoots.
            speed += ((target - angle) * 260 - speed * 15) * Mathf.Min(Time.deltaTime, .02f);
            angle = Mathf.Max(2, angle + speed * Mathf.Min(Time.deltaTime, .02f));
            if (Mathf.Abs(angle - target) < .05f && Mathf.Abs(speed) < .5f) { angle = target; speed = 0; }
            soft.Bend(p => Place(p, angle, length));
        }

        private void OnDestroy() => soft?.Dispose();
    }
}
