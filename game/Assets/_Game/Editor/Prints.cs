using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Wayc.Game;
using static Wayc.Game.Shapes;

namespace Wayc.EditorTools
{
    /// <summary>What is printed on T-shirts: postcards from places, and words that somebody was pleased with.</summary>
    internal static partial class ItemProps
    {
        /// <summary>Flat shapes on top of each other, the first one at the bottom.</summary>
        private sealed class Artwork
        {
            public readonly string Words;
            public readonly List<(Color colour, List<(Mesh, Matrix4x4)> shapes)> Layers = new List<(Color, List<(Mesh, Matrix4x4)>)>();

            public Artwork(string words, Color sky, Color ground)
            {
                Words = words;
                Draw(Palette.Shadow, RoundedRect(CardWidth, CardHeight, .07f));
                Draw(sky, Box(0, .17f, CardWidth - .08f, .72f));
                Draw(ground, Box(0, -.13f, CardWidth - .08f, .12f));
            }

            /// <summary>Things of the same colour that do not touch each other share a layer.</summary>
            public Artwork Draw(Color colour, params Vector2[][] outlines)
            {
                Layers.Add((colour, outlines.Select(o => (Extrude(.005f, o), Matrix4x4.identity)).ToList()));
                return this;
            }
        }

        private const float CardWidth = 1.28f, CardHeight = 1.14f;
        /// <summary>How many prints there are next to each other, and how many rows.</summary>
        private static readonly Vector2Int Sheet = new Vector2Int(6, 3);

        /// <summary>
        /// All the prints on one picture. Drawn with shapes like everything else, but seen by the game as a single flat
        /// thing, so there are no layers that can show through each other.
        /// </summary>
        private static Material PrintSheet()
        {
            const string picturePath = PropBuilder.ArtFolder + "/ShirtPrints.png", materialPath = PropBuilder.ArtFolder + "/ShirtPrints.mat";
            const int high = 456, wide = 512;
            var table = new PropBuilder("Prints");
            var inks = new Dictionary<Color, Material>();
            var used = new List<Mesh>();
            // Far away from everything that has a light or a shadow.
            table.Root.transform.position = new Vector3(0, -4000, 0);
            int at = 0;
            foreach (Artwork art in Artworks())
            {
                Vector3 middle = V((at % Sheet.x + .5f) * CardWidth, 0, -(at / Sheet.x + .5f) * CardHeight);
                at++;
                float above = 0;
                foreach ((Color colour, List<(Mesh, Matrix4x4)> shapes) in art.Layers)
                {
                    if (!inks.TryGetValue(colour, out Material ink)) { inks[colour] = ink = new Material(Shader.Find("Universal Render Pipeline/Unlit")); ink.SetColor("_BaseColor", colour); }
                    Mesh mesh = Merge(shapes);
                    used.Add(mesh);
                    var part = new GameObject("Shape");
                    part.transform.SetParent(table.Root.transform, false);
                    part.transform.localPosition = middle + V(0, above += .02f, 0);
                    part.AddComponent<MeshFilter>().sharedMesh = mesh;
                    part.AddComponent<MeshRenderer>().sharedMaterial = ink;
                    // The corners are rounded on the shirt instead.
                    if (above < .03f) part.transform.localScale = V(1.15f, 1, 1.15f);
                }
                table.Text(art.Words, middle + V(0, above + .05f, -.37f), P(CardWidth - .1f, .32f), 2, Palette.Paper, FaceUp).ForceMeshUpdate();
            }
            if (at > Sheet.x * Sheet.y) throw new InvalidOperationException("There is no room for more prints on the picture.");

            var eye = new GameObject("Eye").AddComponent<Camera>();
            eye.transform.SetParent(table.Root.transform, false);
            eye.transform.localPosition = V(Sheet.x * CardWidth / 2, 5, -Sheet.y * CardHeight / 2);
            eye.transform.localRotation = Quaternion.Euler(FaceUp);
            eye.orthographic = true;
            eye.orthographicSize = Sheet.y * CardHeight / 2;
            eye.aspect = Sheet.x * CardWidth / (Sheet.y * CardHeight);
            eye.farClipPlane = 10;
            eye.clearFlags = CameraClearFlags.SolidColor;
            eye.backgroundColor = Palette.Shadow;
            var film = new RenderTexture(wide * Sheet.x, high * Sheet.y, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 8 };
            eye.targetTexture = film;
            eye.Render();
            RenderTexture before = RenderTexture.active;
            RenderTexture.active = film;
            var picture = new Texture2D(film.width, film.height, TextureFormat.RGB24, false);
            picture.ReadPixels(new Rect(0, 0, film.width, film.height), 0, 0);
            RenderTexture.active = before;
            System.IO.File.WriteAllBytes(picturePath, picture.EncodeToPNG());
            eye.targetTexture = null;
            UnityEngine.Object.DestroyImmediate(film);
            UnityEngine.Object.DestroyImmediate(picture);
            UnityEngine.Object.DestroyImmediate(table.Root);
            foreach (Mesh mesh in used) UnityEngine.Object.DestroyImmediate(mesh);
            foreach (Material ink in inks.Values) UnityEngine.Object.DestroyImmediate(ink);

            AssetDatabase.ImportAsset(picturePath);
            var importer = (TextureImporter)AssetImporter.GetAtPath(picturePath);
            if (importer.maxTextureSize != 4096 || importer.anisoLevel != 4)
            {
                importer.maxTextureSize = 4096;
                importer.anisoLevel = 4;
                importer.npotScale = TextureImporterNPOTScale.None;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.SaveAndReimport();
            }
            var material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                material.SetFloat("_Smoothness", .08f);
                AssetDatabase.CreateAsset(material, materialPath);
            }
            material.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(picturePath));
            EditorUtility.SetDirty(material);
            return material;
        }

        private static Vector2[] Box(float x, float y, float width, float height) => new[] { P(x - width / 2, y + height / 2), P(x + width / 2, y + height / 2), P(x + width / 2, y - height / 2), P(x - width / 2, y - height / 2) };
        private static Vector2[] Disc(float x, float y, float size, float high = 0) => Ellipse(size, high > 0 ? high : size, 28).Select(p => p + P(x, y)).ToArray();
        private static Vector2[] Shape(params float[] corners) => Enumerable.Range(0, corners.Length / 2).Select(i => P(corners[i * 2], corners[i * 2 + 1])).ToArray();
        private static Vector2[] Moved(Vector2[] outline, float x, float y, float size = 1, float turn = 0) =>
            outline.Select(p => { float c = Mathf.Cos(turn * Mathf.Deg2Rad), s = Mathf.Sin(turn * Mathf.Deg2Rad); return P((p.x * c - p.y * s) * size + x, (p.x * s + p.y * c) * size + y); }).ToArray();
        private static Vector2[] Wave(float y, float high, float width = CardWidth - .08f) => Enumerable.Range(0, 33).Select(i => i / 32f)
            .Select(t => P((t - .5f) * width, y + high * Mathf.Sin(t * Mathf.PI * 7))).Concat(new[] { P(width / 2, -.19f), P(-width / 2, -.19f) }).ToArray();

        // Everything stands on -0.07, and there is room up to 0.53.
        private static IEnumerable<Artwork> Artworks()
        {
            Color paper = Palette.Paper, dark = Palette.Shadow, sun = Palette.ConsoleYellow;
            Vector2[] plane = Shape(0, .2f, .03f, .15f, .035f, .05f, .2f, -.04f, .2f, -.08f, .035f, -.035f, .025f, -.13f, .08f, -.17f, .08f, -.2f, 0, -.18f, -.08f, -.2f, -.08f, -.17f, -.025f, -.13f, -.035f, -.035f, -.2f, -.08f, -.2f, -.04f, -.035f, .05f, -.03f, .15f);

            yield return new Artwork("PLANE\nAND SIMPLE", Palette.Water, Palette.Water)
                .Draw(Palette.Cloud, Disc(-.3f, .08f, .34f, .13f), Disc(.34f, .36f, .28f, .11f), Disc(.3f, -.02f, .36f, .1f)).Draw(paper, Moved(plane, 0, .17f, 1.45f, -52));
            yield return new Artwork("RESTING\nBEACH FACE", Palette.ToyOrange, Palette.Sandstone)
                .Draw(sun, Disc(.2f, .12f, .44f)).Draw(Palette.RoyalBlue, Wave(.02f, .014f)).Draw(Palette.Sandstone, Disc(-.3f, -.1f, .56f, .17f))
                .Draw(Palette.Wood, Shape(-.34f, -.06f, -.29f, -.06f, -.25f, .3f, -.285f, .3f))
                .Draw(Palette.Leaves, Shape(-.27f, .32f, -.1f, .4f, .05f, .27f, -.1f, .32f), Shape(-.27f, .3f, -.44f, .38f, -.57f, .24f, -.42f, .3f), Shape(-.27f, .33f, -.2f, .5f, -.05f, .5f, -.17f, .44f), Shape(-.28f, .33f, -.35f, .5f, -.5f, .48f, -.37f, .43f));
            yield return new Artwork("CAN'T AFJORD\nTHIS", Palette.Water, Palette.DeepSea)
                .Draw(Palette.DeepSea, Box(0, -.05f, CardWidth - .08f, .14f)).Draw(Palette.Umbrella, Shape(-.6f, .01f, -.6f, .44f, -.4f, .5f, -.14f, .01f), Shape(.1f, .01f, .36f, .42f, .6f, .5f, .6f, .01f))
                .Draw(paper, Shape(-.505f, .468f, -.4f, .5f, -.31f, .332f, -.4f, .37f, -.47f, .33f), Shape(.3f, .325f, .36f, .42f, .5f, .467f, .46f, .36f, .38f, .38f))
                .Draw(Palette.SodaRed, Shape(-.16f, -.02f, -.12f, -.075f, .1f, -.075f, .14f, -.02f));
            yield return new Artwork("CACTUS MAKES\nPERFECT", Palette.Mustard, Palette.Terracotta)
                .Draw(Palette.ToyOrange, Disc(.34f, .33f, .22f))
                .Draw(Palette.Leaves, RoundedRect(.15f, .54f, .07f).Select(p => p + P(-.02f, .18f)).ToArray())
                .Draw(Palette.Leaves, Shape(-.06f, .1f, -.27f, .1f, -.27f, .32f, -.19f, .32f, -.19f, .18f, -.06f, .18f), Shape(.02f, .16f, .23f, .16f, .23f, .38f, .15f, .38f, .15f, .24f, .02f, .24f));
            yield return new Artwork("EIFFEL\nFOR YOU", Palette.SlipperPink, Palette.Leaves)
                .Draw(dark, Shape(-.2f, -.07f, -.1f, -.07f, -.055f, .05f, .055f, .05f, .1f, -.07f, .2f, -.07f, .09f, .12f, .04f, .32f, .012f, .53f, -.012f, .53f, -.04f, .32f, -.09f, .12f))
                .Draw(dark, Box(0, .11f, .25f, .025f), Box(0, .3f, .12f, .02f)).Draw(Palette.SodaRed, Moved(Heart(.17f), .33f, .36f));
            yield return new Artwork("A PISA\nCAKE", Palette.Water, Palette.Leaves)
                .Draw(Palette.Cream, Moved(Box(0, .25f, .24f, .5f), -.06f, -.05f, 1, -9))
                .Draw(Palette.BrickGrey, Enumerable.Range(0, 5).Select(i => Moved(Box(0, .05f + i * .1f, .28f, .018f), -.06f, -.05f, 1, -9)).ToArray())
                .Draw(Palette.BrickGrey, Enumerable.Range(0, 12).Select(i => Moved(Box(-.07f + i % 3 * .07f, .1f + i / 3 * .1f, .03f, .055f), -.06f, -.05f, 1, -9)).ToArray());
            yield return new Artwork("IN DE-NILE\nSINCE CAIRO", Palette.Banana, Palette.Sandstone)
                .Draw(Palette.ToyOrange, Disc(-.4f, .38f, .18f)).Draw(Palette.Crust, Shape(-.36f, -.07f, .04f, .42f, .44f, -.07f)).Draw(Palette.Wood, Shape(.04f, .42f, .14f, -.07f, .44f, -.07f))
                .Draw(Palette.Crust, Shape(-.58f, -.07f, -.36f, .2f, -.14f, -.07f)).Draw(Palette.Wood, Shape(-.36f, .2f, -.3f, -.07f, -.14f, -.07f));
            yield return new Artwork("KOALA-FIED\nTRAVELLER", Palette.DeepSea, Palette.Leaves)
                .Draw(Palette.BrickGrey, Disc(-.24f, .33f, .24f), Disc(.24f, .33f, .24f)).Draw(Palette.SlipperPink, Disc(-.24f, .32f, .12f), Disc(.24f, .32f, .12f))
                .Draw(Palette.BrickGrey, Disc(0, .2f, .46f, .42f)).Draw(dark, Disc(0, .15f, .1f, .17f), Disc(-.12f, .25f, .045f), Disc(.12f, .25f, .045f));
            yield return new Artwork("GOUDA\nVIBES ONLY", Palette.Water, Palette.Leaves)
                .Draw(Palette.Crust, Shape(-.13f, -.07f, -.08f, .28f, .08f, .28f, .13f, -.07f)).Draw(Palette.Wood, Shape(-.1f, .28f, 0, .4f, .1f, .28f))
                .Draw(paper, Moved(Box(0, .15f, .06f, .24f), 0, .29f, 1, 22), Moved(Box(0, .15f, .06f, .24f), 0, .29f, 1, 112), Moved(Box(0, .15f, .06f, .24f), 0, .29f, 1, 202), Moved(Box(0, .15f, .06f, .24f), 0, .29f, 1, 292))
                .Draw(Palette.Tulip, Disc(-.42f, -.05f, .08f), Disc(-.3f, -.05f, .08f), Disc(.3f, -.05f, .08f), Disc(.42f, -.05f, .08f));
            yield return new Artwork("OH MY\nCOD", Palette.DeepSea, Palette.Sandstone)
                .Draw(Palette.Passenger, Shape(.24f, .2f, .46f, .36f, .42f, .2f, .46f, .04f)).Draw(Palette.Passenger, Disc(-.05f, .2f, .66f, .28f)).Draw(paper, Disc(-.25f, .24f, .08f)).Draw(dark, Disc(-.25f, .24f, .035f))
                .Draw(Palette.Water, Disc(-.46f, .32f, .05f), Disc(-.5f, .42f, .07f));
            yield return new Artwork("BERN THERE,\nDONE THAT", Palette.Water, Palette.Leaves)
                .Draw(Palette.BrickGrey, Shape(-.58f, -.07f, -.28f, .36f, -.1f, .12f, .14f, .48f, .56f, -.07f)).Draw(paper, Shape(-.35f, .26f, -.28f, .36f, -.19f, .24f, -.27f, .28f), Shape(.03f, .315f, .14f, .48f, .262f, .32f, .2f, .35f, .13f, .29f));
            yield return new Artwork("RIO-LLY\nTIRED", Palette.ConsoleTeal, Palette.Leaves)
                .Draw(sun, Disc(.36f, .38f, .18f)).Draw(Palette.Umbrella, Disc(0, -.02f, 1.02f, .36f).Select(p => P(p.x, Mathf.Max(p.y, -.19f))).ToArray())
                .Draw(paper, Shape(-.035f, .13f, -.03f, .36f, -.24f, .37f, -.24f, .41f, -.03f, .42f, .03f, .42f, .24f, .41f, .24f, .37f, .03f, .36f, .035f, .13f)).Draw(paper, Disc(0, .46f, .08f));
            yield return new Artwork("I LAVA\nICELAND", Palette.Indigo, Palette.Gunmetal)
                .Draw(Palette.Gunmetal, Shape(-.5f, -.07f, -.12f, .3f, .12f, .3f, .5f, -.07f)).Draw(Palette.ToyOrange, Shape(-.12f, .3f, -.06f, .5f, 0, .38f, .07f, .52f, .12f, .3f, .05f, .12f, .02f, .24f, -.05f, .06f, -.05f, .25f));
            yield return new Artwork("LLAMA TELL\nYOU ABOUT PERU", Palette.Lavender, Palette.Mustard)
                .Draw(Palette.Leaves, Shape(-.6f, -.07f, -.3f, .22f, 0, -.07f))
                .Draw(paper, Shape(-.14f, -.07f, -.14f, .18f, .12f, .2f, .15f, .44f, .2f, .5f, .22f, .44f, .36f, .4f, .35f, .34f, .26f, .33f, .24f, .08f, .2f, -.07f, .15f, -.07f, .13f, .04f, -.06f, .04f, -.08f, -.07f))
                .Draw(Palette.SodaRed, Box(0, .15f, .15f, .1f)).Draw(dark, Disc(.25f, .4f, .025f));
            yield return new Artwork("LOST IN\nTRANSIT", Palette.Mustard, Palette.BrickGrey)
                .Draw(Palette.Crust, RoundedRect(.56f, .38f, .05f).Select(p => p + P(0, .12f)).ToArray()).Draw(Palette.Wood, Box(-.17f, .12f, .05f, .38f), Box(.17f, .12f, .05f, .38f), Box(-.085f, .35f, .03f, .08f), Box(.085f, .35f, .03f, .08f))
                .Draw(Palette.Wood, Box(0, .385f, .2f, .03f)).Draw(paper, Moved(Box(0, 0, .17f, .11f), 0, .1f, 1, 12));
            yield return new Artwork("SPHINX FOR\nTHE MEMORIES", Palette.NightSky, Palette.Sandstone)
                .Draw(sun, Disc(-.38f, .38f, .15f)).Draw(Palette.Crust, Shape(-.42f, -.07f, -.42f, .02f, .02f, .05f, .05f, .18f, .28f, .2f, .46f, .1f, .48f, -.07f)).Draw(Palette.Mustard, Shape(-.02f, .08f, .03f, .38f, .1f, .44f, .22f, .44f, .29f, .38f, .34f, .08f))
                .Draw(Palette.Crust, Disc(.16f, .3f, .16f, .2f)).Draw(dark, Disc(.13f, .33f, .025f), Disc(.19f, .33f, .025f), Box(.16f, .25f, .05f, .012f));
            // And those who would rather just say it.
            yield return new Artwork("JET LAG IS\nMY CARDIO", Palette.Indigo, Palette.Indigo).Draw(sun, Disc(0, .2f, .46f)).Draw(Palette.Indigo, Disc(.1f, .25f, .4f)).Draw(paper, Moved(plane, -.36f, .36f, .6f, -60));
            yield return new Artwork("TERMINALLY\nLATE", Palette.ConsoleTeal, Palette.ConsoleTeal).Draw(paper, Disc(0, .2f, .5f)).Draw(dark, Box(0, .29f, .03f, .19f), Moved(Box(0, .07f, .03f, .15f), 0, .2f, 1, -115)).Draw(Palette.SodaRed, Disc(0, .2f, .06f));
        }
    }
}
