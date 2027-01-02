using System.Linq;
using UnityEditor;
using UnityEngine;
using Wayc.Game;
using static Wayc.Game.Shapes;
using static Wayc.Game.XRayMaterial;

namespace Wayc.EditorTools
{
    /// <summary>Things that can be turned on, things that should, and what else some airports care about.</summary>
    internal static partial class ItemProps
    {
        public static PropBuilder Laptop() => Laptop("Laptop", DeviceKind.Laptop);

        /// <summary>The same laptop from the outside. The X-ray does not agree.</summary>
        public static PropBuilder LaptopDummy() => Laptop("LaptopDummy", DeviceKind.Dummy);

        /// <summary>The other brand. Heavier, greyer and bought by somebody else's employer.</summary>
        public static PropBuilder LaptopPanes() => Laptop("LaptopPanes", DeviceKind.Panes);

        private static PropBuilder Laptop(string name, DeviceKind kind)
        {
            bool dull = kind == DeviceKind.Panes;
            Color shell = dull ? Palette.Gunmetal : Palette.MachineTrim;
            const float hinge = 1.0f, seam = .112f;
            var b = new PropBuilder(name);
            b.Add(RoundedBox(3.1f, .11f, 2.1f, .05f), V(0, .055f, 0), shell, smoothness: .6f, metallic: .6f).XRay(Other, 1.2f);
            Mesh key = RoundedBox(.17f, .02f, .15f, .01f, 1);
            var keys = new Mesh();
            keys.CombineMeshes(Enumerable.Range(0, 70).Select(i => new CombineInstance { mesh = key, transform = Matrix4x4.Translate(V((i % 14 - 6.5f) * .2f, 0, (2 - i / 14) * .18f)) }).ToArray());
            b.Add(keys, V(0, .112f, .35f), dull ? Palette.MachineTrim : Palette.Shadow, smoothness: .3f);
            b.Add(Extrude(.008f, RoundedRect(.95f, .55f, .06f)), V(0, .111f, -.6f), Palette.Steel, smoothness: .6f);

            Transform lid = b.Pivot("Lid", V(0, seam, hinge));
            Vector3 OnLid(float x, float y, float z) => V(x, y - seam, z - hinge);
            b.Add(RoundedBox(3.1f, .07f, 2.1f, .035f), OnLid(0, .15f, 0), shell, smoothness: .45f, metallic: .2f, parent: lid).XRay(Other, 1.2f);
            if (dull)
            {
                b.Print("DULL", OnLid(0, .19f, 0), P(1.5f, .5f), 6, Palette.MachineTrim, V(90, 0, 0), parent: lid);
                b.Add(Extrude(.008f, RoundedRect(.8f, .3f, .04f)), OnLid(1, .187f, -.75f), Palette.Paper, parent: lid);
                b.Print("PROPERTY OF\nSOMEBODY'S WORK", OnLid(1, .197f, -.75f), P(.74f, .26f), 1.4f, Palette.Shadow, V(90, 0, 0), parent: lid);
            }
            else Bapple(b, lid, OnLid);
            b.Add(Extrude(.006f, RoundedRect(3, 2, .06f)), OnLid(0, .114f, 0), Palette.Shadow, smoothness: .9f, parent: lid);
            GameObject display = Display(b, 2.8f, 1.806f, OnLid(0, .108f, 0), Quaternion.LookRotation(Vector3.up, Vector3.back), lid);

            if (kind != DeviceKind.Dummy) Insides(b);
            else Mystery(b);

            BoxCollider body = b.Root.AddComponent<BoxCollider>();
            body.center = V(0, .06f, 0);
            body.size = V(3.1f, .12f, 2.1f);
            var back = b.Pivot("Lid touch", Vector3.zero).gameObject.AddComponent<BoxCollider>();
            back.transform.SetParent(lid, false);
            back.center = OnLid(0, .155f, 0);
            back.size = V(3.1f, .07f, 2.1f);
            Device(b, kind, lid, display, new Vector2(1000, 645), body, back);
            return b;
        }

        /// <summary>Bitten on both sides, because it costs more.</summary>
        private static void Bapple(PropBuilder b, Transform lid, System.Func<float, float, float, Vector3> OnLid)
        {
            b.Add(Extrude(.012f, Ellipse(.34f, .36f)), OnLid(0, .19f, 0), Palette.Paper, smoothness: .8f, parent: lid);
            foreach (int side in new[] { -1, 1 })
                b.Add(Extrude(.014f, Ellipse(.14f, .14f)), OnLid(side * .17f, .19f, .02f), Palette.MachineTrim, smoothness: .45f, metallic: .2f, parent: lid);
            b.Add(Extrude(.012f, Ellipse(.06f, .14f)), OnLid(.05f, .19f, .24f), Palette.Paper, V(0, 30, 0), .8f, parent: lid);
        }

        private static void Insides(PropBuilder b)
        {
            b.Hidden(Extrude(.03f, P(-1.4f, .9f), P(1.4f, .9f), P(1.4f, .2f), P(.5f, .2f), P(.5f, .42f), P(-.6f, .42f), P(-.6f, .1f), P(-1.4f, .1f)),
                V(0, .06f, 0)).XRay(Metal, 2.2f);
            foreach (Vector4 chip in new[] { new Vector4(-.2f, .66f, .34f, .3f), new Vector4(.35f, .66f, .24f, .24f), new Vector4(-1.05f, .34f, .5f, .18f), new Vector4(.95f, .34f, .56f, .16f) })
                b.Hidden(RoundedBox(chip.z, .04f, chip.w, .01f, 1), V(chip.x, .06f, chip.y)).XRay(Metal, 8);
            foreach (float x in new[] { -1f, 1f })
            {
                b.Hidden(Ring(.04f, Ellipse(.5f, .5f), Ellipse(.38f, .38f)), V(x, .06f, .64f)).XRay(Metal, 5);
                b.Hidden(Cylinder(.08f, .05f, 14), V(x, .06f, .64f)).XRay(Metal, 7);
            }
            for (int i = 0; i < 5; i++)
                b.Hidden(RoundedBox(.5f, .07f, .74f, .03f), V(-1.1f + i * .55f, .055f, -.56f)).XRay(Organic, 7);
            b.Hidden(Cylinder(.035f, 2.4f, 10), V(0, .1f, 1f), V(0, 0, 90)).XRay(Metal, 7);
        }

        /// <summary>No computer in sight. Cogs, an alarm clock, a curly wire and something in a bag.</summary>
        private static void Mystery(PropBuilder b)
        {
            Vector2[] Cog(float radius, int teeth) => Enumerable.Range(0, teeth * 4).Select(i =>
            {
                float a = i * Mathf.PI * 2 / (teeth * 4), r = i % 4 < 2 ? radius : radius * .8f;
                return P(Mathf.Cos(a) * r, Mathf.Sin(a) * r);
            }).ToArray();
            foreach ((float x, float z, float radius, int teeth) in new[] { (-1f, .4f, .42f, 12), (-.38f, .66f, .27f, 8), (-.52f, .1f, .2f, 7) })
            {
                b.Hidden(Extrude(.04f, Cog(radius, teeth)), V(x, .06f, z)).XRay(Metal, 7);
                b.Hidden(Cylinder(radius * .3f, .04f, 14), V(x, .06f, z)).XRay(Metal, -7);
            }
            b.Hidden(Ring(.05f, Ellipse(1, 1), Ellipse(.86f, .86f)), V(.7f, .06f, .3f)).XRay(Metal, 9);
            b.Hidden(RoundedBox(.05f, .04f, .36f, .01f, 1), V(.7f, .06f, .46f)).XRay(Metal, 12);
            b.Hidden(RoundedBox(.25f, .04f, .05f, .01f, 1), V(.81f, .06f, .3f)).XRay(Metal, 12);
            Vector3[] wire = Enumerable.Range(0, 90).Select(i => i / 89f).Select(t => V(-.95f + t * 1.6f, .06f, -.2f + Mathf.Sin(t * 40) * .09f)).ToArray();
            b.Hidden(Tube(wire, wire.Select(_ => .018f).ToArray(), 6), Vector3.zero).XRay(Metal, 9);
            for (int i = 0; i < 4; i++) b.Hidden(Capsule(.05f, .95f, 14), V(-1.05f + i * .13f, .06f, -.62f), FaceUp).XRay(Organic, 12);
            b.Hidden(RoundedBox(1.2f, .08f, .6f, .035f), V(.65f, .055f, -.62f)).XRay(Liquid, 5);
        }

        /// <summary>A picture that is off until somebody turns it on. Its front is towards -Z before it is turned.</summary>
        private static GameObject Display(PropBuilder b, float width, float height, Vector3 at, Quaternion turn, Transform parent, float gap = 0)
        {
            float x = width / 2, y = height / 2;
            var quad = new Mesh
            {
                vertices = new[] { V(-x, -y, 0), V(-x, y, 0), V(x, y, 0), V(x, -y, 0) }, uv = new[] { P(0, 0), P(0, 1), P(1, 1), P(1, 0) },
                normals = Enumerable.Repeat(Vector3.back, 4).ToArray(), triangles = new[] { 0, 1, 2, 0, 2, 3 }
            };
            if (gap > 0)
            {
                // One picture on two screens, with a hinge where nobody can see it.
                float g = gap / 2;
                quad = new Mesh
                {
                    vertices = new[] { V(-x, -y, 0), V(-x, -g * height, 0), V(x, -g * height, 0), V(x, -y, 0), V(-x, g * height, 0), V(-x, y, 0), V(x, y, 0), V(x, g * height, 0) },
                    uv = new[] { P(0, 0), P(0, .5f - g), P(1, .5f - g), P(1, 0), P(0, .5f + g), P(0, 1), P(1, 1), P(1, .5f + g) },
                    normals = Enumerable.Repeat(Vector3.back, 8).ToArray(), triangles = new[] { 0, 1, 2, 0, 2, 3, 4, 5, 6, 4, 6, 7 }
                };
            }
            GameObject display = b.Hidden(quad, at, turn.eulerAngles, parent);
            display.name = "Display";
            var picture = display.AddComponent<MeshRenderer>();
            picture.sharedMaterial = ScreenMaterial();
            picture.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            picture.enabled = false;
            display.AddComponent<BoxCollider>().size = V(width, height, .03f);
            return display;
        }

        private static Material ScreenMaterial()
        {
            const string path = PropBuilder.ArtFolder + "/Screen.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null) AssetDatabase.CreateAsset(material = new Material(Shader.Find("Universal Render Pipeline/Unlit")), path);
            return material;
        }

        private static void Device(PropBuilder b, DeviceKind kind, Transform lid, GameObject display, Vector2 resolution, params Collider[] body)
        {
            Collider[] touch = body.Append(display.GetComponent<Collider>()).ToArray();
            foreach (Collider part in touch) part.enabled = false;
            var data = new SerializedObject(b.Root.AddComponent<Device>());
            data.FindProperty("kind").intValue = (int)kind;
            data.FindProperty("lid").objectReferenceValue = lid;
            data.FindProperty("display").objectReferenceValue = display.GetComponent<Renderer>();
            data.FindProperty("resolution").vector2Value = resolution;
            Fill(data.FindProperty("touch"), touch);
            data.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void Disc(PropBuilder b, float y)
        {
            b.Hidden(Ring(.02f, Ellipse(1.2f, 1.2f), Ellipse(.36f, .36f)), V(0, y, 0)).XRay(Metal, 3.5f);
            b.Hidden(Ring(.02f, Ellipse(.36f, .36f), Ellipse(.15f, .15f)), V(0, y, 0)).XRay(Other, 6);
        }

        /// <summary>A disc in a paper sleeve, with handwriting on it. Nothing honest has handwriting on it.</summary>
        public static PropBuilder DiscCopy()
        {
            var b = new PropBuilder("DiscCopy");
            b.Add(RoundedBox(1.3f, .05f, 1.3f, .015f, 1), V(0, .025f, 0), Palette.Paper, smoothness: .05f).XRay(Organic, 1.5f);
            // A flap to close it with, which never stays closed.
            b.Add(RoundedBox(1.28f, .012f, .22f, .005f, 1), V(0, .056f, .55f), Palette.Passenger, smoothness: .05f);
            Transform disc = b.Pivot("Disc", V(0, .055f, 0));
            b.Add(Extrude(.006f, Ellipse(.88f, .88f, 48)), Vector3.zero, Palette.Steel, smoothness: .95f, metallic: .7f, parent: disc);
            b.Add(Extrude(.007f, Ellipse(.16f, .16f)), V(0, .002f, 0), Palette.Paper, smoothness: .1f, parent: disc);
            Disc(b, .025f);
            b.Print("DIE VERY\nHARD", V(0, .008f, .22f), new Vector2(.54f, .22f), 1.6f, Palette.SodaRed, V(90, 4, 0), disc);
            b.Print("copy of\nthe copy", V(0, .008f, -.22f), new Vector2(.5f, .2f), 1.4f, Palette.MetalLamp, V(90, -5, 0), disc);
            return Trick(b, TrinketKind.Twist, disc);
        }

        /// <summary>Bought in a shop, once upon a time. Looks just like a copy in the X-ray.</summary>
        public static PropBuilder DiscBought()
        {
            var b = new PropBuilder("DiscBought");
            b.Add(RoundedBox(1.36f, .09f, 1.9f, .03f), V(0, .045f, 0), Palette.Shadow, smoothness: .6f).XRay(Other, 1);
            b.Add(Extrude(.01f, Ellipse(1.2f, 1.2f)), V(0, .096f, 0), Palette.Steel, smoothness: .95f, metallic: .7f);
            b.Add(Extrude(.012f, Ellipse(.36f, .36f)), V(0, .098f, 0), Palette.ToyOrange, smoothness: .5f);
            b.Print("DISC 1 OF 1", V(0, .106f, .36f), P(.7f, .2f), 1, Palette.Shadow, FaceUp);
            Disc(b, .075f);
            Transform lid = b.Pivot("Lid", V(-.68f, .11f, 0));
            b.Add(RoundedBox(1.36f, .05f, 1.9f, .02f), V(.68f, .02f, 0), Palette.Shadow, smoothness: .6f, parent: lid).XRay(Other, 1);
            b.Add(RoundedBox(1.26f, .01f, 1.84f, .004f, 1), V(.7f, .046f, 0), Palette.TvPicture, smoothness: .7f, parent: lid);
            b.Add(Extrude(.01f, Ellipse(.8f, .8f)), V(.7f, .05f, -.1f), Palette.ToyOrange, smoothness: .5f, parent: lid);
            b.Print("DIE VERY HARD 5", V(.7f, .059f, .62f), new Vector2(1.1f, .3f), 2.4f, Palette.Paper, FaceUp, lid);
            b.Print("STILL QUITE HARD", V(.7f, .059f, -.1f), new Vector2(.7f, .3f), 1.5f, Palette.Shadow, FaceUp, lid);
            b.Add(RoundedBox(.72f, .012f, .26f, .005f, 1), V(.88f, .054f, -.72f), Palette.Banana, V(0, -8, 0), .3f, parent: lid);
            b.Print("PAID IN FULL", V(.88f, .062f, -.72f), new Vector2(.66f, .2f), 1.2f, Palette.Shadow, V(90, -8, 0), lid);
            b.Print("Copying this film is wrong.\nSo is watching it.", V(.68f, -.007f, .2f), P(1.1f, .6f), 1.2f, Palette.Paper, Underneath, lid);
            return Trick(b, TrinketKind.Cover, lid);
        }

        /// <summary>Gerald.</summary>
        public static PropBuilder PotPlant()
        {
            var b = new PropBuilder("PotPlant");
            // Lying down, as he does not like flying.
            Transform plant = b.Pivot("Plant", V(0, .42f, -.75f));
            plant.localRotation = FaceUpwards;
            b.Add(Lathe(28, true, P(0, 0), P(.29f, 0), P(.38f, .52f), P(.42f, .52f), P(.42f, .64f), P(0, .64f)), Vector3.zero, Palette.Terracotta, smoothness: .15f, parent: plant).XRay(Other, 1.4f);
            b.Hidden(Cylinder(.3f, .5f, 20), V(0, .32f, 0), parent: plant).XRay(Organic, 1.6f);
            b.Add(Capsule(.23f, 1.1f, 22), V(0, 1.05f, 0), Palette.Umbrella, smoothness: .2f, parent: plant).XRay(Organic, 2.2f);
            foreach (int side in new[] { -1, 1 })
            {
                b.Add(Capsule(.1f, .42f, 16), V(side * .27f, .98f + side * .08f, 0), Palette.Umbrella, V(0, 0, 90), .2f, parent: plant).XRay(Organic, 2.2f);
                b.Add(Capsule(.1f, .4f, 16), V(side * .4f, 1.12f + side * .08f, 0), Palette.Umbrella, smoothness: .2f, parent: plant).XRay(Organic, 2.2f);
            }
            b.Add(Capsule(.09f, .2f, 14), V(0, 1.62f, 0), Palette.SlipperPink, smoothness: .3f, parent: plant).XRay(Organic, 1.5f);
            for (int i = 0; i < 26; i++)
            {
                float a = i * 2.4f, y = .72f + i * .027f;
                b.Add(Cylinder(.007f, .09f, 5), V(Mathf.Cos(a) * .24f, y, Mathf.Sin(a) * .24f), Palette.Paper, Quaternion.FromToRotation(Vector3.up, V(Mathf.Cos(a), 0, Mathf.Sin(a))).eulerAngles, .1f, parent: plant);
            }
            // Soil, and the small stones that come with every cactus.
            b.Add(Cylinder(.375f, .04f, 28), V(0, .64f, 0), Palette.Mud, smoothness: 0, parent: plant);
            for (int i = 0; i < 16; i++) b.Add(Capsule(.022f + i % 3 * .008f, .05f + i % 3 * .016f, 8), Quaternion.Euler(0, i * 137.5f, 0) * V(0, .665f, .26f + i % 4 * .025f), i % 3 == 0 ? Palette.Concrete : Palette.Sandstone, smoothness: .1f, parent: plant);
            Transform gerald = Together(b);
            return Trick(b, TrinketKind.Water, gerald, loose: Loose(b, V(.3f, 1.3f, 1.1f), Capsule(.028f, .1f, 8), new[] { Palette.Water }, 16, 14, V(-.5f, -.6f, -.4f), 1.4f, .25f, .7f, 5, .5f))
                .Hiding("Sneeze", Surprise.Way.Pop, V(0, .9f, .5f), V(-.5f, 1.1f, .7f), place =>
                {
                    for (int i = 0; i < 7; i++) b.Add(Capsule(.08f + i % 3 * .03f, .17f + i % 3 * .06f, 12), V(-.11f * i, .05f * (i % 2), .07f * (i % 3 - 1)), Palette.Cloud, smoothness: .1f, parent: place);
                    return null;
                }, Noise.Sneeze);
        }

        /// <summary>Stands up straight when the item is turned towards you.</summary>
        private static readonly Quaternion FaceUpwards = Quaternion.LookRotation(Vector3.down, Vector3.forward);
    }
}
