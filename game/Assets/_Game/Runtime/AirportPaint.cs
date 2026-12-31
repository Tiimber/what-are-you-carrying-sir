using UnityEngine;

namespace Wayc.Game
{
    /// <summary>Parts of the equipment that are painted in the colour of the airport.</summary>
    public sealed class AirportPaint : MonoBehaviour
    {
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor"), EmissionColor = Shader.PropertyToID("_EmissionColor");

        [SerializeField] private Renderer part;
        [SerializeField] private bool housing;
        [SerializeField] private float glow;

        public void Show(AirportDefinition airport)
        {
            Color colour = housing ? airport.MachineColour : airport.Accent;
            var look = new MaterialPropertyBlock();
            look.SetColor(BaseColor, colour);
            look.SetColor(EmissionColor, colour.linear * glow);
            part.SetPropertyBlock(look);
        }
    }
}
