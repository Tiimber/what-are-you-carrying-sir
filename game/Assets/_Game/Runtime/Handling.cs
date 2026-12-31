using System;
using UnityEngine;

namespace Wayc.Game
{
    /// <summary>The item being held up and turned around.</summary>
    public sealed class Handling : MonoBehaviour
    {
        private const float DegreesPerScreen = 420, Tallest = 2.7f;
        private static readonly Quaternion FacingYou = Quaternion.Euler(-78, 0, 0);

        [SerializeField] private CameraRig rig;
        private Quaternion turned;
        private Vector3 centre;
        private float scale;

        public BagItem Held { get; private set; }

        public event Action Changed;

        public void PickUp(BagItem item)
        {
            Held = item;
            item.Touchable = false;
            Vector3 size = item.Definition.Size;
            scale = Mathf.Min(2.6f, Tallest / Mathf.Max(size.x, size.y, size.z));
            centre = new Vector3(0, size.y / 2, 0);
            turned = FacingYou;
            Place();
            Changed?.Invoke();
        }

        public BagItem Release()
        {
            BagItem item = Held;
            Held = null;
            Changed?.Invoke();
            return item;
        }

        /// <param name="drag">How far the pointer moved, as a part of the screen's height.</param>
        public void Turn(Vector2 drag)
        {
            if (Held == null) return;
            turned = Quaternion.Euler(drag.y * DegreesPerScreen, -drag.x * DegreesPerScreen, 0) * turned;
            Place();
        }

        private void Place() => Held.MoveTo(rig.Hand, -(turned * centre) * scale, turned, scale);
    }
}
