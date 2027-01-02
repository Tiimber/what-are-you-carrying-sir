using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using Wayc.Game;

namespace Wayc.EditorTools
{
    /// <summary>Puts a prop together from shapes and saves it as a prefab with its meshes and materials.</summary>
    public sealed class PropBuilder
    {
        public const string ArtFolder = "Assets/_Game/Art";
        public const string FontPath = "Assets/_Game/Fonts/Roboto Black SDF.asset";
        private readonly List<Mesh> meshes = new List<Mesh>();

        public GameObject Root { get; }

        public PropBuilder(string name) => Root = new GameObject(name);

        /// <summary>Something you can see. Add <see cref="XRay"/> to the result to make the machine see it too.</summary>
        public GameObject Add(Mesh mesh, Vector3 position, Color colour, Vector3 euler = default, float smoothness = 0.35f,
            float metallic = 0, float glow = 0, Transform parent = null)
        {
            GameObject part = Hidden(mesh, position, euler, parent);
            part.AddComponent<MeshRenderer>().sharedMaterial = MaterialFor(colour, smoothness, metallic, glow);
            return part;
        }

        /// <summary>Something only the machine can see, such as the inside of a laptop.</summary>
        public GameObject Hidden(Mesh mesh, Vector3 position, Vector3 euler = default, Transform parent = null)
        {
            // Shapes that are shared already belong to a file of their own.
            if (!AssetDatabase.Contains(mesh)) Keep(mesh);
            var part = new GameObject("Part");
            part.transform.SetParent(parent != null ? parent : Root.transform, false);
            part.transform.SetLocalPositionAndRotation(position, Quaternion.Euler(euler));
            part.AddComponent<MeshFilter>().sharedMesh = mesh;
            return part;
        }

        /// <summary>Text that can be read from the front, shrunk to fit its area.</summary>
        public TMP_Text Text(string text, Vector3 position, Vector2 area, float size, Color colour, Vector3 euler = default, Transform parent = null)
        {
            var part = new GameObject("Text").AddComponent<TextMeshPro>();
            part.transform.SetParent(parent != null ? parent : Root.transform, false);
            part.transform.SetLocalPositionAndRotation(position, Quaternion.Euler(euler));
            part.rectTransform.sizeDelta = area;
            part.font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
            part.text = text;
            part.color = colour;
            part.enableAutoSizing = true;
            part.fontSizeMin = .5f;
            part.fontSizeMax = size;
            part.alignment = TextAlignmentOptions.Center;
            return part;
        }

        /// <summary>
        /// Text that is printed on something. It takes the shape of whatever is below it, so the area may be on a can or a
        /// bag. For text that is changed in the game, use <see cref="Text"/>.
        /// </summary>
        public GameObject Print(string text, Vector3 position, Vector2 area, float size, Color colour, Vector3 euler = default, Transform parent = null)
        {
            GameObject part = Bake(Text(text, position, area, size, colour, euler, parent));
            return Onto(part, part.transform.forward, .004f);
        }

        /// <summary>Something flat that is glued on: a label, a stripe or a badge. Made lying down, like <see cref="Shapes.Extrude"/>.</summary>
        public GameObject Glue(Mesh mesh, Vector3 position, Color colour, Vector3 euler = default, float smoothness = .35f, float metallic = 0, float glow = 0, Transform parent = null)
        {
            GameObject part = Add(mesh, position, colour, euler, smoothness, metallic, glow, parent);
            return Onto(part, -part.transform.up, mesh.bounds.extents.y + .001f);
        }

        /// <summary>Moves every point of a part to what is in front of it, among everything with the same parent.</summary>
        /// <param name="lift">How far from the surface its origin ends up.</param>
        private static GameObject Onto(GameObject part, Vector3 into, float lift)
        {
            into = into.normalized;
            Transform own = part.transform;
            Mesh mesh = part.GetComponent<MeshFilter>().sharedMesh;
            Vector3 side = Vector3.Cross(into, Mathf.Abs(into.y) > .7f ? Vector3.forward : Vector3.up).normalized, up = Vector3.Cross(side, into);
            Vector2 Seen(Vector3 p) => new Vector2(Vector3.Dot(p, side), Vector3.Dot(p, up));
            Vector2[] shadow = mesh.vertices.Select(p => Seen(own.TransformPoint(p))).ToArray();
            Vector2 low = shadow.Aggregate(Vector2.Min), high = shadow.Aggregate(Vector2.Max);
            var below = new List<(Vector2 a, Vector2 b, Vector2 c, Vector3 deep)>();
            foreach (MeshRenderer other in own.parent.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (other.gameObject == part || !other.TryGetComponent(out MeshFilter filter) || filter.sharedMesh == null || other.name == "Print") continue;
                Vector3[] points = filter.sharedMesh.vertices.Select(other.transform.TransformPoint).ToArray();
                int[] corners = filter.sharedMesh.triangles;
                for (int i = 0; i < corners.Length; i += 3)
                {
                    Vector3 p = points[corners[i]], q = points[corners[i + 1]], r = points[corners[i + 2]];
                    if (Vector3.Dot(Vector3.Cross(q - p, r - p), into) >= -1e-10f) continue;
                    Vector2 a = Seen(p), b = Seen(q), c = Seen(r);
                    if (Mathf.Min(a.x, b.x, c.x) > high.x || Mathf.Max(a.x, b.x, c.x) < low.x || Mathf.Min(a.y, b.y, c.y) > high.y || Mathf.Max(a.y, b.y, c.y) < low.y) continue;
                    below.Add((a, b, c, new Vector3(Vector3.Dot(p, into), Vector3.Dot(q, into), Vector3.Dot(r, into))));
                }
            }
            float origin = Vector3.Dot(own.position, into);
            float Surface(Vector3 point)
            {
                Vector2 at = Seen(point);
                float first = float.MaxValue;
                foreach ((Vector2 a, Vector2 b, Vector2 c, Vector3 deep) in below)
                {
                    float whole = (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);
                    if (Mathf.Abs(whole) < 1e-10f) continue;
                    float v = ((at.x - a.x) * (c.y - a.y) - (at.y - a.y) * (c.x - a.x)) / whole, w = ((b.x - a.x) * (at.y - a.y) - (b.y - a.y) * (at.x - a.x)) / whole;
                    if (v < -1e-4f || w < -1e-4f || v + w > 1.0001f) continue;
                    first = Mathf.Min(first, deep.x + (deep.y - deep.x) * v + (deep.z - deep.x) * w);
                }
                return first < float.MaxValue ? first : origin;
            }
            Mesh fine = Object.Instantiate(mesh).Refine(.05f);
            Vector3[] moved = fine.vertices.Select(own.TransformPoint).ToArray();
            float[] shift = moved.Select(p => Surface(p) - lift - origin).ToArray();
            if (shift.Max() - shift.Min() < 2e-4f) own.position += into * shift.Average();
            else
            {
                fine.vertices = moved.Select((p, i) => own.InverseTransformPoint(p + into * shift[i])).ToArray();
                if (fine.colors32.Length == 0) fine.RecalculateNormals();
                fine.RecalculateBounds();
                string name = mesh.name;
                EditorUtility.CopySerialized(fine, mesh);
                mesh.name = name;
                // Otherwise it is drawn in its old shape until the editor is restarted.
                mesh.UploadMeshData(false);
            }
            Object.DestroyImmediate(fine);
            return part;
        }

        /// <summary>Saves a mesh along with the prop, for something that needs it later.</summary>
        public Mesh Keep(Mesh mesh)
        {
            mesh.name = $"{Root.name} {meshes.Count}";
            meshes.Add(mesh);
            return mesh;
        }

        /// <summary>Turns a text into a mesh, so that it can be bent together with what it is printed on.</summary>
        public GameObject Bake(TMP_Text text)
        {
            text.ForceMeshUpdate();
            var part = new GameObject("Print");
            part.transform.SetParent(text.transform.parent, false);
            part.transform.SetLocalPositionAndRotation(text.transform.localPosition, text.transform.localRotation);
            part.AddComponent<MeshFilter>().sharedMesh = Keep(Object.Instantiate(text.mesh));
            var renderer = part.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = text.fontSharedMaterial;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            Object.DestroyImmediate(text.gameObject);
            return part;
        }

        public Transform Pivot(string name, Vector3 position, Transform parent = null)
        {
            var pivot = new GameObject(name).transform;
            pivot.SetParent(parent != null ? parent : Root.transform, false);
            pivot.localPosition = position;
            return pivot;
        }

        public GameObject Save(string folder)
        {
            string meshPath = $"{ArtFolder}/Meshes/{Root.name}.asset";
            EnsureFolder($"{ArtFolder}/Meshes");
            EnsureFolder(folder);
            AssetDatabase.DeleteAsset(meshPath);
            AssetDatabase.CreateAsset(meshes[0], meshPath);
            foreach (Mesh mesh in meshes.Skip(1)) AssetDatabase.AddObjectToAsset(mesh, meshPath);
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(Root, $"{folder}/{Root.name}.prefab");
            Object.DestroyImmediate(Root);
            return prefab;
        }

        public static Material MaterialFor(Color colour, float smoothness, float metallic, float glow)
        {
            bool clear = colour.a < 1;
            string name = clear ? $"{ColorUtility.ToHtmlStringRGBA(colour)} s{smoothness * 100:0}" : $"{ColorUtility.ToHtmlStringRGB(colour)} s{smoothness * 100:0} m{metallic * 100:0} g{glow * 100:0}";
            string path = $"{ArtFolder}/Materials/{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;
            EnsureFolder($"{ArtFolder}/Materials");
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.SetColor("_BaseColor", colour);
            material.SetFloat("_Smoothness", smoothness);
            material.SetFloat("_Metallic", metallic);
            if (clear)
            {
                material.SetOverrideTag("RenderType", "Transparent");
                material.SetFloat("_Surface", 1);
                material.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
                material.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                material.SetFloat("_ZWrite", 0);
                material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                material.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
            }
            if (glow > 0)
            {
                material.EnableKeyword("_EMISSION");
                material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeIndirectEmission;
                material.SetColor("_EmissionColor", colour.linear * glow);
            }
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        public static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = path.Substring(0, path.LastIndexOf('/'));
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, path.Substring(parent.Length + 1));
        }
    }

    public static class XRayExtensions
    {
        public static GameObject XRay(this GameObject part, XRayMaterial material, float density = 1)
        {
            part.AddComponent<XRayPart>().Set(material, density);
            return part;
        }
    }
}
