using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Wayc.Game
{
    /// <summary>Closed meshes for placeholder props. Closed matters: the X-ray measures the space between faces.</summary>
    public static class Shapes
    {
        private sealed class Builder
        {
            private readonly List<Vector3> vertices = new List<Vector3>();
            private readonly List<Vector3> normals = new List<Vector3>();
            private readonly List<int> triangles = new List<int>();

            public void Triangle(Vector3 a, Vector3 b, Vector3 c, Vector3 na, Vector3 nb, Vector3 nc)
            {
                Vector3 face = Vector3.Cross(b - a, c - a);
                if (face.sqrMagnitude < 1e-14f) return;
                bool flip = Vector3.Dot(face, na + nb + nc) < 0;
                int i = vertices.Count;
                vertices.AddRange(new[] { a, b, c });
                normals.AddRange(new[] { na, nb, nc });
                triangles.AddRange(flip ? new[] { i, i + 2, i + 1 } : new[] { i, i + 1, i + 2 });
            }

            public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 na, Vector3 nb, Vector3 nc, Vector3 nd)
            {
                Triangle(a, b, c, na, nb, nc);
                Triangle(a, c, d, na, nc, nd);
            }

            public Mesh Build()
            {
                var mesh = new Mesh();
                if (vertices.Count > 65000) mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
                mesh.SetVertices(vertices);
                mesh.SetNormals(normals);
                mesh.SetTriangles(triangles, 0);
                mesh.Optimize();
                mesh.RecalculateBounds();
                return mesh;
            }
        }

        public static Mesh RoundedBox(float x, float y, float z, float radius, int steps = 3)
        {
            var half = new Vector3(x, y, z) / 2;
            radius = Mathf.Min(radius, half.x, half.y, half.z);
            var builder = new Builder();
            for (int axis = 0; axis < 3; axis++)
            {
                int u = (axis + 1) % 3, v = (axis + 2) % 3;
                float[] us = Stops(half[u], radius, steps), vs = Stops(half[v], radius, steps);
                foreach (int side in new[] { -1, 1 })
                {
                    (Vector3 point, Vector3 normal) At(float a, float b)
                    {
                        Vector3 p = default;
                        p[axis] = side * half[axis]; p[u] = a; p[v] = b;
                        Vector3 inner = default;
                        for (int i = 0; i < 3; i++) inner[i] = Mathf.Clamp(p[i], radius - half[i], half[i] - radius);
                        Vector3 n = (p - inner).normalized;
                        return (inner + n * radius, n);
                    }
                    for (int i = 0; i + 1 < us.Length; i++)
                        for (int j = 0; j + 1 < vs.Length; j++)
                        {
                            var a = At(us[i], vs[j]); var b = At(us[i + 1], vs[j]);
                            var c = At(us[i + 1], vs[j + 1]); var d = At(us[i], vs[j + 1]);
                            builder.Quad(a.point, b.point, c.point, d.point, a.normal, b.normal, c.normal, d.normal);
                        }
                }
            }
            return builder.Build();
        }

        private static float[] Stops(float half, float radius, int steps)
        {
            var stops = new List<float>();
            for (int i = 0; i <= steps; i++) stops.Add(-half + radius * (1 - Mathf.Tan(Mathf.PI / 4 * (1 - (float)i / steps))));
            return stops.Concat(stops.AsEnumerable().Reverse().Select(s => -s)).ToArray();
        }

        /// <summary>Spins a profile of (radius, height) points around Y. Start and end on the axis to close it.</summary>
        public static Mesh Lathe(int segments, bool smooth, params Vector2[] profile)
        {
            var builder = new Builder();
            Vector2 FaceNormal(int i)
            {
                Vector2 d = (profile[i + 1] - profile[i]).normalized;
                return new Vector2(d.y, -d.x);
            }
            Vector2 PointNormal(int face, int point)
            {
                if (!smooth) return FaceNormal(face);
                Vector2 sum = Vector2.zero;
                if (point > 0) sum += FaceNormal(point - 1);
                if (point < profile.Length - 1) sum += FaceNormal(point);
                return sum.normalized;
            }
            for (int i = 0; i + 1 < profile.Length; i++)
            {
                Vector2 n0 = PointNormal(i, i), n1 = PointNormal(i, i + 1);
                for (int s = 0; s < segments; s++)
                {
                    float a = 2 * Mathf.PI * s / segments, b = 2 * Mathf.PI * (s + 1) / segments;
                    builder.Quad(Spin(profile[i], a), Spin(profile[i], b), Spin(profile[i + 1], b), Spin(profile[i + 1], a),
                        Spin(n0, a), Spin(n0, b), Spin(n1, b), Spin(n1, a));
                }
            }
            return builder.Build();
        }

        /// <summary>
        /// A tube along a mostly level path, closed at both ends. The shape says how far out the surface is at each
        /// angle around the path, as a part of the radius there; without one the tube is round. A tube can be made in
        /// pieces of different colours: each is the part between two points of the same path, and no seam shows.
        /// </summary>
        public static Mesh Tube(Vector3[] path, float[] radii, int segments, Func<float, float> shape = null, int from = 0, int to = int.MaxValue) =>
            Tube(path, (i, a) => radii[i] * (shape?.Invoke(a) ?? 1), segments, from, to);

        /// <param name="radius">At each point of the path, and for each direction around it.</param>
        public static Mesh Tube(Vector3[] path, Func<int, float, float> radius, int segments, int from = 0, int to = int.MaxValue)
        {
            var builder = new Builder();
            int last = path.Length - 1;
            to = Mathf.Min(to, last);
            var points = new Vector3[path.Length, segments];
            var along = new Vector3[path.Length];
            for (int i = 0; i <= last; i++)
            {
                along[i] = (path[Mathf.Min(i + 1, last)] - path[Mathf.Max(i - 1, 0)]).normalized;
                Vector3 side = Vector3.Cross(Vector3.up, along[i]).normalized, up = Vector3.Cross(along[i], side);
                for (int s = 0; s < segments; s++)
                {
                    float a = 2 * Mathf.PI * s / segments;
                    points[i, s] = path[i] + (side * Mathf.Cos(a) + up * Mathf.Sin(a)) * radius(i, a);
                }
            }
            Vector3 Normal(int i, int s)
            {
                Vector3 around = points[i, (s + 1) % segments] - points[i, (s + segments - 1) % segments];
                Vector3 forwards = points[Mathf.Min(i + 1, last), s] - points[Mathf.Max(i - 1, 0), s];
                Vector3 n = Vector3.Cross(around, forwards).normalized;
                return Vector3.Dot(n, points[i, s] - path[i]) < 0 ? -n : n;
            }
            for (int s = 0; s < segments; s++)
            {
                int t = (s + 1) % segments;
                for (int i = from; i < to; i++)
                    builder.Quad(points[i, s], points[i, t], points[i + 1, t], points[i + 1, s], Normal(i, s), Normal(i, t), Normal(i + 1, t), Normal(i + 1, s));
                builder.Triangle(path[from], points[from, s], points[from, t], -along[from], -along[from], -along[from]);
                builder.Triangle(path[to], points[to, s], points[to, t], along[to], along[to], along[to]);
            }
            return builder.Build();
        }

        /// <summary>
        /// A flat piece of cloth with soft edges, lying on y = 0. Each row is how far down (Z) and from where to where (X),
        /// from the top to the bottom. The grid is finer where it will be folded.
        /// </summary>
        public static Mesh Cloth(Vector3[] rows, float thick, Func<float, float, float> wrinkle = null, float[] foldsX = null, float[] foldsZ = null, float grid = .14f)
        {
            List<float> Lines(float from, float to, float[] folds)
            {
                var at = new List<float>();
                int count = Mathf.Max(1, Mathf.CeilToInt((to - from) / grid));
                for (int i = 0; i <= count; i++) at.Add(Mathf.Lerp(from, to, (float)i / count));
                foreach (float fold in folds ?? new float[0]) for (int i = -2; i <= 18; i++) if (Mathf.Abs(fold) + i * .035f is var x) at.Add(Mathf.Sign(fold) * x);
                return at.Where(x => x >= from && x <= to).OrderBy(x => x).Aggregate(new List<float>(), (list, x) => { if (list.Count == 0 || x - list[list.Count - 1] > .008f) list.Add(x); return list; });
            }
            float top = rows.Max(r => r.x), bottom = rows.Min(r => r.x);
            List<float> across = Lines(rows.Min(r => r.y), rows.Max(r => r.z), foldsX);
            List<float> down = Lines(bottom, top, foldsZ).Concat(rows.Select(r => r.x)).Distinct().OrderByDescending(z => z).ToList();
            int wide = across.Count;
            var vertices = new List<Vector3>();
            var triangles = new List<int>();
            foreach (int side in new[] { 1, -1 })
                foreach (float z in down)
                {
                    int k = 0;
                    while (k < rows.Length - 2 && rows[k + 1].x > z) k++;
                    float t = Mathf.InverseLerp(rows[k].x, rows[k + 1].x, z), from = Mathf.Lerp(rows[k].y, rows[k + 1].y, t), to = Mathf.Lerp(rows[k].z, rows[k + 1].z, t);
                    foreach (float column in across)
                    {
                        float x = Mathf.Clamp(column, from, to), edge = Mathf.Min(Mathf.Min(x - from, to - x), Mathf.Min(top - z, z - bottom));
                        float round = 1 - Mathf.Clamp01(edge / (thick * 1.1f)), height = thick / 2 * Mathf.Sqrt(1 - round * round);
                        vertices.Add(new Vector3(x, side * height + (wrinkle?.Invoke(x, z) ?? 0), z));
                    }
                }
            for (int side = 0; side < 2; side++)
                for (int i = 0; i + 1 < down.Count; i++)
                    for (int j = 0; j + 1 < wide; j++)
                    {
                        int a = side * down.Count * wide + i * wide + j, b = a + 1, c = a + wide, d = c + 1;
                        triangles.AddRange(side == 0 ? new[] { a, b, c, b, d, c } : new[] { a, c, b, b, c, d });
                    }
            var mesh = new Mesh();
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        /// <summary>A bar along X from 0, in enough pieces to be bent.</summary>
        public static Mesh Strip(float length, float thick, float width, int steps)
        {
            var vertices = new List<Vector3>();
            var triangles = new List<int>();
            Vector2 half = new Vector2(thick, width) / 2;
            var corners = new[] { new Vector2(half.x, -half.y), new Vector2(half.x, half.y), new Vector2(-half.x, half.y), new Vector2(-half.x, -half.y) };
            void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
            {
                int i = vertices.Count;
                vertices.AddRange(new[] { a, b, c, d });
                triangles.AddRange(new[] { i, i + 1, i + 2, i, i + 2, i + 3 });
            }
            Vector3 At(int step, Vector2 corner) => new Vector3(length * step / steps, corner.x, corner.y);
            for (int side = 0; side < 4; side++)
            {
                int start = vertices.Count;
                for (int i = 0; i <= steps; i++) { vertices.Add(At(i, corners[side])); vertices.Add(At(i, corners[(side + 1) % 4])); }
                for (int i = 0; i < steps; i++) { int a = start + i * 2; triangles.AddRange(new[] { a, a + 1, a + 3, a, a + 3, a + 2 }); }
            }
            Quad(At(0, corners[0]), At(0, corners[3]), At(0, corners[2]), At(0, corners[1]));
            Quad(At(steps, corners[0]), At(steps, corners[1]), At(steps, corners[2]), At(steps, corners[3]));
            var mesh = new Mesh();
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        /// <summary>A surface described by a function of two numbers from 0 to 1, with a front and a back.</summary>
        public static Mesh Shell(int across, int around, float thick, Func<float, float, float, Vector3> place)
        {
            var vertices = new List<Vector3>();
            var triangles = new List<int>();
            foreach (int side in new[] { 1, -1 })
                for (int i = 0; i <= around; i++)
                    for (int j = 0; j <= across; j++)
                        vertices.Add(place((float)j / across, (float)i / around, side * thick / 2));
            int half = vertices.Count / 2, wide = across + 1;
            for (int i = 0; i < around; i++)
                for (int j = 0; j < across; j++)
                {
                    int a = i * wide + j, b = a + 1, c = a + wide, d = c + 1;
                    triangles.AddRange(new[] { a, b, c, b, d, c, half + a, half + c, half + b, half + b, half + c, half + d });
                }
            for (int i = 0; i < around; i++)
            {
                int a = i * wide + across, c = a + wide;
                triangles.AddRange(new[] { a, half + a, c, half + a, half + c, c });
            }
            var mesh = new Mesh();
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        /// <summary>Several shapes of the same colour as one.</summary>
        public static Mesh Merge(IEnumerable<(Mesh mesh, Matrix4x4 place)> all)
        {
            var parts = all.ToList();
            var mesh = new Mesh { indexFormat = parts.Sum(p => p.mesh.vertexCount) > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 };
            mesh.CombineMeshes(parts.Select(p => new CombineInstance { mesh = p.mesh, transform = p.place }).ToArray());
            return mesh;
        }

        /// <summary>Joins what belongs together and divides what is long, so that the mesh can follow something uneven.</summary>
        public static Mesh Refine(this Mesh mesh, float longest)
        {
            Vector3[] vertices = mesh.vertices, normals = mesh.normals;
            Color32[] colours = mesh.colors32;
            var uv = new List<Vector4>();
            var uv2 = new List<Vector4>();
            mesh.GetUVs(0, uv);
            mesh.GetUVs(1, uv2);
            bool lit = normals.Length > 0, print = uv.Count > 0, second = uv2.Count > 0, tinted = colours.Length > 0;
            var points = new List<(Vector3 at, Vector3 normal, Vector4 uv, Vector4 uv2, Color32 colour)>();
            var known = new Dictionary<(Vector3Int, Vector3Int, Vector4), int>();
            int[] joined = new int[vertices.Length];
            for (int i = 0; i < vertices.Length; i++)
            {
                Vector3 n = lit ? normals[i] : Vector3.up;
                Vector4 picture = print ? uv[i] : default;
                var key = (Vector3Int.RoundToInt(vertices[i] * 20000), Vector3Int.RoundToInt(n * 20), picture);
                if (!known.TryGetValue(key, out joined[i]))
                {
                    joined[i] = known[key] = points.Count;
                    points.Add((vertices[i], n, picture, second ? uv2[i] : default, tinted ? colours[i] : default));
                }
            }
            int[] triangles = mesh.triangles.Select(i => joined[i]).ToArray();
            for (int round = 0; round < 8; round++)
            {
                var halves = new Dictionary<(int, int), int>();
                var next = new List<int>();
                int Half(int a, int b)
                {
                    if ((points[a].at - points[b].at).sqrMagnitude <= longest * longest) return -1;
                    var key = a < b ? (a, b) : (b, a);
                    if (halves.TryGetValue(key, out int half)) return half;
                    var (p, q) = (points[a], points[b]);
                    points.Add(((p.at + q.at) / 2, (p.normal + q.normal).normalized, (p.uv + q.uv) / 2, (p.uv2 + q.uv2) / 2, Color32.Lerp(p.colour, q.colour, .5f)));
                    return halves[key] = points.Count - 1;
                }
                for (int i = 0; i < triangles.Length; i += 3)
                {
                    int a = triangles[i], b = triangles[i + 1], c = triangles[i + 2];
                    if (Vector3.Cross(points[b].at - points[a].at, points[c].at - points[a].at).sqrMagnitude < 1e-16f) continue;
                    int ab = Half(a, b), bc = Half(b, c), ca = Half(c, a);
                    int cuts = (ab >= 0 ? 1 : 0) + (bc >= 0 ? 1 : 0) + (ca >= 0 ? 1 : 0);
                    if (cuts == 0) { next.AddRange(new[] { a, b, c }); continue; }
                    if (cuts == 3) { next.AddRange(new[] { a, ab, ca, ab, b, bc, ca, bc, c, ab, bc, ca }); continue; }
                    // Turned so that the first side is cut, and with two cuts the second side as well.
                    while (ab < 0 || cuts == 2 && bc < 0) { (a, b, c) = (b, c, a); (ab, bc, ca) = (bc, ca, ab); }
                    next.AddRange(cuts == 1 ? new[] { a, ab, c, ab, b, c } : new[] { ab, b, bc, a, ab, bc, a, bc, c });
                }
                triangles = next.ToArray();
                if (halves.Count == 0) break;
            }
            mesh.Clear();
            if (points.Count > 65000) mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.SetVertices(points.Select(p => p.at).ToList());
            if (lit) mesh.SetNormals(points.Select(p => p.normal).ToList());
            if (print) mesh.SetUVs(0, points.Select(p => p.uv).ToList());
            if (second) mesh.SetUVs(1, points.Select(p => p.uv2).ToList());
            if (tinted) mesh.SetColors(points.Select(p => p.colour).ToList());
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        /// <summary>A heart, with its point towards -Z.</summary>
        public static Vector2[] Heart(float width) => Enumerable.Range(0, 36).Select(i => i * Mathf.PI / 18).Select(a => new Vector2(16 * Mathf.Pow(Mathf.Sin(a), 3),
            13 * Mathf.Cos(a) - 5 * Mathf.Cos(2 * a) - 2 * Mathf.Cos(3 * a) - Mathf.Cos(4 * a)) * (width / 32)).ToArray();

        /// <summary>An outline that somebody has taken a bite out of.</summary>
        public static Vector2[] Bitten(Vector2[] outline, Vector2 at, float radius)
        {
            // Close enough together for the marks of teeth.
            var fine = new List<Vector2>();
            for (int i = 0; i < outline.Length; i++)
            {
                Vector2 a = outline[i], b = outline[(i + 1) % outline.Length];
                int steps = Mathf.Max(1, Mathf.CeilToInt((b - a).magnitude / .035f));
                for (int k = 0; k < steps; k++) fine.Add(Vector2.Lerp(a, b, (float)k / steps));
            }
            Vector2 centre = fine.Aggregate(Vector2.zero, (sum, p) => sum + p) / fine.Count, inwards = (centre - at).normalized, along = new Vector2(-inwards.y, inwards.x);
            return fine.Select(p =>
            {
                Vector2 off = p - at;
                if (off.magnitude >= radius) return p;
                float side = Mathf.Clamp(Vector2.Dot(off, along) / radius, -1, 1), teeth = 1 - .09f * Mathf.Abs(Mathf.Sin(side * 7));
                return at + (along * side + inwards * Mathf.Sqrt(1 - side * side) * teeth) * radius;
            }).ToArray();
        }

        private static Vector3 Spin(Vector2 p, float angle) => new Vector3(p.x * Mathf.Cos(angle), p.y, p.x * Mathf.Sin(angle));

        public static Mesh Cylinder(float radius, float height, int segments = 28)
        {
            float bevel = Mathf.Min(radius, height) * 0.12f, h = height / 2;
            return Lathe(segments, false, new Vector2(0, -h), new Vector2(radius - bevel, -h), new Vector2(radius, -h + bevel),
                new Vector2(radius, h - bevel), new Vector2(radius - bevel, h), new Vector2(0, h));
        }

        /// <summary>A capsule, or a ball when height is twice the radius.</summary>
        public static Mesh Capsule(float radius, float height, int segments = 20)
        {
            var profile = new List<Vector2>();
            const int arc = 7;
            for (int i = 0; i <= arc; i++)
            {
                float a = Mathf.PI / 2 * i / arc;
                profile.Add(new Vector2(i == 0 ? 0 : radius * Mathf.Sin(a), -height / 2 + radius - radius * Mathf.Cos(a)));
            }
            for (int i = arc; i >= 0; i--)
            {
                float a = Mathf.PI / 2 * i / arc;
                profile.Add(new Vector2(i == 0 ? 0 : radius * Mathf.Sin(a), height / 2 - radius + radius * Mathf.Cos(a)));
            }
            return Lathe(segments, true, profile.ToArray());
        }

        /// <summary>A flat outline in X and Z given a height. The outline may be concave but must not cross itself.</summary>
        public static Mesh Extrude(float height, params Vector2[] outline)
        {
            var builder = new Builder();
            Vector2[] points = Counterclockwise(outline);
            Vector3 up = Vector3.up * height / 2;
            foreach ((int a, int b, int c) in Triangulate(points))
            {
                Vector3 pa = Flat(points[a]), pb = Flat(points[b]), pc = Flat(points[c]);
                builder.Triangle(pa + up, pb + up, pc + up, Vector3.up, Vector3.up, Vector3.up);
                builder.Triangle(pa - up, pb - up, pc - up, Vector3.down, Vector3.down, Vector3.down);
            }
            Sides(builder, points, up, 1);
            return builder.Build();
        }

        /// <summary>A wall between two outlines with the same number of points.</summary>
        public static Mesh Ring(float height, Vector2[] outer, Vector2[] inner)
        {
            var builder = new Builder();
            Vector3 up = Vector3.up * height / 2;
            for (int i = 0; i < outer.Length; i++)
            {
                int j = (i + 1) % outer.Length;
                Vector3 a = Flat(outer[i]), b = Flat(outer[j]), c = Flat(inner[j]), d = Flat(inner[i]);
                builder.Quad(a + up, b + up, c + up, d + up, Vector3.up, Vector3.up, Vector3.up, Vector3.up);
                builder.Quad(a - up, b - up, c - up, d - up, Vector3.down, Vector3.down, Vector3.down, Vector3.down);
            }
            Sides(builder, Counterclockwise(outer), up, 1);
            Sides(builder, Counterclockwise(inner), up, -1);
            return builder.Build();
        }

        public static Vector2[] RoundedRect(float width, float depth, float radius, int steps = 8)
        {
            var points = new List<Vector2>();
            for (int corner = 0; corner < 4; corner++)
            {
                var centre = new Vector2((corner == 0 || corner == 3 ? 1 : -1) * (width / 2 - radius), (corner < 2 ? 1 : -1) * (depth / 2 - radius));
                for (int i = 0; i <= steps; i++)
                {
                    float a = Mathf.PI / 2 * (corner + (float)i / steps);
                    points.Add(centre + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * radius);
                }
            }
            return points.ToArray();
        }

        public static Vector2[] Ellipse(float width, float depth, int segments = 28) => Enumerable.Range(0, segments)
            .Select(i => 2 * Mathf.PI * i / segments).Select(a => new Vector2(Mathf.Cos(a) * width / 2, Mathf.Sin(a) * depth / 2)).ToArray();

        /// <summary>Half a ring standing on its ends, like a slipper strap or a handle seen from the front.</summary>
        public static Vector2[] Arch(float width, float height, float thickness, int segments = 16)
        {
            IEnumerable<Vector2> Arc(float w, float h) => Enumerable.Range(0, segments + 1).Select(i => Mathf.PI * i / segments)
                .Select(a => new Vector2(Mathf.Cos(a) * w / 2, Mathf.Sin(a) * h));
            return Arc(width, height).Concat(Arc(width - 2 * thickness, height - thickness).Reverse()).ToArray();
        }

        private static void Sides(Builder builder, Vector2[] points, Vector3 up, float direction)
        {
            int count = points.Length;
            Vector2 EdgeNormal(int i)
            {
                Vector2 d = (points[(i + 1) % count] - points[(i + count) % count]).normalized;
                return new Vector2(d.y, -d.x) * direction;
            }
            for (int i = 0; i < count; i++)
            {
                int j = (i + 1) % count;
                Vector2 own = EdgeNormal(i);
                // Curves get smooth sides, real corners stay sharp.
                Vector3 Blend(int neighbour) => Flat(Vector2.Dot(own, EdgeNormal(neighbour)) > 0.8f ? (own + EdgeNormal(neighbour)).normalized : own);
                Vector3 na = Blend((i + count - 1) % count), nb = Blend(j);
                Vector3 a = Flat(points[i]), b = Flat(points[j]);
                builder.Quad(a - up, b - up, b + up, a + up, na, nb, nb, na);
            }
        }

        private static Vector3 Flat(Vector2 p) => new Vector3(p.x, 0, p.y);

        private static Vector2[] Counterclockwise(Vector2[] points)
        {
            float area = 0;
            for (int i = 0; i < points.Length; i++) area += Cross(points[i], points[(i + 1) % points.Length]);
            return area > 0 ? points : points.Reverse().ToArray();
        }

        private static float Cross(Vector2 a, Vector2 b) => a.x * b.y - a.y * b.x;

        private static IEnumerable<(int, int, int)> Triangulate(Vector2[] points)
        {
            var left = Enumerable.Range(0, points.Length).ToList();
            var result = new List<(int, int, int)>();
            while (left.Count > 3)
            {
                int ear = -1;
                for (int i = 0; i < left.Count && ear < 0; i++)
                {
                    int a = left[(i + left.Count - 1) % left.Count], b = left[i], c = left[(i + 1) % left.Count];
                    if (Cross(points[b] - points[a], points[c] - points[b]) <= 1e-9f) continue;
                    if (left.All(p => p == a || p == b || p == c || !Inside(points[p], points[a], points[b], points[c]))) ear = i;
                }
                // Points in a straight line leave no ear with an area. Dropping one changes nothing.
                if (ear < 0) ear = Enumerable.Range(0, left.Count).OrderBy(i => Mathf.Abs(Cross(
                    points[left[i]] - points[left[(i + left.Count - 1) % left.Count]], points[left[(i + 1) % left.Count]] - points[left[i]]))).First();
                result.Add((left[(ear + left.Count - 1) % left.Count], left[ear], left[(ear + 1) % left.Count]));
                left.RemoveAt(ear);
            }
            result.Add((left[0], left[1], left[2]));
            return result;
        }

        private static bool Inside(Vector2 p, Vector2 a, Vector2 b, Vector2 c) =>
            Cross(b - a, p - a) >= 0 && Cross(c - b, p - b) >= 0 && Cross(a - c, p - c) >= 0;
    }
}
