using System.Linq;
using UnityEngine;
using Wayc.Game;
using static Wayc.Game.Shapes;
using static Wayc.Game.XRayMaterial;

namespace Wayc.EditorTools
{
    /// <summary>What nearly everybody packs. Dull on purpose: the odd things need something to hide among.</summary>
    internal static partial class ItemProps
    {
        /// <summary>Everything in this colour gets a new one in each bag.</summary>
        private static PropBuilder Dye(this PropBuilder b, Color cloth)
        {
            Renderer[] parts = b.Root.GetComponentsInChildren<MeshRenderer>().Where(r => r.sharedMaterial.HasProperty("_BaseColor") && r.sharedMaterial.GetColor("_BaseColor") == cloth).ToArray();
            var dyed = new UnityEditor.SerializedObject(b.Root.AddComponent<Dyed>());
            Fill(dyed.FindProperty("cloth"), parts);
            dyed.ApplyModifiedPropertiesWithoutUndo();
            return b;
        }

        /// <summary>One curved body, thin at the neck, with the five soft edges a banana has.</summary>
        public static PropBuilder Banana()
        {
            var b = new PropBuilder("Banana");
            const int steps = 72, sides = 40;
            const float length = 2.05f, lie = .185f;
            var thickness = new AnimationCurve(new Keyframe(0, .062f), new Keyframe(.03f, .056f), new Keyframe(.11f, .055f), new Keyframe(.2f, .098f), new Keyframe(.32f, .165f),
                new Keyframe(.5f, .188f), new Keyframe(.7f, .176f), new Keyframe(.84f, .128f), new Keyframe(.93f, .07f), new Keyframe(.965f, .042f), new Keyframe(1, .038f));
            for (int i = 0; i < thickness.length; i++) thickness.SmoothTangents(i, 0);
            var spine = new Vector3[steps + 1];
            for (int i = 1; i <= steps; i++)
            {
                float t = (i - .5f) / steps;
                // The neck bends more than the rest.
                float heading = (50 - 84 * t + 26 * Mathf.Pow(1 - Mathf.Clamp01(t / .3f), 2)) * Mathf.Deg2Rad;
                spine[i] = spine[i - 1] + V(Mathf.Cos(heading), 0, Mathf.Sin(heading)) * length / steps;
            }
            Vector3 middle = V((spine.Min(p => p.x) + spine.Max(p => p.x)) / 2, -lie, (spine.Min(p => p.z) + spine.Max(p => p.z)) / 2);
            for (int i = 0; i <= steps; i++) spine[i] -= middle;
            float Radius(int i) => thickness.Evaluate((float)i / steps);
            float Edge(float angle)
            {
                float part = Mathf.Repeat(angle, Mathf.PI * .4f) - Mathf.PI * .2f;
                return Mathf.Lerp(1, .84f / Mathf.Cos(part), .5f);
            }
            void Piece(int from, int to, Color colour, float density) => b.Add(Tube(spine, Enumerable.Range(0, steps + 1).Select(Radius).ToArray(), sides, Edge, from, to),
                Vector3.zero, colour, smoothness: .32f).XRay(Organic, density);

            Piece(0, 2, Palette.BananaBruise, 3);
            int[] cuts = { 2, 7, 10, 13, 16, 19, 22 };
            for (int i = 0; i + 1 < cuts.Length; i++)
                Piece(cuts[i], cuts[i + 1], Color.Lerp(Palette.BananaNeck, Palette.Banana, (i + .5f) / (cuts.Length - 1)), 2.4f);
            Piece(22, 66, Palette.Banana, 2);
            Piece(66, 69, Color.Lerp(Palette.Banana, Palette.BananaBruise, .4f), 2.4f);
            Piece(69, steps, Palette.BananaBruise, 4);

            (Vector3 at, Vector3 along, Vector3 away) Skin(int i, float angle)
            {
                Vector3 along = (spine[Mathf.Min(i + 1, steps)] - spine[Mathf.Max(i - 1, 0)]).normalized, side = Vector3.Cross(Vector3.up, along);
                Vector3 away = side * Mathf.Cos(angle) + Vector3.up * Mathf.Sin(angle);
                return (spine[i] + away * Radius(i) * Edge(angle), along, away);
            }
            // The edges are a little browner than the sides.
            for (int edge = 0; edge < 5; edge++)
            {
                int[] at = Enumerable.Range(12, 54).ToArray();
                b.Add(Tube(at.Select(i => Skin(i, edge * Mathf.PI * .4f).at).ToArray(), at.Select(i => .0055f * Mathf.Sin(Mathf.PI * (i - 11) / 55f) + .0005f).ToArray(), 6), Vector3.zero, Palette.BananaEdge, smoothness: .2f);
            }
            var random = new System.Random(5);
            for (int i = 0; i < 34; i++)
            {
                (Vector3 at, Vector3 along, Vector3 away) = Skin(20 + random.Next(44), (float)random.NextDouble() * Mathf.PI * 2);
                float size = .008f + .022f * Mathf.Pow((float)random.NextDouble(), 3);
                b.Add(Extrude(.004f, Ellipse(size, size * (1.3f + (float)random.NextDouble()), 10)), at, Palette.BananaBruise, Quaternion.LookRotation(along, away).eulerAngles, .2f);
            }
            (Vector3 place, Vector3 way, Vector3 up) = Skin(38, Mathf.PI * .6f);
            Quaternion turn = Quaternion.LookRotation(way, up) * Quaternion.Euler(0, -90, 0);
            b.Add(Extrude(.008f, Ellipse(.26f, .16f)), place, Palette.MetalLamp, turn.eulerAngles, .6f);
            TMPro.TMP_Text brand = b.Text("CHEEKITA", place + up * .007f, new Vector2(.23f, .07f), .5f, Palette.Paper, (turn * Quaternion.Euler(90, 0, 0)).eulerAngles);
            brand.textWrappingMode = TMPro.TextWrappingModes.NoWrap;
            return b;
        }

        public static PropBuilder TShirt()
        {
            var b = new PropBuilder("TShirt");
            b.Add(RoundedBox(1.8f, .1f, 2.1f, .045f), V(0, .05f, 0), Palette.ShirtCloth, smoothness: .05f).XRay(Other, .9f);
            b.Add(RoundedBox(1.74f, .1f, 2.04f, .045f), V(0, .14f, .01f), Palette.ShirtCloth, smoothness: .05f).XRay(Other, .9f);
            b.Add(Ring(.03f, Ellipse(.8f, .42f), Ellipse(.66f, .3f)), V(0, .19f, .78f), Palette.Paper, smoothness: .05f).XRay(Other, 2.5f);
            b.Text("I QUEUED\nAT MMP", V(0, .194f, .05f), new Vector2(1.3f, .7f), 2.6f, Palette.Paper, FaceUp);
            return b.Dye(Palette.ShirtCloth);
        }

        public static PropBuilder Sweater()
        {
            var b = new PropBuilder("Sweater");
            b.Add(RoundedBox(2.1f, .22f, 2.3f, .1f), V(0, .11f, 0), Palette.Umbrella, smoothness: .02f).XRay(Other, 1.1f);
            b.Add(RoundedBox(2, .2f, 2.2f, .09f), V(0, .29f, .02f), Palette.Umbrella, smoothness: .02f).XRay(Other, 1.1f);
            b.Add(Ring(.07f, Ellipse(.94f, .52f), Ellipse(.68f, .32f)), V(0, .4f, .8f), Palette.Umbrella, smoothness: .02f).XRay(Other, 1.8f);
            // Knitted by someone who had a pattern, and stuck to it.
            for (int row = 0; row < 2; row++)
                for (int i = 0; i < 9; i++)
                    b.Add(Extrude(.012f, P(-.09f, 0), P(0, .09f), P(.09f, 0), P(0, -.09f)), V(-.8f + i * .2f, .392f, .2f - row * .3f), row == 0 ? Palette.Paper : Palette.ConsoleCoral, smoothness: .02f);
            return b.Dye(Palette.Umbrella);
        }

        public static PropBuilder Towel()
        {
            var b = new PropBuilder("Towel");
            for (int i = 0; i < 3; i++)
                b.Add(RoundedBox(1.9f, .16f, 1.3f, .075f), V(0, .08f + i * .13f, 0), Palette.ConsoleTeal, smoothness: 0).XRay(Other, .8f);
            foreach (float z in new[] { -.42f, -.32f }) b.Add(RoundedBox(1.86f, .012f, .05f, .005f, 1), V(0, .42f, z), Palette.Paper, smoothness: 0);
            b.Text("HOTEL SOMEWHERE", V(0, .424f, .1f), new Vector2(1.2f, .2f), 1.4f, Palette.Paper, FaceUp);
            return b.Dye(Palette.ConsoleTeal);
        }

        public static PropBuilder Sneakers()
        {
            var b = new PropBuilder("Sneakers");
            foreach (int side in new[] { -1, 1 })
            {
                // Packed heel to toe, the way your mother taught you.
                Transform shoe = b.Pivot("Shoe", V(side * .5f, 0, 0));
                shoe.localRotation = Quaternion.Euler(0, side > 0 ? 180 : 0, 0);
                // From the heel to the toe: how far along, the middle's height and how thick.
                Vector3[] form = { V(-1.14f, .4f, .1f), V(-1.1f, .42f, .24f), V(-1, .46f, .34f), V(-.75f, .5f, .4f), V(-.45f, .5f, .42f), V(-.1f, .44f, .41f), V(.25f, .36f, .4f),
                    V(.6f, .29f, .39f), V(.85f, .26f, .36f), V(1.03f, .24f, .28f), V(1.13f, .22f, .17f), V(1.17f, .21f, .03f) };
                Vector3[] path = form.Select(p => V(0, p.y, p.x)).ToArray();
                float[] thick = form.Select(p => p.z).ToArray();
                Vector2[] sole = Enumerable.Range(0, 40).Select(i => i * Mathf.PI / 20).Select(a => P(Mathf.Cos(a) * (.4f + .035f * Mathf.Sin(a)), Mathf.Sin(a) * 1.22f))
                    .Select(p => P(Mathf.Sign(p.x) * Mathf.Pow(Mathf.Abs(p.x) / .435f, .75f) * .435f, p.y)).ToArray();
                b.Add(Extrude(.17f, sole), V(0, .085f, 0), Palette.Paper, smoothness: .2f, parent: shoe).XRay(Other, 2.6f);
                b.Add(Extrude(.035f, sole.Select(p => p * 1.012f).ToArray()), V(0, .11f, 0), Palette.ConsoleCoral, smoothness: .2f, parent: shoe);
                b.Add(Tube(path, thick, 30, a => Mathf.Sin(a) < -.6f ? .75f : 1, 0, 7), Vector3.zero, Palette.Denim, smoothness: .1f, parent: shoe).XRay(Other, .8f);
                b.Add(Tube(path, thick, 30, a => Mathf.Sin(a) < -.6f ? .75f : 1, 7), Vector3.zero, Palette.Paper, smoothness: .3f, parent: shoe).XRay(Other, 1.2f);
                // The opening: a padded collar around a dark inside.
                Vector3[] collar = Enumerable.Range(0, 29).Select(i => i * Mathf.PI / 14).Select(a => V(Mathf.Cos(a) * .27f, .86f - Mathf.Sin(a) * .035f, -.62f + Mathf.Sin(a) * .4f)).ToArray();
                b.Add(Tube(collar, collar.Select(_ => .065f).ToArray(), 12), Vector3.zero, Palette.Denim, smoothness: .05f, parent: shoe).XRay(Other, 1.5f);
                b.Add(Extrude(.03f, Ellipse(.54f, .8f)), V(0, .885f, -.62f), Palette.Shadow, V(5, 0, 0), 0, parent: shoe);
                b.Add(RoundedBox(.36f, .06f, .5f, .03f), V(0, .88f, -.08f), Palette.Paper, V(8, 0, 0), .05f, parent: shoe).XRay(Other, 1);
                for (int i = 0; i < 4; i++)
                {
                    float z = .02f + i * .15f, top = .86f - i * .047f;
                    foreach (int way in new[] { -1, 1 })
                    {
                        b.Add(Capsule(.028f, .42f, 10), V(0, top + .03f + way * .004f, z), Palette.Paper, V(0, way * 18, 90), .1f, parent: shoe).XRay(Other, 3);
                        b.Add(Cylinder(.035f, .03f, 12), V(way * .2f, top - .02f, z), Palette.Steel, V(0, 0, way * -28), .8f, .9f, parent: shoe).XRay(Metal, 10);
                    }
                }
            }
            return b.Dye(Palette.Denim);
        }

        public static PropBuilder TrouserBelt()
        {
            var b = new PropBuilder("TrouserBelt");
            const int steps = 110;
            Vector2 Coil(float t, float off)
            {
                float a = t * Mathf.PI * 7, r = .22f + t * .42f + off;
                return P(Mathf.Cos(a) * r, Mathf.Sin(a) * r);
            }
            Vector2[] strap = Enumerable.Range(0, steps + 1).Select(i => Coil((float)i / steps, 0)).Concat(Enumerable.Range(0, steps + 1).Select(i => Coil(1 - (float)i / steps, .045f))).ToArray();
            b.Add(Extrude(.34f, strap), V(0, .17f, 0), Palette.Wood, smoothness: .45f).XRay(Organic, 1.6f);
            b.Add(Ring(.06f, RoundedRect(.5f, .42f, .08f), RoundedRect(.36f, .28f, .04f)), V(-.72f, .21f, .02f), Palette.Steel, V(0, 0, 90), .8f, .9f).XRay(Metal, 12);
            b.Add(Cylinder(.025f, .3f, 10), V(-.75f, .21f, 0), Palette.Steel, FaceUp, .8f, .9f).XRay(Metal, 12);
            return b;
        }

        public static PropBuilder ToiletBag()
        {
            var b = new PropBuilder("ToiletBag");
            b.Add(RoundedBox(1.9f, .62f, 1.1f, .24f, 5), V(0, .31f, 0), Palette.ConsoleTeal, smoothness: .25f).XRay(Other, .5f);
            b.Add(RoundedBox(1.92f, .05f, .07f, .02f), V(0, .6f, 0), Palette.Shadow, smoothness: .4f).XRay(Metal, 2.5f);
            b.Add(RoundedBox(.07f, .03f, .2f, .015f), V(.72f, .64f, -.08f), Palette.Steel, default, .8f, .9f).XRay(Metal, 12);
            b.Hidden(Cylinder(.14f, .8f, 18), V(-.45f, .2f, .15f), V(90, 20, 0)).XRay(Organic, 1.6f);
            b.Hidden(RoundedBox(.5f, .2f, .7f, .08f), V(.3f, .2f, .05f), V(0, -14, 0)).XRay(Organic, 2);
            for (int i = 0; i < 6; i++) b.Hidden(Cylinder(.012f, .5f, 6), V(-.05f + i * .05f, .3f, -.25f), V(90, i * 31, 0)).XRay(Other, 14);
            return b.Dye(Palette.ConsoleTeal);
        }

        public static PropBuilder Deodorant()
        {
            var b = new PropBuilder("Deodorant");
            b.Add(RoundedBox(.5f, .36f, .8f, .14f, 5), V(0, .18f, -.12f), Palette.Paper, smoothness: .7f).XRay(Other, 1.6f);
            b.Hidden(RoundedBox(.38f, .24f, .6f, .1f), V(0, .18f, -.16f)).XRay(Liquid, 1.1f);
            b.Add(Capsule(.17f, .5f, 22), V(0, .18f, .36f), Palette.MetalLamp, FaceUp, .6f).XRay(Other, 2);
            b.Text("AXED\n50 ml", V(0, .365f, -.14f), new Vector2(.38f, .4f), 1, Palette.MetalLamp, FaceUp);
            return b;
        }

        public static PropBuilder HairBrush()
        {
            var b = new PropBuilder("HairBrush");
            b.Add(Extrude(.12f, Ellipse(.72f, 1.05f)), V(0, .07f, .5f), Palette.Wood, smoothness: .5f).XRay(Organic, 2);
            b.Add(Capsule(.1f, 1.1f), V(0, .1f, -.45f), Palette.Wood, FaceUp, .5f).XRay(Organic, 2);
            b.Add(Extrude(.03f, Ellipse(.58f, .9f)), V(0, .145f, .5f), Palette.ConsoleCoral, smoothness: .3f);
            for (int x = -2; x <= 2; x++)
                for (int z = -4; z <= 4; z++)
                    if (x * x / 5.5f + z * z / 18f < 1)
                        b.Add(Cylinder(.012f, .2f, 6), V(x * .1f, .25f, .5f + z * .09f), Palette.Shadow, smoothness: .3f).XRay(Other, 9);
            return b;
        }

        public static PropBuilder Razor()
        {
            var b = new PropBuilder("Razor");
            b.Add(RoundedBox(.13f, .12f, 1.05f, .05f), V(0, .08f, -.2f), Palette.ConsoleTeal, smoothness: .5f).XRay(Other, 4);
            for (int i = 0; i < 4; i++) b.Add(RoundedBox(.14f, .02f, .05f, .01f, 1), V(0, .142f, -.5f + i * .1f), Palette.Shadow, smoothness: .1f);
            b.Add(RoundedBox(.5f, .1f, .22f, .03f), V(0, .1f, .42f), Palette.Paper, smoothness: .5f).XRay(Other, 3);
            for (int i = 0; i < 5; i++) b.Add(RoundedBox(.42f, .012f, .018f, .003f, 1), V(0, .154f, .35f + i * .034f), Palette.Steel, default, .9f, .9f).XRay(Metal, 24);
            return b;
        }

        public static PropBuilder Charger()
        {
            var b = new PropBuilder("Charger");
            b.Add(RoundedBox(.5f, .3f, .56f, .08f), V(-.55f, .15f, .3f), Palette.Paper, smoothness: .6f).XRay(Other, 2);
            foreach (int side in new[] { -1, 1 })
                b.Add(Cylinder(.035f, .34f, 12), V(-.55f + side * .1f, .15f, .72f), Palette.Steel, FaceUp, .8f, .9f).XRay(Metal, 14);
            b.Hidden(RoundedBox(.24f, .18f, .26f, .02f), V(-.55f, .15f, .32f)).XRay(Metal, 6);
            const int steps = 150;
            Vector3[] cable = Enumerable.Range(0, steps + 1).Select(i => (float)i / steps).Select(t =>
            {
                float a = t * Mathf.PI * 7.2f + Mathf.PI, out_ = Mathf.SmoothStep(0, 1, Mathf.Min(t, 1 - t) * 9);
                Vector3 coil = V(.35f + Mathf.Cos(a) * (.46f + .06f * Mathf.Sin(a * 1.3f)), .05f + .05f * Mathf.PingPong(t * 6, 1.6f), -.2f + Mathf.Sin(a) * (.4f + .05f * Mathf.Cos(a * .7f)));
                return Vector3.Lerp(t < .5f ? V(-.55f, .12f, 0) : V(1.05f, .08f, .5f), coil, out_);
            }).ToArray();
            b.Add(Tube(cable, cable.Select(_ => .036f).ToArray(), 8), Vector3.zero, Palette.Paper, smoothness: .4f).XRay(Metal, 4);
            b.Add(RoundedBox(.13f, .08f, .24f, .03f), V(1.05f, .08f, .58f), Palette.Paper, smoothness: .6f).XRay(Other, 3);
            b.Add(RoundedBox(.08f, .04f, .1f, .01f, 1), V(1.05f, .08f, .74f), Palette.Steel, default, .8f, .9f).XRay(Metal, 14);
            return b;
        }

        public static PropBuilder PowerBank()
        {
            var b = new PropBuilder("PowerBank");
            b.Add(RoundedBox(.74f, .24f, 1.45f, .09f), V(0, .12f, 0), Palette.MachineTrim, smoothness: .45f).XRay(Other, 1.6f);
            foreach (int side in new[] { -1, 1 }) b.Hidden(Cylinder(.1f, 1.05f, 18), V(side * .17f, .12f, -.1f), FaceUp).XRay(Organic, 8);
            b.Hidden(RoundedBox(.58f, .03f, .24f, .01f, 1), V(0, .12f, .56f)).XRay(Metal, 9);
            Transform[] lamps = Enumerable.Range(0, 4).Select(i => b.Add(Cylinder(.025f, .012f, 12), V(-.2f + i * .09f, .242f, .55f), Palette.Shadow, glow: .01f).transform).ToArray();
            b.Text("ALMOST FULL", V(0, .245f, -.05f), new Vector2(.6f, .2f), .9f, Palette.Shadow, FaceUp);
            return Gadget(b, GadgetKind.Lights, b.Root.transform, lamps);
        }

        public static PropBuilder Sunglasses()
        {
            var b = new PropBuilder("Sunglasses");
            foreach (int side in new[] { -1, 1 })
            {
                Vector2[] lens = Ellipse(.64f, .5f).Select(p => P(p.x, p.y > .12f ? .12f + (p.y - .12f) * .5f : p.y)).ToArray();
                b.Add(Ring(.07f, lens.Select(p => p * 1.14f).ToArray(), lens), V(side * .4f, .27f, .1f), Palette.Shadow, FaceDown, .7f).XRay(Other, 4);
                b.Add(Extrude(.025f, lens), V(side * .4f, .27f, .1f), Palette.Wood, FaceDown, .95f).XRay(Other, 3);
                b.Add(RoundedBox(.95f, .1f, .05f, .02f), V(side * .28f, .32f, .2f + (side > 0 ? .06f : 0)), Palette.Shadow, V(0, side * 3, 0), .7f).XRay(Other, 3);
                b.Hidden(Cylinder(.025f, .12f, 8), V(side * .77f, .32f, .14f)).XRay(Metal, 14);
            }
            b.Add(RoundedBox(.16f, .06f, .07f, .025f), V(0, .33f, .1f), Palette.Shadow, smoothness: .7f).XRay(Other, 4);
            return b;
        }

        public static PropBuilder Wallet()
        {
            var b = new PropBuilder("Wallet");
            foreach (float y in new[] { .06f, .21f })
                b.Add(RoundedBox(1.15f, .1f, .92f, .045f), V(0, y, 0), Palette.Wood, smoothness: .35f).XRay(Organic, 1.8f);
            b.Add(RoundedBox(.1f, .24f, .92f, .045f), V(-.55f, .135f, 0), Palette.Wood, smoothness: .35f);
            for (int i = 0; i < 3; i++)
                b.Add(RoundedBox(.86f, .02f, .54f, .008f, 1), V(.17f + i * .02f, .12f + i * .025f, .1f - i * .05f), new[] { Palette.MetalLamp, Palette.PillAmber, Palette.LiquidLamp }[i], smoothness: .6f).XRay(Other, 5);
            // Seven currencies, none of them the right one.
            foreach (Vector3 coin in new[] { V(-.25f, .1f, .26f), V(-.05f, .11f, .3f), V(-.18f, .09f, .1f), V(.22f, .1f, .27f), V(.05f, .08f, .12f) })
                b.Hidden(Cylinder(coin.y, .025f, 20), V(coin.x, .15f, -coin.z)).XRay(Metal, 15);
            return b;
        }

        public static PropBuilder Notebook()
        {
            var b = new PropBuilder("Notebook");
            b.Add(RoundedBox(1.05f, .16f, 1.48f, .01f, 1), V(.02f, .1f, 0), Palette.Paper, smoothness: .05f).XRay(Organic, 1.8f);
            foreach (float y in new[] { .015f, .19f })
                b.Add(RoundedBox(1.12f, .025f, 1.54f, .01f, 1), V(0, y, 0), Palette.ConsoleYellow, smoothness: .3f).XRay(Organic, 2);
            for (int i = 0; i < 14; i++)
                b.Add(Ring(.02f, Ellipse(.26f, .24f, 14), Ellipse(.22f, .2f, 14)), V(-.54f, .11f, -.68f + i * .105f), Palette.Steel, FaceUp, .8f, .8f).XRay(Metal, 9);
            b.Text("PLANS", V(.05f, .205f, .3f), new Vector2(.8f, .3f), 2, Palette.Shadow, FaceUp);
            return b;
        }

        public static PropBuilder Pen()
        {
            var b = new PropBuilder("Pen");
            b.Add(Cylinder(.05f, .75f, 16), V(0, .06f, -.12f), Palette.MetalLamp, FaceUp, .7f).XRay(Other, 5);
            b.Add(Cylinder(.058f, .45f, 16), V(0, .06f, .45f), Palette.Shadow, FaceUp, .7f).XRay(Other, 4);
            b.Add(Lathe(14, true, P(0, 0), P(.045f, 0), P(.012f, .16f), P(0, .16f)), V(0, .06f, -.49f), Palette.Steel, FaceDown, .8f, .9f).XRay(Metal, 10);
            b.Add(RoundedBox(.025f, .02f, .36f, .008f, 1), V(0, .125f, .48f), Palette.Steel, default, .8f, .9f).XRay(Metal, 14);
            b.Hidden(Cylinder(.02f, .7f, 8), V(0, .06f, -.1f), FaceUp).XRay(Liquid, 10);
            return b;
        }

        public static PropBuilder Crisps()
        {
            var b = new PropBuilder("Crisps");
            // Blown up like a cushion: thick in the middle and flat where it is glued.
            const int steps = 24;
            Vector3[] path = Enumerable.Range(0, steps + 1).Select(i => V(0, .26f, -.85f + 1.7f * i / steps)).ToArray();
            float Cushion(float a)
            {
                float x = Mathf.Abs(Mathf.Cos(a)), y = Mathf.Abs(Mathf.Sin(a));
                return 1 / Mathf.Pow(Mathf.Pow(x / 1, 2.6f) + Mathf.Pow(y / .4f, 2.6f), 1 / 2.6f);
            }
            b.Add(Tube(path, path.Select(p => .5f + .12f * Mathf.Sqrt(Mathf.Clamp01(1 - p.z * p.z / .73f))).ToArray(), 40, Cushion), Vector3.zero, Palette.SodaRed, smoothness: .7f).XRay(Other, .3f);
            foreach (int side in new[] { -1, 1 })
            {
                b.Add(RoundedBox(1.16f, .1f, .2f, .04f), V(0, .26f, side * .9f), Palette.SodaRed, smoothness: .7f).XRay(Other, 1.5f);
                for (int i = 0; i < 4; i++) b.Add(RoundedBox(1.14f, .115f, .014f, .005f, 1), V(0, .26f, side * (.85f + i * .035f)), Palette.LuggageLining, smoothness: .6f);
            }
            b.Add(Extrude(.02f, Ellipse(.74f, .56f)), V(0, .515f, 0), Palette.Banana, smoothness: .6f);
            b.Text("MOSTLY\nAIR", V(0, .53f, 0), new Vector2(.58f, .42f), 1.7f, Palette.SodaRed, FaceUp);
            for (int i = 0; i < 13; i++)
                b.Hidden(Extrude(.02f, Ellipse(.3f, .24f, 14)), V(-.3f + i * 37 % 60 / 100f, .16f + i % 4 * .06f, -.5f + i * 29 % 60 / 100f), V(i * 17 % 40 - 20, i * 50, 0)).XRay(Organic, 7);
            return b;
        }

        public static PropBuilder Chocolate()
        {
            var b = new PropBuilder("Chocolate");
            b.Add(RoundedBox(.8f, .13f, 1.7f, .03f), V(0, .065f, 0), Palette.WallStripe, smoothness: .5f).XRay(Other, .8f);
            foreach (int side in new[] { -1, 1 }) b.Add(RoundedBox(.78f, .1f, .16f, .02f), V(0, .065f, side * .86f), Palette.Steel, default, .8f, .6f);
            for (int x = 0; x < 3; x++)
                for (int z = 0; z < 6; z++)
                    b.Hidden(RoundedBox(.2f, .08f, .22f, .02f), V(-.23f + x * .23f, .065f, -.63f + z * .252f)).XRay(Organic, 7);
            b.Text("MARABOO", V(0, .134f, 0), new Vector2(1.3f, .5f), 2.4f, Palette.Banana, V(90, 90, 0));
            return b;
        }

        public static PropBuilder Tissues()
        {
            var b = new PropBuilder("Tissues");
            b.Add(RoundedBox(.56f, .24f, 1.08f, .06f), V(0, .12f, 0), Palette.Water, smoothness: .8f).XRay(Other, .5f);
            b.Hidden(RoundedBox(.48f, .18f, 1, .02f), V(0, .12f, 0)).XRay(Organic, .9f);
            b.Add(RoundedBox(.26f, .012f, .42f, .005f, 1), V(0, .242f, 0), Palette.Paper, smoothness: .3f);
            b.Text("SNIFF", V(0, .25f, 0), new Vector2(.24f, .16f), .8f, Palette.MetalLamp, FaceUp);
            return b;
        }

        public static PropBuilder NeckPillow()
        {
            var b = new PropBuilder("NeckPillow");
            const int steps = 40;
            Vector3[] path = Enumerable.Range(0, steps + 1).Select(i => Mathf.Lerp(-62, 242, (float)i / steps) * Mathf.Deg2Rad).Select(a => V(Mathf.Cos(a) * .85f, .36f, Mathf.Sin(a) * .85f - .04f)).ToArray();
            float[] thick = Enumerable.Range(0, steps + 1).Select(i => (float)i / steps).Select(t => .36f * Mathf.Pow(Mathf.Clamp01(Mathf.Min(t, 1 - t) * 9 + .02f), .45f)).ToArray();
            b.Add(Tube(path, thick, 26), Vector3.zero, Palette.Denim, smoothness: 0).XRay(Other, .5f);
            foreach (int i in new[] { 8, 32 }) b.Add(Tube(path[i..(i + 2)], new[] { thick[i] + .008f, thick[i + 1] + .008f }, 26), Vector3.zero, Palette.Paper, smoothness: 0);
            return b.Dye(Palette.Denim);
        }

        public static PropBuilder Sandwich()
        {
            var b = new PropBuilder("Sandwich");
            Vector2[] Slice(float size) => new[] { P(-.72f, -.42f), P(.72f, -.42f), P(.66f, -.3f), P(.08f, .5f), P(-.08f, .5f), P(-.66f, -.3f) }.Select(p => p * size).ToArray();
            (float y, float thick, Color colour, float size, float density)[] layers =
            {
                (.09f, .18f, Palette.TeddyLight, 1, 1.2f), (.2f, .05f, Palette.ToyGreen, 1.05f, 1), (.25f, .06f, Palette.Icing, .98f, 3),
                (.3f, .05f, Palette.Banana, 1.03f, 3), (.41f, .18f, Palette.TeddyLight, 1, 1.2f)
            };
            foreach (var layer in layers) b.Add(Extrude(layer.thick, Slice(layer.size)), V(0, layer.y, 0), layer.colour, smoothness: .1f).XRay(Organic, layer.density);
            b.Add(RoundedBox(.5f, .012f, .34f, .005f, 1), V(0, .505f, -.12f), Palette.Paper, smoothness: .4f);
            b.Text("HAM-ISH", V(0, .514f, -.12f), new Vector2(.44f, .2f), 1, Palette.Shadow, FaceUp);
            return b;
        }
    }
}
