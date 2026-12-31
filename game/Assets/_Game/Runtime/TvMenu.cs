using System.Collections;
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
        [SerializeField] private AirportDefinition airport;
        [SerializeField] private MissionDefinition shift;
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
            tv.ShowMenu("What are you carrying, sir?", $"{airport.DisplayName}\n\nWe are hiring. No questions asked, which is ironic.",
                ("Start shift", () => Play(shift)), ("Tutorial", () => Play(tutorial)), ("Quit", Application.Quit));
        }

        public void TakeBreak()
        {
            // The tap that ended a break also lands on the TV, so nothing counts until the camera is back.
            if (current == null || loading || rig.AtTv || !rig.Settled) return;
            onBreak = true;
            GoToTv();
            MissionDefinition mission = current;
            tv.ShowMenu("Coffee break", Summary(),
                ("Back to work", Resume), ("Start over", () => Play(mission)), ("Main menu", Leave));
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
            return $"{current.DisplayName}\n\nPoints: {log.Points:N0}\nPassengers: {log.Passengers}" + Line("Let through", MistakeKind.LetThrough) +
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
            tv.ShowSign(mission.DisplayName, "Checking in...");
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
                ("Start shift", () => Play(shift)), ("Once more", () => Play(mission)), ("Main menu", Leave));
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
