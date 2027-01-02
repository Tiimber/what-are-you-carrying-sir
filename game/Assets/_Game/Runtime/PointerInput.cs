using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Wayc.Rules;

namespace Wayc.Game
{
    /// <summary>One pointer, whatever it is made of, and a few optional keys.</summary>
    public sealed class PointerInput : MonoBehaviour
    {
        private const float TapDistance = .015f;

        [SerializeField] private InputActionAsset actions;
        [SerializeField] private Hud hud;
        private InputAction point, press, belt, run, reverse;
        private Vector2 startedAt, last;
        private bool down, dragging;

        /// <summary>Screen position of a press that did not turn into a drag.</summary>
        public event Action<Vector2> Tapped;
        /// <summary>Movement as a part of the screen's height.</summary>
        public event Action<Vector2> Dragged;
        public event Action OpenPressed, BackPressed, ContinuePressed, ShowAllPressed, ZoomPressed, TrayPressed, TestPressed, PrintPressed, SideViewPressed;
        public event Action<Verdict> VerdictPressed;
        public event Action<XRayMaterial> FilterPressed;

        /// <summary>Space runs the belt, and shift makes it run backwards.</summary>
        public float BeltKeys => !run.IsPressed() ? belt.ReadValue<float>() : reverse.IsPressed() ? -1 : 1;

        private void Awake()
        {
            // A copy, because whatever listens to the asset itself would still be listening the next time you press Play.
            actions = Instantiate(actions);
            InputActionMap map = actions.FindActionMap("Checkpoint", true);
            point = map.FindAction("Point", true);
            press = map.FindAction("Press", true);
            belt = map.FindAction("Belt", true);
            run = map.FindAction("Run", true);
            reverse = map.FindAction("Reverse", true);
            map.FindAction("Open", true).performed += _ => OpenPressed?.Invoke();
            map.FindAction("Back", true).performed += _ => BackPressed?.Invoke();
            map.FindAction("Continue", true).performed += _ => ContinuePressed?.Invoke();
            map.FindAction("Show all", true).performed += _ => ShowAllPressed?.Invoke();
            map.FindAction("Zoom", true).performed += _ => ZoomPressed?.Invoke();
            map.FindAction("Print", true).performed += _ => PrintPressed?.Invoke();
            map.FindAction("Side view", true).performed += _ => SideViewPressed?.Invoke();
            map.FindAction("Tray", true).performed += _ => TrayPressed?.Invoke();
            map.FindAction("Test", true).performed += _ => TestPressed?.Invoke();
            foreach (Verdict verdict in new[] { Verdict.Ok, Verdict.Bin, Verdict.Police })
                map.FindAction(verdict.ToString(), true).performed += _ => VerdictPressed?.Invoke(verdict);
            foreach (XRayMaterial material in Enum.GetValues(typeof(XRayMaterial)))
                map.FindAction("Filter " + material, true).performed += _ => FilterPressed?.Invoke(material);
        }

        private void Start()
        {
            // A phone has none of these.
            if (Keyboard.current == null) return;
            foreach (string name in new[] { "Ok", "Tray", "Test", "Bin", "Police", "Open" })
                hud.ShowKey(name.ToLowerInvariant(), actions.FindAction(name).GetBindingDisplayString());
            hud.ShowKey("forward", "Space");
            hud.ShowKey("backward", "Shift + Space");
            hud.ShowKey("print", actions.FindAction("Print").GetBindingDisplayString());
            hud.ShowKey("sideView", actions.FindAction("Side view").GetBindingDisplayString());
            hud.ShowKey("stepBack", actions.FindAction("Zoom").GetBindingDisplayString());
        }

        private void OnEnable() => actions.FindActionMap("Checkpoint").Enable();
        private void OnDisable() => actions.FindActionMap("Checkpoint").Disable();
        private void OnDestroy() => Destroy(actions);

        private void Update()
        {
            Vector2 now = point.ReadValue<Vector2>();
            if (press.WasPressedThisFrame() && !hud.Covers(now))
            {
                down = true;
                dragging = false;
                startedAt = last = now;
            }
            if (!down) return;
            dragging |= (now - startedAt).magnitude > TapDistance * Screen.height;
            if (dragging && now != last) Dragged?.Invoke((now - last) / Screen.height);
            last = now;
            if (press.IsPressed()) return;
            down = false;
            if (!dragging) Tapped?.Invoke(now);
        }
    }
}
