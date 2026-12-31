using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Wayc.Rules;

namespace Wayc.Game
{
    /// <summary>One passenger after another: arrive, be checked, leave, be scored.</summary>
    public sealed class Checkpoint : MonoBehaviour
    {
        private enum Phase { Arriving, Checking, Leaving, Report }

        private const float Floor = -4.2f, TraySpacing = 5.6f;
        private static readonly Vector3 Door = new Vector3(-19, Floor, 5.2f), DropOff = new Vector3(Belt.Start, Floor, 5.2f),
            Desk = new Vector3(Belt.Desk, Floor, 5.2f), Gate = new Vector3(19, Floor, 5.2f);

        [SerializeField] private AirportDefinition airport;
        [Tooltip("Who comes, in order, over and over again.")]
        [SerializeField] private PassengerDefinition[] cast;
        [SerializeField] private Book[] kioskBooks;
        [SerializeField] private int seed = 133713370;
        [Header("Prefabs")]
        [SerializeField] private Figure figurePrefab;
        [SerializeField] private Bag bagPrefab;
        [SerializeField] private Tray trayPrefab;
        [Header("Scene")]
        [SerializeField] private Belt belt;
        [SerializeField] private Handling handling;
        [SerializeField] private PointerInput pointer;
        [SerializeField] private Hud hud;
        [SerializeField] private CameraRig rig;
        [SerializeField] private PassportPhoto photo;
        [SerializeField] private Sounds sounds;
        [SerializeField] private XRayScanner scanner;
        [SerializeField] private Transform bin;

        private readonly ShiftLog log = new ShiftLog();
        private readonly List<Tray> trays = new List<Tray>();
        private readonly List<string> consequences = new List<string>();
        private Phase phase;
        private Person person;
        private Mood mood;
        private Figure figure;
        private Bag bag;
        private Inspection inspection;
        private InspectionResult result;
        private Tray heldFrom;
        private Camera view;
        private int count;
        private bool atDesk;
        private float nextRemark, nextNotice = 45;

        /// <summary>For looking at one situation again: starts over with another seed.</summary>
        public int Seed { get => seed; set { seed = value; count = 0; } }

        private void Start()
        {
            view = rig.GetComponent<Camera>();
            hud.ShowAirport(airport);
            hud.ShowProgress(0, 0);
            hud.OpenPressed += ToggleBag;
            hud.VerdictPressed += Judge;
            hud.TrayPressed += UseTray;
            hud.NextPressed += Next;
            hud.Announcing += text => hud.HoldAnnouncement(sounds.Announce(text));
            pointer.OpenPressed += ToggleBag;
            pointer.BackPressed += PutBack;
            pointer.Tapped += Tap;
            pointer.Dragged += handling.Turn;
            pointer.FilterPressed += material => { scanner.SetVisible(material, !scanner.IsVisible(material)); sounds.Click(); };
            belt.Emptied += Leave;
            log.Happened += Tell;
            hud.Announce(string.Format(Lines.Announcements[0], airport.DisplayName));
            Next();
        }

        public void Next()
        {
            if (phase != Phase.Report && count > 0) return;
            hud.ShowReport(null, null, 0);
            Clear();
            // Mixing with a large odd number keeps neighbouring passengers from resembling each other.
            var random = new SeededRandom(unchecked(seed + count * 7919));
            PassengerDefinition definition = cast[count++ % cast.Length];
            person = definition.CreatePerson(random);
            mood = new Mood(random.Range(-.1f, .4f));
            belt.Restart();
            bag = Instantiate(bagPrefab, belt.Load);
            inspection = bag.Pack(definition, random, new BookPile(person.Books, kioskBooks, random));
            figure = Instantiate(figurePrefab, Door, Quaternion.identity);
            figure.Build(person.Appearance);
            figure.Mood = mood.Value;
            hud.ShowPassport(person, photo.Take(person.Appearance));
            phase = Phase.Arriving;
            atDesk = false;
            figure.WalkTo(DropOff, () =>
            {
                phase = Phase.Checking;
                Say(Lines.Greeting);
                nextRemark = Time.time + 14;
            });
        }

        private void Clear()
        {
            if (figure != null) Destroy(figure.gameObject);
            if (bag != null) Destroy(bag.gameObject);
            foreach (Tray tray in trays) Destroy(tray.gameObject);
            trays.Clear();
        }

        public void ToggleBag()
        {
            if (phase != Phase.Checking || handling.Held != null || (!bag.IsOpen && !belt.CanOpenBag)) return;
            bag.SetOpen(!bag.IsOpen);
            sounds.Click();
            if (!bag.IsOpen) return;
            mood.BagOpened();
        }

        private void Tap(Vector2 screenPosition)
        {
            if (!Physics.Raycast(view.ScreenPointToRay(screenPosition), out RaycastHit hit, 100)) { PutBack(); return; }
            if (hit.collider.GetComponentInParent<LampButton>() is { } lamp) { lamp.Toggle(); sounds.Click(); return; }
            if (phase != Phase.Checking) return;
            if (handling.Held != null) PutBack();
            else if (hit.collider.GetComponentInParent<BagItem>() is { } item) PickUp(item);
            else if (hit.collider.GetComponentInParent<Bag>() != null && !bag.IsOpen) ToggleBag();
        }

        public void PickUp(BagItem item)
        {
            if (phase != Phase.Checking || handling.Held != null) return;
            heldFrom = trays.Find(t => t.Item == item);
            if (heldFrom != null) heldFrom.Release();
            else bag.TakeOut(item);
            handling.PickUp(item);
            sounds.Click();
            mood.Picked(item.Inspected.Spec);
            hud.ShowItem(item.Cover != null ? $"\"{item.Cover.Book.title}\" by {item.Cover.Book.author}" : item.Definition.DisplayName);
            Say(Lines.About(item.Inspected.Spec));
        }

        /// <summary>Puts the held item back where it was, without deciding anything.</summary>
        public void PutBack()
        {
            if (handling.Held == null) return;
            BagItem item = handling.Release();
            if (heldFrom != null) heldFrom.Hold(item);
            else bag.PutBack(item);
            hud.ShowItem(null);
            sounds.Click();
        }

        public void Judge(Verdict verdict)
        {
            if (handling.Held == null) return;
            BagItem item = handling.Release();
            hud.ShowItem(null);
            inspection.Judge(item.Inspected, verdict);
            mood.Judged(item.Inspected.Spec, verdict);
            switch (verdict)
            {
                case Verdict.Ok:
                    if (heldFrom != null) heldFrom.Hold(item);
                    else bag.PutInLid(item);
                    sounds.Good();
                    Say(Lines.Approved);
                    break;
                case Verdict.Bin:
                    item.VanishInto(bin);
                    sounds.Thud();
                    Say(Lines.Binned);
                    break;
                case Verdict.Police:
                    item.VanishInto(bin);
                    CallPolice();
                    break;
            }
        }

        public void UseTray()
        {
            if (handling.Held == null) return;
            BagItem item = handling.Release();
            hud.ShowItem(null);
            inspection.SendToTray(item.Inspected);
            mood.SentToTray();
            Tray tray = heldFrom;
            if (tray == null)
            {
                tray = Instantiate(trayPrefab, belt.Load);
                // Back at the start of the belt, so that it passes the X-ray again with nothing else in the picture.
                float distance = belt.Position - Belt.Start;
                belt.Follow(tray.transform, trays.Count == 0 ? distance : Mathf.Max(distance, belt.Tail + TraySpacing));
                trays.Add(tray);
            }
            tray.Hold(item);
            sounds.Click();
            Say(Lines.Tray);
        }

        private void CallPolice()
        {
            phase = Phase.Leaving;
            bag.SetOpen(false);
            sounds.Alarm();
            figure.HandsUp = true;
            Say(Lines.Police);
            Figure officer = Instantiate(figurePrefab, Gate, Quaternion.identity);
            officer.Build(Appearance.Random(new SeededRandom(seed + count)), true);
            officer.Interest = figure.transform;
            officer.WalkTo(Desk + new Vector3(3.6f, 0, 0), () =>
            {
                officer.WalkTo(Gate + new Vector3(4, 0, 0), () => Destroy(officer.gameObject));
                figure.WalkTo(Gate, Finish);
            });
        }

        private void Leave()
        {
            if (phase != Phase.Checking) return;
            phase = Phase.Leaving;
            mood.Leaving();
            Say(mood.Value > 0 ? Lines.GoodbyeHappy : Lines.GoodbyeSour);
            figure.WalkTo(Gate, Finish);
        }

        private void Finish()
        {
            consequences.Clear();
            result = inspection.Finish();
            log.Add(result);
            hud.ShowProgress(log.Points, log.Passengers);
            hud.ShowPassport(null, null);
            phase = Phase.Report;
            if (result.Mistakes.Count == 0) sounds.Good(); else sounds.Bad();
            string title = result.Mistakes.Count == 0 ? $"{person.Name}: by the book" : $"{person.Name}: {result.Mistakes.Count} for the report";
            if (consequences.Count == 0) consequences.Add(inspection.PoliceCalled ? "The police say thank you. They never do that." : "Nothing happened. That is the job.");
            hud.ShowReport(title, consequences, result.Points);
        }

        private void Tell(Consequence consequence)
        {
            ItemSpec item = consequence.Mistake.Item;
            string name = cast.SelectMany(c => c.AllItems).First(i => i.Spec == item).DisplayName;
            if (consequence.IsAnnounced)
            {
                hud.Announce(Lines.Announcement(item.Threat, consequence.Severity));
                consequences.Add($"{name}: should not have been let through.");
            }
            else consequences.Add($"{name}: {Lines.Memo(consequence.Mistake.Kind)}");
        }

        private void Say(string[] lines)
        {
            string line = lines[Random.Range(0, lines.Length)];
            float reading = Hud.ReadingTime(line), speaking = sounds.Speak(line, person.Appearance.voicePitch, reading);
            hud.Say(line, Mathf.Max(reading, speaking + .4f));
            figure.Talk(speaking);
            nextRemark = Time.time + 16;
        }

        private void Update()
        {
            bool checking = phase == Phase.Checking, holding = handling.Held != null;
            float wanted = checking && !holding ? Mathf.Clamp(hud.BeltButtons + pointer.BeltKeys, -1, 1) : 0;
            if (wanted != 0 && bag.IsOpen) bag.SetOpen(false);
            // Whoever has left takes the bag along.
            belt.Drive = phase >= Phase.Leaving && !inspection.PoliceCalled ? 1 : wanted;
            sounds.Hum(belt.Speed);

            rig.LookIntoBag = holding || (bag != null && bag.IsOpen);
            hud.MakeRoomForBag(rig.LookIntoBag);
            hud.ShowControls(checking && !holding, belt.CanOpenBag, bag != null && bag.IsOpen);
            hud.ShowHint(checking ? Hint(holding) : null);

            if (checking)
            {
                mood.Wait(Time.deltaTime);
                if (!atDesk && belt.Position > Belt.Start + 2) { atDesk = true; figure.WalkTo(Desk); }
                figure.Interest = holding ? handling.Held.transform : bag.IsOpen ? bag.transform : null;
                if (Time.time > nextRemark && !holding) Say(Lines.Waiting);
            }
            if (figure != null) figure.Mood = mood.Value;
            if (Time.time > nextNotice)
            {
                nextNotice = Time.time + 70;
                hud.Announce(Lines.Announcements[Random.Range(1, Lines.Announcements.Length)]);
            }
        }

        private void LateUpdate()
        {
            if (figure != null) hud.PointBubbleAt(figure.HeadPosition + new Vector3(0, -.7f, 0), 1.8f, view);
        }

        /// <summary>Explains the job to the first two passengers' officer, then keeps quiet.</summary>
        private string Hint(bool holding)
        {
            if (count > 2) return null;
            if (holding) return "Drag to turn it. Tap beside it to put it back.";
            if (bag.IsOpen) return "Tap an item to pick it up. Drag to turn it around.";
            if (trays.Count > 0) return "Run the belt forward to scan the tray by itself. Everything leaves on the right.";
            if (belt.CanOpenBag) return "Tap the bag to open it, or run the belt forward to let them go.";
            return belt.Position > Belt.Machine - 5 ? "Tap the lamps to filter materials. Bags are opened after the machine."
                : "Hold » to run the bag through the X-ray.";
        }
    }
}
