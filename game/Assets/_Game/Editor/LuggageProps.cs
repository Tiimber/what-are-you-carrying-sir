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
    /// <summary>The everyday things in a bag, and what the prisoner in the tutorial thinks is everyday.</summary>
    internal static partial class ItemProps
    {
        private static readonly Vector3 FaceDown = new Vector3(-90, 0, 0), FaceUp = new Vector3(90, 0, 0);

        public static PropBuilder Bapplephone()
        {
            PropBuilder b = Phone("Bapplephone", .72f, .08f, 1.46f, Palette.Steel, 6);
            // Bitten on both sides, like the laptop.
            b.Add(Extrude(.01f, Ellipse(.22f, .24f)), V(0, 0, .1f), Palette.Paper, smoothness: .8f);
            foreach (int side in new[] { -1, 1 })
                b.Add(Extrude(.012f, Ellipse(.09f, .09f)), V(side * .11f, -.001f, .11f), Palette.Steel, smoothness: .6f);
            for (int i = 0; i < 5; i++)
                b.Add(Cylinder(.06f, .03f, 16), V(-.22f + i % 3 * .14f, -.01f, .6f - i / 3 * .14f), Palette.Shadow, smoothness: .9f);
            return b;
        }

        /// <summary>The battery is a little rounder than when they bought it.</summary>
        public static PropBuilder Slamsmug()
        {
            PropBuilder b = Phone("Slamsmug", .8f, .11f, 1.6f, Palette.Gunmetal, 11);
            b.Add(RoundedBox(.5f, .07f, .7f, .03f), V(0, .015f, -.2f), Palette.Gunmetal, smoothness: .5f);
            b.Print("SLAMSMUG", V(0, -.025f, -.2f), new Vector2(.48f, .12f), .8f, Palette.Paper, FaceDown);
            b.Add(Cylinder(.1f, .03f, 18), V(-.22f, -.005f, .58f), Palette.Shadow, smoothness: .9f);
            return b;
        }

        private static PropBuilder Phone(string name, float width, float thick, float depth, Color colour, float battery)
        {
            var b = new PropBuilder(name);
            b.Add(RoundedBox(width, thick, depth, thick * .45f), V(0, thick / 2, 0), colour, smoothness: .7f, metallic: .5f).XRay(Other, 2.5f);
            b.Add(Extrude(.01f, RoundedRect(width - .06f, depth - .06f, .07f)), V(0, thick + .002f, 0), Palette.Shadow, smoothness: .95f);
            GameObject display = Display(b, width - .1f, depth - .1f, V(0, thick + .012f, 0), Quaternion.Euler(90, 0, 0), null);
            BoxCollider body = b.Root.AddComponent<BoxCollider>();
            body.center = V(0, thick / 2, 0);
            body.size = V(width, thick, depth);
            Device(b, name == "Slamsmug" ? DeviceKind.Slamsmug : DeviceKind.Bapplephone, null, display, new Vector2(512, Mathf.Round(512 * (depth - .1f) / (width - .1f))), body);
            b.Hidden(RoundedBox(width * .6f, thick * .6f, depth * .46f, .02f), V(width * .1f, thick / 2, -depth * .16f)).XRay(Organic, battery * 1.6f);
            b.Hidden(RoundedBox(width * .75f, .02f, depth * .24f, .005f, 1), V(0, thick / 2, depth * .28f)).XRay(Metal, 8);
            b.Hidden(RoundedBox(.16f, .03f, .16f, .005f, 1), V(width * .12f, thick / 2, depth * .28f)).XRay(Metal, 16);
            b.Hidden(Ring(.02f, Ellipse(.4f, .4f), Ellipse(.3f, .3f)), V(0, thick / 2, -depth * .14f)).XRay(Metal, 9);
            return b;
        }

        public static PropBuilder Toothbrush()
        {
            var b = new PropBuilder("Toothbrush");
            b.Add(RoundedBox(.15f, .1f, 1.1f, .045f), V(0, .06f, -.35f), Palette.ConsoleTeal, smoothness: .6f).XRay(Other, 4);
            b.Add(RoundedBox(.08f, .07f, .5f, .03f), V(0, .06f, .38f), Palette.Paper, smoothness: .6f).XRay(Other, 4);
            b.Add(RoundedBox(.15f, .06f, .36f, .03f), V(0, .06f, .72f), Palette.ConsoleTeal, smoothness: .6f).XRay(Other, 4);
            for (int i = 0; i < 5; i++)
                b.Add(RoundedBox(.12f, .16f, .045f, .01f, 1), V(0, .16f, .6f + i * .06f), i == 2 ? Palette.ConsoleCoral : Palette.Paper, smoothness: .1f).XRay(Other, 3);
            return Trick(b, TrinketKind.Buzz);
        }

        public static PropBuilder Toothpaste()
        {
            var b = new PropBuilder("Toothpaste");
            // Round by the cap and flat at the other end, where it is welded together. Somebody has started to roll it up in their mind.
            (float at, float wide, float high)[] form = { (-.5f, .1f, .1f), (-.475f, .15f, .15f), (-.45f, .19f, .19f), (-.42f, .2f, .2f), (-.3f, .204f, .196f), (-.1f, .213f, .183f), (.1f, .226f, .165f), (.24f, .236f, .135f),
                (.33f, .243f, .122f), (.42f, .251f, .12f), (.54f, .264f, .088f), (.64f, .278f, .05f), (.72f, .291f, .016f), (.8f, .293f, .012f) };
            Func<int, float, float> Around(float less) => (i, a) => 1 / Mathf.Sqrt(Mathf.Pow(Mathf.Cos(a) / (form[i].wide - less), 2) + Mathf.Pow(Mathf.Sin(a) / Mathf.Max(.004f, form[i].high - less), 2));
            Vector3[] path = form.Select(f => V(0, .2f, f.at)).ToArray();
            // Printed all the way around: white, then red with a white line in it, then white again.
            (int from, int to, Color colour)[] bands = { (0, 3, Palette.Cloud), (3, 4, Palette.SodaRed), (4, 11, Palette.Cloud), (11, 13, Palette.SodaRed) };
            foreach (var (from, to, colour) in bands) b.Add(Tube(path, Around(0), 48, from, to), Vector3.zero, colour, smoothness: .72f).XRay(Other, 1);
            b.Hidden(Tube(path, Around(.02f), 32, 1, 11), Vector3.zero).XRay(Liquid, 1.6f);
            // The weld, pressed by a machine with teeth.
            b.Add(Merge(Enumerable.Range(0, 24).Select(i => (RoundedBox(.008f, .03f, .07f, .003f, 1), Matrix4x4.Translate(V(-.27f + i * .0235f, .2f, .76f))))), Vector3.zero, Palette.SodaRed, smoothness: .6f);
            // A cap to stand on, with ribs that never give a grip.
            b.Add(Lathe(40, false, P(0, 0), P(.155f, 0), P(.165f, .015f), P(.15f, .2f), P(.135f, .22f), P(0, .22f)), V(0, .2f, -.72f), Palette.Paper, FaceUp, .5f).XRay(Other, 4);
            b.Add(Merge(Enumerable.Range(0, 30).Select(i => (RoundedBox(.01f, .15f, .012f, .004f, 1), Matrix4x4.Rotate(Quaternion.Euler(0, i * 12, 0)) * Matrix4x4.Translate(V(0, .11f, .156f)) * Matrix4x4.Rotate(Quaternion.Euler(-4, 0, 0))))), V(0, .2f, -.72f), Palette.Cloud, FaceUp, .5f);
            // Everything that a dentist wants to hear, along the tube.
            b.Glue(Extrude(.003f, Enumerable.Range(0, 25).Select(i => i / 24f).Select(t => P(-.17f + .05f * Mathf.Sin(t * Mathf.PI), -.27f + t * .76f))
                .Concat(Enumerable.Range(0, 25).Select(i => 1 - i / 24f).Select(t => P(-.17f + .05f * Mathf.Sin(t * Mathf.PI) + .012f + .05f * t, -.27f + t * .76f))).ToArray()), V(0, .6f, 0), Palette.SodaRed, smoothness: .7f);
            b.Print("COALGATE", V(.035f, .6f, .09f), P(.66f, .15f), 1.9f, Palette.SodaRed, V(90, 90, 0));
            b.Print("Whitens. Eventually.", V(-.065f, .6f, .03f), P(.5f, .05f), .55f, Palette.RoyalBlue, V(90, 90, 0));
            b.Print("75 ml", V(.125f, .6f, .36f), P(.2f, .05f), .55f, Palette.RoyalBlue, V(90, 90, 0));
            Transform tube = Together(b);
            Renderer paste = b.Root.GetComponentsInChildren<Renderer>()[0];
            return Squirts(b, Loose(b, V(0, .2f, -.76f), Capsule(.05f, .16f, 10), new[] { Palette.Cloud, Palette.ConsoleCoral, Palette.Cloud }, 16, 14, V(0, .5f, -1), 1.6f, .12f, 1, 6, .35f), tube, Effect.Stain, paste, Noise.Squirt, .5f);
        }

        public static PropBuilder Shampoo()
        {
            var b = new PropBuilder("Shampoo");
            b.Add(RoundedBox(.86f, .52f, 1.6f, .2f, 5), V(0, .27f, -.1f), Palette.Umbrella, smoothness: .7f).XRay(Other, .9f);
            b.Hidden(RoundedBox(.78f, .44f, 1.34f, .18f, 5), V(0, .27f, -.18f)).XRay(Liquid, 1.7f);
            b.Add(Cylinder(.2f, .3f, 24), V(0, .27f, .82f), Palette.Paper, FaceUp, .6f).XRay(Other, 3);
            b.Glue(Extrude(.004f, RoundedRect(.66f, .9f, .08f)), V(0, .7f, -.12f), Palette.Paper, smoothness: .4f);
            b.Print("BALD & SHOULDERS\n250 ml", V(0, .7f, -.12f), new Vector2(.54f, .7f), 1.1f, Palette.Umbrella, FaceUp);
            Renderer soap = b.Root.GetComponentsInChildren<Renderer>()[0];
            Transform bottle = Together(b);
            return Squirts(b, Loose(b, V(0, .27f, 1), Capsule(.06f, .15f, 10), new[] { Palette.Umbrella, Palette.ConsoleTeal }, 18, 16, V(0, .6f, 1), 1.9f, .2f, 1, 7, .3f), bottle, Effect.Stain, soap, Noise.Squirt, .5f)
                .Hiding("Foam", Surprise.Way.Pop, V(0, .3f, 1), V(0, .5f, 1.1f), place =>
                {
                    for (int i = 0; i < 14; i++) b.Add(Capsule(.1f + i % 4 * .035f, .22f + i % 4 * .07f, 12), V(Mathf.Cos(i * 2.4f) * .05f * i * .5f, .08f * (i % 5), Mathf.Sin(i * 2.4f) * .05f * i * .5f), Palette.Cloud, smoothness: .7f, parent: place);
                    return null;
                }, Noise.Fizz, true);
        }

        public static PropBuilder Lipstick()
        {
            var b = new PropBuilder("Lipstick");
            Vector3 middle = V(0, .12f, 0);
            b.Add(Cylinder(.12f, .42f, 22), middle + V(0, 0, -.2f), Palette.Shadow, FaceUp, .8f).XRay(Metal, 3.5f);
            b.Add(Cylinder(.1f, .16f, 22), middle + V(0, 0, .08f), Palette.PillAmber, FaceUp, .8f, .8f).XRay(Metal, 5);
            b.Add(Lathe(20, true, P(0, 0), P(.08f, 0), P(.08f, .14f), P(.05f, .25f), P(0, .28f)), middle + V(0, 0, .14f), Palette.SodaRed, FaceUp, .6f).XRay(Organic, 7);
            return Wears(b, Effect.Kiss);
        }

        /// <summary>Puts what belongs together in a part of its own, that can be there or not. Comes after gluing, which looks for what is below.</summary>
        private static GameObject Option(PropBuilder b, string name, Transform parent, params GameObject[] pieces)
        {
            Transform option = b.Pivot(name, Vector3.zero, parent);
            foreach (GameObject piece in pieces) piece.transform.SetParent(option, true);
            return option.gameObject;
        }

        /// <summary>Gives a prop parts that are not always the same. Comes last, and shows the first of everything until something is chosen.</summary>
        private static PropBuilder Varies(PropBuilder b, (float none, GameObject[] options)[] parts, params (bool alone, Renderer[] on, Color[] colours)[] paints)
        {
            SerializedObject data = New<Variety>(b);
            SerializedProperty list = data.FindProperty("parts");
            list.arraySize = parts.Length;
            for (int i = 0; i < parts.Length; i++)
            {
                list.GetArrayElementAtIndex(i).FindPropertyRelative("none").floatValue = parts[i].none;
                Fill(list.GetArrayElementAtIndex(i).FindPropertyRelative("options"), parts[i].options);
                for (int k = 0; k < parts[i].options.Length; k++) parts[i].options[k].SetActive(k == 0 && parts[i].none < .3f);
            }
            list = data.FindProperty("paints");
            list.arraySize = paints.Length;
            for (int i = 0; i < paints.Length; i++)
            {
                SerializedProperty paint = list.GetArrayElementAtIndex(i), colours = paint.FindPropertyRelative("colours");
                paint.FindPropertyRelative("alone").boolValue = paints[i].alone;
                Fill(paint.FindPropertyRelative("parts"), paints[i].on);
                colours.arraySize = paints[i].colours.Length;
                for (int k = 0; k < paints[i].colours.Length; k++) colours.GetArrayElementAtIndex(k).colorValue = paints[i].colours[k];
            }
            return Done(b, data);
        }

        private static Renderer[] Looks(IEnumerable<GameObject> parts) => parts.Select(p => p.GetComponent<Renderer>()).ToArray();

        /// <summary>No two have been loved in the same way. The one with something in it comes in all the same colours and clothes.</summary>
        public static PropBuilder TeddyBear(bool stuffed = false)
        {
            var b = new PropBuilder(stuffed ? "TeddyBearStuffed" : "TeddyBear");
            List<GameObject> fur = new List<GameObject>(), limbs = new List<GameObject>(), light = new List<GameObject>();
            GameObject Ball(float radius, Vector3 at, Color colour, float stretch = 1, List<GameObject> kind = null)
            {
                GameObject ball = b.Add(Capsule(radius, radius * 2 * stretch, 24), at, colour, FaceUp, .05f);
                kind?.Add(ball);
                return ball;
            }
            Ball(.52f, V(0, .52f, -.25f), Palette.Teddy, 1.15f, fur).XRay(Organic, .7f);
            Ball(.34f, V(0, .78f, -.25f), Palette.TeddyLight, 1.1f, light);
            Ball(.45f, V(0, .5f, .62f), Palette.Teddy, 1, fur).XRay(Organic, .7f);
            Ball(.2f, V(0, .88f, .54f), Palette.TeddyLight, 1, light);
            Ball(.065f, V(0, 1.07f, .58f), Palette.Shadow).XRay(Other, 8);
            foreach (int side in new[] { -1, 1 })
            {
                Ball(.17f, V(side * .36f, .5f, .98f), Palette.Teddy, 1, limbs).XRay(Organic, .7f);
                Ball(.1f, V(side * .36f, .62f, .99f), Palette.TeddyLight, 1, light);
                Ball(.055f, V(side * .17f, .89f, .72f), Palette.Shadow).XRay(Other, 8);
                GameObject arm = b.Add(Capsule(.18f, .75f), V(side * .6f, .5f, .05f), Palette.Teddy, V(90, side * 55, 0), .05f).XRay(Organic, .7f);
                GameObject leg = b.Add(Capsule(.22f, .8f), V(side * .34f, .42f, -.92f), Palette.Teddy, V(90, side * -18, 0), .05f).XRay(Organic, .7f);
                limbs.AddRange(new[] { arm, leg });
            }
            // On the stomach, where the other one has its zip.
            GameObject[] stomach = new GameObject[0];
            if (!stuffed)
            {
                // Each is glued on while the others are somewhere else, or it would lie on top of them.
                GameObject Aside(GameObject option) { option.transform.SetParent(null, true); return option; }
                GameObject patch = b.Glue(Extrude(.012f, RoundedRect(.26f, .24f, .03f)), V(.1f, 1.3f, -.33f), Palette.Denim, V(0, 14, 0), 0);
                GameObject[] stitches = Enumerable.Range(0, 8).Select(i => i * Mathf.PI / 4 + .2f)
                    .Select(a => b.Glue(Extrude(.004f, P(-.035f, -.007f), P(.035f, -.007f), P(.035f, .007f), P(-.035f, .007f)), V(.1f + Mathf.Cos(a) * .13f, 1.35f, -.33f + Mathf.Sin(a) * .12f), Palette.Stitch, V(0, -a * Mathf.Rad2Deg, 0), 0)).ToArray();
                GameObject patched = Aside(Option(b, "Patch", null, stitches.Prepend(patch).ToArray()));
                GameObject loved = Aside(Option(b, "Heart", null, b.Glue(Extrude(.012f, Heart(.28f)), V(0, 1.3f, -.32f), Palette.SodaRed, smoothness: .1f)));
                GameObject label = b.Glue(Extrude(.008f, RoundedRect(.46f, .26f, .03f)), V(0, 1.3f, -.33f), Palette.Paper, smoothness: .2f);
                GameObject named = Aside(Option(b, "Name", null, label, b.Print("HELLO\n<size=65%>I have been packed</size>", V(0, 1.35f, -.33f), P(.42f, .2f), 1.2f, Palette.Shadow, FaceUp)));
                stomach = new[] { patched, loved, named };
                foreach (GameObject option in stomach) option.transform.SetParent(b.Root.transform, true);
            }

            GameObject Bow(Color colour, bool dots)
            {
                var pieces = new List<GameObject> { b.Add(RoundedBox(.1f, .1f, .12f, .03f), V(0, .97f, .24f), colour, smoothness: .3f).XRay(Other, 2) };
                foreach (int side in new[] { -1, 1 })
                {
                    pieces.Add(b.Add(Extrude(.07f, P(0, -.03f), P(.2f, -.11f), P(.22f, 0), P(.2f, .11f), P(0, .03f)), V(side * .03f, .97f, .24f), colour, V(0, side < 0 ? 180 : 0, 0), .3f).XRay(Other, 2));
                    if (dots) for (int i = 0; i < 3; i++) pieces.Add(b.Add(Cylinder(.016f, .012f, 10), V(side * (.1f + i % 2 * .07f), 1.008f, .2f + i * .04f), Palette.Paper, smoothness: .2f));
                }
                return Option(b, dots ? "Dotted bow" : "Bow", null, pieces.ToArray());
            }
            GameObject Scarf()
            {
                Vector3[] round = Enumerable.Range(0, 29).Select(i => i * Mathf.PI / 14).Select(a => V(Mathf.Cos(a) * .37f, .52f + Mathf.Sin(a) * .37f, .24f)).ToArray();
                var pieces = new List<GameObject> { b.Add(Tube(round, Enumerable.Repeat(.085f, round.Length).ToArray(), 14), Vector3.zero, Palette.SodaRed, smoothness: 0).XRay(Organic, .8f) };
                pieces.Add(b.Add(RoundedBox(.17f, .05f, .5f, .02f), V(.27f, .99f, .03f), Palette.SodaRed, V(-14, -12, -28), 0).XRay(Organic, .8f));
                for (int i = 0; i < 3; i++) pieces.Add(b.Add(RoundedBox(.175f, .056f, .05f, .01f, 1), V(.27f, .99f, .03f) + Quaternion.Euler(-14, -12, -28) * V(0, 0, -.18f + i * .12f), Palette.Paper, V(-14, -12, -28), 0));
                return Option(b, "Scarf", null, pieces.ToArray());
            }
            GameObject Medal()
            {
                GameObject Ribbon(int side, Color colour)
                {
                    Vector3 from = V(side * .3f, .8f, .26f), to = V(side * .02f, 1.1f, .02f);
                    return b.Add(RoundedBox(.07f, .02f, (to - from).magnitude, .006f, 1), (from + to) / 2, colour, Quaternion.LookRotation(to - from, V(side * .5f, 1, .6f)).eulerAngles, .2f);
                }
                GameObject left = Ribbon(-1, Palette.RoyalBlue), right = Ribbon(1, Palette.ConsoleYellow);
                GameObject disc = b.Add(Cylinder(.12f, .035f, 24), V(0, 1.13f, -.03f), Palette.PillAmber, smoothness: .8f, metallic: .8f).XRay(Metal, 7);
                return Option(b, "Medal", null, left, right, disc, b.Print("1", V(0, 1.18f, -.03f), P(.16f, .16f), 1.4f, Palette.Wood, FaceUp, Lone(b, disc)));
            }
            // Hats sit on the top of the head, which is the far end when somebody lies on their back.
            GameObject Party()
            {
                GameObject cone = b.Add(Lathe(24, false, P(0, 0), P(.2f, 0), P(0, .32f)), V(0, .5f, 1.03f), Palette.ConsoleTeal, FaceUp, .4f).XRay(Organic, 1);
                GameObject ball = b.Add(Capsule(.055f, .11f, 14), V(0, .5f, 1.35f), Palette.ConsoleYellow, smoothness: .1f);
                GameObject band = b.Add(Cylinder(.17f, .05f, 24), V(0, .5f, 1.1f), Palette.NeonPink, FaceUp, .4f);
                return Option(b, "Party hat", null, cone, ball, band);
            }
            GameObject Knitted()
            {
                GameObject cap = b.Add(Lathe(28, true, P(0, 0), P(.36f, 0), P(.34f, .13f), P(.22f, .25f), P(0, .3f)), V(0, .5f, .9f), Palette.Umbrella, FaceUp, 0).XRay(Organic, 1);
                GameObject edge = b.Add(Tube(Enumerable.Range(0, 29).Select(i => i * Mathf.PI / 14).Select(a => V(Mathf.Cos(a) * .36f, .5f + Mathf.Sin(a) * .36f, .91f)).ToArray(), Enumerable.Repeat(.055f, 29).ToArray(), 12), Vector3.zero, Palette.Cream, smoothness: 0);
                return Option(b, "Knitted hat", null, cap, edge, b.Add(Capsule(.09f, .18f, 14), V(0, .5f, 1.24f), Palette.Cream, smoothness: 0));
            }
            GameObject Glasses()
            {
                var pieces = new List<GameObject>();
                foreach (int side in new[] { -1, 1 })
                {
                    pieces.Add(b.Add(Ring(.025f, Ellipse(.27f, .27f), Ellipse(.21f, .21f)), V(side * .165f, .98f, .74f), Palette.Shadow, V(14, 0, 0), .6f).XRay(Other, 5));
                    pieces.Add(b.Add(RoundedBox(.03f, .36f, .03f, .01f, 1), V(side * .33f, .82f, .76f), Palette.Shadow, V(0, 0, side * 18), .6f));
                }
                pieces.Add(b.Add(RoundedBox(.08f, .025f, .03f, .01f, 1), V(0, .985f, .76f), Palette.Shadow, smoothness: .6f));
                return Option(b, "Glasses", null, pieces.ToArray());
            }
            GameObject EyePatch()
            {
                GameObject patch = b.Add(Capsule(.125f, .25f, 20), V(.17f, .88f, .72f), Palette.Shadow, smoothness: .2f);
                patch.transform.localScale = V(1, .5f, 1);
                Vector3 middle = V(0, .5f, .62f);
                Quaternion tilt = Quaternion.AngleAxis(-24, Vector3.up);
                Vector3[] round = Enumerable.Range(0, 37).Select(i => i * Mathf.PI / 18).Select(a => middle + tilt * (V(Mathf.Cos(a), Mathf.Sin(a), 0) * .445f + V(0, 0, .1f))).ToArray();
                return Option(b, "Eye patch", null, patch, b.Add(Tube(round, Enumerable.Repeat(.016f, 37).ToArray(), 8), Vector3.zero, Palette.Shadow, smoothness: .2f));
            }
            GameObject ButtonEye()
            {
                // The old one is in a vacuum cleaner.
                GameObject button = b.Add(Cylinder(.095f, .05f, 22), V(-.17f, .92f, .73f), Palette.ConsoleYellow, V(20, 0, 16), .5f).XRay(Other, 6);
                return Option(b, "Button eye", null, new[] { -1, 1 }.Select(side => b.Add(Cylinder(.016f, .012f, 10), V(-.17f, .92f, .73f) + Quaternion.Euler(20, 0, 16) * V(side * .03f, .026f, 0), Palette.Shadow, V(20, 0, 16))).Prepend(button).ToArray());
            }
            (float, GameObject[])[] worn =
            {
                (.12f, new[] { Bow(Palette.ConsoleCoral, false), Bow(Palette.RoyalBlue, true), Scarf(), Medal() }), (.55f, new[] { Party(), Knitted() }), (.45f, new[] { Glasses(), EyePatch(), ButtonEye() })
            };
            if (stomach.Length > 0) worn = worn.Append((.4f, stomach)).ToArray();

            PropBuilder made;
            if (stuffed)
            {
                // A zip in the stomach. The bear has never mentioned it.
                Transform flap = b.Pivot("Flap", V(-.34f, 1.02f, -.25f));
                light.Add(b.Add(Lathe(30, true, P(0, 0), P(.4f, 0), P(.36f, .08f), P(.25f, .15f), P(.12f, .185f), P(0, .195f)), V(.34f, -.06f, 0), Palette.TeddyLight, default, .05f, parent: flap));
                for (int i = 0; i < 9; i++) b.Add(RoundedBox(.05f, .03f, .035f, .008f, 1), V(.34f, .145f - .0035f * (i - 4) * (i - 4), -.24f + i * .06f), Palette.Steel, smoothness: .8f, metallic: .8f, parent: flap).XRay(Metal, 5);
                made = Hides(b, flap, V(0, 0, 115), Vector3.zero, V(0, .5f, -.25f), V(1.35f, .9f, -.2f), .75f, 1.25f, new Bounds(V(.35f, .6f, 0), V(3.2f, 1.6f, 2.9f)));
            }
            else made = Trick(b, TrinketKind.Squeeze);
            // Brown, chocolate, grey, white, pink, blue, green, and one that says it is a panda.
            return Varies(made, worn,
                (false, Looks(fur), new[] { Palette.Teddy, Palette.Coffee, Palette.Koala, Palette.Cloud, Palette.Icing, Palette.ShirtCloth, Palette.Bamboo, Palette.Paper }),
                (false, Looks(limbs), new[] { Palette.Teddy, Palette.Coffee, Palette.Koala, Palette.Cloud, Palette.Icing, Palette.ShirtCloth, Palette.Bamboo, Palette.Shadow }),
                (false, Looks(light), new[] { Palette.TeddyLight, Palette.Sand, Palette.Cloud, Palette.Sakura, Palette.Paper, Palette.Paper, Palette.Cream, Palette.Cloud }));
        }

        /// <summary>A parent for something that is printed on one thing only, whatever else is around.</summary>
        private static Transform Lone(PropBuilder b, GameObject thing)
        {
            Transform place = b.Pivot("Alone", Vector3.zero);
            thing.transform.SetParent(place, true);
            return place;
        }

        /// <summary>Nobody knows what all of them are for. What hangs beside them says more about the owner.</summary>
        public static PropBuilder Keys()
        {
            var b = new PropBuilder("Keys");
            b.Add(Ring(.035f, Ellipse(.44f, .44f), Ellipse(.36f, .36f)), V(0, .05f, .3f), Palette.Steel, smoothness: .8f, metallic: .9f).XRay(Metal, 12);
            Vector2[] key = { P(-.13f, .14f), P(-.07f, .22f), P(.07f, .22f), P(.13f, .14f), P(.13f, 0), P(.05f, -.07f), P(.05f, -.6f), P(-.01f, -.66f), P(-.05f, -.6f),
                P(-.05f, -.54f), P(-.1f, -.5f), P(-.05f, -.45f), P(-.05f, -.4f), P(-.12f, -.36f), P(-.05f, -.31f), P(-.05f, -.07f), P(-.13f, 0) };
            // They hang on the ring, each on its own.
            Transform[] hanging = Enumerable.Range(0, 5).Select(i => b.Pivot("Key", V(0, 0, .3f))).ToArray();
            var heads = new List<GameObject>();
            for (int i = 0; i < 5; i++)
            {
                Quaternion turn = Quaternion.Euler(0, new[] { -32, 0, 32, -60, 58 }[i], 0);
                float low = new[] { .03f, .065f, .1f, .135f, .135f }[i];
                if (i == 3)
                {
                    // For a door that must be very old, or a diary.
                    b.Add(Ring(.045f, Ellipse(.26f, .24f), Ellipse(.14f, .12f)), turn * V(0, 0, -.22f) + V(0, low, 0), Palette.PillAmber, turn.eulerAngles, .5f, .9f, parent: hanging[i]).XRay(Metal, 12);
                    b.Add(Cylinder(.032f, .5f, 12), turn * V(0, 0, -.57f) + V(0, low, 0), Palette.PillAmber, V(90, turn.eulerAngles.y, 0), .5f, .9f, parent: hanging[i]).XRay(Metal, 12);
                    foreach (float z in new[] { -.68f, -.78f }) b.Add(RoundedBox(.14f, .04f, .05f, .008f, 1), turn * V(.07f, 0, z) + V(0, low, 0), Palette.PillAmber, turn.eulerAngles, .5f, .9f, parent: hanging[i]).XRay(Metal, 12);
                    continue;
                }
                b.Add(Extrude(.035f, key), turn * V(0, 0, -.32f) + V(0, low, 0), i == 1 ? Palette.PillAmber : Palette.Steel, turn.eulerAngles, .8f, .9f, parent: hanging[i]).XRay(Metal, 12);
                // The ridge down the middle, and the number of somebody's locksmith.
                b.Add(RoundedBox(.022f, .012f, .42f, .004f, 1), turn * V(.012f, 0, -.66f) + V(0, low + .021f, 0), Palette.MachineTrim, turn.eulerAngles, .6f, .6f, parent: hanging[i]);
                if (i == 1 || i == 4) heads.Add(b.Add(RoundedBox(.3f, .06f, .26f, .025f), turn * V(0, 0, -.24f) + V(0, low, 0), Palette.ConsoleTeal, turn.eulerAngles, .3f, parent: hanging[i]).XRay(Other, 2));
                else b.Add(Cylinder(.035f, .012f, 12), turn * V(0, 0, -.18f) + V(0, low + .02f, 0), Palette.Shadow, smoothness: .2f, parent: hanging[i]);
            }

            // What hangs on the other side of the ring, from a shop where you can only buy such things.
            var painted = new List<GameObject>();
            Transform charms = b.Pivot("Charms", V(.05f, .05f, .7f));
            GameObject Charm(string name, System.Action<Transform> make)
            {
                Transform place = b.Pivot(name, Vector3.zero, charms);
                place.localRotation = Quaternion.Euler(0, 10, 0);
                make(place);
                return place.gameObject;
            }
            void Link(Transform at, float from = -.2f) => b.Add(Ring(.02f, Ellipse(.07f, .14f, 16), Ellipse(.04f, .1f, 16)), V(0, 0, from), Palette.Steel, default, .8f, .9f, parent: at).XRay(Metal, 8);
            GameObject[] all =
            {
                Charm("Aeroplane", at =>
                {
                    Vector2[] half = { P(.0f, .22f), P(.03f, .17f), P(.036f, .06f), P(.2f, -.03f), P(.2f, -.075f), P(.036f, -.035f), P(.026f, -.13f), P(.085f, -.17f), P(.085f, -.205f), P(0, -.185f) };
                    painted.Add(b.Add(Extrude(.06f, half.Concat(half.Skip(1).Take(8).Reverse().Select(p => P(-p.x, p.y))).ToArray()), Vector3.zero, Palette.ConsoleCoral, smoothness: .5f, parent: at).XRay(Other, 5));
                }),
                Charm("Duck", at =>
                {
                    Link(at);
                    b.Add(Capsule(.15f, .36f, 20), V(0, .1f, .02f), Palette.ConsoleYellow, FaceUp, .5f, parent: at).XRay(Other, 1.5f);
                    b.Add(Capsule(.11f, .22f, 20), V(0, .24f, .12f), Palette.ConsoleYellow, smoothness: .5f, parent: at).XRay(Other, 1.5f);
                    b.Add(Extrude(.03f, Ellipse(.12f, .12f, 14)), V(0, .22f, .24f), Palette.ToyOrange, smoothness: .5f, parent: at);
                    b.Add(Extrude(.05f, P(-.06f, 0), P(.06f, 0), P(0, -.1f)), V(0, .17f, -.14f), Palette.ConsoleYellow, V(20, 0, 0), .5f, parent: at);
                    foreach (int side in new[] { -1, 1 })
                    {
                        b.Add(Capsule(.02f, .04f, 10), V(side * .055f, .28f, .205f), Palette.Shadow, smoothness: .8f, parent: at);
                        b.Add(Capsule(.05f, .2f, 14), V(side * .14f, .12f, 0), Palette.ConsoleYellow, FaceUp, .5f, parent: at);
                    }
                }),
                Charm("Pompom", at =>
                {
                    Link(at);
                    painted.Add(b.Add(Capsule(.21f, .42f, 18), V(0, .15f, .08f), Palette.SlipperPink, smoothness: 0, parent: at).XRay(Organic, .8f));
                    // Fluffy, in the sense that it gets into everything.
                    for (int i = 0; i < 46; i++)
                    {
                        float up = 1 - 2 * (i + .5f) / 46, round = Mathf.Sqrt(1 - up * up), a = i * 2.39996f;
                        Vector3 way = V(Mathf.Cos(a) * round, up, Mathf.Sin(a) * round);
                        painted.Add(b.Add(Capsule(.034f, .12f, 6), V(0, .15f, .08f) + way * .2f, Palette.SlipperPink, Quaternion.FromToRotation(Vector3.up, way).eulerAngles, 0, parent: at));
                    }
                }),
                Charm("Tag", at =>
                {
                    Link(at);
                    painted.Add(b.Add(Extrude(.045f, RoundedRect(.34f, .46f, .05f)), V(0, 0, .1f), Palette.ConsoleTeal, smoothness: .4f, parent: at).XRay(Other, 2));
                    b.Glue(Extrude(.006f, RoundedRect(.28f, .28f, .02f)), V(0, .1f, .12f), Palette.Paper, smoothness: .2f, parent: at);
                    b.Print("NOT\nMY\nKEYS", V(0, .12f, .12f), P(.26f, .26f), .9f, Palette.Shadow, FaceUp, at);
                }),
                Charm("Hotel", at =>
                {
                    Link(at);
                    b.Add(Extrude(.06f, Ellipse(.36f, .56f)), V(0, .01f, .14f), Palette.PillAmber, smoothness: .7f, metallic: .9f, parent: at).XRay(Metal, 9);
                    b.Print("ROOM\n404\n<size=45%>not found</size>", V(0, .1f, .14f), P(.27f, .36f), 1, Palette.Wood, FaceUp, at);
                }),
                Charm("Die", at =>
                {
                    Link(at);
                    b.Add(RoundedBox(.28f, .28f, .28f, .04f), V(0, .11f, .07f), Palette.Paper, smoothness: .5f, parent: at).XRay(Other, 3);
                    // A six on every side that you can see. It was cheap.
                    for (int i = 0; i < 6; i++)
                    {
                        float x = (i % 2 - .5f) * .13f, z = (i / 2 - 1) * .075f;
                        b.Add(Cylinder(.022f, .012f, 12), V(x, .25f, .07f + z), Palette.Shadow, parent: at);
                        b.Add(Cylinder(.022f, .012f, 12), V(z, .11f + x, .21f), Palette.Shadow, FaceUp, parent: at);
                        b.Add(Cylinder(.022f, .012f, 12), V(.14f, .11f + x, .07f + z), Palette.Shadow, V(0, 0, 90), parent: at);
                        b.Add(Cylinder(.022f, .012f, 12), V(-.14f, .11f + x, .07f + z), Palette.Shadow, V(0, 0, 90), parent: at);
                    }
                }),
                Charm("Heart", at =>
                {
                    Link(at);
                    painted.Add(b.Add(Extrude(.07f, Heart(.36f).Select(p => -p).ToArray()), V(0, .01f, .1f), Palette.SodaRed, smoothness: .8f, metallic: .3f, parent: at).XRay(Metal, 6));
                }),
                Charm("Opener", at =>
                {
                    Link(at);
                    b.Add(Ring(.04f, Ellipse(.28f, .26f), Ellipse(.17f, .14f)), V(0, 0, .32f), Palette.Steel, smoothness: .8f, metallic: .9f, parent: at).XRay(Metal, 10);
                    painted.Add(b.Add(RoundedBox(.15f, .06f, .36f, .025f), V(0, 0, .05f), Palette.ConsoleCoral, smoothness: .5f, parent: at).XRay(Metal, 6));
                }),
                Charm("Car", at =>
                {
                    Link(at);
                    b.Add(RoundedBox(.3f, .1f, .5f, .045f), V(0, .02f, .1f), Palette.Shadow, smoothness: .5f, parent: at).XRay(Other, 4);
                    for (int i = 0; i < 3; i++) b.Add(RoundedBox(.16f, .02f, .08f, .01f), V(0, .073f, -.02f + i * .11f), i == 2 ? Palette.SodaRed : Palette.MachineTrim, smoothness: .3f, parent: at);
                    b.Hidden(RoundedBox(.2f, .03f, .3f, .01f, 1), V(0, .02f, .1f), default, at).XRay(Metal, 5);
                }),
                Charm("Bear", at =>
                {
                    // Too small to hide anything in, so nobody asks.
                    Link(at);
                    b.Add(Capsule(.13f, .27f, 18), V(0, .1f, .02f), Palette.Teddy, FaceUp, .05f, parent: at).XRay(Organic, .8f);
                    b.Add(Capsule(.13f, .26f, 18), V(0, .11f, .22f), Palette.Teddy, FaceUp, .05f, parent: at).XRay(Organic, .8f);
                    b.Add(Capsule(.055f, .11f, 12), V(0, .22f, .2f), Palette.TeddyLight, smoothness: .05f, parent: at);
                    b.Add(Capsule(.02f, .04f, 8), V(0, .275f, .21f), Palette.Shadow, smoothness: .6f, parent: at);
                    foreach (int side in new[] { -1, 1 })
                    {
                        b.Add(Capsule(.05f, .1f, 12), V(side * .1f, .11f, .33f), Palette.Teddy, smoothness: .05f, parent: at);
                        b.Add(Capsule(.016f, .032f, 8), V(side * .05f, .225f, .26f), Palette.Shadow, smoothness: .8f, parent: at);
                        b.Add(Capsule(.05f, .17f, 12), V(side * .13f, .1f, .07f), Palette.Teddy, V(90, side * 50, 0), .05f, parent: at);
                        b.Add(Capsule(.055f, .17f, 12), V(side * .08f, .08f, -.12f), Palette.Teddy, V(90, side * -18, 0), .05f, parent: at);
                    }
                })
            };
            GameObject Key(int i) => hanging[i].gameObject;
            return Varies(Trick(b, TrinketKind.Swing, b.Root.transform, hanging),
                new[] { (.06f, all), (.15f, new[] { Key(0) }), (.25f, new[] { Key(2) }), (.65f, new[] { Key(3) }), (.5f, new[] { Key(4) }) },
                (true, Looks(painted), new[] { Palette.ConsoleCoral, Palette.ConsoleTeal, Palette.SlipperPink, Palette.ConsoleYellow, Palette.RoyalBlue, Palette.ToyGreen, Palette.Lavender }),
                (true, Looks(heads), new[] { Palette.ConsoleTeal, Palette.SodaRed, Palette.Shadow, Palette.ToyGreen, Palette.ToyOrange, Palette.Lavender }));
        }

        public static PropBuilder Headphones()
        {
            var b = new PropBuilder("Headphones");
            b.Add(Extrude(.2f, Arch(1.62f, 1.05f, .1f, 24)), V(0, .3f, -.05f), Palette.Shadow, smoothness: .4f).XRay(Other, 2.5f);
            b.Hidden(Extrude(.12f, Arch(1.56f, 1.02f, .03f, 24)), V(0, .3f, -.05f)).XRay(Metal, 6);
            foreach (int side in new[] { -1, 1 })
            {
                b.Add(Cylinder(.3f, .16f, 26), V(side * .78f, .31f, -.3f), Palette.ConsoleCoral, V(0, 0, 90), .6f).XRay(Other, 1.5f);
                b.Add(Cylinder(.28f, .14f, 26), V(side * .66f, .31f, -.3f), Palette.Shadow, V(0, 0, 90), .1f).XRay(Organic, 1);
                b.Hidden(Cylinder(.14f, .08f, 18), V(side * .74f, .31f, -.3f), V(0, 0, 90)).XRay(Metal, 5);
            }
            return Trick(b, TrinketKind.Music);
        }

        public static PropBuilder Camera()
        {
            var b = new PropBuilder("Camera");
            b.Add(RoundedBox(1.3f, .5f, .85f, .08f), V(0, .27f, -.1f), Palette.Shadow, smoothness: .3f).XRay(Other, 1.4f);
            b.Add(RoundedBox(1.32f, .502f, .18f, .06f), V(0, .277f, .26f), Palette.Steel, smoothness: .6f, metallic: .5f);
            b.Add(RoundedBox(.42f, .4f, .2f, .06f), V(0, .27f, .4f), Palette.Steel, smoothness: .6f, metallic: .5f).XRay(Other, 2);
            // A barrel with a ring to focus with, and the glass some way down in it.
            b.Add(Lathe(40, false, P(0, -.25f), P(.33f, -.25f), P(.33f, .2f), P(.31f, .25f), P(.27f, .25f), P(.22f, .13f), P(0, .13f)), V(0, .72f, -.12f), Palette.Shadow, smoothness: .5f).XRay(Metal, 1.2f);
            b.Hidden(Cylinder(.24f, .32f, 30), V(0, .66f, -.12f)).XRay(Metal, -.8f);
            b.Add(Lathe(40, true, P(0, 0), P(.222f, 0), P(.17f, .035f), P(.09f, .055f), P(0, .06f)), V(0, .851f, -.12f), Palette.NightSky, smoothness: .98f);
            b.Add(Ring(.1f, Enumerable.Range(0, 120).Select(i => i * Mathf.PI / 60).Select((a, i) => P(Mathf.Cos(a), Mathf.Sin(a)) * (i % 3 == 0 ? .345f : .355f)).ToArray(), Ellipse(.64f, .64f, 120)), V(0, .74f, -.12f), Palette.Gunmetal, smoothness: .2f);
            b.Add(Ring(.012f, Ellipse(.655f, .655f, 40), Ellipse(.57f, .57f, 40)), V(0, .967f, -.12f), Palette.Steel, smoothness: .8f, metallic: .8f);
            b.Add(Cylinder(.08f, .08f, 18), V(-.45f, .27f, .38f), Palette.ConsoleCoral, FaceUp, .6f);
            b.Hidden(RoundedBox(.26f, .36f, .56f, .02f), V(.46f, .27f, -.18f)).XRay(Organic, 4);
            b.Hidden(RoundedBox(.75f, .05f, .55f, .01f, 1), V(-.16f, .14f, -.12f)).XRay(Metal, 5);
            b.Print("CANNOT", V(-.49f, .531f, .02f), new Vector2(.27f, .12f), .7f, Palette.Paper, FaceUp);
            GameObject display = Display(b, 1.05f, .686f, V(0, .012f, -.1f), Quaternion.LookRotation(Vector3.up, Vector3.forward), null);
            Playable(b, DeviceKind.Camera, display, P(720, 470), V(1.3f, .5f, .9f));
            var data = new UnityEditor.SerializedObject(b.Root.GetComponent<Device>());
            data.FindProperty("backwards").boolValue = true;
            data.ApplyModifiedPropertiesWithoutUndo();
            return b;
        }

        /// <summary>On the screen it is a pistol. That is the whole joke, and the whole job.</summary>
        public static PropBuilder HairDryer()
        {
            var b = new PropBuilder("HairDryer");
            const float y = .32f;
            b.Add(Lathe(26, false, P(0, -.95f), P(.24f, -.95f), P(.22f, -.4f), P(.32f, .1f), P(.32f, .5f), P(.24f, .62f), P(0, .62f)), V(0, y, .42f), Palette.SlipperPink, V(0, 0, -90), .6f).XRay(Other, 1.1f);
            b.Add(RoundedBox(.34f, .32f, 1.05f, .12f), V(.3f, y, -.25f), Palette.SlipperPink, V(0, -10, 0), .6f).XRay(Other, 1.1f);
            b.Add(Lathe(26, false, P(.2f, -.03f), P(.25f, -.03f), P(.25f, .05f), P(.2f, .05f)), V(-.94f, y, .42f), Palette.Shadow, V(0, 0, -90), .4f).XRay(Metal, 3);
            b.Add(RoundedBox(.1f, .06f, .3f, .02f), V(.14f, y + .15f, -.1f), Palette.Paper, V(0, -10, 0), .5f);
            b.Hidden(Cylinder(.17f, .4f, 18), V(.34f, y, .42f), V(0, 0, 90)).XRay(Metal, 4);
            for (int i = 0; i < 7; i++)
                b.Hidden(Ring(.03f, Ellipse(.34f, .34f, 16), Ellipse(.24f, .24f, 16)), V(-.7f + i * .11f, y, .42f), V(0, 0, 82)).XRay(Metal, 6);
            b.Hidden(RoundedBox(.1f, .06f, .8f, .02f), V(.32f, y, -.3f), V(0, -10, 0)).XRay(Metal, 5);
            Transform[] parts = b.Root.transform.Cast<Transform>().ToArray();
            Transform moving = b.Pivot("Moving", Vector3.zero), nozzle = b.Pivot("Air", V(-1, y, .42f));
            foreach (Transform part in parts) part.SetParent(moving, true);
            Transform[] puffs = Enumerable.Range(0, 9).Select(_ => b.Add(Capsule(.11f, .22f, 12), Vector3.zero, Palette.Cloud, smoothness: .1f, parent: nozzle).transform).ToArray();
            return Trick(b, TrinketKind.Blower, moving, puffs);
        }

        public static PropBuilder SnowGlobe()
        {
            var b = new PropBuilder("SnowGlobe");
            b.Add(Cylinder(.48f, .3f, 30), V(0, .15f, 0), Palette.Wood, smoothness: .5f).XRay(Organic, 1.5f);
            b.Add(Lathe(40, false, P(.4f, .1f), P(.492f, .1f), P(.492f, .17f), P(.4f, .17f)), Vector3.zero, Palette.PillAmber, smoothness: .7f, metallic: .6f);
            b.Hidden(Capsule(.48f, .96f, 30), V(0, .74f, 0)).XRay(Liquid, 1.6f);
            // An airport in winter: a tower, a terminal, and an aeroplane that is not going anywhere.
            b.Add(Lathe(36, true, P(0, .29f), P(.34f, .29f), P(.335f, .35f), P(.2f, .405f), P(0, .42f)), Vector3.zero, Palette.Cloud, smoothness: .1f);
            b.Add(Lathe(20, false, P(0, .38f), P(.075f, .38f), P(.055f, .8f), P(0, .8f)), V(.1f, 0, .1f), Palette.Passenger, smoothness: .2f).XRay(Other, 4);
            b.Add(Lathe(20, false, P(0, .78f), P(.07f, .78f), P(.12f, .9f), P(0, .9f)), V(.1f, 0, .1f), Palette.NightSky, smoothness: .9f).XRay(Other, 4);
            b.Add(Lathe(20, true, P(0, .9f), P(.14f, .9f), P(.13f, .93f), P(0, .97f)), V(.1f, 0, .1f), Palette.ConsoleCoral, smoothness: .3f);
            b.Add(RoundedBox(.34f, .16f, .16f, .03f), V(-.1f, .46f, .1f), Palette.ConsoleYellow, smoothness: .2f).XRay(Other, 3);
            b.Add(RoundedBox(.36f, .04f, .18f, .02f), V(-.1f, .55f, .1f), Palette.Cloud, smoothness: .1f);
            for (int i = 0; i < 4; i++) b.Add(RoundedBox(.05f, .06f, .012f, .004f, 1), V(-.22f + i * .075f, .48f, .018f), Palette.NightSky, smoothness: .8f);
            b.Add(Capsule(.035f, .3f, 14), V(-.02f, .44f, -.15f), Palette.Paper, V(0, 0, 90), .5f);
            b.Add(Extrude(.014f, P(-.02f, 0), P(.03f, -.13f), P(.07f, -.13f), P(.05f, 0), P(.07f, .13f), P(.03f, .13f)), V(-.03f, .435f, -.15f), Palette.Paper, smoothness: .5f);
            b.Add(Extrude(.014f, P(0, 0), P(.07f, 0), P(.085f, .09f), P(.05f, .09f)), V(.05f, .455f, -.15f), Palette.ConsoleCoral, FaceDown, .5f);
            b.Add(Capsule(.52f, 1.04f, 40), V(0, .74f, 0), Palette.Glass, smoothness: .97f).XRay(Other, .7f).GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            Transform snow = b.Pivot("Snow", V(0, .74f, 0));
            // Lies on the ground until somebody shakes it.
            Transform[] flakes = Enumerable.Range(0, 34).Select(i =>
            {
                float out_ = .08f + .24f * Mathf.Sqrt(i / 34f);
                return b.Add(Capsule(.014f, .028f, 6), Quaternion.Euler(0, i * 137.5f, 0) * V(0, 0, out_) + V(0, -.325f - out_ * out_ * .55f, 0), Palette.Paper, smoothness: .3f, parent: snow).transform;
            }).ToArray();
            // Packed lying down, so that there is something to see from above.
            Transform lying = Together(b, "Lying");
            lying.localRotation = Quaternion.Euler(90, 0, 0);
            lying.localPosition = V(0, .52f, -.6f);
            return Trick(b, TrinketKind.Snow, snow, flakes).After(3, Effect.Snow);
        }

        public static PropBuilder NotAPistol()
        {
            PropBuilder b = Pistol("NotAPistol");
            Transform note = b.Pivot("Note", V(-.72f, .297f, .1f));
            b.Add(RoundedBox(1.15f, .012f, .82f, .005f, 1), V(.57f, .005f, 0), Palette.Banana, V(0, -7, 0), .1f, parent: note);
            b.Print("1. HIDE THIS\n2. ACT NORMAL\n3. REMOVE NOTE", V(.57f, .016f, 0), new Vector2(1.02f, .7f), 1.6f, Palette.Shadow, V(90, -7, 0), note);
            return Trick(b, TrinketKind.Cover, note, opens: 118);
        }
    }
}
