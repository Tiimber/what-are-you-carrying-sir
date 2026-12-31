using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using Wayc.Rules;

namespace Wayc.Game
{
    /// <summary>
    /// Draws what is on the screen of the device in the player's hand, and passes on the taps. Everything on the
    /// screens is made here rather than filmed, so there can always be more of it.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed partial class DeviceScreen : MonoBehaviour
    {
        private const int BootTime = 1500;

        [Tooltip("Copied when something is turned on, because it draws into a texture of the right size.")]
        [SerializeField] private PanelSettings settings;
        [SerializeField] private StyleSheet style;
        private readonly Dictionary<VisualElement, Action> taps = new Dictionary<VisualElement, Action>();
        private readonly HashSet<DiskFile> seen = new HashSet<DiskFile>();
        private UIDocument document;
        private PanelSettings panel;
        private RenderTexture texture;
        private VisualElement root;
        private Device device;
        private int warmth;

        /// <summary>The owner saw you open something. True when it was something they should not have.</summary>
        public event Action<bool> Snooped;
        public event Action AppDeleted;

        private void Awake() => document = GetComponent<UIDocument>();

        public Texture TurnOn(Device what)
        {
            TurnOff();
            device = what;
            seen.Clear();
            snapshot = null;
            shown = 0;
            texture = new RenderTexture(what.Resolution.x, what.Resolution.y, 24) { name = "Screen of " + what.name, useMipMap = true, anisoLevel = 4 };
            texture.Create();
            panel = Instantiate(settings);
            panel.targetTexture = texture;
            // The mouse points at the device, not at this picture. Taps arrive through Tap.
            panel.SetScreenToPanelSpaceFunction(_ => new Vector2(float.NaN, float.NaN));
            document.panelSettings = panel;
            document.enabled = true;
            root = document.rootVisualElement;
            root.styleSheets.Add(style);
            root.style.width = what.Resolution.x;
            root.style.height = what.Resolution.y;
            switch (what.Kind)
            {
                case DeviceKind.Laptop or DeviceKind.Panes when what.BatteryIsEmpty: Empty(); break;
                case DeviceKind.Panes: StartPanes(); break;
                case DeviceKind.Laptop: Boot("Bapple", "It just works. Mostly.", Desktop); break;
                case DeviceKind.Bapplephone: Boot("Bapple", null, Apps); break;
                case DeviceKind.Glitch: Boot("Nontendo", "Now with fewer colours than the box", MoustacheTitle); break;
                case DeviceKind.BlameBoy: Boot("Nontendo", null, StackTitle); break;
                case DeviceKind.DualScream: Boot("Nontendo", null, DoNotWake); break;
                case DeviceKind.Camera: Pictures(); break;
                case DeviceKind.Slamsmug: warmth = 61; Boot("SLAMSMUG", "Do not hold near face", TooWarm); break;
            }
            return texture;
        }

        public void TurnOff()
        {
            if (panel == null) return;
            document.enabled = false;
            document.panelSettings = null;
            Destroy(panel);
            texture.Release();
            Destroy(texture);
            panel = null;
            root = null;
            button = null;
        }

        /// <param name="at">From 0, 0 in the upper left corner to 1, 1.</param>
        public void Tap(Vector2 at)
        {
            if (root == null) return;
            VisualElement hit = root.panel.Pick(new Vector2(at.x * device.Resolution.x, at.y * device.Resolution.y));
            for (; hit != null; hit = hit.parent)
                if (taps.TryGetValue(hit, out Action action)) { action(); return; }
        }

        private VisualElement Page(string kind)
        {
            taps.Clear();
            button = null;
            root.Clear();
            return RunsPanes ? Box(root, "page", kind, "panes") : Box(root, "page", kind);
        }

        private static VisualElement Box(VisualElement parent, params string[] classes)
        {
            var box = new VisualElement();
            foreach (string name in classes) box.AddToClassList(name);
            parent.Add(box);
            return box;
        }

        private static Label Text(VisualElement parent, string text, params string[] classes)
        {
            var label = new Label(text);
            foreach (string name in classes) label.AddToClassList(name);
            parent.Add(label);
            return label;
        }

        private void Boot(string brand, string slogan, Action then)
        {
            VisualElement page = Page("boot");
            if (brand == "Bapple") page.Add(new Glyph(GlyphKind.Bapple, Palette.Paper, Color.black));
            else if (brand == "Panes") page.Add(new Glyph(GlyphKind.Panes, Palette.Paper, Palette.Water));
            else Text(page, brand, "brand");
            if (slogan != null) Text(page, slogan, "slogan");
            VisualElement bar = Box(Box(page, "progress"), "progress-bar");
            VisualElement here = page;
            float started = Time.time;
            page.schedule.Execute(() =>
            {
                float part = (Time.time - started) * 1000 / BootTime;
                // It is always the last bit that takes for ever.
                bar.style.width = Length.Percent(100 * Mathf.Min(1, 1 - Mathf.Pow(1 - Mathf.Clamp01(part), 2.4f)));
                if (part >= 1 && here.parent != null) then();
            }).Every(33);
        }

        private void Empty()
        {
            VisualElement page = Page("boot");
            page.Add(new Glyph(GlyphKind.Battery, Palette.Paper, Palette.SodaRed));
            Text(page, "1 %. It works, it is just tired.", "slogan");
        }

        // The laptop

        private void Desktop()
        {
            VisualElement page = Page("desktop");
            if (!RunsPanes) Text(page, "Bapple     File     Edit     Regret", "menu-bar");
            Icons(page, device.Disk, Desktop);
            if (RunsPanes) AddTaskbar(page);
        }

        private void Icons(VisualElement parent, DiskFile folder, Action back)
        {
            VisualElement icons = Box(parent, "icons");
            foreach (DiskFile file in folder.Files)
            {
                VisualElement icon = Box(icons, "icon");
                icon.Add(file.Kind switch
                {
                    FileKind.Folder => new Glyph(GlyphKind.Folder, Palette.Water, Palette.MetalLamp),
                    FileKind.Film => new Glyph(GlyphKind.Film, Palette.Shadow, Palette.Paper),
                    FileKind.Photo => new Glyph(GlyphKind.Photo, Palette.Paper, Palette.Sky),
                    _ => new Glyph(GlyphKind.Page, Palette.Paper, Palette.MachineTrim)
                });
                // Long names may be broken after a dot, but not in the middle of a word.
                Text(icon, file.Name.Replace(".", ".\u200B"), "icon-name");
                taps[icon] = () => Open(file, back);
            }
        }

        private VisualElement Window(DiskFile file, Action back)
        {
            VisualElement page = Page("desktop"), window = Box(page, "window"), bar = Box(window, "window-bar");
            Label close = Text(bar, RunsPanes ? "Close" : "< Back", "window-back");
            Text(bar, file.Name, "window-title");
            taps[close] = back;
            return window;
        }

        private void Open(DiskFile file, Action back)
        {
            void Again() => Open(file, back);
            bool first = seen.Add(file);
            switch (file.Kind)
            {
                case FileKind.Folder:
                    Icons(Window(file, back), file, Again);
                    Advise(root[0], file);
                    if (first) Snooped?.Invoke(false);
                    break;
                case FileKind.Text:
                    Text(Window(file, back), file.Text, "letter");
                    Advise(root[0], file);
                    break;
                case FileKind.Photo:
                    VisualElement frame = Window(file, back);
                    frame.Add(new Glyph(GlyphKind.Photo, Palette.Sky, Palette.Umbrella));
                    Text(frame, file.Text, "caption");
                    Advise(root[0], file);
                    break;
                case FileKind.Film:
                    Play(file, back);
                    Advise(root[0], file);
                    if (first && file.IsPirated) Snooped?.Invoke(true);
                    break;
            }
        }

        private void Play(DiskFile file, Action back)
        {
            VisualElement page = Page("film");
            taps[page] = back;
            string[] credits = file.IsPirated
                ? new[] { "Copying this film is ILLEGAL.\nYou would not steal a suitcase.", "A Stanley Cube Rick Movie", "Starring\nLiam Nelson", "Also starring\nOrgan Freeman and Vin Gasoline", "(somebody coughs)", "IT'S IN THE BAG", "For screening purposes only.\nThis is not a screening." }
                : new[] { file.Name, "(the lens cap is still on)", "\"Is it recording?\"", "\"I don't think it is recording.\"", "(4 hours remaining)" };
            Label line = Text(page, credits[0], "credit");
            Text(page, "Tap to stop", "stop");
            float started = Time.time;
            page.schedule.Execute(() =>
            {
                float t = (Time.time - started) / 2.4f;
                line.text = credits[(int)t % credits.Length];
                line.style.opacity = Mathf.Clamp01(Mathf.Min(t % 1, 1 - t % 1) * 6);
            }).Every(33);
        }

        // The phones

        private static readonly (string name, GlyphKind glyph, Func<Color> colour)[] AllApps =
        {
            ("Wither", GlyphKind.Sun, () => Palette.Water), ("Snaps", GlyphKind.Camera, () => Palette.MachineTrim), ("Pics", GlyphKind.Photo, () => Palette.Banana),
            ("Late", GlyphKind.Clock, () => Palette.Shadow), ("Pulse?", GlyphKind.Heart, () => Palette.SodaRed), ("Home?", GlyphKind.House, () => Palette.ToyOrange),
            ("Mail 9,214", GlyphKind.Mail, () => Palette.MetalLamp), ("Notify", GlyphKind.Note, () => Palette.LiquidLamp), ("Notes", GlyphKind.Page, () => Palette.WallStripe)
        };

        private void Apps()
        {
            VisualElement page = Page("home");
            Text(page, "09:41     No service", "status-bar");
            VisualElement grid = Box(page, "icons");
            var left = AllApps.Where(a => !device.Deleted.Contains(a.name)).ToList();
            foreach ((string name, GlyphKind glyph, Func<Color> colour) in left)
            {
                VisualElement app = Box(grid, "app"), tile = Box(app, "tile");
                tile.style.backgroundColor = colour();
                tile.Add(new Glyph(glyph, Palette.Paper, colour()));
                Text(app, name, "icon-name");
                taps[app] = () =>
                {
                    if (!device.Deleted.Add(name)) return;
                    app.AddToClassList("gone");
                    AppDeleted?.Invoke();
                    app.schedule.Execute(Apps).StartingIn(350);
                };
            }
            VisualElement foot = Box(page, "dock");
            foot.Add(new Glyph(GlyphKind.Bin, Palette.Paper, Palette.Shadow));
            Text(foot, left.Count == 0 ? "This phone is now at peace." : left.Count == AllApps.Length ? "Tap an app to delete it. Nobody knows why that is the default." : $"{AllApps.Length - left.Count} deleted. There is no undo.", "dock-text");
        }

        private void TooWarm()
        {
            VisualElement page = Page("warm");
            Text(page, warmth + "\u00B0", "degrees");
            Text(page, warmth < 66 ? "This phone is a little warm. Please do not press it." : warmth < 72 ? "You pressed it. Please stop pressing it." : "Thank you for choosing Slamsmug. Please put it down and walk away.", "slogan");
            taps[page] = () => { warmth++; TooWarm(); };
        }
    }
}
