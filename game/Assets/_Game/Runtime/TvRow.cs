using System;
using TMPro;
using UnityEngine;

namespace Wayc.Game
{
    /// <summary>A line in a list on the TV: something to choose, with a coloured stamp.</summary>
    public sealed class TvRow : MonoBehaviour
    {
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor"), EmissionColor = Shader.PropertyToID("_EmissionColor");

        [SerializeField] private TvButton button;
        [SerializeField] private TMP_Text stamp;
        [SerializeField] private Renderer chip, back;

        public void Show(string text, string stampText, Color colour, bool chosen, Action whenPressed)
        {
            button.Show(text, whenPressed);
            if (text == null) return;
            stamp.text = stampText;
            Paint(chip, colour);
            Paint(back, chosen ? Palette.Sky : Palette.Paper);
        }

        private static void Paint(Renderer part, Color colour)
        {
            var look = new MaterialPropertyBlock();
            look.SetColor(BaseColor, colour);
            look.SetColor(EmissionColor, colour.linear * .3f);
            part.SetPropertyBlock(look);
        }
    }
}
