using System.Linq;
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
            b.Text("SLAMSMUG", V(0, -.025f, -.2f), new Vector2(.48f, .12f), .8f, Palette.Paper, FaceDown);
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

        public static PropBuilder Jeans()
        {
            var b = new PropBuilder("Jeans");
            for (int layer = 0; layer < 2; layer++)
                b.Add(RoundedBox(1.7f - layer * .08f, .17f, 2.5f - layer * .06f, .07f), V(layer * .03f, .09f + layer * .16f, 0), Palette.Denim, smoothness: .05f).XRay(Other, .9f);
            b.Add(RoundedBox(1.62f, .19f, .2f, .05f), V(.03f, .26f, 1.12f), Palette.Denim, smoothness: .1f).XRay(Other, 1.2f);
            b.Add(Extrude(.03f, P(-.45f, .4f), P(.3f, .4f), P(.3f, -.25f), P(-.07f, -.45f), P(-.45f, -.25f)), V(.1f, .345f, .35f), Palette.Denim, smoothness: .05f).XRay(Other, 3);
            foreach (float z in new[] { .77f, .7f })
                b.Add(RoundedBox(.72f, .01f, .02f, .004f, 1), V(.03f, .362f, z - .05f), Palette.PillAmber);
            foreach (float x in new[] { -.42f, .48f })
                b.Add(Cylinder(.035f, .03f, 12), V(x * .9f, .365f, .7f), Palette.PillAmber, smoothness: .7f, metallic: .7f).XRay(Metal, 14);
            b.Add(Cylinder(.08f, .04f, 18), V(-.6f, .36f, 1.12f), Palette.PillAmber, smoothness: .7f, metallic: .7f).XRay(Metal, 14);
            b.Hidden(RoundedBox(.05f, .04f, .75f, .01f, 1), V(-.6f, .3f, .62f)).XRay(Metal, 9);
            return b;
        }

        public static PropBuilder Socks()
        {
            var b = new PropBuilder("Socks");
            Vector2[] sock = { P(-.24f, .75f), P(.2f, .75f), P(.2f, 0), P(.36f, -.18f), P(.78f, -.3f), P(.84f, -.52f), P(.7f, -.66f), P(.05f, -.62f), P(-.2f, -.42f), P(-.26f, -.1f) };
            for (int i = 0; i < 2; i++)
            {
                Vector3 at = V(-.32f + i * .3f, .06f + i * .1f, i * .06f), turn = V(0, i * 9, 0);
                b.Add(Extrude(.11f, sock), at, Palette.ConsoleTeal, turn, .05f).XRay(Other, 1.6f);
                foreach (float z in new[] { .6f, .4f, .2f })
                    b.Add(RoundedBox(.47f, .12f, .08f, .01f, 1), at + Quaternion.Euler(turn) * V(-.02f, .003f, z), Palette.ToyOrange, turn, .05f);
            }
            return b.Dye(Palette.ConsoleTeal);
        }

        public static PropBuilder Underpants()
        {
            var b = new PropBuilder("Underpants");
            b.Add(Extrude(.1f, P(-.85f, .55f), P(.85f, .55f), P(.88f, .1f), P(.5f, -.05f), P(.24f, -.6f), P(-.24f, -.6f), P(-.5f, -.05f), P(-.88f, .1f)),
                V(0, .06f, 0), Palette.Paper, smoothness: .05f).XRay(Other, 1.4f);
            b.Add(RoundedBox(1.74f, .13f, .16f, .03f), V(0, .065f, .5f), Palette.ConsoleCoral, smoothness: .1f).XRay(Other, 2.5f);
            // Hearts, made of two dots and a corner.
            foreach (Vector2 at in new[] { P(-.5f, .2f), P(0, .25f), P(.5f, .2f), P(-.2f, -.1f), P(.22f, -.08f), P(0, -.4f) })
            {
                foreach (int side in new[] { -1, 1 }) b.Add(Cylinder(.05f, .02f, 14), V(at.x + side * .038f, .112f, at.y + .02f), Palette.ConsoleCoral, smoothness: .1f);
                b.Add(Extrude(.02f, P(-.082f, 0), P(.082f, 0), P(0, -.11f)), V(at.x, .112f, at.y), Palette.ConsoleCoral, smoothness: .1f);
            }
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
            return b;
        }

        public static PropBuilder Toothpaste()
        {
            var b = new PropBuilder("Toothpaste");
            b.Add(RoundedBox(.42f, .26f, 1.1f, .1f), V(0, .14f, .05f), Palette.Paper, smoothness: .6f).XRay(Other, 1);
            b.Add(RoundedBox(.52f, .05f, .12f, .02f), V(0, .14f, .62f), Palette.Paper, smoothness: .6f).XRay(Other, 4);
            b.Hidden(RoundedBox(.36f, .2f, .92f, .09f), V(0, .14f, .02f)).XRay(Liquid, 1.6f);
            b.Add(Cylinder(.12f, .2f, 20), V(0, .14f, -.6f), Palette.ConsoleCoral, FaceUp, .6f).XRay(Other, 4);
            b.Add(RoundedBox(.43f, .27f, .1f, .1f), V(0, .14f, -.32f), Palette.ConsoleCoral, smoothness: .6f);
            b.Text("COALGATE\n75 ml", V(0, .275f, .1f), new Vector2(.32f, .4f), .8f, Palette.Sign, FaceUp);
            return b;
        }

        public static PropBuilder Shampoo()
        {
            var b = new PropBuilder("Shampoo");
            b.Add(RoundedBox(.86f, .52f, 1.6f, .2f, 5), V(0, .27f, -.1f), Palette.Umbrella, smoothness: .7f).XRay(Other, .9f);
            b.Hidden(RoundedBox(.78f, .44f, 1.34f, .18f, 5), V(0, .27f, -.18f)).XRay(Liquid, 1.7f);
            b.Add(Cylinder(.2f, .3f, 24), V(0, .27f, .82f), Palette.Paper, FaceUp, .6f).XRay(Other, 3);
            b.Add(Extrude(.01f, RoundedRect(.62f, .9f, .08f)), V(0, .532f, -.12f), Palette.Paper, smoothness: .4f);
            b.Text("BALD & SHOULDERS\n250 ml", V(0, .541f, -.12f), new Vector2(.54f, .7f), 1.1f, Palette.Umbrella, FaceUp);
            return b;
        }

        public static PropBuilder WaterBottle()
        {
            var b = new PropBuilder("WaterBottle");
            Vector2[] outline = { P(0, -1.05f), P(.27f, -1.05f), P(.33f, -.98f), P(.33f, .4f), P(.12f, .78f), P(.12f, .92f), P(0, .92f) };
            Vector3 middle = V(0, .34f, 0);
            b.Add(Lathe(28, false, outline), middle, Palette.Water, FaceUp, .9f).XRay(Other, .6f);
            b.Hidden(Lathe(28, false, outline.Select(p => P(p.x * .94f, Mathf.Clamp(p.y, -1.02f, .5f))).ToArray()), middle, FaceUp).XRay(Liquid, 2);
            b.Add(Cylinder(.15f, .2f, 20), V(0, .34f, .98f), Palette.MetalLamp, FaceUp, .5f).XRay(Other, 4);
            b.Add(Lathe(28, false, P(.325f, -.6f), P(.34f, -.6f), P(.34f, .05f), P(.325f, .05f)), middle, Palette.Paper, FaceUp, .4f);
            b.Text("STILL WATER\n0.5 l", V(0, .685f, -.28f), new Vector2(.4f, .5f), 1, Palette.MetalLamp, FaceUp);
            return b;
        }

        public static PropBuilder Lipstick()
        {
            var b = new PropBuilder("Lipstick");
            Vector3 middle = V(0, .12f, 0);
            b.Add(Cylinder(.12f, .42f, 22), middle + V(0, 0, -.2f), Palette.Shadow, FaceUp, .8f).XRay(Metal, 3.5f);
            b.Add(Cylinder(.1f, .16f, 22), middle + V(0, 0, .08f), Palette.PillAmber, FaceUp, .8f, .8f).XRay(Metal, 5);
            b.Add(Lathe(20, true, P(0, 0), P(.08f, 0), P(.08f, .14f), P(.05f, .25f), P(0, .28f)), middle + V(0, 0, .14f), Palette.SodaRed, FaceUp, .6f).XRay(Organic, 7);
            return b;
        }

        public static PropBuilder TeddyBear()
        {
            var b = new PropBuilder("TeddyBear");
            GameObject Ball(float radius, Vector3 at, Color colour, float stretch = 1) => b.Add(Capsule(radius, radius * 2 * stretch, 24), at, colour, FaceUp, .05f);
            Ball(.52f, V(0, .52f, -.25f), Palette.Teddy, 1.15f).XRay(Organic, .7f);
            Ball(.34f, V(0, .78f, -.25f), Palette.TeddyLight, 1.1f);
            Ball(.45f, V(0, .5f, .62f), Palette.Teddy).XRay(Organic, .7f);
            Ball(.2f, V(0, .88f, .54f), Palette.TeddyLight);
            Ball(.065f, V(0, 1.07f, .58f), Palette.Shadow).XRay(Other, 8);
            foreach (int side in new[] { -1, 1 })
            {
                Ball(.17f, V(side * .36f, .5f, .98f), Palette.Teddy).XRay(Organic, .7f);
                Ball(.1f, V(side * .36f, .62f, .99f), Palette.TeddyLight);
                Ball(.055f, V(side * .17f, .89f, .72f), Palette.Shadow).XRay(Other, 8);
                b.Add(Capsule(.18f, .75f), V(side * .6f, .5f, .05f), Palette.Teddy, V(90, side * 55, 0), .05f).XRay(Organic, .7f);
                b.Add(Capsule(.22f, .8f), V(side * .34f, .42f, -.92f), Palette.Teddy, V(90, side * -18, 0), .05f).XRay(Organic, .7f);
            }
            b.Add(RoundedBox(.4f, .08f, .16f, .04f), V(0, .92f, .24f), Palette.ConsoleCoral, smoothness: .3f).XRay(Other, 2);
            return Gadget(b, GadgetKind.Squeeze);
        }

        public static PropBuilder Keys()
        {
            var b = new PropBuilder("Keys");
            b.Add(Ring(.035f, Ellipse(.44f, .44f), Ellipse(.36f, .36f)), V(0, .05f, .3f), Palette.Steel, smoothness: .8f, metallic: .9f).XRay(Metal, 12);
            Vector2[] key = { P(-.13f, .14f), P(-.07f, .22f), P(.07f, .22f), P(.13f, .14f), P(.13f, 0), P(.05f, -.07f), P(.05f, -.6f), P(-.01f, -.66f), P(-.05f, -.6f),
                P(-.05f, -.54f), P(-.1f, -.5f), P(-.05f, -.45f), P(-.05f, -.4f), P(-.12f, -.36f), P(-.05f, -.31f), P(-.05f, -.07f), P(-.13f, 0) };
            for (int i = 0; i < 3; i++)
                b.Add(Extrude(.035f, key), Quaternion.Euler(0, -32 + i * 32, 0) * V(0, 0, -.32f) + V(0, .03f + i * .035f, .3f), i == 1 ? Palette.PillAmber : Palette.Steel,
                    V(0, -32 + i * 32, 0), .8f, .9f).XRay(Metal, 12);
            b.Add(Extrude(.06f, RoundedRect(.34f, .34f, .1f)), V(.05f, .05f, .66f), Palette.ConsoleCoral, smoothness: .5f).XRay(Other, 5);
            b.Text("NOT\nMINE", V(.05f, .085f, .66f), new Vector2(.3f, .3f), .8f, Palette.Paper, FaceUp);
            return b;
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
            return Gadget(b, GadgetKind.Music);
        }

        public static PropBuilder Camera()
        {
            var b = new PropBuilder("Camera");
            b.Add(RoundedBox(1.3f, .5f, .85f, .08f), V(0, .27f, -.1f), Palette.Shadow, smoothness: .3f).XRay(Other, 1.4f);
            b.Add(RoundedBox(1.32f, .52f, .18f, .06f), V(0, .27f, .26f), Palette.Steel, smoothness: .6f, metallic: .5f);
            b.Add(RoundedBox(.42f, .4f, .2f, .06f), V(0, .27f, .4f), Palette.Steel, smoothness: .6f, metallic: .5f).XRay(Other, 2);
            b.Add(Cylinder(.33f, .5f, 30), V(0, .72f, -.12f), Palette.Shadow, smoothness: .5f).XRay(Metal, 1.2f);
            b.Hidden(Cylinder(.24f, .46f, 30), V(0, .72f, -.12f)).XRay(Metal, -.8f);
            b.Add(Cylinder(.25f, .02f, 30), V(0, .97f, -.12f), Palette.MetalLamp, smoothness: .98f);
            b.Add(Cylinder(.08f, .08f, 18), V(-.45f, .27f, .38f), Palette.ConsoleCoral, FaceUp, .6f);
            b.Hidden(RoundedBox(.26f, .36f, .56f, .02f), V(.46f, .27f, -.18f)).XRay(Organic, 4);
            b.Hidden(RoundedBox(.75f, .05f, .55f, .01f, 1), V(-.16f, .14f, -.12f)).XRay(Metal, 5);
            b.Text("CANNOT", V(-.49f, .531f, .02f), new Vector2(.27f, .12f), .7f, Palette.Paper, FaceUp);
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
            return Gadget(b, GadgetKind.Blower, moving, puffs);
        }

        public static PropBuilder Umbrella()
        {
            var b = new PropBuilder("Umbrella");
            const float y = .2f;
            b.Add(Lathe(10, false, P(0, -1), P(.06f, -1), P(.19f, .75f), P(.12f, .85f), P(0, .85f)), V(-.25f, y, 0), Palette.Umbrella, V(0, 0, -90), .2f).XRay(Other, 1.5f);
            b.Add(Lathe(14, false, P(.15f, 0), P(.19f, 0), P(.19f, .1f), P(.15f, .1f)), V(.2f, y, 0), Palette.ConsoleCoral, V(0, 0, -90), .2f);
            b.Add(Cylinder(.035f, 2.7f, 12), V(-.1f, y, 0), Palette.Steel, V(0, 0, 90), .8f, .8f).XRay(Metal, 10);
            for (int i = 0; i < 6; i++)
                b.Hidden(Cylinder(.012f, 1.7f, 6), V(-.3f, y, 0) + Quaternion.Euler(i * 60, 0, 0) * V(0, .09f, 0), V(0, 0, 90)).XRay(Metal, 18);
            b.Add(Extrude(.12f, Arch(.42f, .24f, .11f)), V(1.24f, y, -.155f), Palette.Wood, V(0, 90, 0), .5f).XRay(Organic, 4);
            return b;
        }

        public static PropBuilder SnowGlobe()
        {
            var b = new PropBuilder("SnowGlobe");
            b.Add(Cylinder(.48f, .3f, 30), V(0, .15f, 0), Palette.Wood, smoothness: .5f).XRay(Organic, 1.5f);
            b.Add(Capsule(.52f, 1.04f, 30), V(0, .74f, 0), Palette.Water, smoothness: .97f).XRay(Other, .7f);
            b.Hidden(Capsule(.48f, .96f, 30), V(0, .74f, 0)).XRay(Liquid, 1.6f);
            b.Hidden(Extrude(.34f, P(-.2f, -.2f), P(.2f, -.2f), P(.2f, .06f), P(0, .26f), P(-.2f, .06f)), V(0, .7f, 0)).XRay(Other, 4);
            Transform snow = b.Pivot("Snow", V(0, .74f, 0));
            for (int i = 0; i < 16; i++)
            {
                Vector3 way = Quaternion.Euler(i * 47 % 90 - 40, i * 137.5f, 0) * Vector3.forward;
                b.Add(Capsule(.035f, .07f, 8), way * .51f, Palette.Paper, smoothness: .3f, parent: snow);
            }
            b.Text("GREETINGS FROM GATE 9B", V(0, .15f, -.485f), new Vector2(.6f, .16f), .8f, Palette.Paper);
            return Gadget(b, GadgetKind.Snow, snow);
        }

        /// <summary>The oldest trick there is. It has never worked.</summary>
        public static PropBuilder Cake()
        {
            var b = new PropBuilder("Cake");
            b.Add(Cylinder(1.02f, .06f, 36), V(0, .03f, 0), Palette.Paper, smoothness: .5f).XRay(Organic, .8f);
            b.Add(Cylinder(.88f, .52f, 36), V(0, .32f, 0), Palette.Icing, smoothness: .4f).XRay(Organic, 1.1f);
            for (int i = 0; i < 10; i++)
            {
                Vector3 at = Quaternion.Euler(0, i * 36, 0) * V(0, .6f, .72f);
                b.Add(Capsule(.12f, .24f, 14), at, Palette.Paper, smoothness: .3f);
                if (i % 2 == 0) b.Add(Capsule(.08f, .16f, 12), at + V(0, .13f, 0), Palette.SodaRed, smoothness: .8f);
            }
            b.Text("NOTHING\nIN HERE", V(0, .585f, 0), new Vector2(.95f, .6f), 1.6f, Palette.SodaRed, FaceUp);
            b.Hidden(RoundedBox(.17f, .05f, 1.0f, .01f, 1), V(0, .3f, .2f), V(0, 28, 0)).XRay(Metal, 12);
            b.Hidden(RoundedBox(.13f, .13f, .46f, .05f), V(-.27f, .3f, -.3f), V(0, 28, 0)).XRay(Metal, 4);
            return b;
        }

        public static PropBuilder NotAPistol()
        {
            PropBuilder b = Pistol("NotAPistol");
            b.Add(RoundedBox(1.15f, .012f, .82f, .005f, 1), V(-.15f, .325f, .1f), Palette.Banana, V(0, -7, 0), .1f);
            b.Text("1. HIDE THIS\n2. ACT NORMAL\n3. REMOVE NOTE", V(-.15f, .336f, .1f), new Vector2(1.02f, .7f), 1.6f, Palette.Shadow, V(90, -7, 0));
            return b;
        }
    }
}
