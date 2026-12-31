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

        private const float NearPlane = .3f, TvAngle = 32, TvSeconds = 1.5f;
        // Height is the field of view. Width is how many degrees sideways must always fit.
        private static readonly View Whole = new View { Position = new Vector3(-.6f, 4.4f, -24), Pitch = 4.2f, Height = 32, Width = 52 };
        private static readonly View Close = new View { Position = new Vector3(Belt.Desk, 8.6f, -12.8f), Pitch = 19.5f, Height = 39, Width = 50 };

        [Tooltip("Whatever is being held up for a closer look.")]
        [SerializeField] private Transform hand;
        private Camera view;
        private Tv tv;
        private float near, watching;

        public bool LookIntoBag { get; set; }
        /// <summary>The TV fills the view.</summary>
        public bool AtTv { get; set; }
        /// <summary>Not on the way to or from the TV.</summary>
        public bool Settled => Mathf.Approximately(watching, AtTv ? 1 : 0);
        public Transform Hand => hand;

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
            float t = Mathf.SmoothStep(0, 1, near);
            Vector3 position = Vector3.Lerp(Whole.Position, Close.Position, t);
            Quaternion rotation = Quaternion.Euler(Mathf.Lerp(Whole.Pitch, Close.Pitch, t), 0, 0);
            float height = Mathf.Lerp(Whole.Height, Close.Height, t), width = Mathf.Lerp(Whole.Width, Close.Width, t);
            float angle = Mathf.Max(height, Camera.HorizontalToVerticalFieldOfView(width, view.aspect));
            float plane = NearPlane;
            if (tv != null && watching > 0)
            {
                float w = Mathf.SmoothStep(0, 1, watching), half = Mathf.Tan(TvAngle / 2 * Mathf.Deg2Rad);
                float distance = Mathf.Max(tv.Size.y, tv.Size.x / view.aspect) / 2 / half;
                position = Vector3.Lerp(position, tv.Screen.position - tv.Screen.forward * distance, w);
                rotation = Quaternion.Slerp(rotation, tv.Screen.rotation, w);
                angle = Mathf.Lerp(angle, TvAngle, w);
                // Whoever stands in front of the TV is looked past.
                plane = Mathf.Lerp(NearPlane, distance - .8f, w * w);
            }
            transform.SetPositionAndRotation(position, rotation);
            view.fieldOfView = angle;
            view.nearClipPlane = plane;
        }
    }
}
