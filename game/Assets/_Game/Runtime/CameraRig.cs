using UnityEngine;

namespace Wayc.Game
{
    /// <summary>Glides between the TV, the whole checkpoint and a closer look into the bag. Narrow screens get a wider view.</summary>
    [RequireComponent(typeof(Camera))]
    public sealed class CameraRig : MonoBehaviour
    {
        private struct View
        {
            public Vector3 Position;
            public float Pitch, Height, Width;
        }

        private const float NearPlane = .3f, StraightOn = 32, TvSeconds = 1.5f, MonitorSeconds = .45f, ComplaintsFrom = 4;
        // The screen of the machine with its lamps, and room for the belt buttons below.
        private static readonly Vector2 MonitorArea = new Vector2(8.9f, 5.05f);
        private static readonly Vector3 MonitorMiddle = new Vector3(.72f, -.33f, 0);
        // Height is the field of view. Width is how many degrees sideways must always fit.
        private static readonly View Whole = new View { Position = new Vector3(-.6f, 4.4f, -24), Pitch = 4.2f, Height = 32, Width = 52 };
        private static readonly View Close = new View { Position = new Vector3(Belt.Desk, 8.6f, -12.8f), Pitch = 19.5f, Height = 39, Width = 50 };

        [Tooltip("Whatever is being held up for a closer look.")]
        [SerializeField] private Transform hand;
        [Tooltip("The screen of the X-ray machine.")]
        [SerializeField] private Transform monitor;
        private Camera view;
        private Tv tv;
        private float near, watching, reading, facing, wired, woozy;

        public bool LookIntoBag { get; set; }
        /// <summary>Close to the X-ray picture. Looking into a bag comes first.</summary>
        public bool AtMonitor { get; set; }
        /// <summary>How far to the right the officer stands, except when looking into a bag.</summary>
        public float Aside { get; set; }
        /// <summary>Somebody at the far end of the belt wants a word, and not every officer stands where they can be seen.</summary>
        public bool FaceComplaint { get; set; }
        /// <summary>The TV fills the view.</summary>
        public bool AtTv { get; set; }
        /// <summary>Not on the way to or from the TV.</summary>
        public bool Settled => Mathf.Approximately(watching, AtTv ? 1 : 0);
        public Transform Hand => hand;

        /// <summary>Too much coffee, or too much cough syrup.</summary>
        public void Unsettle(Effect by) { if (by == Effect.Wired) wired = 6; else woozy = 9; }
        public void Calm() => wired = woozy = 0;

        private void Awake() => view = GetComponent<Camera>();

        public void Watch(Tv screen, bool atOnce)
        {
            tv = screen;
            if (atOnce) watching = 1;
        }

        private void LateUpdate()
        {
            near = Mathf.MoveTowards(near, LookIntoBag ? 1 : 0, Time.deltaTime / .55f);
            // Time stands still during a break, but the camera does not. A slow frame must not skip the way there.
            watching = Mathf.MoveTowards(watching, AtTv ? 1 : 0, Mathf.Min(Time.unscaledDeltaTime, .05f) / TvSeconds);
            facing = Mathf.MoveTowards(facing, FaceComplaint ? 1 : 0, Time.deltaTime / .8f);
            float t = Mathf.SmoothStep(0, 1, near), place = Mathf.Lerp(Aside, Mathf.Max(Aside, ComplaintsFrom), Mathf.SmoothStep(0, 1, facing));
            Vector3 position = Vector3.Lerp(Whole.Position + Vector3.right * place, Close.Position, t);
            Quaternion rotation = Quaternion.Euler(Mathf.Lerp(Whole.Pitch, Close.Pitch, t), 0, 0);
            float height = Mathf.Lerp(Whole.Height, Close.Height, t), width = Mathf.Lerp(Whole.Width, Close.Width, t);
            float angle = Mathf.Max(height, Camera.HorizontalToVerticalFieldOfView(width, view.aspect));
            float plane = NearPlane;
            reading = Mathf.MoveTowards(reading, AtMonitor && !LookIntoBag ? 1 : 0, Time.deltaTime / MonitorSeconds);
            if (reading > 0)
            {
                float r = Mathf.SmoothStep(0, 1, reading);
                position = Vector3.Lerp(position, monitor.position + MonitorMiddle + Vector3.back * DistanceTo(MonitorArea), r);
                rotation = Quaternion.Slerp(rotation, Quaternion.identity, r);
                angle = Mathf.Lerp(angle, StraightOn, r);
            }
            wired = Mathf.MoveTowards(wired, 0, Time.deltaTime);
            woozy = Mathf.MoveTowards(woozy, 0, Time.deltaTime);
            if (wired > 0)
            {
                float much = Mathf.Min(1, wired / 2), now = Time.time;
                position += new Vector3(Mathf.Sin(now * 71), Mathf.Sin(now * 83), 0) * (.018f * much);
                angle -= much * Mathf.Max(0, Mathf.Sin(now * 9)) * .7f;
            }
            if (woozy > 0)
            {
                float much = Mathf.Min(1, Mathf.Min(woozy / 3, 9 - woozy)), now = Time.time;
                rotation *= Quaternion.Euler(Mathf.Sin(now * 1.1f) * 1.2f * much, Mathf.Sin(now * .8f) * 2 * much, Mathf.Sin(now * 1.3f) * 5 * much);
            }
            if (tv != null && watching > 0)
            {
                float w = Mathf.SmoothStep(0, 1, watching), distance = DistanceTo(tv.Size);
                position = Vector3.Lerp(position, tv.Screen.position - tv.Screen.forward * distance, w);
                rotation = Quaternion.Slerp(rotation, tv.Screen.rotation, w);
                angle = Mathf.Lerp(angle, StraightOn, w);
                // Whoever stands in front of the TV is looked past.
                plane = Mathf.Lerp(NearPlane, distance - .8f, w * w);
            }
            transform.SetPositionAndRotation(position, rotation);
            view.fieldOfView = angle;
            view.nearClipPlane = plane;
        }

        /// <summary>From how far away an area just fits in the view.</summary>
        private float DistanceTo(Vector2 area) => Mathf.Max(area.y, area.x / view.aspect) / 2 / Mathf.Tan(StraightOn / 2 * Mathf.Deg2Rad);
    }
}
