using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using Wayc.Game;
using static Wayc.Game.Shapes;

namespace Wayc.EditorTools
{
    /// <summary>
    /// What the halls and the scenes outside their windows are made of. Nearly everything is one of a few shapes that
    /// are stretched and shared by all airports, so fifty of them take up hardly more room than one.
    /// </summary>
    internal sealed class Scenery
    {
        private static readonly Dictionary<string, Mesh> Shared = new Dictionary<string, Mesh>();
        private readonly List<Cue> cues = new List<Cue>();

        public PropBuilder B { get; }
        public Rect Window { get; }
        public float Officer { get; }
        public const float Ground = -1.8f;

        public Scenery(PropBuilder b, Rect window, float officer) { B = b; Window = window; Officer = officer; }

        public static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        public static Vector3 V(float all) => Vector3.one * all;
        public static Vector2 P(float x, float y) => new Vector2(x, y);

        /// <summary>Where something should be to be seen through the window: 0 is its left side and 1 its right.</summary>
        public float X(float part, float z)
        {
            float eye = -.6f + Officer, inWindow = Mathf.Lerp(Window.xMin, Window.xMax, part);
            return eye + (inWindow - eye) * (z + 24) / 36.7f;
        }

        /// <summary>The same for heights: 0 is the lower edge of the window and 1 the upper.</summary>
        public float Y(float part, float z) => 4.4f + (Mathf.Lerp(Window.yMin, Window.yMax, part) - 4.4f) * (z + 24) / 36.7f;

        /// <summary>A place on the ground.</summary>
        public Transform At(float part, float z, float y = 0, string name = "Thing") => B.Pivot(name, V(X(part, z), Ground + y, z));
        /// <summary>A place seen in the window.</summary>
        public Transform Sky(float part, float height, float z, string name = "Thing") => B.Pivot(name, V(X(part, z), Y(height, z), z));
        public Transform Joint(Transform parent, float x, float y, float z, string name = "Joint") => B.Pivot(name, V(x, y, z), parent);

        // --- Shapes ---

        private static Mesh Share(string key, Func<Mesh> make)
        {
            if (Shared.TryGetValue(key, out Mesh mesh) && mesh != null) return mesh;
            string path = $"{PropBuilder.ArtFolder}/Meshes/Kit/{key}.asset";
            mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (mesh == null)
            {
                PropBuilder.EnsureFolder($"{PropBuilder.ArtFolder}/Meshes/Kit");
                mesh = make();
                AssetDatabase.CreateAsset(mesh, path);
            }
            return Shared[key] = mesh;
        }

        private GameObject Put(Mesh mesh, Transform parent, Vector3 at, Vector3 size, Color colour, Vector3 turn, float shine, float glow)
        {
            GameObject part = B.Add(mesh, at, colour, turn, shine, 0, glow, parent);
            part.transform.localScale = size;
            return part;
        }

        /// <param name="round">0 has crisp edges, 1 is soft, 2 is a cushion.</param>
        public GameObject Box(Transform parent, float x, float y, float z, float w, float h, float d, Color colour, Vector3 turn = default, int round = 0, float shine = .1f, float glow = 0) =>
            Put(Share("Box " + round, () => RoundedBox(1, 1, 1, new[] { .03f, .12f, .32f }[round], round + 1)), parent, V(x, y, z), V(w, h, d), colour, turn, shine, glow);

        public GameObject Ball(Transform parent, float x, float y, float z, Vector3 size, Color colour, Vector3 turn = default, float shine = .08f, float glow = 0) =>
            Put(Share("Ball", () => Capsule(.5f, 1.0001f, 24)), parent, V(x, y, z), size, colour, turn, shine, glow);

        public GameObject Ball(Transform parent, float x, float y, float z, float across, Color colour, float shine = .08f, float glow = 0) => Ball(parent, x, y, z, V(across), colour, default, shine, glow);

        public GameObject Rod(Transform parent, float x, float y, float z, float across, float height, Color colour, Vector3 turn = default, float shine = .1f, float glow = 0) =>
            Put(Share("Rod", () => Cylinder(.5f, 1, 24)), parent, V(x, y, z), V(across, height, across), colour, turn, shine, glow);

        /// <summary>Stands on the given point.</summary>
        public GameObject Cone(Transform parent, float x, float y, float z, float across, float height, Color colour, Vector3 turn = default, float top = 0, float shine = .05f) =>
            Put(Share($"Cone {top * 100:0}", () => Lathe(24, false, P(0, 0), P(.5f, 0), P(Mathf.Max(.001f, top / 2), 1), P(0, 1.0001f))), parent, V(x, y, z), V(across, height, across), colour, turn, shine, 0);

        public GameObject Pyramid(Transform parent, float x, float y, float z, float across, float height, Color colour, float yaw = 45) =>
            Put(Share("Pyramid", () => Lathe(4, false, P(0, 0), P(.7071f, 0), P(0, 1))), parent, V(x, y, z), V(across, height, across), colour, V(0, yaw, 0), .05f, 0);

        /// <summary>Half a ball: domes, hills, igloos.</summary>
        public GameObject Dome(Transform parent, float x, float y, float z, Vector3 size, Color colour, Vector3 turn = default, float shine = .05f) =>
            Put(Share("Dome", () => Lathe(28, true, Enumerable.Range(0, 11).Select(i => i * Mathf.PI / 20).Select(a => P(i0(Mathf.Cos(a) * .5f), Mathf.Sin(a))).Prepend(P(0, 0)).ToArray())), parent, V(x, y, z), size, colour, turn, shine, 0);

        private static float i0(float x) => x < .001f ? 0 : x;

        /// <summary>A ring standing up, seen from the front.</summary>
        public GameObject Hoop(Transform parent, float x, float y, float z, float across, float thick, Color colour, Vector3 turn = default) =>
            Put(Share($"Hoop {thick * 100:0}", () => Ring(.1f, Ellipse(1, 1, 40), Ellipse(1 - thick * 2, 1 - thick * 2, 40))), parent, V(x, y, z), V(across), colour, Quaternion.Euler(turn).eulerAngles + V(-90, 0, 0), .1f, 0);

        /// <summary>A rod from one place to another.</summary>
        public GameObject Pole(Transform parent, Vector3 from, Vector3 to, float across, Color colour, float shine = .1f) =>
            Rod(parent, (from.x + to.x) / 2, (from.y + to.y) / 2, (from.z + to.z) / 2, across, (to - from).magnitude, colour, Quaternion.FromToRotation(Vector3.up, to - from).eulerAngles, shine);

        /// <summary>A gable roof. It rests on y.</summary>
        public GameObject Roof(Transform parent, float x, float y, float z, float w, float h, float d, Color colour) => Cutout(parent, x, y, z, d, colour, P(-w / 2, 0), P(w / 2, 0), P(0, h));

        /// <summary>A flat shape standing up, facing whoever looks out. Only for what nothing else can be.</summary>
        public GameObject Cutout(Transform parent, float x, float y, float z, float thick, Color colour, params Vector2[] outline) =>
            B.Add(Extrude(thick, outline), V(x, y, z), colour, V(-90, 0, 0), .1f, parent: parent);

        public TMP_Text Text(Transform parent, string text, float x, float y, float z, float w, float h, Color ink, Vector3 turn = default) => B.Text(text, V(x, y, z), P(w, h), 60, ink, turn, parent);

        public Transform Sign(Transform parent, string text, float x, float y, float z, float w, float h, Color board, Color ink, float legs = 0, Vector3 turn = default)
        {
            Transform sign = Joint(parent, x, y, z, "Sign");
            sign.localRotation = Quaternion.Euler(turn);
            Box(sign, 0, 0, 0, w, h, .14f, board, round: 0, shine: .2f);
            Text(sign, text, 0, 0, -.1f, w * .88f, h * .84f, ink);
            if (legs > 0) foreach (int side in new[] { -1, 1 }) Rod(sign, side * w * .32f, -h / 2 - legs / 2, .05f, .13f, legs, Palette.Steel);
            return sign;
        }

        // --- Landscape ---

        /// <summary>A flat stretch of something from one side to the other: water, a road, snow.</summary>
        public void Strip(float from, float to, Color colour, float height = .05f, float shine = .1f) => Box(null, 20, Ground + height / 2, (from + to) / 2, 260, height, to - from, colour, shine: shine);

        public void Mountain(float part, float z, float across, float height, Color rock, Color? snow = null, float deep = .5f)
        {
            Transform at = At(part, z, name: "Mountain");
            at.localScale = V(1, 1, deep);
            Cone(at, 0, 0, 0, across, height, rock, V(0, part * 90, 0));
            if (snow.HasValue) Cone(at, 0, height * .66f, 0, across * .36f, height * .36f, snow.Value, V(0, part * 90, 0));
        }

        public void Hill(float part, float z, float across, float height, Color colour) => Dome(At(part, z, name: "Hill"), 0, 0, 0, V(across, height, across * .4f), colour);

        public void Tree(float part, float z, float height, Color? leaves = null)
        {
            Transform at = At(part, z, name: "Tree");
            Rod(at, 0, height * .25f, 0, height * .09f, height * .5f, Palette.Wood);
            foreach (Vector3 p in new[] { V(-.2f, .6f, 0), V(.2f, .66f, .05f), V(0, .82f, 0) }) Ball(at, p.x * height, p.y * height, p.z * height, height * .46f, leaves ?? Palette.Leaves);
        }

        public void Fir(float part, float z, float height, bool snowy = false)
        {
            Transform at = At(part, z, name: "Fir");
            Rod(at, 0, height * .1f, 0, height * .08f, height * .2f, Palette.Wood);
            for (int i = 0; i < 3; i++)
            {
                Cone(at, 0, height * (.14f + i * .24f), 0, height * (.5f - i * .12f), height * .4f, Palette.Leaves);
                if (snowy) Cone(at, 0, height * (.335f + i * .24f), 0, height * (.27f - i * .065f), height * .21f, Palette.Cloud);
            }
        }

        public Transform Palm(float part, float z, float height, float lean = .14f)
        {
            Transform at = At(part, z, name: "Palm");
            Vector3 Stem(float t) => V(t * t * lean * height, t * height, 0);
            for (int i = 0; i < 6; i++) Pole(at, Stem(i / 6f), Stem((i + 1.05f) / 6), height * (.085f - i * .005f), i % 2 == 0 ? Palette.Wood : Palette.Teddy);
            Transform top = Joint(at, Stem(1).x, height, 0, "Top");
            for (int i = 0; i < 8; i++)
            {
                Transform leaf = Joint(top, 0, 0, 0, "Leaf");
                leaf.localRotation = Quaternion.Euler(0, i * 45 + 10, 0);
                Box(leaf, height * .13f, height * .03f, 0, height * .28f, .07f, height * .1f, Palette.Leaves, V(0, 0, 10), 1);
                Box(leaf, height * .34f, -height * .035f, 0, height * .25f, .06f, height * .08f, Palette.Leaves, V(0, 0, -42), 1);
            }
            foreach (int side in new[] { -1, 1 }) Ball(top, side * .15f, -.12f, -.15f, height * .07f, Palette.Wood);
            return at;
        }

        public Transform Cactus(float part, float z, float height, Transform on = null)
        {
            Transform at = on != null ? on : At(part, z, name: "Cactus");
            float r = height * .17f;
            Ball(at, 0, height * .5f, 0, V(r * 1.25f, height, r * 1.25f), Palette.Lettuce);
            foreach (int side in new[] { -1, 1 })
            {
                Ball(at, side * height * .17f, height * (.42f + side * .06f), 0, V(height * .3f, r * .7f, r * .7f), Palette.Lettuce);
                Ball(at, side * height * .28f, height * (.56f + side * .06f), 0, V(r * .7f, height * .36f, r * .7f), Palette.Lettuce);
            }
            return at;
        }

        public void Clouds(Color colour, float seconds, params (float part, float height, float size)[] clouds)
        {
            int i = 0;
            foreach ((float part, float height, float size) in clouds)
            {
                Transform cloud = B.Pivot("Cloud", V(X(part, 85) - 45, height, 85));
                foreach ((float x, float y, float r) in new[] { (-2.2f, 0f, 1.3f), (0, .7f, 2f), (2.3f, .1f, 1.5f), (.9f, -.3f, 1.4f) }) Ball(cloud, x * size, y * size, 0, r * size * 2, colour, 0, .35f);
                ContentBuilder.Set(cloud.gameObject.AddComponent<Drifting>(), ("travel", V(90, 0, 0)), ("seconds", seconds), ("delay", seconds / 2 + i++ * 4f));
            }
        }

        /// <summary>A building with rows of windows. Bands are cheaper than windows and look the same from here.</summary>
        public Transform Block(float part, float z, float w, float h, Color wall, Color? glass = null, int floors = 0, float d = 3, bool panes = false)
        {
            Transform at = At(part, z, name: "Block");
            Box(at, 0, h / 2, 0, w, h, d, wall);
            if (floors == 0) floors = Mathf.Max(1, Mathf.RoundToInt(h / 1.3f));
            float step = h / floors;
            int across = Mathf.Max(2, Mathf.RoundToInt(w / .95f));
            for (int i = 0; i < floors; i++)
            {
                if (!panes) { Box(at, 0, (i + .55f) * step, -d / 2, w * .84f, step * .42f, .08f, glass ?? Palette.TvPicture, shine: .7f); continue; }
                for (int c = 0; c < across; c++) Box(at, ((c + .5f) / across - .5f) * w * .94f, (i + .55f) * step, -d / 2, w / across * .55f, step * .55f, .08f, glass ?? Palette.TvPicture, shine: .7f);
            }
            return at;
        }

        /// <summary>Seen behind nearly every airport in the world.</summary>
        public void ControlTower(Transform at, float height, Color wall)
        {
            Cone(at, 0, 0, 0, height * .2f, height * .76f, wall, top: .62f);
            Cone(at, 0, height * .72f, 0, height * .2f, height * .07f, wall, top: 1.6f);
            Rod(at, 0, height * .84f, 0, height * .33f, height * .12f, Palette.TvPicture, shine: .8f);
            Rod(at, 0, height * .91f, 0, height * .37f, height * .035f, wall);
        }

        // --- Somebody ---

        public sealed class Doll
        {
            public Transform Root, Body, Head;
            /// <summary>Left and right, as seen from the front.</summary>
            public Transform[] Arms, Legs;
        }

        /// <summary>A person of about two units, standing with their face to the window. Turn them 90 degrees left to walk to the right.</summary>
        public Doll Person(Transform at, Color clothes, float height = 2.2f, bool vest = false, Color? hat = null, int skin = 2, Color? trousers = null, Color? hair = null)
        {
            Transform root = Joint(at, 0, 0, 0, "Person");
            root.localScale = V(height / 2.2f);
            Color tone = Palette.SkinTones[skin], dark = trousers ?? Palette.Shadow;
            var doll = new Doll { Root = root, Body = Joint(root, 0, .8f, 0, "Body"), Arms = new Transform[2], Legs = new Transform[2] };
            Box(doll.Body, 0, .38f, 0, .62f, .82f, .42f, vest ? Palette.SafetyYellow : clothes, round: 2);
            if (vest) foreach (float y in new[] { .22f, .46f }) Box(doll.Body, 0, y, 0, .64f, .07f, .44f, Palette.Paper, round: 2, glow: .3f);
            doll.Head = Joint(doll.Body, 0, .78f, 0, "Head");
            Ball(doll.Head, 0, .27f, 0, V(.56f, .6f, .54f), tone);
            foreach (int side in new[] { -1, 1 }) Ball(doll.Head, side * .11f, .3f, -.25f, .075f, Palette.Shadow, .6f);
            Ball(doll.Head, 0, .22f, -.28f, .1f, tone);
            if (hat.HasValue) { Dome(doll.Head, 0, .36f, 0, V(.62f, .28f, .6f), hat.Value); Box(doll.Head, 0, .37f, -.3f, .5f, .05f, .26f, hat.Value, round: 1); }
            else Dome(doll.Head, 0, .34f, .03f, V(.6f, .28f, .6f), hair ?? Palette.HairColours[1]);
            for (int i = 0; i < 2; i++)
            {
                int side = i * 2 - 1;
                Transform arm = doll.Arms[i] = Joint(doll.Body, side * .38f, .68f, 0, "Arm");
                Ball(arm, 0, -.26f, 0, V(.2f, .68f, .22f), clothes);
                Ball(arm, 0, -.6f, 0, .19f, tone);
                Transform leg = doll.Legs[i] = Joint(root, side * .16f, .86f, 0, "Leg");
                Box(leg, 0, -.38f, 0, .25f, .82f, .28f, dark, round: 2);
                Box(leg, 0, -.79f, -.07f, .25f, .14f, .42f, Palette.Gunmetal, round: 2);
            }
            return doll;
        }

        public Doll Walk(Doll doll, float rate = 1.4f, Cue along = null)
        {
            for (int i = 0; i < 2; i++)
            {
                Act(doll.Legs[i], along).Swing(turn: V(i == 0 ? 32 : -32, 0, 0), rate: rate);
                Act(doll.Arms[i], along).Swing(turn: V(i == 0 ? -28 : 28, 0, 0), rate: rate);
            }
            return doll;
        }

        /// <summary>Gives somebody a thing to hold at the end of an arm.</summary>
        public Transform Hand(Doll doll, int arm) => Joint(doll.Arms[arm], 0, -.64f, 0, "Hand");

        // --- Something ---

        public sealed class Creature
        {
            public Transform Root, Body, Head, Tail;
            public Transform[] Legs;
        }

        public sealed class Shape
        {
            public float Long = 2, Round = .9f, Legs = .9f, Thick = .24f, Neck = .5f, NeckAngle = 40, Skull = .5f, Snout = .4f, Ears = .3f, EarAngle = 30, Tail = .6f, TailAngle = -50, TailThick = .1f;
            public Color Fur = Palette.Teddy, Belly = Palette.TeddyLight, Feet = Palette.Shadow, Face = Palette.Teddy, Nose = Palette.Shadow;
        }

        /// <summary>Anything with four legs. Looks to the right, and stands on the given place.</summary>
        public Creature Animal(Transform at, Shape s, float size = 1)
        {
            Transform root = Joint(at, 0, 0, 0, "Animal");
            root.localScale = V(size);
            var c = new Creature { Root = root, Body = Joint(root, 0, s.Legs + s.Round * .38f, 0, "Body"), Legs = new Transform[4] };
            Ball(c.Body, 0, 0, 0, V(s.Long, s.Round, s.Round * .9f), s.Fur);
            Ball(c.Body, 0, -s.Round * .1f, 0, V(s.Long * .8f, s.Round * .85f, s.Round * .8f), s.Belly);
            float a = s.NeckAngle * Mathf.Deg2Rad;
            Transform neck = Joint(c.Body, s.Long * .36f, s.Round * .18f, 0, "Neck");
            Vector3 end = V(Mathf.Cos(a), Mathf.Sin(a), 0) * s.Neck;
            if (s.Neck > .05f) Ball(neck, end.x / 2, end.y / 2, 0, V(s.Skull * .72f, s.Neck + s.Skull * .7f, s.Skull * .7f), s.Fur, V(0, 0, s.NeckAngle - 90));
            c.Head = Joint(neck, end.x, end.y, 0, "Head");
            Ball(c.Head, s.Skull * .1f, s.Skull * .1f, 0, V(s.Skull * 1.1f, s.Skull, s.Skull * .95f), s.Face);
            Ball(c.Head, s.Skull * .35f + s.Snout * .4f, -s.Skull * .05f, 0, V(s.Snout + s.Skull * .4f, s.Skull * .6f, s.Skull * .58f), s.Face);
            Ball(c.Head, s.Skull * .55f + s.Snout * .88f, s.Skull * .05f, 0, V(.12f, .14f, .2f) * (s.Skull * 1.6f), s.Nose, shine: .5f);
            foreach (int side in new[] { -1, 1 })
            {
                Ball(c.Head, s.Skull * .4f, s.Skull * .28f, side * s.Skull * .36f, s.Skull * .16f, Palette.Shadow, .7f);
                if (s.Ears > 0) Ball(c.Head, -s.Skull * .12f, s.Skull * .52f + s.Ears * .3f, side * s.Skull * .34f, V(s.Ears * .4f, s.Ears, s.Ears * .5f), s.Face, V(side * s.EarAngle, 0, 10));
            }
            c.Tail = Joint(c.Body, -s.Long * .46f, s.Round * .12f, 0, "Tail");
            float t = s.TailAngle * Mathf.Deg2Rad;
            if (s.Tail > 0) Ball(c.Tail, -Mathf.Cos(t) * s.Tail / 2, Mathf.Sin(t) * s.Tail / 2, 0, V(s.Tail, s.TailThick, s.TailThick), s.Fur, V(0, 0, -s.TailAngle));
            for (int i = 0; i < 4; i++)
            {
                Transform leg = c.Legs[i] = Joint(c.Body, (i < 2 ? 1 : -1) * s.Long * .29f, -s.Round * .2f, (i % 2 == 0 ? -1 : 1) * s.Round * .26f, "Leg");
                float length = s.Legs + s.Round * .18f;
                Rod(leg, 0, -length / 2, 0, s.Thick, length, s.Fur);
                Box(leg, s.Thick * .15f, -length + s.Thick * .25f, 0, s.Thick * 1.4f, s.Thick * .5f, s.Thick * 1.2f, s.Feet, round: 2);
            }
            return c;
        }

        public Creature Trot(Creature c, float rate = 1.6f, float angle = 26, Cue along = null)
        {
            for (int i = 0; i < 4; i++) Act(c.Legs[i], along).Swing(turn: V(0, 0, i == 0 || i == 3 ? angle : -angle), rate: rate);
            return c;
        }

        public Creature Sheep(Transform at, float size = 1, Color? wool = null)
        {
            Creature c = Animal(at, new Shape { Long = 1.5f, Round = 1, Legs = .55f, Thick = .16f, Neck = .3f, NeckAngle = 25, Skull = .42f, Snout = .2f, Ears = .28f, EarAngle = 75, Tail = .25f, TailThick = .2f, Fur = wool ?? Palette.Cloud, Belly = wool ?? Palette.Cloud, Face = Palette.Gunmetal, Feet = Palette.Gunmetal }, size);
            for (int i = 0; i < 9; i++) Ball(c.Body, -.56f + i % 3 * .5f, .2f - i / 3 % 2 * .05f, (i / 3 - 1) * .32f, .56f, wool ?? Palette.Cloud, 0);
            return c;
        }

        public Creature Penguin(Transform at, float size = 1)
        {
            Transform root = Joint(at, 0, 0, 0, "Penguin");
            root.localScale = V(size);
            var c = new Creature { Root = root, Body = Joint(root, 0, .1f, 0, "Body"), Legs = new Transform[2] };
            Ball(c.Body, 0, .62f, 0, V(.8f, 1.3f, .74f), Palette.Shadow);
            Ball(c.Body, 0, .56f, -.1f, V(.62f, 1.1f, .62f), Palette.Paper);
            c.Head = Joint(c.Body, 0, 1.22f, 0, "Head");
            Ball(c.Head, 0, .08f, 0, V(.54f, .5f, .52f), Palette.Shadow);
            foreach (int side in new[] { -1, 1 })
            {
                Ball(c.Head, side * .12f, .08f, -.17f, V(.22f, .26f, .16f), Palette.Paper);
                Ball(c.Head, side * .11f, .11f, -.25f, .06f, Palette.Shadow, .8f);
                Ball(c.Body, side * .2f, -.06f, -.16f, V(.28f, .1f, .36f), Palette.ToyOrange);
                Transform wing = c.Legs[(side + 1) / 2] = Joint(c.Body, side * .38f, .92f, 0, "Wing");
                Ball(wing, side * .05f, -.34f, 0, V(.13f, .76f, .36f), Palette.Shadow, V(0, 0, side * 10));
            }
            Cone(c.Head, 0, .02f, -.22f, .15f, .24f, Palette.ToyOrange, V(-90, 0, 0));
            return c;
        }

        // --- Traffic ---

        public sealed class Vehicle { public Transform Root, Body; public Transform[] Wheels; }

        /// <summary>An aircraft, nose to the right, resting on its wheels.</summary>
        public Vehicle Plane(Transform at, float length, Color tail, string name = "", Color? hull = null)
        {
            Transform root = Joint(at, 0, 0, 0, "Aircraft"), body = Joint(root, 0, length * .17f, 0, "Hull");
            float r = length * .125f;
            Color paint = hull ?? Palette.Paper;
            Ball(body, length * .2f, 0, 0, V(length * .6f, r, r), paint, shine: .4f);
            Rod(body, 0, 0, 0, r, length * .66f, paint, V(0, 0, 90), .4f);
            Cone(body, -length * .33f, 0, 0, r, length * .2f, paint, V(0, 0, 82), .25f, .4f);
            Box(body, length * .435f, r * .14f, 0, length * .035f, r * .2f, r * .55f, Palette.TvPicture, V(0, 0, -25), 1, .8f);
            for (int i = 0; i < 9; i++) Ball(body, length * (-.26f + i * .065f), r * .12f, -r * .48f, V(length * .02f, length * .026f, .05f), Palette.TvPicture);
            Box(body, -length * .44f, length * .13f, 0, length * .1f, length * .2f, length * .012f, tail, V(0, 0, 24));
            foreach (int side in new[] { -1, 1 })
            {
                Box(body, -length * .03f, -r * .25f, side * length * .22f, length * .14f, length * .012f, length * .4f, Palette.Steel, V(0, side * 24, 0));
                Box(body, -length * .45f, r * .25f, side * length * .09f, length * .07f, length * .01f, length * .16f, tail, V(0, side * 24, 0));
                Rod(body, length * .03f, -r * .55f, side * length * .16f, length * .055f, length * .1f, tail, V(0, 0, 90), .4f);
            }
            if (name != "") Text(body, name, length * .02f, -r * .2f, -r * .52f, length * .5f, r * .3f, tail);
            var wheels = new List<Transform>();
            foreach (Vector3 p in new[] { V(.3f, 0, 0), V(-.05f, 0, -.05f), V(-.05f, 0, .05f) })
            {
                Rod(root, p.x * length, length * .07f, p.z * length, length * .012f, length * .1f, Palette.Gunmetal);
                wheels.Add(Wheel(root, p.x * length, length * .028f, p.z * length, length * .056f));
            }
            return new Vehicle { Root = root, Body = body, Wheels = wheels.ToArray() };
        }

        public Transform Wheel(Transform parent, float x, float y, float z, float across, Color? hub = null)
        {
            Transform wheel = Joint(parent, x, y, z, "Wheel");
            Rod(wheel, 0, 0, 0, across, across * .36f, Palette.Shadow, V(90, 0, 0));
            Rod(wheel, 0, 0, -across * .17f, across * .5f, across * .06f, hub ?? Palette.Steel, V(90, 0, 0));
            Box(wheel, 0, 0, -across * .2f, across * .42f, across * .1f, across * .04f, Palette.Gunmetal);
            return wheel;
        }

        /// <summary>A car, going to the right.</summary>
        public Vehicle Car(Transform at, Color paint, float length = 3.4f, bool old = false)
        {
            Transform root = Joint(at, 0, 0, 0, "Car"), body = Joint(root, 0, length * .1f, 0, "Body");
            Box(body, 0, length * .1f, 0, length, length * .17f, length * .42f, paint, round: 2, shine: .6f);
            Box(body, -length * .04f, length * .23f, 0, length * .5f, length * .18f, length * .36f, paint, round: 2, shine: .6f);
            Box(body, -length * .04f, length * .24f, 0, length * .44f, length * .11f, length * .38f, Palette.TvPicture, round: 2, shine: .8f);
            Box(body, length * .49f, length * .06f, 0, length * .04f, length * .04f, length * .42f, Palette.Steel, round: 1, shine: .8f);
            foreach (int side in new[] { -1, 1 })
            {
                Ball(body, length * .47f, length * .12f, side * length * .14f, length * .07f, Palette.BananaFlesh, .5f, .6f);
                if (old) Box(body, -length * .42f, length * .2f, side * length * .17f, length * .24f, length * .09f, length * .03f, paint, V(0, 0, -14), 1, .6f);
            }
            if (old) Box(body, 0, length * .07f, 0, length * .96f, length * .025f, length * .43f, Palette.Steel, round: 1, shine: .8f);
            return new Vehicle { Root = root, Body = body, Wheels = new[] { -.3f, .31f }.SelectMany(x => new[] { -1, 1 }.Select(z => Wheel(root, x * length, length * .085f, z * length * .18f, length * .17f))).ToArray() };
        }

        /// <summary>The little tractor that pulls suitcases to the wrong aircraft.</summary>
        public Vehicle Tractor(Transform at, Color paint, float length = 2)
        {
            Transform root = Joint(at, 0, 0, 0, "Tractor"), body = Joint(root, 0, length * .15f, 0, "Body");
            Box(body, 0, length * .12f, 0, length, length * .24f, length * .55f, paint, round: 1, shine: .4f);
            Box(body, length * .22f, length * .3f, 0, length * .46f, length * .2f, length * .5f, paint, round: 1, shine: .4f);
            foreach (int side in new[] { -1, 1 }) foreach (float x in new[] { -.42f, .02f }) Rod(body, x * length, length * .5f, side * length * .22f, length * .035f, length * .55f, Palette.Gunmetal);
            Box(body, -length * .2f, length * .78f, 0, length * .58f, length * .05f, length * .56f, paint, round: 1);
            return new Vehicle { Root = root, Body = body, Wheels = new[] { -.3f, .3f }.SelectMany(x => new[] { -1, 1 }.Select(z => Wheel(root, x * length, length * .13f, z * length * .25f, length * .26f))).ToArray() };
        }

        public Transform Wagon(Transform at, float x, int seed, float length = 1.9f, int bags = 5)
        {
            Transform root = Joint(at, x, 0, 0, "Wagon");
            Box(root, 0, .42f, 0, length, .12f, 1.1f, Palette.Gunmetal);
            Box(root, length * .62f, .4f, 0, length * .3f, .06f, .08f, Palette.Gunmetal);
            foreach (float w in new[] { -.3f, .3f }) Wheel(root, w * length, .2f, -.45f, .4f);
            for (int i = 0; i < bags; i++) Suitcase(root, (i % 3 - 1) * length * .3f, .48f + i / 3 * .42f, (i * 7 + seed) % 3 * .1f - .1f, i + seed, .5f);
            return root;
        }

        private static readonly Color[] Leather = { Palette.Luggage, Palette.Denim, Palette.BrickButton, Palette.Umbrella, Palette.Cheese, Palette.WallStripe };

        public Transform Suitcase(Transform parent, float x, float y, float z, int seed, float size = 1)
        {
            Transform bag = Joint(parent, x, y, z, "Suitcase");
            Color colour = Leather[seed % Leather.Length];
            Box(bag, 0, size * .38f, 0, size, size * .76f, size * .42f, colour, round: 1, shine: .4f);
            Box(bag, 0, size * .82f, 0, size * .3f, size * .1f, size * .08f, Palette.Shadow, round: 1);
            foreach (int side in new[] { -1, 1 }) Box(bag, side * size * .28f, size * .38f, 0, size * .07f, size * .78f, size * .44f, Palette.Shadow, round: 0);
            return bag;
        }

        public void Roll(Vehicle v, float rate = 1, Cue along = null)
        {
            foreach (Transform wheel in v.Wheels) Turning(wheel, rate);
            Act(v.Body, along).Swing(move: V(0, .03f, 0), rate: 3);
        }

        /// <summary>Round and round.</summary>
        public Cue Turning(Transform what, float rounds, Vector3? axis = null) => Act(what).To(Mathf.Abs(1 / rounds), turn: (axis ?? V(0, 0, -1)) * (360 * Mathf.Sign(rounds)), ease: Ease.Steady);

        // --- Movement ---

        /// <summary>A script for something that moves. Every step takes some time and ends somewhere; what is not mentioned stays as it was.</summary>
        public sealed class Cue
        {
            private readonly Transform what;
            private readonly float delay;
            private readonly List<Act.Moment> moments = new List<Act.Moment> { new Act.Moment { size = Vector3.one, swing = 1 } };
            private Vector3 swingMove, swingTurn;
            private float rate = 1, phase;
            private Cue along;

            public Cue(Transform what, float delay, Cue along) { this.what = what; this.delay = delay; this.along = along; }

            public float Seconds => moments[moments.Count - 1].at;

            /// <summary>How it is in the beginning.</summary>
            public Cue From(Vector3? move = null, Vector3? turn = null, Vector3? size = null, float? swing = null)
            {
                moments[0] = Change(moments[0], 0, move, turn, size, 0, swing, Ease.Smooth);
                return this;
            }

            public Cue To(float seconds, Vector3? move = null, Vector3? turn = null, Vector3? size = null, Ease ease = Ease.Smooth, float hop = 0, float? swing = null)
            {
                moments.Add(Change(moments[moments.Count - 1], seconds, move, turn, size, hop, swing, ease));
                return this;
            }

            public Cue Wait(float seconds, float? swing = null) => To(seconds, swing: swing);

            /// <summary>Waits until this many seconds into the loop.</summary>
            public Cue Until(float at) => at > Seconds + .001f ? Wait(at - Seconds) : this;

            public Cue Swing(Vector3? move = null, Vector3? turn = null, float rate = 1, float phase = 0)
            {
                swingMove = move ?? Vector3.zero;
                swingTurn = turn ?? Vector3.zero;
                this.rate = rate;
                this.phase = phase;
                return this;
            }

            private static Act.Moment Change(Act.Moment last, float seconds, Vector3? move, Vector3? turn, Vector3? size, float hop, float? swing, Ease ease) => new Act.Moment
            {
                at = last.at + seconds, move = move ?? last.move, turn = turn ?? last.turn, size = size ?? last.size, hop = hop, swing = swing ?? last.swing, ease = ease
            };

            public void Save()
            {
                var act = what.gameObject.AddComponent<Act>();
                float length = along?.Seconds ?? 0, late = along?.delay ?? delay;
                // Legs stop when whoever they belong to does.
                List<Act.Moment> all = along != null && moments.Count == 1 ? along.moments.Select(m => new Act.Moment { at = m.at, size = Vector3.one, swing = m.swing, ease = m.ease }).ToList() : moments;
                ContentBuilder.Set(act, ("seconds", Mathf.Max(.01f, length, Seconds)), ("delay", late), ("swingMove", swingMove), ("swingTurn", swingTurn), ("swingRate", rate), ("swingPhase", phase));
                var data = new SerializedObject(act);
                SerializedProperty list = data.FindProperty("moments");
                list.arraySize = all.Count;
                for (int i = 0; i < all.Count; i++) list.GetArrayElementAtIndex(i).boxedValue = all[i];
                data.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        public Cue Act(Transform what, float delay = 0)
        {
            var cue = new Cue(what, delay, null);
            cues.Add(cue);
            return cue;
        }

        /// <summary>Goes on for as long as another one, and swings when that one does.</summary>
        public Cue Act(Transform what, Cue along)
        {
            var cue = new Cue(what, 0, along);
            cues.Add(cue);
            return cue;
        }

        public void Finish() { foreach (Cue cue in cues) cue.Save(); }
    }
}
