using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Wayc.Game;
using static Wayc.Game.Shapes;
using static Wayc.Game.XRayMaterial;

namespace Wayc.EditorTools
{
    /// <summary>Things without a screen that do something in your hand, and how they are wired up.</summary>
    internal static partial class ItemProps
    {
        /// <summary>Everything in the prop moves, unless a part is given.</summary>
        private static PropBuilder Gadget(PropBuilder b, GadgetKind kind, Transform part = null, params Transform[] bits)
        {
            if (part == null)
            {
                Transform[] all = b.Root.transform.Cast<Transform>().ToArray();
                part = b.Pivot("Moving", Vector3.zero);
                foreach (Transform child in all) child.SetParent(part, true);
            }
            var data = new SerializedObject(b.Root.AddComponent<Gadget>());
            data.FindProperty("kind").intValue = (int)kind;
            data.FindProperty("part").objectReferenceValue = part;
            Fill(data.FindProperty("bits"), bits);
            data.ApplyModifiedPropertiesWithoutUndo();
            return b;
        }

        /// <summary>Turns a prop without a lid into a device. A tap beside the screen presses its button.</summary>
        private static PropBuilder Playable(PropBuilder b, DeviceKind kind, GameObject display, Vector2 resolution, Vector3 size, float z = 0)
        {
            BoxCollider body = b.Root.AddComponent<BoxCollider>();
            body.center = V(0, size.y / 2 + (kind == DeviceKind.Camera ? .05f : 0), z);
            body.size = size;
            Device(b, kind, null, display, resolution, body);
            return b;
        }

        /// <summary>Looks like a book. The machine wonders why it is empty in the middle, apart from what is in there.</summary>
        public static PropBuilder HollowBook() => Book("HollowBook", true);

        /// <summary>Has never been set. It is always midnight, or noon.</summary>
        public static PropBuilder AlarmClock()
        {
            var b = new PropBuilder("AlarmClock");
            b.Add(RoundedBox(1.5f, .6f, .75f, .1f), V(0, .3f, 0), Palette.BrickButton, smoothness: .5f).XRay(Other, 1.3f);
            b.Add(RoundedBox(1.2f, .02f, .44f, .008f, 1), V(0, .602f, -.06f), Palette.Shadow, smoothness: .9f);
            b.Text("12:00", V(0, .618f, -.06f), P(1.1f, .4f), 5, Palette.ToyOrange, FaceUp);
            b.Add(RoundedBox(.7f, .16f, .1f, .04f), V(0, .36f, .4f), Palette.Paper, smoothness: .4f).XRay(Other, 2);
            b.Hidden(Cylinder(.2f, .1f, 24), V(.45f, .25f, 0)).XRay(Metal, 5);
            foreach (float x in new[] { -.5f, -.3f }) b.Hidden(Cylinder(.075f, .5f, 14), V(x, .16f, 0), FaceUp).XRay(Metal, 5);
            b.Hidden(RoundedBox(.9f, .03f, .4f, .01f, 1), V(-.1f, .42f, 0)).XRay(Metal, 4);
            Vector3[] wire = Enumerable.Range(0, 30).Select(i => i / 29f).Select(t => V(-.3f + t * .7f, .3f, -.2f + Mathf.Sin(t * 12) * .06f)).ToArray();
            b.Hidden(Tube(wire, wire.Select(_ => .016f).ToArray(), 6), Vector3.zero).XRay(Metal, 10);
            return Gadget(b, GadgetKind.Alarm);
        }

        /// <summary>One is missing. It was a long flight.</summary>
        public static PropBuilder BlisterPills()
        {
            var b = new PropBuilder("BlisterPills");
            b.Add(RoundedBox(.95f, .03f, 1.5f, .012f, 1), V(0, .02f, 0), Palette.Steel, smoothness: .8f, metallic: .6f).XRay(Metal, .8f);
            for (int i = 0; i < 10; i++)
            {
                Vector3 at = V(i % 2 == 0 ? -.23f : .23f, .07f, .52f - i / 2 * .26f);
                if (i == 7) { b.Add(Cylinder(.085f, .012f, 16), V(at.x, .038f, at.z), Palette.Shadow); continue; }
                b.Add(Capsule(.075f, .27f, 14), at, i % 3 == 0 ? Palette.SodaRed : Palette.Paper, V(0, 0, 90), .7f).XRay(Organic, 9);
            }
            return Gadget(b, GadgetKind.Rattle);
        }

        /// <summary>Solved once, with a screwdriver.</summary>
        public static PropBuilder PuzzleCube()
        {
            var b = new PropBuilder("PuzzleCube");
            const float side = .96f, cell = side / 3;
            var colours = new[] { Palette.SodaRed, Palette.ToyOrange, Palette.Paper, Palette.ConsoleYellow, Palette.LiquidLamp, Palette.MetalLamp };
            var ways = new[] { Vector3.left, Vector3.right, Vector3.up, Vector3.down, Vector3.forward, Vector3.back };
            Mesh sticker = RoundedBox(.27f, .27f, .012f, .005f, 1);
            Transform top = null;
            for (int layer = 0; layer < 3; layer++)
            {
                Transform pivot = b.Pivot($"Layer {layer}", V(0, cell * (layer + .5f), 0));
                if (layer == 2) top = pivot;
                b.Add(RoundedBox(side, cell - .01f, side, .03f), Vector3.zero, Palette.Shadow, smoothness: .5f, parent: pivot).XRay(Other, 2);
                var stickers = colours.Select(_ => new List<CombineInstance>()).ToArray();
                for (int face = 0; face < 6; face++)
                    for (int i = 0; i < 9; i++)
                    {
                        Quaternion turn = Quaternion.LookRotation(ways[face], face is 2 or 3 ? Vector3.forward : Vector3.up);
                        Vector3 at = turn * V((i % 3 - 1) * cell, (i / 3 - 1) * cell, side / 2);
                        if (Mathf.RoundToInt(at.y / cell) != layer - 1 && face is not (2 or 3)) continue;
                        if (face == 2 && layer != 2 || face == 3 && layer != 0) continue;
                        at.y -= (layer - 1) * cell;
                        // Nearly solved, which is worse.
                        int colour = (face * 7 + i + layer * i) % 5 == 0 ? (face + i + 1) % 6 : face;
                        stickers[colour].Add(new CombineInstance { mesh = sticker, transform = Matrix4x4.TRS(at, turn, Vector3.one) });
                    }
                for (int c = 0; c < 6; c++)
                {
                    if (stickers[c].Count == 0) continue;
                    var mesh = new Mesh();
                    mesh.CombineMeshes(stickers[c].ToArray());
                    b.Add(mesh, Vector3.zero, colours[c], smoothness: .7f, parent: pivot);
                }
            }
            foreach (Vector3 lying in new[] { Vector3.zero, V(0, 0, 90), FaceUp }) b.Hidden(Cylinder(.05f, .7f, 12), V(0, side / 2, 0), lying).XRay(Metal, 8);
            return Gadget(b, GadgetKind.Twist, top);
        }

        /// <summary>The expensive kind. Mostly holes.</summary>
        public static PropBuilder Knickers()
        {
            var b = new PropBuilder("Knickers");
            b.Add(Extrude(.06f, P(-.8f, .4f), P(.8f, .4f), P(.8f, .22f), P(.3f, -.12f), P(.13f, -.48f), P(-.13f, -.48f), P(-.3f, -.12f), P(-.8f, .22f)),
                V(0, .04f, 0), Palette.BrickButton, smoothness: .35f).XRay(Other, 1.2f);
            for (int i = 0; i < 13; i++) b.Add(Cylinder(.075f, .05f, 14), V(-.72f + i * .12f, .045f, .42f), Palette.Shadow, smoothness: .1f);
            foreach (int side in new[] { -1, 1 }) b.Add(Extrude(.03f, P(0, 0), P(side * .15f, .08f), P(side * .15f, -.08f)), V(0, .085f, .3f), Palette.SlipperPink, smoothness: .6f);
            b.Add(Cylinder(.03f, .05f, 12), V(0, .085f, .3f), Palette.SlipperPink, smoothness: .6f);
            return b;
        }
    }
}
