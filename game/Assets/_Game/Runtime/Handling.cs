using System;
using UnityEngine;

namespace Wayc.Game
{
    /// <summary>The item being held up and turned around.</summary>
    public sealed class Handling : MonoBehaviour
    {
        private const float DegreesPerScreen = 420, Tallest = 2.7f;
        private static readonly Quaternion FacingYou = Quaternion.Euler(-78, 0, 0), SittingAtIt = Quaternion.Euler(-22, 0, 0), ScreenFacingYou = Quaternion.Euler(-90, 0, 0), BackFacingYou = Quaternion.LookRotation(Vector3.up, Vector3.forward);

        [SerializeField] private CameraRig rig;
        [SerializeField] private Sounds sounds;
        private Quaternion turned;
        private Vector3 centre, shift;
        private bool used;
        private float scale;

        public BagItem Held { get; private set; }

        public event Action Changed;
        /// <summary>The thing in your hand did something to the rest of the room.</summary>
        public event Action<Effect> Happened;

        public void PickUp(BagItem item)
        {
            Held = item;
            // A tap on it does something, instead of putting it back.
            item.Touchable = item.Gadget != null;
            used = false;
            if (item.Device != null) item.Device.InHand = true;
            if (item.Gadget != null) item.Gadget.Happened += Pass;
            Vector3 size = item.Definition.Size;
            scale = Mathf.Min(2.6f, Tallest / Mathf.Max(size.x, size.y, size.z));
            centre = new Vector3(0, size.y / 2, 0);
            shift = Vector3.zero;
            turned = FacingYou;
            Place();
            Changed?.Invoke();
        }

        public BagItem Release()
        {
            BagItem item = Held;
            if (item.Device != null) item.Device.InHand = false;
            if (item.Gadget != null) { item.Gadget.Stop(sounds); item.Gadget.Happened -= Pass; if (item.Gadget.Surprise != null) item.Gadget.Surprise.Leave(); }
            item.Touchable = false;
            Held = null;
            Changed?.Invoke();
            return item;
        }

        private void Pass(Effect effect) => Happened?.Invoke(effect);

        /// <summary>Moves it away from your face when it has become larger, and back again.</summary>
        public void Fit()
        {
            if (Held == null || Held.Gadget == null) return;
            Vector3 size = Held.Definition.Size;
            Bounds room = Held.Gadget.Spread ?? new Bounds(new Vector3(0, size.y / 2, 0), size);
            bool large = Held.Gadget.Spread.HasValue;
            scale = Mathf.Min(2.6f, (large ? 3.45f : Tallest) / Mathf.Max(room.size.x * (large ? .8f : 1), room.size.y, room.size.z));
            centre = room.center;
            shift = large ? new Vector3(.2f, .4f, 0) : Vector3.zero;
            Place();
        }

        /// <summary>Holds a device the way it is used, from the first tap on it.</summary>
        public void Reframe()
        {
            if (Held == null || Held.Device == null || used) return;
            used = true;
            Vector3 size = Held.Definition.Size;
            if (Held.Device.HasLid)
            {
                turned = SittingAtIt;
                centre = new Vector3(0, size.z * .42f, size.z * .25f);
                scale = 1.22f;
                shift = new Vector3(.35f, .45f, 0);
            }
            else
            {
                turned = Held.Device.IsBackwards ? BackFacingYou : ScreenFacingYou;
                scale = Mathf.Min(3.7f / size.z, 3.5f / size.x);
                shift = new Vector3(.2f, .4f, 0);
            }
            Place();
        }

        /// <param name="drag">How far the pointer moved, as a part of the screen's height.</param>
        public void Turn(Vector2 drag)
        {
            if (Held == null) return;
            turned = Quaternion.Euler(drag.y * DegreesPerScreen, -drag.x * DegreesPerScreen, 0) * turned;
            Place();
        }

        private void Place() => Held.MoveTo(rig.Hand, shift - (turned * centre) * scale, turned, scale);
    }
}
