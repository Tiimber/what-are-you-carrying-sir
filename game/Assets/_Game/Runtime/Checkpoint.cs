using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Wayc.Rules;

namespace Wayc.Game
{
    /// <summary>One passenger after another: arrive, be checked, leave, be graded.</summary>
    public sealed class Checkpoint : MonoBehaviour
    {
        private enum Phase { Arriving, Checking, Leaving, Between }

        private const float Floor = -4.2f, TraySpacing = 5.6f;
        private static readonly Vector3 Door = new Vector3(-19, Floor, 5.2f), DropOff = new Vector3(Belt.Start, Floor, 5.2f),
            Desk = new Vector3(Belt.Desk, Floor, 5.2f), BesideBag = new Vector3(Belt.Desk + 4.7f, Floor, 5.2f), Gate = new Vector3(19, Floor, 5.2f),
            // Beside the belt, and further to the right while a bag is open, so that they are never in front of the analyser.
            Corner = new Vector3(13.2f, Floor, 7.8f), BehindAnalyser = new Vector3(16.4f, Floor, 7.8f), Counter = new Vector3(11.4f, Floor, 5.2f);

        /// <summary>Seconds before the next passenger comes, and how long it stays quiet before the shift is over.</summary>
        private const float Breath = 1.2f, LastBreath = 3.5f;

        /// <summary>About where they have their pockets.</summary>
        private static readonly Vector3 Pocket = new Vector3(0, 3, -1);

        /// <summary>How many have packed in something that was not made for it.</summary>
        private const float OddBags = .4f;
        /// <summary>Seconds, at least, between two noises from the officer, and before a yawn when nothing else is heard.</summary>
        private const float MutterAfter = 10, YawnAfter = 90;

        [SerializeField] private Book[] kioskBooks;
        [Header("Prefabs")]
        [SerializeField] private Figure figurePrefab;
        [Tooltip("The ordinary ones first.")]
        [SerializeField] private Bag[] bagPrefabs;
        [SerializeField] private int ordinaryBags = 1;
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
        [SerializeField] private XRayMachine machine;
        [SerializeField] private Arch arch;
        [SerializeField] private AnalyserBox box;
        [SerializeField] private QueueScreen queueScreen;
        [Tooltip("Draws whatever is on the screen of the device in your hand.")]
        [SerializeField] private DeviceScreen screen;
        [SerializeField] private Transform bin;
        [SerializeField] private Surroundings surroundings;
        [SerializeField] private Snapshot snapshot;
        [Tooltip("What to point at when talking about the lamps and the screen of the machine.")]
        [SerializeField] private Transform lamps;
        [SerializeField] private Transform monitor;

        private MissionDefinition mission;
        private Guide guide;
        private Phase phase;
        /// <summary>Whoever is at the belt, and somebody who waits beside it or is being searched in the other room. There is never anybody else.</summary>
        private Case now, other;
        /// <summary>What happens today that does not happen every day, by place in the queue.</summary>
        private Dictionary<int, Encounter> encounters;
        private bool rested, shared;
        private Case partner;
        private ItemDefinition lastBinned;
        private readonly OtherRoom room = new OtherRoom();
        private Case sampled;
        /// <summary>What the sample was taken from.</summary>
        private InspectedItem doubted;
        private Figure officer, colleague;
        private float heldUntil, nextAside;
        private Person person => now.Person;
        private Mood mood => now.Mood;
        private Figure figure => now?.Figure;
        private Bag bag => now?.Bag;
        private Inspection inspection => now?.Inspection;
        private List<Tray> trays => now.Trays;
        private Talk talk => now.Talk;
        private int[] queue;
        private bool faulty;
        private string notice;
        private readonly HashSet<string> welcomed = new HashSet<string>();
        private readonly Deck announcements = new Deck(Lines.Announcements), repeated = new Deck(Lines.Repeated), noticed = new Deck(Lines.Noticed), missed = new Deck(Lines.Missed);
        private readonly Dictionary<string[], Deck> said = new Dictionary<string[], Deck>();
        private readonly Analyser analyser = new Analyser();
        private WaitingLine line;
        private Crowd crowd = new Crowd();
        private float nextHeckle;
        private readonly List<Regular> regulars = new List<Regular>(), met = new List<Regular>();
        private readonly HashSet<string> phrases = new HashSet<string>();
        private int returned;
        private float nextStep, nextMutter, nextYawn, laterAt;
        private Antics antics = new Antics();
        /// <summary>From here on a passenger is too angry to finish a sentence.</summary>
        private const float Furious = -.75f;
        private Grunt? later;
        private Tray heldFrom;
        private bool fromPocket;
        private Camera view;
        private int seed, count, length;
        private float turned;
        private bool aside, again, career;
        private float nextNotice = 45, nextGameRemark, nextUseRemark;
        private bool spoken;
        /// <summary>Whose bubble it is.</summary>
        private Figure speaker;

        public ShiftLog Log { get; private set; } = new ShiftLog();
        /// <summary>Nothing can be touched while the officer is looking at the TV.</summary>
        public bool Paused { get; set; } = true;

        public event System.Action BreakWanted, MissionOver;

        private void Start()
        {
            view = rig.GetComponent<Camera>();
            hud.OpenPressed += ToggleBag;
            hud.VerdictPressed += Judge;
            hud.TrayPressed += UseTray;
            hud.Announcing += text => hud.HoldAnnouncement(sounds.Announce(text));
            pointer.VerdictPressed += verdict => { if (!Paused) Judge(verdict); };
            pointer.TestPressed += Test;
            hud.TestPressed += Test;
            hud.QuestionPressed += Ask;
            hud.AsidePressed += StepAside;
            hud.OtherRoomPressed += SendAway;
            hud.CallBackPressed += CallBack;
            pointer.TrayPressed += () => { if (!Paused) UseTray(); };
            pointer.OpenPressed += ToggleBag;
            pointer.BackPressed += Back;
            pointer.Tapped += Tap;
            pointer.Dragged += Turn;
            pointer.FilterPressed += Filter;
            pointer.ShowAllPressed += () => { if (!Paused) { scanner.ShowAll(); sounds.Click(); } };
            pointer.ZoomPressed += Zoom;
            scanner.VisibilityChanged += (_, _) => Tell(Signal.Filtered);
            handling.Happened += Suffer;
            pointer.PrintPressed += Print;
            pointer.SideViewPressed += SwapView;
            hud.PrintPressed += Print;
            hud.SideViewPressed += SwapView;
            hud.StepBackPressed += Zoom;
            hud.BodyPressed += AskFor;
            machine.Changed += () =>
            {
                hud.ShowTools(machine.SmallPicture, machine.Can(MachineFeature.Print) ? machine.PaperLeft : (int?)null);
                hud.ShowPrints(machine.Prints);
            };
            arch.Show(false);
            machine.PeeledAway += () => Say(Lines.Peeled, Weight.Important);
            machine.Dizzy += () => { bag.Sway(); Hear(crowd.Laugh("dizzy")); Say(Lines.Dizzy, Weight.Important); };
            hud.PromptRead += () => guide?.Acknowledge();
            pointer.ContinuePressed += () => { if (!Paused) guide?.Acknowledge(); };
            belt.Emptied += Leave;
            screen.Snooped += secret => { mood.Snooped(); Say(secret ? Lines.Caught : Lines.Snooping, secret ? Weight.Important : Weight.Reaction); };
            screen.AppDeleted += () => { mood.Snooped(); Say(Lines.AppDeleted, Weight.Important); };
            screen.Crashed += () => { mood.Snooped(); Say(Lines.Crashed, Weight.Important); };
            screen.GameLost += () => { if (Time.time > nextGameRemark) Say(Lines.GameLost); nextGameRemark = Time.time + 6; };
            screen.Sounded += sounds.Play;
            screen.Photograph = () => { Say(Lines.Photographed); return snapshot.Take(figure.HeadPosition, view.transform.position); };
            belt.Scanned += () => Tell(Signal.Scanned);
            // What has come out of the machine is no longer on its screen.
            belt.AtDesk += _ => rig.AtMonitor = false;
            belt.AtDesk += tray => Tell(tray ? Signal.TrayAtDesk : Signal.AtDesk);
        }

        /// <summary>Who is playing, which decides what has to be explained.</summary>
        public Profile Player { get; set; } = new Profile();
        /// <summary>Something new was explained to the player.</summary>
        public event System.Action Learned;

        /// <summary>Whom this officer remembers after the shift, the latest last.</summary>
        public IEnumerable<Regular> Met => regulars.Concat(met);

        /// <summary>Gets everything ready for a mission. The first passenger comes with <see cref="Next"/>.</summary>
        /// <param name="passengers">How many come before the shift is over. 0 goes on until you leave.</param>
        /// <param name="stop">How far the career has come, or null outside it.</param>
        /// <param name="calm">The machine behaves, whatever it usually does here.</param>
        public void Load(MissionDefinition what, int passengers = 0, int? stop = null, bool calm = false)
        {
            Clear();
            mission = what;
            length = what.IsTutorial ? what.Cast.Count : passengers;
            hud.ShowAirport(what.Airport);
            surroundings.Show(what.Airport);
            seed = what.Seed != 0 ? what.Seed : Random.Range(1, int.MaxValue);
            sounds.Officer = Voice.Officers[seed % Voice.Officers.Count];
            Log = new ShiftLog();
            hud.ShowProgress(length > 0 ? 0 : (float?)null);
            line = what.IsTutorial ? null : new WaitingLine(WaitingLine.Pace(stop ?? int.MaxValue));
            crowd = new Crowd();
            hud.ShowQueue(line, crowd);
            career = stop.HasValue;
            regulars.Clear();
            met.Clear();
            phrases.Clear();
            returned = 0;
            heldUntil = 0;
            lastBinned = null;
            partner = null;
            encounters = null;
            // Not on the first day.
            rested = !what.IsTutorial && stop != 0;
            if (career) regulars.AddRange(Player.Regulars);
            guide = new Guide(what.IsTutorial ? Lessons.Tutorial : Guide.Agreeing(Lessons.Introductions, what.Protocol).Concat(Lessons.About(what.Airport.MachineLevel)), Player.Topics);
            guide.Learned += topic =>
            {
                Player.Learn(new[] { topic });
                Learned?.Invoke();
            };
            belt.StopsInMachine = what.IsTutorial;
            machine.Load(what.Airport.MachineLevel, MachineFault.None);
            // What has gone wrong already cannot go wrong.
            faulty = calm;
            notice = null;
            arch.Show(machine.Can(MachineFeature.BodyScanner));
            arch.Report(null);
            box.Show(machine.Can(MachineFeature.Analyser));
            scanner.ShowAll();
            nextNotice = Time.time + 45;
            nextYawn = Time.time + Random.Range(YawnAfter, YawnAfter * 2);
            hud.Announce(Lines.WelcomeTo(what.Airport.DisplayName, IsBackAt(what.Airport.DisplayName)));
        }

        /// <summary>True every second time.</summary>
        private bool IsBackAt(string airport) => !welcomed.Add(airport) && welcomed.Remove(airport);

        private bool IsLast => length > 0 && count == length;

        private void Tell(Signal signal, ItemSpec item = null)
        {
            if (inspection != null) guide?.Tell(signal, count - 1, item);
        }

        /// <summary>Goes up to the X-ray picture, or back again.</summary>
        public void Zoom()
        {
            if (Paused || mission == null || rig.LookIntoBag) return;
            rig.AtMonitor = !rig.AtMonitor;
            machine.StepBack();
            sounds.Click();
            if (rig.AtMonitor) Tell(Signal.Zoomed);
        }

        private void Filter(XRayMaterial material)
        {
            if (Paused) return;
            scanner.SetVisible(material, !scanner.IsVisible(material));
            sounds.Click();
        }

        private void Turn(Vector2 drag)
        {
            if (Paused) return;
            if (handling.Held == null)
            {
                if (rig.AtMonitor) machine.Drag(drag);
                return;
            }
            handling.Turn(drag);
            React(antics.Turn(drag.x, drag.y));
            float before = turned;
            turned += drag.magnitude;
            if (before < .2f && turned >= .2f) Tell(Signal.LookedAt, handling.Held.Inspected.Spec);
        }

        private void Back()
        {
            if (Paused) return;
            if (handling.Held != null) PutBack();
            else if (rig.AtMonitor) Zoom();
            else BreakWanted?.Invoke();
        }

        public void Next()
        {
            if (Paused || mission == null || phase != Phase.Between && count > 0 || !again && IsLast) return;
            RemovePassenger();
            if (again) guide.Repeat(--count);
            again = false;
            // Otherwise the supervisor talks about things that a lamp has been hiding since the last bag.
            if (mission.IsTutorial) scanner.ShowAll();
            // Mixing with a large odd number keeps neighbouring passengers from resembling each other.
            var random = new SeededRandom(unchecked(seed + count * 7919));
            PassengerDefinition definition = mission.Cast[PlaceInCast()];
            Encounter encounter = encounters != null && encounters.TryGetValue(count % queue.Length, out Encounter special) ? special : Encounter.None;
            count++;
            if (IsForYou(count)) definition = IsLast ? mission.Finale : mission.Halfway;
            now = new Case { Passenger = definition };
            Equip(encounter, new SeededRandom(unchecked(seed + count * 3571)));
            BreakMachine();
            now.Person = Meet(definition, random);
            now.Mood = new Mood(random.Range(-.1f, .4f) + (now.Regular?.Grudge ?? 0) - Irritation * .7f);
            belt.Restart();
            now.Inspection = PackBag(definition, random);
            hud.ForgetNotes();
            machine.Expect(count - 1, bag.GetComponentsInChildren<BagItem>(), mission.AllItems.Select(i => i.DisplayName).Distinct().ToList(), random);
            now.Posture = Machine.Postures[random.Index(Machine.Postures.Length)];
            hud.ShowBody(null, null);
            arch.Report(null);
            now.Figure = Instantiate(figurePrefab, Door, Quaternion.identity);
            figure.Build(person.Appearance);
            figure.Mood = mood.Value;
            hud.ShowPassport(person, photo.Take(person.Appearance), now.Regular?.Stamp);
            line?.Next();
            crowd.Next();
            phase = Phase.Arriving;
            aside = false;
            figure.WalkTo(DropOff, () =>
            {
                phase = Phase.Checking;
                Greet();
                Tell(Signal.Arrived);
                if (notice != null) guide.Interrupt(notice);
                notice = null;
            });
        }

        /// <summary>Somebody new, or somebody who has been here before. Nobody has the same phrase in their passport as anybody else today.</summary>
        private Person Meet(PassengerDefinition definition, SeededRandom random)
        {
            if (definition.IsSomebody)
            {
                Person known = definition.CreatePerson(random);
                now.Regular = regulars.LastOrDefault(r => r.Is(known.Name));
                return known;
            }
            List<Regular> strangers = regulars.Where(r => !r.IsSomebody).ToList();
            if (now.Encounter == Encounter.None && strangers.Count > 0 && returned < Regular.PerShift && random.Chance(Regular.Chance))
            {
                now.Regular = strangers[random.Index(strangers.Count)];
                regulars.Remove(now.Regular);
                returned++;
                now.Identity = now.Regular.Seed;
                return definition.CreatePerson(new SeededRandom(now.Identity));
            }
            Person somebody;
            int tries = 0;
            do somebody = definition.CreatePerson(new SeededRandom(now.Identity = random.Index(int.MaxValue)));
            while (!phrases.Add(somebody.IdPhrase) && ++tries < 12);
            return somebody;
        }

        /// <summary>In a bag of their own, or in the first one again when what they have does not fit in that.</summary>
        private Inspection PackBag(PassengerDefinition definition, SeededRandom random)
        {
            bool yours = mission.IsYours(definition);
            Bag wanted = bagPrefabs[mission.IsTutorial || yours ? 0 : random.Chance(OddBags) ? ordinaryBags + random.Index(bagPrefabs.Length - ordinaryBags) : random.Index(ordinaryBags)];
            int look = random.Index(int.MaxValue), contents = random.Index(int.MaxValue);
            // So that you know it when you see it again.
            if (yours) look = 1957;
            bool? honest = now.Encounter == Encounter.None ? (bool?)null : now.Encounter != Encounter.Perfect || new SeededRandom(contents).Chance(Encounters.PerfectlyHonest);
            for (;;)
            {
                now.Bag = Instantiate(wanted, belt.Load);
                if (bag.TryGetComponent(out Variety variety)) variety.Choose(new SeededRandom(look));
                var packing = new SeededRandom(contents);
                Inspection packed = bag.Pack(definition, mission, packing, new BookPile(person.Books, kioskBooks, packing), person.Name, now.Extra, honest);
                if (!bag.IsTooSmall || wanted == bagPrefabs[0]) return packed;
                wanted = bagPrefabs[0];
                // The machine looks at everything that is on the belt, and a destroyed bag is there until the next picture.
                bag.transform.SetParent(null);
                bag.gameObject.SetActive(false);
                Destroy(bag.gameObject);
            }
        }

        private int PlaceInCast()
        {
            if (mission.IsTutorial) return count % mission.Cast.Count;
            int place = queue == null ? 0 : count % queue.Length;
            if (place == 0)
            {
                queue = Lineup.Of(mission.Cast.Select(c => c.IsSomebody).ToArray(), length, unchecked(seed + count * 104729));
                encounters = rested ? Encounters.Plan(queue.Select((who, i) => !mission.Cast[who].IsSomebody && !IsForYou(i + 1)).ToArray(), new SeededRandom(unchecked(seed + count * 6007))) : new Dictionary<int, Encounter>();
            }
            return queue[place];
        }

        /// <summary>Whether your own suitcase comes with this one, counted from 1.</summary>
        private bool IsForYou(int number) => career && length > 0 && (number == length && mission.Finale != null || number == length / 2 && mission.Halfway != null);

        /// <summary>Gives somebody the thing that makes them different. There may be nothing to give.</summary>
        private void Equip(Encounter encounter, SeededRandom random)
        {
            now.Encounter = encounter;
            switch (encounter)
            {
                case Encounter.Couple:
                    shared = mission.Halves.Count > 1 && random.Chance(Encounters.SharedWeapon);
                    partner = now;
                    if (shared) now.Extra = mission.Halves[0];
                    break;
                case Encounter.Partner:
                    if (shared) now.Extra = mission.Halves[1];
                    break;
                case Encounter.Finder:
                    if (lastBinned == null) now.Encounter = Encounter.None;
                    now.Extra = lastBinned;
                    break;
            }
        }

        /// <summary>What they say first. What matters is said even by those who do not talk.</summary>
        private void Greet()
        {
            if (now.Passenger == mission.Finale) { Say(Lines.Found, Weight.Important); notice = Lines.ToppedUp; }
            else if (now.Passenger == mission.Halfway) { Say(Lines.Halfway, Weight.Important); notice = Lines.YourSuitcase; }
            else if (now.Encounter == Encounter.Couple) Say(Lines.Couple, Weight.Important);
            else if (now.Encounter == Encounter.Partner) Say(partner != null && partner.Inspection.PoliceCalled ? Lines.Abandoned : Lines.Partner, Weight.Important);
            else if (now.Encounter == Encounter.Perfect) Say(Lines.Perfect, Weight.Important);
            else if (now.Regular != null) Say(Lines.MetBefore(now.Regular.Past), Weight.Important);
            else Say(Irritation > .5f ? Lines.LongQueue : Lines.Greeting);
        }

        /// <summary>Halfway through the shift, when everybody has just got used to it.</summary>
        private void BreakMachine()
        {
            if (faulty || mission.Fault == MachineFault.None || count <= (length > 0 ? length : Lineup.Ordinary) / 2) return;
            faulty = true;
            machine.Load(mission.Airport.MachineLevel, mission.Fault);
            notice = mission.FaultNotice;
        }

        /// <summary>Empties the checkpoint and forgets the mission.</summary>
        public void Clear()
        {
            RemovePassenger();
            Forget(other);
            other = null;
            room.Empty();
            if (colleague != null) Destroy(colleague.gameObject);
            mission = null;
            queue = null;
            guide = null;
            hud.Glass.Clean();
            line = null;
            again = false;
            count = 0;
            phase = Phase.Arriving;
            hud.Clear();
        }

        private void RemovePassenger()
        {
            if (handling.Held != null) Destroy(handling.Release().gameObject);
            if (officer != null) Destroy(officer.gameObject);
            Forget(now);
            now = null;
            if (!analyser.IsBusy) box.Tell(null);
        }

        private void Forget(Case who)
        {
            if (who == null) return;
            if (sampled == who) { analyser.Stop(); sampled = null; }
            who.Remove();
        }

        public void ToggleBag()
        {
            if (Paused || phase != Phase.Checking || handling.Held != null || (!bag.IsOpen && (!belt.CanOpenBag || IsHeldUp))) return;
            bag.SetOpen(!bag.IsOpen);
            sounds.Click();
            if (!bag.IsOpen) return;
            now.Opened = true;
            mood.BagOpened();
            Tell(Signal.Opened);
        }

        private void Tap(Vector2 screenPosition)
        {
            if (Paused) return;
            if (!Physics.Raycast(view.ScreenPointToRay(screenPosition), out RaycastHit hit, 100)) { PutBack(); return; }
            if (hit.collider.GetComponentInParent<LampButton>() is { } lamp) { lamp.Toggle(); sounds.Click(); return; }
            if (hit.collider.GetComponentInParent<ShowAllButton>() is { } all) { all.Press(); sounds.Click(); return; }
            if (handling.Held == null && !rig.LookIntoBag && hit.transform == monitor) { if (!rig.AtMonitor || !machine.Touch(hit.point)) Zoom(); return; }
            if (handling.Held == null && hit.collider.GetComponentInParent<Tv>() != null) { BreakWanted?.Invoke(); return; }
            if (phase != Phase.Checking) return;
            if (handling.Held != null && hit.collider.GetComponentInParent<AnalyserBox>() != null) { Test(); return; }
            if (handling.Held != null && handling.Held.Device != null && hit.collider.GetComponentInParent<Device>() == handling.Held.Device)
            {
                sounds.Click();
                handling.Held.Device.Tap(hit, screen);
                handling.Reframe();
                return;
            }
            if (handling.Held != null && handling.Held.Gadget != null && hit.collider.GetComponentInParent<BagItem>() == handling.Held)
            {
                Use(handling.Held);
                return;
            }
            if (handling.Held != null) PutBack();
            else if (hit.collider.GetComponentInParent<BagItem>() is { } item) PickUp(item);
            else if (hit.collider.GetComponentInParent<Bag>() != null && !bag.IsOpen) ToggleBag();
        }

        private void Use(BagItem item)
        {
            spoken = false;
            Gadget gadget = item.Gadget;
            bool wasOn = gadget.IsOn;
            gadget.Use(sounds);
            handling.Fit();
            Antic antic = antics.Use();
            if (gadget is Hideout hideout)
            {
                if (!gadget.IsOn) return;
                hud.ShowItem($"{item.Definition.DisplayName}, with {hideout.Inside?.name ?? "nothing in it"}");
                Say(Lines.Hiding(hideout.Inside?.looks), Weight.Important);
                Gesture(hideout.Inside.HasValue ? Rules.Gesture.Facepalm : Rules.Gesture.Laugh);
                Mutter(hideout.Inside is not { } found ? Grunt.Hmm : found.alive ? Grunt.Ooh : Grunt.Aha);
                return;
            }
            gadget.Wear();
            // Whoever keeps at it gets to see it sooner or later.
            if (gadget.Surprise != null && !gadget.Surprise.Happened && (item.Quirks.Surprising || antic == Antic.Encore))
            {
                gadget.Surprise.Appear();
                sounds.Play(gadget.Surprise.Noise);
                if (gadget.Surprise.Foams) hud.Glass.Foam();
                Hear(crowd.Laugh("surprise " + gadget.Surprise.Id));
                Say(Lines.Surprise(gadget.Surprise.Id), Weight.Important);
                Gesture(Rules.Gesture.Startle);
                Mutter(Grunt.Oh);
            }
            else if (antic != Antic.None && (!spoken || antic == Antic.Noticed)) React(antic);
            else if (!spoken && gadget.IsOn && (!wasOn || gadget is not Garment))
            {
                // A stain that was there all along is your fault as well.
                if (gadget is Garment && item.Quirks.Flaw == Garment.OldStain) Say(Lines.OldStain);
                else if (Time.time > nextUseRemark && Lines.Using(item.Inspected.Spec) is { } remark) { Say(remark); nextUseRemark = Time.time + 4; }
                Gesture(Manners.Using(item.Inspected.Spec));
            }
        }

        private void Suffer(Effect effect)
        {
            BagItem item = handling.Held;
            if (effect is not (Effect.TakenOff or Effect.Sipped or Effect.Flicker)) Hear(crowd.Laugh(effect is Effect.Drunk or Effect.Emptied or Effect.Tasted ? "eating" : effect.ToString()));
            switch (effect)
            {
                case Effect.Shades: case Effect.Cosy: case Effect.TakenOff: hud.Glass.Wear(effect); break;
                case Effect.Kiss: hud.Glass.Kiss(); Mutter(Grunt.Oops); break;
                case Effect.Flicker: hud.Glass.Flicker(); sounds.Play(Noise.Buzz); break;
                case Effect.Foam: hud.Glass.Foam(); break;
                case Effect.Tasted:
                    mood.Tasted();
                    hud.ShowItem(item.Definition.DisplayName + " (tested)");
                    if (item.Gadget is Stages { IsCrunchy: true }) Mutter(Grunt.Chew);
                    break;
                case Effect.Drunk: case Effect.Sipped: case Effect.Emptied: case Effect.Wired:
                    mood.Tasted();
                    hud.ShowItem(item.Definition.DisplayName + " (tested)");
                    if (!sounds.Mutter(effect is Effect.Drunk or Effect.Emptied ? Grunt.Gulp : Grunt.Sip)) sounds.Play(Noise.Gulp);
                    if (effect == Effect.Wired) { rig.Unsettle(effect); Say(Lines.Wired, Weight.Important); }
                    else if (effect == Effect.Emptied) { Say(Lines.Emptied, Weight.Important); later = Grunt.Burp; laterAt = Time.time + 2.2f; }
                    else if (Time.time > nextUseRemark) { Say(Lines.Drunk); nextUseRemark = Time.time + 5; }
                    Gesture(Rules.Gesture.Reach);
                    break;
                case Effect.Snow: hud.Glass.Snow(); Say(Lines.Snowed, Weight.Important); Gesture(Rules.Gesture.Facepalm); Mutter(Grunt.Ooh); break;
                case Effect.Mist: hud.Glass.Mist(); Say(Lines.Misted, Weight.Important); Gesture(Rules.Gesture.CoverEyes); Mutter(Grunt.Cough); break;
                case Effect.Woozy: rig.Unsettle(effect); Say(Lines.Woozy, Weight.Important); Gesture(Rules.Gesture.Lean); Mutter(Grunt.Ugh); break;
                case Effect.Splash:
                    hud.Glass.Splash(16);
                    mood.Soaked();
                    Say(Lines.Soaked, Weight.Important);
                    Gesture(Rules.Gesture.Startle);
                    Mutter(Grunt.Ugh);
                    break;
                case Effect.Squirt:
                    mood.Soaked();
                    Say(Lines.Squirted, Weight.Important);
                    Gesture(Rules.Gesture.CoverEyes);
                    Mutter(Grunt.Laugh);
                    break;
                case Effect.Stain:
                    Garment clothes = bag.ClothesNear(item.transform.position);
                    // With nothing else around, it is the officer who is closest.
                    if (clothes == null) { hud.Glass.Splash(4); Mutter(Grunt.Ugh); break; }
                    clothes.Stain(((Squirter)item.Gadget).Colour);
                    mood.Stained();
                    Say(Lines.Stained, Weight.Important);
                    Gesture(Rules.Gesture.Facepalm);
                    Mutter(Grunt.Oops);
                    break;
            }
        }

        public void PickUp(BagItem item)
        {
            if (phase != Phase.Checking || handling.Held != null) return;
            fromPocket = false;
            heldFrom = trays.Find(t => t.Item == item);
            if (heldFrom != null) heldFrom.Release();
            else bag.TakeOut(item);
            handling.PickUp(item);
            TakeInHand(item);
            if (now.Encounter == Encounter.Finder && item.Definition == now.Extra) Say(Lines.FromTheBin, Weight.Important);
            else Say(Lines.About(item.Inspected.Spec), Weight.SmallTalk);
            Gesture(Manners.Shown(item.Inspected.Spec));
            Mutter(Random.value < .5f ? Grunt.Hmm : Grunt.Mhm, .12f);
            Hear(crowd.Search());
            Tell(Signal.Picked, item.Inspected.Spec);
        }

        private void TakeInHand(BagItem item)
        {
            turned = 0;
            antics = new Antics();
            sounds.Click();
            mood.Picked(inspection.IsForbidden(item.Inspected));
            if (item.Note != null) hud.PinNote(item.Note.Medicine);
            hud.ShowItem(item.Cover != null ? $"\"{item.Cover.Book.title}\" by {item.Cover.Book.author}" : item.Definition.DisplayName);
        }

        private bool CanAskQuick(BagItem item) => analyser.CanAsk(Question.Drug, item.Inspected, Seen(item, out _));
        private bool CanTest => !Paused && handling.Held != null && !analyser.IsBusy && machine.Can(MachineFeature.Analyser);

        /// <summary>Shows what can be asked, or the verdicts again.</summary>
        public void Test()
        {
            if (!hud.IsAsking && !CanTest) return;
            hud.IsAsking = !hud.IsAsking;
            sounds.Click();
        }

        /// <summary>Puts a bit of it in the analyser. The rest stays in your hand, and nobody has to wait for the answer.</summary>
        public void Ask(Question question)
        {
            hud.IsAsking = false;
            if (!CanTest) return;
            BagItem item = handling.Held;
            Substance substance = Seen(item, out Hideout.Content? inside);
            if (!analyser.CanAsk(question, item.Inspected, substance)) return;
            analyser.Asked(question, item.Inspected, substance);
            now.Report = null;
            now.Tested = true;
            sampled = now;
            doubted = item.Inspected;
            analyser.Begin(Analyser.Ask(question, item.Inspected, item.Definition.DisplayName, substance, inside?.report));
            sounds.Play(Noise.Clunk);
            mood.Snooped();
            Say(Lines.Sampled);
            Tell(Signal.Tested, item.Inspected.Spec);
        }

        /// <summary>The powder or the pills that lie open in something. Null when there are none to be seen.</summary>
        private static Substance Seen(BagItem item, out Hideout.Content? inside)
        {
            inside = item.Gadget is Hideout { IsOn: true } open ? open.Inside : null;
            // The bag in a hollow book can be seen as soon as it is open.
            if (item.Inspected.Spec.Id == "HollowBook" && item.Gadget != null && item.Gadget.IsOn) return item.Inspected.Threat == Threat.Drugs ? Substance.Dull : Substance.Flour;
            return inside?.Substance;
        }

        private bool IsHeldUp => Time.time < heldUntil;

        /// <summary>Nobody has to wait, or is sent away, before something of theirs has been tested.</summary>
        private bool CanSend => !Paused && phase == Phase.Checking && handling.Held == null && other == null && now.Tested && !IsHeldUp && !mission.IsTutorial;

        /// <summary>The other room is for what the analyser could not say for certain. They do not want to hear about socks.</summary>
        private bool IsDoubtful(Case who) => Machine.HasOtherRoom(mission.Airport.MachineLevel) && !who.Searched && who.Doubts.Count > 0;

        /// <summary>They wait beside the belt while the machine thinks, and the next one may come.</summary>
        public void StepAside()
        {
            if (!CanSend || !Machine.LetsAside(mission.Airport.MachineLevel)) return;
            Say(Lines.SteppedAside, Weight.Important);
            mood.Parked();
            PutAside();
            other.Figure.WalkTo(Corner);
            nextAside = Time.time + Random.Range(16f, 26f);
        }

        /// <summary>Somebody else may look at them: whoever is at the desk, or whoever waits beside it.</summary>
        public void SendAway()
        {
            if (Paused || IsHeldUp) return;
            if (other == null)
            {
                if (!CanSend || !IsDoubtful(now)) return;
                PutAside();
            }
            else if (room.IsTaken || !IsDoubtful(other)) return;
            sounds.Click();
            other.Called = false;
            SayAs(other, Lines.SentAway);
            Figure gone = other.Figure;
            gone.Interest = null;
            gone.WalkTo(Gate, () => gone.gameObject.SetActive(false));
            room.Enter();
        }

        private void PutAside()
        {
            bag.SetOpen(false);
            sounds.Click();
            other = now;
            other.TakeLuggage(belt.Load);
            other.Figure.Interest = null;
            now = null;
            belt.Clear();
            hud.ShowPassport(null, null);
            hud.ShowBody(null, null);
            arch.Report(null);
            phase = Phase.Between;
            nextStep = Time.time + Breath;
        }

        /// <summary>They are next, as soon as the belt is free.</summary>
        public void CallBack()
        {
            if (Paused || other == null || room.IsTaken) return;
            other.Called = true;
            sounds.Click();
        }

        /// <summary>Back to the desk with everything, as if they had never left it.</summary>
        private void Resume()
        {
            RemovePassenger();
            now = other;
            other = null;
            now.Called = false;
            now.ReturnLuggage(belt.Load);
            belt.Resume(trays.Select(tray => tray.transform));
            hud.ForgetNotes();
            machine.Expect(count - 1, bag.GetComponentsInChildren<BagItem>(), mission.AllItems.Select(i => i.DisplayName).Distinct().ToList(), new SeededRandom(unchecked(seed + count)));
            hud.ShowPassport(person, photo.Take(person.Appearance), now.Regular?.Stamp);
            if (now.BodyScanned) ShowBody();
            phase = Phase.Arriving;
            aside = false;
            figure.WalkTo(Desk, () => { phase = Phase.Checking; Say(Lines.CalledBack); });
        }

        /// <summary>They have gone through all of it in there.</summary>
        private void Return()
        {
            Case who = other;
            if (OtherRoom.Wants(who.Inspection))
            {
                who.Inspection.HandOver();
                other = null;
                hud.Announce(DrawFrom(Lines.Kept));
                Close(who);
                Forget(who);
                // One bag less to think about, and everybody else gets ahead.
                line?.Next();
                return;
            }
            who.Searched = true;
            who.Mood.Accused();
            who.Figure.gameObject.SetActive(true);
            nextAside = Time.time + Random.Range(30f, 40f);
            if (room.Apologise(Random.value) == Temper.Storming)
            {
                who.Figure.WalkTo(Counter, () =>
                {
                    if (other != who) return;
                    HoldUp();
                    who.Figure.Do(Rules.Gesture.ShakeHead);
                    SayAs(who, Lines.Storming);
                });
                return;
            }
            who.Figure.WalkTo(Corner);
            Person stern = Person.Random(new SeededRandom(unchecked(seed * 31 + room.Wrong)));
            colleague = Instantiate(figurePrefab, Gate, Quaternion.identity);
            colleague.Build(stern.Appearance, true);
            colleague.Mood = -.6f;
            Figure officerThere = colleague;
            officerThere.WalkTo(Counter, () =>
            {
                HoldUp();
                SayAs(officerThere, stern, DrawFrom(Lines.ToldOff));
            });
        }

        /// <summary>Nothing moves while somebody has a word with you.</summary>
        private void HoldUp()
        {
            heldUntil = Time.time + room.Hold;
            // You look up from the bag when you are spoken to like that.
            PutBack();
            if (phase == Phase.Checking) bag.SetOpen(false);
            sounds.Bad();
        }

        /// <summary>Looks after everybody who is not at the desk.</summary>
        private void Mind()
        {
            bool inRoom = room.IsTaken;
            if (colleague != null && !IsHeldUp && heldUntil > 0 && !colleague.IsWalking)
            {
                GameObject leaving = colleague.gameObject;
                colleague.WalkTo(Gate + new Vector3(4, 0, 0), () => Destroy(leaving));
                colleague = null;
            }
            if (other == null) return;
            if (room.Search(Time.deltaTime)) { Return(); if (other == null) return; }
            other.Mood.Wait(Time.deltaTime, Irritation);
            other.Figure.Mood = other.Mood.Value;
            bool there = other.Figure.gameObject.activeSelf;
            // It is carried by its owner, more or less.
            other.Luggage.gameObject.SetActive(there);
            other.Carry(Time.deltaTime * 14);
            if (!there || inRoom || IsHeldUp) return;
            Vector3 place = rig.LookIntoBag ? BehindAnalyser : Corner;
            if (!other.Figure.IsWalking && (other.Figure.transform.position - place).sqrMagnitude > .1f) other.Figure.WalkTo(place);
            if (Time.time < nextAside || hud.IsSaying || now != null && talk.IsBusy(Time.time)) return;
            nextAside = Time.time + Random.Range(20f, 32f);
            SayAs(other, other.Report != null && !other.Called ? Lines.AsideDone : Lines.Aside);
        }

        private void Print()
        {
            if (!Paused && phase == Phase.Checking && rig.AtMonitor) machine.Print();
        }

        private void SwapView()
        {
            if (!Paused && rig.AtMonitor) machine.Swap();
        }

        /// <summary>Asks for what the body scanner found.</summary>
        private void AskFor(BodyPlace place)
        {
            if (Paused || phase != Phase.Checking || handling.Held != null || bag.IsOpen) return;
            BagItem item = bag.Pocketed.FirstOrDefault(p => p.place == place).item;
            if (item == null || item.Inspected.ScannedAlone) return;
            heldFrom = null;
            fromPocket = true;
            item.transform.SetPositionAndRotation(figure.transform.position + Pocket, Quaternion.identity);
            item.gameObject.SetActive(true);
            handling.PickUp(item);
            TakeInHand(item);
            Say(Lines.Pocketed, Weight.Important);
            Tell(Signal.Picked, item.Inspected.Spec);
        }

        private void ShowBody()
        {
            hud.ShowBody(bag.Pocketed.Where(p => p.item != null && !p.item.Inspected.ScannedAlone && p.item.Inspected.Verdict != Verdict.Bin && p.item.Inspected.Verdict != Verdict.Police)
                .Select(p => new BodyPicture.Spot(p.place, ColourOf(p.item), p.item.Inspected.Verdict == Verdict.Ok)), now.Posture);
            arch.Report(bag.Pocketed.Count > 0);
        }

        private static Color ColourOf(BagItem item) => (item.GetComponentInChildren<XRayPart>(true) is { } part ? part.Material : XRayMaterial.Other) switch
        {
            XRayMaterial.Metal => Palette.MetalLamp, XRayMaterial.Organic => Palette.OrganicLamp, XRayMaterial.Liquid => Palette.LiquidLamp, _ => Palette.MachineTrim
        };

        /// <summary>To where it came from, which may be the bag, a tray or a pocket.</summary>
        private void Return(BagItem item, bool toLid)
        {
            if (fromPocket) item.HideIn(figure.transform, Pocket);
            else if (heldFrom != null) heldFrom.Hold(item);
            else if (toLid) bag.PutInLid(item);
            else bag.PutBack(item);
        }

        /// <summary>Puts the held item back where it was, without deciding anything.</summary>
        public void PutBack()
        {
            if (handling.Held == null) return;
            BagItem item = handling.Release();
            Return(item, false);
            hud.ShowItem(null);
            sounds.Click();
        }

        public void Judge(Verdict verdict)
        {
            if (handling.Held == null) return;
            BagItem item = handling.Release();
            Tell(Signal.LookedAt, item.Inspected.Spec);
            hud.ShowItem(null);
            inspection.Judge(item.Inspected, verdict);
            mood.Judged(inspection.IsForbidden(item.Inspected), verdict);
            switch (verdict)
            {
                case Verdict.Ok:
                    Return(item, true);
                    sounds.Good();
                    Say(Lines.Approved);
                    Gesture(Rules.Gesture.Nod);
                    break;
                case Verdict.Bin:
                    item.VanishInto(bin);
                    sounds.Thud();
                    if (CanBeFound(item)) lastBinned = item.Definition;
                    Say(Lines.Binned, Weight.Important);
                    Gesture(Rules.Gesture.Facepalm);
                    break;
                case Verdict.Police:
                    item.VanishInto(bin);
                    CallPolice();
                    break;
            }
            if (now.BodyScanned && phase == Phase.Checking) ShowBody();
            Tell(verdict == Verdict.Ok ? Signal.Approved : verdict == Verdict.Bin ? Signal.Binned : Signal.Police, item.Inspected.Spec);
        }

        /// <summary>Only what is wrong in itself can be found again. Papers and screens belong to somebody.</summary>
        private bool CanBeFound(BagItem item) =>
            item.Note == null && item.Device == null && !(item.Gadget is Hideout) && !(item.Gadget is MedicineBottle) && inspection.Protocol.For(item.Inspected.Spec.Threat) == Verdict.Bin;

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
            if (now.BodyScanned) ShowBody();
            Say(Lines.Tray);
            Tell(Signal.SentToTray, item.Inspected.Spec);
        }

        private void CallPolice()
        {
            phase = Phase.Leaving;
            bag.SetOpen(false);
            sounds.Alarm();
            figure.HandsUp = true;
            Hear(crowd.Arrest());
            Say(Lines.Police, Weight.Important);
            officer = Instantiate(figurePrefab, Gate, Quaternion.identity);
            officer.Build(Appearance.Random(new SeededRandom(seed + count)), true);
            officer.Interest = figure.transform;
            officer.WalkTo((aside ? BesideBag : Desk) + new Vector3(3.6f, 0, 0), () =>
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
            if (now.Passenger == mission.Halfway && career) notice = Lines.SuitcaseGone;
            if (now.Encounter == Encounter.Perfect)
            {
                if (!now.Opened) mood.Ignored();
                Say(now.Opened ? Lines.PerfectSeen : Lines.PerfectIgnored, Weight.Important);
            }
            else Say(mood.Value > 0 ? Lines.GoodbyeHappy : Lines.GoodbyeSour);
            figure.WalkTo(Gate, Finish);
        }

        private void Finish()
        {
            InspectionResult result = Close(now);
            Tell(Signal.Left);
            again = mission.IsTutorial && result.Mistakes.Count > 0;
            if (length > 0) hud.ShowProgress((again ? count - 1f : other != null ? count - 1f : count) / length);
            if (again) notice = "Not quite. " + mission.Describe(result.Mistakes).Replace("\n", " ") + " We have asked them to come again.";
            hud.ShowPassport(null, null);
            hud.ShowBody(null, null);
            arch.Report(null);
            phase = Phase.Between;
            nextStep = Time.time + (IsLast && !again && other == null ? LastBreath : Breath);
        }

        /// <summary>Writes down how it went, and lets everybody know.</summary>
        private InspectionResult Close(Case who)
        {
            InspectionResult result = who.Inspection.Finish();
            foreach (Consequence news in Log.Add(result, who.Person.Name)) hud.Announce(news.Severity > ShiftLog.MaxSeverity ? Draw(repeated) : Lines.Announcement(news.Mistake, news.Severity));
            if (career && !mission.IsYours(who.Passenger))
                met.Add(Regular.Of(who.Identity, who.Inspection, result, mission.Airport.DisplayName, spec => mission.AllItems.First(i => i.Spec == spec).DisplayName, who.Passenger.IsSomebody ? who.Person.Name : ""));
            hud.ShowGrade(who.Person.Name, result);
            if (result.Mistakes.Count == 0) { sounds.Good(); Mutter(Grunt.Mhm, .15f); } else sounds.Bad();
            return result;
        }

        /// <summary>The next one, please. After the last one, everybody gets to hear what the loudspeaker has to say about it.</summary>
        private void GoOn()
        {
            if (IsHeldUp) { nextStep = heldUntil + Breath; return; }
            if (other != null && !room.IsTaken && (other.Called || IsLast)) { Resume(); return; }
            if (other != null && IsLast) { nextStep = Time.time + Breath; return; }
            if (again || !IsLast) Next();
            else if (hud.IsAnnouncing) nextStep = Time.time + LastBreath;
            else MissionOver?.Invoke();
        }

        /// <summary>Reacts to what has nothing to do with security.</summary>
        private void React(Antic antic)
        {
            if (antic == Antic.None) return;
            switch (antic)
            {
                case Antic.Again: Say(Lines.Again); break;
                case Antic.Encore: Say(Lines.Encore); break;
                case Antic.Shaken: Say(Lines.Shaken); break;
                case Antic.Stared: Say(Lines.Stared); Mutter(Grunt.Hmm); break;
                case Antic.Noticed: if (!hud.IsAnnouncing) hud.Announce(Draw(noticed)); Mutter(Grunt.Oops); break;
            }
            if (antic is Antic.Encore or Antic.Shaken) Hear(crowd.Laugh("antics"));
            Gesture(Manners.About(antic));
        }

        private void Gesture(Gesture what)
        {
            figure.Do(what);
            if (!talk.IsBusy(Time.time) && Manners.Sound(what) is { } sound) talk.Began(Time.time, sounds.React(sound, Voice.For(person.Appearance.voicePitch).Id));
        }

        private static string Draw(Deck deck) => deck.Draw(count => Random.Range(0, count));

        /// <summary>The officer, who never says a word, and is not that talkative without them either.</summary>
        private void Mutter(Grunt grunt, float chance = 1)
        {
            // What is in the mouth is always heard.
            bool mouth = grunt is Grunt.Chew or Grunt.Burp or Grunt.Cough;
            if (!mouth && (Time.time < nextMutter || Random.value > chance)) return;
            if (sounds.Mutter(grunt)) nextMutter = Time.time + Random.Range(MutterAfter, MutterAfter * 2);
            nextYawn = Time.time + Random.Range(YawnAfter, YawnAfter * 2);
        }

        /// <summary>Says one of them, if they feel like it and are not saying something already. What is important is said afterwards.</summary>
        private void Say(string[] lines, Weight weight = Weight.Reaction)
        {
            spoken = true;
            now.NextRemark = Mathf.Max(now.NextRemark, Time.time + Talk.Silence(person.Talkative));
            // Everybody else listens when somebody has a word with the officer.
            if (IsHeldUp || Random.value > Talk.Chance(weight, person.Talkative)) return;
            string text = DrawFrom(lines);
            if (talk.Wants(text, Time.time, weight, mood.Value < Furious)) Say(text);
        }

        private void Say(string line) => talk.Began(Time.time, SayAs(figure, person, line));

        /// <summary>Somebody who is not at the desk. There is no small talk with them, so they always finish.</summary>
        private void SayAs(Case who, string[] lines) => who.Talk.Began(Time.time, SayAs(who.Figure, who.Person, DrawFrom(lines)));

        private float SayAs(Figure who, Person voice, string line)
        {
            float reading = Hud.ReadingTime(line), speaking = sounds.Speak(line, voice, reading);
            hud.Say(line, Mathf.Max(reading, speaking + .4f));
            who.Talk(speaking);
            speaker = who;
            return speaking;
        }

        private void Update()
        {
            bool checking = !Paused && phase == Phase.Checking, holding = handling.Held != null;
            float wanted = checking && !holding && !IsHeldUp ? Mathf.Clamp(hud.BeltButtons + pointer.BeltKeys, -1, 1) : 0;
            if (wanted != 0 && bag.IsOpen) bag.SetOpen(false);
            // Whoever has left takes the bag along.
            belt.Drive = phase >= Phase.Leaving && inspection != null && !inspection.PoliceCalled && !IsHeldUp ? 1 : wanted;
            sounds.Hum(belt.Speed);
            if (!Paused && phase is (Phase.Checking or Phase.Leaving) && talk.Due(Time.time) is { } waiting) Say(waiting);

            rig.LookIntoBag = holding || (bag != null && bag.IsOpen);
            rig.FaceComplaint = mission != null && IsHeldUp;
            if (rig.LookIntoBag || rig.FaceComplaint || phase == Phase.Between || mission == null) rig.AtMonitor = false;
            hud.MakeRoomForBag(rig.LookIntoBag);
            hud.MakeRoomForMonitor(rig.AtMonitor);
            hud.ShowControls(checking && !holding, belt.CanOpenBag, bag != null && bag.IsOpen);
            Prompt prompt = phase == Phase.Checking || phase == Phase.Leaving ? guide?.Current : null;
            hud.ShowPrompt(prompt);
            PointAt(prompt);

            if (checking)
            {
                mood.Wait(Time.deltaTime, Irritation, bag.IsOpen || holding);
                // Listening to the supervisor is nobody's fault.
                if (line != null && prompt?.Until != Signal.Acknowledged) Hold(Time.deltaTime);
                hud.AllowPrinting(machine.CanPrint);
                if (!now.BodyScanned && machine.Can(MachineFeature.BodyScanner) && figure.transform.position.x > arch.transform.position.x)
                {
                    now.BodyScanned = true;
                    ShowBody();
                    sounds.Play(bag.Pocketed.Count > 0 ? Noise.Warning : Noise.Beep);
                    Tell(Signal.BodyScanned);
                }
                if (!now.AtDesk && belt.Position > Belt.Start + 2) { now.AtDesk = true; figure.WalkTo(Desk); }
                // The lid would hide their face, and that is half the fun.
                if (now.AtDesk && aside != rig.LookIntoBag) { aside = rig.LookIntoBag; figure.WalkTo(aside ? BesideBag : Desk); }
                figure.Interest = holding ? handling.Held.transform : bag.IsOpen ? bag.transform : null;
                if (Time.time > now.NextRemark && !holding) Say(Lines.Waiting, Weight.SmallTalk);
                if (holding) React(antics.Wait(Time.deltaTime));
                if (Time.time > nextYawn) Mutter(Random.value < .5f ? Grunt.Yawn : Grunt.Hum);
                if (later is { } soon && Time.time > laterAt) { Mutter(soon); later = null; }
            }
            if (!Paused && mission != null) crowd.Pass(Time.deltaTime);
            if (!Paused && analyser.Think(Time.deltaTime) is { } ready)
            {
                sampled.Report = ready;
                if (ready.Unclear) sampled.Doubts.Add(doubted); else sampled.Doubts.Remove(doubted);
                if (sampled == other) nextAside = Mathf.Min(nextAside, Time.time + 2);
                sampled = null;
                box.Tell(ready);
                sounds.Play(ready.Forbidden ? Noise.Warning : Noise.Beep);
            }
            if (!Paused && mission != null) Mind();
            if (!Paused) now?.Land(Time.deltaTime * 22);
            box.IsWanted = bag != null && (bag.IsOpen || holding) && phase == Phase.Checking;
            if (box.isActiveAndEnabled) box.Work(analyser);
            hud.ShowTest(mission != null && machine.Can(MachineFeature.Analyser), !analyser.IsBusy);
            hud.ShowReport(sampled == now ? analyser : null, phase == Phase.Checking ? now.Report : null);
            bool sending = phase == Phase.Checking && now != null && CanSend;
            hud.ShowSending(sending && Machine.LetsAside(mission.Airport.MachineLevel), sending && IsDoubtful(now));
            hud.ShowHeldUp(mission != null && IsHeldUp);
            hud.ShowAside(other, room.IsTaken, other != null && IsDoubtful(other), sampled != null && sampled == other ? analyser.Progress : (float?)null);
            if (line != null) hud.ShowQueue(line, crowd);
            queueScreen.Show(mission == null ? null : line, crowd, !rig.LookIntoBag);
            if (holding) hud.AllowQuick(CanAskQuick(handling.Held));
            if (figure != null) figure.Mood = mood.Value;
            if (!Paused && phase == Phase.Between && Time.time > nextStep) GoOn();
            if (mission != null && Time.time > nextNotice && !hud.IsAnnouncing && !(IsLast && phase == Phase.Between))
            {
                nextNotice = Time.time + Random.Range(75, 110);
                hud.Announce(Draw(announcements));
            }
        }

        /// <summary>How the queue feels about it. Nobody waits in the tutorial.</summary>
        private float Irritation => line == null ? 0 : crowd.Ease(line.Irritation);

        /// <summary>Those who wait have seen something, and make themselves heard.</summary>
        private void Hear(Stir stir)
        {
            if (stir == Stir.None || line == null || line.Length == 0) return;
            if (stir == Stir.Laugh) sounds.Murmur(Grunt.Laugh, line.Length);
            else if (stir is Stir.Sigh or Stir.Bored) sounds.Murmur(Grunt.Sigh, line.Length);
            // The silence says enough, and one comment at a time is enough of the others too.
            if (Time.time < nextHeckle && stir != Stir.Hush) return;
            string text = DrawFrom(stir switch { Stir.Laugh => Lines.QueueLaughs, Stir.Bored => Lines.QueueBored, Stir.Sigh => Lines.QueueSighs, _ => Lines.QueueHushed });
            nextHeckle = Time.time + Random.Range(14f, 24f);
            queueScreen.Say(text);
            // The TV is out of sight behind the bag.
            if (rig.LookIntoBag) hud.SayFromQueue(text);
            sounds.Heckle(text);
        }

        private string DrawFrom(string[] lines)
        {
            if (!said.TryGetValue(lines, out Deck deck)) said[lines] = deck = new Deck(lines);
            return Draw(deck);
        }

        /// <summary>Time passes for everybody else as well.</summary>
        private void Hold(float seconds)
        {
            for (int missedFlights = line.Wait(seconds); missedFlights > 0; missedFlights--)
            {
                Log.Miss();
                hud.Announce(Draw(missed));
            }
        }

        private void LateUpdate()
        {
            if (speaker != null) hud.PointBubbleAt(speaker.HeadPosition + new Vector3(0, -.7f, 0), 1.8f, view, handling.Held != null && (handling.Held.Device != null || handling.Held.Note != null || handling.Held.Gadget is { } gadget && (gadget.Spread.HasValue || gadget.Surprise != null && gadget.Surprise.isActiveAndEnabled)));
        }

        private void PointAt(Prompt prompt)
        {
            Spot spot = prompt?.Spot ?? Spot.Nothing;
            // Whatever is in the bag cannot be reached until it is open.
            bool atBag = spot == Spot.Bag || spot == Spot.Item;
            if (atBag && !bag.IsOpen && trays.Count == 0) spot = Spot.Open;
            Transform target = spot switch
            {
                Spot.Lamps => lamps,
                Spot.Monitor => monitor,
                Spot.Bag => bag.transform,
                Spot.Item when handling.Held == null => belt.Load.GetComponentsInChildren<BagItem>().FirstOrDefault(i => Guide.IsAbout(i.Inspected.Spec, prompt.Item))?.transform,
                _ => null
            };
            if (target != null) hud.PointAt(spot == Spot.Monitor ? target.TransformPoint(0, .5f, 0) : target.position, view);
            else hud.PointAt(spot);
        }
    }
}
