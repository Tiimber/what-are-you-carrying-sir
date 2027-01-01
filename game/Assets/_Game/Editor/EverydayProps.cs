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
        private static void BananaAt(PropBuilder b, Transform all, int fleshFrom = 0, int skinFrom = 0)
        {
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
                Vector3.zero, colour, smoothness: .32f, parent: all).XRay(Organic, density);

            int[] cuts = { 2, 7, 10, 13, 16, 19, 22 };
            if (skinFrom == 0)
            {
                Piece(0, 2, Palette.BananaBruise, 3);
                for (int i = 0; i + 1 < cuts.Length; i++)
                    Piece(cuts[i], cuts[i + 1], Color.Lerp(Palette.BananaNeck, Palette.Banana, (i + .5f) / (cuts.Length - 1)), 2.4f);
            }
            Piece(Mathf.Max(22, skinFrom), 66, Palette.Banana, 2);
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
                int[] at = Enumerable.Range(12, 54).Where(i => i >= skinFrom).ToArray();
                b.Add(Tube(at.Select(i => Skin(i, edge * Mathf.PI * .4f).at).ToArray(), at.Select(i => .0055f * Mathf.Sin(Mathf.PI * (i - 11) / 55f) + .0005f).ToArray(), 6), Vector3.zero, Palette.BananaEdge, smoothness: .2f, parent: all);
            }
            var random = new System.Random(5);
            for (int i = 0; i < 34; i++)
            {
                (Vector3 at, Vector3 along, Vector3 away) = Skin(20 + random.Next(44), (float)random.NextDouble() * Mathf.PI * 2);
                if ((at - spine[Mathf.Max(skinFrom, 1)]).x < 0 && skinFrom > 0) continue;
                float size = .008f + .022f * Mathf.Pow((float)random.NextDouble(), 3);
                b.Add(Extrude(.004f, Ellipse(size, size * (1.3f + (float)random.NextDouble()), 10)), at, Palette.BananaBruise, Quaternion.LookRotation(along, away).eulerAngles, .2f, parent: all);
            }
            if (skinFrom > 0)
            {
                // What is left of the inside, and three strips of peel hanging down around it.
                b.Add(Tube(spine, Enumerable.Range(0, steps + 1).Select(i => Mathf.Max(.03f, Radius(Mathf.Max(i, 18)) * (.86f - .1f * Mathf.Clamp01((24f - i) / 24)))).ToArray(), 28, null, fleshFrom, skinFrom + 3), Vector3.zero, Palette.BananaFlesh, smoothness: .15f, parent: all).XRay(Organic, 2);
                for (int strip = 0; strip < 3; strip++)
                {
                    (Vector3 root, Vector3 towards, Vector3 outwards) = Skin(skinFrom, .5f + strip * Mathf.PI * 2 / 3);
                    Vector3[] hang = Enumerable.Range(0, 15).Select(k => k / 14f).Select(t => root + outwards * (.34f * Mathf.Sin(t * 2.1f)) - towards * (.18f * Mathf.Sin(t * 4)) + towards * (.75f * t * t)).ToArray();
                    b.Add(Tube(hang, hang.Select((_, k) => .15f * Mathf.Sqrt(1.03f - k / 14f)).ToArray(), 14, a => 1 / Mathf.Sqrt(Mathf.Pow(Mathf.Cos(a), 2) + Mathf.Pow(Mathf.Sin(a) / .16f, 2))), Vector3.zero, strip == 1 ? Palette.BananaNeck : Palette.Banana, smoothness: .25f, parent: all).XRay(Organic, 1.5f);
                }
            }
            (Vector3 place, Vector3 way, Vector3 up) = Skin(38, Mathf.PI * .6f);
            Quaternion turn = Quaternion.LookRotation(way, up) * Quaternion.Euler(0, -90, 0);
            b.Glue(Extrude(.004f, Ellipse(.26f, .16f)), place + up * .02f, Palette.MetalLamp, turn.eulerAngles, .6f, parent: all);
            b.Print("<nobr>CHEEKITA</nobr>", place + up * .02f, new Vector2(.23f, .07f), .5f, Palette.Paper, (turn * Quaternion.Euler(90, 0, 0)).eulerAngles, all);
        }

        public static PropBuilder Sneakers(bool hollow = false)
        {
            var b = new PropBuilder(hollow ? "SneakersHeel" : "Sneakers");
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
                Vector3[] collar = Enumerable.Range(0, 29).Select(i => i * Mathf.PI / 14).Select(a => V(Mathf.Cos(a) * .27f, .875f - Mathf.Sin(a) * .035f, -.62f + Mathf.Sin(a) * .4f)).ToArray();
                b.Add(Tube(collar, collar.Select(_ => .065f).ToArray(), 12), Vector3.zero, Palette.Denim, smoothness: .05f, parent: shoe).XRay(Other, 1.5f);
                // Lies on the shoe like a lid, as a shoe is a solid thing here.
                b.Glue(Extrude(.03f, Ellipse(.5f, .76f, 36)), V(0, 1.1f, -.62f), Palette.Shadow, smoothness: 0, parent: shoe);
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
            b.Dye(Palette.Denim);
            if (hollow)
            {
                // The heel on the right foot turns around a screw that no shoe needs.
                Transform heel = b.Pivot("Heel", V(.5f, .05f, 1.12f));
                b.Add(RoundedBox(.84f, .24f, .62f, .1f), V(0, -.03f, -.3f), Palette.Passenger, smoothness: .2f, parent: heel).XRay(Other, 1.6f);
                b.Add(Cylinder(.04f, .05f, 12), V(0, .1f, -.02f), Palette.Steel, smoothness: .8f, metallic: .9f, parent: heel).XRay(Metal, 9);
                return Hides(b, heel, V(0, 82, 0), V(.1f, 0, .1f), V(.5f, .1f, .8f), V(0, .8f, 1.75f), .62f, 1.15f, new Bounds(V(0, .3f, .3f), V(2.8f, 1.4f, 4.1f)));
            }
            return Shoes(b, Palette.DryHill);
        }

        public static PropBuilder Deodorant()
        {
            var b = new PropBuilder("Deodorant");
            b.Add(RoundedBox(.5f, .36f, .8f, .14f, 5), V(0, .18f, -.12f), Palette.Paper, smoothness: .7f).XRay(Other, 1.6f);
            b.Hidden(RoundedBox(.38f, .24f, .6f, .1f), V(0, .18f, -.16f)).XRay(Liquid, 1.1f);
            b.Add(Capsule(.17f, .5f, 22), V(0, .18f, .36f), Palette.MetalLamp, FaceUp, .6f).XRay(Other, 2);
            b.Glue(Extrude(.004f, RoundedRect(.47f, .5f, .03f)), V(0, .5f, -.14f), Palette.MetalLamp, smoothness: .6f);
            b.Print("AXED\n50 ml", V(0, .5f, -.14f), new Vector2(.36f, .4f), 1, Palette.Paper, FaceUp);
            Transform can = Together(b);
            Renderer mark = b.Root.GetComponentsInChildren<Renderer>()[0];
            return Squirts(b, Loose(b, V(0, .2f, .66f), Capsule(.09f, .18f, 10), new[] { Palette.Cloud }, 24, 22, V(0, .3f, 1), 1.9f, .35f, .9f, -.3f, .7f), can, Effect.Stain, mark, Noise.Spray, .8f).After(3, Effect.Mist);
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
            return Trick(b, TrinketKind.Comb, loose: Loose(b, V(0, .3f, .5f), Capsule(.006f, .42f, 5), new[] { Palette.Teddy, Palette.Wood, Palette.Shadow }, 9, 5, Vector3.up, .8f, .6f, 1.6f, 1.2f, .6f));
        }

        public static PropBuilder Razor()
        {
            var b = new PropBuilder("Razor");
            b.Add(RoundedBox(.13f, .12f, 1.05f, .05f), V(0, .08f, -.2f), Palette.ConsoleTeal, smoothness: .5f).XRay(Other, 4);
            for (int i = 0; i < 4; i++) b.Add(RoundedBox(.14f, .02f, .05f, .01f, 1), V(0, .142f, -.5f + i * .1f), Palette.Shadow, smoothness: .1f);
            b.Add(RoundedBox(.5f, .1f, .22f, .03f), V(0, .1f, .42f), Palette.Paper, smoothness: .5f).XRay(Other, 3);
            for (int i = 0; i < 5; i++) b.Add(RoundedBox(.42f, .012f, .018f, .003f, 1), V(0, .154f, .35f + i * .034f), Palette.Steel, default, .9f, .9f).XRay(Metal, 24);
            return Trick(b, TrinketKind.Buzz);
        }

        public static PropBuilder PowerBank()
        {
            var b = new PropBuilder("PowerBank");
            b.Add(RoundedBox(.74f, .24f, 1.45f, .09f), V(0, .12f, 0), Palette.MachineTrim, smoothness: .45f).XRay(Other, 1.6f);
            foreach (int side in new[] { -1, 1 }) b.Hidden(Cylinder(.1f, 1.05f, 18), V(side * .17f, .12f, -.1f), FaceUp).XRay(Organic, 8);
            b.Hidden(RoundedBox(.58f, .03f, .24f, .01f, 1), V(0, .12f, .56f)).XRay(Metal, 9);
            Transform[] lamps = Enumerable.Range(0, 4).Select(i => b.Add(Cylinder(.025f, .012f, 12), V(-.2f + i * .09f, .242f, .55f), Palette.Shadow, glow: .01f).transform).ToArray();
            // Two sockets at the end, a button on the side, and a flash that promises a lot.
            foreach (float x in new[] { -.15f, .14f }) b.Add(RoundedBox(x < 0 ? .2f : .13f, x < 0 ? .08f : .05f, .03f, .015f), V(x, .12f, .716f), Palette.Shadow, smoothness: .2f);
            b.Add(RoundedBox(.02f, .06f, .2f, .01f), V(.372f, .12f, .4f), Palette.Shadow, smoothness: .4f);
            b.Glue(Extrude(.004f, P(.05f, .26f), P(-.13f, -.03f), P(-.01f, -.03f), P(-.05f, -.26f), P(.13f, .05f), P(.01f, .05f)), V(0, .3f, -.08f), Palette.Paper, smoothness: .5f);
            return Trick(b, TrinketKind.Lights, b.Root.transform, lamps);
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
            // Folded and put down with the glasses up, like the instructions say that you should not.
            Transform lying = Together(b, "Lying");
            lying.localRotation = Quaternion.Euler(90, 0, 0);
            lying.localPosition = V(0, .14f, -.27f);
            return Wears(b, Effect.Shades);
        }

        public static PropBuilder Pen()
        {
            var b = new PropBuilder("Pen");
            b.Add(Cylinder(.05f, .75f, 16), V(0, .06f, -.12f), Palette.MetalLamp, FaceUp, .7f).XRay(Other, 5);
            b.Add(Cylinder(.058f, .45f, 16), V(0, .06f, .45f), Palette.Shadow, FaceUp, .7f).XRay(Other, 4);
            b.Add(Lathe(14, true, P(0, 0), P(.045f, 0), P(.012f, .16f), P(0, .16f)), V(0, .06f, -.49f), Palette.Steel, FaceDown, .8f, .9f).XRay(Metal, 10);
            b.Add(RoundedBox(.025f, .02f, .36f, .008f, 1), V(0, .125f, .48f), Palette.Steel, default, .8f, .9f).XRay(Metal, 14);
            b.Hidden(Cylinder(.02f, .7f, 8), V(0, .06f, -.1f), FaceUp).XRay(Liquid, 10);
            Transform button = b.Pivot("Button", Vector3.zero);
            b.Add(Cylinder(.03f, .1f, 12), V(0, .06f, .71f), Palette.Steel, FaceUp, .8f, .9f, parent: button).XRay(Metal, 8);
            return Trick(b, TrinketKind.Click, button, pushed: V(0, 0, -.06f))
                .Hiding("BankPhone", Surprise.Way.Pop, V(0, .1f, 0), V(.5f, .35f, .1f), place =>
                {
                    // The old kind, on a hook, and red.
                    b.Add(RoundedBox(.36f, .12f, .3f, .05f), Vector3.zero, Palette.SodaRed, smoothness: .6f, parent: place);
                    b.Add(Cylinder(.09f, .05f, 20), V(0, .07f, -.02f), Palette.Paper, smoothness: .5f, parent: place);
                    b.Add(RoundedBox(.46f, .07f, .09f, .03f), V(0, .13f, .1f), Palette.SodaRed, smoothness: .6f, parent: place);
                    foreach (int side in new[] { -1, 1 }) b.Add(Cylinder(.06f, .08f, 16), V(side * .2f, .1f, .1f), Palette.SodaRed, smoothness: .6f, parent: place);
                    return null;
                }, Noise.Ring);
        }

        public static PropBuilder Tissues()
        {
            var b = new PropBuilder("Tissues");
            b.Add(RoundedBox(.56f, .24f, 1.08f, .06f), V(0, .12f, 0), Palette.Water, smoothness: .8f).XRay(Other, .5f);
            b.Hidden(RoundedBox(.48f, .18f, 1, .02f), V(0, .12f, 0)).XRay(Organic, .9f);
            // Opened along the middle, with the next one on its way out.
            b.Glue(Extrude(.003f, Ellipse(.17f, .74f)), V(0, .3f, 0), Palette.RoyalBlue, smoothness: .1f);
            b.Add(Cloth(new[] { V(.3f, -.03f, .03f), V(.16f, -.11f, .09f), V(-.14f, -.1f, .12f), V(-.3f, -.03f, .03f) }, .012f, (x, z) => .17f * Mathf.Exp(-x * x / .0028f) * Mathf.Clamp01(1.15f - z * z * 9) * (.8f + .2f * Mathf.Sin(z * 21)), grid: .018f), V(0, .25f, 0), Palette.Paper, smoothness: .02f);
            foreach (int side in new[] { -1, 1 }) b.Add(RoundedBox(.566f, .246f, .07f, .06f), V(0, .12f, side * .44f), Palette.Paper, smoothness: .8f);
            return Trick(b, TrinketKind.Squeeze, loose: Loose(b, V(0, .3f, 0), Cloth(new[] { V(.3f, -.28f, .28f), V(-.3f, -.3f, .27f) }, .012f, (x, z) => .05f * Mathf.Sin(x * 9 + z * 4) * Mathf.Sin(z * 8), grid: .06f), new[] { Palette.Paper }, 5, 1, V(.2f, 1, 0), 1.5f, .3f, 3, .55f, .1f));
        }

        public static PropBuilder NeckPillow()
        {
            var b = new PropBuilder("NeckPillow");
            const int steps = 40;
            Vector3[] path = Enumerable.Range(0, steps + 1).Select(i => Mathf.Lerp(-62, 242, (float)i / steps) * Mathf.Deg2Rad).Select(a => V(Mathf.Cos(a) * .85f, .36f, Mathf.Sin(a) * .85f - .04f)).ToArray();
            float[] thick = Enumerable.Range(0, steps + 1).Select(i => (float)i / steps).Select(t => .36f * Mathf.Pow(Mathf.Clamp01(Mathf.Min(t, 1 - t) * 9 + .02f), .45f)).ToArray();
            b.Add(Tube(path, thick, 26), Vector3.zero, Palette.Denim, smoothness: 0).XRay(Other, .5f);
            foreach (int i in new[] { 8, 32 }) b.Add(Tube(path[i..(i + 2)], new[] { thick[i] + .008f, thick[i + 1] + .008f }, 26), Vector3.zero, Palette.Paper, smoothness: 0);
            b.Dye(Palette.Denim);
            return Wears(b, Effect.Cosy);
        }

    }
}
