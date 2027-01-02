using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Wayc.Rules;

namespace Wayc.Game
{
    /// <summary>A bag in the world. Knows its lid, the space inside it and what is in there.</summary>
    public sealed class Bag : MonoBehaviour
    {
        /// <summary>Something that moves when the bag is opened: a lid, a flap, or a piece of cloth.</summary>
        [System.Serializable]
        public sealed class Panel
        {
            public Transform part;
            [Tooltip("Halfway, for what does not go the shortest way.")]
            public Vector3 viaShift, viaTurn;
            [Tooltip("When it is open. Degrees, around its own origin.")]
            public Vector3 shift, turn;
            [Tooltip("When it starts and when it is done, from 0 to 1.")]
            public float from, to = 1;
            [System.NonSerialized] public Vector3 home;
        }

        [System.Serializable]
        public sealed class Net
        {
            [Tooltip("X and Y span the net, Z points out of it.")]
            public Transform place;
            public Vector2 size;
            public int columns = 5, rows = 2;
        }

        private const int MostInPockets = 3, FewestItems = 5;
        private const float EmptyHideouts = .15f;
        /// <summary>How many hollow books have something in them that is only flour, where somebody can tell.</summary>
        private const float Flour = .45f;

        [Tooltip("The origin is the middle of the floor inside the bag.")]
        [SerializeField] private Transform interior;
        [SerializeField] private Vector3 interiorSize = new Vector3(5, 1.5f, 3.2f);
        [SerializeField] private Panel[] panels = new Panel[0];
        [Tooltip("Checked items hang here while the bag is open, in the first one first.")]
        [SerializeField] private Net[] nets = new Net[0];
        [Tooltip("What you tap to open it. Out of the way while the bag is open.")]
        [SerializeField] private Collider shell;
        [Tooltip("How far the open bag leans towards you, so that its front does not hide what is in it.")]
        [SerializeField] private float tilt = 24;
        [Tooltip("The bottom edge it leans on.")]
        [SerializeField] private Vector3 frontEdge = new Vector3(0, 0, -1.8f);

        private readonly List<BagItem> items = new List<BagItem>();
        private readonly List<BagItem> inLid = new List<BagItem>();
        private float open, sway;

        public bool IsOpen { get; private set; }
        /// <summary>Something that matters had no room, or hardly anything had. An ordinary sweater left at home is nobody's business.</summary>
        public bool IsTooSmall { get; private set; }
        /// <summary>What its owner carries on their body instead. Hidden until it is handed over.</summary>
        public IReadOnlyList<(BagItem item, BodyPlace place)> Pocketed => pocketed;
        private readonly List<(BagItem, BodyPlace)> pocketed = new List<(BagItem, BodyPlace)>();

        public Inspection Pack(PassengerDefinition passenger, MissionDefinition mission, SeededRandom random, BookPile books, string owner, ItemDefinition extra = null, bool? mustBeHonest = null)
        {
            // Whoever has nothing to hide looks like everybody else. They have only read the signs.
            bool honest = mustBeHonest ?? mission.Honest > 0 && !mission.IsYours(passenger) && random.Chance(mission.Honest);
            bool Allowed(Threat kind) => !honest || mission.Protocol.For(kind) == Verdict.Ok;
            List<ItemSpec> belongings = passenger.CreatePackingList().Roll(random).Where(i => Allowed(i.Threat)).ToList();
            if (extra != null) belongings.Add(extra.Spec);
            Dictionary<ItemSpec, ItemDefinition> definitions = passenger.AllItems.Concat(extra != null ? new[] { extra } : new ItemDefinition[0]).Distinct().ToDictionary(i => i.Spec);
            bool tested = Machine.Can(mission.Airport.MachineLevel, MachineFeature.Analyser);
            var prescriptions = new List<(ItemSpec item, Medicine medicine)>();
            foreach (ItemSpec item in belongings.ToList())
            {
                if (!definitions[item].Prefab.TryGetComponent(out MedicineBottle bottle)) continue;
                var medicine = new Medicine(random, owner, bottle.IsLiquid, mission.Protocol.ChecksMedicine, honest, tested);
                prescriptions.Add((item, medicine));
                if (medicine.HasNote) belongings.Add(definitions[item].Paper.Spec);
            }
            // A false bottom is under everything else, so the rest lies a little higher.
            ItemSpec lining = belongings.Find(i => definitions[i].Prefab.TryGetComponent(out Hideout h) && h.IsLining);
            belongings.RemoveAll(i => i == lining);
            float floor = lining?.Height ?? 0;
            var pockets = Machine.Can(mission.Airport.MachineLevel, MachineFeature.BodyScanner) ? Pockets.Fill(belongings, MostInPockets, random) : new List<(ItemSpec item, BodyPlace place)>();
            List<ItemSpec> important = belongings.Where(i => i == extra?.Spec || definitions[i].Prefab.TryGetComponent(out MedicineBottle _) || definitions[i].Prefab.TryGetComponent(out Hideout _) || definitions[i].Prefab.TryGetComponent(out DoctorsNote _)).ToList();
            PackedBag packed = BagPacker.Pack(belongings, interiorSize.x, interiorSize.y - floor, interiorSize.z, random, important);
            IsTooSmall = packed.LeftOut.Any(i => i.Threat != Threat.None || important.Contains(i)) || packed.LeftOut.Count > 0 && packed.Placements.Count < FewestItems
                || lining != null && (lining.Width > interiorSize.x || lining.Depth > interiorSize.z);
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
            bool bakes = everything.Any(i => i.Inspected.Spec.Id == "BakingTin");
            foreach (BagItem item in everything)
            {
                if (item.Gadget is Hideout hideout)
                {
                    int what = random.Chance(EmptyHideouts) ? -1 : hideout.Choose(random, tested, bakes);
                    hideout.Hide(what);
                    if (!Allowed(hideout.Inside?.kind ?? Threat.None)) hideout.Hide(-1);
                    inspection.Hide(item.Inspected, hideout.Inside?.kind ?? Threat.None);
                }
                if (tested && item.Inspected.Spec.Id == "HollowBook" && random.Chance(bakes ? Hideout.Baking : Flour)) inspection.Hide(item.Inspected, Threat.None);
                var garment = item.Gadget as Garment;
                item.Quirks = Quirks.Roll(random, garment != null ? garment.Flaws : 0, garment != null ? garment.Designs : 0);
                if (garment != null) { garment.Show(item.Quirks.Flaw); garment.Wear(item.Quirks.Design); }
                if (item.TryGetComponent(out Variety variety)) variety.Choose(random);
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
            slot %= nets.Sum(n => n.columns * n.rows);
            Net net = nets[0];
            foreach (Net next in nets)
            {
                net = next;
                if (slot < net.columns * net.rows) break;
                slot -= net.columns * net.rows;
            }
            var cell = new Vector2(net.size.x / net.columns, net.size.y / net.rows);
            float scale = Mathf.Min(cell.x * .9f / item.Definition.Size.x, cell.y * .84f / item.Definition.Size.z, .8f);
            var place = new Vector3(((net.columns - 1) / 2f - slot % net.columns) * cell.x, ((net.rows - 1) / 2f - slot / net.columns) * cell.y, .04f);
            item.MoveTo(net.place, place, Quaternion.LookRotation(Vector3.up, Vector3.forward), scale);
        }

        /// <summary>The clothes that are closest to a place, for everything that lands on clothes.</summary>
        public Garment ClothesNear(Vector3 place) => items.Select(i => i.Gadget).OfType<Garment>().OrderBy(g => (g.transform.position - place).sqrMagnitude).FirstOrDefault();

        /// <summary>Somebody has been spinning it around.</summary>
        public void Sway() => sway = 1;

        private void Awake()
        {
            foreach (Panel panel in panels) panel.home = panel.part.localPosition;
        }

        private void Update()
        {
            sway = Mathf.MoveTowards(sway, 0, Time.deltaTime / 2.6f);
            open = Mathf.Lerp(open, IsOpen ? 1 : 0, 1 - Mathf.Exp(-8 * Time.deltaTime));
            foreach (Panel panel in panels)
            {
                float done = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(panel.from, panel.to, open)) * 2;
                Vector3 shift = done < 1 ? panel.viaShift * done : Vector3.Lerp(panel.viaShift, panel.shift, done - 1), turn = done < 1 ? panel.viaTurn * done : Vector3.Lerp(panel.viaTurn, panel.turn, done - 1);
                panel.part.SetLocalPositionAndRotation(panel.home + shift, Quaternion.Euler(turn));
            }
            Quaternion lean = Quaternion.Euler(-tilt * open, Mathf.Sin(sway * 21) * sway * 5, Mathf.Sin(sway * 26) * sway * 2.5f);
            transform.SetLocalPositionAndRotation(frontEdge - lean * frontEdge, lean);
        }
    }
}
