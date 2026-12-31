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
        private const string SavedCareer = "career";

        [SerializeField] private Tv tv;
        [SerializeField] private CameraRig rig;
        [SerializeField] private Checkpoint checkpoint;
        [SerializeField] private PointerInput pointer;
        [SerializeField] private Hud hud;
        [SerializeField] private Sounds sounds;
        [SerializeField] private MissionDefinition[] shifts;
        [SerializeField] private MissionDefinition tutorial;
        [SerializeField] private StoryDefinition story;
        private Career career;
        private MissionDefinition current;
        private Camera view;
        private bool onBreak, loading, atWork;

        private void Start()
        {
            view = rig.GetComponent<Camera>();
            pointer.Tapped += Tap;
            pointer.BackPressed += () => { if (onBreak && rig.Settled) Resume(); };
            hud.BreakPressed += TakeBreak;
            checkpoint.BreakWanted += TakeBreak;
            checkpoint.MissionOver += ShowResult;
            checkpoint.ScoreChanged += ShowScore;
            career = story.NewCareer();
            career.Load(PlayerPrefs.GetString(SavedCareer));
            rig.Watch(tv, true);
            GoToTv();
            ShowMain();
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

        private void ShowMain()
        {
            onBreak = atWork = false;
            current = null;
            (string, string, Color, bool, Action) job = ("Your career", $"DAY {career.Worked + 1}", Palette.ToyOrange, false, ShowCareer);
            var list = new[] { job }.Concat(shifts.Select(s => (s.DisplayName, s.Airport.Code, Palette.Sign, false, (Action)(() => Brief(s, -1))))).Append(("Tutorial", "NEW", Palette.LiquidLamp, false, () => Play(tutorial)));
            tv.ShowList("What are you carrying, sir?", "We are hiring at several airports. No questions asked, which is ironic.", list.ToArray(), ("Quit", Application.Quit));
        }

        private StoryDefinition.Rank Rank => story.Ranks[career.Rank];

        /// <summary>Where you are in the job, and where it has got you.</summary>
        private void ShowCareer()
        {
            onBreak = false;
            atWork = true;
            current = null;
            MissionDefinition today = Rank.days[career.Day];
            string text = $"{today.Airport.DisplayName}\nDay {career.Day + 1} of {Rank.days.Length}: {today.DisplayName}\n\nWarnings: {career.Warnings} of {Career.MaxWarnings}\nDays worked: {career.Worked}\nPoints: {career.Points:N0}";
            if (career.Worked == 0) tv.ShowMenu(Rank.title, text, ("Go to work", () => Brief(today, -1)), ("Main menu", ShowMain));
            else tv.ShowMenu(Rank.title, text, ("Go to work", () => Brief(today, -1)), ("Main menu", ShowMain), ("Resign", AskToResign));
        }

        private void AskToResign() => tv.ShowMenu("Resign?", "You will lose your rank, your points and your parking space.\n\nYou can apply again at once. We are always hiring.",
            ("Stay", ShowCareer), ("Resign", () => { career.Restart(); SaveCareer(); ShowMain(); }));

        private void SaveCareer()
        {
            PlayerPrefs.SetString(SavedCareer, career.Save());
            PlayerPrefs.Save();
        }

        /// <summary>The boss has an opinion about today.</summary>
        private void ShowDay()
        {
            string rank = Rank.title, summary = Summary();
            int trouble = Career.Trouble(checkpoint.Log), tolerated = Career.Tolerated(checkpoint.Log), warnings = career.Warnings;
            DayResult result = career.Finish(checkpoint.Log);
            SaveCareer();
            GoToTv();
            (string heading, string text) = result switch
            {
                DayResult.Promoted => ("Promoted: " + Rank.title, Rank.letter),
                DayResult.Fired => ("Let go", $"That was warning number {Career.MaxWarnings}. Please leave your badge, your chair and the good pen.\n\nYou are no longer our {rank.ToLowerInvariant()}. The position as {Rank.title.ToLowerInvariant()} is open."),
                DayResult.Repeat => ("Warning", $"{summary}\n\nTrouble: {trouble}. We can live with {tolerated}.\nWarnings: {career.Warnings} of {Career.MaxWarnings}. Same again tomorrow."),
                _ => ("Shift over", summary + (career.Warnings < warnings ? "\n\nNot one mistake. We have lost one of your warnings." : "\n\nThat will do."))
            };
            void Home(Action page) { checkpoint.Clear(); page(); }
            tv.ShowMenu(heading, text, (result == DayResult.Fired ? "Apply again" : "Next day", () => Home(ShowCareer)), ("Main menu", () => Home(ShowMain)));
        }

        /// <summary>What to look out for, before a mission and in the middle of it. Tap a line to read more about it.</summary>
        private void Brief(MissionDefinition mission, int chosen)
        {
            Notice[] notices = mission.Protocol.Briefing.ToArray();
            var list = notices.Select((n, i) => (n.Title, n.Stamp.ToString().ToUpperInvariant(), ColourOf(n.Stamp), i == chosen, (Action)(() => Brief(mission, i)))).ToArray();
            string text = mission.Briefing != "" && chosen < 0 ? mission.Briefing : notices[Mathf.Max(0, chosen)].Details;
            if (onBreak) tv.ShowList("Look out for", text, list, ("Back to work", Resume), ("Back", ShowBreak));
            else tv.ShowList($"{mission.DisplayName}: look out for", text, list, ("Start shift", () => Play(mission)), ("Back", atWork ? ShowCareer : ShowMain));
        }

        private static Color ColourOf(Stamp stamp) => stamp switch
        {
            Stamp.Police => Palette.SodaRed, Stamp.Bin => Palette.ToyOrange, Stamp.Tray => Palette.MetalLamp, _ => Palette.LiquidLamp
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
            if (atWork) tv.ShowMenu("Coffee break", Summary(), ("Back to work", Resume), ("What to look out for", () => Brief(mission, -1)), ("Leave early", Leave));
            else tv.ShowMenu("Coffee break", Summary(),
                ("Back to work", Resume), ("What to look out for", () => Brief(mission, -1)), ("Start over", () => Play(mission)), ("Main menu", Leave));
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
            return $"{current.DisplayName}\n{current.Airport.DisplayName}\n\nPoints: {log.Points:N0}\nPassengers: {log.Passengers}" + Line("Let through", MistakeKind.LetThrough) +
                Line("Wrongly binned", MistakeKind.WrongConfiscation) + Line("Not reported", MistakeKind.NotReported) +
                Line("Not scanned alone", MistakeKind.SkippedTray) + Line("False arrests", MistakeKind.FalseArrest);
        }

        private void Resume()
        {
            if (loading) return;
            onBreak = false;
            ShowScore();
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
            checkpoint.Load(mission, atWork ? Rank.passengers : 0);
            yield return new WaitForSecondsRealtime(CheckingIn);
            ShowScore();
            LeaveTv();
            while (!rig.Settled) yield return null;
            hud.Show(true);
            loading = false;
            checkpoint.Paused = false;
            checkpoint.Next();
        }

        private void ShowScore() => tv.ShowSign($"{checkpoint.Log.Points:N0} points", "Tap for a break");

        private void ShowResult()
        {
            if (atWork) { ShowDay(); return; }
            string summary = Summary();
            MissionDefinition mission = current;
            GoToTv();
            tv.ShowMenu(mission.IsTutorial ? "Fully trained" : "Shift over",
                mission.IsTutorial ? "You have now seen everything that can happen at an airport.\n\nThe pay is the same." : summary,
                ("Next shift", () => { MissionDefinition next = shifts[(Array.IndexOf(shifts, mission) + 1) % shifts.Length]; Leave(); Brief(next, -1); }), ("Once more", () => Play(mission)), ("Main menu", Leave));
        }

        private void Tap(Vector2 screenPosition)
        {
            if (!rig.AtTv || !rig.Settled || loading) return;
            if (!Physics.Raycast(view.ScreenPointToRay(screenPosition), out RaycastHit hit, 100)) return;
            if (hit.collider.GetComponentInParent<TvButton>() is not { } button) return;
            sounds.Click();
            button.Press();
        }
    }
}
