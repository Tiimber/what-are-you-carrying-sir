using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using Wayc.Rules;

namespace Wayc.Game
{
    /// <summary>
    /// The menus, all of them on the TV. A mission is set up while the TV fills the view, then the camera backs away
    /// to the desk. A break goes the other way.
    /// </summary>
    public sealed class TvMenu : MonoBehaviour
    {
        private const float CheckingIn = .9f;
        private const float FlightTime = 3.2f;

        [SerializeField] private Tv tv;
        [SerializeField] private CameraRig rig;
        [SerializeField] private Checkpoint checkpoint;
        [SerializeField] private PointerInput pointer;
        [SerializeField] private Hud hud;
        [SerializeField] private Sounds sounds;
        [SerializeField] private MissionDefinition tutorial;
        [SerializeField] private StoryDefinition story;
        private ProfileFile file;
        private Profiles profiles;
        private Career career;
        private MissionDefinition current;
        private Camera view;
        private bool onBreak, loading, atWork;
        private int visiting;

        private void Start()
        {
            view = rig.GetComponent<Camera>();
            pointer.Tapped += Tap;
            pointer.BackPressed += () => { if (onBreak && rig.Settled) Resume(); };
            hud.BreakPressed += TakeBreak;
            checkpoint.BreakWanted += TakeBreak;
            checkpoint.MissionOver += ShowResult;
            checkpoint.Learned += () => file.Save(profiles);
            file = new ProfileFile(Application.persistentDataPath);
            profiles = file.Load();
            rig.Watch(tv, true);
            GoToTv();
            ShowProfiles(profiles.Chosen);
        }

        private void OnDestroy() => Time.timeScale = 1;

        private void GoToTv()
        {
            rig.AtTv = true;
            checkpoint.Paused = true;
            hud.Show(false);
            sounds.Pause(true);
            Time.timeScale = 0;
        }

        private void LeaveTv()
        {
            rig.AtTv = false;
            sounds.Pause(false);
            Time.timeScale = 1;
        }

        /// <summary>Who is playing. Everybody has a locker with a career in it.</summary>
        private void ShowProfiles(int chosen)
        {
            onBreak = atWork = false;
            current = null;
            var list = Enumerable.Range(0, Profiles.Count).Select(i =>
            {
                Profile p = profiles[i];
                Career c = CareerOf(p);
                return ($"{i + 1}. {(p.IsEmpty ? "Empty locker" : story.Ranks[c.Rank].title)}", p.IsEmpty ? "FREE" : $"DAY {c.Worked + 1}", p.IsEmpty ? Palette.LiquidLamp : Palette.MetalLamp, i == chosen, (Action)(() => ShowProfiles(i)));
            }).ToArray();
            (string, Action) start = ("Clock in", () => ClockIn(chosen)), quit = ("Quit", Application.Quit);
            if (profiles[chosen].IsEmpty) tv.ShowList("Who is working today?", "Nobody has this locker. It comes with a uniform, a badge and somebody else's sandwich.", list, start, quit);
            else tv.ShowList("Who is working today?", Describe(chosen), list, start, ("Empty the locker", () => AskToEmpty(chosen)), quit);
        }

        private Career CareerOf(Profile profile)
        {
            Career its = story.NewCareer();
            its.Load(profile.Career);
            return its;
        }

        private string Describe(int number)
        {
            Career c = CareerOf(profiles[number]);
            return $"{story.Stops[c.Stop].airport.DisplayName}\nDays worked: {c.Worked}\nAirports reached: {c.Farthest + 1} of {story.Stops.Count}\nWarnings: {c.Warnings} of {Career.MaxWarnings}";
        }

        private void ClockIn(int number)
        {
            profiles.Chosen = number;
            file.Save(profiles);
            checkpoint.Player = profiles.Current;
            career = CareerOf(profiles.Current);
            visiting = WhereAt(career.Stop);
            ShowMain();
        }

        private void AskToEmpty(int number) => tv.ShowMenu($"Empty locker {number + 1}?", $"{story.Ranks[CareerOf(profiles[number]).Rank].title}\n{Describe(number)}\n\nAll of it will be gone, and everything will be explained again. Nobody keeps a copy.",
            ("Leave it", () => ShowProfiles(number)), ("Empty it", () => { profiles[number].Clear(); file.Save(profiles); ShowProfiles(number); }));

        private void ShowMain()
        {
            onBreak = atWork = false;
            current = null;
            tv.ShowMenu("What are you carrying, sir?", profiles.Current.IsEmpty ? "Welcome to your first day. There is a tutorial. It is shorter than the queue." : "We are hiring at several airports. No questions asked, which is ironic.",
                ("Your career", ShowCareer), ("Visit an airport", () => ShowWorld(visiting)), ("Tutorial", () => Play(tutorial)), ("Change locker", () => ShowProfiles(profiles.Chosen)), ("Quit", Application.Quit));
        }

        /// <summary>The place of a stop among all the airports in the world.</summary>
        private int WhereAt(int stop) => Mathf.Max(0, story.World.ToList().FindIndex(w => w.airport == story.Stops[stop].airport));

        private StoryDefinition.Stop Stop => story.Stops[career.Stop];
        private string RankTitle => story.Ranks[career.Rank].title;

        /// <summary>Where you are in the job, and the way there.</summary>
        private void ShowCareer()
        {
            onBreak = false;
            atWork = true;
            current = null;
            MissionDefinition today = Stop.shift;
            string text = $"{RankTitle}. {today.DisplayName}, {Stop.passengers} passengers.{(career.Laps == 0 && career.Stop > 0 ? " Your suitcase was last seen here." : "")}\nWarnings: {career.Warnings} of {Career.MaxWarnings}. Days worked: {career.Worked}.";
            tv.Map.Show(story.Stops.Select(s => s.airport).ToList(), career.IsOpen, career.Stop, career.Stop);
            if (career.Worked == 0) tv.ShowMap(Stop.airport.DisplayName, text, null, ("Menu", ShowMain), ("Go to work", () => Brief(today, -1)));
            else tv.ShowMap(Stop.airport.DisplayName, text, null, ("Resign", AskToResign), ("Menu", ShowMain), ("Go to work", () => Brief(today, -1)));
        }

        /// <summary>Any airport there is, without the career.</summary>
        private void ShowWorld(int stop)
        {
            onBreak = atWork = false;
            current = null;
            visiting = stop;
            StoryDefinition.Destination there = story.World[stop];
            int all = story.World.Count;
            tv.Map.Show(story.World.Select(w => w.airport).ToList(), _ => true, 0, stop);
            tv.ShowMap(there.airport.DisplayName, $"{there.free.DisplayName}. As long as you like, and nobody is counting." + (story.Stops.Any(s => s.airport == there.airport) ? "" : "\nYour career never goes here. You can."),
                step => ShowWorld((stop + step + all) % all),
                ("Menu", ShowMain), ("Start", () => Brief(there.free, -1)));
        }

        private void AskToResign() => tv.ShowMenu("Resign?", "You will lose your rank, your chair and your parking space.\n\nYou can apply again at once. We are always hiring.",
            ("Stay", ShowCareer), ("Resign", () => { career.Restart(); profiles.Current.Meet(Array.Empty<Regular>()); SaveCareer(); ShowMain(); }));

        private void SaveCareer()
        {
            profiles.Current.Career = career.Save();
            file.Save(profiles);
        }

        /// <summary>The boss has an opinion about today.</summary>
        private void ShowDay()
        {
            string summary = Summary(), rank = RankTitle;
            int trouble = checkpoint.Log.Trouble, tolerated = Career.Tolerated(checkpoint.Log);
            DayResult result = career.Finish(checkpoint.Log);
            profiles.Current.Meet(checkpoint.Met);
            SaveCareer();
            GoToTv();
            checkpoint.Clear();
            string place = Stop.airport.DisplayName;
            (string heading, string text) = result switch
            {
                DayResult.Moved => ("Transferred", $"{Stop.letter}\n\nYour next airport is {place}. We have booked the cheapest flight."),
                DayResult.Promoted => ("Promoted: " + RankTitle, $"{story.Ranks[career.Rank].letter}\n\n{Stop.letter}"),
                DayResult.Finished => ("You have seen everything", $"That was your suitcase. Fourteen airports have searched it. One of them was you, and you did not read the label either.\n\nYou are {RankTitle.ToLowerInvariant()}, and there is nothing left to find. You may go round again. So may the suitcase."),
                DayResult.Demoted => ("Demoted", $"That was warning number {Career.MaxWarnings}. Please leave your chair and the good pen.\n\nYou are still {rank.ToLowerInvariant()}, but you will start it again at {place}."),
                _ => ("Warning", $"{summary}\nTrouble: {trouble}. We can live with {tolerated}.\nWarnings: {career.Warnings} of {Career.MaxWarnings}. Same again tomorrow.")
            };
            bool flies = result is DayResult.Moved or DayResult.Promoted && career.Stop > 0;
            MissionDefinition mission = current;
            void Page() => tv.ShowMenu(heading, text, flies ? ("To the gate", Travel) : ("Next day", ShowCareer), ("What happened", () => ShowLog(mission, 0, -1, Page)), ("Main menu", ShowMain));
            Page();
        }

        /// <summary>The flight to the next airport. The buttons work all the time, for those who have flown before.</summary>
        private void Travel()
        {
            ShowCareer();
            tv.Map.TakeOff(FlightTime, sounds.Good);
        }

        /// <summary>What to look out for, before a mission and in the middle of it. Tap a line to read more about it.</summary>
        private void Brief(MissionDefinition mission, int chosen)
        {
            Notice[] notices = mission.Protocol.Briefing.ToArray();
            var list = notices.Select((n, i) => (n.Title, n.Stamp.ToString().ToUpperInvariant(), ColourOf(n.Stamp), i == chosen, (Action)(() => Brief(mission, i)))).ToArray();
            string text = mission.Briefing != "" && chosen < 0 ? mission.Briefing : notices[Mathf.Max(0, chosen)].Details;
            if (onBreak) tv.ShowList("Look out for", text, list, ("Back to work", Resume), ("Back", ShowBreak));
            else tv.ShowList($"{mission.DisplayName}: look out for", text, list, ("Start shift", () => Play(mission)), ("Back", atWork ? ShowCareer : () => ShowWorld(visiting)));
        }

        private static Color ColourOf(Stamp stamp) => stamp switch
        {
            Stamp.Police => Palette.SodaRed, Stamp.Bin => Palette.ToyOrange, Stamp.Tray => Palette.MetalLamp, Stamp.Check => Palette.BrickButton, _ => Palette.LiquidLamp
        };

        public void TakeBreak()
        {
            // The tap that ended a break also lands on the TV, so nothing counts until the camera is back.
            if (current == null || loading || rig.AtTv || !rig.Settled) return;
            onBreak = true;
            GoToTv();
            ShowBreak();
        }

        private void ShowBreak()
        {
            MissionDefinition mission = current;
            // There is no starting over at work, only going home.
            if (atWork) tv.ShowMenu("Coffee break", Summary(), ("Back to work", Resume), ("What to look out for", () => Brief(mission, -1)), ("What happened", () => ShowLog(mission, 0, -1, ShowBreak)), ("Leave early", Leave));
            else tv.ShowMenu("Coffee break", Summary(),
                ("Back to work", Resume), ("What to look out for", () => Brief(mission, -1)),
                mission.IsTutorial ? ("Start over", () => Play(mission)) : ("What happened", () => ShowLog(mission, 0, -1, ShowBreak)), ("Main menu", Leave));
        }

        private void Leave()
        {
            checkpoint.Clear();
            ShowMain();
        }

        private string Summary()
        {
            ShiftLog log = checkpoint.Log;
            string Line(string what, MistakeKind kind) => $"\n{what}: {log.Count(kind)}";
            string grades = string.Join("   ", Enum.GetValues(typeof(Grade)).Cast<Grade>().Where(g => log.Count(g) > 0).Select(g => $"{g}: {log.Count(g)}"));
            return $"{current.DisplayName}\n{current.Airport.DisplayName}\n\nPassengers: {log.Passengers}\n{grades}\n" + Line("Let through", MistakeKind.LetThrough) +
                Line("Wrongly binned", MistakeKind.WrongConfiscation) + Line("Not reported", MistakeKind.NotReported) +
                Line("Not scanned alone", MistakeKind.SkippedTray) + Line("False arrests", MistakeKind.FalseArrest) + $"\nMissed flights: {log.MissedFlights}";
        }

        /// <summary>Everybody who was handled, the last one first. Tap a name to read what went wrong.</summary>
        /// <param name="chosen">Which of them, or -1 for the first on the page with something to read about.</param>
        private void ShowLog(MissionDefinition mission, int page, int chosen, Action back)
        {
            Handled[] all = checkpoint.Log.Handled.Reverse().ToArray();
            if (all.Length == 0) { tv.ShowList("What happened", "Nothing yet. Enjoy it.", Array.Empty<(string, string, Color, bool, Action)>(), ("Back", back)); return; }
            int pages = (all.Length + tv.Rows - 1) / tv.Rows, first = page * tv.Rows;
            Handled[] shown = all.Skip(first).Take(tv.Rows).ToArray();
            if (chosen < 0) chosen = Mathf.Max(0, Array.FindIndex(shown, h => h.Result.Mistakes.Count > 0));
            InspectionResult result = shown[chosen].Result;
            string text = result.Mistakes.Count == 0 ? "By the book. There is nothing to read here, and nobody will thank you." : mission.Describe(result.Mistakes);
            var list = shown.Select((h, i) => (h.Who, h.Result.Grade.ToString(), Palette.Of(h.Result.Grade), i == chosen, (Action)(() => ShowLog(mission, page, i, back)))).ToArray();
            if (pages > 1) tv.ShowList("What happened", text, list, ($"Page {page + 1} of {pages}", () => ShowLog(mission, (page + 1) % pages, -1, back)), ("Back", back));
            else tv.ShowList("What happened", text, list, ("Back", back));
        }

        private void Resume()
        {
            if (loading) return;
            onBreak = false;
            ShowSign();
            LeaveTv();
            hud.Show(true);
            checkpoint.Paused = false;
        }

        public void Play(MissionDefinition mission)
        {
            if (!loading) StartCoroutine(Load(mission));
        }

        private IEnumerator Load(MissionDefinition mission)
        {
            loading = true;
            onBreak = false;
            current = mission;
            tv.ShowSign(mission.Airport.DisplayName, "Checking in...");
            checkpoint.Load(mission, atWork ? Stop.passengers : 0, atWork ? career.Stop : (int?)null, atWork && Stop.calm);
            yield return new WaitForSecondsRealtime(CheckingIn);
            ShowSign();
            LeaveTv();
            while (!rig.Settled) yield return null;
            hud.Show(true);
            loading = false;
            checkpoint.Paused = false;
            checkpoint.Next();
        }

        private void ShowSign() => tv.ShowSign(current.DisplayName, "On duty");

        private void ShowResult()
        {
            if (atWork) { ShowDay(); return; }
            string summary = Summary();
            MissionDefinition mission = current;
            GoToTv();
            tv.ShowMenu(mission.IsTutorial ? "Fully trained" : "Shift over",
                mission.IsTutorial ? "You have now seen everything that can happen at an airport.\n\nThe pay is the same." : summary,
                ("Your career", () => { checkpoint.Clear(); ShowCareer(); }), ("Once more", () => Play(mission)), ("Main menu", Leave));
        }

        private void Tap(Vector2 screenPosition)
        {
            if (!rig.AtTv || !rig.Settled || loading) return;
            if (!Physics.Raycast(view.ScreenPointToRay(screenPosition), out RaycastHit hit, 100)) return;
            if (hit.collider.GetComponentInParent<WorldMap>() != null && !atWork)
            {
                int stop = tv.Map.Nearest(hit.point);
                if (stop < 0 || stop == visiting) return;
                sounds.Click();
                ShowWorld(stop);
                return;
            }
            if (hit.collider.GetComponentInParent<TvButton>() is not { } button) return;
            sounds.Click();
            button.Press();
        }
    }
}
