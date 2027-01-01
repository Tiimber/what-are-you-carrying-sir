using UnityEngine;

namespace Wayc.Game
{
    /// <summary>The body scanner that passengers walk through. Its lamp tells whether it found anything.</summary>
    public sealed class Arch : MonoBehaviour
    {
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor"), Emission = Shader.PropertyToID("_EmissionColor");

        [SerializeField] private Renderer lamp;
        private Color colour = Palette.MachineTrim;
        private bool blinks;

        public void Show(bool installed) => gameObject.SetActive(installed);

        /// <summary>Null is nobody.</summary>
        public void Report(bool? found)
        {
            blinks = found == true;
            colour = found == null ? Palette.MachineTrim : found.Value ? Palette.SodaRed : Palette.LiquidLamp;
        }

        private void Update()
        {
            float glow = blinks ? .4f + .8f * Mathf.PingPong(Time.time * 2, 1) : .8f;
            var look = new MaterialPropertyBlock();
            look.SetColor(BaseColor, colour);
            look.SetColor(Emission, colour.linear * glow);
            lamp.SetPropertyBlock(look);
        }
    }
}
