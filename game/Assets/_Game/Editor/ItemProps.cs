using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Wayc.Game;
using static Wayc.Game.Shapes;
using static Wayc.Game.XRayMaterial;

namespace Wayc.EditorTools
{
    /// <summary>
    /// Placeholder items. One unit is a decimetre. Everything lies the way it would in a bag, resting on y = 0.
    /// What matters most is that each one has a silhouette and insides you can learn to recognise in the X-ray.
    /// </summary>
    internal static partial class ItemProps
    {
        private static Vector2 P(float x, float y) => new Vector2(x, y);
        private static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        public static PropBuilder Slippers()
        {
            var b = new PropBuilder("Slippers");
            foreach (int side in new[] { -1, 1 })
            {
                float x = side * .52f;
                Vector2[] sole = Enumerable.Range(0, 44).Select(i => i * Mathf.PI / 22).Select(a => P(Mathf.Sign(Mathf.Cos(a)) * Mathf.Pow(Mathf.Abs(Mathf.Cos(a)), .7f), Mathf.Sign(Mathf.Sin(a)) * Mathf.Pow(Mathf.Abs(Mathf.Sin(a)), .85f)))
                    .Select(p => P(p.x * (.4f + .055f * p.y - .05f * Mathf.Exp(-Mathf.Pow((p.y + .1f) * 3, 2))) + side * -.05f * p.y * p.y, p.y * 1.25f)).ToArray();
                b.Add(Extrude(.16f, sole), V(x, .08f, 0), Palette.Shadow, smoothness: .2f).XRay(Other, 2);
                b.Add(Extrude(.05f, sole.Select(p => p * .92f).ToArray()), V(x, .18f, 0), Palette.MachineTrim, smoothness: .1f).XRay(Other, 1);
                b.Add(Extrude(.95f, Arch(.98f, .4f, .06f)), V(x, .1f, .45f), Palette.SlipperPink, V(-90, 0, 0), .55f).XRay(Other, 1);
            }
            return Shoes(b, Palette.TeddyLight);
        }

        public static PropBuilder GameConsole()
        {
            var b = new PropBuilder("GameConsole");
            b.Add(RoundedBox(1.7f, .15f, 1.02f, .05f), V(0, .1f, 0), Palette.Shadow, smoothness: .5f).XRay(Other, 1.4f);
            b.Add(RoundedBox(1.5f, .02f, .84f, .01f, 1), V(0, .18f, 0), Palette.Gunmetal, smoothness: .95f);
            foreach (int side in new[] { -1, 1 })
            {
                Color colour = side < 0 ? Palette.ConsoleTeal : Palette.ConsoleCoral;
                b.Add(RoundedBox(.4f, .2f, 1.04f, .09f), V(side * 1.03f, .11f, 0), colour, smoothness: .5f).XRay(Other, 1.6f);
                float stick = side < 0 ? .24f : -.18f, buttons = side < 0 ? -.18f : .24f;
                b.Add(Cylinder(.1f, .12f, 18), V(side * 1.03f, .25f, stick), Palette.Shadow, smoothness: .3f).XRay(Other, 3);
                foreach (Vector2 at in new[] { P(-.09f, 0), P(.09f, 0), P(0, -.09f), P(0, .09f) })
                    b.Add(Cylinder(.04f, .05f, 12), V(side * 1.03f + at.x, .22f, buttons + at.y), Palette.Shadow, smoothness: .5f);
                b.Hidden(RoundedBox(.2f, .07f, .5f, .02f), V(side * 1.03f, .1f, -.1f)).XRay(Organic, 6);
                b.Hidden(Cylinder(.07f, .08f, 14), V(side * 1.03f, .12f, stick)).XRay(Metal, 7);
            }
            b.Hidden(RoundedBox(.8f, .08f, .6f, .02f), V(-.34f, .09f, -.08f)).XRay(Organic, 7);
            b.Hidden(RoundedBox(.62f, .04f, .7f, .01f, 1), V(.46f, .09f, 0)).XRay(Metal, 2.5f);
            b.Hidden(RoundedBox(.26f, .05f, .26f, .01f, 1), V(.46f, .09f, .1f)).XRay(Metal, 8);
            b.Hidden(Ring(.05f, Ellipse(.26f, .26f), Ellipse(.18f, .18f)), V(.46f, .09f, -.24f)).XRay(Metal, 6);
            return Playable(b, DeviceKind.Glitch, Display(b, 1.5f, .84f, V(0, .196f, 0), Quaternion.Euler(90, 0, 0), null), P(1000, 560), V(2.46f, .18f, 1.04f));
        }

        public static PropBuilder GameConsoleSlight()
        {
            var b = new PropBuilder("GameConsoleSlight");
            b.Add(RoundedBox(2f, .15f, .88f, .07f), V(0, .09f, 0), Palette.ConsoleYellow, smoothness: .45f).XRay(Other, 1.5f);
            b.Add(RoundedBox(1.2f, .02f, .7f, .01f, 1), V(0, .17f, 0), Palette.Gunmetal, smoothness: .95f);
            foreach (int side in new[] { -1, 1 })
            {
                float stick = side < 0 ? .2f : -.14f, buttons = side < 0 ? -.14f : .2f;
                b.Add(Cylinder(.085f, .1f, 18), V(side * .8f, .2f, stick), Palette.Paper, smoothness: .3f).XRay(Other, 3);
                b.Hidden(Cylinder(.06f, .07f, 14), V(side * .8f, .1f, stick)).XRay(Metal, 7);
                AddCross(b, V(side * .8f, .18f, buttons), .1f, Palette.Paper);
            }
            b.Hidden(RoundedBox(.66f, .07f, .5f, .02f), V(-.28f, .09f, -.06f)).XRay(Organic, 7);
            b.Hidden(RoundedBox(.5f, .04f, .58f, .01f, 1), V(.36f, .09f, 0)).XRay(Metal, 2.5f);
            b.Hidden(RoundedBox(.22f, .05f, .22f, .01f, 1), V(.36f, .09f, .08f)).XRay(Metal, 8);
            return Playable(b, DeviceKind.Glitch, Display(b, 1.2f, .7f, V(0, .186f, 0), Quaternion.Euler(90, 0, 0), null), P(960, 560), V(2, .17f, .88f));
        }

        /// <summary>Four batteries, one game, no light.</summary>
        public static PropBuilder BlameBoy()
        {
            var b = new PropBuilder("BlameBoy");
            b.Add(RoundedBox(.9f, .28f, 1.48f, .06f), V(0, .15f, 0), Palette.BrickGrey, smoothness: .3f).XRay(Other, 1.3f);
            b.Add(RoundedBox(.76f, .02f, .62f, .01f, 1), V(0, .295f, .34f), Palette.Gunmetal, smoothness: .5f);
            b.Add(RoundedBox(.48f, .02f, .44f, .01f, 1), V(0, .31f, .35f), Palette.PeaScreen, smoothness: .8f);
            b.Print("BLAME BOY", V(-.1f, .302f, -.04f), new Vector2(.6f, .1f), .6f, Palette.Sign, V(90, 0, 0));
            AddCross(b, V(-.24f, .3f, -.27f), .13f, Palette.Shadow);
            foreach (Vector2 at in new[] { P(.13f, -.32f), P(.32f, -.23f) })
                b.Add(Cylinder(.075f, .06f, 18), V(at.x, .31f, at.y), Palette.BrickButton, smoothness: .6f);
            foreach (float x in new[] { -.14f, .06f })
                b.Add(RoundedBox(.15f, .03f, .05f, .012f, 1), V(x, .295f, -.55f), Palette.MachineTrim, V(0, -25, 0));
            for (int i = 0; i < 4; i++)
            {
                b.Hidden(Cylinder(.07f, .5f, 14), V(-.27f + i * .18f, .11f, -.38f), V(90, 0, 0)).XRay(Metal, 5);
                b.Hidden(Cylinder(.03f, .56f, 10), V(-.27f + i * .18f, .11f, -.38f), V(90, 0, 0)).XRay(Metal, 5);
            }
            b.Hidden(RoundedBox(.6f, .05f, .55f, .01f, 1), V(0, .08f, .38f)).XRay(Metal, 2.5f);
            b.Hidden(RoundedBox(.2f, .06f, .2f, .01f, 1), V(.05f, .08f, .4f)).XRay(Metal, 8);
            return Playable(b, DeviceKind.BlameBoy, Display(b, .48f, .44f, V(0, .326f, .35f), Quaternion.Euler(90, 0, 0), null), P(480, 440), V(.9f, .3f, 1.48f));
        }

        /// <summary>One screen for the game and one for the screaming.</summary>
        public static PropBuilder DualScream()
        {
            var b = new PropBuilder("DualScream");
            foreach (int half in new[] { -1, 1 })
            {
                b.Add(RoundedBox(1.32f, .13f, .72f, .05f), V(0, .08f, half * .39f), Palette.Steel, smoothness: .5f).XRay(Other, 1.5f);
                b.Add(RoundedBox(.66f, .02f, .5f, .01f, 1), V(0, .148f, half * .39f), Palette.Shadow, smoothness: .95f);
                b.Hidden(RoundedBox(.62f, .03f, .46f, .01f, 1), V(0, .07f, half * .39f)).XRay(Metal, 2.5f);
            }
            b.Add(Cylinder(.06f, 1.1f, 16), V(0, .1f, 0), Palette.MachineTrim, V(0, 0, 90), .5f).XRay(Metal, 2);
            AddCross(b, V(-.49f, .15f, -.36f), .09f, Palette.Paper);
            foreach (Vector2 at in new[] { P(-.07f, 0), P(.07f, 0), P(0, -.07f), P(0, .07f) })
                b.Add(Cylinder(.032f, .04f, 12), V(.49f + at.x, .155f, -.36f + at.y), Palette.Paper, smoothness: .5f);
            foreach (int side in new[] { -1, 1 })
                b.Add(Cylinder(.05f, .02f, 14), V(side * .49f, .145f, .39f), Palette.Shadow, smoothness: .1f);
            b.Hidden(RoundedBox(.3f, .07f, .44f, .02f), V(.46f, .07f, -.39f)).XRay(Organic, 7);
            b.Hidden(RoundedBox(.2f, .05f, .2f, .01f, 1), V(-.45f, .07f, -.42f)).XRay(Metal, 8);
            return Playable(b, DeviceKind.DualScream, Display(b, .66f, 1.28f, V(0, .164f, 0), Quaternion.Euler(90, 0, 0), null, .22f), P(512, 993), V(1.32f, .14f, 1.5f));
        }

        private static void AddCross(PropBuilder b, Vector3 middle, float reach, Color colour)
        {
            b.Add(RoundedBox(reach * 2, .05f, reach * .66f, .015f, 1), middle, colour, smoothness: .4f);
            b.Add(RoundedBox(reach * .66f, .05f, reach * 2, .015f, 1), middle, colour, smoothness: .4f);
        }

        private static void Fill(UnityEditor.SerializedProperty list, params Object[] things)
        {
            list.arraySize = things.Length;
            for (int i = 0; i < things.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = things[i];
        }

        public static PropBuilder NailClippers()
        {
            var b = new PropBuilder("NailClippers");
            Vector2[] arm = { P(-.1f, -.36f), P(.1f, -.36f), P(.09f, .2f), P(.14f, .36f), P(-.14f, .36f), P(-.09f, .2f) };
            b.Add(Extrude(.03f, arm), V(0, .03f, 0), Palette.Steel, V(-3, 0, 0), .8f, .9f).XRay(Metal, 9);
            b.Add(Extrude(.03f, arm), V(0, .1f, 0), Palette.Steel, V(3, 0, 0), .8f, .9f).XRay(Metal, 9);
            Transform lever = b.Pivot("Lever", Vector3.zero);
            b.Add(Extrude(.03f, P(-.07f, -.4f), P(.07f, -.4f), P(.06f, .26f), P(-.06f, .26f)), V(0, .16f, 0), Palette.Steel, V(8, 0, 0), .8f, .9f, parent: lever).XRay(Metal, 7);
            b.Add(Cylinder(.035f, .2f, 12), V(0, .1f, .22f), Palette.Steel, default, .8f, .9f).XRay(Metal, 6);
            return Trick(b, TrinketKind.Click, lever, pushed: V(0, -.05f, 0));
        }

        public static PropBuilder ChefKnife()
        {
            var b = new PropBuilder("ChefKnife");
            b.Add(Extrude(.045f, P(-.45f, .2f), P(1.2f, .19f), P(1.5f, .13f), P(1.3f, 0), P(1f, -.12f), P(.5f, -.2f), P(-.35f, -.23f), P(-.45f, -.2f)),
                V(0, .1f, 0), Palette.Steel, default, .85f, .9f).XRay(Metal, 9);
            b.Add(RoundedBox(1.15f, .19f, .29f, .08f), V(-.97f, .1f, .04f), Palette.Wood, smoothness: .4f).XRay(Organic, 2);
            b.Hidden(Extrude(.045f, P(-.5f, .1f), P(.55f, .12f), P(.55f, -.08f), P(-.5f, -.06f)), V(-.97f, .1f, .03f)).XRay(Metal, 8);
            for (int i = 0; i < 3; i++)
                b.Add(Cylinder(.045f, .2f, 14), V(-1.32f + i * .34f, .1f, .04f), Palette.Steel, default, .8f, .9f).XRay(Metal, 7);
            return Trick(b, TrinketKind.Swing, b.Root.transform, new[] { Together(b) });
        }

        public static PropBuilder Pistol(string name = "Pistol")
        {
            var b = new PropBuilder(name);
            const float y = .16f;
            b.Add(RoundedBox(1.9f, .27f, .34f, .04f), V(-.05f, y, .5f), Palette.Gunmetal, smoothness: .55f, metallic: .7f).XRay(Metal, 1.1f);
            b.Add(Extrude(.22f, P(-.85f, .36f), P(.9f, .36f), P(.98f, .2f), P(.8f, .02f), P(.98f, -.7f), P(.5f, -.72f), P(.32f, .1f), P(-.85f, .16f)),
                V(0, y, 0), Palette.Shadow, smoothness: .3f).XRay(Metal, .8f);
            b.Add(Extrude(.1f, Arch(.62f, .36f, .06f)), V(.08f, y, .16f), Palette.Shadow, V(0, 180, 0), .3f).XRay(Metal, 2);
            Transform trigger = b.Pivot("Trigger", Vector3.zero);
            b.Add(Extrude(.08f, P(-.03f, .16f), P(.09f, .16f), P(.05f, -.08f), P(-.02f, -.1f)), V(.12f, y, .02f), Palette.Gunmetal, smoothness: .5f, metallic: .7f, parent: trigger).XRay(Metal, 3);
            b.Hidden(Cylinder(.075f, 1.35f, 14), V(-.3f, y, .52f), V(0, 0, 90)).XRay(Metal, 2.5f);
            b.Hidden(Cylinder(.045f, 1.37f, 12), V(-.3f, y, .52f), V(0, 0, 90)).XRay(Metal, -4);
            for (int i = 0; i < 7; i++)
            {
                float t = i / 6f;
                b.Hidden(Capsule(.05f, .27f, 10), V(Mathf.Lerp(.56f, .74f, t), y, Mathf.Lerp(.12f, -.6f, t)), V(0, 12, 90)).XRay(Metal, 6);
            }
            b.Add(RoundedBox(.08f, .06f, .08f, .02f, 1), V(-.92f, y, .69f), Palette.Shadow).XRay(Metal, 3);
            return name == "Pistol" ? Trick(b, TrinketKind.Click, trigger, pushed: V(.09f, 0, 0)) : b;
        }

        /// <summary>
        /// For two people who share everything. The same pistol, sawn straight through in front of the trigger guard: the end that
        /// points, with the barrel sticking out of it, and the end that you hold, with a hole for the barrel.
        /// </summary>
        public static PropBuilder HalfPistol(bool front)
        {
            var b = new PropBuilder(front ? "PistolFront" : "PistolRear");
            const float y = .16f, cut = -.3f, under = .132f, blade = .03f;
            // Both are described where they sit in a whole pistol, and then moved to the middle.
            Vector3 At(float x, float z) => front ? V(x + .55f, y, z - .4f) : V(x - .34f, y, z);
            float from = front ? -1 : cut, to = front ? cut : .9f, inwards = front ? -1 : 1;
            b.Add(RoundedBox(to - from - blade, .27f, .34f, .04f), At((from + to + inwards * blade) / 2, .5f), Palette.Gunmetal, smoothness: .55f, metallic: .7f).XRay(Metal, 1.1f);
            Vector2[] frame = front
                ? new[] { P(-.85f, .36f), P(cut - blade, .36f), P(cut - blade, under), P(-.85f, .16f) }
                : new[] { P(cut + blade, .36f), P(.9f, .36f), P(.98f, .2f), P(.8f, .02f), P(.98f, -.7f), P(.5f, -.72f), P(.32f, .1f), P(cut + blade, under) };
            b.Add(Extrude(.22f, frame), At(0, 0), Palette.Shadow, smoothness: .3f).XRay(Metal, .8f);
            // Bright, because it was sawn yesterday.
            float face = cut + inwards * blade / 2;
            b.Add(RoundedBox(blade + .02f, .262f, .332f, .006f, 1), At(face + inwards * .01f, .5f), Palette.Steel, smoothness: .7f, metallic: .8f);
            b.Add(RoundedBox(blade + .02f, .212f, .3f, .006f, 1), At(face + inwards * .014f, .29f), Palette.Steel, smoothness: .7f, metallic: .8f);
            if (front)
            {
                const float sticksOut = .2f;
                b.Add(Cylinder(.075f, sticksOut + .05f, 20), At(cut + sticksOut / 2 - .025f, .52f), Palette.Gunmetal, V(0, 0, 90), .8f, .9f).XRay(Metal, 2.5f);
                b.Add(Cylinder(.045f, .012f, 16), At(cut + sticksOut, .52f), Palette.Shadow, V(0, 0, 90));
                b.Hidden(Cylinder(.075f, .62f, 14), At(-.66f, .52f), V(0, 0, 90)).XRay(Metal, 2.5f);
                b.Hidden(Cylinder(.045f, .86f, 12), At(-.54f, .52f), V(0, 0, 90)).XRay(Metal, -4);
                b.Add(RoundedBox(.08f, .06f, .08f, .02f, 1), At(-.92f, .69f), Palette.Shadow).XRay(Metal, 3);
                return b;
            }
            b.Add(Cylinder(.085f, .012f, 20), At(cut, .52f), Palette.Shadow, V(0, 0, 90));
            b.Hidden(Cylinder(.075f, .4f, 14), At(.15f, .52f), V(0, 0, 90)).XRay(Metal, 2.5f);
            b.Hidden(Cylinder(.045f, .42f, 12), At(.15f, .52f), V(0, 0, 90)).XRay(Metal, -4);
            b.Add(Extrude(.1f, Arch(.62f, .36f, .06f)), At(.08f, .16f), Palette.Shadow, V(0, 180, 0), .3f).XRay(Metal, 2);
            b.Add(Extrude(.08f, P(-.03f, .16f), P(.09f, .16f), P(.05f, -.08f), P(-.02f, -.1f)), At(.12f, .02f), Palette.Gunmetal, smoothness: .5f, metallic: .7f).XRay(Metal, 3);
            for (int i = 0; i < 7; i++)
            {
                float t = i / 6f;
                b.Hidden(Capsule(.05f, .27f, 10), At(Mathf.Lerp(.56f, .74f, t), Mathf.Lerp(.12f, -.6f, t)), V(0, 12, 90)).XRay(Metal, 6);
            }
            return b;
        }

        public static PropBuilder WaterPistol()
        {
            var b = new PropBuilder("WaterPistol");
            const float y = .24f;
            b.Add(RoundedBox(1.6f, .4f, .42f, .14f), V(.05f, y, .3f), Palette.ToyGreen, smoothness: .7f).XRay(Other, .9f);
            b.Add(RoundedBox(.4f, .4f, .95f, .12f), V(.6f, y, -.28f), Palette.ToyGreen, V(0, -12, 0), .7f).XRay(Other, .9f);
            b.Add(RoundedBox(.95f, .46f, .42f, .2f), V(.25f, y, .62f), Palette.Water, smoothness: .9f).XRay(Other, .5f);
            b.Hidden(RoundedBox(.86f, .38f, .34f, .16f), V(.25f, y, .62f)).XRay(Liquid, 2);
            b.Add(Lathe(18, false, P(0, -.2f), P(.17f, -.2f), P(.1f, .2f), P(0, .2f)), V(-.9f, y, .3f), Palette.ToyOrange, V(0, 0, 90), .7f).XRay(Other, 2);
            b.Add(Extrude(.12f, Arch(.56f, .34f, .07f)), V(.12f, y, .1f), Palette.ToyOrange, V(0, 180, 0), .7f).XRay(Other, 2);
            b.Add(RoundedBox(.1f, .12f, .26f, .04f), V(.2f, y, .02f), Palette.ToyOrange, smoothness: .7f).XRay(Other, 2);
            for (int i = 0; i < 6; i++)
                b.Hidden(Ring(.02f, Ellipse(.14f, .14f, 12), Ellipse(.1f, .1f, 12)), V(-.2f + i * .06f, y, .3f), V(0, 0, 80)).XRay(Metal, 5);
            Transform toy = Together(b);
            Bits jet = Loose(b, V(-1.15f, y, .3f), Capsule(.035f, .14f, 8), new[] { Palette.Water }, 26, 24, V(-1, .12f, 0), 7, .05f, .7f, 5, .45f);
            return Squirts(b, jet, toy, Effect.Squirt, null, Noise.Squirt, .35f);
        }
    }
}
