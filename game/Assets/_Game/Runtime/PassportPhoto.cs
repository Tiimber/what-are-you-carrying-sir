using UnityEngine;
using Wayc.Rules;

namespace Wayc.Game
{
    /// <summary>A photo booth far below the airport. Takes a picture of somebody's double, who is not allowed to smile.</summary>
    public sealed class PassportPhoto : MonoBehaviour
    {
        [SerializeField] private Camera booth;
        [SerializeField] private Figure figurePrefab;
        private RenderTexture picture;
        private Figure sitter;
        private int framesLeft;

        public RenderTexture Take(Appearance look)
        {
            if (picture == null) picture = new RenderTexture(300, 380, 24) { name = "Passport photo", antiAliasing = 4 };
            if (sitter != null) Destroy(sitter.gameObject);
            sitter = Instantiate(figurePrefab, transform);
            sitter.Build(look);
            // People of all heights look straight into the camera.
            booth.transform.localPosition = new Vector3(0, 9.9f * look.height, -13);
            booth.targetTexture = picture;
            booth.enabled = true;
            framesLeft = 3;
            return picture;
        }

        private void LateUpdate()
        {
            if (framesLeft == 0 || --framesLeft > 0) return;
            booth.enabled = false;
            Destroy(sitter.gameObject);
        }

        private void OnDestroy() { if (picture != null) picture.Release(); }
    }
}
