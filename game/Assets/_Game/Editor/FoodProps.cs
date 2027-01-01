using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Wayc.Game;
using static Wayc.Game.Shapes;
using static Wayc.Game.XRayMaterial;

namespace Wayc.EditorTools
{
    /// <summary>Things that are eaten, drunk, squirted, worn or pulled out for ever.</summary>
    internal static partial class ItemProps
    {
        /// <summary>The same thing over and over, with less and less of it. Each step is built around the transform it gets.</summary>
        private static PropBuilder Steps(PropBuilder b, Noise noise, bool food, Bits bits, params Action<Transform>[] steps)
        {
            var stages = new List<GameObject>();
            foreach (Action<Transform> step in steps)
            {
                Transform place = b.Pivot($"Stage {stages.Count}", Vector3.zero);
                step(place);
                stages.Add(place.gameObject);
            }
            SerializedObject data = New<Stages>(b);
            Fill(data.FindProperty("stages"), stages.ToArray());
            data.FindProperty("noise").intValue = (int)noise;
            data.FindProperty("bits").objectReferenceValue = bits;
            data.FindProperty("food").boolValue = food;
            foreach (GameObject later in stages.Skip(1)) later.SetActive(false);
            return Done(b, data);
        }

        private static PropBuilder Squirts(PropBuilder b, Bits bits, Transform body, Effect lands, Renderer colour, Noise noise, float after)
        {
            SerializedObject data = New<Squirter>(b);
            data.FindProperty("bits").objectReferenceValue = bits;
            data.FindProperty("body").objectReferenceValue = body;
            data.FindProperty("noise").intValue = (int)noise;
            data.FindProperty("lands").intValue = (int)lands;
            data.FindProperty("after").floatValue = after;
            data.FindProperty("colour").objectReferenceValue = colour;
            return Done(b, data);
        }

        private static PropBuilder Wears(PropBuilder b, Effect look)
        {
            SerializedObject data = New<Wearable>(b);
            data.FindProperty("look").intValue = (int)look;
            data.FindProperty("thing").objectReferenceValue = Together(b).gameObject;
            return Done(b, data);
        }

        public static PropBuilder Banana()
        {
            var b = new PropBuilder("Banana");
            return Steps(b, Noise.Crunch, true, null, all => BananaAt(b, all), all => BananaAt(b, all, 10, 36), all => BananaAt(b, all, 22, 36), all => BananaAt(b, all, 33, 36));
        }

        public static PropBuilder Sandwich()
        {
            var b = new PropBuilder("Sandwich");
            Vector2[] triangle = { P(-.72f, -.42f), P(-.66f, -.47f), P(.66f, -.47f), P(.72f, -.42f), P(.7f, -.33f), P(.1f, .48f), P(0, .53f), P(-.1f, .48f), P(-.7f, -.33f) };
            Vector2[] Wavy(float size, float waves, float phase)
            {
                Vector2[] fine = Bitten(triangle, P(9, 9), 0);
                return fine.Select((p, i) => p * (size + .035f * Mathf.Sin(i * waves + phase))).ToArray();
            }
            void Slice(Transform all, params (Vector2 at, float radius)[] bites)
            {
                // The soft part comes out a little further than the crust where somebody has bitten.
                Vector2[] Eaten(Vector2[] outline, float less = 0) => bites.Aggregate(outline, (left, bite) => Bitten(left, bite.at, bite.radius - less * 1.8f));
                foreach (float y in new[] { .09f, .44f })
                {
                    b.Add(Extrude(.17f, Eaten(triangle)), V(0, y, 0), Palette.Crust, smoothness: .1f, parent: all).XRay(Organic, 1.2f);
                    b.Add(Extrude(.176f, Eaten(triangle.Select(p => p * .9f).ToArray(), .012f)), V(0, y, 0), Palette.BananaFlesh, smoothness: .02f, parent: all);
                }
                b.Add(Extrude(.03f, Eaten(Wavy(1.03f, .9f, 0))), V(0, .195f, 0), Palette.Lettuce, V(1.5f, 0, 1), .2f, parent: all).XRay(Organic, 1);
                b.Add(Extrude(.04f, Eaten(Wavy(.97f, .35f, 1))), V(0, .235f, 0), Palette.Ham, smoothness: .35f, parent: all).XRay(Organic, 3);
                b.Add(Extrude(.03f, Eaten(Wavy(.95f, .3f, 3))), V(0, .272f, 0), Palette.Ham, V(0, 0, 1), .35f, parent: all).XRay(Organic, 3);
                b.Add(Extrude(.035f, Eaten(triangle.Select(p => p * 1.03f).ToArray())), V(0, .31f, 0), Palette.Cheese, smoothness: .3f, parent: all).XRay(Organic, 3);
                b.Add(Extrude(.02f, Eaten(Wavy(1.01f, 1.1f, 2))), V(0, .342f, 0), Palette.Lettuce, smoothness: .2f, parent: all);
                if (bites.Length > 1) return;
                // Held together the way they do it at hotels.
                b.Add(Cylinder(.011f, .5f, 8), V(0, .56f, -.16f), Palette.Timber, smoothness: .2f, parent: all);
                b.Add(Capsule(.062f, .15f, 18), V(0, .64f, -.16f), Palette.Turtle, smoothness: .7f, parent: all).XRay(Organic, 3);
                b.Add(Capsule(.026f, .052f, 10), V(0, .708f, -.16f), Palette.SodaRed, smoothness: .6f, parent: all);
            }
            return Steps(b, Noise.Crunch, true, Crumbs(b, V(0, .5f, .2f), Palette.Crust, Palette.BananaFlesh, Palette.Lettuce), all => Slice(all), all => Slice(all, (P(0, .55f), .32f)),
                all => Slice(all, (P(0, .55f), .32f), (P(-.3f, .2f), .34f), (P(.25f, .2f), .3f)), all => Slice(all, (P(0, .55f), .4f), (P(-.35f, .1f), .42f), (P(.3f, .12f), .4f), (P(.75f, -.3f), .34f)));
        }

        public static PropBuilder Chocolate()
        {
            var b = new PropBuilder("Chocolate");
            void Bar(Transform all, int opened, int eaten)
            {
                // Six rows, from the far end. Whatever is opened is out of its paper.
                const float row = .252f, end = .757f;
                float paper = opened == 0 ? .86f : end - opened * row + .03f, length = paper + .86f;
                b.Add(RoundedBox(.8f, .13f, length, .03f), V(0, .065f, -.86f + length / 2), Palette.SodaRed, smoothness: .5f, parent: all).XRay(Other, .8f);
                b.Add(RoundedBox(.812f, .142f, .07f, .03f), V(0, .065f, -.66f), Palette.Banana, smoothness: .5f, parent: all);
                foreach (float z in opened == 0 ? new[] { -.86f, .86f } : new[] { -.86f }) b.Add(RoundedBox(.78f, .1f, .16f, .02f), V(0, .065f, z), Palette.Steel, default, .8f, .6f, parent: all);
                if (opened > 0) for (int i = 0; i < 7; i++) b.Add(Extrude(.008f, P(-.07f, -.08f), P(.07f, -.08f), P(.02f, .09f)), V(-.34f + i * .113f, .135f, paper + .02f), Palette.Steel, V(-16 - i * 13 % 30, i * 31 % 20 - 10, 0), .8f, .6f, parent: all);
                for (int z = 0; z < 6 - eaten; z++)
                {
                    bool seen = z >= 6 - opened;
                    float at = -end + row / 2 + z * row;
                    if (seen) b.Add(RoundedBox(.72f, .07f, row, .01f, 1), V(0, .05f, at), Palette.ChocolateBar, smoothness: .45f, parent: all);
                    for (int x = 0; x < 3; x++)
                    {
                        Vector3 place = V(-.23f + x * .23f, .08f, at);
                        if (!seen) { b.Hidden(RoundedBox(.2f, .08f, .22f, .02f), place - V(0, .015f, 0), parent: all).XRay(Organic, 7); continue; }
                        b.Add(Lathe(4, false, P(0, 0), P(.15f, 0), P(.115f, .05f), P(0, .05f)), place, Palette.ChocolateBar, V(0, 45, 0), .5f, parent: all).XRay(Organic, 8);
                    }
                }
                b.Print("MARABOO", V(0, .134f, (paper - .62f) / 2), new Vector2(Mathf.Min(1.1f, paper + .5f), .5f), 2.4f, Palette.Banana, V(90, 90, 0), all);
            }
            return Steps(b, Noise.Crunch, true, Crumbs(b, V(0, .2f, .6f), Palette.ChocolateBar), all => Bar(all, 0, 0), all => Bar(all, 2, 0), all => Bar(all, 2, 1), all => Bar(all, 3, 2), all => Bar(all, 4, 4));
        }

        public static PropBuilder Crisps()
        {
            var b = new PropBuilder("Crisps");
            // Blown up like a cushion: thick in the middle and flat where it is glued. Opened, and then emptied.
            void Pack(Transform all, float air, bool opened)
            {
                const int steps = 28;
                float end = opened ? .8f : .85f;
                Vector3[] path = Enumerable.Range(0, steps + 1).Select(i => V(0, .26f, Mathf.Lerp(-.85f, end, (float)i / steps))).ToArray();
                float Cushion(float a)
                {
                    float x = Mathf.Abs(Mathf.Cos(a)), y = Mathf.Abs(Mathf.Sin(a));
                    return 1 / Mathf.Pow(Mathf.Pow(x, 2.6f) + Mathf.Pow(y / (.4f * air), 2.6f), 1 / 2.6f) * (1 + .012f * Mathf.Sin(a * 9));
                }
                b.Add(Tube(path, path.Select((p, i) => .5f + .12f * Mathf.Sqrt(Mathf.Clamp01(1 - p.z * p.z / .73f)) + .006f * Mathf.Sin(i * 2.1f)).ToArray(), 46, Cushion), Vector3.zero, Palette.SodaRed, smoothness: .7f, parent: all).XRay(Other, .3f);
                foreach (int side in opened ? new[] { -1 } : new[] { -1, 1 })
                {
                    b.Add(RoundedBox(1.16f, .1f, .2f, .04f), V(0, .26f, side * .9f), Palette.SodaRed, smoothness: .7f, parent: all).XRay(Other, 1.5f);
                    for (int i = 0; i < 4; i++) b.Add(RoundedBox(1.14f, .115f, .014f, .005f, 1), V(0, .26f, side * (.85f + i * .035f)), Palette.LuggageLining, smoothness: .6f, parent: all);
                }
                float top = .26f + .248f * air;
                b.Glue(Extrude(.004f, Ellipse(.8f, .62f, 40)), V(0, top + .2f, 0), Palette.Banana, smoothness: .6f, parent: all);
                b.Print("MOSTLY\nAIR", V(0, top + .2f, 0), new Vector2(.58f, .42f), 1.7f, Palette.SodaRed, FaceUp, all);
                int count = air < .8f ? 3 : 13;
                for (int i = 0; i < count; i++)
                    b.Hidden(Extrude(.02f, Ellipse(.3f, .24f, 14)), V(-.3f + i * 37 % 60 / 100f, .16f + i % 4 * .06f * air, -.5f + i * 29 % 60 / 100f), V(i * 17 % 40 - 20, i * 50, 0), all).XRay(Organic, 7);
                if (!opened) return;
                b.Add(Extrude(.012f, Ellipse(.96f, .36f * air)), V(0, .26f, end + .004f), Palette.Shadow, FaceUp, smoothness: .1f, parent: all);
                for (int i = 0; i < (air < .8f ? 1 : 4); i++)
                    b.Add(Cloth(new[] { V(.14f, -.07f, .07f), V(.06f, -.16f, .16f), V(-.08f, -.16f, .16f), V(-.15f, -.06f, .06f) }, .018f, (x, z) => x * x * 2.2f - z * z, grid: .03f), V(-.27f + i * .18f, .24f + i % 2 * .07f, end + .05f), Palette.Cheese, V(40 + i * 37, i * 60, 20), .2f, parent: all);
            }
            return Steps(b, Noise.Crunch, true, Crumbs(b, V(0, .3f, .9f), Palette.Cheese, Palette.Crust), all => Pack(all, 1, false), all => Pack(all, .86f, true), all => Pack(all, .5f, true))
                .Hiding("Coin", Surprise.Way.Pop, V(0, .3f, .9f), V(.5f, .6f, 1), place =>
                {
                    b.Add(Cylinder(.16f, .03f, 28), Vector3.zero, Palette.PillAmber, smoothness: .8f, metallic: .8f, parent: place);
                    b.Add(Ring(.044f, Ellipse(.332f, .332f), Ellipse(.27f, .27f)), Vector3.zero, Palette.ConsoleYellow, smoothness: .8f, metallic: .8f, parent: place);
                    b.Print("1", V(0, .02f, 0), P(.2f, .2f), 1.6f, Palette.Wood, FaceUp, place);
                    return null;
                }, Noise.Jingle);
        }

        /// <summary>So dense that the machine gets nervous. That is all there is to it.</summary>
        public static PropBuilder Cheese()
        {
            var b = new PropBuilder("Cheese");
            Vector2[] wedge = Enumerable.Range(0, 15).Select(i => Mathf.Lerp(-24, 24, i / 14f) * Mathf.Deg2Rad).Select(a => P(Mathf.Cos(a) * 1.55f - .8f, Mathf.Sin(a) * 1.55f)).Append(P(-.8f, 0)).ToArray();
            void Piece(Transform all, params (Vector2 at, float radius)[] bites)
            {
                Vector2[] Eaten(Vector2[] outline) => bites.Aggregate(outline, (left, bite) => Bitten(left, bite.at, bite.radius));
                b.Add(Extrude(.62f, Eaten(wedge.Take(15).Select(p => p * .965f).Append(P(-.8f, 0)).ToArray())), V(0, .33f, 0), Palette.Cheese, smoothness: .35f, parent: all).XRay(Organic, 8.5f);
                // The rind is on the outside, where it belongs.
                b.Add(Extrude(.66f, wedge.Take(15).Concat(wedge.Take(15).Reverse().Select(p => p * .95f)).ToArray()), V(0, .33f, 0), Palette.CheeseRind, smoothness: .5f, parent: all).XRay(Organic, 10);
                var random = new System.Random(3);
                for (int i = 0; i < 15; i++)
                {
                    float along = (float)random.NextDouble(), size = .04f + .05f * (float)random.NextDouble();
                    if (i < 6)
                    {
                        Vector2 at = P(-.3f + along * .9f, (i % 3 - 1) * .2f * (along + .2f));
                        if (bites.All(bite => (bite.at - at).magnitude > bite.radius + size)) b.Add(Extrude(.008f, Ellipse(size * 2, size * 1.7f)), V(at.x, .641f, at.y), Palette.CheeseRind, smoothness: .2f, parent: all);
                        continue;
                    }
                    // Holes in the sides that were cut.
                    int side = i % 2 == 0 ? 1 : -1;
                    float turn = side * 24 * Mathf.Deg2Rad, out_ = .35f + along;
                    Vector2 on = P(Mathf.Cos(turn) * out_ - .8f, Mathf.Sin(turn) * out_);
                    if (bites.All(bite => (bite.at - on).magnitude > bite.radius + size))
                        b.Add(Extrude(.01f, Ellipse(size * 2, size * 1.8f)), V(on.x, .14f + .4f * (float)random.NextDouble(), on.y), Palette.CheeseRind, Quaternion.FromToRotation(Vector3.up, V(-Mathf.Sin(turn) * side, 0, Mathf.Cos(turn) * side)).eulerAngles, .2f, parent: all);
                }
            }
            return Steps(b, Noise.Crunch, true, Crumbs(b, V(-.6f, .6f, 0), Palette.Cheese), all => Piece(all), all => Piece(all, (P(-.85f, 0), .42f)), all => Piece(all, (P(-.85f, 0), .5f), (P(-.3f, .22f), .3f), (P(-.25f, -.2f), .32f)));
        }

        /// <summary>The oldest trick there is. It has never worked.</summary>
        public static PropBuilder Cake()
        {
            var b = new PropBuilder("Cake");
            const float knifeTurn = 28, missing = 50;
            void Tin(Transform all, bool cut)
            {
                b.Add(Cylinder(1.02f, .06f, 36), V(0, .03f, 0), Palette.Paper, smoothness: .5f, parent: all).XRay(Organic, .8f);
                // A slice is gone around the direction that the knife points in.
                Vector2[] Round(float radius)
                {
                    if (!cut) return Ellipse(radius * 2, radius * 2, 48);
                    float from = 90 - knifeTurn + missing / 2;
                    return Enumerable.Range(0, 45).Select(i => (from + (360 - missing) * i / 44f) * Mathf.Deg2Rad).Select(a => P(Mathf.Cos(a), Mathf.Sin(a)) * radius).Append(Vector2.zero).ToArray();
                }
                (float y, float thick, float radius, Color colour)[] layers =
                {
                    (.155f, .19f, .84f, Palette.Crust), (.27f, .04f, .845f, Palette.Cloud), (.3025f, .025f, .845f, Palette.SodaRed), (.4025f, .175f, .84f, Palette.Crust), (.545f, .11f, .88f, Palette.Icing)
                };
                foreach (var layer in layers) b.Add(Extrude(layer.thick, Round(layer.radius)), V(0, layer.y, 0), layer.colour, smoothness: .25f, parent: all).XRay(Organic, 1.1f);
                // The icing on the side hides the layers, until somebody cuts it.
                float side = cut ? 360 - missing : 360, start = cut ? 90 - knifeTurn + missing / 2 : 0;
                Vector2[] outer = Enumerable.Range(0, 49).Select(i => (start + side * i / 48f) * Mathf.Deg2Rad).Select(a => P(Mathf.Cos(a), Mathf.Sin(a))).ToArray();
                if (cut) b.Add(Extrude(.5f, outer.Select(p => p * .885f).Concat(outer.Reverse().Select(p => p * .85f)).ToArray()), V(0, .31f, 0), Palette.Icing, smoothness: .4f, parent: all);
                else b.Add(Cylinder(.885f, .5f, 48), V(0, .31f, 0), Palette.Icing, smoothness: .4f, parent: all);
                for (int i = 0; i < 10; i++)
                {
                    if (cut && Mathf.Abs(Mathf.DeltaAngle(i * 36, knifeTurn)) < missing / 2 + 6) continue;
                    Vector3 at = Quaternion.Euler(0, i * 36, 0) * V(0, .62f, .72f);
                    b.Add(Lathe(14, true, P(0, 0), P(.12f, .01f), P(.11f, .07f), P(.05f, .13f), P(0, .17f)), at - V(0, .03f, 0), Palette.Paper, smoothness: .3f, parent: all);
                    if (i % 2 == 0) b.Add(Capsule(.08f, .16f, 12), at + V(0, .13f, 0), Palette.SodaRed, smoothness: .8f, parent: all);
                }
                // Candles, for a birthday that nobody can name when asked.
                for (int i = 0; i < 5; i++)
                {
                    float heading = knifeTurn + 36 + i * 72;
                    Vector3 at = Quaternion.Euler(0, heading, 0) * V(0, .6f, .36f);
                    b.Add(Cylinder(.032f, .3f, 12), at + V(0, .14f, 0), i % 2 == 0 ? Palette.Water : Palette.Paper, smoothness: .5f, parent: all).XRay(Organic, 2);
                    for (int ring = 0; ring < 3; ring++) b.Add(Cylinder(.035f, .025f, 12), at + V(0, .07f + ring * .08f, 0), i % 2 == 0 ? Palette.Paper : Palette.SodaRed, smoothness: .5f, parent: all);
                    b.Add(Cylinder(.006f, .05f, 6), at + V(0, .31f, 0), Palette.Shadow, parent: all);
                    b.Add(Lathe(14, true, P(0, 0), P(.07f, .01f), P(.06f, .04f), P(0, .05f)), at, Palette.Paper, smoothness: .3f, parent: all);
                }
                Color steel = Palette.Steel;
                // Where the slice was, something sticks out that nobody has baked.
                b.Add(Extrude(.045f, P(-.085f, -.5f), P(.085f, -.5f), P(.085f, .3f), P(0, .52f), P(-.085f, .3f)), V(0, .36f, 0) + Quaternion.Euler(0, knifeTurn, 0) * V(0, 0, .2f), steel, V(0, knifeTurn, 0), .85f, .9f, parent: all).XRay(Metal, 12);
                b.Add(RoundedBox(.13f, .13f, .46f, .05f), V(0, .36f, 0) + Quaternion.Euler(0, knifeTurn, 0) * V(0, 0, -.5f), Palette.Shadow, V(0, knifeTurn, 0), .3f, parent: all).XRay(Metal, 4);
            }
            return Steps(b, Noise.Squirt, true, Crumbs(b, V(.35f, .6f, .65f), Palette.Icing, Palette.Crust), all => Tin(all, false), all => Tin(all, true));
        }

        public static PropBuilder SodaCan()
        {
            var b = new PropBuilder("SodaCan");
            Vector2[] outline = { P(0, -.57f), P(.16f, -.57f), P(.2f, -.61f), P(.235f, -.61f), P(.25f, -.57f), P(.33f, -.49f), P(.33f, .46f), P(.262f, .575f), P(.27f, .6f), P(.25f, .61f), P(.235f, .575f), P(0, .575f) };
            Vector3 middle = V(0, .33f, 0), lying = V(90, 0, 0);
            b.Add(Lathe(36, false, outline), middle, Palette.Steel, lying, .75f, .8f).XRay(Metal, 2);
            b.Hidden(Lathe(32, false, outline.Select(p => p * .955f).ToArray()), middle, lying).XRay(Metal, -2);
            b.Hidden(Lathe(32, false, outline.Select(p => P(p.x, Mathf.Min(p.y, .42f)) * .95f).ToArray()), middle, lying).XRay(Liquid, 1.5f);
            b.Add(Lathe(36, false, P(.32f, -.47f), P(.334f, -.47f), P(.334f, .44f), P(.32f, .44f)), middle, Palette.SodaRed, lying, .7f);
            // A wave around it, because there always is one.
            Vector3[] wave = Enumerable.Range(0, 73).Select(i => i * Mathf.PI / 36).Select(a => middle + V(Mathf.Cos(a) * .33f, Mathf.Sin(a) * .33f, .16f * Mathf.Sin(a * 2 + .6f) - .05f)).ToArray();
            b.Add(Tube(wave, wave.Select(_ => .05f).ToArray(), 10, a => Mathf.Abs(Mathf.Cos(a)) < .5f ? .25f : .5f), Vector3.zero, Palette.Paper, smoothness: .6f);
            b.Print("COKA-ISH", V(0, .8f, -.34f), P(.46f, .18f), 1.1f, Palette.Paper, V(90, 0, 0));
            b.Add(Ring(.02f, RoundedRect(.13f, .2f, .06f), RoundedRect(.07f, .1f, .03f)), V(0, .33f, .6f), Palette.Steel, lying, .75f, .8f).XRay(Metal, 8);
            b.Add(Extrude(.008f, Ellipse(.13f, .17f)), V(0, .46f, .58f), Palette.MachineTrim, lying, .6f, .6f);
            Transform can = Together(b);
            SerializedObject data = New<Soda>(b);
            data.FindProperty("can").objectReferenceValue = can;
            data.FindProperty("bubbles").objectReferenceValue = Loose(b, V(0, .46f, .66f), Capsule(.022f, .044f, 8), new[] { Palette.Cloud, Palette.Water }, 14, 10, V(0, .2f, 1), .9f, .6f, .6f, -1);
            data.FindProperty("fountain").objectReferenceValue = Loose(b, V(0, .42f, .62f), Capsule(.06f, .13f, 10), new[] { Palette.Cloud, Palette.Crust, Palette.Cloud, Palette.Coffee }, 70, 110, V(0, .35f, 1), 5.5f, .22f, .9f, 7, 1.5f);
            return Done(b, data).Hiding("Foam", Surprise.Way.Pop, V(0, .4f, .6f), V(0, .6f, .8f), place => { b.Add(Capsule(.12f, .25f, 12), Vector3.zero, Palette.Cloud, smoothness: .5f, parent: place); return null; }, Noise.Fizz, true);
        }

        public static PropBuilder WaterBottle()
        {
            var b = new PropBuilder("WaterBottle");
            // Grooves to hold it by, a shoulder and a neck.
            var outline = new List<Vector2> { P(0, -.98f), P(.16f, -.98f), P(.22f, -1.05f), P(.28f, -1.05f), P(.33f, -.97f) };
            for (int i = 0; i < 4; i++) { outline.Add(P(.33f, -.9f + i * .09f)); outline.Add(P(.305f, -.86f + i * .09f)); }
            outline.AddRange(new[] { P(.33f, -.5f), P(.33f, .3f), P(.3f, .46f), P(.2f, .66f), P(.125f, .78f), P(.12f, .92f), P(0, .92f) });
            Vector3 middle = V(0, .34f, 0);
            b.Add(Lathe(32, true, outline.ToArray()), middle, Palette.Water, FaceUp, .92f).XRay(Other, .6f);
            b.Hidden(Lathe(28, false, outline.Select(p => P(p.x * .94f, Mathf.Clamp(p.y, -1.02f, .5f))).ToArray()), middle, FaceUp).XRay(Liquid, 2);
            b.Add(Cylinder(.15f, .2f, 20), V(0, .34f, .98f), Palette.MetalLamp, FaceUp, .5f).XRay(Other, 4);
            for (int i = 0; i < 20; i++) b.Add(RoundedBox(.016f, .016f, .17f, .004f, 1), V(Mathf.Cos(i * Mathf.PI / 10) * .15f, .34f + Mathf.Sin(i * Mathf.PI / 10) * .15f, .98f), Palette.RoyalBlue, smoothness: .4f);
            b.Add(Ring(.03f, Ellipse(.3f, .3f), Ellipse(.22f, .22f)), V(0, .34f, .85f), Palette.MetalLamp, FaceUp, .5f);
            b.Add(Lathe(32, false, P(.325f, -.42f), P(.34f, -.42f), P(.34f, .2f), P(.325f, .2f)), middle, Palette.Paper, FaceUp, .4f);
            b.Add(Lathe(32, false, P(.325f, .1f), P(.342f, .1f), P(.342f, .16f), P(.325f, .16f)), middle, Palette.MetalLamp, FaceUp, .4f);
            b.Print("STILL WATER\n0.5 l", V(0, .8f, -.14f), new Vector2(.4f, .4f), 1, Palette.MetalLamp, FaceUp);
            return Drinkable(b, Together(b), 4, crumples: .35f);
        }

        public static PropBuilder Umbrella()
        {
            var b = new PropBuilder("Umbrella");
            const float y = .2f, length = 1.7f;
            b.Add(Cylinder(.035f, 2.7f, 12), V(-.1f, y, 0), Palette.Steel, V(0, 0, 90), .8f, .8f).XRay(Metal, 10);
            for (int i = 0; i < 6; i++)
                b.Hidden(Cylinder(.012f, 1.7f, 6), V(-.35f, y, 0) + Quaternion.Euler(i * 60, 0, 0) * V(0, .07f, 0), V(0, 0, 90)).XRay(Metal, 18);
            b.Add(Extrude(.12f, Arch(.42f, .24f, .11f)), V(1.24f, y, -.155f), Palette.Wood, V(0, 90, 0), .5f).XRay(Organic, 4);
            b.Add(Lathe(14, false, P(0, 0), P(.045f, .02f), P(.012f, .2f), P(0, .2f)), V(-1.22f, y, 0), Palette.Steel, V(0, 0, 90), .8f, .8f);
            Mesh flat = b.Keep(Shell(14, 64, .012f, (r, a, thick) => V(r, thick, a * 2 * Mathf.PI))), shut = UnityEngine.Object.Instantiate(flat);
            shut.vertices = flat.vertices.Select(p => Umbrella_Place(p, 5, length)).ToArray();
            shut.RecalculateNormals();
            shut.RecalculateBounds();
            GameObject canopy = b.Add(shut, V(-1.2f, y, 0), Palette.Umbrella, smoothness: .2f).XRay(Other, 1.2f);
            GameObject strap = b.Add(Lathe(20, false, P(.1f, 0), P(.2f, 0), P(.2f, .09f), P(.1f, .09f)), V(.1f, y, 0), Palette.ConsoleCoral, V(0, 0, -90), .2f);
            SerializedObject data = New<Umbrella>(b);
            data.FindProperty("canopy").objectReferenceValue = canopy.GetComponent<MeshFilter>();
            data.FindProperty("flat").objectReferenceValue = flat;
            data.FindProperty("strap").objectReferenceValue = strap;
            data.FindProperty("length").floatValue = length;
            data.FindProperty("opened").boundsValue = new Bounds(V(0, .2f, 0), V(3, 3.6f, 3.6f));
            return Done(b, data);
        }

        private static Vector3 Umbrella_Place(Vector3 p, float degrees, float length) => Game.Umbrella.Place(p, degrees, length);

        public static PropBuilder TrouserBelt()
        {
            var b = new PropBuilder("TrouserBelt");
            const float length = 7, wide = .34f;
            var start = V(0, wide / 2, 0);
            var spine = new Vector3[91];
            var heading = new float[91];
            Strap.Lay(spine, heading, length, start, 0, 0);
            Mesh flat = b.Keep(Strip(length, .045f, wide, 180)), rolled = UnityEngine.Object.Instantiate(flat);
            rolled.vertices = flat.vertices.Select(p => Strap.Place(p, spine, heading, length)).ToArray();
            rolled.RecalculateNormals();
            rolled.RecalculateBounds();
            GameObject leather = b.Add(rolled, Vector3.zero, Palette.Wood, smoothness: .45f).XRay(Organic, 1.6f);
            Transform buckle = b.Pivot("Buckle", Strap.Place(V(length, 0, 0), spine, heading, length));
            buckle.localRotation = Quaternion.Euler(0, -heading[90] * Mathf.Rad2Deg, 0);
            b.Add(Ring(.06f, RoundedRect(.5f, .42f, .08f), RoundedRect(.36f, .28f, .04f)), V(.16f, 0, .02f), Palette.Steel, V(-90, 90, 0), .8f, .9f, parent: buckle).XRay(Metal, 12);
            b.Add(Cylinder(.022f, .3f, 10), V(.18f, 0, .06f), Palette.Steel, V(0, 0, 90), .8f, .9f, parent: buckle).XRay(Metal, 12);
            b.Add(RoundedBox(.1f, .36f, .08f, .02f), V(-.2f, 0, 0), Palette.Wood, smoothness: .4f, parent: buckle).XRay(Organic, 2);
            SerializedObject data = New<Strap>(b);
            data.FindProperty("leather").objectReferenceValue = leather.GetComponent<MeshFilter>();
            data.FindProperty("buckle").objectReferenceValue = buckle;
            data.FindProperty("flat").objectReferenceValue = flat;
            data.FindProperty("length").floatValue = length;
            data.FindProperty("start").vector3Value = start;
            data.FindProperty("opened").boundsValue = new Bounds(V(0, .2f, .3f), V(6.4f, .6f, 2));
            return Done(b, data);
        }

        public static PropBuilder Wallet()
        {
            var b = new PropBuilder("Wallet");
            b.Add(RoundedBox(1.15f, .1f, .92f, .045f), V(0, .06f, 0), Palette.Wood, smoothness: .35f).XRay(Organic, 1.8f);
            Transform flap = b.Pivot("Flap", V(-.57f, .135f, 0));
            b.Add(RoundedBox(1.15f, .1f, .92f, .045f), V(.57f, .075f, 0), Palette.Wood, smoothness: .35f, parent: flap).XRay(Organic, 1.8f);
            b.Add(Cylinder(.07f, .9f, 14), Vector3.zero, Palette.Wood, FaceUp, .35f, parent: flap);
            // Sewn all the way around.
            for (int i = 0; i < 22; i++)
                foreach (int side in new[] { -1, 1 }) b.Add(RoundedBox(.032f, .008f, .01f, .003f, 1), V(.06f + i * .0485f, .126f, side * .4f), Palette.Stitch, parent: flap);
            for (int i = 0; i < 16; i++) b.Add(RoundedBox(.01f, .008f, .032f, .003f, 1), V(1.09f, .126f, -.375f + i * .05f), Palette.Stitch, parent: flap);
            // A strap with a stud, polished by being opened in front of waiters.
            b.Add(RoundedBox(.3f, .03f, .24f, .012f), V(1.05f, .135f, 0), Palette.Wood, smoothness: .35f, parent: flap);
            b.Add(Lathe(18, true, P(0, 0), P(.055f, 0), P(.045f, .018f), P(0, .024f)), V(.98f, .148f, 0), Palette.PillAmber, smoothness: .8f, metallic: .8f, parent: flap).XRay(Metal, 14);
            // Cards in their slots, on the inside of the half that opens.
            for (int i = 0; i < 3; i++)
                b.Add(RoundedBox(.86f, .02f, .5f, .008f, 1), V(.57f, .015f - i * .012f, .14f - i * .11f), new[] { Palette.MetalLamp, Palette.PillAmber, Palette.LiquidLamp }[i], smoothness: .6f, parent: flap).XRay(Other, 5);
            b.Add(RoundedBox(.98f, .016f, .7f, .006f, 1), V(.02f, .118f, 0), Palette.LiquidLamp, smoothness: .1f).XRay(Organic, 2);
            // A banknote: a frame, somebody important, and the number twice.
            b.Glue(Ring(.003f, RoundedRect(.9f, .62f, .03f), RoundedRect(.87f, .59f, .02f)), V(.02f, .14f, 0), Palette.ClubGreen, smoothness: .1f);
            b.Glue(Extrude(.003f, Ellipse(.26f, .36f)), V(.02f, .14f, 0), Palette.PaleMint, smoothness: .1f);
            b.Glue(Extrude(.003f, Ellipse(.11f, .14f)), V(.02f, .15f, .04f), Palette.ClubGreen, smoothness: .1f);
            b.Glue(Extrude(.003f, P(-.1f, -.13f), P(.1f, -.13f), P(.07f, -.06f), P(-.07f, -.06f)), V(.02f, .15f, 0), Palette.ClubGreen, smoothness: .1f);
            foreach (int side in new[] { -1, 1 }) b.Print("7", V(.02f + side * .33f, .14f, side * -.17f), P(.16f, .2f), 1.8f, Palette.ClubGreen, FaceUp);
            foreach (Vector3 coin in new[] { V(-.25f, .1f, .26f), V(-.05f, .11f, .3f), V(-.18f, .09f, .1f), V(.22f, .1f, .27f), V(.05f, .08f, .12f) })
                b.Hidden(Cylinder(coin.y, .025f, 20), V(coin.x, .15f, -coin.z)).XRay(Metal, 15);
            string[] bought = { "COFFEE  49", "COFFEE  52", "NECK PILLOW\n299", "COFFEE  55", "RETURNED:\nNECK PILLOW", "WALLET  15", "PARKING\n1 400", "NECK PILLOW\n349", "COFFEE  58" };
            var joints = new List<Transform>();
            for (int i = 0; i < bought.Length; i++)
            {
                Transform joint = b.Pivot($"Receipt {i}", i == 0 ? V(.05f, .14f, -.2f) : V(0, 0, -.55f), i == 0 ? null : joints[i - 1]);
                b.Add(RoundedBox(.56f, .008f, .55f, .002f, 1), V(0, 0, -.275f), Palette.Paper, smoothness: .05f, parent: joint);
                b.Print(bought[i], V(0, .007f, -.275f), P(.5f, .42f), 1, Palette.Shadow, FaceUp, joint);
                joints.Add(joint);
            }
            SerializedObject data = New<Accordion>(b);
            data.FindProperty("flap").objectReferenceValue = flap;
            Fill(data.FindProperty("joints"), joints.ToArray());
            data.FindProperty("opened").boundsValue = new Bounds(V(-.5f, .2f, -2), V(2.6f, .8f, 5));
            Done(b, data);
            joints[0].gameObject.SetActive(false);
            return b.Hiding("Photo", Surprise.Way.Drop, V(0, .3f, 0), V(1, .8f, .3f), place =>
            {
                // You, at work, from the back of the queue.
                b.Add(RoundedBox(.9f, .014f, .8f, .005f, 1), Vector3.zero, Palette.Paper, smoothness: .5f, parent: place);
                b.Add(RoundedBox(.78f, .004f, .54f, .001f, 1), V(0, .009f, .07f), Palette.Wall, smoothness: .7f, parent: place);
                b.Add(Extrude(.004f, RoundedRect(.3f, .2f, .07f)), V(-.05f, .013f, -.1f), Palette.PoliceUniform, smoothness: .5f, parent: place);
                b.Add(Extrude(.005f, Ellipse(.17f, .2f)), V(-.05f, .015f, .09f), Palette.SkinTones[1], smoothness: .5f, parent: place);
                b.Add(Extrude(.006f, P(-.11f, 0), P(.11f, 0), P(.09f, .07f), P(-.09f, .07f)), V(-.05f, .017f, .15f), Palette.PoliceUniform, smoothness: .5f, parent: place);
                b.Add(Extrude(.005f, RoundedRect(.22f, .2f, .03f)), V(.24f, .014f, -.02f), Palette.Machine, smoothness: .5f, parent: place);
                b.Print("my favourite one", V(0, .012f, -.3f), P(.7f, .12f), .7f, Palette.RoyalBlue, V(90, -2, 0), place);
                return null;
            });
        }

        public static PropBuilder ToiletBag()
        {
            var b = new PropBuilder("ToiletBag");
            // Two halves, with the zip between them.
            Vector2[] Shape(float size) => RoundedRect(1.9f * size, 1.1f * size, .3f * size, 8);
            b.Add(Extrude(.3f, Shape(1)), V(0, .19f, 0), Palette.ConsoleTeal, smoothness: .25f).XRay(Other, .5f);
            b.Add(Extrude(.1f, Shape(.95f)), V(0, .05f, 0), Palette.ConsoleTeal, smoothness: .25f);
            b.Add(Extrude(.02f, Shape(.93f)), V(0, .335f, 0), Palette.Shadow, smoothness: .05f);
            b.Add(Ring(.035f, Shape(1.015f), Shape(.95f)), V(0, .35f, 0), Palette.Shadow, smoothness: .4f).XRay(Metal, 2.5f);
            Transform lid = b.Pivot("Lid", V(0, .37f, .52f));
            b.Add(Extrude(.15f, Shape(1)), V(0, .075f, -.52f), Palette.ConsoleTeal, smoothness: .25f, parent: lid).XRay(Other, .5f);
            b.Add(Extrude(.09f, Shape(.93f)), V(0, .19f, -.52f), Palette.ConsoleTeal, smoothness: .25f, parent: lid);
            b.Add(Extrude(.01f, Shape(.9f)), V(0, -.002f, -.52f), Palette.Passenger, smoothness: .05f, parent: lid);
            b.Add(RoundedBox(.07f, .03f, .2f, .015f), V(.72f, .0f, -1.1f), Palette.Steel, V(0, 20, 0), .8f, .9f, parent: lid).XRay(Metal, 12);
            // Quilted, piped, and with something to hang it by.
            var quilt = new List<(Mesh, Matrix4x4)>();
            for (int way = -1; way <= 1; way += 2)
                for (int i = -5; i <= 5; i++)
                    for (int k = -9; k <= 9; k++)
                    {
                        Vector3 at = Quaternion.Euler(0, way * 45, 0) * V(k * .07f, 0, 0) + V(i * .26f, 0, 0);
                        if (Mathf.Abs(at.x) < .8f && Mathf.Abs(at.z) < .41f && Mathf.Abs(at.x) + Mathf.Abs(at.z) < 1.06f) quilt.Add((Extrude(.006f, P(-.02f, -.006f), P(.02f, -.006f), P(.02f, .006f), P(-.02f, .006f)), Matrix4x4.TRS(at, Quaternion.Euler(0, way * 45, 0), Vector3.one)));
                    }
            b.Add(Merge(quilt), V(0, .237f, -.52f), Palette.StudioTeal, smoothness: .1f, parent: lid);
            b.Add(Ring(.03f, Shape(.935f), Shape(.9f)), V(0, .234f, -.52f), Palette.StudioTeal, smoothness: .3f, parent: lid);
            b.Add(Extrude(.16f, Arch(.9f, .13f, .03f)), V(0, .225f, -.52f), Palette.StudioTeal, FaceDown, .2f, parent: lid);
            // Little soaps from eleven hotels.
            for (int i = 0; i < 11; i++)
                b.Add(RoundedBox(.3f, .13f, .2f, .05f), V(-.66f + i % 5 * .33f, .37f + i / 5 * .035f, -.28f + i / 5 * .27f), new[] { Palette.Paper, Palette.Icing, Palette.Cheese, Palette.Water }[i % 4], V(0, i * 47 % 50 - 25, i * 13 % 16 - 8), .5f).XRay(Organic, 2);
            b.Hidden(Cylinder(.14f, .8f, 18), V(-.45f, .2f, .15f), V(90, 20, 0)).XRay(Organic, 1.6f);
            for (int i = 0; i < 6; i++) b.Hidden(Cylinder(.012f, .5f, 6), V(-.05f + i * .05f, .3f, -.25f), V(90, i * 31, 0)).XRay(Other, 14);
            b.Dye(Palette.ConsoleTeal);
            return Trick(b, TrinketKind.Lid, lid, opens: 115)
                .Hiding("Tooth", Surprise.Way.Pop, V(0, .5f, 0), V(.8f, .8f, .1f), place =>
                {
                    b.Add(RoundedBox(.26f, .2f, .2f, .07f), V(0, .08f, 0), Palette.Paper, smoothness: .8f, parent: place);
                    foreach (int side in new[] { -1, 1 }) b.Add(Lathe(12, true, P(0, -.18f), P(.03f, -.12f), P(.06f, .04f), P(0, .06f)), V(side * .07f, 0, 0), Palette.Passenger, V(0, 0, side * 6), .7f, parent: place);
                    return null;
                }, Noise.Jingle);
        }

        public static PropBuilder Charger()
        {
            var b = new PropBuilder("Charger");
            void Cable(Transform all, float turns, float mess)
            {
                b.Add(RoundedBox(.5f, .3f, .56f, .08f), V(-.55f, .15f, .3f), Palette.Paper, smoothness: .6f, parent: all).XRay(Other, 2);
                // The seam, and the lamp that says that it is trying.
                b.Add(RoundedBox(.506f, .306f, .012f, .08f), V(-.55f, .15f, .36f), Palette.MachineTrim, smoothness: .4f, parent: all);
                b.Add(Cylinder(.014f, .01f, 10), V(-.55f, .299f, .12f), Palette.LiquidLamp, glow: .6f, parent: all);
                foreach (int side in new[] { -1, 1 })
                    b.Add(Cylinder(.035f, .34f, 12), V(-.55f + side * .1f, .15f, .72f), Palette.Steel, FaceUp, .8f, .9f, parent: all).XRay(Metal, 14);
                b.Hidden(RoundedBox(.24f, .18f, .26f, .02f), V(-.55f, .15f, .32f), parent: all).XRay(Metal, 6);
                const int steps = 220;
                Vector3[] cable = Enumerable.Range(0, steps + 1).Select(i => (float)i / steps).Select(t =>
                {
                    float a = t * Mathf.PI * turns + Mathf.PI, out_ = Mathf.SmoothStep(0, 1, Mathf.Min(t, 1 - t) * 9);
                    Vector3 neat = V(.35f + Mathf.Cos(a) * (.46f + .06f * Mathf.Sin(a * 1.3f)), .05f + .05f * Mathf.PingPong(t * 6, 1.6f), -.2f + Mathf.Sin(a) * (.4f + .05f * Mathf.Cos(a * .7f)));
                    // A knot is a curve that has gone through itself more often than it meant to.
                    Vector3 knot = V(.35f + (.3f + .2f * Mathf.Cos(a * 1.5f)) * Mathf.Cos(a * 2.3f), .2f + .15f * Mathf.Sin(a * 1.5f + 1), -.2f + (.3f + .2f * Mathf.Cos(a * 1.5f)) * Mathf.Sin(a * 2.3f));
                    return Vector3.Lerp(t < .5f ? V(-.55f, .12f, 0) : V(1.05f, .08f, .5f), Vector3.Lerp(neat, knot, mess), out_);
                }).ToArray();
                b.Add(Tube(cable, cable.Select(_ => .036f).ToArray(), 8), Vector3.zero, Palette.Paper, smoothness: .4f, parent: all).XRay(Metal, 4);
                b.Add(RoundedBox(.13f, .08f, .24f, .03f), V(1.05f, .08f, .58f), Palette.Paper, smoothness: .6f, parent: all).XRay(Other, 3);
                b.Add(RoundedBox(.08f, .04f, .1f, .01f, 1), V(1.05f, .08f, .74f), Palette.Steel, default, .8f, .9f, parent: all).XRay(Metal, 14);
            }
            return Steps(b, Noise.Rustle, false, null, all => Cable(all, 7.2f, 0), all => Cable(all, 7.2f, .55f), all => Cable(all, 8, 1), all => Cable(all, 14, 1));
        }
    }
}
