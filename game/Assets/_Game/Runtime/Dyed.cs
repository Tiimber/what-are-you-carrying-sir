using UnityEngine;

namespace Wayc.Game
{
    /// <summary>Cloth that comes in several colours, so that two people rarely own the same shirt.</summary>
    public sealed class Dyed : MonoBehaviour
    {
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        [SerializeField] private Renderer[] cloth;

        public void Dye(Color colour)
        {
            var look = new MaterialPropertyBlock();
            look.SetColor(BaseColor, colour);
            foreach (Renderer part in cloth) part.SetPropertyBlock(look);
        }
    }
}
