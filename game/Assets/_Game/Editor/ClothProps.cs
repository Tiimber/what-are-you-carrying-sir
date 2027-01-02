using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using Wayc.Game;
using static Wayc.Game.Shapes;
using static Wayc.Game.XRayMaterial;

namespace Wayc.EditorTools
{
    /// <summary>Everything that is folded: clothes, towels, and the pages of books.</summary>
    internal static partial class ItemProps
    {
        /// <summary>Text on the underside, which can be read once the thing has been turned over like a page.</summary>
        private static readonly Vector3 Underneath = Quaternion.LookRotation(Vector3.up, Vector3.forward).eulerAngles;

        /// <summary>
        /// Clothes are made flat, and then folded by the same sums that unfold them in the game. The middle of the front
        /// stays where it is, so collars and buttons can be put straight on it.
        /// </summary>
        private sealed class Tailor
        {
            private const float Thick = .05f;
            private readonly PropBuilder b;
            private readonly Bending.Fold[] folds;
            private readonly List<MeshFilter> parts = new List<MeshFilter>();
            private readonly List<Mesh> flat = new List<Mesh>();
            private readonly List<GameObject> flaws = new List<GameObject>();
            private MeshRenderer print;
            private readonly List<Vector3[]> outlines = new List<Vector3[]>();
            private float lowest;

            public Transform Front { get; }

            public Tailor(PropBuilder b, params Bending.Fold[] folds)
            {
                this.b = b;
                this.folds = folds;
                Front = b.Pivot("Cloth", Vector3.zero);
            }

            private GameObject Fold(Mesh mesh, Color colour, float smoothness, float metallic = 0)
            {
                b.Keep(mesh);
                flat.Add(mesh);
                Mesh folded = UnityEngine.Object.Instantiate(mesh);
                folded.vertices = mesh.vertices.Select(p => Bending.Unfold(p, folds, 0)).ToArray();
                folded.RecalculateNormals();
                folded.RecalculateBounds();
                lowest = Mathf.Min(lowest, folded.bounds.min.y);
                GameObject part = b.Add(folded, Vector3.zero, colour, smoothness: smoothness, metallic: metallic, parent: Front);
                parts.Add(part.GetComponent<MeshFilter>());
                return part;
            }

            private float[] FoldsAlong(bool x) => folds.Where(f => Mathf.Abs(x ? f.away.x : f.away.y) > .5f).Select(f => x ? f.at.x : f.at.y).ToArray();

            /// <param name="rows">How far up (X), and from where to where (Y and Z), from the top down.</param>
            public GameObject Piece(Color colour, float density, float raised, params Vector3[] rows) => Pieces(colour, density, raised, new[] { rows });

            /// <summary>Many pieces of the same colour, such as ribs or a fringe.</summary>
            public GameObject Pieces(Color colour, float density, float raised, IEnumerable<Vector3[]> all)
            {
                if (density > 0 && raised == 0) outlines.AddRange(all);
                Mesh mesh = Merge(all.Select(rows => (Cloth(rows, raised > 0 ? .02f : Thick, (x, z) => Bending.Crease(x, z) + raised, FoldsAlong(true), FoldsAlong(false)), Matrix4x4.identity)));
                GameObject part = Fold(mesh, colour, .04f);
                return density > 0 ? part.XRay(Other, density) : part;
            }

            /// <summary>A dashed line, a little outside the cloth.</summary>
            public void Stitch(Color colour, params Vector2[] line) => Stitch(0, colour, line);

            public void Stitch(float above, Color colour, params Vector2[] line)
            {
                var vertices = new List<Vector3>();
                var triangles = new List<int>();
                for (int i = 0; i + 1 < line.Length; i++)
                {
                    Vector2 way = (line[i + 1] - line[i]).normalized, side = new Vector2(-way.y, way.x) * .011f;
                    for (float at = .03f; at < (line[i + 1] - line[i]).magnitude - .05f; at += .09f)
                    {
                        int k = vertices.Count;
                        foreach (Vector2 corner in new[] { way * at - side, way * at + side, way * (at + .055f) + side, way * (at + .055f) - side })
                        {
                            Vector2 p = line[i] + corner;
                            vertices.Add(new Vector3(p.x, Bending.Crease(p.x, p.y) + Thick / 2 + .007f + above, p.y));
                        }
                        triangles.AddRange(new[] { k, k + 1, k + 2, k, k + 2, k + 3 });
                    }
                }
                var mesh = new Mesh();
                mesh.SetVertices(vertices);
                mesh.SetTriangles(triangles, 0);
                mesh.RecalculateNormals();
                mesh.RecalculateBounds();
                Fold(mesh, colour, .05f);
            }

            /// <summary>Something flat on the front. It gets the creases of the cloth, and is folded and swings together with it.</summary>
            /// <param name="at">X and Z on the cloth, and in Y how far its middle is above it.</param>
            public GameObject Lay(Mesh mesh, Vector3 at, Color colour, float smoothness = .05f, float metallic = 0) =>
                Fold(Bending.Drape(mesh, P(at.x, at.z), Thick / 2 + at.y), colour, smoothness, metallic);

            /// <summary>Printed on the cloth.</summary>
            public GameObject Print(string words, Vector2 at, Vector2 area, float size, Color ink, float above = .006f)
            {
                GameObject print = b.Bake(b.Text(words, new Vector3(at.x, 0, at.y), area, size, ink, FaceUp, Front));
                var filter = print.GetComponent<MeshFilter>();
                Mesh straight = filter.sharedMesh;
                Matrix4x4 into = Matrix4x4.TRS(print.transform.localPosition, print.transform.localRotation, Vector3.one);
                straight.vertices = straight.vertices.Select(into.MultiplyPoint3x4).ToArray();
                print.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
                Bending.Drape(straight, Vector2.zero, Thick / 2 + above);
                Mesh folded = UnityEngine.Object.Instantiate(straight);
                folded.vertices = straight.vertices.Select(p => Bending.Unfold(p, folds, 0)).ToArray();
                folded.RecalculateBounds();
                filter.sharedMesh = b.Keep(folded);
                parts.Add(filter);
                flat.Add(straight);
                return print;
            }

            /// <summary>Something that is a part of the cloth, and ends where the cloth ends.</summary>
            private GameObject Patch(Vector2[] shape, Vector2 at, Color colour, float above, Vector2 middle)
            {
                Vector3[] piece = outlines.First(rows => { var (from, to) = Bending.Across(rows, middle.y); return middle.x > from && middle.x < to; });
                float reach = shape.Max(p => Mathf.Abs(p.x)) + .02f;
                var (left, right) = Bending.Across(piece, at.y);
                at.x = Mathf.Clamp(at.x, left + reach, right - reach);
                return Lay(Extrude(.006f, shape), V(at.x, above, at.y), colour);
            }

            /// <summary>A field on the front for one of the prints, which all lie on the same picture.</summary>
            public void Printed(Vector2 middle)
            {
                GameObject part = Lay(Extrude(.006f, RoundedRect(CardWidth, CardHeight, .07f)), V(middle.x, .006f, middle.y), Palette.Paper, .08f);
                Mesh straight = flat[flat.Count - 1];
                straight.uv = part.GetComponent<MeshFilter>().sharedMesh.uv = straight.vertices.Select(p => P((p.x - middle.x) / CardWidth + .5f, (p.z - middle.y) / CardHeight + .5f)).ToArray();
                print = part.GetComponent<MeshRenderer>();
                print.sharedMaterial = PrintSheet();
            }

            private static Vector2[] Blob(float size, float uneven, float phase) => Enumerable.Range(0, 30).Select(i => i * Mathf.PI / 15)
                .Select(a => new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (size / 2 * (1 + uneven * (Mathf.Sin(a * 3 + phase) + .6f * Mathf.Sin(a * 5 - phase))))).ToArray();

            /// <summary>What can be wrong with it, on the part that nobody sees in the bag. The stain comes first, then a hole, and then things to read.</summary>
            /// <param name="slogans">With a bar between them.</param>
            public Tailor Flawed(Vector2 stain, Vector2 hole, Vector2 words, string slogans, Color ink, Vector2 area, Color? label = null)
            {
                GameObject Group(string name, params GameObject[] things)
                {
                    var group = new GameObject(name);
                    group.transform.SetParent(Front, false);
                    foreach (GameObject thing in things) thing.transform.SetParent(group.transform, false);
                    flaws.Add(group);
                    return group;
                }
                Group("Stain", Patch(Blob(.72f, .09f, 1), stain, Palette.Coffee, .006f, stain), Patch(Blob(.56f, .11f, 1.3f), stain + P(.02f, .03f), Palette.Cardboard, .016f, stain),
                    Patch(Blob(.13f, .1f, 2), stain + P(.48f, -.22f), Palette.Coffee, .006f, stain), Patch(Blob(.09f, .1f, 3), stain + P(.36f, -.5f), Palette.Coffee, .006f, stain));
                Group("Hole", Patch(Blob(.42f, .13f, 2), hole, Palette.MachineTrim, .006f, hole), Patch(Blob(.33f, .16f, 2.2f), hole, Palette.Shadow, .016f, hole));
                foreach (string line in slogans.Split('|'))
                {
                    GameObject print = Print(line, words, area, 2.2f, ink, label.HasValue ? .016f : .006f);
                    if (label.HasValue) Group("Slogan", Lay(Extrude(.008f, RoundedRect(area.x + .14f, area.y + .1f, .04f)), V(words.x, .008f, words.y), label.Value), print);
                    else Group("Slogan", print);
                }
                return this;
            }

            /// <param name="unfolded">The room it takes, in the same axes as the pieces.</param>
            public PropBuilder Finish(Bounds unfolded, Color dyed)
            {
                Front.localPosition = new Vector3(0, -lowest, 0);
                unfolded.center += Front.localPosition;
                SerializedObject data = New<Garment>(b);
                SerializedProperty list = data.FindProperty("folds");
                list.arraySize = folds.Length;
                for (int i = 0; i < folds.Length; i++)
                {
                    SerializedProperty fold = list.GetArrayElementAtIndex(i);
                    fold.FindPropertyRelative("at").vector2Value = folds[i].at;
                    fold.FindPropertyRelative("away").vector2Value = folds[i].away;
                    fold.FindPropertyRelative("radius").floatValue = folds[i].radius;
                    fold.FindPropertyRelative("starts").floatValue = folds[i].starts;
                    fold.FindPropertyRelative("ends").floatValue = folds[i].ends;
                }
                data.FindProperty("cloth").objectReferenceValue = Front;
                Fill(data.FindProperty("parts"), parts.ToArray());
                Fill(data.FindProperty("flat"), flat.ToArray());
                Fill(data.FindProperty("flaws"), flaws.ToArray());
                data.FindProperty("printed").objectReferenceValue = print;
                data.FindProperty("designs").intValue = print != null ? Artworks().Count() : 0;
                data.FindProperty("sheet").vector2IntValue = Sheet;
                SerializedProperty rows = data.FindProperty("outline");
                rows.arraySize = outlines[0].Length;
                for (int i = 0; i < outlines[0].Length; i++) rows.GetArrayElementAtIndex(i).vector3Value = outlines[0][i];
                data.FindProperty("unfolded").boundsValue = unfolded;
                data.FindProperty("frontHeight").floatValue = Thick / 2;
                Done(b, data);
                if (dyed != default) b.Dye(dyed);
                foreach (GameObject hidden in flaws) hidden.SetActive(false);
                if (print != null) print.gameObject.SetActive(false);
                return b;
            }
        }

        private static Bending.Fold Sideways(float x, float radius, float starts, float ends) => new Bending.Fold(P(x, 0), P(Mathf.Sign(x), 0), radius, starts, ends);
        private static Bending.Fold Up(float z, float radius, float starts, float ends) => new Bending.Fold(P(0, z), P(0, -1), radius, starts, ends);

        private static readonly Bounds HeldUp = new Bounds(new Vector3(0, 0, -.72f), new Vector3(4, .6f, 3.7f));

        /// <summary>A round neck, with the inside of the back behind it.</summary>
        private static void Neck(Tailor t, float z, Color band, float height = .03f)
        {
            t.Lay(Extrude(.01f, Ellipse(.8f, .46f)), V(0, .008f, z), Palette.Shadow, 0);
            t.Lay(Ring(height, Ellipse(.92f, .58f, 48), Ellipse(.76f, .42f, 48)), V(0, height / 2 + .004f, z), band, .03f).XRay(Other, 2.5f);
        }

        private static readonly Vector3[] ShortSleeved = { V(1.05f, -.5f, .5f), V(.93f, -1, 1), V(.72f, -1.78f, 1.78f), V(.12f, -1.95f, 1.95f), V(.06f, -1.24f, 1.24f), V(-.9f, -1.14f, 1.14f), V(-2.5f, -1.2f, 1.2f) };
        private static readonly Vector3[] LongSleeved = { V(1.05f, -.5f, .5f), V(.95f, -1, 1), V(.84f, -2.1f, 2.1f), V(.66f, -2.72f, 2.72f), V(.2f, -2.78f, 2.78f), V(.1f, -1.9f, 1.9f), V(.0f, -1.2f, 1.2f), V(-1, -1.14f, 1.14f), V(-2.4f, -1.2f, 1.2f) };

        public static PropBuilder TShirt()
        {
            var b = new PropBuilder("TShirt");
            var t = new Tailor(b, Sideways(.9f, .055f, .45f, .9f), Sideways(-.9f, .075f, .55f, 1), Up(-.95f, .17f, 0, .55f));
            t.Piece(Palette.ShirtCloth, 2.4f, 0, ShortSleeved);
            t.Stitch(Palette.Passenger, P(-1.17f, -2.4f), P(1.17f, -2.4f));
            t.Stitch(Palette.Passenger, P(1.69f, .7f), P(1.83f, .17f));
            t.Stitch(Palette.Passenger, P(-1.69f, .7f), P(-1.83f, .17f));
            Neck(t, .93f, Palette.Paper);
            t.Printed(P(0, -.01f));
            return t.Flawed(P(.3f, -1.5f), P(-.55f, -1.9f), P(0, -1.55f), "NOT MINE,\nOFFICER|WASH WITH\nREGRET|I PACKED THIS\nMYSELF", Palette.Paper, P(1.3f, .5f), Palette.Shadow).Finish(HeldUp, Palette.ShirtCloth)
                .Hiding("Ladybird", Surprise.Way.Flutter, V(0, .3f, 0), V(.6f, .9f, .2f), place =>
                {
                    b.Add(Capsule(.07f, .15f, 14), Vector3.zero, Palette.Shadow, FaceUp, .6f, parent: place);
                    var wings = new[] { b.Pivot("Wing", V(0, .04f, 0), place), b.Pivot("Wing", V(0, .04f, 0), place) };
                    for (int i = 0; i < 2; i++)
                    {
                        b.Add(Capsule(.055f, .16f, 12), V(i == 0 ? .05f : -.05f, .02f, -.01f), Palette.SodaRed, FaceUp, .8f, parent: wings[i]);
                        b.Add(Cylinder(.016f, .01f, 8), V(i == 0 ? .06f : -.06f, .076f, 0), Palette.Shadow, parent: wings[i]);
                    }
                    return wings;
                });
        }

        public static PropBuilder Shirt()
        {
            var b = new PropBuilder("Shirt");
            var t = new Tailor(b, Sideways(.98f, .055f, .45f, .9f), Sideways(-.98f, .085f, .55f, 1), Up(-1.15f, .2f, 0, .55f));
            t.Piece(Palette.ShirtCloth, 2, 0, LongSleeved);
            // The strip that the buttons are on goes all the way down.
            t.Piece(Palette.Paper, 0, .036f, V(1, -.13f, .13f), V(-2.37f, -.13f, .13f));
            foreach (int side in new[] { -1, 1 })
            {
                t.Piece(Palette.Paper, 2, .036f, side < 0 ? new[] { V(.7f, -2.74f, -2.5f), V(.16f, -2.79f, -2.52f) } : new[] { V(.7f, 2.5f, 2.74f), V(.16f, 2.52f, 2.79f) });
                t.Lay(Extrude(.05f, P(0, 1.1f), P(side * .6f, 1.14f), P(side * .58f, .72f), P(side * .5f, .68f), P(side * .2f, .8f)), V(0, .045f, 0), Palette.Paper, .1f).XRay(Other, 2.5f);
            }
            t.Stitch(Palette.MachineTrim, P(-1.1f, -2.3f), P(-.16f, -2.3f));
            t.Stitch(Palette.MachineTrim, P(.16f, -2.3f), P(1.1f, -2.3f));
            t.Lay(Extrude(.02f, P(.28f, .45f), P(.76f, .45f), P(.76f, .03f), P(.52f, -.06f), P(.28f, .03f)), V(0, .012f, 0), Palette.ShirtCloth).XRay(Other, 2);
            t.Stitch(.018f, Palette.MachineTrim, P(.29f, .39f), P(.77f, .39f));
            for (int i = 0; i < 4; i++)
                t.Lay(Cylinder(.045f, .025f, 14), V(0, .03f, .55f - i * .45f), Palette.BrickGrey, .7f).XRay(Other, 12);
            return t.Flawed(P(.55f, -1.7f), P(-.6f, -1.9f), P(.64f, -1.9f), "PROPERTY\nOF KEVIN|IRON ME.\nPLEASE", Palette.RoyalBlue, P(.66f, .32f), Palette.Paper).Finish(new Bounds(V(0, 0, -.66f), V(5.1f, .6f, 3.6f)), Palette.ShirtCloth)
                .Hiding("Ticket", Surprise.Way.Drop, V(.5f, .4f, .2f), V(.9f, .8f, -.3f), Note(b, "PARKING FINE\nKungsholm harbour, berth 4\nVehicle: boat", Palette.ConsoleYellow, Palette.Shadow));
        }

        public static PropBuilder Sweater()
        {
            var b = new PropBuilder("Sweater");
            var t = new Tailor(b, Sideways(1, .07f, .45f, .9f), Sideways(-1, .1f, .55f, 1), Up(-1, .24f, 0, .55f));
            t.Piece(Palette.Umbrella, 2, 0, LongSleeved.Select(r => V(r.x, r.y * 1.04f, r.z * 1.04f)).ToArray());
            // Ribs where it has been stretched the most.
            t.Pieces(Palette.Umbrella, 0, .036f, Enumerable.Range(0, 27).Select(i => new[] { V(-2.05f, -1.17f + i * .0885f, -1.125f + i * .0885f), V(-2.38f, -1.19f + i * .09f, -1.145f + i * .09f) }));
            Neck(t, .93f, Palette.Umbrella, .07f);
            // Knitted by someone who had a pattern, and stuck to it.
            var diamond = new[] { P(-.09f, 0), P(0, .09f), P(.09f, 0), P(0, -.09f) };
            for (int row = 0; row < 3; row++)
                t.Lay(Merge(Enumerable.Range(0, 9).Select(i => (Extrude(.012f, diamond), Matrix4x4.Translate(V(-.8f + i * .2f, 0, .32f - row * .28f))))), V(0, .008f, 0), row == 1 ? Palette.ConsoleCoral : Palette.Paper, .02f);
            return t.Flawed(P(.35f, -1.55f), P(-.5f, -1.6f), P(0, -1.6f), "KNIT HAPPENS|WOOL MEET AGAIN|EWE AGAIN?", Palette.Paper, P(1.7f, .3f), Palette.Shadow).Finish(new Bounds(V(0, 0, -.66f), V(5.2f, .6f, 3.6f)), Palette.Umbrella)
                .Hiding("Moth", Surprise.Way.Flutter, V(0, .5f, 0), V(.4f, 1.1f, .3f), place =>
                {
                    b.Add(Capsule(.04f, .24f, 12), Vector3.zero, Palette.Wood, FaceUp, .05f, parent: place);
                    foreach (int side in new[] { -1, 1 }) b.Add(Cylinder(.006f, .14f, 5), V(side * .04f, .02f, .17f), Palette.Shadow, V(70, side * 30, 0), parent: place);
                    var wings = new[] { b.Pivot("Wing", Vector3.zero, place), b.Pivot("Wing", Vector3.zero, place) };
                    for (int i = 0; i < 2; i++)
                    {
                        float side = i == 0 ? 1 : -1;
                        b.Add(Extrude(.008f, P(0, .07f), P(side * .2f, .17f), P(side * .27f, .06f), P(side * .16f, -.02f), P(side * .17f, -.13f), P(side * .05f, -.12f)), Vector3.zero, Palette.Cardboard, smoothness: .05f, parent: wings[i]);
                        b.Add(Cylinder(.025f, .012f, 10), V(side * .17f, 0, .08f), Palette.Wood, parent: wings[i]);
                    }
                    return wings;
                });
        }

        /// <summary>Folded down the middle first, by somebody who takes trousers seriously.</summary>
        public static PropBuilder Jeans()
        {
            var b = new PropBuilder("Jeans");
            var t = new Tailor(b, new Bending.Fold(P(-.02f, 0), P(-1, 0), .06f, .45f, 1), Up(-1.25f, .17f, 0, .6f));
            foreach (int side in new[] { 1, -1 })
            {
                (float, float, float)[] leg = { (1.15f, 0, 1.17f), (.85f, 0, 1.2f), (.2f, .0f, 1.3f), (-.05f, .0f, 1.3f), (-.35f, .1f, 1.27f), (-2, .34f, 1.18f), (-3.55f, .42f, 1.14f) };
                t.Piece(Palette.Denim, 2.2f, 0, leg.Select(r => side > 0 ? V(r.Item1, r.Item2, r.Item3) : V(r.Item1, -r.Item3, -r.Item2)).ToArray());
                t.Stitch(Palette.Stitch, P(side * 1.15f, .8f), P(side * 1.24f, .1f), P(side * 1.11f, -1.95f), P(side * 1.06f, -3.5f));
                t.Stitch(Palette.Stitch, P(side * .46f, -3.42f), P(side * 1.1f, -3.42f));
                t.Stitch(Palette.Stitch, P(side * .04f, .86f), P(side * 1.15f, .86f));
                // The turned-up hem is paler than the rest.
                t.Piece(Palette.ShirtCloth, 0, .036f, side > 0 ? new[] { V(-3.45f, .43f, 1.13f), V(-3.54f, .43f, 1.13f) } : new[] { V(-3.45f, -1.13f, -.43f), V(-3.54f, -1.13f, -.43f) });
            }
            t.Stitch(Palette.Stitch, P(.03f, .84f), P(.03f, -.05f));
            // A back pocket, with the kind of stitching that costs extra.
            t.Lay(Extrude(.03f, P(.28f, .62f), P(.98f, .62f), P(.96f, 0), P(.63f, -.17f), P(.3f, 0)), V(0, .012f, 0), Palette.Denim).XRay(Other, 3);
            foreach (float z in new[] { .55f, .5f }) t.Stitch(.022f, Palette.Stitch, P(.3f, z), P(1.01f, z));
            t.Stitch(.022f, Palette.Stitch, P(.33f, .29f), P(.63f, .15f), P(.96f, .29f));
            t.Stitch(.022f, Palette.Stitch, P(.33f, .6f), P(.34f, .03f), P(.63f, -.12f), P(.92f, .03f), P(.94f, .6f));
            foreach (float x in new[] { .3f, .96f }) t.Lay(Cylinder(.033f, .03f, 12), V(x, .03f, .57f), Palette.PillAmber, .7f, .7f).XRay(Metal, 14);
            foreach (float x in new[] { .2f, .62f, 1.05f }) t.Lay(RoundedBox(.08f, .05f, .34f, .02f), V(x, .022f, 1), Palette.Denim).XRay(Other, 3);
            t.Lay(RoundedBox(.34f, .025f, .22f, .01f, 1), V(.84f, .012f, 1), Palette.Crust, .3f);
            t.Print("LEVY'S-ISH", P(.84f, 1), P(.3f, .16f), .7f, Palette.Wood, .029f);
            t.Lay(Cylinder(.075f, .05f, 18), V(.07f, .024f, 1), Palette.PillAmber, .7f, .7f).XRay(Metal, 14);
            b.Hidden(RoundedBox(.05f, .03f, .75f, .01f, 1), V(.08f, .02f, .45f), parent: t.Front).XRay(Metal, 9);
            return t.Flawed(P(.72f, -2.1f), P(-.75f, -1.7f), P(.76f, -2.7f), "MIND\nTHE GAP|OTHER LEG\nOTHER SIDE", Palette.Paper, P(.7f, .42f)).Finish(new Bounds(V(0, 0, -1.2f), V(3.4f, .6f, 4.9f)), default)
                .Hiding("BoardingPass", Surprise.Way.Drop, V(.5f, .3f, .4f), V(1.2f, .9f, 0), Note(b, "BOARDING PASS  12 MAY 1987\nMMP to somewhere warm\nGate 9B   Seat: smoking", Palette.Passenger, Palette.RoyalBlue, 1.3f, .55f));
        }

        public static PropBuilder Towel()
        {
            var b = new PropBuilder("Towel");
            var t = new Tailor(b, Up(-1.95f, .06f, .4f, 1), Up(-.65f, .15f, 0, .65f));
            t.Piece(Palette.ConsoleTeal, 2.6f, 0, V(.65f, -.95f, .95f), V(-3.25f, -.95f, .95f));
            foreach (float z in new[] { -.3f, -.42f, -2.7f, -2.82f }) t.Piece(Palette.Paper, 0, .036f, V(z, -.93f, .93f), V(z - .05f, -.93f, .93f));
            t.Pieces(Palette.Paper, 0, 0, Enumerable.Range(0, 24).Select(i => new[] { V(-3.25f, -.93f + i * .0796f, -.9f + i * .0796f), V(-3.42f, -.93f + i * .0796f + .01f * (i % 3), -.9f + i * .0796f + .01f * (i % 3)) }));
            // A hem, sewn by a machine that has sewn forty thousand of them.
            t.Stitch(Palette.Paper, P(-.9f, .57f), P(.95f, .57f));
            return t.Flawed(P(.3f, -1.9f), P(-.4f, -1.6f), P(0, -1.6f), "PLEASE RETURN\nTO ROOM 214|NOT STOLEN.\nBORROWED.", Palette.RoyalBlue, P(1, .34f), Palette.Paper).Finish(new Bounds(V(0, 0, -1.35f), V(2.2f, .6f, 4.2f)), Palette.ConsoleTeal)
                .Hiding("OtherTowel", Surprise.Way.Drop, V(0, .3f, 0), V(1.35f, .6f, -.4f), place =>
                {
                    b.Add(Cloth(new[] { V(.5f, -.45f, .45f), V(-.5f, -.45f, .45f) }, .05f, Bending.Crease), Vector3.zero, Palette.Passenger, smoothness: 0, parent: place);
                    b.Print("LOS ANGELESS\nAIRPORT STAFF", V(0, .05f, 0), P(.8f, .4f), 1.2f, Palette.StudioTeal, FaceUp, place);
                    return null;
                });
        }

        /// <summary>Elastic at the top, and two hems that have given up.</summary>
        public static PropBuilder Underpants()
        {
            var b = new PropBuilder("Underpants");
            Vector3[] rows = { V(.58f, -.85f, .85f), V(.42f, -.87f, .87f), V(.1f, -.9f, .9f), V(-.02f, -.78f, .78f), V(-.16f, -.5f, .5f), V(-.34f, -.32f, .32f), V(-.62f, -.24f, .24f) };
            // The elastic keeps the top smooth.
            float Crumpled(float x, float z) => Bending.Crease(x * 2, z * 2) * Mathf.Clamp01((.42f - z) / .25f);
            const float lower = .035f, upper = .091f, half = .025f;
            foreach (float y in new[] { lower, upper })
            {
                float size = y > lower ? .97f : 1;
                b.Add(Cloth(rows.Select(r => V(r.x, r.y * size, r.z * size)).ToArray(), half * 2, Crumpled, grid: .07f), V(0, y, 0), Palette.Paper, smoothness: .04f).XRay(Other, 1.4f);
            }
            b.Add(Cloth(new[] { V(.64f, -.89f, .89f), V(.38f, -.91f, .91f) }, .18f, grid: .04f), V(0, .063f, 0), Palette.ConsoleCoral, smoothness: .1f).XRay(Other, 2.5f);
            foreach (float z in new[] { .56f, .46f }) b.Glue(Extrude(.004f, P(-.8f, z - .007f), P(.8f, z - .007f), P(.8f, z + .007f), P(-.8f, z + .007f)), V(0, .2f, 0), Palette.Paper, smoothness: .1f);
            b.Print("FORMAL", V(0, .2f, .51f), P(.5f, .075f), .9f, Palette.Paper, FaceUp);
            // One pattern over the front, another over the back, each in one piece with its cloth.
            void Hearts(float surface, params Vector2[] places) => b.Add(Bending.Drape(Merge(places.Select((at, i) =>
                (Extrude(.005f, Heart(.17f)), Matrix4x4.TRS(V(at.x, 0, at.y), Quaternion.Euler(0, i * 53 % 30 - 15, 0), Vector3.one)))), Vector2.zero, surface, Crumpled), Vector3.zero, Palette.ConsoleCoral, smoothness: .1f);
            Hearts(upper + half + .004f, P(-.62f, .2f), P(-.3f, .24f), P(0, .17f), P(.31f, .24f), P(.62f, .19f), P(-.46f, -.02f), P(-.16f, -.05f), P(.16f, -.04f), P(.46f, -.01f), P(0, -.25f), P(-.1f, -.47f), P(.11f, -.45f));
            Hearts(lower - half - .004f, P(-.55f, .18f), P(-.2f, .22f), P(.16f, .18f), P(.5f, .22f), P(-.36f, -.03f), P(0, -.04f), P(.36f, -.02f), P(0, -.3f), P(0, -.5f));
            return Trick(b, TrinketKind.Stretch);
        }

        private static void Sock(PropBuilder b, Transform parent, Color cloth, Color stripe)
        {
            // Down the leg, around the heel and out to the toe.
            Vector3[] path = Enumerable.Range(0, 41).Select(i => i / 40f).Select(t => t < .5f ? V(0, .075f, Mathf.Lerp(.8f, -.05f, t / .5f))
                : V(Mathf.Sin((t - .5f) * Mathf.PI) * .62f, .075f, -.05f - (1 - Mathf.Cos(Mathf.Min(1, (t - .5f) / .3f) * Mathf.PI / 2)) * .34f - Mathf.Max(0, t - .8f) * .25f)).ToArray();
            float[] thick = Enumerable.Range(0, 41).Select(i => i / 40f).Select(t => (t < .5f ? Mathf.Lerp(.25f, .215f, t * 2) : Mathf.Lerp(.27f, .2f, Mathf.Abs(t - .68f) * 3)) * Mathf.Sqrt(Mathf.Clamp01((1 - t) * 14 + .02f))).ToArray();
            float Flat(float a) => 1 / Mathf.Pow(Mathf.Pow(Mathf.Abs(Mathf.Cos(a)), 2.6f) + Mathf.Pow(Mathf.Abs(Mathf.Sin(a)) / .26f, 2.6f), 1 / 2.6f);
            // Knitted in one piece: the stripes are in the cloth and not on it.
            (int from, int to, Color colour)[] rounds = { (3, 5, cloth), (5, 6, stripe), (6, 8, cloth), (8, 9, stripe), (9, 11, cloth), (11, 12, stripe), (12, 35, cloth), (35, 40, stripe) };
            foreach (Color colour in new[] { cloth, stripe })
                b.Add(Merge(rounds.Where(r => r.colour == colour).Select(r => (Tube(path, thick, 26, Flat, r.from, r.to), Matrix4x4.identity))), Vector3.zero, colour, smoothness: .03f, parent: parent).XRay(Other, 1.6f);
            // The cuff, with ribs.
            b.Add(Tube(path, thick.Select(r => r * 1.05f).ToArray(), 104, a => Flat(a) * (1 + .03f * Mathf.Sin(a * 26)), 0, 3), Vector3.zero, cloth, smoothness: .03f, parent: parent).XRay(Other, 2);
        }

        public static PropBuilder Socks()
        {
            var b = new PropBuilder("Socks");
            for (int i = 0; i < 2; i++)
            {
                Transform sock = b.Pivot("Sock", V(-.34f + i * .26f, i * .12f, -.05f + i * .05f));
                sock.localRotation = Quaternion.Euler(0, i * 8, i * -2);
                Sock(b, sock, Palette.ConsoleTeal, Palette.ToyOrange);
            }
            b.Dye(Palette.ConsoleTeal);
            return Trick(b, TrinketKind.Stretch)
                .Hiding("ThirdSock", Surprise.Way.Pop, V(0, .3f, 0), V(.9f, .5f, .2f), place => { Sock(b, place, Palette.ConsoleTeal, Palette.ToyOrange); return null; }, Noise.Twang);
        }

        /// <summary>Turned upside down, with what was in them.</summary>
        private static PropBuilder Shoes(PropBuilder b, Color grit)
        {
            Transform pair = Together(b);
            // Turned over around the middle, and not around the floor.
            Transform middle = b.Pivot("Turning", V(0, .4f, 0));
            pair.SetParent(middle, true);
            return Trick(b, TrinketKind.Tumble, middle, loose: Loose(b, V(0, .5f, -.9f), Capsule(.026f, .052f, 6), new[] { Palette.Sand, grit, Palette.DryHill }, 60, 70, V(0, 0, -1), .7f, .6f, 1.1f, 6, 2.6f))
                .Hiding("Sandcastle", Surprise.Way.Pop, V(0, .4f, -.9f), V(0, .7f, -1.2f), place =>
                {
                    place.localRotation = FaceUpwards;
                    b.Add(Lathe(24, false, P(0, 0), P(.52f, 0), P(.34f, .14f), P(0, .14f)), Vector3.zero, Palette.Sand, smoothness: 0, parent: place);
                    b.Add(RoundedBox(.34f, .3f, .34f, .02f), V(0, .26f, 0), Palette.Sand, smoothness: 0, parent: place);
                    foreach (Vector2 at in new[] { P(-.22f, -.2f), P(.22f, -.2f), P(-.22f, .2f), P(.22f, .2f) })
                    {
                        b.Add(Cylinder(.1f, .4f, 16), V(at.x, .3f, at.y), Palette.Sand, smoothness: 0, parent: place);
                        b.Add(Lathe(16, false, P(0, 0), P(.13f, 0), P(0, .2f)), V(at.x, .5f, at.y), Palette.DryHill, smoothness: 0, parent: place);
                    }
                    b.Add(RoundedBox(.1f, .16f, .02f, .01f, 1), V(0, .2f, -.18f), Palette.Shadow, parent: place);
                    b.Add(Cylinder(.008f, .3f, 6), V(0, .54f, 0), Palette.Wood, parent: place);
                    b.Add(Extrude(.008f, P(0, 0), P(.16f, .05f), P(0, .1f)), V(0, .62f, 0), Palette.ConsoleCoral, FaceDown, parent: place);
                    return null;
                }, Noise.Pour);
        }

        private static Pages.Leaf Leaf(PropBuilder b, Vector3 hinge, float width, float depth, string front, string back, Color paper, Color ink, float size = 1.5f)
        {
            Transform pivot = b.Pivot("Leaf", hinge);
            var parts = new List<MeshFilter> { b.Add(Strip(width, .008f, depth, 16), Vector3.zero, paper, smoothness: .05f, parent: pivot).XRay(Organic, 1.6f).GetComponent<MeshFilter>() };
            if (front != null) parts.Add(b.Bake(b.Text(front, V(width / 2, .0075f, 0), P(width * .82f, depth * .84f), size, ink, FaceUp, pivot)).GetComponent<MeshFilter>());
            if (back != null) parts.Add(b.Bake(b.Text(back, V(width * .56f, -.0075f, 0), P(width * .74f, depth * .84f), size, ink, Underneath, pivot)).GetComponent<MeshFilter>());
            return new Pages.Leaf { hinge = pivot, parts = parts.ToArray() };
        }

        private static PropBuilder Opens(PropBuilder b, Transform cover, float width, Bounds opened, params Pages.Leaf[] leaves)
        {
            SerializedObject data = New<Pages>(b);
            data.FindProperty("cover").objectReferenceValue = cover;
            data.FindProperty("width").floatValue = width;
            data.FindProperty("opened").boundsValue = opened;
            SerializedProperty list = data.FindProperty("leaves");
            list.arraySize = leaves.Length;
            for (int i = 0; i < leaves.Length; i++)
            {
                list.GetArrayElementAtIndex(i).FindPropertyRelative("hinge").objectReferenceValue = leaves[i].hinge;
                Fill(list.GetArrayElementAtIndex(i).FindPropertyRelative("parts"), leaves[i].parts);
            }
            return Done(b, data);
        }

        public static PropBuilder Book(string name = "Book", bool hollow = false)
        {
            var b = new PropBuilder(name);
            const float width = 1.4f, depth = 2.05f, thick = .34f;
            GameObject back = b.Add(RoundedBox(width, .05f, depth, .02f, 1), V(0, .025f, 0), Palette.Paper, smoothness: .4f).XRay(Organic, 2);
            Transform cover = b.Pivot("Cover", V(-width / 2, thick, 0));
            GameObject front = b.Add(RoundedBox(width, .05f, depth, .02f, 1), V(width / 2, -.025f, 0), Palette.Paper, smoothness: .4f, parent: cover).XRay(Organic, 2);
            // Rounded, like a spine that has been opened before.
            GameObject spine = b.Add(Extrude(depth, Enumerable.Range(0, 13).Select(i => (i - 6) * Mathf.PI / 13).Select(a => P(-Mathf.Cos(a) * .07f, Mathf.Sin(a) * thick / 1.94f)).Concat(new[] { P(.03f, thick / 2), P(.03f, -thick / 2) }).ToArray()),
                V(-width / 2 + .02f, thick / 2, 0), Palette.Paper, FaceDown, .4f).XRay(Organic, 2);
            const float pages = thick - .08f;
            var leaves = new Pages.Leaf[0];
            if (hollow)
            {
                foreach (int side in new[] { -1, 1 })
                {
                    b.Add(RoundedBox(.25f, pages, depth - .1f, .01f, 1), V(.01f + side * .525f, thick / 2, 0), Palette.Paper, smoothness: .05f).XRay(Organic, 1.6f);
                    b.Add(RoundedBox(.8f, pages, .4f, .01f, 1), V(.01f, thick / 2, side * .775f), Palette.Paper, smoothness: .05f).XRay(Organic, 1.6f);
                }
                b.Add(RoundedBox(.68f, .17f, 1, .07f), V(.01f, .14f, 0), Palette.Passenger, V(0, 4, 0), .8f).XRay(Organic, 10);
                Tape(b, V(.01f, .14f, 0), V(.68f, .17f, 1), 4, null);
            }
            else
            {
                const float block = pages - .05f;
                // The last page has a parent of its own, or the text would be printed on the cover, which is in front of it.
                Transform last = b.Pivot("Last page", Vector3.zero);
                b.Add(RoundedBox(width - .1f, block, depth - .1f, .01f, 1), V(.01f, .05f + block / 2, 0), Palette.Passenger, smoothness: .05f, parent: last).XRay(Organic, 1.6f);
                b.Print("To be continued\nat gate 9B.", V(.03f, .055f + block, .1f), P(1.05f, .9f), 1.5f, Palette.Shadow, FaceUp, last);
                // The edges of a few hundred pages.
                for (int i = 0; i < 5; i++) b.Add(RoundedBox(width - .095f, .004f, depth - .094f, .001f, 1), V(.012f, .08f + i * .036f, 0), Palette.BrickGrey, smoothness: .05f);
                Pages.Leaf Page(int i, string recto, string verso) => Leaf(b, V(-width / 2 + .05f, .08f + block + .036f - i * .012f, 0), width - .1f, depth - .1f, recto, verso, Palette.Paper, Palette.Shadow, 1.3f);
                leaves = new[]
                {
                    Page(0, "This page is\nintentionally\nleft blank.", "So was this one,\nuntil somebody\ncomplained."),
                    Page(1, "CHAPTER ONE\n\nIt was a dark and stormy queue. Nobody at the front could remember what it was for.", "\"Is this the queue?\" said a stranger.\n\n\"It is a queue,\" said the queue."),
                    Page(2, "CHAPTER TWO\n\nThe queue had not moved. Somebody coughed. This will not be important later.", "The belt stopped.\n\nA man in uniform looked up. He was looking for a pen.")
                };
            }
            var titles = new[]
            {
                b.Text("Title", V(width / 2, .004f, .3f), new Vector2(1.2f, 1.1f), 3.2f, Palette.Paper, FaceUp, cover),
                b.Text("Title", V(-width / 2 - .054f, thick / 2, .2f), new Vector2(1.4f, .26f), 1.6f, Palette.Paper, V(0, 90, 0))
            };
            var authors = new[] { b.Text("Author", V(width / 2, .004f, -.75f), new Vector2(1.2f, .36f), 1.6f, Palette.PillAmber, FaceUp, cover) };
            SerializedObject print = New<BookCover>(b);
            Fill(print.FindProperty("covers"), back.GetComponent<Renderer>(), front.GetComponent<Renderer>(), spine.GetComponent<Renderer>());
            Fill(print.FindProperty("titles"), titles);
            Fill(print.FindProperty("authors"), authors);
            Done(b, print);
            Opens(b, cover, width - .1f, new Bounds(V(-.7f, .25f, 0), V(3, .6f, 2.3f)), leaves);
            return hollow ? b : b.Hiding("Flower", Surprise.Way.Drop, V(0, .4f, 0), V(.3f, .9f, .2f), place =>
            {
                // Pressed, and a little sad.
                for (int i = 0; i < 9; i++) b.Add(Extrude(.008f, Ellipse(.12f, .24f, 14)), Quaternion.Euler(0, i * 40, 0) * V(0, 0, .17f) + V(0, i * .003f, .3f), i % 3 == 0 ? Palette.Passenger : Palette.Paper, V(0, i * 40, 0), .05f, parent: place);
                b.Add(Cylinder(.08f, .03f, 16), V(0, .024f, .3f), Palette.ConsoleYellow, smoothness: .05f, parent: place);
                b.Add(Capsule(.012f, .62f, 8), V(0, 0, -.1f), Palette.Leaves, V(90, 4, 0), .05f, parent: place);
                b.Add(Extrude(.008f, Ellipse(.1f, .26f, 14)), V(.09f, 0, -.12f), Palette.Leaves, V(0, 40, 0), .05f, parent: place);
                return null;
            });
        }

        public static PropBuilder Notebook()
        {
            var b = new PropBuilder("Notebook");
            b.Add(RoundedBox(1.05f, .1f, 1.48f, .01f, 1), V(.02f, .075f, 0), Palette.Paper, smoothness: .05f).XRay(Organic, 1.8f);
            b.Add(RoundedBox(1.12f, .025f, 1.54f, .01f, 1), V(0, .015f, 0), Palette.ConsoleYellow, smoothness: .3f).XRay(Organic, 2);
            b.Print("The one at the X-ray has kind eyes.\n\nAnd cold hands.", V(.03f, .13f, .1f), P(.85f, .9f), 1.1f, Palette.RoyalBlue, V(90, -3, 0));
            Transform cover = b.Pivot("Cover", V(-.54f, .19f, 0));
            b.Add(RoundedBox(1.1f, .025f, 1.54f, .01f, 1), V(.55f, 0, 0), Palette.ConsoleYellow, smoothness: .3f, parent: cover).XRay(Organic, 2);
            // The sticker that came with it, filled in with the best of intentions.
            b.Glue(Extrude(.005f, RoundedRect(.72f, .34f, .04f)), V(.59f, .02f, .3f), Palette.Paper, smoothness: .2f, parent: cover);
            b.Print("Plans", V(.59f, .03f, .32f), P(.6f, .24f), 1.8f, Palette.RoyalBlue, V(90, -3, 0), cover);
            b.Glue(RoundedBox(.56f, .004f, .01f, .001f, 1), V(.59f, .03f, .2f), Palette.MachineTrim, parent: cover);
            // Somebody has put a cup on it.
            b.Add(Ring(.004f, Ellipse(.42f, .42f), Ellipse(.38f, .38f)), V(.78f, .014f, -.4f), Palette.Crust, smoothness: .2f, parent: cover);
            for (int i = 0; i < 14; i++)
                b.Add(Ring(.02f, Ellipse(.26f, .24f, 14), Ellipse(.22f, .2f, 14)), V(-.54f, .11f, -.68f + i * .105f), Palette.Steel, FaceUp, .8f, .8f).XRay(Metal, 9);
            return Opens(b, cover, 1.02f, new Bounds(V(-.55f, .2f, 0), V(2.4f, .5f, 1.8f)),
                    Leaf(b, V(-.5f, .168f, 0), 1.02f, 1.46f, "TO DO\n\n1. Buy notebook\n2. Write list\n3. Rest", "4. Find out what\n1 to 3 were for", Palette.Paper, Palette.RoyalBlue, 1.3f),
                    Leaf(b, V(-.5f, .15f, 0), 1.02f, 1.46f, "DAY ONE\n\nI have decided to write every day.", "DAY FOUR HUNDRED AND SIX\n\nFound the notebook.", Palette.Paper, Palette.RoyalBlue, 1.3f))
                .Hiding("LoveLetter", Surprise.Way.Drop, V(0, .3f, 0), V(.9f, .8f, .2f), place =>
                {
                    Note(b, "To the one at the X-ray.\nYou looked through me.\nNobody ever has.", Palette.SlipperPink, Palette.BrickButton, 1.1f, .72f)(place);
                    b.Glue(Extrude(.014f, Heart(.16f)), V(.42f, .02f, -.25f), Palette.SodaRed, V(0, 12, 0), .3f, parent: place);
                    return null;
                });
        }

        public static PropBuilder FilmScript()
        {
            var b = new PropBuilder("FilmScript");
            b.Add(RoundedBox(1.5f, .13f, 2.1f, .008f, 1), V(0, .065f, 0), Palette.Passenger, smoothness: .05f).XRay(Organic, 1.7f);
            for (int i = 0; i < 4; i++) b.Add(RoundedBox(1.505f + i % 2 * .012f, .004f, 2.105f, .001f, 1), V(i % 2 * .008f, .025f + i * .028f, 0), Palette.BrickGrey, smoothness: .05f);
            b.Print("The bag did it.\n\nTHE END\n\n(unless it makes money)", V(.06f, .134f, 0), P(1.1f, 1.4f), 1.3f, Palette.Shadow, FaceUp);
            foreach (float z in new[] { -.75f, 0, .75f }) b.Add(Cylinder(.05f, .232f, 14), V(-.66f, .11f, z), Palette.ConsoleYellow, smoothness: .8f, metallic: .6f).XRay(Metal, 9);
            Pages.Leaf title = Leaf(b, V(-.6f, .175f, 0), 1.35f, 2.08f, "IT'S IN THE BAG\n\n<size=45%>Draft 9. Do not copy.\n(copy 14)</size>\n\n\n\n", "TOP SECRET", Palette.Paper, Palette.Shadow, 2);
            title.parts = title.parts.Append(b.Bake(b.Text("TOP SECRET", V(.68f, .0075f, -.68f), P(1.1f, .34f), 2.6f, Palette.SodaRed, V(90, -12, 0), title.hinge)).GetComponent<MeshFilter>()).ToArray();
            return Opens(b, null, 1.35f, new Bounds(V(-.6f, .25f, 0), V(2.9f, .6f, 2.3f)), title,
                    Leaf(b, V(-.6f, .16f, 0), 1.35f, 2.08f, "1. INT. AIRPORT. DAY\n\nA BAG on a belt. It knows something.\n\nOFFICER\nIs this your bag?\n\nBAG\n(says nothing)", "2. EXT. AIRPORT\n\nIt explodes.\n\n3. INT. ANOTHER AIRPORT\n\nSo does that one.", Palette.Paper, Palette.Shadow, 1.1f),
                    Leaf(b, V(-.6f, .145f, 0), 1.35f, 2.08f, "46. INT. AIRPORT. DAY\n\nThe officer takes off his sunglasses. Under them he wears sunglasses.\n\nOFFICER\nNext.", "91. THE QUEUE\n\nApplauds, without letting go of its place.", Palette.Paper, Palette.Shadow, 1.1f))
                .Hiding("Ticket", Surprise.Way.Drop, V(0, .3f, 0), V(.9f, .8f, .2f), Note(b, "PARKING FINE\nStudio lot 7\nVehicle: horse", Palette.ConsoleYellow, Palette.Shadow));
        }
    }
}
