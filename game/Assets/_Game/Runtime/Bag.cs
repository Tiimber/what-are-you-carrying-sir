using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Wayc.Rules;

namespace Wayc.Game
{
    /// <summary>A bag in the world. Knows its lid, the space inside it and what is in there.</summary>
    public sealed class Bag : MonoBehaviour
    {
        private const int LidColumns = 5, MostInPockets = 3;
        private const float EmptyHideouts = .15f;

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

        private float sway;

        public bool IsOpen { get; private set; }
        /// <summary>What its owner carries on their body instead. Hidden until it is handed over.</summary>
        public IReadOnlyList<(BagItem item, BodyPlace place)> Pocketed => pocketed;
        private readonly List<(BagItem, BodyPlace)> pocketed = new List<(BagItem, BodyPlace)>();

        public Inspection Pack(PassengerDefinition passenger, MissionDefinition mission, SeededRandom random, BookPile books, string owner)
        {
            // Whoever has nothing to hide looks like everybody else. They have only read the signs.
            bool honest = mission.Honest > 0 && random.Chance(mission.Honest);
            bool Allowed(Threat kind) => !honest || mission.Protocol.For(kind) == Verdict.Ok;
            List<ItemSpec> belongings = passenger.CreatePackingList().Roll(random).Where(i => Allowed(i.Threat)).ToList();
            Dictionary<ItemSpec, ItemDefinition> definitions = passenger.AllItems.Distinct().ToDictionary(i => i.Spec);
            var prescriptions = new List<(ItemSpec item, Medicine medicine)>();
            foreach (ItemSpec item in belongings.ToList())
            {
                if (!definitions[item].Prefab.TryGetComponent(out MedicineBottle bottle)) continue;
                var medicine = new Medicine(random, owner, bottle.IsLiquid, mission.Protocol.ChecksMedicine, honest);
                prescriptions.Add((item, medicine));
                if (medicine.HasNote) belongings.Add(definitions[item].Paper.Spec);
            }
            // A false bottom is under everything else, so the rest lies a little higher.
            ItemSpec lining = belongings.Find(i => definitions[i].Prefab.TryGetComponent(out Hideout h) && h.IsLining);
            belongings.RemoveAll(i => i == lining);
            float floor = lining?.Height ?? 0;
            var pockets = Machine.Can(mission.Airport.MachineLevel, MachineFeature.BodyScanner) ? Pockets.Fill(belongings, MostInPockets, random) : new List<(ItemSpec item, BodyPlace place)>();
            PackedBag packed = BagPacker.Pack(belongings,
                interiorSize.x, interiorSize.y - floor, interiorSize.z, random,
                belongings.Where(i => definitions[i].Prefab.TryGetComponent(out MedicineBottle _) || definitions[i].Prefab.TryGetComponent(out Hideout _) || definitions[i].Prefab.TryGetComponent(out DoctorsNote _)).ToList());
            var inspection = new Inspection(packed.Placements.Select(p => p.Item).Concat(pockets.Select(p => p.item)).Concat(lining != null ? new[] { lining } : new ItemSpec[0]), mission.Protocol);
            for (int i = 0; i < packed.Placements.Count; i++)
            {
                Placement p = packed.Placements[i];
                GameObject thing = Instantiate(definitions[p.Item].Prefab, interior);
                thing.transform.SetLocalPositionAndRotation(new Vector3(p.X, p.Y + floor, p.Z), Quaternion.Euler(0, p.YawDegrees, 0));
                if (thing.TryGetComponent(out BookCover cover)) cover.Print(books.Take());
                if (thing.TryGetComponent(out Dyed cloth)) cloth.Dye(Palette.Fabrics[random.Index(Palette.Fabrics.Length)]);
                var item = thing.AddComponent<BagItem>();
                item.Initialise(inspection.Items[i], definitions[p.Item]);
                item.Touchable = false;
                items.Add(item);
                if (item.Device == null || !item.Device.HasDisk) continue;
                inspection.Store(inspection.Items[i], Disk.Create(random, Allowed(Threat.Piracy) && random.Chance(mission.Piracy)));
                item.Device.Fill(inspection.Items[i].Disk, random.Chance(mission.EmptyBatteries));
            }
            for (int i = 0; i < pockets.Count; i++)
            {
                ItemDefinition definition = definitions[pockets[i].item];
                GameObject thing = Instantiate(definition.Prefab, transform);
                if (thing.TryGetComponent(out BookCover cover)) cover.Print(books.Take());
                var item = thing.AddComponent<BagItem>();
                item.Initialise(inspection.Items[packed.Placements.Count + i], definition);
                thing.SetActive(false);
                pocketed.Add((item, pockets[i].place));
            }
            if (lining != null)
            {
                var item = Instantiate(definitions[lining].Prefab, interior).AddComponent<BagItem>();
                item.Initialise(inspection.Items[inspection.Items.Count - 1], definitions[lining]);
                item.Touchable = false;
                items.Add(item);
            }
            List<BagItem> everything = items.Concat(pocketed.Select(p => p.Item1)).ToList();
            Prescribe(everything, prescriptions, inspection);
            foreach (BagItem item in everything)
            {
                if (item.Gadget is Hideout hideout)
                {
                    int what = random.Chance(EmptyHideouts) ? -1 : random.Index(hideout.Choices);
                    hideout.Hide(what);
                    if (!Allowed(hideout.Inside?.kind ?? Threat.None)) hideout.Hide(-1);
                    inspection.Hide(item.Inspected, hideout.Inside?.kind ?? Threat.None);
                }
                var garment = item.Gadget as Garment;
                item.Quirks = Quirks.Roll(random, garment != null ? garment.Flaws : 0, garment != null ? garment.Designs : 0);
                if (garment != null) { garment.Show(item.Quirks.Flaw); garment.Wear(item.Quirks.Design); }
            }
            return inspection;
        }

        /// <summary>Prints the labels and the notes, which belong together in the order they were packed.</summary>
        private static void Prescribe(List<BagItem> everything, List<(ItemSpec item, Medicine medicine)> prescriptions, Inspection inspection)
        {
            var notes = new Queue<BagItem>(everything.Where(i => i.Note != null));
            foreach (BagItem item in everything.Where(i => i.Gadget is MedicineBottle))
            {
                int which = prescriptions.FindIndex(p => p.item == item.Inspected.Spec);
                Medicine medicine = prescriptions[which].medicine;
                prescriptions.RemoveAt(which);
                // There was no room for the note, and that is no excuse.
                if (medicine.HasNote && notes.Count > 0) notes.Dequeue().Note.Print(medicine);
                else if (medicine.HasNote) medicine.LoseNote();
                ((MedicineBottle)item.Gadget).Print(medicine);
                inspection.Prescribe(item.Inspected, medicine);
            }
            // Medicine that did not fit in the bag has left its note behind.
            foreach ((BagItem note, Medicine medicine) in notes.Zip(prescriptions.Select(p => p.medicine).Where(m => m.HasNote), (n, m) => (n, m))) note.Note.Print(medicine);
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

        /// <summary>The clothes that are closest to a place, for everything that lands on clothes.</summary>
        public Garment ClothesNear(Vector3 place) => items.Select(i => i.Gadget).OfType<Garment>().OrderBy(g => (g.transform.position - place).sqrMagnitude).FirstOrDefault();

        /// <summary>Somebody has been spinning it around.</summary>
        public void Sway() => sway = 1;

        private void Update()
        {
            sway = Mathf.MoveTowards(sway, 0, Time.deltaTime / 2.6f);
            angle = Mathf.Lerp(angle, IsOpen ? openAngle : 0, 1 - Mathf.Exp(-9 * Time.deltaTime));
            lid.localRotation = Quaternion.Euler(angle, 0, 0);
            Quaternion lean = Quaternion.Euler(-tilt * angle / openAngle, Mathf.Sin(sway * 21) * sway * 5, Mathf.Sin(sway * 26) * sway * 2.5f);
            transform.SetLocalPositionAndRotation(frontEdge - lean * frontEdge, lean);
        }
    }
}
