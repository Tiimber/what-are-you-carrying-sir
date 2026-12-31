using UnityEngine;

namespace Wayc.Game
{
    /// <summary>Takes a picture of whoever stands at the desk, for the camera in your hand.</summary>
    public sealed class Snapshot : MonoBehaviour
    {
        [SerializeField] private Camera lens;
        private RenderTexture picture;
        private int framesLeft;

        /// <summary>The picture is ready a moment later, and is replaced by the next one.</summary>
        public Texture Take(Vector3 face, Vector3 from)
        {
            if (picture == null) picture = new RenderTexture(720, 470, 24) { name = "Snapshot", antiAliasing = 4 };
            // Close enough to be unflattering, and crooked, like all of them.
            lens.transform.position = face + (from - face).normalized * 4.6f + Vector3.down * .5f;
            lens.transform.LookAt(face + Vector3.down * .25f);
            lens.transform.Rotate(0, 0, Random.Range(-14f, 14f));
            lens.targetTexture = picture;
            lens.enabled = true;
            framesLeft = 2;
            return picture;
        }

        private void LateUpdate()
        {
            if (framesLeft > 0 && --framesLeft == 0) lens.enabled = false;
        }

        private void OnDestroy() { if (picture != null) picture.Release(); }
    }
}
