using UnityEngine;

namespace Wayc.Game
{
    public enum XRayMaterial { Metal, Organic, Liquid, Other }

    /// <summary>
    /// Makes a mesh visible to the X-ray machine. The mesh must be closed. A negative density carves a hollow
    /// out of whatever surrounds it. Parts without a renderer show up only in the X-ray.
    /// </summary>
    [RequireComponent(typeof(MeshFilter))]
    public sealed class XRayPart : MonoBehaviour
    {
        [SerializeField] private XRayMaterial material;
        [SerializeField] private float density = 1;
        private MeshFilter filter;

        public XRayMaterial Material => material;
        public Mesh Mesh => (filter != null ? filter : filter = GetComponent<MeshFilter>()).sharedMesh;

        /// <summary>One channel per material, matching the shader.</summary>
        public Vector4 Channel
        {
            get
            {
                Vector4 channel = Vector4.zero;
                channel[(int)material] = density;
                return channel;
            }
        }

        public void Set(XRayMaterial newMaterial, float newDensity)
        {
            material = newMaterial;
            density = newDensity;
        }
    }
}
