using System;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using Wayc.Game;
using static Wayc.Game.Shapes;

namespace Wayc.EditorTools
{
    /// <summary>
    /// The rooms, one for each airport. They differ in colours, signs, where the window and the TV are and where the
    /// officer stands, and each has something going on outside that nobody at the airport comments on.
    /// </summary>
    internal static partial class Halls
    {
        private const float WallFront = 12.7f, Horizon = 95, Ground = -1.8f;
        private static readonly Vector3 FaceViewer = new Vector3(-90, 0, 0);

        private static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        private static Vector3 V(float all) => Vector3.one * all;
        private static Vector2 P(float x, float y) => new Vector2(x, y);

        private sealed class Room
        {
            public PropBuilder B;
            public Rect Window;
            public float Officer;

            /// <summary>Where something should be to be seen through the window: 0 is its left side and 1 its right.</summary>
            public float X(float part, float z)
            {
                float eye = -.6f + Officer, inWindow = Mathf.Lerp(Window.xMin, Window.xMax, part);
                return eye + (inWindow - eye) * (z + 24) / (WallFront + 24);
            }
        }

        private static Room Build(string name, Rect window, float officer, Color wall, Color stripe, Color floor, Color frame, Color sky, Color ground)
        {
            var b = new PropBuilder(name);
            var room = new Room { B = b, Window = window, Officer = officer };
            b.Add(RoundedBox(70, .4f, 40, .1f, 1), V(3, -4.4f, 5), floor, smoothness: .55f);
            Vector2 middle = window.center;
            Vector2[] hole = RoundedRect(window.width, window.height, .35f);
            Vector2[] edge = RoundedRect(70, 30, .1f).Select(p => p + P(3 - middle.x, 8 - middle.y)).ToArray();
            // It would keep the sun away from everything outside.
            NoShadow(b.Add(Ring(.5f, edge, hole), V(middle.x, middle.y, 13), wall, FaceViewer, .1f));
            b.Add(Ring(.8f, RoundedRect(window.width + .7f, window.height + .7f, .6f), hole), V(middle.x, middle.y, 12.9f), frame, FaceViewer, .4f);
            b.Add(RoundedBox(window.width + 1.2f, .3f, 1, .12f), V(middle.x, window.yMin - .3f, 12.5f), frame, smoothness: .4f);
            foreach ((float from, float to) in new[] { (-32f, window.xMin - .7f), (window.xMax + .7f, 38f) })
                b.Add(RoundedBox(to - from, 3.2f, .2f, .05f, 1), V((from + to) / 2, 3.4f, WallFront), stripe, smoothness: .1f);
            b.Add(RoundedBox(70, .5f, .4f, .1f, 1), V(3, -4, WallFront), Palette.MachineTrim);

            NoShadow(b.Add(RoundedBox(260, 90, 1, .1f, 1), V(20, 30, Horizon), sky, smoothness: 0, glow: .75f));
            b.Add(RoundedBox(260, .4f, Horizon - 13.5f, .1f, 1), V(20, Ground - .2f, (Horizon + 13.5f) / 2), ground, smoothness: .05f);
            return room;
        }

        private static GameObject NoShadow(GameObject part)
        {
            part.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return part;
        }

        private static GameObject Finish(Room room, Vector3 tv)
        {
            ContentBuilder.Set(room.B.Root.AddComponent<Hall>(), ("tv", tv), ("officer", room.Officer));
            return room.B.Save("Assets/_Game/Prefabs/Halls");
        }

        /// <summary>The name of the airport, hanging where everyone can see it.</summary>
        private static void Name(PropBuilder b, AirportDefinition airport, float x, float y, float width, Color board, Color ink)
        {
            b.Add(RoundedBox(width, 1.9f, .4f, .2f), V(x, y, 9), board, smoothness: .4f);
            ContentBuilder.Sign(b.Text("", V(x, y, 8.78f), P(width - 1.1f, 1.6f), 14, ink), "{0}", airport);
            foreach (int side in new[] { -1, 1 }) b.Add(Cylinder(.07f, 8, 10), V(x + side * width * .43f, y + 4.9f, 9), Palette.Steel);
        }

        private static void Notice(PropBuilder b, string text, float x, float y, Vector2 size, Color board, Color ink, float tilt = 0)
        {
            b.Add(RoundedBox(size.x, size.y, .12f, .06f), V(x, y, 12.5f), board, V(0, 0, tilt), .3f);
            b.Text(text, V(x, y, 12.4f), size * .86f, 9, ink, V(0, 0, tilt));
        }

        private static void WallText(PropBuilder b, string text, float x, float width, Color ink) => b.Text(text, V(x, 3.4f, 12.55f), P(width, 1.6f), 10, ink);

        /// <summary>The upper windows, where there is room for them.</summary>
        private static void UpperWindows(PropBuilder b, Color frame, Color sky, params float[] at)
        {
            foreach (float x in at)
            {
                b.Add(RoundedBox(10.6f, 7.2f, .3f, .3f), V(x, 10.8f, WallFront), frame, smoothness: .4f);
                b.Add(RoundedBox(10, 6.6f, .2f, .2f), V(x, 10.8f, 12.58f), sky, smoothness: .9f, glow: .75f);
            }
        }

        private static void Clouds(Room room, Color colour, float seconds, params (float part, float height, float size)[] clouds)
        {
            int i = 0;
            foreach ((float part, float height, float size) in clouds)
            {
                Transform cloud = room.B.Pivot("Cloud", V(room.X(part, 85) - 45, height, 85));
                foreach ((float x, float y, float r) in new[] { (-2.2f, 0f, 1.3f), (0, .7f, 2f), (2.3f, .1f, 1.5f), (.9f, -.3f, 1.4f) })
                    NoShadow(room.B.Add(Ball(r * size), V(x * size, y * size, 0), colour, smoothness: 0, glow: .35f, parent: cloud));
                ContentBuilder.Set(cloud.gameObject.AddComponent<Drifting>(), ("travel", V(90, 0, 0)), ("seconds", seconds), ("delay", seconds / 2 + i++ * 4f));
            }
        }

        private static Mesh Ball(float radius) => Capsule(radius, radius * 2 + .001f, 24);

        private static void Wire(Component target, string field, params Component[] parts)
        {
            var data = new SerializedObject(target);
            ContentBuilder.Fill(data.FindProperty(field), parts);
            data.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Transform Joint(PropBuilder b, Transform parent, string name, Vector3 at)
        {
            Transform joint = b.Pivot(name, Vector3.zero);
            joint.SetParent(parent, false);
            joint.localPosition = at;
            return joint;
        }

        // Malmö: the tower that turns, and gulls that do not get anywhere.
        public static GameObject Malmo(AirportDefinition airport)
        {
            Room room = Build("Hall Malmo", Rect.MinMaxRect(7.4f, -.9f, 17, 5.7f), 0, Palette.Wall, Palette.WallStripe, Palette.Floor, Palette.Machine, Palette.Sky, Palette.Grass);
            PropBuilder b = room.B;
            UpperWindows(b, Palette.Machine, Palette.Sky, -13, 0, 13);
            Name(b, airport, -1.5f, 9.6f, 17.5f, Palette.Sign, Palette.Paper);
            WallText(b, "Gates 1 - 9B »", -14.5f, 7, Palette.Paper);
            b.Add(RoundedBox(260, .1f, 30, .02f, 1), V(20, Ground + .05f, 78), Palette.Sea, smoothness: .7f);
            // The bridge to somewhere cheaper.
            foreach (float part in new[] { .02f, .22f })
            {
                float x = room.X(part, 80);
                foreach (float side in new[] { -.4f, .4f }) b.Add(RoundedBox(.35f, 9, .35f, .1f, 1), V(x + side, Ground + 4.5f, 80), Palette.Steel);
                for (int i = 1; i < 5; i++)
                    foreach (int side in new[] { -1, 1 })
                        b.Add(Cylinder(.05f, Mathf.Sqrt(i * i * 2.2f + i * i * 2.6f), 5), V(x + side * i * .8f, Ground + 3 + i * .85f, 80), Palette.Paper, V(0, 0, side * 43));
            }
            b.Add(RoundedBox(70, .4f, 1.2f, .1f, 1), V(room.X(.1f, 80), Ground + 2.6f, 80), Palette.MachineTrim);

            const float towerZ = 48, storey = 1.05f;
            Transform tower = b.Pivot("Twisting tower", V(room.X(.72f, towerZ), Ground, towerZ));
            var storeys = new Transform[9];
            for (int i = 0; i < storeys.Length; i++)
            {
                storeys[i] = Joint(b, tower, "Storey " + (i + 1), V(0, i * storey, 0));
                Vector2[] plan = { P(-1.3f, -1.1f), P(1.3f, -1.1f), P(1.3f, .8f), P(0, 1.6f), P(-1.3f, .8f) };
                b.Add(Extrude(storey - .14f, plan), V(0, storey / 2, 0), Palette.Paper, smoothness: .3f, parent: storeys[i]);
                b.Add(Extrude(.14f, plan.Select(p => p * .92f).ToArray()), V(0, storey - .03f, 0), Palette.Gunmetal, parent: storeys[i]);
                for (int row = 0; row < 2; row++)
                {
                    float y = .32f + row * .38f;
                    foreach (int side in new[] { -1, 1 }) b.Add(RoundedBox(.03f, .15f, 1.5f, .01f, 1), V(side * 1.3f, y, -.15f), Palette.TvPicture, smoothness: .8f, parent: storeys[i]);
                    b.Add(RoundedBox(2.2f, .15f, .03f, .01f, 1), V(0, y, -1.1f), Palette.TvPicture, smoothness: .8f, parent: storeys[i]);
                }
            }
            tower.localScale = Vector3.one * .84f;
            Wire(tower.gameObject.AddComponent<TwistingTower>(), "storeys", storeys);
            foreach ((float part, float z, float w, float h) in new[] { (.42f, 52f, 3f, 2.2f), (.55f, 56f, 4f, 3f), (.9f, 54f, 4f, 2.4f), (1f, 50f, 3f, 3.2f) })
                b.Add(RoundedBox(w, h, 3, .1f, 1), V(room.X(part, z), Ground + h / 2, z), z > 53 ? Palette.Brick : Palette.WallStripe, smoothness: .1f);
            Clouds(room, Palette.Cloud, 70, (.1f, 17, 1.3f), (.5f, 14, 1), (.8f, 18, 1.6f));
            // Flying to the left, as hard as they can.
            for (int i = 0; i < 3; i++)
            {
                float z = 26 + i * 5;
                Transform gull = b.Pivot("Gull", V(room.X(-.25f, z), 3.6f + i * .9f, z));
                b.Add(Capsule(.16f, .95f, 14), Vector3.zero, Palette.Paper, V(0, 0, 90), parent: gull);
                b.Add(Lathe(10, true, P(0, 0), P(.07f, 0), P(0, .24f)), V(-.45f, 0, 0), Palette.ToyOrange, V(0, 0, 90), parent: gull);
                Transform left = Joint(b, gull, "Wing", V(0, .08f, -.08f)), right = Joint(b, gull, "Wing", V(0, .08f, .08f));
                left.localRotation = Quaternion.Euler(0, 90, 0);
                foreach ((Transform wing, int side) in new[] { (left, -1), (right, 1) }) b.Add(RoundedBox(.9f, .05f, .3f, .02f, 1), V(side * .45f, 0, 0), Palette.Steel, parent: wing);
                var drift = gull.gameObject.AddComponent<Drifting>();
                ContentBuilder.Set(drift, ("travel", V(24, 0, 0)), ("seconds", 24f + i * 5), ("delay", i * 11f), ("bob", .5f));
                Wire(drift, "wings", left, right);
            }
            return Finish(room, V(11.9f, 8.3f, 7));
        }

        // Los Angeless: letters that fall over, and cheaper ones that replace them.
        public static GameObject LosAngeless(AirportDefinition airport, Figure figure)
        {
            Room room = Build("Hall Los Angeless", Rect.MinMaxRect(3.7f, -.9f, 13.2f, 6.6f), 4.4f, Palette.StudioWall, Palette.StudioTeal, Palette.BrickGrey, Palette.ConsoleCoral, Palette.Sunset, Palette.DryHill);
            PropBuilder b = room.B;
            Name(b, airport, 1.7f, 9.7f, 15.5f, Palette.ConsoleCoral, Palette.Paper);
            WallText(b, "Valet gates »", 17.6f, 5.6f, Palette.Paper);
            Notice(b, "Silence, always filming", 8.6f, 7.85f, P(6.4f, .9f), Palette.Shadow, Palette.Banana);
            Notice(b, "Lost luggage\nand auditions", -9.6f, 6.6f, P(3.6f, 1.6f), Palette.Paper, Palette.StudioTeal, -3);
            // A star on the floor for everybody who was here before you.
            for (int i = 0; i < 4; i++)
            {
                Vector2[] star = Enumerable.Range(0, 10).Select(k => { float a = k * Mathf.PI / 5 + Mathf.PI / 2, r = k % 2 == 0 ? .9f : .38f; return P(Mathf.Cos(a) * r, Mathf.Sin(a) * r); }).ToArray();
                b.Add(Extrude(.03f, star), V(4.6f + i * 3.4f, -4.18f, 9.6f), Palette.ConsoleYellow, smoothness: .7f, metallic: .4f);
            }

            const float signZ = 34;
            float left = room.X(.06f, signZ), right = room.X(.94f, signZ), step = (right - left) / 8;
            const float ridge = 1.1f;
            foreach ((float part, float z, float w, float h) in new[] { (.5f, 45f, 28f, 9f), (.05f, 48f, 26f, 13f), (.95f, 50f, 30f, 15f) })
            {
                GameObject hill = b.Add(Ball(1), V(room.X(part, z), Ground, z), part == .5f ? Palette.DryHill : Palette.Grass, smoothness: 0);
                hill.transform.localScale = V(w * .8f, (h - 1) * .5f, 9);
            }
            b.Add(RoundedBox(right - left + 7, ridge - Ground, 6, .5f), V((left + right) / 2, (ridge + Ground) / 2, signZ - .5f), Palette.DryHill, smoothness: 0);
            Transform sign = b.Pivot("Letters", Vector3.zero);
            const string real = "HOLLYWOOD", cardboard = "HOLYMOLEY";
            Transform Post(char c, int i, float height)
            {
                Transform letter = Joint(b, sign, c.ToString(), V(left + i * step, ridge, signZ));
                foreach (int side in new[] { -1, 1 }) b.Add(Cylinder(.05f, height, 6), V(side * step * .25f, height / 2, .22f), Palette.Wood, parent: letter);
                return letter;
            }
            // The real ones stand by themselves, for a while. The replacements are painted on whatever was in the van.
            Transform[] good = real.Select((c, i) =>
            {
                Transform letter = Post(c, i, 2.6f);
                b.Add(Letter(c, step * .84f, 3, .52f, .3f), V(0, 1.55f, 0), Palette.Paper, FaceViewer, .1f, parent: letter);
                return letter;
            }).ToArray();
            Transform[] Row(string word, Color board, Color ink, float height) => word.Select((c, i) =>
            {
                Transform letter = Post(c, i, height);
                b.Add(RoundedBox(step * .86f, height, .14f, .04f, 1), V(0, height / 2 + .12f, 0), board, smoothness: .05f, parent: letter);
                b.Text(c.ToString(), V(0, height * .62f, -.09f), P(step * .84f, height * 1.1f), 40, ink, parent: letter);
                return letter;
            }).ToArray();
            Transform van = b.Pivot("Van", V(left - 1.4f, ridge, signZ - 2.2f));
            var letters = sign.gameObject.AddComponent<LettersOnHill>();
            Transform[] cheap = Row(cardboard, Palette.Cardboard, Palette.BananaBruise, 2.6f);
            foreach (Transform letter in cheap) letter.gameObject.SetActive(false);
            Wire(letters, "letters", good);
            Wire(letters, "cardboard", cheap);
            ContentBuilder.Set(letters, ("figurePrefab", figure), ("van", van));
            foreach ((float part, float z) in new[] { (.03f, 22f), (.97f, 24f), (.84f, 20f) }) Palm(b, V(room.X(part, z), Ground - 1.4f, z), 4.3f);
            Clouds(room, Palette.Paper, 120, (.3f, 20, .9f));
            return Finish(room, V(16.4f, 6.4f, 7));
        }

        /// <summary>A standing letter, as wide and high as asked for. Only knows the ones that are needed on the hill.</summary>
        private static Mesh Letter(char c, float width, float height, float stroke, float depth)
        {
            float x = width / 2, y = height / 2, s = stroke;
            switch (c)
            {
                case 'H': return Extrude(depth, P(-x, -y), P(s - x, -y), P(s - x, -s / 2), P(x - s, -s / 2), P(x - s, -y), P(x, -y), P(x, y), P(x - s, y), P(x - s, s / 2), P(s - x, s / 2), P(s - x, y), P(-x, y));
                case 'L': return Extrude(depth, P(-x, -y), P(x, -y), P(x, s - y), P(s - x, s - y), P(s - x, y), P(-x, y));
                case 'Y': return Extrude(depth, P(-s / 2, -y), P(s / 2, -y), P(s / 2, -.1f * y), P(x, y), P(x - s * 1.05f, y), P(0, .28f * y), P(s * 1.05f - x, y), P(-x, y), P(-s / 2, -.1f * y));
                case 'W':
                    float t = s * .72f, foot = x * .52f;
                    return Extrude(depth, P(-foot - t / 2, -y), P(t / 2 - foot, -y), P(0, .1f * y), P(foot - t / 2, -y), P(foot + t / 2, -y), P(x, y), P(x - t, y), P(foot, -.35f * y), P(t / 2, .75f * y), P(-t / 2, .75f * y), P(-foot, -.35f * y), P(t - x, y), P(-x, y));
                case 'O': return Ring(depth, RoundedRect(width, height, x * .95f), RoundedRect(width - s * 2, height - s * 2, (x - s) * .95f));
                default:
                    // A D: an O with the corners of its back left square.
                    Vector2[] Bow(float w, float h, float r) => RoundedRect(w, h, r).Select(p => p.x < 0 ? P(-w / 2, p.y < 0 ? -h / 2 : h / 2) + (Mathf.Abs(p.y) < h / 2 - r ? P(0, p.y) - P(0, Mathf.Sign(p.y) * h / 2) : Vector2.zero) : p).ToArray();
                    return Ring(depth, Bow(width, height, x * .95f), Bow(width - s * 2, height - s * 2, (x - s) * .95f));
            }
        }

        private static void Palm(PropBuilder b, Vector3 at, float height)
        {
            Transform palm = b.Pivot("Palm", at);
            Vector3[] stem = Enumerable.Range(0, 9).Select(i => i / 8f).Select(t => V(t * t * .7f, t * height, .01f * t)).ToArray();
            for (int i = 0; i < 8; i++) b.Add(Cylinder(.2f - i * .012f, height / 8 + .08f, 10), (stem[i] + stem[i + 1]) / 2, i % 2 == 0 ? Palette.Wood : Palette.Teddy, Quaternion.FromToRotation(Vector3.up, stem[i + 1] - stem[i]).eulerAngles, .05f, parent: palm);
            for (int i = 0; i < 9; i++)
            {
                Transform leaf = Joint(b, palm, "Leaf", stem[8]);
                leaf.localRotation = Quaternion.Euler(0, i * 40, 0);
                b.Add(RoundedBox(1.1f, .07f, .42f, .03f, 1), V(.5f, .14f, 0), Palette.Leaves, V(0, 0, 8), .1f, parent: leaf);
                b.Add(RoundedBox(1, .06f, .34f, .03f, 1), V(1.35f, -.12f, 0), Palette.Leaves, V(0, 0, -42), .1f, parent: leaf);
            }
        }

        /// <summary>A terraced house. Every floor has the same row of windows, with a door below the first one.</summary>
        private static void House(PropBuilder b, Vector3 foot, float width, int columns, int floors, Color wall)
        {
            const float floor = 1.5f, depth = 4, glassWidth = .72f, glassHeight = .86f;
            float height = floors * floor + .35f, step = width / columns, front = -depth / 2;
            Transform house = b.Pivot("House", foot);
            b.Add(RoundedBox(width, height, depth, .05f, 1), V(0, height / 2, 0), wall, smoothness: .05f, parent: house);
            b.Add(RoundedBox(width, .22f, depth + .3f, .05f, 1), V(0, height, 0), Palette.Paper, smoothness: .1f, parent: house);
            foreach (int side in new[] { -1, 1 }) b.Add(RoundedBox(.6f, .9f, .8f, .05f, 1), V(side * width * .3f, height + .5f, .6f), Palette.Brick, smoothness: .05f, parent: house);
            for (int row = 0; row < floors; row++)
                for (int column = 0; column < columns; column++)
                {
                    float x = (column + .5f) * step - width / 2, y = (row + .5f) * floor + .1f;
                    if (row == 0 && column == 0)
                    {
                        b.Add(RoundedBox(.86f, 1.3f, .1f, .04f, 1), V(x, .65f, front - .03f), Palette.Paper, parent: house);
                        b.Add(RoundedBox(.66f, 1.16f, .1f, .04f, 1), V(x, .58f, front - .08f), Palette.RoyalBlue, smoothness: .7f, parent: house);
                        continue;
                    }
                    b.Add(RoundedBox(glassWidth + .16f, glassHeight + .16f, .1f, .03f, 1), V(x, y, front - .03f), Palette.Paper, smoothness: .1f, parent: house);
                    b.Add(RoundedBox(glassWidth, glassHeight, .1f, .02f, 1), V(x, y, front - .07f), Palette.TvPicture, smoothness: .8f, parent: house);
                    b.Add(RoundedBox(glassWidth, .07f, .06f, .01f, 1), V(x, y, front - .12f), Palette.Paper, parent: house);
                }
        }

        // London: one more deck every time.
        public static GameObject London(AirportDefinition airport)
        {
            Room room = Build("Hall London", Rect.MinMaxRect(5.9f, -1.2f, 18.6f, 5.4f), 2, Palette.BrickGrey, Palette.ClubGreen, Palette.WallStripe, Palette.Wood, Palette.GreySky, Palette.Road);
            PropBuilder b = room.B;
            // Panels, because this used to be a club for gentlemen. It still smells of it.
            for (int i = 0; i < 6; i++) b.Add(Ring(.12f, RoundedRect(3.4f, 4.6f, .15f), RoundedRect(3, 4.2f, .1f)), V(-20 + i * 4.1f, -1.3f, WallFront), Palette.ClubGreen, FaceViewer, .3f);
            Name(b, airport, 10.7f, 8.9f, 13.5f, Palette.RoyalBlue, Palette.Paper);
            WallText(b, "Queue »", -15.4f, 5, Palette.Paper);
            Notice(b, "Queue for\nthe queue", -10.6f, 6.7f, P(3.4f, 1.7f), Palette.RoyalBlue, Palette.Paper);
            Notice(b, "Mind the bag", 12.2f, 6.75f, P(5, .9f), Palette.BusRed, Palette.Paper);

            b.Add(RoundedBox(260, .2f, 8, .05f, 1), V(20, Ground + .08f, 17.5f), Palette.MachineTrim, smoothness: .1f);
            for (int i = 0; i < 14; i++) b.Add(RoundedBox(1.6f, .03f, .2f, .01f, 1), V(-4 + i * 4, Ground + .02f, 33), Palette.Paper, smoothness: .1f);
            const float housesZ = 46;
            float at = room.X(-.12f, housesZ);
            foreach ((float w, int columns, int floors, int k) in new[] { (5.4f, 3, 3, 0), (4.2f, 2, 2, 1), (6.6f, 4, 3, 2), (4.2f, 2, 3, 1), (5.4f, 3, 2, 0) })
            {
                House(b, V(at + w / 2, Ground, housesZ), w, columns, floors, new[] { Palette.Brick, Palette.TeddyLight, Palette.Teddy }[k]);
                at += w + .08f;
            }
            // Room for the clock tower.
            at += 3.6f;
            House(b, V(at + 2.7f, Ground, housesZ), 5.4f, 3, 3, Palette.Brick);
            // Big Bean. It is always tea time.
            Transform tower = b.Pivot("Clock tower", V(room.X(.77f, 50), Ground, 50));
            b.Add(RoundedBox(2.4f, 8, 2.4f, .1f, 1), V(0, 4, 0), Palette.Teddy, smoothness: .05f, parent: tower);
            b.Add(RoundedBox(2.8f, 2.6f, 2.8f, .15f, 1), V(0, 8.2f, 0), Palette.TeddyLight, smoothness: .05f, parent: tower);
            b.Add(Lathe(4, false, P(0, 0), P(1.9f, 0), P(0, 2.6f)), V(0, 9.5f, 0), Palette.ClubGreen, V(0, 45, 0), parent: tower);
            b.Add(Cylinder(1.05f, .1f), V(0, 8.2f, -1.42f), Palette.Paper, FaceViewer, parent: tower);
            b.Add(RoundedBox(.12f, .85f, .05f, .02f, 1), V(0, 8.55f, -1.5f), Palette.Shadow, parent: tower);
            b.Add(RoundedBox(.12f, .6f, .05f, .02f, 1), V(.2f, 8.02f, -1.5f), Palette.Shadow, V(0, 0, 48), parent: tower);

            tower.localScale = Vector3.one * .74f;
            const float busZ = 30, deck = 1.35f;
            Transform bus = b.Pivot("Bus", V(room.X(-.45f, busZ), Ground, busZ));
            var decks = new Transform[7];
            for (int i = 0; i < decks.Length; i++)
            {
                decks[i] = Joint(b, i == 0 ? bus : decks[i - 1], "Deck " + (i + 1), V(0, i == 0 ? .45f : deck, 0));
                b.Add(RoundedBox(6, deck, 2, .16f), V(0, deck / 2, 0), Palette.BusRed, smoothness: .6f, parent: decks[i]);
                for (int w = 0; w < 5; w++) b.Add(RoundedBox(.9f, .62f, .06f, .03f, 1), V(-2.2f + w * 1.1f, deck * .56f, -1), Palette.TvPicture, smoothness: .9f, parent: decks[i]);
                b.Add(RoundedBox(5.9f, .07f, 2.04f, .02f, 1), V(0, deck * .13f, 0), Palette.Paper, parent: decks[i]);
            }
            b.Text("404  SOMEWHERE NEAR", V(0, .3f, -1.03f), P(4.5f, .32f), 5, Palette.Banana, parent: decks[0]);
            var wheels = new[] { -1.9f, 1.9f }.Select(x =>
            {
                Transform wheel = Joint(b, bus, "Wheel", V(x, .45f, -.95f));
                b.Add(Cylinder(.48f, .3f), Vector3.zero, Palette.Shadow, FaceViewer, parent: wheel);
                b.Add(RoundedBox(.5f, .14f, .04f, .02f, 1), V(0, 0, -.17f), Palette.Steel, parent: wheel);
                return wheel;
            }).ToArray();
            var growing = bus.gameObject.AddComponent<GrowingBus>();
            Wire(growing, "decks", decks);
            Wire(growing, "wheels", wheels);
            ContentBuilder.Set(growing, ("distance", (room.X(1.4f, busZ) - room.X(-.45f, busZ))));
            Clouds(room, Palette.MachineTrim, 90, (.1f, 15, 1.8f), (.4f, 17, 2.2f), (.7f, 14, 1.9f), (.95f, 18, 2));
            return Finish(room, V(.6f, 10, 7));
        }

        // Sydknee: do not feed the referee.
        public static GameObject Sydknee(AirportDefinition airport)
        {
            Room room = Build("Hall Sydknee", Rect.MinMaxRect(4.3f, -1.5f, 21.5f, 5.2f), 5, Palette.BushWall, Palette.Timber, Palette.Brick, Palette.Timber, Palette.OutbackSky, Palette.Outback);
            PropBuilder b = room.B;
            Name(b, airport, 1, 9.7f, 12.8f, Palette.Umbrella, Palette.SafetyYellow);
            WallText(b, "G'dates »", -11, 4, Palette.Paper);
            foreach ((string text, float x, float tilt) in new[] { ("FRUIT\nNEXT 0 KM", 20.4f, 45f) })
            {
                b.Add(RoundedBox(2.6f, 2.6f, .12f, .2f), V(x, 8.2f, 12.5f), Palette.SafetyYellow, V(0, 0, tilt), .4f);
                b.Text(text, V(x, 8.2f, 12.4f), P(2.5f, 1.4f), 7, Palette.Shadow);
            }
            Notice(b, "Everything here is\nfine and can kill you", -9.2f, 6.9f, P(4.4f, 1.6f), Palette.SafetyYellow, Palette.Shadow);

            // Something large and red in the distance, and something white that is definitely an opera house.
            GameObject rock = b.Add(Ball(1), V(room.X(.2f, 85), Ground, 85), Palette.Brick, smoothness: 0);
            rock.transform.localScale = V(17, 5, 6);
            b.Add(RoundedBox(24, .1f, 9, .02f, 1), V(room.X(.8f, 70), Ground + .06f, 70), Palette.Sea, smoothness: .7f);
            for (int i = 0; i < 4; i++)
            {
                GameObject sail = b.Add(Lathe(20, true, P(0, 0), P(1.5f, 0), P(1.35f, 1.2f), P(.8f, 2.6f), P(0, 3.6f)), V(room.X(.8f, 66) - 3 + i * 1.9f, Ground + .3f, 66), Palette.Paper, V(0, 0, -24 + (i == 3 ? 50 : 0)), .5f);
                sail.transform.localScale = V(.8f, 1.15f - Mathf.Abs(i - 1) * .2f, .5f);
            }

            const float rooZ = 27;
            Transform roo = b.Pivot("Kangaroo", V(room.X(-.12f, rooZ), Ground, rooZ));
            Transform body = Joint(b, roo, "Body", Vector3.zero);
            void Fur(Mesh mesh, Vector3 at, Vector3 turn, Color? colour = null, Transform parent = null) => b.Add(mesh, at, colour ?? Palette.Kangaroo, turn, .05f, parent: parent != null ? parent : body);
            Fur(Capsule(.62f, 1.9f, 22), V(-.05f, 1.6f, 0), V(0, 0, -24));
            Fur(Capsule(.42f, 1.5f, 20), V(.3f, 2.25f, 0), V(0, 0, -14));
            Fur(Capsule(.46f, 1.2f, 18), V(.14f, 1.62f, 0), V(0, 0, -20), Palette.TeddyLight);
            Fur(Capsule(.22f, .9f, 16), V(.52f, 2.95f, 0), V(0, 0, -16));
            Fur(Capsule(.27f, .95f, 18), V(.82f, 3.32f, 0), V(0, 0, 78));
            Fur(Ball(.1f), V(1.3f, 3.42f, 0), Vector3.zero, Palette.Shadow);
            foreach (int side in new[] { -1, 1 })
            {
                Fur(Capsule(.1f, .75f, 12), V(.5f, 3.85f, side * .16f), V(side * 12, 0, 10));
                Fur(Ball(.07f), V(.98f, 3.5f, side * .22f), Vector3.zero, Palette.Shadow);
                Fur(Capsule(.09f, .7f, 12), V(.82f, 2.2f, side * .34f), V(0, 0, 50));
            }
            Transform tail = Joint(b, body, "Tail", V(-.5f, 1.15f, 0));
            Vector3[] curve = Enumerable.Range(0, 14).Select(i => i / 13f).Select(t => V(-t * 1.9f, -.75f * Mathf.Sin(t * 2.2f), .001f * t)).ToArray();
            Fur(Tube(curve, Enumerable.Range(0, 14).Select(i => Mathf.Lerp(.34f, .09f, i / 13f)).ToArray(), 14), Vector3.zero, Vector3.zero, parent: tail);
            Transform[] legs = new[] { -1, 1 }.Select(side =>
            {
                Transform leg = Joint(b, body, "Leg", V(-.15f, 1.15f, side * .42f));
                Fur(Capsule(.32f, 1.05f, 16), V(.12f, -.25f, 0), V(0, 0, 40), parent: leg);
                Fur(Capsule(.13f, .85f, 12), V(.05f, -.75f, 0), V(0, 0, -35), parent: leg);
                Fur(Capsule(.13f, 1.1f, 12), V(.35f, -1.03f, 0), V(0, 0, 90), parent: leg);
                return leg;
            }).ToArray();
            var kangaroo = roo.gameObject.AddComponent<Kangaroo>();
            ContentBuilder.Set(kangaroo, ("body", body), ("tail", tail), ("distance", room.X(1.1f, rooZ) - room.X(-.12f, rooZ)));
            Wire(kangaroo, "legs", legs);

            const float ringZ = 18.5f;
            Transform ring = b.Pivot("Koalas", V(room.X(.8f, ringZ), Ground - .6f, ringZ));
            b.Add(Cylinder(2.7f, .3f), V(0, 0, 0), Palette.Grass, smoothness: 0, parent: ring);
            var bodies = new Transform[2];
            var heads = new Transform[2];
            var arms = new Transform[4];
            for (int i = 0; i < 2; i++)
            {
                Transform side = Joint(b, ring, i == 0 ? "Left koala" : "Right koala", V(i == 0 ? -.98f : .98f, .15f, 0));
                side.localRotation = Quaternion.Euler(0, i == 0 ? 0 : 180, 0);
                Transform koala = bodies[i] = Joint(b, side, "Body", Vector3.zero);
                void Grey(Mesh mesh, Vector3 at, Color? colour = null, Vector3 turn = default, Transform parent = null) => b.Add(mesh, at, colour ?? Palette.Koala, turn, .02f, parent: parent != null ? parent : koala);
                Grey(Capsule(.55f, 1.5f, 22), V(0, .95f, 0));
                Grey(Capsule(.4f, 1.1f, 20), V(.2f, .9f, 0), Palette.Cloud);
                foreach (int z in new[] { -1, 1 }) Grey(Capsule(.2f, .6f, 14), V(.15f, .2f, z * .3f), turn: V(0, 0, 70));
                Transform head = heads[i] = Joint(b, koala, "Head", V(.05f, 1.75f, 0));
                Grey(Ball(.55f), V(0, .3f, 0), parent: head);
                Grey(Capsule(.13f, .36f, 14), V(.55f, .3f, 0), Palette.Shadow, parent: head);
                foreach (int z in new[] { -1, 1 })
                {
                    Grey(Ball(.28f), V(-.05f, .68f, z * .52f), parent: head);
                    Grey(Ball(.17f), V(.1f, .68f, z * .54f), Palette.Icing, parent: head);
                    Grey(Ball(.075f), V(.47f, .46f, z * .24f), Palette.Shadow, parent: head);
                    // Very cross.
                    Grey(Capsule(.04f, .28f, 8), V(.5f, .6f, z * .22f), Palette.Shadow, V(z * 62, 0, 0), head);
                    Transform arm = arms[i * 2 + (z + 1) / 2] = Joint(b, koala, "Arm", V(.1f, 1.35f, z * .48f));
                    Grey(Capsule(.16f, .85f, 14), V(0, -.35f, 0), parent: arm);
                    Grey(Ball(.24f), V(0, -.78f, 0), i == 0 ? Palette.SodaRed : Palette.MetalLamp, parent: arm);
                }
            }
            var fight = ring.gameObject.AddComponent<KoalaFight>();
            Wire(fight, "bodies", bodies);
            Wire(fight, "heads", heads);
            Wire(fight, "arms", arms);
            foreach ((float part, float z, float size) in new[] { (.03f, 34f, 1.2f), (.55f, 44f, 1.4f), (.99f, 24f, 1f) })
            {
                Vector3 at = V(room.X(part, z), Ground, z);
                b.Add(Cylinder(.22f * size, 3 * size, 12), at + V(0, 1.5f * size, 0), Palette.Cloud, V(0, 0, 6), .1f);
                foreach (Vector3 bush in new[] { V(-.8f, 3.2f, 0), V(.7f, 3.5f, .2f), V(0, 4.1f, 0) }) b.Add(Ball(1.05f * size), at + bush * size, Palette.Leaves, smoothness: 0);
            }
            Clouds(room, Palette.Cloud, 100, (.35f, 17, 1.1f));
            return Finish(room, V(12, 9, 7));
        }
    }
}
