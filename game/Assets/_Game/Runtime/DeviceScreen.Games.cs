using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Wayc.Game
{
    /// <summary>Games on the consoles, each played with one finger. A tap on the screen or on any button does the same.</summary>
    public sealed partial class DeviceScreen
    {
        private Action button;

        /// <summary>The owner's game was lost by somebody in uniform.</summary>
        public event Action GameLost;
        public event Action<Noise> Sounded;

        /// <summary>Something on the device outside its screen was pressed.</summary>
        public void Press() => button?.Invoke();

        /// <summary>The whole page is one big button.</summary>
        private void OnPress(VisualElement page, Action action)
        {
            button = action;
            taps[page] = action;
        }

        private static void Every(VisualElement page, Action<float> tick)
        {
            float last = Time.time;
            page.schedule.Execute(() =>
            {
                if (page.parent == null) return;
                float passed = Mathf.Min(.05f, Time.time - last);
                last = Time.time;
                if (passed > 0) tick(passed);
            }).Every(16);
        }

        private static VisualElement Sprite(VisualElement parent, float width, float height, Color colour)
        {
            VisualElement sprite = Box(parent, "sprite");
            sprite.style.width = width;
            sprite.style.height = height;
            sprite.style.backgroundColor = colour;
            return sprite;
        }

        private static void Put(VisualElement sprite, float x, float y) => sprite.style.translate = new Translate(x, y);

        private void TitlePage(string kind, string title, string hint, Action start)
        {
            VisualElement page = Page(kind);
            page.AddToClassList("title-page");
            Text(page, title, "game-title");
            Text(page, hint, "game-hint");
            OnPress(page, start);
        }

        private void Lost(VisualElement over, string kind, string title, string reason, Action again)
        {
            Sounded?.Invoke(Noise.Lose);
            GameLost?.Invoke();
            button = null;
            taps.Clear();
            // Whoever is still tapping should at least see what happened.
            over.schedule.Execute(() => { if (over.parent != null) TitlePage(kind, title, reason, again); }).StartingIn(700);
        }

        // The Glitch: run, jump, and do not mind the glitches.

        private void MoustacheTitle() => TitlePage("run", "SUPER MOUSTACHE RUN", "Tap to jump over unattended luggage", MoustacheRun);

        private void MoustacheRun()
        {
            VisualElement page = Page("run"), world = Box(page, "world");
            float width = device.Resolution.x, ground = device.Resolution.y - 96, height = 0, rise = 0, pace = 430, wait = 1.1f, upsideDown = 0;
            VisualElement floor = Sprite(world, width, 96, Palette.Leaves);
            Put(floor, 0, ground);
            VisualElement hero = Sprite(world, 74, 96, Color.clear);
            VisualElement Part(float x, float y, float w, float h, Color colour) { VisualElement part = Sprite(hero, w, h, colour); Put(part, x, y); return part; }
            Part(8, 0, 52, 18, Palette.SodaRed);
            Part(8, 14, 66, 8, Palette.SodaRed);
            Part(12, 22, 48, 34, Palette.SkinTones[1]);
            Part(46, 27, 7, 10, Palette.Shadow);
            Part(30, 40, 40, 10, Palette.BananaBruise);
            Part(12, 56, 48, 24, Palette.MetalLamp);
            VisualElement left = Part(14, 80, 16, 16, Palette.Shadow), right = Part(42, 80, 16, 16, Palette.Shadow);
            Label score = Text(page, "0", "score");
            var bags = new List<(VisualElement look, float x, float size)>();
            int jumped = 0;
            bool lost = false;
            OnPress(page, () => { if (height > 0 || lost) return; rise = 1080; Sounded?.Invoke(Noise.Jump); });
            Every(page, dt =>
            {
                if (lost) return;
                rise -= 2900 * dt;
                height = Mathf.Max(0, height + rise * dt);
                Put(hero, 130, ground - 96 - height);
                float step = Mathf.Sin(Time.time * 22) * (height > 0 ? 0 : 8);
                Put(left, 14 + step, 80);
                Put(right, 42 - step, 80);
                if ((wait -= dt) < 0)
                {
                    wait = UnityEngine.Random.Range(.95f, 1.7f) * 430 / pace;
                    float size = UnityEngine.Random.Range(56, 92);
                    VisualElement bag = Sprite(world, size, size * .8f, UnityEngine.Random.value < .5f ? Palette.ConsoleCoral : Palette.Umbrella);
                    Put(Sprite(bag, size * .4f, 8, Palette.Shadow), size * .3f, -8);
                    Put(Sprite(bag, size, 6, Palette.Paper), 0, size * .36f);
                    bags.Add((bag, width + 20, size));
                }
                for (int i = bags.Count - 1; i >= 0; i--)
                {
                    (VisualElement look, float x, float size) = bags[i];
                    float now = x - pace * dt;
                    bags[i] = (look, now, size);
                    Put(look, now, ground - size * .8f);
                    if (now < 188 && now + size > 148 && height < size * .74f) lost = true;
                    if (x + size > 130 && now + size <= 130)
                    {
                        score.text = (++jumped).ToString();
                        pace += 14;
                        // That is why it is called that.
                        if (jumped % 5 == 0) upsideDown = 2.6f;
                    }
                    if (now + size > 0) continue;
                    look.RemoveFromHierarchy();
                    bags.RemoveAt(i);
                }
                upsideDown -= dt;
                world.style.rotate = new Rotate(upsideDown > 0 ? 180 : 0);
                score.style.translate = new Translate(upsideDown > 0 ? UnityEngine.Random.Range(-9, 9) : 0, 0);
                if (lost) Lost(page, "run", "YOU FELL OVER A BAG", $"It was unattended. {jumped} jumped. Tap to try again.", MoustacheRun);
            });
        }

        // The Blame Boy: stack suitcases in four shades of pea.

        private static Color Pea(float light) => Color.Lerp(Color.black, Palette.PeaScreen, light);

        private void StackTitle() => TitlePage("pea", "STACKIT", "Tap to drop. If it falls, blame the batteries.", Stack);

        private void Stack()
        {
            VisualElement page = Page("pea"), tower = Box(page, "world");
            const float block = 46;
            float screen = device.Resolution.x, floor = device.Resolution.y - 20, lastX = screen * .25f, lastWidth = screen * .5f, x = 0, speed = 190, direction = 1, camera = 0;
            int stacked = 0;
            bool lost = false;
            VisualElement Bag(float at, float width, int level)
            {
                VisualElement bag = Sprite(tower, width, block - 4, Pea(level % 2 == 0 ? .3f : .45f));
                Put(Sprite(bag, Mathf.Min(34, width * .4f), 6, Pea(.3f)), Mathf.Max(0, width / 2 - 17), -6);
                Put(bag, at, floor - (level + 1) * block);
                return bag;
            }
            Bag(lastX, lastWidth, 0);
            VisualElement moving = Bag(0, lastWidth, 1);
            Label score = Text(page, "0", "score");
            OnPress(page, () =>
            {
                if (lost) return;
                float from = Mathf.Max(x, lastX), to = Mathf.Min(x + lastWidth, lastX + lastWidth);
                moving.RemoveFromHierarchy();
                if (to - from < 6)
                {
                    lost = true;
                    Lost(page, "pea", "TIMBER", $"{stacked} bags. It was the wind. Tap to try again.", Stack);
                    return;
                }
                Sounded?.Invoke(Noise.Beep);
                Bag(from, to - from, ++stacked);
                (lastX, lastWidth) = (from, to - from);
                score.text = stacked.ToString();
                speed += 16;
                direction = stacked % 2 == 0 ? 1 : -1;
                x = direction > 0 ? 0 : screen - lastWidth;
                moving = Bag(x, lastWidth, stacked + 1);
            });
            Every(page, dt =>
            {
                camera = Mathf.Lerp(camera, Mathf.Max(0, stacked - 4) * block, 1 - Mathf.Exp(-6 * dt));
                tower.style.translate = new Translate(0, camera);
                if (lost) return;
                x += direction * speed * dt;
                if (x < 0 || x > screen - lastWidth) { direction = x < 0 ? 1 : -1; x = Mathf.Clamp(x, 0, Mathf.Max(0, screen - lastWidth)); }
                Put(moving, x, floor - (stacked + 2) * block);
            });
        }

        // The Dual Scream: something is asleep on the upper screen, and there are buttons on the lower one.

        private void DoNotWake()
        {
            VisualElement page = Page("scream"), upper = Box(page, "upper"), lower = Box(page, "lower");
            VisualElement face = Sprite(upper, 210, 190, Palette.SlipperPink);
            face.AddToClassList("creature");
            var eyes = new[] { Sprite(face, 40, 6, Palette.Shadow), Sprite(face, 40, 6, Palette.Shadow) };
            VisualElement mouth = Sprite(face, 40, 8, Palette.Shadow);
            Label says = Text(upper, "zzz", "says");
            Text(lower, "Do not wake it.", "game-hint");
            VisualElement row = Box(lower, "scream-buttons");
            int woken = 0;
            float awake = 0;
            foreach (string name in new[] { "Feed", "Pat", "Whisper" })
            {
                Label choice = Text(row, name, "scream-button");
                taps[choice] = () =>
                {
                    woken++;
                    awake = 1.6f;
                    Sounded?.Invoke(Noise.Scream);
                    GameLost?.Invoke();
                };
            }
            button = null;
            Every(page, dt =>
            {
                awake -= dt;
                bool up = awake > 0;
                float shake = up ? 9 : 0, size = up ? 40 : 6;
                Put(face, UnityEngine.Random.Range(-shake, shake), UnityEngine.Random.Range(-shake, shake) + (up ? 0 : Mathf.Sin(Time.time * 2) * 5));
                for (int i = 0; i < 2; i++) { eyes[i].style.height = size; Put(eyes[i], i == 0 ? 36 : 134, 62 - size / 2); }
                mouth.style.height = up ? 74 : 8;
                mouth.style.width = up ? 100 : 40;
                Put(mouth, up ? 55 : 85, up ? 98 : 120);
                says.text = up ? "A" + new string('A', Mathf.Min(11, 3 + woken)) + "!" : woken == 0 ? "zzz" : $"zzz (woken {woken} times)";
            });
        }

        // The camera

        private static readonly string[] Lunches =
        {
            "Lunch, Monday", "Lunch, Tuesday", "Lunch, Tuesday, from the side", "Thumb", "The same lunch, but in Paris", "Inside of the bag, 214 pictures", "Lunch, sideways. Finished."
        };
        private Texture snapshot;
        private int shown;

        /// <summary>Points the camera at whoever is there, and gives back the picture.</summary>
        public Func<Texture> Photograph { get; set; }

        private void Pictures()
        {
            VisualElement page = Page("camera");
            button = Shoot;
            bool mine = snapshot != null && shown == 0;
            if (mine)
            {
                VisualElement picture = Box(page, "picture");
                picture.style.backgroundImage = Background.FromRenderTexture((RenderTexture)snapshot);
            }
            else page.Add(new Glyph(GlyphKind.Photo, Palette.Fabrics[shown % Palette.Fabrics.Length], Palette.Banana));
            int lunch = snapshot != null ? shown - 1 : shown, count = Lunches.Length + (snapshot != null ? 1 : 0);
            VisualElement bar = Box(page, "camera-bar");
            Text(bar, mine ? "New. Eyes: open. Mood: closed." : Lunches[lunch], "camera-text");
            Text(bar, $"{4001 + shown} / {4000 + count}", "camera-text");
            taps[page] = () => { shown = (shown + 1) % count; Pictures(); };
        }

        private void Shoot()
        {
            if (Photograph == null) return;
            snapshot = Photograph();
            shown = 0;
            Sounded?.Invoke(Noise.Shutter);
            VisualElement page = Page("flash");
            button = null;
            page.schedule.Execute(() => { if (page.parent != null) Pictures(); }).StartingIn(160);
        }
    }
}
