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
        private static PropBuilder Trick(PropBuilder b, TrinketKind kind, Transform part = null, Transform[] bits = null, Bits loose = null, float opens = 150, Vector3 pushed = default)
        {
            SerializedObject data = New<Trinket>(b);
            data.FindProperty("kind").intValue = (int)kind;
            data.FindProperty("part").objectReferenceValue = part != null ? part : Together(b);
            Fill(data.FindProperty("bits"), bits ?? new Transform[0]);
            data.FindProperty("loose").objectReferenceValue = loose;
            data.FindProperty("opens").floatValue = opens;
            data.FindProperty("pushed").vector3Value = pushed;
            return Done(b, data);
        }

        /// <param name="strong">Poured into a cup first, and too much for anybody.</param>
        private static PropBuilder Drinkable(PropBuilder b, Transform vessel, int mouthfuls, bool strong = false, Vector3 filledAt = default, Vector3 filledTurn = default, float crumples = 0)
        {
            SerializedObject data = New<Drink>(b);
            data.FindProperty("vessel").objectReferenceValue = vessel;
            data.FindProperty("mouthfuls").intValue = mouthfuls;
            data.FindProperty("poured").boolValue = data.FindProperty("strong").boolValue = strong;
            data.FindProperty("filledAt").vector3Value = filledAt;
            data.FindProperty("filledTurn").vector3Value = filledTurn;
            data.FindProperty("crumples").floatValue = crumples;
            return Done(b, data);
        }

        /// <summary>Something larger happens every so many times.</summary>
        private static PropBuilder After(this PropBuilder b, int times, Effect what)
        {
            var gadget = new SerializedObject(b.Root.GetComponent<Gadget>());
            gadget.FindProperty("patience").intValue = times;
            gadget.FindProperty("finale").intValue = (int)what;
            return Done(b, gadget);
        }

        private static SerializedObject New<T>(PropBuilder b) where T : Component => new SerializedObject(b.Root.AddComponent<T>());

        private static PropBuilder Done(PropBuilder b, SerializedObject data)
        {
            data.ApplyModifiedPropertiesWithoutUndo();
            return b;
        }

        /// <summary>Moves everything that is in the prop so far into a part of its own.</summary>
        private static Transform Together(PropBuilder b, string name = "Moving")
        {
            Transform[] all = b.Root.transform.Cast<Transform>().Where(t => t.GetComponent<Bits>() == null).ToArray();
            Transform part = b.Pivot(name, Vector3.zero);
            foreach (Transform child in all) child.SetParent(part, true);
            return part;
        }

        /// <summary>Small things that can fly out of a prop.</summary>
        private static Bits Loose(PropBuilder b, Vector3 from, Mesh shape, Color[] colours, int pool, int amount, Vector3 direction, float speed, float spread, float life, float weight, float during = .2f, Transform parent = null)
        {
            Transform place = b.Pivot("Loose", from, parent);
            Transform[] all = Enumerable.Range(0, pool).Select(i => b.Add(Object.Instantiate(shape), Vector3.zero, colours[i % colours.Length], smoothness: .3f, parent: place).transform).ToArray();
            foreach (Transform bit in all) bit.gameObject.SetActive(false);
            var bits = place.gameObject.AddComponent<Bits>();
            var data = new SerializedObject(bits);
            Fill(data.FindProperty("pool"), all);
            data.FindProperty("direction").vector3Value = direction;
            data.FindProperty("speed").floatValue = speed;
            data.FindProperty("spread").floatValue = spread;
            data.FindProperty("life").floatValue = life;
            data.FindProperty("weight").floatValue = weight;
            data.FindProperty("amount").intValue = amount;
            data.FindProperty("during").floatValue = during;
            data.ApplyModifiedPropertiesWithoutUndo();
            return bits;
        }

        /// <summary>Crumbs of something.</summary>
        private static Bits Crumbs(PropBuilder b, Vector3 from, params Color[] colours) =>
            Loose(b, from, RoundedBox(.05f, .035f, .04f, .01f, 1), colours, 14, 10, Vector3.up, 1.6f, .8f, .9f, 7);

        /// <summary>Hides something in a prop that turns up once in a while. Comes after the gadget.</summary>
        /// <param name="fill">Builds it, around the origin of the transform it is given.</param>
        private static PropBuilder Hiding(this PropBuilder b, string id, Surprise.Way way, Vector3 from, Vector3 beside, System.Func<Transform, Transform[]> fill, Noise noise = Noise.Rustle, bool foams = false)
        {
            Transform place = b.Pivot("Surprise", from);
            Transform[] wings = fill(place) ?? new Transform[0];
            var surprise = place.gameObject.AddComponent<Surprise>();
            var data = new SerializedObject(surprise);
            data.FindProperty("id").stringValue = id;
            data.FindProperty("way").intValue = (int)way;
            data.FindProperty("beside").vector3Value = beside;
            data.FindProperty("noise").intValue = (int)noise;
            data.FindProperty("foams").boolValue = foams;
            Fill(data.FindProperty("wings"), wings);
            data.ApplyModifiedPropertiesWithoutUndo();
            place.gameObject.SetActive(false);
            var gadget = new SerializedObject(b.Root.GetComponent<Gadget>());
            gadget.FindProperty("surprise").objectReferenceValue = surprise;
            gadget.ApplyModifiedPropertiesWithoutUndo();
            return b;
        }

        /// <summary>Brown tape both ways around a packet, by somebody who was in a hurry.</summary>
        private static void Tape(PropBuilder b, Vector3 middle, Vector3 size, float turn, Transform parent)
        {
            b.Add(RoundedBox(size.x + .012f, size.y + .01f, .09f, .03f), middle, Palette.Crust, V(0, turn + 3, 0), .5f, parent: parent);
            b.Add(RoundedBox(.09f, size.y + .018f, size.z + .012f, .03f), middle + V(size.x * .06f, 0, 0), Palette.Crust, V(0, turn - 2, 0), .5f, parent: parent);
        }

        /// <summary>A piece of paper with something written on it.</summary>
        private static System.Func<Transform, Transform[]> Note(PropBuilder b, string text, Color paper, Color ink, float width = 1, float depth = .62f) => place =>
        {
            b.Add(RoundedBox(width, .012f, depth, .005f, 1), Vector3.zero, paper, smoothness: .1f, parent: place);
            b.Print(text, V(0, .009f, 0), P(width * .9f, depth * .88f), 1.3f, ink, FaceUp, place);
            return null;
        };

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
            // Twelve, in the kind of numbers that only alarm clocks have. Bits: top, top right, bottom right, bottom, bottom left, top left, middle.
            var lit = new List<(Mesh, Matrix4x4)>();
            int[] numbers = { 0b0000110, 0b1011011, 0b0111111, 0b0111111 };
            for (int i = 0; i < 4; i++)
                for (int bar = 0; bar < 7; bar++)
                {
                    if ((numbers[i] >> bar & 1) == 0) continue;
                    Vector2 at = new[] { P(0, .14f), P(.085f, .07f), P(.085f, -.07f), P(0, -.14f), P(-.085f, -.07f), P(-.085f, .07f), P(0, 0) }[bar];
                    lit.Add((Extrude(.006f, P(-.062f, 0), P(-.045f, -.017f), P(.045f, -.017f), P(.062f, 0), P(.045f, .017f), P(-.045f, .017f)),
                        Matrix4x4.TRS(V(-.41f + i * .245f + i / 2 * .09f + at.x, 0, at.y), Quaternion.Euler(0, bar is 0 or 3 or 6 ? 0 : 90, 0), Vector3.one)));
                }
            foreach (float z in new[] { -.06f, .06f }) lit.Add((Extrude(.006f, Ellipse(.04f, .04f, 12)), Matrix4x4.Translate(V(.001f, 0, z))));
            b.Add(Merge(lit), V(0, .614f, -.06f), Palette.ToyOrange, smoothness: .2f, glow: .9f);
            foreach (float x in new[] { -.55f, .55f }) b.Add(Cylinder(.06f, .05f, 16), V(x, .61f, .27f), Palette.Paper, smoothness: .5f);
            b.Add(RoundedBox(.7f, .16f, .1f, .04f), V(0, .36f, .4f), Palette.Paper, smoothness: .4f).XRay(Other, 2);
            b.Hidden(Cylinder(.2f, .1f, 24), V(.45f, .25f, 0)).XRay(Metal, 5);
            foreach (float x in new[] { -.5f, -.3f }) b.Hidden(Cylinder(.075f, .5f, 14), V(x, .16f, 0), FaceUp).XRay(Metal, 5);
            b.Hidden(RoundedBox(.9f, .03f, .4f, .01f, 1), V(-.1f, .42f, 0)).XRay(Metal, 4);
            Vector3[] wire = Enumerable.Range(0, 30).Select(i => i / 29f).Select(t => V(-.3f + t * .7f, .3f, -.2f + Mathf.Sin(t * 12) * .06f)).ToArray();
            b.Hidden(Tube(wire, wire.Select(_ => .016f).ToArray(), 6), Vector3.zero).XRay(Metal, 10);
            return Trick(b, TrinketKind.Alarm);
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
            return Trick(b, TrinketKind.Rattle);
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
            return Trick(b, TrinketKind.Twist, top);
        }

        /// <summary>The expensive kind. Mostly holes.</summary>
        public static PropBuilder Knickers()
        {
            var b = new PropBuilder("Knickers");
            b.Add(Cloth(new[] { V(.4f, -.8f, .8f), V(.22f, -.8f, .8f), V(-.12f, -.3f, .3f), V(-.48f, -.13f, .13f) }, .06f, (x, z) => .4f * Bending.Crease(x * 2, z * 2), grid: .05f), V(0, .05f, 0), Palette.BrickButton, smoothness: .35f).XRay(Other, 1.2f);
            // Lace along the edges, thick enough to be seen from both sides.
            Mesh Lace(Vector2 from, Vector2 to)
            {
                Vector2 way = to - from, out_ = new Vector2(-way.y, way.x).normalized;
                int count = Mathf.RoundToInt(way.magnitude / .085f) * 8;
                IEnumerable<Vector2> scallops = Enumerable.Range(0, count + 1).Select(i => Vector2.Lerp(from, to, (float)i / count) + out_ * (.022f + .04f * Mathf.Abs(Mathf.Sin(i * Mathf.PI / 8))));
                return Extrude(.096f, scallops.Concat(new[] { to - out_ * .035f, from - out_ * .035f }).ToArray());
            }
            b.Add(Merge(new[] { Lace(P(-.82f, .4f), P(.82f, .4f)), Lace(P(.8f, .22f), P(.3f, -.12f)), Lace(P(.3f, -.12f), P(.13f, -.48f)), Lace(P(-.3f, -.12f), P(-.8f, .22f)), Lace(P(-.13f, -.48f), P(-.3f, -.12f)) }
                .Select(lace => (lace, Matrix4x4.identity))), V(0, .05f, 0), Palette.Shadow, smoothness: .1f).XRay(Other, .6f);
            foreach (int side in new[] { -1, 1 }) b.Add(Extrude(.03f, P(0, .02f), P(side * .15f, .08f), P(side * .13f, 0), P(side * .15f, -.08f), P(0, -.02f)), V(0, .104f, .34f), Palette.SlipperPink, smoothness: .6f);
            b.Add(Cylinder(.032f, .05f, 12), V(0, .104f, .34f), Palette.SlipperPink, smoothness: .6f);
            return Trick(b, TrinketKind.Stretch);
        }
    }
}
