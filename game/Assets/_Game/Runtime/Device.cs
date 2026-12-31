using System.Collections.Generic;
using UnityEngine;
using Wayc.Rules;

namespace Wayc.Game
{
    public enum DeviceKind { Laptop, Bapplephone, Slamsmug, Dummy, Panes, Glitch, BlameBoy, DualScream, Camera }

    /// <summary>Something with a screen. While it is in your hand, a tap opens it, the next turns it on and the rest go to the screen.</summary>
    public sealed class Device : MonoBehaviour
    {
        private static readonly int BaseMap = Shader.PropertyToID("_BaseMap");

        [SerializeField] private DeviceKind kind;
        [Tooltip("Empty for things that have no lid.")]
        [SerializeField] private Transform lid;
        [SerializeField] private float openAngle = 112;
        [Tooltip("The picture. Its mesh runs from the lower left to the upper right corner.")]
        [SerializeField] private Renderer display;
        [Tooltip("The screen is on the underside.")]
        [SerializeField] private bool backwards;
        [Tooltip("In pixels.")]
        [SerializeField] private Vector2 resolution = new Vector2(1240, 800);
        [SerializeField] private Collider[] touch;
        private readonly HashSet<string> deleted = new HashSet<string>();
        private DeviceScreen screen;
        private float angle;

        public DeviceKind Kind => kind;
        public bool HasDisk => kind is DeviceKind.Laptop or DeviceKind.Panes;
        public DiskFile Disk { get; private set; }
        public bool BatteryIsEmpty { get; private set; }
        public Vector2Int Resolution => Vector2Int.RoundToInt(resolution);
        /// <summary>Apps that are gone for good.</summary>
        public ISet<string> Deleted => deleted;
        public bool IsOpen { get; private set; }
        public bool HasLid => lid != null;
        public bool IsBackwards => backwards;

        public void Fill(DiskFile disk, bool batteryIsEmpty) { Disk = disk; BatteryIsEmpty = batteryIsEmpty; }

        /// <summary>Only what is in your hand can be used.</summary>
        public bool InHand
        {
            set
            {
                foreach (Collider part in touch) part.enabled = value;
                IsOpen = value && !HasLid;
                if (!value) TurnOff();
            }
        }

        public void Tap(RaycastHit hit, DeviceScreen with)
        {
            if (!IsOpen) { IsOpen = true; return; }
            if (kind == DeviceKind.Dummy) return;
            if (screen == null)
            {
                screen = with;
                var look = new MaterialPropertyBlock();
                look.SetTexture(BaseMap, screen.TurnOn(this));
                display.SetPropertyBlock(look);
                display.enabled = true;
                return;
            }
            if (hit.collider.transform != display.transform) { screen.Press(); return; }
            Vector3 at = display.transform.InverseTransformPoint(hit.point);
            Bounds picture = display.localBounds;
            screen.Tap(new Vector2(Mathf.InverseLerp(picture.min.x, picture.max.x, at.x), Mathf.InverseLerp(picture.max.y, picture.min.y, at.y)));
        }

        private void TurnOff()
        {
            display.enabled = false;
            if (screen != null) screen.TurnOff();
            screen = null;
        }

        private void OnDestroy() { if (screen != null) screen.TurnOff(); }

        private void Update()
        {
            if (!HasLid) return;
            angle = Mathf.Lerp(angle, IsOpen ? openAngle : 0, 1 - Mathf.Exp(-9 * Time.deltaTime));
            lid.localRotation = Quaternion.Euler(angle, 0, 0);
        }
    }
}
