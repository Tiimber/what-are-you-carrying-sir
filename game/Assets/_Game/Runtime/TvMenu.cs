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

        [SerializeField] private Tv tv;
        [SerializeField] private CameraRig rig;
        [SerializeField] private Checkpoint checkpoint;
        [SerializeField] private PointerInput pointer;
        [SerializeField] private Hud hud;
        [SerializeField] private Sounds sounds;
        [SerializeField] private MissionDefinition[] shifts;
        [SerializeField] private MissionDefinition tutorial;
        private MissionDefinition current;
        private Camera view;
        private bool onBreak, loading;

        private void Start()
        {
            view = rig.GetComponent<Camera>();
            pointer.Tapped += Tap;
            pointer.BackPressed += () => { if (onBreak && rig.Settled) Resume(); };
            hud.BreakPressed += TakeBreak;
            checkpoint.BreakWanted += TakeBreak;
            checkpoint.MissionOver += ShowResult;
            checkpoint.ScoreChanged += ShowScore;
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
            onBreak = false;
            current = null;
            var list = shifts.Select(s => (s.DisplayName, s.Airport.Code, Palette.Sign, false, (Action)(() => Brief(s, -1)))).Append(("Tutorial", "NEW", Palette.LiquidLamp, false, () => Play(tutorial)));
            tv.ShowList("What are you carrying, sir?", "We are hiring at several airports. No questions asked, which is ironic.", list.ToArray(), ("Quit", Application.Quit));
        }

        /// <summary>What to look out for, before a mission and in the middle of it. Tap a line to read more about it.</summary>
        private void Brief(MissionDefinition mission, int chosen)
        {
            Notice[] notices = mission.Protocol.Briefing.ToArray();
            var list = notices.Select((n, i) => (n.Title, n.Stamp.ToString().ToUpperInvariant(), ColourOf(n.Stamp), i == chosen, (Action)(() => Brief(mission, i)))).ToArray();
            string text = mission.Briefing != "" && chosen < 0 ? mission.Briefing : notices[Mathf.Max(0, chosen)].Details;
            if (onBreak) tv.ShowList("Look out for", text, list, ("Back to work", Resume), ("Back", ShowBreak));
            else tv.ShowList($"{mission.DisplayName}: look out for", text, list, ("Start shift", () => Play(mission)), ("Back", ShowMain));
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
            tv.ShowMenu("Coffee break", Summary(),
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
            checkpoint.Load(mission);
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
