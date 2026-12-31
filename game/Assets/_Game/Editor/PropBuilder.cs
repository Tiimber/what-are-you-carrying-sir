using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Wayc.Game;

namespace Wayc.EditorTools
{
    /// <summary>Puts a prop together from shapes and saves it as a prefab with its meshes and materials.</summary>
    public sealed class PropBuilder
    {
        public const string ArtFolder = "Assets/_Game/Art";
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
            mesh.name = $"{Root.name} {meshes.Count}";
            meshes.Add(mesh);
            var part = new GameObject($"Part {meshes.Count}");
            part.transform.SetParent(parent != null ? parent : Root.transform, false);
            part.transform.SetLocalPositionAndRotation(position, Quaternion.Euler(euler));
            part.AddComponent<MeshFilter>().sharedMesh = mesh;
            return part;
        }

        public Transform Pivot(string name, Vector3 position)
        {
            var pivot = new GameObject(name).transform;
            pivot.SetParent(Root.transform, false);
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

        private static Material MaterialFor(Color colour, float smoothness, float metallic, float glow)
        {
            string name = $"{ColorUtility.ToHtmlStringRGB(colour)} s{smoothness * 100:0} m{metallic * 100:0} g{glow * 100:0}";
            string path = $"{ArtFolder}/Materials/{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;
            EnsureFolder($"{ArtFolder}/Materials");
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.SetColor("_BaseColor", colour);
            material.SetFloat("_Smoothness", smoothness);
            material.SetFloat("_Metallic", metallic);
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
