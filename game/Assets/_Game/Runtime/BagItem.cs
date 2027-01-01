using UnityEngine;
using Wayc.Rules;

namespace Wayc.Game
{
    /// <summary>One thing somebody packed. Glides to wherever it is told to be.</summary>
    public sealed class BagItem : MonoBehaviour
    {
        private const float LightHaste = 13, HeavyHaste = 7.5f;
        private Transform home;
        private Vector3 homePosition, position;
        private Quaternion homeRotation, rotation;
        private float scale = 1, haste = LightHaste;
        private bool settled = true, vanish, hide;
        private Collider touch;

        public InspectedItem Inspected { get; private set; }
        public ItemDefinition Definition { get; private set; }
        public BookCover Cover { get; private set; }
        /// <summary>Null for everything that cannot be turned on.</summary>
        public Device Device { get; private set; }
        /// <summary>Null for everything that does nothing.</summary>
        public Gadget Gadget { get; private set; }

        /// <summary>Null for everything that is not a doctor's note.</summary>
        public DoctorsNote Note { get; private set; }

        /// <summary>What is odd about this very one.</summary>
        public Quirks Quirks { get; set; }

        public void Initialise(InspectedItem inspected, ItemDefinition definition)
        {
            Inspected = inspected;
            Definition = definition;
            Cover = GetComponent<BookCover>();
            Device = GetComponent<Device>();
            Gadget = GetComponent<Gadget>();
            Note = GetComponent<DoctorsNote>();
            home = transform.parent;
            homePosition = transform.localPosition;
            homeRotation = transform.localRotation;
            // Large things take a little longer.
            haste = Mathf.Lerp(LightHaste, HeavyHaste, definition.Size.x * definition.Size.y * definition.Size.z / 2.2f);
            var box = gameObject.AddComponent<BoxCollider>();
            // A little generous, because fingers are bigger than nail clippers.
            box.size = definition.Size + new Vector3(.12f, .04f, .12f);
            box.center = new Vector3(0, definition.Size.y / 2, 0);
            touch = box;
        }

        public bool Touchable { set => touch.enabled = value; }

        public void MoveTo(Transform parent, Vector3 localPosition, Quaternion localRotation, float localScale = 1)
        {
            transform.SetParent(parent, true);
            position = localPosition;
            rotation = localRotation;
            scale = localScale;
            settled = hide = false;
        }

        /// <summary>Back into a pocket, out of sight.</summary>
        public void HideIn(Transform place, Vector3 at)
        {
            MoveTo(place, at, Quaternion.identity, .1f);
            hide = true;
        }

        public void GoHome() => MoveTo(home, homePosition, homeRotation);

        public void VanishInto(Transform place)
        {
            MoveTo(place, Vector3.zero, Random.rotation, .35f);
            Touchable = false;
            vanish = true;
        }

        private void Update()
        {
            if (settled) return;
            float t = 1 - Mathf.Exp(-haste * Time.deltaTime);
            transform.localPosition = Vector3.Lerp(transform.localPosition, position, t);
            transform.localRotation = Quaternion.Slerp(transform.localRotation, rotation, t);
            transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one * scale, t);
            if ((transform.localPosition - position).sqrMagnitude > 1e-5f || Quaternion.Angle(transform.localRotation, rotation) > .1f) return;
            transform.SetLocalPositionAndRotation(position, rotation);
            transform.localScale = Vector3.one * scale;
            settled = true;
            if (vanish) Destroy(gameObject);
            else if (hide) gameObject.SetActive(false);
        }
    }
}
