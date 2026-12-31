using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Wayc.Rules;

namespace Wayc.Game
{
    /// <summary>A bag in the world. Knows its lid, the space inside it and what is in there.</summary>
    public sealed class Bag : MonoBehaviour
    {
        private const int LidColumns = 5;

        [Tooltip("The origin is the middle of the floor inside the bag.")]
        [SerializeField] private Transform interior;
        [SerializeField] private Vector3 interiorSize = new Vector3(5, 1.5f, 3.2f);
        [SerializeField] private Transform lid;
        [Tooltip("Checked items hang here while the bag is open. X and Y span the lid, Z points out of it.")]
        [SerializeField] private Transform lidNet;
        [Tooltip("What you tap to open it. Out of the way while the bag is open.")]
        [SerializeField] private Collider shell;
        [SerializeField] private float openAngle = 124;
        [Tooltip("How far the open bag leans towards you, so that its front does not hide what is in it.")]
        [SerializeField] private float tilt = 24;
        [Tooltip("The bottom edge it leans on.")]
        [SerializeField] private Vector3 frontEdge = new Vector3(0, 0, -1.8f);

        private readonly List<BagItem> items = new List<BagItem>();
        private readonly List<BagItem> inLid = new List<BagItem>();
        private float angle;

        public bool IsOpen { get; private set; }

        public Inspection Pack(PassengerDefinition passenger, MissionDefinition mission, SeededRandom random, BookPile books)
        {
            PackedBag packed = BagPacker.Pack(passenger.CreatePackingList().Roll(random),
                interiorSize.x, interiorSize.y, interiorSize.z, random);
            var inspection = new Inspection(packed.Placements.Select(p => p.Item), mission.Protocol);
            Dictionary<ItemSpec, ItemDefinition> definitions = passenger.AllItems.Distinct().ToDictionary(i => i.Spec);
            for (int i = 0; i < packed.Placements.Count; i++)
            {
                Placement p = packed.Placements[i];
                GameObject thing = Instantiate(definitions[p.Item].Prefab, interior);
                thing.transform.SetLocalPositionAndRotation(new Vector3(p.X, p.Y, p.Z), Quaternion.Euler(0, p.YawDegrees, 0));
                if (thing.TryGetComponent(out BookCover cover)) cover.Print(books.Take());
                if (thing.TryGetComponent(out Dyed cloth)) cloth.Dye(Palette.Fabrics[random.Index(Palette.Fabrics.Length)]);
                var item = thing.AddComponent<BagItem>();
                item.Initialise(inspection.Items[i], definitions[p.Item]);
                item.Touchable = false;
                items.Add(item);
                if (item.Device == null || !item.Device.HasDisk) continue;
                inspection.Store(inspection.Items[i], Disk.Create(random, random.Chance(mission.Piracy)));
                item.Device.Fill(inspection.Items[i].Disk, random.Chance(mission.EmptyBatteries));
            }
            return inspection;
        }

        public void SetOpen(bool open)
        {
            if (IsOpen == open) return;
            IsOpen = open;
            shell.enabled = !open;
            foreach (BagItem item in items) item.Touchable = open;
            if (open) return;
            foreach (BagItem item in inLid) if (item != null) item.GoHome();
            inLid.Clear();
        }

        /// <summary>The item is no longer in the way, but still in the bag if nothing else happens to it.</summary>
        public void TakeOut(BagItem item)
        {
            items.Remove(item);
            int slot = inLid.IndexOf(item);
            if (slot >= 0) inLid[slot] = null;
        }

        public void PutBack(BagItem item)
        {
            items.Add(item);
            item.Touchable = IsOpen;
            item.GoHome();
        }

        /// <summary>Checked things go in the lid, out of the way of what is still to be checked.</summary>
        public void PutInLid(BagItem item)
        {
            items.Add(item);
            // Changing your mind is fine until the bag leaves.
            item.Touchable = IsOpen;
            int slot = inLid.IndexOf(null);
            if (slot < 0) { slot = inLid.Count; inLid.Add(null); }
            inLid[slot] = item;
            var cell = new Vector2(.94f, 1.45f);
            float scale = Mathf.Min(.84f / item.Definition.Size.x, 1.2f / item.Definition.Size.z, .8f);
            var place = new Vector3(((LidColumns - 1) / 2f - slot % LidColumns) * cell.x, (.5f - slot / LidColumns % 2) * cell.y, .04f);
            item.MoveTo(lidNet, place, Quaternion.LookRotation(Vector3.up, Vector3.forward), scale);
        }

        private void Update()
        {
            angle = Mathf.Lerp(angle, IsOpen ? openAngle : 0, 1 - Mathf.Exp(-9 * Time.deltaTime));
            lid.localRotation = Quaternion.Euler(angle, 0, 0);
            Quaternion lean = Quaternion.Euler(-tilt * angle / openAngle, 0, 0);
            transform.SetLocalPositionAndRotation(frontEdge - lean * frontEdge, lean);
        }
    }
}
