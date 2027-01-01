using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Wayc.Game;
using static Wayc.Game.Shapes;

namespace Wayc.EditorTools
{
    public static partial class ContentBuilder
    {
        private static Vector2 P(float x, float y) => new Vector2(x, y);

        /// <summary>The land as dots, 2.5 degrees apart. Made from the 110m land of Natural Earth, which is in the public domain.</summary>
        private static WorldMap Map(PropBuilder b, Transform page, Vector2 size, Vector3 at)
        {
            Transform root = b.Pivot("Map", Vector3.zero);
            root.SetParent(page, false);
            root.localPosition = at;
            string[] rows = File.ReadAllLines(Root + "/Editor/WorldMap.txt");
            float cell = size.x / rows[0].Length, r = cell * .43f;
            var points = new List<Vector3>();
            var faces = new List<int>();
            for (int y = 0; y < rows.Length; y++)
                for (int x = 0; x < rows[y].Length; x++)
                {
                    if (rows[y][x] != '#') continue;
                    Vector3 middle = V((x + .5f) * cell - size.x / 2, size.y / 2 - (y + .5f) * cell, 0);
                    int n = points.Count;
                    // Eight corners are round enough for something this small.
                    for (int i = 0; i < 8; i++) points.Add(middle + Quaternion.Euler(0, 0, i * -45 + 22.5f) * Vector3.up * r);
                    for (int i = 1; i < 7; i++) faces.AddRange(new[] { n, n + i, n + i + 1 });
                }
            var land = new Mesh { indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            land.SetVertices(points);
            land.SetTriangles(faces, 0);
            land.RecalculateNormals();
            land.RecalculateBounds();
            b.Add(land, Vector3.zero, Palette.Umbrella, smoothness: .05f, glow: .9f, parent: root);

            MeshFilter Lines(string name, float z)
            {
                var lines = new GameObject(name);
                lines.transform.SetParent(root, false);
                lines.transform.localPosition = V(0, 0, z);
                lines.AddComponent<MeshRenderer>().sharedMaterial = PropBuilder.MaterialFor(Color.white, .1f, 0, 1);
                return lines.AddComponent<MeshFilter>();
            }
            // Kept as a hidden part, so that its mesh is saved with the prefab.
            GameObject pin = b.Hidden(Cylinder(.038f, .02f, 16), Vector3.zero, V(90, 0, 0), root);
            Mesh flat = Object.Instantiate(pin.GetComponent<MeshFilter>().sharedMesh);
            Object.DestroyImmediate(pin);
            Vector3[] corners = flat.vertices, normals = flat.normals;
            for (int i = 0; i < corners.Length; i++) { corners[i] = Quaternion.Euler(-90, 0, 0) * corners[i]; normals[i] = Quaternion.Euler(-90, 0, 0) * normals[i]; }
            flat.vertices = corners;
            flat.normals = normals;
            pin = b.Hidden(flat, Vector3.zero, parent: root);

            // The cheapest flight, seen from above, with its nose to the right.
            Transform plane = b.Pivot("Aircraft", Vector3.zero);
            plane.SetParent(root, false);
            void Part(Mesh mesh, Vector3 place) => b.Add(mesh, place, Palette.Paper, V(-90, 0, 0), .2f, glow: .9f, parent: plane);
            Part(Extrude(.03f, P(-.13f, -.018f), P(-.13f, .018f), P(.09f, .022f), P(.14f, 0), P(.09f, -.022f)), Vector3.zero);
            Part(Extrude(.02f, P(.03f, .015f), P(-.06f, .15f), P(-.1f, .15f), P(-.03f, .015f)), Vector3.zero);
            Part(Extrude(.02f, P(.03f, -.015f), P(-.03f, -.015f), P(-.1f, -.15f), P(-.06f, -.15f)), Vector3.zero);
            Part(Extrude(.02f, P(-.1f, 0), P(-.13f, .06f), P(-.15f, .06f), P(-.15f, -.06f), P(-.13f, -.06f)), Vector3.zero);

            root.gameObject.AddComponent<BoxCollider>().size = V(size.x, size.y, .5f);
            var map = root.gameObject.AddComponent<WorldMap>();
            Set(map, ("size", size), ("pin", flat), ("paint", PropBuilder.MaterialFor(Color.white, .1f, 0, 1)), ("travelled", Lines("Travelled", -.012f)), ("latest", Lines("Latest", -.02f)), ("plane", plane));
            return map;
        }
    }
}
