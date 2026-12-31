using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Wayc.Game
{
    /// <summary>Everything a figure is made of. Built while playing, so it has to be thrown away by hand too.</summary>
    public sealed class FigureParts : IDisposable
    {
        private readonly Material template;
        private readonly List<Object> owned = new List<Object>();
        private readonly Dictionary<(Color, float), Material> materials = new Dictionary<(Color, float), Material>();

        public FigureParts(Material template) => this.template = template;

        /// <summary>A material nothing else shares, for colours that change.</summary>
        public Material OwnMaterial(Color colour, float smoothness)
        {
            var material = new Material(template) { color = colour };
            material.SetFloat("_Smoothness", smoothness);
            owned.Add(material);
            return material;
        }

        public Transform Pivot(Transform parent, Vector3 position)
        {
            var pivot = new GameObject("Pivot").transform;
            pivot.SetParent(parent, false);
            pivot.localPosition = position;
            return pivot;
        }

        public GameObject Add(Transform parent, Mesh mesh, Vector3 position, Color colour, float smoothness = .2f, Vector3 euler = default)
        {
            if (!materials.TryGetValue((colour, smoothness), out Material material))
                materials[(colour, smoothness)] = material = OwnMaterial(colour, smoothness);
            return Add(parent, mesh, position, material, euler);
        }

        public GameObject Add(Transform parent, Mesh mesh, Vector3 position, Material material, Vector3 euler = default)
        {
            owned.Add(mesh);
            var part = new GameObject("Part");
            part.transform.SetParent(parent, false);
            part.transform.SetLocalPositionAndRotation(position, Quaternion.Euler(euler));
            part.AddComponent<MeshFilter>().sharedMesh = mesh;
            part.AddComponent<MeshRenderer>().sharedMaterial = material;
            return part;
        }

        public void Dispose()
        {
            foreach (Object thing in owned) Object.Destroy(thing);
            owned.Clear();
        }
    }
}
