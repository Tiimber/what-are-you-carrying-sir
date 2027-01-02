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
    /// <summary>
    /// What people carry everything in: 25 kinds, in different sizes, that open in different ways. All of them look about the
    /// same to the machine, whatever they are made of, or the bag would hide what is in it.
    /// </summary>
    internal static partial class ItemProps
    {
        /// <summary>One bag while it is being made. Its lid is closed, and everything is measured from the middle of its bottom.</summary>
        private sealed class Case
        {
            private const float Wall = .08f, Floor = .2f, Opened = 124;

            public readonly PropBuilder B;
            public readonly float W, D, H, Seam;
            public readonly List<GameObject> Skin = new List<GameObject>(), Trim = new List<GameObject>();
            public readonly List<(float none, GameObject[] options)> Parts = new List<(float, GameObject[])>();
            public Color[] Colours = { }, TrimColours = { };
            private readonly Color skin, lining;
            private readonly float smooth, metal;
            private readonly Vector2[] outer, inner;
            private readonly List<(Transform part, Vector3 viaShift, Vector3 viaTurn, Vector3 shift, Vector3 turn, float from, float to)> panels = new List<(Transform, Vector3, Vector3, Vector3, Vector3, float, float)>();
            private readonly List<(Transform place, Vector2 size, int columns, int rows)> nets = new List<(Transform, Vector2, int, int)>();
            private bool deep;

            public float Front => -D / 2;

            public Case(string name, float w, float d, float h, float corner, float seam, Color skin, float smooth = .5f, float metal = 0, Color? lining = null)
            {
                B = new PropBuilder("Bag " + name);
                (W, D, H, Seam, this.skin, this.smooth, this.metal, this.lining) = (w, d, h, seam, skin, smooth, metal, lining ?? Palette.LuggageLining);
                outer = RoundedRect(w, d, corner);
                inner = RoundedRect(w - 2 * Wall, d - 2 * Wall, Mathf.Max(.02f, corner - Wall));
                Body(Ring(seam, outer, inner), V(0, seam / 2, 0));
                Body(Extrude(.06f, outer), V(0, .03f, 0));
                B.Add(Extrude(.03f, inner), V(0, Floor - .015f, 0), this.lining, smoothness: .05f).XRay(Other, .7f);
            }

            /// <summary>A part of the bag itself, in its own colour.</summary>
            public GameObject Body(Mesh mesh, Vector3 at, Vector3 euler = default, Transform parent = null)
            {
                GameObject part = B.Add(mesh, at, skin, euler, smooth, metal, parent: parent).XRay(Other, .7f);
                Skin.Add(part);
                return part;
            }

            /// <summary>Something on it in the second colour.</summary>
            public GameObject Edge(Mesh mesh, Vector3 at, Color colour, Vector3 euler = default, Transform parent = null, float smoothness = .3f, float metallic = 0)
            {
                GameObject part = B.Add(mesh, at, colour, euler, smoothness, metallic, parent: parent);
                Trim.Add(part);
                return part;
            }

            public void Rim(Color colour, bool hard, float height = .07f)
            {
                // A little further in than the wall: on the same surface they would flicker.
                GameObject rim = B.Add(Ring(height, outer.Select(p => p * 1.018f).ToArray(), inner.Select(p => p * .99f).ToArray()), V(0, Seam, 0), colour, smoothness: hard ? .75f : .1f, metallic: hard ? .8f : 0).XRay(Metal, hard ? 3 : 1.2f);
                if (!hard) Trim.Add(rim);
            }

            /// <summary>A telescopic handle under the floor, as in every cabin bag you have ever scanned, and wheels on the left.</summary>
            public void Wheels()
            {
                foreach (int side in new[] { -1, 1 })
                {
                    B.Hidden(Cylinder(.045f, W - .6f, 10), V(0, .11f, side * .62f), V(0, 0, 90)).XRay(Metal, 3);
                    B.Hidden(Cylinder(.03f, W - .5f, 10), V(0, .11f, side * .62f), V(0, 0, 90)).XRay(Metal, -3);
                    float z = side * (D / 2 - .75f);
                    B.Add(Cylinder(.2f, .16f, 20), V(-W / 2 - .13f, .24f, z), Palette.Shadow, V(90, 0, 0)).XRay(Other, 3);
                    B.Hidden(Cylinder(.05f, .3f, 10), V(-W / 2 - .13f, .24f, z), V(90, 0, 0)).XRay(Metal, 4);
                }
            }

            public void Handle(Color colour, float y = .72f, float width = 1.3f, float thick = .16f, Transform parent = null) =>
                B.Add(Extrude(thick, Arch(width, .36f, .11f)), V(0, y, Front), colour, V(0, 180, 0), parent: parent).XRay(Other, 2);

            public void Clasps(Color colour, float x = 1.7f, float metallic = .8f)
            {
                foreach (int side in new[] { -1, 1 }) B.Add(RoundedBox(.5f, .34f, .1f, .05f), V(side * x, Seam, Front - .04f), colour, default, .75f, metallic).XRay(Metal, 1.5f);
            }

            /// <summary>A cap around one corner, which never shows on the inside.</summary>
            public void Corner(int x, int z, float from, float to, float size, Color colour, Transform parent, bool above, float smoothness = .3f, float metallic = 0)
            {
                float radius = D / 2 - outer.Where(p => p.x > W / 2 - 1e-3f).Max(p => p.y);
                IEnumerable<Vector2> Around(float outside) => new[] { P(W / 2 + outside, D / 2 - radius - size) }
                    .Concat(Enumerable.Range(0, 9).Select(i => i * Mathf.PI / 16).Select(a => P(W / 2 - radius + Mathf.Cos(a) * (radius + outside), D / 2 - radius + Mathf.Sin(a) * (radius + outside))))
                    .Append(P(W / 2 - radius - size, D / 2 + outside)).Select(p => P(p.x * x, p.y * z));
                B.Add(Extrude(to - from, Around(.035f).Concat(Around(-.01f).Reverse()).ToArray()), V(0, (from + to) / 2, 0), colour, default, smoothness, metallic, parent: parent);
                if (above) B.Add(Extrude(.045f, Around(.035f).ToArray()), V(0, to, 0), colour, default, smoothness, metallic, parent: parent);
            }

            // --- ways to open. What is fixed to a lid is measured from the same place as everything else. ---

            private Transform Lid(Vector3 hinge, Vector3 turn, Vector3 shift = default, Vector3? viaTurn = null, Vector3? viaShift = null, float from = 0, float to = .97f)
            {
                Transform pivot = B.Pivot("Lid", hinge), shell = B.Pivot("Shell", -hinge, pivot);
                panels.Add((pivot, viaShift ?? shift / 2, viaTurn ?? turn / 2, shift, turn, from, to));
                return shell;
            }

            /// <summary>Where checked things hang, under a lid.</summary>
            private void Net(Transform lid, float x, float y, float z, Vector2 size, int columns, int rows)
            {
                Transform net = B.Pivot("Net", V(x, y, z), lid);
                net.localRotation = Quaternion.LookRotation(Vector3.down, Vector3.back);
                nets.Add((net, size, columns, rows));
            }

            /// <summary>What is left of an outline between four straight cuts.</summary>
            private static Vector2[] Piece(Vector2[] outline, float left, float right, float front, float back)
            {
                IEnumerable<Vector2> Cut(IReadOnlyList<Vector2> points, Vector2 towards, float limit)
                {
                    for (int i = 0; i < points.Count; i++)
                    {
                        Vector2 a = points[i], b = points[(i + 1) % points.Count];
                        float inA = limit - Vector2.Dot(a, towards), inB = limit - Vector2.Dot(b, towards);
                        if (inA >= 0) yield return a;
                        if (inA * inB < 0) yield return Vector2.Lerp(a, b, inA / (inA - inB));
                    }
                }
                Vector2[] cut = Cut(outline, Vector2.left, -left).ToArray(), narrow = Cut(cut, Vector2.right, right).ToArray();
                return Cut(Cut(narrow, Vector2.down, -front).ToArray(), Vector2.up, back).Aggregate(new List<Vector2>(), (all, p) => { if (all.Count == 0 || (all[all.Count - 1] - p).sqrMagnitude > 1e-6f) all.Add(p); return all; }).ToArray();
            }

            private void Plate(Transform lid, float left, float right, float front, float back, float thick)
            {
                Body(Extrude(thick, Piece(outer, left, right, front, back)), V(0, H - thick / 2, 0), parent: lid);
                B.Add(Extrude(.016f, Piece(inner, left + .03f, right - .03f, front + .03f, back - .03f)), V(0, H - thick - .006f, 0), lining, smoothness: .05f, parent: lid);
            }

            /// <summary>The ordinary way: half a shell with its hinges at the back.</summary>
            public Transform Hinged()
            {
                deep = true;
                Transform lid = Lid(V(0, Seam + .035f, D / 2), V(Opened, 0, 0));
                float from = Seam + .035f;
                Body(Ring(H - from, outer, inner), V(0, (H + from) / 2, 0), parent: lid);
                Body(Extrude(.06f, outer), V(0, H - .03f, 0), parent: lid);
                B.Add(Extrude(.02f, inner), V(0, H - .075f, 0), lining, smoothness: .05f, parent: lid);
                Net(lid, 0, H - .09f, 0, V(W - .7f, D - .7f, 0), 5, 2);
                return lid;
            }

            /// <summary>Two halves, like wings.</summary>
            public (Transform left, Transform right) Winged(float thick = .16f)
            {
                Transform One(int side)
                {
                    Transform lid = Lid(V(side * W / 2, H - thick / 2, 0), V(0, 0, side * -128));
                    Plate(lid, side < 0 ? -W : .006f, side < 0 ? -.006f : W, -D, D, thick);
                    Net(lid, side * W / 4, H - thick - .03f, 0, V(W / 2 - .3f, D - .6f, 0), 3, 2);
                    return lid;
                }
                return (One(-1), One(1));
            }

            /// <summary>Opens like a mouth, towards you and away from you.</summary>
            public (Transform front, Transform back) Jaws(float thick = .12f)
            {
                Transform back = Lid(V(0, H - thick / 2, D / 2), V(118, 0, 0)), front = Lid(V(0, H - thick / 2, -D / 2), V(-158, 0, 0));
                Plate(back, -W, W, .006f, D, thick);
                Plate(front, -W, W, -D, -.006f, thick);
                Net(back, 0, H - thick - .03f, D / 4, V(W - .6f, D / 2 - .15f, 0), 7, 2);
                return (front, back);
            }

            /// <summary>Four flaps, and the short ones have to wait for the long ones.</summary>
            public (Transform front, Transform back) Flaps()
            {
                const float thick = .05f;
                float low = H - thick * 1.6f;
                foreach (int side in new[] { -1, 1 })
                {
                    Transform flap = Lid(V(side * W / 2, low, 0), V(0, 0, side * -148), from: .45f);
                    Body(Extrude(thick, RoundedRect(D / 2 - .1f, D - .08f, .02f)), V(side * (W / 2 - D / 4 + .03f), low - thick / 2, 0), parent: flap);
                }
                Transform back = Lid(V(0, H - thick / 2, D / 2), V(116, 0, 0), to: .7f), front = Lid(V(0, H - thick / 2, -D / 2), V(-160, 0, 0), to: .6f);
                Body(Extrude(thick, Piece(outer, -W, W, .008f, D)), V(0, H - thick / 2, 0), parent: back);
                Body(Extrude(thick, Piece(outer, -W, W, -D, -.008f)), V(0, H - thick / 2, 0), parent: front);
                Net(back, 0, H - thick - .03f, D / 4, V(W - .4f, D / 2 - .15f, 0), 7, 2);
                return (front, back);
            }

            /// <summary>Cloth that is rolled back from the front.</summary>
            public Transform[] Rolled(int pieces = 5)
            {
                const float thick = .09f;
                var all = new Transform[pieces];
                float each = D / pieces;
                Transform before = null;
                for (int i = 0; i < pieces; i++)
                {
                    Vector3 hinge = V(0, H - thick / 2, D / 2 - i * each);
                    Transform pivot = B.Pivot("Lid", before == null ? hinge : V(0, 0, -each), before), shell = B.Pivot("Shell", -hinge, pivot);
                    Vector3 turn = V(i == 0 ? 62 : 15, 0, 0);
                    // The front goes first.
                    float from = (pieces - 1 - i) * .1f;
                    panels.Add((pivot, Vector3.zero, turn / 2, Vector3.zero, turn, from, from + .55f));
                    float front = hinge.z - each - (i < pieces - 1 ? .02f : 0);
                    Body(Extrude(thick - i * .004f, Piece(outer, -W, W, front, hinge.z)), V(0, H - thick / 2, 0), parent: shell);
                    B.Add(Extrude(.016f, Piece(inner, -W, W, front, hinge.z)), V(0, H - thick - .004f, 0), lining, smoothness: .05f, parent: shell);
                    if (i % 2 == 1) Net(shell, 0, H - thick - .03f, hinge.z - each / 2, V(W - .6f, each * 1.9f, 0), 5, 1);
                    (all[i], before) = (shell, pivot);
                }
                return all;
            }

            /// <summary>A lid without hinges: it slides back, or is lifted off, and ends up leaning behind the bag.</summary>
            public Transform Loose(bool slides, float lip = 0)
            {
                Transform lid = slides ? Lid(V(0, H, D / 2), V(114, 0, 0), V(0, .1f, .12f), Vector3.zero, V(0, .05f, D * .62f)) : Lid(V(0, H, D / 2), V(114, 0, 0), V(0, .1f, .16f), V(12, 0, 0), V(0, 1.3f, .5f));
                Vector2[] outline = lip > 0 ? outer.Select(p => p + P(Mathf.Sign(p.x), Mathf.Sign(p.y)) * .06f).ToArray() : outer;
                Body(Extrude(.1f, outline), V(0, H - .05f, 0), parent: lid);
                B.Add(Extrude(.016f, inner), V(0, H - .106f, 0), lining, smoothness: .05f, parent: lid);
                if (lip > 0) Body(Ring(lip, outline, outer.Select(p => p + P(Mathf.Sign(p.x), Mathf.Sign(p.y)) * .008f).ToArray()), V(0, H - .1f - lip / 2, 0), parent: lid);
                Net(lid, 0, H - .13f, 0, V(W - .6f, D - .6f, 0), 5, 2);
                return lid;
            }

            // --- what is on it ---

            /// <summary>Glued to the front.</summary>
            public GameObject Patch(Vector2[] shape, float x, float y, Color colour, float turn = 0, float smoothness = .2f) =>
                B.Glue(Extrude(.008f, shape), V(x, y, Front - .4f), colour, (Quaternion.Euler(0, 0, turn) * Quaternion.Euler(FaceDown)).eulerAngles, smoothness);

            public GameObject Words(string text, float x, float y, Vector2 area, float size, Color colour, float turn = 0) => B.Print(text, V(x, y, Front - .5f), area, size, colour, V(0, 0, turn));

            /// <summary>On the top of a lid, to be read from the front.</summary>
            public GameObject Above(Transform lid, string text, float x, float z, Vector2 area, float size, Color colour, float turn = 0) => B.Print(text, V(x, H + .4f, z), area, size, colour, V(90, turn, 0), lid);

            /// <summary>Souvenirs, one or none in each place. Nobody has been to all of them.</summary>
            public Case Stickers(int first, params Vector2[] places)
            {
                GameObject[] Round(Vector2 at, Color colour, string text, Color ink) => new[] { Patch(Ellipse(.56f, .56f), at.x, at.y, colour), Patch(Ellipse(.48f, .48f), at.x, at.y, Palette.Paper), Words(text, at.x, at.y, P(.4f, .34f), 1.2f, ink, 8) };
                GameObject[] Square(Vector2 at, Color colour, string text, Color ink, float turn, float width = .84f) => new[] { Patch(RoundedRect(width, .46f, .05f), at.x, at.y, colour, turn), Words(text, at.x, at.y, P(width - .08f, .4f), 1.5f, ink, turn) };
                var all = new Func<Vector2, GameObject[]>[]
                {
                    at => Square(at, Palette.ToyOrange, "FRAGILE\n<size=60%>probably</size>", Palette.Shadow, 5),
                    at => Square(at, Palette.Paper, "PRIORITY\n<size=60%>to somebody</size>", Palette.SodaRed, -6),
                    at => Round(at, Palette.ConsoleTeal, "I WAS\nDELAYED\nHERE", Palette.Shadow),
                    at => Square(at, Palette.ConsoleYellow, "THIS WAY\nUP", Palette.Shadow, 180),
                    at => Round(at, Palette.SodaRed, "I\nQUEUED", Palette.SodaRed),
                    at => Square(at, Palette.RoyalBlue, "NOT YOURS\n<size=60%>look again</size>", Palette.Paper, 3),
                    at => Square(at, Palette.Paper, "HEAVY\n<size=60%>emotionally</size>", Palette.Shadow, -4),
                    at => new[] { Patch(Heart(.5f), at.x, at.y, Palette.NeonPink, 10) },
                    at => Square(at, Palette.ToyGreen, "TESTED ON\nSTAIRS", Palette.Shadow, 7),
                    at => Round(at, Palette.Plum, "WORLD\nTOUR\n1 of 1", Palette.Plum)
                };
                for (int i = 0; i < places.Length; i++)
                {
                    var made = new List<GameObject>();
                    for (int k = 0; k < 5; k++)
                    {
                        // Somewhere else while the next one is glued on, or they would lie on top of each other.
                        made.Add(Option(B, "Sticker", null, all[(first + i * 5 + k) % all.Length](places[i])));
                        made[k].transform.SetParent(null, true);
                    }
                    foreach (GameObject one in made) one.transform.SetParent(B.Root.transform, true);
                    Parts.Add((.3f, made.ToArray()));
                }
                return this;
            }

            /// <summary>On the handle, to know it from all the others like it.</summary>
            public Case Tagged(float y = .72f, float x = .5f)
            {
                GameObject band = B.Add(RoundedBox(.05f, .42f, .03f, .01f, 1), V(x, y - .2f, Front - .24f), Palette.Shadow, V(-6, 0, 8)), tag = B.Add(RoundedBox(.34f, .5f, .04f, .02f), V(x + .05f, y - .36f, Front - .28f), Palette.ConsoleCoral, V(-6, 0, 8));
                Transform alone = Lone(B, tag);
                GameObject name = B.Print("IF FOUND\nkeep it", V(x + .05f, y - .36f, Front - .5f), P(.3f, .3f), .8f, Palette.Paper, V(0, 0, 8), alone);
                var bow = new List<GameObject> { B.Add(Capsule(.07f, .14f, 12), V(-.3f, y + .02f, Front - .42f), Palette.NeonPink, smoothness: .5f) };
                foreach (int side in new[] { -1, 1 })
                {
                    bow.Add(B.Add(Extrude(.05f, P(0, -.03f), P(.24f, -.12f), P(.27f, 0), P(.24f, .12f), P(0, .03f)), V(-.3f, y + .03f, Front - .42f), Palette.NeonPink, (Quaternion.Euler(0, 0, side < 0 ? 168 : 12) * Quaternion.Euler(FaceDown)).eulerAngles, .5f));
                    bow.Add(B.Add(RoundedBox(.07f, .34f, .02f, .008f, 1), V(-.3f + side * .08f, y - .18f, Front - .42f), Palette.NeonPink, V(0, 0, side * 18), .5f));
                }
                Parts.Add((.35f, new[] { Option(B, "Tag", null, band, tag, name), Option(B, "Ribbon", null, bow.ToArray()) }));
                return this;
            }

            public GameObject Save(string folder)
            {
                var closed = B.Root.AddComponent<BoxCollider>();
                closed.center = V(0, H / 2, 0);
                closed.size = V(W, H, D);
                Transform interior = B.Pivot("Interior", V(0, Floor, 0));
                SerializedObject bag = New<Bag>(B);
                bag.FindProperty("interior").objectReferenceValue = interior;
                // What is square must not stick out where the bag is round.
                float radius = D / 2 - outer.Where(p => p.x > W / 2 - 1e-3f).Max(p => p.y), margin = 2 * Mathf.Max(.25f, radius - (radius - .12f) / Mathf.Sqrt(2) - .06f);
                bag.FindProperty("interiorSize").vector3Value = V(W - margin, (deep ? H - .12f : Seam - .04f) - Floor, D - margin);
                bag.FindProperty("frontEdge").vector3Value = V(0, 0, Front);
                bag.FindProperty("shell").objectReferenceValue = closed;
                SerializedProperty list = bag.FindProperty("panels");
                list.arraySize = panels.Count;
                for (int i = 0; i < panels.Count; i++)
                {
                    SerializedProperty one = list.GetArrayElementAtIndex(i);
                    one.FindPropertyRelative("part").objectReferenceValue = panels[i].part;
                    one.FindPropertyRelative("viaShift").vector3Value = panels[i].viaShift;
                    one.FindPropertyRelative("viaTurn").vector3Value = panels[i].viaTurn;
                    one.FindPropertyRelative("shift").vector3Value = panels[i].shift;
                    one.FindPropertyRelative("turn").vector3Value = panels[i].turn;
                    one.FindPropertyRelative("from").floatValue = panels[i].from;
                    one.FindPropertyRelative("to").floatValue = panels[i].to;
                }
                list = bag.FindProperty("nets");
                list.arraySize = nets.Count;
                for (int i = 0; i < nets.Count; i++)
                {
                    SerializedProperty one = list.GetArrayElementAtIndex(i);
                    one.FindPropertyRelative("place").objectReferenceValue = nets[i].place;
                    one.FindPropertyRelative("size").vector2Value = nets[i].size;
                    one.FindPropertyRelative("columns").intValue = nets[i].columns;
                    one.FindPropertyRelative("rows").intValue = nets[i].rows;
                }
                Done(B, bag);
                var paints = new List<(bool, Renderer[], Color[])>();
                if (Colours.Length > 0) paints.Add((false, Looks(Skin), Colours));
                if (TrimColours.Length > 0 && Trim.Count > 0) paints.Add((false, Looks(Trim), TrimColours));
                Varies(B, Parts.ToArray(), paints.ToArray());
                return B.Save(folder);
            }
        }

        private static readonly Color[] HardColours = { Palette.Luggage, Palette.Denim, Palette.Shadow, Palette.Umbrella, Palette.ConsoleTeal, Palette.Icing, Palette.Mustard, Palette.Plum, Palette.MachineTrim, Palette.Lavender },
            SoftColours = { Palette.Gunmetal, Palette.RoyalBlue, Palette.Plum, Palette.ClubGreen, Palette.CarpetRed, Palette.Denim }, Leathers = { Palette.Coffee, Palette.Wood, Palette.Timber, Palette.Shadow, Palette.CarpetRed, Palette.ClubGreen };

        /// <summary>All 25. The dull ones come first, and are far more common in every airport.</summary>
        /// <param name="ordinary">How many of them are dull.</param>
        public static GameObject[] Suitcases(string folder, out int ordinary)
        {
            Case[] dull = { Classic(), Cabin(), Holiday(), Split(), Aluminium(), Briefcase(), Weekend(), Backpack(), Duffel(), OldLeather() };
            ordinary = dull.Length;
            return dull.Concat(new[]
            {
                Trunk(), Doctor(), Carpet(), Blue(), Animal(true), Animal(false), Ladybird(), Bananas(), Moving(), Crate(), Toolbox(), HatBox(), Present(), CoolBox(), Picnic()
            }).Select(c => c.Save(folder)).ToArray();
        }

        private static Case Classic()
        {
            var c = new Case("Classic", 5.4f, 3.6f, 1.8f, .7f, 1.18f, Palette.Luggage) { Colours = HardColours };
            c.Rim(Palette.Steel, true);
            c.Wheels();
            c.Handle(Palette.Shadow);
            c.Clasps(Palette.Steel);
            Transform lid = c.Hinged();
            GameObject Ribs(string name, IEnumerable<(Vector3 at, Vector3 size)> ribs) => Option(c.B, name, lid, ribs.Select(r => c.Body(RoundedBox(r.size.x, r.size.y, r.size.z, .05f), r.at, parent: lid)).ToArray());
            c.Parts.Add((0, new[]
            {
                Ribs("Along", new[] { -.7f, 0, .7f }.Select(z => (V(0, c.H, z), V(4.1f, .1f, .2f)))),
                Ribs("Across", Enumerable.Range(0, 7).Select(i => (V(-1.8f + i * .6f, c.H, 0), V(.2f, .1f, 2.7f)))),
                Ribs("Squares", Enumerable.Range(0, 15).Select(i => (V(-1.8f + i % 5 * .9f, c.H, -.9f + i / 5 * .9f), V(.7f, .1f, .7f))))
            }));
            return c.Stickers(0, P(-1.4f, .5f), P(1.45f, .5f)).Tagged();
        }

        private static Case Cabin()
        {
            var c = new Case("Cabin", 4.9f, 3.25f, 1.55f, .55f, .95f, Palette.ConsoleTeal, .7f) { Colours = HardColours.Reverse().ToArray() };
            c.Rim(Palette.Shadow, true, .09f);
            c.Wheels();
            c.Handle(Palette.Gunmetal, .6f, 1.1f);
            Transform lid = c.Hinged();
            for (int i = 0; i < 9; i++) c.Body(RoundedBox(.16f, .09f, 2.3f, .045f), V(-1.72f + i * .43f, c.H, 0), parent: lid);
            for (int i = 0; i < 4; i++) foreach (int side in new[] { -1, 1 }) c.Body(RoundedBox(.16f, .6f, .07f, .035f), V(side * (.9f + i * .28f), .45f, c.Front), default);
            c.B.Glue(Extrude(.01f, RoundedRect(.6f, .2f, .04f)), V(1.5f, c.H + .4f, -1.35f), Palette.Steel, default, .8f, .8f, parent: lid);
            c.Above(lid, "AWOL", 1.5f, -1.35f, P(.5f, .16f), 1, Palette.Shadow);
            return c.Tagged(.6f);
        }

        /// <summary>For two weeks, by somebody who has packed for five.</summary>
        private static Case Holiday()
        {
            var c = new Case("Holiday", 5.6f, 3.9f, 2.1f, .8f, 1.3f, Palette.Plum, .4f) { Colours = HardColours.Skip(3).Concat(HardColours.Take(3)).ToArray(), TrimColours = new[] { Palette.ConsoleYellow, Palette.NeonPink, Palette.ToyGreen, Palette.ToyOrange, Palette.Water } };
            c.Rim(Palette.Gunmetal, true);
            c.Wheels();
            c.Handle(Palette.Shadow, .8f);
            Transform lid = c.Hinged();
            foreach (float z in new[] { -1.2f, -.4f, .4f, 1.2f }) c.Body(RoundedBox(4.5f, .07f, .1f, .035f), V(0, c.H, z), parent: lid);
            // A belt around it, in case the lock has heard about the contents.
            foreach (float x in new[] { -1.15f, 1.15f })
            {
                c.Edge(RoundedBox(.34f, .05f, c.D + .08f, .02f, 1), V(x, c.H + .045f, 0), Palette.ConsoleYellow, parent: lid);
                c.Edge(RoundedBox(.34f, c.H - c.Seam - .02f, .05f, .02f, 1), V(x, (c.H + c.Seam) / 2 + .05f, c.Front - .03f), Palette.ConsoleYellow, parent: lid);
                c.Edge(RoundedBox(.34f, c.Seam, .05f, .02f, 1), V(x, c.Seam / 2, c.Front - .03f), Palette.ConsoleYellow);
                c.B.Add(RoundedBox(.46f, .34f, .09f, .03f), V(x, c.Seam - .12f, c.Front - .07f), Palette.Shadow, smoothness: .4f).XRay(Other, 2);
            }
            return c.Stickers(3, P(-1.75f, .5f), P(1.8f, .5f)).Tagged(.8f);
        }

        /// <summary>Opens down the middle, and both halves want the whole desk.</summary>
        private static Case Split()
        {
            var c = new Case("Split", 5.3f, 3.5f, 1.75f, .6f, 1.55f, Palette.Denim, .6f) { Colours = HardColours.Skip(5).Concat(HardColours.Take(5)).ToArray() };
            c.Wheels();
            c.Handle(Palette.Shadow, .8f);
            (Transform left, Transform right) = c.Winged(.2f);
            foreach ((Transform lid, int side) in new[] { (left, -1), (right, 1) })
            {
                c.B.Add(RoundedBox(.07f, .03f, c.D - .1f, .01f, 1), V(side * .045f, c.H + .008f, 0), Palette.Shadow, smoothness: .1f, parent: lid).XRay(Metal, 1.5f);
                for (int i = 0; i < 3; i++) c.Body(RoundedBox(1.7f - i * .3f, .08f, .16f, .04f), V(side * 1.35f, c.H, -.9f + i * .5f), parent: lid);
                for (int i = 0; i < 2; i++) c.Body(RoundedBox(1.1f + i * .5f, .08f, .16f, .04f), V(side * 1.35f, c.H, .6f + i * .5f), parent: lid);
            }
            c.B.Add(RoundedBox(.3f, .16f, .1f, .03f), V(-.16f, c.H - .1f, c.Front - .04f), Palette.Steel, smoothness: .8f, metallic: .8f, parent: left).XRay(Metal, 2);
            return c.Stickers(6, P(-1.5f, .75f), P(1.5f, .75f)).Tagged(.8f);
        }

        private static Case Aluminium()
        {
            var c = new Case("Aluminium", 5.45f, 3.6f, 1.75f, .3f, 1.1f, Palette.Steel, .7f, .75f) { Colours = new[] { Palette.Steel, Palette.Steel, Palette.Gunmetal, Palette.Sakura, Palette.Cream } };
            c.Rim(Palette.MachineTrim, true, .1f);
            c.Wheels();
            c.Handle(Palette.Shadow);
            c.Clasps(Palette.Gunmetal, 1.6f);
            Transform lid = c.Hinged();
            for (int i = 0; i < 12; i++) c.Body(RoundedBox(4.8f, .05f, .12f, .025f), V(0, c.H, -1.43f + i * .26f), parent: lid);
            for (int i = 0; i < 3; i++) c.Body(RoundedBox(4.8f, .07f, .05f, .024f), V(0, .16f + i * .11f, c.Front));
            foreach (int x in new[] { -1, 1 })
                foreach (int z in new[] { -1, 1 })
                    c.Corner(x, z, c.H - .26f, c.H + .015f, .12f, Palette.Shadow, lid, true);
            c.Patch(RoundedRect(.8f, .18f, .03f), 1.45f, .68f, Palette.Shadow);
            c.Words("RIMOWHY", 1.45f, .68f, P(.7f, .15f), 1.1f, Palette.Paper);
            return c.Stickers(8, P(-1.5f, .65f)).Tagged();
        }

        /// <summary>It has two locks, and the code for both is 000.</summary>
        private static Case Briefcase()
        {
            var c = new Case("Briefcase", 4.9f, 3.25f, 1.42f, .16f, .85f, Palette.Shadow, .45f, 0, Palette.Sand) { Colours = new[] { Palette.Shadow, Palette.Wood, Palette.Coffee, Palette.CarpetRed, Palette.Gunmetal } };
            c.Rim(Palette.PillAmber, true, .06f);
            c.Handle(Palette.Shadow, .5f, 1.2f, .2f);
            Transform lid = c.Hinged();
            foreach (int side in new[] { -1, 1 })
            {
                c.B.Add(RoundedBox(.72f, .22f, .08f, .02f), V(side * 1.5f, c.Seam - .16f, c.Front - .03f), Palette.PillAmber, smoothness: .8f, metallic: .9f).XRay(Metal, 3);
                for (int i = 0; i < 3; i++) c.B.Add(RoundedBox(.11f, .14f, .05f, .01f, 1), V(side * 1.5f - .2f + i * .13f, c.Seam - .16f, c.Front - .06f), Palette.Paper, smoothness: .2f);
                c.Words("0 0 0", side * 1.5f - .07f, c.Seam - .16f, P(.4f, .13f), 1, Palette.Shadow);
                foreach (int z in new[] { -1, 1 }) c.B.Add(RoundedBox(.3f, .07f, .3f, .03f), V(side * (c.W / 2 - .13f), c.H - .01f, z * (c.D / 2 - .13f)), Palette.PillAmber, smoothness: .8f, metallic: .9f, parent: lid);
            }
            c.B.Glue(Ring(.006f, RoundedRect(4.3f, 2.65f, .1f), RoundedRect(4.26f, 2.61f, .09f)), V(0, c.H + .4f, 0), Palette.PillAmber, smoothness: .1f, parent: lid);
            return c.Tagged(.5f);
        }

        private static Case Weekend()
        {
            var c = new Case("Weekend", 5.3f, 3.5f, 1.8f, .5f, 1.72f, Palette.RoyalBlue, 0, 0, Palette.MachineTrim) { Colours = SoftColours };
            c.Wheels();
            Transform[] lid = c.Rolled();
            foreach (Transform piece in new[] { lid[1], lid[3] }) c.B.Add(RoundedBox(4.2f, .03f, .06f, .012f, 1), V(0, c.H + .006f, piece == lid[1] ? .7f : -.7f), Palette.Shadow, smoothness: .1f, parent: piece).XRay(Metal, 1.5f);
            Pocket(c, 3.6f, 1.05f, .68f);
            c.Patch(RoundedRect(1.5f, .24f, .03f), 0, .5f, Palette.Shadow, 0, 0);
            c.Words("SAMSONWRONG", 0, .5f, P(1.4f, .2f), 1.4f, Palette.Steel);
            c.Handle(Palette.Shadow, 1.5f, 1.2f);
            return c.Tagged(1.5f);
        }

        /// <summary>A pocket on the front, with a zip that always stops halfway.</summary>
        private static void Pocket(Case c, float width, float height, float middle, float x = 0)
        {
            c.Body(RoundedBox(width, height, .24f, .1f), V(x, middle, c.Front - .04f));
            c.B.Add(RoundedBox(width - .4f, .035f, .03f, .01f, 1), V(x, middle + height / 2 - .2f, c.Front - .163f), Palette.Steel, smoothness: .7f, metallic: .8f).XRay(Metal, 1.5f);
            c.B.Add(RoundedBox(.06f, .18f, .03f, .01f, 1), V(x + width * .1f, middle + height / 2 - .28f, c.Front - .18f), Palette.Steel, V(0, 0, 12), .7f, .8f).XRay(Metal, 2);
        }

        private static Case Backpack()
        {
            var c = new Case("Backpack", 4.8f, 3.2f, 1.75f, 1, 1.66f, Palette.CarpetRed, 0, 0, Palette.Shadow) { Colours = new[] { Palette.CarpetRed, Palette.Gunmetal, Palette.ToyOrange, Palette.Umbrella, Palette.Denim, Palette.Lavender, Palette.Mustard } };
            Transform[] lid = c.Rolled();
            Pocket(c, 2.5f, 1.1f, .7f);
            c.Patch(RoundedRect(1, .2f, .04f), 0, .55f, Palette.Paper, 0, 0);
            c.Words("EASTPACKED", 0, .55f, P(.94f, .17f), 1.1f, Palette.Shadow);
            // The straps hang over the top, where they get caught in every belt in the world.
            foreach (int side in new[] { -1, 1 })
                for (int i = 1; i < 4; i++) c.B.Add(RoundedBox(.5f, .1f, c.D / 5 + .03f, .045f), V(side * 1.05f, c.H + .035f, c.D / 2 - (i + .5f) * c.D / 5), Palette.Shadow, smoothness: .05f, parent: lid[i]);
            c.Handle(Palette.Shadow, 1.5f, .8f, .1f);
            // A bottle in the side pocket would have been allowed, if it had not been a bottle.
            foreach (int side in new[] { -1, 1 }) c.B.Add(RoundedBox(.2f, .9f, 1.3f, .09f), V(side * (c.W / 2 + .03f), .55f, 0), Palette.Shadow, smoothness: 0);
            return c.Stickers(5, P(1.55f, .9f)).Tagged(1.5f, .3f);
        }

        private static Case Duffel()
        {
            var c = new Case("Duffel", 5.6f, 3.3f, 1.7f, .95f, 1.58f, Palette.Shadow, 0, 0, Palette.Gunmetal) { Colours = new[] { Palette.Shadow, Palette.RoyalBlue, Palette.SodaRed, Palette.ClubGreen, Palette.MachineTrim }, TrimColours = new[] { Palette.ToyGreen, Palette.Paper, Palette.Paper, Palette.ConsoleYellow, Palette.NeonPink } };
            (Transform left, Transform right) = c.Winged(.12f);
            foreach ((Transform lid, int side) in new[] { (left, -1), (right, 1) })
            {
                c.B.Add(RoundedBox(.06f, .03f, c.D - .1f, .01f, 1), V(side * .04f, c.H + .006f, 0), Palette.Steel, smoothness: .6f, metallic: .7f, parent: lid).XRay(Metal, 1.5f);
                for (int i = 0; i < 3; i++) c.Edge(RoundedBox(.14f, .03f, c.D - .7f, .012f, 1), V(side * (.75f + i * .3f), c.H + .004f, 0), Palette.ToyGreen, parent: lid, smoothness: .05f);
            }
            foreach (float x in new[] { -1.15f, 1.15f }) c.Edge(RoundedBox(.22f, 1.5f, .05f, .02f, 1), V(x, .78f, c.Front - .012f), Palette.ToyGreen, smoothness: .05f);
            c.Patch(RoundedRect(1.5f, .42f, .06f), 0, .7f, Palette.Paper);
            c.Words("SPROTS", 0, .7f, P(1.35f, .36f), 2.6f, Palette.Shadow);
            c.Handle(Palette.Gunmetal, 1.3f, 2.2f, .12f);
            return c;
        }

        /// <summary>A strap of leather around a bag that opens at the back, with its buckle.</summary>
        private static void Belt(Case c, Transform lid, float x, Color leather, Color buckle)
        {
            c.B.Add(RoundedBox(.3f, .05f, c.D + .06f, .018f, 1), V(x, c.H + .02f, 0), leather, smoothness: .3f, parent: lid);
            c.B.Add(RoundedBox(.3f, c.H - c.Seam - .02f, .05f, .018f, 1), V(x, (c.H + c.Seam) / 2 + .045f, c.Front - .02f), leather, smoothness: .3f, parent: lid);
            c.B.Add(RoundedBox(.3f, c.Seam - .04f, .05f, .018f, 1), V(x, c.Seam / 2, c.Front - .02f), leather, smoothness: .3f);
            c.B.Add(Ring(.06f, RoundedRect(.44f, .36f, .05f), RoundedRect(.3f, .22f, .03f)), V(x, c.Seam - .3f, c.Front - .06f), buckle, FaceDown, .8f, .9f).XRay(Metal, 4);
            c.B.Add(RoundedBox(.04f, .2f, .03f, .01f, 1), V(x, c.Seam - .24f, c.Front - .1f), buckle, smoothness: .8f, metallic: .9f);
        }

        private static Case OldLeather()
        {
            var c = new Case("Old leather", 5, 3.3f, 1.6f, .18f, 1, Palette.Coffee, .3f, 0, Palette.Sand) { Colours = Leathers };
            c.Rim(Palette.Wood, false);
            c.Handle(Palette.Wood, .65f, 1.1f);
            Transform lid = c.Hinged();
            foreach (float x in new[] { -1.35f, 1.35f }) Belt(c, lid, x, Palette.BananaBruise, Palette.PillAmber);
            foreach (int x in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 }) c.Corner(x, z, c.H - .3f, c.H + .015f, .28f, Palette.BananaBruise, lid, true);
            return c.Stickers(2, P(-1.95f, .42f), P(1.97f, .42f)).Tagged(.65f, .35f);
        }

        /// <summary>The pattern is there so that nobody can miss what it did not cost.</summary>
        private static Case Trunk()
        {
            var c = new Case("Trunk", 5.6f, 3.8f, 2.1f, .1f, 1.35f, Palette.Wood, .3f, 0, Palette.CarpetRed) { Colours = new[] { Palette.Wood, Palette.BananaBruise, Palette.Shadow, Palette.ClubGreen } };
            c.Rim(Palette.PillAmber, true, .12f);
            c.Handle(Palette.Timber, .85f, 1.2f, .2f);
            Transform lid = c.Hinged();
            for (int i = 0; i < 20; i++) c.Above(lid, i % 2 == 0 ? "LF" : "<size=70%>x</size>", -2.1f + i % 5 * 1.05f, -1.3f + i / 5 * .87f, P(.6f, .5f), 3, Palette.Ochre);
            foreach (float x in new[] { -2.1f, -1.25f, 1.25f, 2.1f }) c.Words(x < -2 || x > 2 ? "LF" : "x", x, .55f, P(.6f, .5f), 3, Palette.Ochre);
            c.Words("LOUIS FUTON", 0, .22f, P(1.6f, .24f), 1.6f, Palette.Ochre);
            foreach (int x in new[] { -1, 1 })
            {
                foreach (int z in new[] { -1, 1 })
                {
                    c.Corner(x, z, c.H - .34f, c.H + .015f, .32f, Palette.PillAmber, lid, true, .8f, .9f);
                    c.Corner(x, z, .01f, .36f, .32f, Palette.PillAmber, null, false, .8f, .9f);
                }
                c.B.Add(RoundedBox(.5f, .6f, .1f, .03f), V(x * 1.6f, c.Seam, c.Front - .05f), Palette.PillAmber, smoothness: .8f, metallic: .9f).XRay(Metal, 2);
            }
            return c;
        }

        /// <summary>Makes house calls, mostly to other houses.</summary>
        private static Case Doctor()
        {
            var c = new Case("Doctor", 4.9f, 3.3f, 1.85f, .7f, 1.72f, Palette.Shadow, .4f, 0, Palette.CarpetRed) { Colours = new[] { Palette.Shadow, Palette.Wood, Palette.Coffee, Palette.Plum } };
            (Transform front, Transform back) = c.Jaws(.13f);
            foreach ((Transform lid, int side) in new[] { (front, -1), (back, 1) })
            {
                c.B.Add(RoundedBox(c.W - .6f, .1f, .09f, .03f), V(0, c.H + .01f, side * .055f), Palette.PillAmber, smoothness: .8f, metallic: .9f, parent: lid).XRay(Metal, 3);
                c.B.Add(Extrude(.12f, Arch(1.7f, .62f, .13f)), V(0, c.H - .02f, side * .28f), Palette.BananaBruise, V(-90, 0, 0), .4f, parent: lid).XRay(Other, 2);
            }
            c.B.Add(RoundedBox(.36f, .12f, .3f, .04f), V(0, c.H + .05f, -.15f), Palette.PillAmber, smoothness: .8f, metallic: .9f, parent: front).XRay(Metal, 3);
            foreach (int side in new[] { -1, 1 }) c.B.Add(RoundedBox(.7f, .9f, .05f, .02f, 1), V(side * 1.35f, .5f, c.Front - .01f), Palette.BananaBruise, smoothness: .4f);
            c.Patch(RoundedRect(1.1f, .34f, .03f), 0, 1.1f, Palette.PillAmber, 0, .7f);
            c.Words("DR. WHOEVER", 0, 1.1f, P(1, .28f), 1.3f, Palette.Wood);
            return c;
        }

        private static Case Carpet()
        {
            var c = new Case("Carpet", 5.3f, 3.5f, 1.85f, .5f, 1.73f, Palette.CarpetRed, 0, 0, Palette.Timber) { Colours = new[] { Palette.CarpetRed, Palette.ClubGreen, Palette.Plum, Palette.DeepSea, Palette.Mustard } };
            (Transform front, Transform back) = c.Jaws();
            void Flower(Vector3 at, Vector3 euler, Transform parent, int kind)
            {
                Color petal = new[] { Palette.Sakura, Palette.Cream, Palette.ToyOrange }[kind % 3];
                Quaternion turn = Quaternion.Euler(euler);
                for (int i = 0; i < 5; i++) c.B.Glue(Extrude(.006f, Ellipse(.17f, .25f, 14)), at + turn * (Quaternion.Euler(0, i * 72, 0) * V(0, 0, .17f)), petal, (turn * Quaternion.Euler(0, i * 72, 0)).eulerAngles, 0, parent: parent);
                c.B.Glue(Extrude(.006f, Ellipse(.15f, .15f, 14)), at, Palette.ConsoleYellow, euler, 0, parent: parent);
            }
            for (int i = 0; i < 5; i++)
            {
                Flower(V(-2 + i, i % 2 == 0 ? .5f : 1.15f, c.Front - .4f), FaceDown, null, i);
                Flower(V(-2 + i, c.H + .3f, i % 2 == 0 ? -1.15f : -.6f), default, front, i + 1);
                Flower(V(-2 + i, c.H + .3f, i % 2 == 0 ? .6f : 1.15f), default, back, i + 2);
            }
            foreach ((Transform lid, int side) in new[] { (front, -1), (back, 1) })
            {
                c.B.Add(RoundedBox(c.W - .5f, .08f, .12f, .03f), V(0, c.H + .005f, side * .07f), Palette.Wood, smoothness: .4f, parent: lid).XRay(Other, 2);
                c.B.Add(Extrude(.12f, Arch(1.5f, .55f, .12f)), V(0, c.H - .02f, side * .25f), Palette.Wood, V(-90, 0, 0), .4f, parent: lid).XRay(Other, 2);
            }
            return c;
        }

        /// <summary>Everybody has nine of them at home, and nobody has ever bought one.</summary>
        private static Case Blue()
        {
            var c = new Case("Blue", 5.5f, 3.6f, 1.9f, .08f, 1.84f, Palette.RoyalBlue, .5f, 0, Palette.RoyalBlue);
            (Transform front, Transform back) = c.Jaws(.05f);
            foreach (float x in new[] { -1.5f, 1.5f })
            {
                c.B.Add(RoundedBox(.3f, c.H - .06f, .04f, .015f, 1), V(x, c.H / 2 - .03f, c.Front - .008f), Palette.ConsoleYellow, smoothness: .3f);
                c.B.Add(RoundedBox(.3f, .04f, c.D / 2 - .1f, .015f, 1), V(x, c.H + .008f, -c.D / 4), Palette.ConsoleYellow, smoothness: .3f, parent: front);
                c.B.Add(RoundedBox(.3f, .04f, c.D / 2 - .1f, .015f, 1), V(x, c.H + .008f, c.D / 4), Palette.ConsoleYellow, smoothness: .3f, parent: back);
            }
            c.Patch(Ellipse(1.5f, .8f), 0, .95f, Palette.ConsoleYellow);
            c.Words("IDEA", 0, .97f, P(1.1f, .5f), 4, Palette.RoyalBlue);
            c.Words("some assembly required", 0, .38f, P(2, .2f), 1.2f, Palette.ConsoleYellow);
            return c;
        }

        /// <summary>For people who are small enough to ride on it. The pig, or else the frog.</summary>
        private static Case Animal(bool pig)
        {
            Color fur = pig ? Palette.Icing : Palette.ToyGreen;
            var c = new Case(pig ? "Pig" : "Frog", 4.1f, 2.95f, 1.6f, .9f, 1, fur, .55f, 0, pig ? Palette.Sakura : Palette.Cream);
            c.Rim(pig ? Palette.BrickButton : Palette.Umbrella, false, .09f);
            Transform lid = c.Hinged();
            foreach (int side in new[] { -1, 1 })
            {
                if (pig)
                {
                    c.Body(Extrude(.12f, P(-.3f, 0), P(.3f, 0), P(.16f, .3f), P(0, .42f), P(-.16f, .3f)), V(side * 1.1f, c.H - .06f, -.9f), V(-90 + 25, side * 12, 0), lid);
                    c.B.Add(Capsule(.12f, .24f, 16), V(side * .85f, 1.22f, c.Front - .02f), Palette.Shadow, smoothness: .8f, parent: lid);
                    c.B.Add(Capsule(.035f, .07f, 10), V(side * .85f + .03f, 1.27f, c.Front - .13f), Palette.Paper, smoothness: .8f, parent: lid);
                    c.B.Add(Cylinder(.09f, .04f, 16), V(side * .17f, .62f, c.Front - .25f), Palette.BrickButton, FaceUp, .3f);
                }
                else
                {
                    c.Body(Lathe(24, true, Enumerable.Range(0, 9).Select(i => i * Mathf.PI / 16).Select(a => P(Mathf.Cos(a) * .36f, Mathf.Sin(a) * .44f - .03f)).Prepend(P(0, -.03f)).ToArray()), V(side * .85f, c.H, -.9f), default, lid);
                    c.B.Add(Capsule(.22f, .44f, 20), V(side * .85f, c.H + .2f, -1.08f), Palette.Paper, smoothness: .7f, parent: lid);
                    c.B.Add(Capsule(.11f, .22f, 16), V(side * .85f, c.H + .22f, -1.21f), Palette.Shadow, smoothness: .8f, parent: lid);
                    c.B.Add(Cylinder(.04f, .03f, 10), V(side * .14f, .78f, c.Front - .005f), Palette.Umbrella, FaceUp);
                }
            }
            if (pig) c.B.Add(Extrude(.25f, Ellipse(.72f, .5f)), V(0, .62f, c.Front - .11f), Palette.Sakura, FaceDown, .4f).XRay(Other, 1);
            // It has been smiling since the factory.
            Vector3[] smile = Enumerable.Range(0, 13).Select(i => (i / 6f - 1) * 1f).Select(x => V(x * (pig ? .5f : 1.05f), (pig ? .18f : .3f) + x * x * (pig ? .1f : .24f), c.Front - .01f)).ToArray();
            c.B.Add(Tube(smile, Enumerable.Repeat(.035f, 13).ToArray(), 8), Vector3.zero, pig ? Palette.BrickButton : Palette.Umbrella, smoothness: .3f);
            return c;
        }

        /// <summary>Takes off at the top.</summary>
        private static Case Ladybird()
        {
            var c = new Case("Ladybird", 4.1f, 3.2f, 1.6f, 1, 1.36f, Palette.SodaRed, .7f, 0, Palette.Shadow) { Colours = new[] { Palette.SodaRed, Palette.SodaRed, Palette.ConsoleYellow, Palette.ToyOrange } };
            (Transform left, Transform right) = c.Winged(.24f);
            foreach ((Transform lid, int side) in new[] { (left, -1), (right, 1) })
            {
                foreach (Vector3 at in new[] { V(.5f, .34f, .85f), V(1.2f, .3f, .45f), V(.6f, .4f, 0), V(1.35f, .26f, -.4f), V(.55f, .3f, -.85f) }) c.B.Glue(Extrude(.012f, Ellipse(at.y * 1.4f, at.y * 1.4f)), V(side * at.x, c.H + .4f, at.z), Palette.Shadow, default, .6f, parent: lid);
                c.B.Add(Capsule(.17f, .34f, 18), V(side * .5f, 1.02f, c.Front - .2f), Palette.Paper, smoothness: .8f);
                c.B.Add(Capsule(.09f, .18f, 14), V(side * .47f, 1.04f, c.Front - .33f), Palette.Shadow, smoothness: .8f);
                c.B.Add(Tube(new[] { V(side * .3f, 1.2f, c.Front - .1f), V(side * .42f, 1.5f, c.Front - .2f), V(side * .62f, 1.66f, c.Front - .26f) }, new[] { .03f, .03f, .03f }, 8), Vector3.zero, Palette.Shadow);
                c.B.Add(Capsule(.07f, .14f, 12), V(side * .64f, 1.68f, c.Front - .26f), Palette.Shadow, smoothness: .5f);
            }
            c.B.Add(Extrude(.22f, Ellipse(1.8f, 1.15f, 40)), V(0, .76f, c.Front - .07f), Palette.Shadow, FaceDown, .6f).XRay(Other, .6f);
            return c;
        }

        /// <summary>From a supermarket, where nobody saw anything.</summary>
        private static Case Bananas()
        {
            var c = new Case("Bananas", 5.3f, 3.5f, 1.85f, .03f, 1.74f, Palette.Cardboard, .05f, 0, Palette.Crust) { Colours = new[] { Palette.Cardboard, Palette.Sand, Palette.Crust } };
            (Transform front, Transform back) = c.Flaps();
            Tapes(c, front, back);
            c.Patch(RoundedRect(5.1f, .5f, .02f), 0, 1.3f, Palette.ConsoleYellow, 0, .1f);
            c.Patch(RoundedRect(5.1f, .1f, .02f), 0, .96f, Palette.RoyalBlue, 0, .1f);
            c.Words("CHIQUITTER", 0, 1.3f, P(3, .44f), 3.4f, Palette.RoyalBlue);
            c.Words("bananas (formerly)", 1.3f, .45f, P(2, .3f), 1.6f, Palette.Shadow);
            foreach (float x in new[] { -1.4f }) c.Patch(RoundedRect(.95f, .3f, .14f), x, .5f, Palette.BananaBruise);
            return c;
        }

        private static void Tapes(Case c, Transform front, Transform back)
        {
            // One strip along the middle, which gives up as soon as somebody looks at it.
            foreach ((Transform lid, int side) in new[] { (front, -1), (back, 1) }) c.B.Add(RoundedBox(c.W - .02f, .012f, .14f, .004f, 1), V(0, c.H + .004f, side * .078f), Palette.Ochre, smoothness: .7f, parent: lid);
        }

        private static Case Moving()
        {
            var c = new Case("Moving", 5.6f, 3.8f, 2.1f, .03f, 1.99f, Palette.Cardboard, .05f, 0, Palette.Crust) { Colours = new[] { Palette.Sand, Palette.Cardboard, Palette.Passenger } };
            (Transform front, Transform back) = c.Flaps();
            Tapes(c, front, back);
            c.Words("KITCHEN\nBOOKS\nMISC.", -1.3f, 1.05f, P(2.2f, 1.5f), 4, Palette.Shadow);
            foreach (int i in new[] { 0, 1 }) c.Patch(RoundedRect(1.75f - i * .3f, .05f, .02f), -1.3f, 1.5f - i * .47f, Palette.Shadow, 2 - i * 5);
            c.Words("THIS SIDE UP", 1.5f, 1.45f, P(1.7f, .3f), 2, Palette.SodaRed, 180);
            foreach (float x in new[] { 1.1f, 1.9f }) c.Patch(new[] { P(0, .3f), P(-.22f, .02f), P(-.09f, .02f), P(-.09f, -.3f), P(.09f, -.3f), P(.09f, .02f), P(.22f, .02f) }, x, .8f, Palette.SodaRed, 180, .05f);
            return c;
        }

        private static Case Crate()
        {
            var c = new Case("Crate", 5.2f, 3.5f, 1.8f, .03f, 1.69f, Palette.Timber, .1f, 0, Palette.Sand) { Colours = new[] { Palette.Timber, Palette.Sand, Palette.Ochre } };
            Transform lid = c.Loose(true);
            for (int i = 0; i < 5; i++) c.Body(RoundedBox(c.W - .06f, .07f, .62f, .02f, 1), V(0, c.H + .02f, -1.36f + i * .68f), parent: lid);
            for (int i = 0; i < 3; i++) c.Body(RoundedBox(c.W - .02f, .46f, .07f, .02f, 1), V(0, .3f + i * .52f, c.Front - .02f));
            foreach (int side in new[] { -1, 1 })
            {
                c.B.Add(RoundedBox(.34f, 1.62f, .08f, .02f, 1), V(side * (c.W / 2 - .2f), .84f, c.Front - .08f), Palette.Mud, smoothness: .1f);
                for (int i = 0; i < 3; i++) c.B.Add(Cylinder(.04f, .03f, 10), V(side * (c.W / 2 - .2f), .3f + i * .52f, c.Front - .13f), Palette.Steel, FaceUp, .6f, .8f).XRay(Metal, 2);
                c.B.Add(Tube(Enumerable.Range(0, 9).Select(i => i / 4f - 1).Select(t => V(side * (c.W / 2 + .03f + .2f * (1 - t * t)), 1.1f - .22f * (1 - t * t), t * .45f)).ToArray(), Enumerable.Repeat(.05f, 9).ToArray(), 10), Vector3.zero, Palette.Sand, smoothness: 0);
            }
            // One word to a plank, so that no letter falls between two.
            c.Words("NOTHING", 0, 1.34f, P(3, .4f), 4, Palette.Wood);
            c.Words("IMPORTANT", 0, .82f, P(3, .4f), 4, Palette.Wood);
            return c;
        }

        private static Case Toolbox()
        {
            var c = new Case("Toolbox", 4.9f, 3.2f, 1.6f, .1f, 1.44f, Palette.SodaRed, .6f, .3f, Palette.Gunmetal) { Colours = new[] { Palette.SodaRed, Palette.RoyalBlue, Palette.SafetyYellow, Palette.Gunmetal } };
            (Transform left, Transform right) = c.Winged(.16f);
            foreach ((Transform lid, int side) in new[] { (left, -1), (right, 1) })
            {
                for (int i = 0; i < 3; i++) c.Body(RoundedBox(.1f, .05f, 2.7f, .02f), V(side * (.85f + i * .5f), c.H, 0), parent: lid);
                c.B.Add(Extrude(.1f, Arch(1.9f, .4f, .11f)), V(side * .16f, c.H - .01f, 0), Palette.Steel, V(-90, 90, 0), .7f, .8f, parent: lid).XRay(Metal, 2);
                c.B.Add(RoundedBox(.28f, .5f, .1f, .03f), V(side * 1.7f, c.H - .25f, c.Front - .04f), Palette.Steel, smoothness: .7f, metallic: .8f).XRay(Metal, 2);
            }
            c.Patch(RoundedRect(2.2f, .5f, .04f), 0, .7f, Palette.Shadow);
            c.Words("TOOLS\n<size=45%>and sandwiches</size>", 0, .7f, P(2, .46f), 2.6f, Palette.SafetyYellow);
            return c;
        }

        private static Case HatBox()
        {
            const float round = 1.3f;
            var c = new Case("Hat box", 4.6f, 3.7f, 1.75f, round, 1.64f, Palette.Sakura, .25f, 0, Palette.Cream) { Colours = new[] { Palette.Sakura, Palette.PaleMint, Palette.Cream, Palette.Lavender, Palette.Aqua }, TrimColours = new[] { Palette.BrickButton, Palette.ClubGreen, Palette.Shadow, Palette.Plum, Palette.RoyalBlue } };
            void Stripe(Vector3 at, Vector3 outwards) => c.Edge(RoundedBox(.16f, 1.1f, .03f, .01f, 1), at + V(0, .62f, 0), Palette.BrickButton, Quaternion.LookRotation(outwards).eulerAngles);
            for (int i = 0; i < 24; i++)
            {
                float a = (i + .5f) * Mathf.PI / 12;
                Vector3 outwards = V(Mathf.Cos(a), 0, Mathf.Sin(a));
                Stripe(V(Mathf.Sign(outwards.x) * (c.W / 2 - round), 0, Mathf.Sign(outwards.z) * (c.D / 2 - round)) + outwards * round, outwards);
            }
            foreach (int side in new[] { -1, 1 })
            {
                for (int i = -2; i < 3; i++) Stripe(V(i * .39f, 0, side * c.D / 2), V(0, 0, side));
                for (int i = -1; i < 2; i++) Stripe(V(side * c.W / 2, 0, i * .36f), V(side, 0, 0));
            }
            Transform lid = c.Loose(false, .36f);
            BigBow(c, lid, V(0, c.H, 0), 1);
            return c;
        }

        /// <summary>In the second colour, on top of a lid.</summary>
        private static void BigBow(Case c, Transform lid, Vector3 at, float size)
        {
            c.Edge(Capsule(.16f * size, .32f * size, 16), at + V(0, .1f, 0), Palette.SodaRed, parent: lid, smoothness: .5f);
            foreach (int side in new[] { -1, 1 })
            {
                Vector2[] loop = new[] { P(0, -.08f), P(.3f, -.26f), P(.55f, -.3f), P(.7f, -.2f), P(.74f, 0), P(.7f, .2f), P(.55f, .3f), P(.3f, .26f), P(0, .08f) }.Select(p => p * size).ToArray();
                c.Edge(Extrude(.13f * size, loop), at + V(0, .11f * size, 0), Palette.SodaRed, V(0, side < 0 ? 180 : 0, 14), lid, .5f);
                c.Edge(Extrude(.02f * size, loop.Select(p => P(p.x * .6f + .2f * size, p.y * .55f)).ToArray()), at + V(0, .11f * size, 0) + Quaternion.Euler(0, side < 0 ? 180 : 0, 14) * V(0, .07f * size, 0), Palette.SodaRed, V(0, side < 0 ? 180 : 0, 14), lid, .2f);
                c.Edge(RoundedBox(.17f * size, .04f, .8f * size, .015f, 1), at + V(side * .24f * size, .03f, -.42f * size), Palette.SodaRed, V(0, side * -28, 0), lid, .5f);
            }
        }

        /// <summary>Wrapped at home, and about to be unwrapped here.</summary>
        private static Case Present()
        {
            var c = new Case("Present", 5.1f, 3.4f, 1.75f, .04f, 1.64f, Palette.ConsoleTeal, .6f, 0, Palette.Paper) { Colours = new[] { Palette.ConsoleTeal, Palette.NeonPink, Palette.Umbrella, Palette.RoyalBlue, Palette.Paper }, TrimColours = new[] { Palette.ConsoleYellow, Palette.Paper, Palette.SodaRed, Palette.PillAmber, Palette.SodaRed } };
            for (int i = 0; i < 16; i++)
            {
                float x = -2.25f + i % 8 * .64f;
                if (Mathf.Abs(x) > .4f) Trimmed(c.Patch(Ellipse(.2f, .2f, 16), x, .35f + i / 8 * .5f + i % 2 * .2f, Palette.ConsoleYellow));
            }
            void Trimmed(GameObject part) => c.Trim.Add(part);
            c.Edge(RoundedBox(.42f, 1.3f, .04f, .015f, 1), V(0, .66f, c.Front - .01f), Palette.ConsoleYellow, smoothness: .6f);
            Transform lid = c.Loose(false, .32f);
            for (int i = 0; i < 24; i++)
            {
                float x = -2.2f + i % 6 * .88f, z = -1.3f + i / 6 * .86f + i % 2 * .1f;
                if (Mathf.Abs(x) > .4f && Mathf.Abs(z) > .35f) Trimmed(c.B.Glue(Extrude(.008f, Ellipse(.2f, .2f, 16)), V(x, c.H + .3f, z), Palette.ConsoleYellow, parent: lid));
            }
            c.Edge(RoundedBox(.42f, .04f, c.D + .15f, .015f, 1), V(0, c.H + .01f, 0), Palette.ConsoleYellow, parent: lid, smoothness: .6f);
            c.Edge(RoundedBox(c.W + .15f, .05f, .42f, .015f, 1), V(0, c.H + .01f, 0), Palette.ConsoleYellow, parent: lid, smoothness: .6f);
            c.Edge(RoundedBox(.42f, .36f, .04f, .015f, 1), V(0, c.H - .2f, c.Front - .07f), Palette.ConsoleYellow, parent: lid, smoothness: .6f);
            BigBow(c, lid, V(0, c.H + .03f, 0), 1.25f);
            c.B.Add(RoundedBox(.95f, .03f, .5f, .01f, 1), V(1.1f, c.H + .05f, -.95f), Palette.Paper, V(0, 14, 0), .1f, parent: lid);
            c.Above(lid, "To: whoever\nopens this", 1.1f, -.95f, P(.85f, .42f), 1.3f, Palette.Shadow, 14);
            return c;
        }

        private static Case CoolBox()
        {
            var c = new Case("Cool box", 5.3f, 3.6f, 2, .35f, 1.89f, Palette.DeepSea, .5f, 0, Palette.Paper) { Colours = new[] { Palette.DeepSea, Palette.SodaRed, Palette.Jade, Palette.ToyOrange } };
            Transform lid = c.Loose(false, .3f);
            c.B.Add(RoundedBox(4.5f, .1f, 2.8f, .045f), V(0, c.H + .01f, 0), Palette.Paper, smoothness: .5f, parent: lid);
            c.B.Glue(Extrude(.02f, RoundedRect(1.2f, .8f, .3f)), V(-1.3f, c.H + .4f, .5f), Palette.MachineTrim, parent: lid);
            c.B.Add(RoundedBox(4.3f, .22f, .1f, .04f), V(0, .3f, c.Front - .02f), Palette.Paper, smoothness: .5f);
            foreach (int side in new[] { -1, 1 }) c.B.Add(RoundedBox(.12f, .2f, 1.5f, .05f), V(side * (c.W / 2 + .03f), 1.2f, 0), Palette.Paper, smoothness: .5f);
            c.Patch(RoundedRect(1.9f, .7f, .08f), 0, .95f, Palette.Paper);
            c.Words("JUST LUNCH\n<size=45%>please stop asking</size>", 0, .95f, P(1.75f, .62f), 2.4f, Palette.DeepSea);
            return c;
        }

        private static Case Picnic()
        {
            var c = new Case("Picnic", 5.1f, 3.4f, 1.7f, .25f, 1.58f, Palette.Ochre, .15f, 0, Palette.Cream) { Colours = new[] { Palette.Ochre, Palette.Sand, Palette.Timber } };
            (Transform left, Transform right) = c.Winged(.12f);
            // Woven by somebody with more patience than the one who is carrying it.
            for (int row = 0; row < 5; row++)
                for (int i = 0; i < 15; i++)
                    if ((row + i) % 2 == 0) c.Body(RoundedBox(.36f, .2f, .07f, .03f), V(-2.24f + i * .32f, .2f + row * .25f, c.Front));
            foreach ((Transform lid, int side) in new[] { (left, -1), (right, 1) })
            {
                for (int row = 0; row < 10; row++)
                    for (int i = 0; i < 7; i++)
                        if ((row + i) % 2 == 0) c.Body(RoundedBox(.36f, .07f, .25f, .03f), V(side * (.28f + i * .32f), c.H, -1.35f + row * .3f), parent: lid);
                // The cloth that hangs out. It has met the jam.
                for (int i = 0; i < 4; i++) c.B.Add(RoundedBox(.32f, .5f - i % 2 * .1f, .03f, .012f, 1), V(side * (.9f + i * .33f), c.H - .3f, c.Front - .06f), i % 2 == 0 ? Palette.SodaRed : Palette.Paper, V(0, 0, i * 3 - 4), 0, parent: lid);
            }
            c.B.Add(Extrude(.22f, Arch(2.2f, .75f, .1f, 24)), V(0, 1.05f, c.Front - .03f), Palette.Timber, V(0, 180, 0), .2f).XRay(Other, 1.5f);
            return c;
        }
    }
}
