using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using Wayc.Rules;

namespace Wayc.Game
{
    /// <summary>Buttons and texts on top of the world. Shows what it is told and reports what was pressed.</summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class Hud : MonoBehaviour
    {
        private const string Shown = "shown", Hidden = "hidden";
        private const float GradeTime = 5;
        private readonly Queue<string> messages = new Queue<string>();
        private PassportLook papers;
        private VisualElement root, controls, hint, verdicts, bubble, grade, gradeIcons, progress, progressBar, forward, backward, passport;
        private Label itemName, bubbleText, promptText, gradeLetter, gradeName;
        private Button open, understood, printButton, sideView;
        private VisualElement prints, bodyScan, notes;
        private BodyPicture body;
        private QueuePicture queue;
        private Label queueSays;
        private VisualElement report, reportBar;
        private Label reportTitle, reportText;
        private Button test, stepAside, otherRoom, callBack, sendAside;
        private Button[] quick;
        private VisualElement questions, decisions, aside, asideBar, asideButtons;
        private Label asideTitle, asideText;
        private PointerArrow arrow;
        /// <summary>Between two announcements.</summary>
        private const float Pause = .5f;
        private float queueSaysUntil, bubbleUntil, messageUntil, gradeUntil;
        private Rect safeArea;

        /// <summary>What the officer looks through.</summary>
        public Glass Glass { get; private set; }

        /// <summary>1 while forward is held, -1 for backward.</summary>
        public float BeltButtons { get; private set; }

        public event Action OpenPressed, TrayPressed, TestPressed, BreakPressed, PromptRead, PrintPressed, SideViewPressed, StepBackPressed, AsidePressed, OtherRoomPressed, CallBackPressed;
        /// <summary>A spot in the picture of the body scanner.</summary>
        public event Action<BodyPlace> BodyPressed;
        public event Action<Verdict> VerdictPressed;
        public event Action<Question> QuestionPressed;
        /// <summary>A loudspeaker message has started.</summary>
        public event Action<string> Announcing;

        private void Awake()
        {
            root = GetComponent<UIDocument>().rootVisualElement.Q("hud");
            controls = root.Q("controls"); hint = root.Q("hint"); verdicts = root.Q("verdicts"); bubble = root.Q("bubble");
            passport = root.Q("passport");
            grade = root.Q("grade"); gradeIcons = root.Q("gradeIcons"); gradeLetter = root.Q<Label>("gradeLetter"); gradeName = root.Q<Label>("gradeName");
            Glass = root.Q<Glass>("glass");
            progress = root.Q("progress"); progressBar = root.Q("progressBar"); itemName = root.Q<Label>("itemName");
            bubbleText = root.Q<Label>("bubbleText"); promptText = root.Q<Label>("promptText");
            understood = root.Q<Button>("understood");
            arrow = root.Q<PointerArrow>("arrow");
            understood.clicked += () => PromptRead?.Invoke();
            root.Q<Button>("break").clicked += () => BreakPressed?.Invoke();
            printButton = root.Q<Button>("print");
            sideView = root.Q<Button>("sideView");
            prints = root.Q("prints");
            bodyScan = root.Q("bodyScan");
            notes = root.Q("notes");
            body = root.Q<BodyPicture>("body");
            queue = root.Q<QueuePicture>("queue"); queueSays = root.Q<Label>("queueSays");
            report = root.Q("report"); reportBar = root.Q("reportBar"); reportTitle = root.Q<Label>("reportTitle"); reportText = root.Q<Label>("reportText");
            test = root.Q<Button>("test");
            test.clicked += () => TestPressed?.Invoke();
            questions = root.Q("questions"); decisions = root.Q("decisions");
            foreach ((string name, Question question) in new[] { ("askLabel", Question.Label), ("askDrug", Question.Drug), ("askExplosive", Question.Explosive), ("askEverything", Question.Everything) })
                root.Q<Button>(name).clicked += () => QuestionPressed?.Invoke(question);
            quick = new[] { root.Q<Button>("askLabel"), root.Q<Button>("askDrug"), root.Q<Button>("askExplosive") };
            root.Q<Button>("askNothing").clicked += () => IsAsking = false;
            stepAside = root.Q<Button>("stepAside"); otherRoom = root.Q<Button>("otherRoom"); callBack = root.Q<Button>("callBack"); sendAside = root.Q<Button>("sendAside");
            aside = root.Q("aside"); asideBar = root.Q("asideBar"); asideButtons = root.Q("asideButtons"); asideTitle = root.Q<Label>("asideTitle"); asideText = root.Q<Label>("asideText");
            stepAside.clicked += () => AsidePressed?.Invoke();
            otherRoom.clicked += () => OtherRoomPressed?.Invoke();
            sendAside.clicked += () => OtherRoomPressed?.Invoke();
            callBack.clicked += () => CallBackPressed?.Invoke();
            printButton.clicked += () => PrintPressed?.Invoke();
            sideView.clicked += () => SideViewPressed?.Invoke();
            root.Q<Button>("stepBack").clicked += () => StepBackPressed?.Invoke();
            body.Tapped += place => BodyPressed?.Invoke(place);
            open = root.Q<Button>("open");
            open.clicked += () => OpenPressed?.Invoke();
            root.Q<Button>("ok").clicked += () => VerdictPressed?.Invoke(Verdict.Ok);
            root.Q<Button>("bin").clicked += () => VerdictPressed?.Invoke(Verdict.Bin);
            root.Q<Button>("police").clicked += () => VerdictPressed?.Invoke(Verdict.Police);
            root.Q<Button>("tray").clicked += () => TrayPressed?.Invoke();
            papers = new PassportLook(passport);
            root.Q<Button>("passport").clicked += () => passport.ToggleInClassList("large");
            // Buttons should not steal the space bar from the game.
            root.Query<Button>().ForEach(b => b.focusable = false);
            forward = root.Q("forward");
            backward = root.Q("backward");
            Hold(forward, 1);
            Hold(backward, -1);
        }

        /// <summary>Tells which key does the same as a button.</summary>
        public void ShowKey(string button, string key)
        {
            var label = new Label(key) { pickingMode = PickingMode.Ignore };
            label.AddToClassList("key");
            root.Q(button).Add(label);
        }

        private void Hold(VisualElement button, float direction)
        {
            void Release() { if (BeltButtons == direction) BeltButtons = 0; button.RemoveFromClassList("held"); }
            button.RegisterCallback<PointerDownEvent>(e => { BeltButtons = direction; button.AddToClassList("held"); button.CapturePointer(e.pointerId); });
            button.RegisterCallback<PointerUpEvent>(e => { button.ReleasePointer(e.pointerId); Release(); });
            button.RegisterCallback<PointerCaptureOutEvent>(_ => Release());
        }

        public bool Covers(Vector2 screenPosition) =>
            root.panel.Pick(RuntimePanelUtils.ScreenToPanel(root.panel, new Vector2(screenPosition.x, Screen.height - screenPosition.y))) != null;

        public void ShowAirport(AirportDefinition airport) => root.Q<Label>("airport").text = airport.DisplayName;

        /// <param name="seen">Where they have met the officer before, or null.</param>
        public void ShowPassport(Person person, Texture photo, string seen = null)
        {
            passport.EnableInClassList(Shown, person != null);
            passport.RemoveFromClassList("large");
            if (person == null) return;
            papers.Show(person);
            root.Q<Label>("personName").text = person.Name;
            root.Q<Label>("nationality").text = person.Nationality;
            root.Q<Label>("born").text = "Born " + person.DateOfBirth;
            root.Q<Label>("phrase").text = "\"" + person.IdPhrase + "\"";
            Label stamp = root.Q<Label>("seen");
            stamp.EnableInClassList(Hidden, seen == null);
            stamp.text = seen;
            root.Q("photo").style.backgroundImage = Background.FromRenderTexture((RenderTexture)photo);
        }

        /// <summary>Roughly how much of the shift is over, from 0 to 1. Null when it has no end.</summary>
        public void ShowProgress(float? done)
        {
            progress.EnableInClassList(Hidden, done == null);
            progressBar.style.width = Length.Percent((done ?? 0) * 100);
        }

        /// <summary>Those who wait for their turn. Null when nobody is counting.</summary>
        public void ShowQueue(WaitingLine line, Crowd crowd)
        {
            queue.EnableInClassList(Hidden, line == null);
            if (line != null) queue.Show(line, crowd);
        }

        /// <summary>Somebody in the queue has a comment, and the officer is too busy to look at the TV.</summary>
        public void SayFromQueue(string text)
        {
            queueSays.text = $"\"{text}\"";
            queueSays.RemoveFromClassList(Hidden);
            queueSaysUntil = Time.time + ReadingTime(text) + 1;
        }

        /// <summary>Whether there is anything to test with, and whether it has time.</summary>
        public void ShowTest(bool installed, bool free)
        {
            test.EnableInClassList(Hidden, !installed);
            test.SetEnabled(free);
        }

        /// <summary>What is in the analyser. Nothing when there is neither a sample nor a report.</summary>
        public void ShowReport(Analyser analyser, Report ready)
        {
            bool busy = analyser != null && analyser.IsBusy;
            report.EnableInClassList(Hidden, !busy && ready == null);
            report.EnableInClassList("forbidden", !busy && ready != null && ready.Forbidden);
            if (!busy && ready == null) return;
            report.EnableInClassList("open", !busy && ready != null && ready.Answer == Answer.Open);
            reportTitle.text = busy ? "TESTING" : Title(ready);
            reportText.text = busy ? analyser.Sample : $"{ready.Sample.Split(',')[0]}: {ready.Finding}";
            reportBar.parent.EnableInClassList(Hidden, !busy);
            if (busy) reportBar.style.width = Length.Percent(analyser.Progress * 100);
        }

        private static string Title(Report report) => report.Answer switch { Answer.Forbidden => "FORBIDDEN", Answer.Open => "ONE THING LESS", _ => "TESTED" };

        /// <summary>The questions for the analyser are shown instead of the verdicts.</summary>
        public bool IsAsking
        {
            get => !questions.ClassListContains(Hidden);
            set { questions.EnableInClassList(Hidden, !value); decisions.EnableInClassList(Hidden, value); }
        }

        /// <summary>There is one quick question for each thing.</summary>
        public void AllowQuick(bool possible) { foreach (Button button in quick) button.SetEnabled(possible); }

        /// <summary>Whether whoever is at the desk can be asked to wait, or sent away.</summary>
        /// <param name="room">They have not been in the other room yet.</param>
        public void ShowSending(bool possible, bool room)
        {
            stepAside.EnableInClassList(Hidden, !possible);
            otherRoom.EnableInClassList(Hidden, !room);
            root.EnableInClassList("sending", possible);
        }

        /// <summary>The belt stands still until somebody has finished complaining.</summary>
        public void ShowHeldUp(bool held) => root.EnableInClassList("held-up", held);

        /// <summary>Somebody who is not at the desk. Null when there is nobody.</summary>
        /// <param name="doubtful">They can be sent to the other room.</param>
        /// <param name="progress">Of their test, or null when nothing of theirs is being tested.</param>
        public void ShowAside(Case who, bool inRoom, bool doubtful, float? progress)
        {
            aside.EnableInClassList(Hidden, who == null);
            if (who == null) return;
            asideTitle.text = inRoom ? "IN THE OTHER ROOM" : who.Report is { } ready && progress == null ? $"ASIDE: {Title(ready)}" : "ASIDE";
            string text = inRoom ? who.Person.Name : progress != null ? $"{who.Person.Name}. Testing." : $"{who.Person.Name}. {who.Report?.Finding}";
            if (asideText.text != text) asideText.text = text;
            asideBar.parent.EnableInClassList(Hidden, progress == null || inRoom);
            asideBar.style.width = Length.Percent((progress ?? 0) * 100);
            asideButtons.EnableInClassList(Hidden, inRoom);
            sendAside.EnableInClassList(Hidden, !doubtful);
            callBack.SetEnabled(!who.Called);
            callBack.text = who.Called ? "Next in turn" : "Call back";
        }

        /// <summary>How that went, in the corner for a moment: a letter, and a picture for each kind of mistake.</summary>
        public void ShowGrade(string who, InspectionResult result)
        {
            gradeLetter.text = result.Grade.ToString();
            gradeLetter.style.backgroundColor = Palette.Of(result.Grade);
            gradeName.text = who;
            gradeIcons.Clear();
            foreach (var same in result.Mistakes.GroupBy(m => (m.Kind, m.Kind is MistakeKind.LetThrough or MistakeKind.NotReported ? m.Threat : Threat.None)))
                gradeIcons.Add(new MistakeIcon(same.Key.Kind, same.Key.Item2, same.Count()));
            grade.AddToClassList(Shown);
            gradeUntil = Time.time + GradeTime + result.Mistakes.Count;
        }

        public void ShowControls(bool show, bool canOpen, bool isOpen)
        {
            controls.EnableInClassList(Hidden, !show);
            open.SetEnabled(canOpen);
            open.text = isOpen ? "Close bag" : "Open bag";
            if (!show) BeltButtons = 0;
        }

        /// <summary>Null hides the verdict buttons.</summary>
        public void ShowItem(string text)
        {
            verdicts.EnableInClassList(Hidden, text == null);
            IsAsking = false;
            itemName.text = text;
        }

        /// <summary>What the supervisor has to say. Null is nothing.</summary>
        public void ShowPrompt(Prompt prompt)
        {
            hint.EnableInClassList(Hidden, prompt == null);
            if (prompt == null) return;
            promptText.text = prompt.Text;
            understood.EnableInClassList(Hidden, prompt.Until != Signal.Acknowledged);
        }

        /// <summary>Points at a button. Does nothing when it is not on the screen.</summary>
        public void PointAt(Spot spot)
        {
            VisualElement target = spot switch
            {
                Spot.BeltForward => forward, Spot.Open => open, Spot.Ok => root.Q("ok"), Spot.Tray => root.Q("tray"),
                Spot.Bin => root.Q("bin"), Spot.Police => root.Q("police"), _ => null
            };
            bool shown = target != null && target.worldBound.width > 0 && target.enabledInHierarchy;
            arrow.PointAt(shown ? root.WorldToLocal(new Vector2(target.worldBound.center.x, target.worldBound.yMin)) : (Vector2?)null);
        }

        /// <summary>Points at something in the world.</summary>
        public void PointAt(Vector3 place, Camera view) =>
            arrow.PointAt(root.WorldToLocal(RuntimePanelUtils.CameraTransformWorldToPanel(root.panel, place, view)));

        /// <summary>What the machine can do, for when the officer is close to it.</summary>
        /// <param name="small">What is on its second screen. Null when it has none.</param>
        /// <param name="sheets">How many prints there are left. Null when it has no printer.</param>
        public void ShowTools(Texture small, int? sheets)
        {
            sideView.EnableInClassList(Hidden, small == null);
            if (small != null) sideView.style.backgroundImage = Background.FromRenderTexture((RenderTexture)small);
            printButton.EnableInClassList(Hidden, sheets == null);
            SetPrintText(sheets > 0 ? $"Print ({sheets})" : "Out of paper");
            root.EnableInClassList("tooled", small != null || sheets != null);
        }

        // The key sits on the button as a child, so the text cannot be in the way of it.
        private void SetPrintText(string text) { if (printButton.text != text) printButton.text = text; }

        public void AllowPrinting(bool allow) => printButton.SetEnabled(allow);

        /// <summary>What came out of the printer, to look at while the bag is open. Tap one to make it larger.</summary>
        public void ShowPrints(IReadOnlyList<RenderTexture> sheets)
        {
            prints.Clear();
            foreach (RenderTexture sheet in sheets)
            {
                var paper = new Button { focusable = false };
                paper.AddToClassList("print");
                paper.style.backgroundImage = Background.FromRenderTexture(sheet);
                paper.clicked += () =>
                {
                    bool large = !paper.ClassListContains("large");
                    foreach (VisualElement other in prints.Children()) other.RemoveFromClassList("large");
                    paper.EnableInClassList("large", large);
                    if (large) paper.BringToFront();
                };
                prints.Add(paper);
            }
        }

        /// <summary>A copy of a doctor's note, to look at while you hold something else.</summary>
        public void PinNote(Medicine medicine)
        {
            string about = medicine.NoteText + "\nSigned: " + medicine.Doctor;
            foreach (VisualElement other in notes.Children()) if (Equals(other.userData, medicine)) return;
            var paper = new VisualElement { userData = medicine, pickingMode = PickingMode.Ignore };
            paper.AddToClassList("note");
            var title = new Label("DOCTOR'S NOTE") { pickingMode = PickingMode.Ignore };
            title.AddToClassList("note-title");
            title.AddToClassList("heavy");
            paper.Add(title);
            var text = new Label(about) { pickingMode = PickingMode.Ignore };
            text.AddToClassList("note-text");
            paper.Add(text);
            notes.Add(paper);
            root.AddToClassList("noted");
        }

        public void ForgetNotes()
        {
            notes.Clear();
            root.RemoveFromClassList("noted");
        }

        /// <summary>Null hides it.</summary>
        public void ShowBody(IEnumerable<BodyPicture.Spot> spots, string posture)
        {
            bodyScan.EnableInClassList(Hidden, spots == null);
            if (spots == null) return;
            body.Show(spots);
            root.Q<Label>("posture").text = posture;
        }

        /// <summary>Clears the view of the X-ray picture.</summary>
        public void MakeRoomForMonitor(bool close) => root.EnableInClassList("reading", close);

        public void Show(bool show) => root.EnableInClassList(Hidden, !show);

        /// <summary>Forgets everything about the last mission.</summary>
        public void Clear()
        {
            messages.Clear();
            messageUntil = bubbleUntil = queueSaysUntil = 0;
            grade.RemoveFromClassList(Shown);
            ShowProgress(null);
            ShowPassport(null, null);
            ShowPrints(Array.Empty<RenderTexture>());
            ShowBody(null, null);
            ShowQueue(null, null);
            ShowReport(null, null);
            ShowAside(null, false, false, null);
            ShowSending(false, false);
            ForgetNotes();
            ShowItem(null);
            ShowPrompt(null);
            PointAt(Spot.Nothing);
        }

        public static float ReadingTime(string line) => 1.4f + line.Length * .045f;

        /// <summary>There is a speech bubble already.</summary>
        public bool IsSaying => Time.time < bubbleUntil;

        public void Say(string line, float seconds)
        {
            bubbleText.text = line;
            bubble.AddToClassList(Shown);
            bubbleUntil = Time.time + seconds;
        }

        /// <summary>The passport lies in the middle of the desk until something needs a closer look.</summary>
        public void MakeRoomForBag(bool close)
        {
            passport.EnableInClassList("aside", close);
            root.EnableInClassList("at-bag", close);
            hint.EnableInClassList("beside-passport", !close);
            hint.EnableInClassList("beside-bag", close);
        }

        /// <summary>Keeps the speech bubble beside a mouth, on whichever side there is room.</summary>
        /// <param name="keepLeftFree">There is a screen to the left of them that should stay readable.</param>
        public void PointBubbleAt(Vector3 mouth, float distance, Camera view, bool keepLeftFree)
        {
            Vector2 size = new Vector2(bubble.resolvedStyle.width, bubble.resolvedStyle.height);
            if (float.IsNaN(size.x)) return;
            Vector2 right = RuntimePanelUtils.CameraTransformWorldToPanel(root.panel, mouth + Vector3.right * distance, view);
            Vector2 left = RuntimePanelUtils.CameraTransformWorldToPanel(root.panel, mouth + Vector3.left * distance, view);
            float width = root.resolvedStyle.width;
            bool onRight = right.x + size.x < width - 12;
            bubble.EnableInClassList("on-left", !onRight);
            // Below the face when it does not fit beside it.
            if (!onRight && keepLeftFree) right.y += 170;
            onRight |= keepLeftFree;
            float top = passport.ClassListContains("aside") ? 20 : 100;
            bubble.style.left = Mathf.Clamp(onRight ? right.x : left.x - size.x, 12, Mathf.Max(12, width - size.x - 12));
            bubble.style.top = Mathf.Clamp(right.y - size.y / 2, top, Mathf.Max(top, root.resolvedStyle.height - size.y - 200));
        }

        /// <summary>Something is being said, or is about to be.</summary>
        public bool IsAnnouncing => messages.Count > 0 || Time.time < messageUntil;

        /// <summary>It can only be heard, one at a time. Whoever does not listen can read about the mistakes on the TV.</summary>
        public void Announce(string text) => messages.Enqueue(text);

        /// <summary>Nothing more is announced while this one is being read.</summary>
        public void HoldAnnouncement(float seconds) => messageUntil = Mathf.Max(messageUntil, Time.time + seconds + Pause);

        private void Update()
        {
            if (Time.time > queueSaysUntil) queueSays.AddToClassList(Hidden);
            if (Time.time > gradeUntil) grade.RemoveFromClassList(Shown);
            if (Time.time > bubbleUntil) bubble.RemoveFromClassList(Shown);
            ReadMessages();
            KeepInSafeArea();
        }

        private void ReadMessages()
        {
            if (Time.time < messageUntil) return;
            if (messages.Count == 0) return;
            string text = messages.Dequeue();
            messageUntil = Time.time + Pause;
            Announcing?.Invoke(text);
        }

        private void KeepInSafeArea()
        {
            if (safeArea == Screen.safeArea || root.panel == null) return;
            safeArea = Screen.safeArea;
            float scale = root.panel.visualTree.layout.width / Screen.width;
            if (float.IsNaN(scale) || scale <= 0) { safeArea = default; return; }
            root.style.marginLeft = safeArea.xMin * scale;
            root.style.marginRight = (Screen.width - safeArea.xMax) * scale;
            root.style.marginTop = (Screen.height - safeArea.yMax) * scale;
            root.style.marginBottom = safeArea.yMin * scale;
        }
    }
}
