using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using Wayc.Rules;

namespace Wayc.Game
{
    /// <summary>Everything that better machines can do with the picture. How much of it there is depends on the level of the machine.</summary>
    public sealed class XRayMachine : MonoBehaviour
    {
        private const float CloseUp = 2.6f, PeelPerScreen = 1.7f, DegreesPerScreen = 300, DizzyAfter = 400, UpdateTime = 5.5f, LookTime = 1.25f, SameDrag = .2f;
        /// <summary>How far from the middle of the machine the bag can be and still be in the picture.</summary>
        private const float Reach = 3.6f;

        [SerializeField] private XRayScanner scanner;
        [SerializeField] private Belt belt;
        [SerializeField] private Sounds sounds;
        [Header("On the screen")]
        [SerializeField] private TMP_Text caption;
        [SerializeField] private TMP_Text message;
        [Tooltip("Around whatever the assistant is talking about. Left, right, bottom and top.")]
        [SerializeField] private Transform[] frame;
        [SerializeField] private TMP_Text guess;
        private readonly List<RenderTexture> prints = new List<RenderTexture>();
        private readonly List<(BagItem item, string text)> guesses = new List<(BagItem, string)>();
        private int level;
        private bool updates, peeledBefore;
        private float updated = 1, turnedInAll, lastDrag, looking;
        private bool lastWasPeel;

        /// <summary>The sheets printed of this bag.</summary>
        public IReadOnlyList<RenderTexture> Prints => prints;
        public int PaperLeft => Machine.Paper - prints.Count;
        public Texture SmallPicture => scanner.HasSideView ? scanner.SmallPicture : null;
        public bool CanPrint => Can(MachineFeature.Print) && PaperLeft > 0 && HasBag && updated >= 1;
        public bool IsClose => scanner.Zoom > 1;
        private bool HasBag => Mathf.Abs(belt.Position - Belt.Machine) < Reach;

        public event Action Changed;
        /// <summary>There is nothing left in the picture. Once per bag.</summary>
        public event Action PeeledAway;
        /// <summary>A bag that was turned around a lot has come out.</summary>
        public event Action Dizzy;

        public bool Can(MachineFeature feature) => Machine.Can(level, feature);

        private void Awake()
        {
            belt.Scanned += () =>
            {
                if (updates) { updates = false; updated = 0; scanner.Off = true; }
                if (Can(MachineFeature.DensityAlarm)) scanner.LookForDense(found => { if (found) sounds.Play(Noise.Warning); });
            };
            belt.AtDesk += tray =>
            {
                if (!tray && turnedInAll > DizzyAfter) Dizzy?.Invoke();
                Straighten();
            };
        }

        public void Load(int newLevel, MachineFault fault)
        {
            level = newLevel;
            scanner.Sharp = Can(MachineFeature.SharpPicture);
            scanner.MarksDense = Can(MachineFeature.DensityAlarm);
            scanner.HasSideView = Can(MachineFeature.SideView);
            scanner.Fault = fault;
            Expect(0, Array.Empty<BagItem>(), Array.Empty<string>(), null);
        }

        /// <summary>A new bag, and new paper.</summary>
        /// <param name="names">Everything the assistant has heard of.</param>
        public void Expect(int passenger, IEnumerable<BagItem> items, IReadOnlyList<string> names, SeededRandom random)
        {
            Straighten();
            foreach (RenderTexture print in prints) { print.Release(); Destroy(print); }
            prints.Clear();
            guesses.Clear();
            updates = Machine.UpdatesDuring(level, passenger);
            updated = 1;
            scanner.Off = false;
            peeledBefore = false;
            turnedInAll = 0;
            if (Can(MachineFeature.Assistant))
                foreach (BagItem item in items)
                {
                    (string name, int certainty) = Assistant.Look(item.Definition.DisplayName, names, random);
                    guesses.Add((item, $"{name}, {certainty}%"));
                }
            Changed?.Invoke();
        }

        /// <summary>The whole picture again, the way the bag lies.</summary>
        public void Straighten()
        {
            scanner.Zoom = 1;
            scanner.Focus = Vector2.one / 2;
            scanner.Peeled = scanner.Turned = 0;
            scanner.Swapped = false;
            Changed?.Invoke();
        }

        public void Print()
        {
            if (!CanPrint) return;
            prints.Add(scanner.Print());
            sounds.Play(Noise.Printer);
            Changed?.Invoke();
        }

        public void Swap()
        {
            if (!scanner.HasSideView) return;
            bool swapped = !scanner.Swapped;
            Straighten();
            scanner.Swapped = swapped;
            sounds.Click();
            Changed?.Invoke();
        }

        /// <summary>Goes even closer to where the screen was touched, or back. False when this machine cannot.</summary>
        public bool Touch(Vector3 worldPoint)
        {
            if (!Can(MachineFeature.SharpPicture)) return false;
            if (IsClose) StepBack();
            else
            {
                Vector2 at = scanner.OnPicture((Vector2)scanner.Monitor.InverseTransformPoint(worldPoint) + Vector2.one / 2);
                float edge = .5f / CloseUp;
                scanner.Focus = new Vector2(Mathf.Clamp(at.x, edge, 1 - edge), Mathf.Clamp(at.y, edge, 1 - edge));
                scanner.Zoom = CloseUp;
            }
            sounds.Click();
            return true;
        }

        public void StepBack()
        {
            scanner.Zoom = 1;
            scanner.Focus = Vector2.one / 2;
        }

        /// <summary>Down and up peels, sideways turns. Never both at once, because nobody drags straight.</summary>
        public void Drag(Vector2 drag)
        {
            if (Time.time - lastDrag > SameDrag) lastWasPeel = Mathf.Abs(drag.y) > Mathf.Abs(drag.x);
            lastDrag = Time.time;
            if (lastWasPeel && Can(MachineFeature.Peel))
            {
                scanner.Peeled = Mathf.Clamp01(scanner.Peeled - drag.y * PeelPerScreen);
                if (scanner.Peeled < 1 || peeledBefore || !HasBag) return;
                peeledBefore = true;
                PeeledAway?.Invoke();
            }
            else if (!lastWasPeel && Can(MachineFeature.Turn))
            {
                float degrees = -drag.x * DegreesPerScreen;
                scanner.Turned = Mathf.Repeat(scanner.Turned + degrees + 180, 360) - 180;
                if (HasBag) turnedInAll += Mathf.Abs(degrees);
            }
        }

        private void LateUpdate()
        {
            if (updated < 1)
            {
                updated += Time.deltaTime / UpdateTime;
                if (updated >= 1) { scanner.Off = false; sounds.Play(Noise.Beep); }
            }
            message.text = updated < 1 ? $"Installing update {1 + (int)(updated * 7)} of 7\n<size=60%>Please do not turn off the passenger</size>"
                : scanner.Fault == MachineFault.NoPicture ? "No signal\n<size=60%>A technician has been told. He said oh</size>" : "";
            bool dark = message.text != "";
            caption.text = dark ? "" : string.Join("   ", Caption());
            ShowGuess(dark);
        }

        private IEnumerable<string> Caption()
        {
            if (scanner.Fault == MachineFault.Mirrored) yield return "MIRRORED";
            if (scanner.Fault == MachineFault.NoColours) yield return "NO COLOURS TODAY";
            if (scanner.Swapped) yield return "FROM THE SIDE";
            if (scanner.Peeled > 0) yield return $"PEELED {scanner.Peeled:P0}";
            if (scanner.Turned != 0) yield return $"TURNED {Mathf.RoundToInt(scanner.Turned)}\u00b0";
        }

        /// <summary>One thing at a time, because it likes to be listened to.</summary>
        private void ShowGuess(bool dark)
        {
            guesses.RemoveAll(g => g.item == null);
            looking += Time.deltaTime / LookTime;
            bool found = false;
            Rect at = default;
            if (!dark && guesses.Count > 0 && Mathf.Abs(belt.Position - Belt.Machine) < 1)
            {
                (BagItem item, string text) = guesses[(int)looking % guesses.Count];
                found = item.gameObject.activeInHierarchy && item.transform.IsChildOf(belt.Load) && scanner.Find(item.transform, out at);
                guess.text = text;
            }
            guess.gameObject.SetActive(found);
            foreach (Transform side in frame) side.gameObject.SetActive(found);
            if (!found) return;
            Vector2 low = Vector2.Scale(at.min - Vector2.one / 2, scanner.Area), high = Vector2.Scale(at.max - Vector2.one / 2, scanner.Area), middle = (low + high) / 2, size = high - low;
            const float line = .035f;
            Side(0, new Vector2(low.x, middle.y), new Vector2(line, size.y));
            Side(1, new Vector2(high.x, middle.y), new Vector2(line, size.y));
            Side(2, new Vector2(middle.x, low.y), new Vector2(size.x + line, line));
            Side(3, new Vector2(middle.x, high.y), new Vector2(size.x + line, line));
            Vector2 half = scanner.Area / 2, room = guess.rectTransform.sizeDelta / 2;
            float above = high.y + room.y + .04f;
            guess.transform.localPosition = new Vector3(Mathf.Clamp(middle.x, room.x - half.x, half.x - room.x), above + room.y < half.y ? above : low.y - room.y - .04f, 0);
        }

        private void Side(int side, Vector2 at, Vector2 size)
        {
            frame[side].localPosition = at;
            frame[side].localScale = new Vector3(size.x, size.y, 1);
        }

        private void OnDestroy()
        {
            foreach (RenderTexture print in prints) Destroy(print);
        }
    }
}
