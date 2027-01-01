using System;
using UnityEngine;

namespace Wayc.Game
{
    /// <summary>Bends a copy of a mesh, and gives the original back afterwards.</summary>
    public sealed class SoftMesh
    {
        private readonly MeshFilter filter;
        private readonly Mesh rest;
        private readonly Vector3[] flat, bent;
        private readonly Matrix4x4 into, back;
        private readonly bool lit;
        private Mesh copy;

        /// <param name="flatMesh">What it looks like before anything bends it. Null when that is what it looks like already.</param>
        /// <param name="space">Whose axes the bending is described in.</param>
        public SoftMesh(MeshFilter filter, Mesh flatMesh, Transform space)
        {
            this.filter = filter;
            rest = filter.sharedMesh;
            flat = (flatMesh != null ? flatMesh : rest).vertices;
            into = space.worldToLocalMatrix * filter.transform.localToWorldMatrix;
            back = into.inverse;
            for (int i = 0; i < flat.Length; i++) flat[i] = into.MultiplyPoint3x4(flat[i]);
            bent = new Vector3[flat.Length];
            // Letters are not lit.
            lit = rest.normals.Length > 0 && rest.colors32.Length == 0;
        }

        public void Bend(Func<Vector3, Vector3> bend)
        {
            if (copy == null) { copy = UnityEngine.Object.Instantiate(rest); copy.MarkDynamic(); }
            for (int i = 0; i < flat.Length; i++) bent[i] = back.MultiplyPoint3x4(bend(flat[i]));
            copy.vertices = bent;
            if (lit) copy.RecalculateNormals();
            copy.RecalculateBounds();
            filter.sharedMesh = copy;
        }

        /// <summary>What is not seen does not have to be bent.</summary>
        public bool Shown => filter.gameObject.activeInHierarchy;

        public void Rest() => filter.sharedMesh = rest;

        public void Dispose()
        {
            if (copy != null) UnityEngine.Object.Destroy(copy);
        }
    }
}
