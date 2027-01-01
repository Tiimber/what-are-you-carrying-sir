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
            private float lowest;

            public Transform Front { get; }

            public Tailor(PropBuilder b, params Bending.Fold[] folds)
            {
                this.b = b;
                this.folds = folds;
                Front = b.Pivot("Cloth", Vector3.zero);
            }

            /// <summary>Creases, from having been packed by a person.</summary>
            public static float Crease(float x, float z) => .016f * Mathf.Sin(x * 3.1f + z * 1.3f) * Mathf.Sin(z * 2.3f - x * .7f) + .007f * Mathf.Sin(x * 7 + z * 5);

            private GameObject Fold(Mesh mesh, Color colour, float smoothness)
            {
                b.Keep(mesh);
                flat.Add(mesh);
                Mesh folded = UnityEngine.Object.Instantiate(mesh);
                folded.vertices = mesh.vertices.Select(p => Bending.Unfold(p, folds, 0)).ToArray();
                folded.RecalculateNormals();
                folded.RecalculateBounds();
                lowest = Mathf.Min(lowest, folded.bounds.min.y);
                GameObject part = b.Add(folded, Vector3.zero, colour, smoothness: smoothness, parent: Front);
                parts.Add(part.GetComponent<MeshFilter>());
                return part;
            }

            private float[] FoldsAlong(bool x) => folds.Where(f => Mathf.Abs(x ? f.away.x : f.away.y) > .5f).Select(f => x ? f.at.x : f.at.y).ToArray();

            /// <param name="rows">How far up (X), and from where to where (Y and Z), from the top down.</param>
            public GameObject Piece(Color colour, float density, float raised, params Vector3[] rows)
            {
                Mesh mesh = Cloth(rows, raised > 0 ? .02f : Thick, (x, z) => Crease(x, z) + raised, FoldsAlong(true), FoldsAlong(false));
                GameObject part = Fold(mesh, colour, .04f);
                return density > 0 ? part.XRay(Other, density) : part;
            }

            /// <summary>A dashed line, a little outside the cloth.</summary>
            public void Stitch(Color colour, params Vector2[] line)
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
                            vertices.Add(new Vector3(p.x, Crease(p.x, p.y) + Thick / 2 + .007f, p.y));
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

            /// <summary>Something flat on top of the cloth, such as a stain.</summary>
            private GameObject Patch(Vector2[] outline, Vector2 at, Color colour, float above)
            {
                Mesh mesh = Extrude(.006f, outline);
                mesh.vertices = mesh.vertices.Select(p => new Vector3(p.x + at.x, p.y + Crease(at.x + p.x, at.y + p.z) + Thick / 2 + above, p.z + at.y)).ToArray();
                return Fold(mesh, colour, .05f);
            }

            private static Vector2[] Blob(float size, float uneven, float phase) => Enumerable.Range(0, 30).Select(i => i * Mathf.PI / 15)
                .Select(a => new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (size / 2 * (1 + uneven * (Mathf.Sin(a * 3 + phase) + .6f * Mathf.Sin(a * 5 - phase))))).ToArray();

            /// <summary>The three things that can be wrong with it, on the part that nobody sees in the bag. The stain comes first.</summary>
            public Tailor Flawed(Vector2 stain, Vector2 hole, Vector2 words, string slogan, Color ink)
            {
                GameObject Group(string name, params GameObject[] things)
                {
                    var group = new GameObject(name);
                    group.transform.SetParent(Front, false);
                    foreach (GameObject thing in things) thing.transform.SetParent(group.transform, false);
                    flaws.Add(group);
                    return group;
                }
                Group("Stain", Patch(Blob(.72f, .09f, 1), stain, Palette.Coffee, .006f), Patch(Blob(.56f, .11f, 1.3f), stain + P(.02f, .03f), Palette.Cardboard, .011f),
                    Patch(Blob(.13f, .1f, 2), stain + P(.48f, -.22f), Palette.Coffee, .006f), Patch(Blob(.09f, .1f, 3), stain + P(.36f, -.4f), Palette.Coffee, .006f));
                Group("Hole", Patch(Blob(.42f, .13f, 2), hole, Palette.MachineTrim, .006f), Patch(Blob(.33f, .16f, 2.2f), hole, Palette.Shadow, .011f));
                TMP_Text text = b.Text(slogan, new Vector3(words.x, Thick / 2 + .03f, words.y), P(1.5f, .6f), 2.2f, ink, FaceUp, Front);
                GameObject print = b.Bake(text);
                var filter = print.GetComponent<MeshFilter>();
                Mesh straight = filter.sharedMesh, folded = UnityEngine.Object.Instantiate(straight);
                Matrix4x4 into = Matrix4x4.TRS(print.transform.localPosition, print.transform.localRotation, Vector3.one), back = into.inverse;
                folded.vertices = straight.vertices.Select(p => back.MultiplyPoint3x4(Bending.Unfold(into.MultiplyPoint3x4(p), folds, 0))).ToArray();
                folded.RecalculateBounds();
                filter.sharedMesh = b.Keep(folded);
                parts.Add(filter);
                flat.Add(straight);
                Group("Slogan", print);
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
                data.FindProperty("unfolded").boundsValue = unfolded;
                data.FindProperty("frontHeight").floatValue = Thick / 2 + .025f;
                Done(b, data);
                if (dyed != default) b.Dye(dyed);
                foreach (GameObject flaw in flaws) flaw.SetActive(false);
                return b;
            }
        }

        private static Bending.Fold Sideways(float x, float radius, float starts, float ends) => new Bending.Fold(P(x, 0), P(Mathf.Sign(x), 0), radius, starts, ends);
        private static Bending.Fold Up(float z, float radius, float starts, float ends) => new Bending.Fold(P(0, z), P(0, -1), radius, starts, ends);

        private static readonly Bounds HeldUp = new Bounds(new Vector3(0, 0, -.72f), new Vector3(4, .6f, 3.7f));

        /// <summary>A round neck, with the inside of the back behind it.</summary>
        private static void Neck(PropBuilder b, Transform front, float z, Color band, float height = .03f)
        {
            b.Add(Extrude(.01f, Ellipse(.78f, .44f)), V(0, .052f, z), Palette.Shadow, smoothness: 0, parent: front);
            b.Add(Ring(height, Ellipse(.92f, .58f), Ellipse(.76f, .42f)), V(0, .056f, z), band, smoothness: .03f, parent: front).XRay(Other, 2.5f);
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
            Neck(b, t.Front, .93f, Palette.Paper);
            b.Text("I QUEUED\nAT MMP", V(0, .055f, .1f), new Vector2(1.3f, .7f), 2.6f, Palette.Paper, FaceUp, t.Front);
            return t.Flawed(P(.3f, -1.5f), P(-.55f, -1.9f), P(0, -1.55f), "AND ALL I GOT\nWAS THROUGH", Palette.Paper).Finish(HeldUp, Palette.ShirtCloth)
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
            t.Piece(Palette.Paper, 0, .028f, V(1, -.13f, .13f), V(-2.37f, -.13f, .13f));
            foreach (int side in new[] { -1, 1 })
            {
                t.Piece(Palette.Paper, 2, .02f, side < 0 ? new[] { V(.7f, -2.74f, -2.5f), V(.16f, -2.79f, -2.52f) } : new[] { V(.7f, 2.5f, 2.74f), V(.16f, 2.52f, 2.79f) });
                b.Add(Extrude(.05f, P(0, 1.1f), P(side * .6f, 1.14f), P(side * .58f, .72f), P(side * .5f, .68f), P(side * .2f, .8f)), V(0, .075f, 0), Palette.Paper, V(0, 0, side * 3), .1f, parent: t.Front).XRay(Other, 2.5f);
            }
            t.Stitch(Palette.MachineTrim, P(-1.1f, -2.3f), P(-.16f, -2.3f));
            t.Stitch(Palette.MachineTrim, P(.16f, -2.3f), P(1.1f, -2.3f));
            b.Add(Extrude(.02f, RoundedRect(.5f, .5f, .05f)), V(.52f, .045f, .2f), Palette.ShirtCloth, smoothness: .05f, parent: t.Front).XRay(Other, 2);
            for (int i = 0; i < 4; i++)
                b.Add(Cylinder(.045f, .025f, 14), V(0, .062f, .55f - i * .45f), Palette.Passenger, smoothness: .7f, parent: t.Front).XRay(Other, 12);
            return t.Flawed(P(.55f, -1.7f), P(-.6f, -1.9f), P(.62f, -1.9f), "PROPERTY\nOF KEVIN", Palette.Denim).Finish(new Bounds(V(0, 0, -.66f), V(5.1f, .6f, 3.6f)), Palette.ShirtCloth)
                .Hiding("Ticket", Surprise.Way.Drop, V(.5f, .4f, .2f), V(.9f, .8f, -.3f), Note(b, "PARKING FINE\nKungsholm harbour, berth 4\nVehicle: boat", Palette.ConsoleYellow, Palette.Shadow));
        }

        public static PropBuilder Sweater()
        {
            var b = new PropBuilder("Sweater");
            var t = new Tailor(b, Sideways(1, .07f, .45f, .9f), Sideways(-1, .1f, .55f, 1), Up(-1, .24f, 0, .55f));
            t.Piece(Palette.Umbrella, 2, 0, LongSleeved.Select(r => V(r.x, r.y * 1.04f, r.z * 1.04f)).ToArray());
            // Ribs where it has been stretched the most.
            for (int i = 0; i < 27; i++) t.Piece(Palette.Umbrella, 0, .035f, V(-2.05f, -1.19f + i * .09f, -1.145f + i * .09f), V(-2.38f, -1.21f + i * .0915f, -1.165f + i * .0915f));
            Neck(b, t.Front, .93f, Palette.Umbrella, .07f);
            // Knitted by someone who had a pattern, and stuck to it.
            var diamond = new[] { P(-.09f, 0), P(0, .09f), P(.09f, 0), P(0, -.09f) };
            for (int row = 0; row < 3; row++)
                for (int i = 0; i < 9; i++)
                    b.Add(Extrude(.012f, diamond), V(-.8f + i * .2f, .05f, .32f - row * .28f), row == 1 ? Palette.ConsoleCoral : Palette.Paper, smoothness: .02f, parent: t.Front);
            return t.Flawed(P(.35f, -1.55f), P(-.5f, -1.6f), P(0, -1.6f), "KNIT HAPPENS", Palette.Paper).Finish(new Bounds(V(0, 0, -.66f), V(5.2f, .6f, 3.6f)), Palette.Umbrella)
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
                t.Piece(Palette.ShirtCloth, 0, .03f, side > 0 ? new[] { V(-3.45f, .43f, 1.13f), V(-3.54f, .43f, 1.13f) } : new[] { V(-3.45f, -1.13f, -.43f), V(-3.54f, -1.13f, -.43f) });
            }
            t.Stitch(Palette.Stitch, P(.03f, .84f), P(.03f, -.05f));
            // A back pocket, with the kind of stitching that costs extra.
            b.Add(Extrude(.03f, P(.28f, .62f), P(.98f, .62f), P(.96f, 0), P(.63f, -.17f), P(.3f, 0)), V(0, .045f, 0), Palette.Denim, smoothness: .05f, parent: t.Front).XRay(Other, 3);
            foreach (float z in new[] { .55f, .5f }) b.Add(RoundedBox(.62f, .01f, .02f, .004f, 1), V(.63f, .063f, z), Palette.Stitch, parent: t.Front);
            foreach (int side in new[] { -1, 1 }) b.Add(RoundedBox(.34f, .01f, .018f, .004f, 1), V(.63f + side * .15f, .063f, .22f), Palette.Stitch, V(0, side * 24, 0), parent: t.Front);
            foreach (float x in new[] { .3f, .96f }) b.Add(Cylinder(.033f, .03f, 12), V(x, .06f, .57f), Palette.PillAmber, smoothness: .7f, metallic: .7f, parent: t.Front).XRay(Metal, 14);
            foreach (float x in new[] { .2f, .62f, 1.05f }) b.Add(RoundedBox(.08f, .05f, .34f, .02f), V(x, .05f, 1), Palette.Denim, smoothness: .05f, parent: t.Front).XRay(Other, 3);
            b.Add(RoundedBox(.34f, .025f, .22f, .01f, 1), V(.84f, .05f, 1), Palette.Crust, smoothness: .3f, parent: t.Front);
            b.Text("LEVY'S-ISH", V(.84f, .065f, 1), P(.3f, .16f), .7f, Palette.Wood, FaceUp, t.Front);
            b.Add(Cylinder(.075f, .05f, 18), V(.06f, .05f, 1), Palette.PillAmber, smoothness: .7f, metallic: .7f, parent: t.Front).XRay(Metal, 14);
            b.Hidden(RoundedBox(.05f, .03f, .75f, .01f, 1), V(.08f, .02f, .45f), parent: t.Front).XRay(Metal, 9);
            return t.Flawed(P(.72f, -2.1f), P(-.75f, -1.7f), P(.76f, -2.7f), "MIND\nTHE GAP", Palette.Paper).Finish(new Bounds(V(0, 0, -1.2f), V(3.4f, .6f, 4.9f)), default)
                .Hiding("BoardingPass", Surprise.Way.Drop, V(.5f, .3f, .4f), V(1.2f, .9f, 0), Note(b, "BOARDING PASS  12 MAY 1987\nMMP to somewhere warm\nGate 9B   Seat: smoking", Palette.Passenger, Palette.RoyalBlue, 1.3f, .55f));
        }

        public static PropBuilder Towel()
        {
            var b = new PropBuilder("Towel");
            var t = new Tailor(b, Up(-1.95f, .06f, .4f, 1), Up(-.65f, .15f, 0, .65f));
            t.Piece(Palette.ConsoleTeal, 2.6f, 0, V(.65f, -.95f, .95f), V(-3.25f, -.95f, .95f));
            foreach (float z in new[] { -.3f, -.42f, -2.7f, -2.82f }) t.Piece(Palette.Paper, 0, .026f, V(z, -.93f, .93f), V(z - .05f, -.93f, .93f));
            for (int i = 0; i < 24; i++) t.Piece(Palette.Paper, 0, 0, V(-3.22f, -.93f + i * .0796f, -.9f + i * .0796f), V(-3.42f, -.93f + i * .0796f + .01f * (i % 3), -.9f + i * .0796f + .01f * (i % 3)));
            b.Text("HOTEL SOMEWHERE", V(0, .05f, .2f), new Vector2(1.3f, .22f), 1.5f, Palette.Paper, FaceUp, t.Front);
            return t.Flawed(P(.3f, -1.9f), P(-.4f, -1.6f), P(0, -1.6f), "PLEASE RETURN\nTO ROOM 214", Palette.Paper).Finish(new Bounds(V(0, 0, -1.35f), V(2.2f, .6f, 4.2f)), Palette.ConsoleTeal)
                .Hiding("OtherTowel", Surprise.Way.Drop, V(0, .3f, 0), V(1.35f, .6f, -.4f), place =>
                {
                    b.Add(Cloth(new[] { V(.5f, -.45f, .45f), V(-.5f, -.45f, .45f) }, .05f, Tailor.Crease), Vector3.zero, Palette.Passenger, smoothness: 0, parent: place);
                    b.Text("LOS ANGELESS\nAIRPORT STAFF", V(0, .05f, 0), P(.8f, .4f), 1.2f, Palette.StudioTeal, FaceUp, place);
                    return null;
                });
        }

        /// <summary>Elastic at the top, and two hems that have given up.</summary>
        public static PropBuilder Underpants()
        {
            var b = new PropBuilder("Underpants");
            Vector3[] rows = { V(.58f, -.85f, .85f), V(.42f, -.87f, .87f), V(.1f, -.9f, .9f), V(-.02f, -.78f, .78f), V(-.16f, -.5f, .5f), V(-.34f, -.32f, .32f), V(-.62f, -.24f, .24f) };
            foreach (int layer in new[] { 0, 1 })
                b.Add(Cloth(rows.Select(r => V(r.x - layer * .02f, r.y * (1 - layer * .03f), r.z * (1 - layer * .03f))).ToArray(), .05f, (x, z) => Tailor.Crease(x * 2, z * 2), grid: .07f), V(0, .035f + layer * .05f, 0), Palette.Paper, smoothness: .04f).XRay(Other, 1.4f);
            for (int i = 0; i < 20; i++) b.Add(RoundedBox(.075f, .125f, .16f, .03f), V(-.81f + i * .0853f, .065f, .5f), Palette.ConsoleCoral, smoothness: .1f).XRay(Other, 2.5f);
            b.Text("FORMAL", V(0, .131f, .5f), P(.5f, .12f), .9f, Palette.Paper, FaceUp);
            foreach (Vector2 at in new[] { P(-.5f, .2f), P(0, .25f), P(.5f, .2f), P(-.2f, -.1f), P(.22f, -.08f), P(0, -.4f) })
            {
                foreach (int side in new[] { -1, 1 }) b.Add(Cylinder(.05f, .02f, 14), V(at.x + side * .038f, .118f, at.y + .02f), Palette.ConsoleCoral, smoothness: .1f);
                b.Add(Extrude(.02f, P(-.082f, 0), P(.082f, 0), P(0, -.11f)), V(at.x, .118f, at.y), Palette.ConsoleCoral, smoothness: .1f);
            }
            return Trick(b, TrinketKind.Stretch);
        }

        private static void Sock(PropBuilder b, Transform parent, Color cloth, Color stripe)
        {
            // Down the leg, around the heel and out to the toe.
            Vector3[] path = Enumerable.Range(0, 41).Select(i => i / 40f).Select(t => t < .5f ? V(0, .075f, Mathf.Lerp(.8f, -.05f, t / .5f))
                : V(Mathf.Sin((t - .5f) * Mathf.PI) * .62f, .075f, -.05f - (1 - Mathf.Cos(Mathf.Min(1, (t - .5f) / .3f) * Mathf.PI / 2)) * .34f - Mathf.Max(0, t - .8f) * .25f)).ToArray();
            float[] thick = Enumerable.Range(0, 41).Select(i => i / 40f).Select(t => (t < .5f ? Mathf.Lerp(.25f, .215f, t * 2) : Mathf.Lerp(.27f, .2f, Mathf.Abs(t - .68f) * 3)) * Mathf.Sqrt(Mathf.Clamp01((1 - t) * 14 + .02f))).ToArray();
            float Flat(float a) => 1 / Mathf.Pow(Mathf.Pow(Mathf.Abs(Mathf.Cos(a)), 2.6f) + Mathf.Pow(Mathf.Abs(Mathf.Sin(a)) / .26f, 2.6f), 1 / 2.6f);
            b.Add(Tube(path, thick, 26, Flat), Vector3.zero, cloth, smoothness: .03f, parent: parent).XRay(Other, 1.6f);
            float[] wider = thick.Select(r => r * 1.035f).ToArray();
            foreach (int i in new[] { 5, 8, 11 }) b.Add(Tube(path, wider, 26, Flat, i, i + 1), Vector3.zero, stripe, smoothness: .03f, parent: parent);
            b.Add(Tube(path, wider, 26, Flat, 35, 40), Vector3.zero, stripe, smoothness: .03f, parent: parent);
            // The cuff, with ribs.
            b.Add(Tube(path, wider, 52, a => Flat(a) * (1 + .03f * Mathf.Sin(a * 26)), 0, 3), Vector3.zero, cloth, smoothness: .03f, parent: parent).XRay(Other, 2);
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
            if (front != null) parts.Add(b.Bake(b.Text(front, V(width / 2, .009f, 0), P(width * .82f, depth * .84f), size, ink, FaceUp, pivot)).GetComponent<MeshFilter>());
            if (back != null) parts.Add(b.Bake(b.Text(back, V(width * .56f, -.009f, 0), P(width * .74f, depth * .84f), size, ink, Underneath, pivot)).GetComponent<MeshFilter>());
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
                b.Text("NOT FLOUR", V(.01f, .23f, 0), P(.6f, .3f), 1.4f, Palette.SodaRed, V(90, 8, 0));
            }
            else
            {
                const float block = pages - .05f;
                b.Add(RoundedBox(width - .1f, block, depth - .1f, .01f, 1), V(.01f, .05f + block / 2, 0), Palette.Passenger, smoothness: .05f).XRay(Organic, 1.6f);
                // The edges of a few hundred pages.
                for (int i = 0; i < 5; i++) b.Add(RoundedBox(width - .095f, .004f, depth - .094f, .001f, 1), V(.012f, .08f + i * .036f, 0), Palette.BrickGrey, smoothness: .05f);
                b.Text("To be continued\nat gate 9B.", V(.03f, .055f + block, .1f), P(1.05f, .9f), 1.5f, Palette.Shadow, FaceUp);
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
                for (int i = 0; i < 9; i++) b.Add(Extrude(.008f, Ellipse(.12f, .24f, 14)), Quaternion.Euler(0, i * 40, 0) * V(0, 0, .17f) + V(0, i % 2 * .006f, .3f), i % 3 == 0 ? Palette.Passenger : Palette.Paper, V(0, i * 40, 0), .05f, parent: place);
                b.Add(Cylinder(.08f, .03f, 16), V(0, .01f, .3f), Palette.ConsoleYellow, smoothness: .05f, parent: place);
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
            b.Text("The one at the X-ray has kind eyes.\n\nAnd cold hands.", V(.03f, .13f, .1f), P(.85f, .9f), 1.1f, Palette.RoyalBlue, V(90, -3, 0));
            Transform cover = b.Pivot("Cover", V(-.54f, .19f, 0));
            b.Add(RoundedBox(1.1f, .025f, 1.54f, .01f, 1), V(.55f, 0, 0), Palette.ConsoleYellow, smoothness: .3f, parent: cover).XRay(Organic, 2);
            b.Text("PLANS", V(.59f, .016f, .3f), new Vector2(.8f, .3f), 2, Palette.Shadow, FaceUp, cover);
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
                    foreach (int side in new[] { -1, 1 }) b.Add(Cylinder(.05f, .02f, 14), V(.4f + side * .038f, .012f, -.24f), Palette.SodaRed, smoothness: .3f, parent: place);
                    b.Add(Extrude(.02f, P(-.082f, 0), P(.082f, 0), P(0, -.11f)), V(.4f, .012f, -.26f), Palette.SodaRed, smoothness: .3f, parent: place);
                    return null;
                });
        }

        public static PropBuilder FilmScript()
        {
            var b = new PropBuilder("FilmScript");
            b.Add(RoundedBox(1.5f, .13f, 2.1f, .008f, 1), V(0, .065f, 0), Palette.Passenger, smoothness: .05f).XRay(Organic, 1.7f);
            for (int i = 0; i < 4; i++) b.Add(RoundedBox(1.505f + i % 2 * .012f, .004f, 2.105f, .001f, 1), V(i % 2 * .008f, .025f + i * .028f, 0), Palette.BrickGrey, smoothness: .05f);
            b.Text("The bag did it.\n\nTHE END\n\n(unless it makes money)", V(.06f, .134f, 0), P(1.1f, 1.4f), 1.3f, Palette.Shadow, FaceUp);
            foreach (float z in new[] { -.75f, 0, .75f }) b.Add(Cylinder(.05f, .22f, 14), V(-.66f, .11f, z), Palette.ConsoleYellow, smoothness: .8f, metallic: .6f).XRay(Metal, 9);
            Pages.Leaf title = Leaf(b, V(-.6f, .175f, 0), 1.35f, 2.08f, "IT'S IN THE BAG\n\n<size=45%>Draft 9. Do not copy.\n(copy 14)</size>\n\n\n\n", "TOP SECRET", Palette.Paper, Palette.Shadow, 2);
            title.parts = title.parts.Append(b.Bake(b.Text("TOP SECRET", V(.68f, .01f, -.68f), P(1.1f, .34f), 2.6f, Palette.SodaRed, V(90, -12, 0), title.hinge)).GetComponent<MeshFilter>()).ToArray();
            return Opens(b, null, 1.35f, new Bounds(V(-.6f, .25f, 0), V(2.9f, .6f, 2.3f)), title,
                    Leaf(b, V(-.6f, .16f, 0), 1.35f, 2.08f, "1. INT. AIRPORT. DAY\n\nA BAG on a belt. It knows something.\n\nOFFICER\nIs this your bag?\n\nBAG\n(says nothing)", "2. EXT. AIRPORT\n\nIt explodes.\n\n3. INT. ANOTHER AIRPORT\n\nSo does that one.", Palette.Paper, Palette.Shadow, 1.1f),
                    Leaf(b, V(-.6f, .145f, 0), 1.35f, 2.08f, "46. INT. AIRPORT. DAY\n\nThe officer takes off his sunglasses. Under them he wears sunglasses.\n\nOFFICER\nNext.", "91. THE QUEUE\n\nApplauds, without letting go of its place.", Palette.Paper, Palette.Shadow, 1.1f))
                .Hiding("Ticket", Surprise.Way.Drop, V(0, .3f, 0), V(.9f, .8f, .2f), Note(b, "PARKING FINE\nStudio lot 7\nVehicle: horse", Palette.ConsoleYellow, Palette.Shadow));
        }
    }
}
