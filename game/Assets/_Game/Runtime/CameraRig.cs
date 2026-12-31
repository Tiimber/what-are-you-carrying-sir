using UnityEngine;

namespace Wayc.Game
{
    /// <summary>Glides between the whole checkpoint and a closer look into the bag. Narrow screens get a wider view.</summary>
    [RequireComponent(typeof(Camera))]
    public sealed class CameraRig : MonoBehaviour
    {
        private struct View
        {
            public Vector3 Position;
            public float Pitch, Height, Width;
        }

        // Height is the field of view. Width is how many degrees sideways must always fit.
        private static readonly View Whole = new View { Position = new Vector3(-.6f, 4.4f, -24), Pitch = 4.2f, Height = 32, Width = 52 };
        private static readonly View Close = new View { Position = new Vector3(Belt.Desk, 8.6f, -12.8f), Pitch = 19.5f, Height = 39, Width = 50 };

        [Tooltip("Whatever is being held up for a closer look.")]
        [SerializeField] private Transform hand;
        private Camera view;
        private float near;

        public bool LookIntoBag { get; set; }
        public Transform Hand => hand;

        private void Awake() => view = GetComponent<Camera>();

        private void LateUpdate()
        {
            near = Mathf.MoveTowards(near, LookIntoBag ? 1 : 0, Time.deltaTime / .55f);
            float t = Mathf.SmoothStep(0, 1, near);
            transform.SetPositionAndRotation(Vector3.Lerp(Whole.Position, Close.Position, t), Quaternion.Euler(Mathf.Lerp(Whole.Pitch, Close.Pitch, t), 0, 0));
            float height = Mathf.Lerp(Whole.Height, Close.Height, t), width = Mathf.Lerp(Whole.Width, Close.Width, t);
            view.fieldOfView = Mathf.Max(height, Camera.HorizontalToVerticalFieldOfView(width, view.aspect));
        }
    }
}
