using System;
using UnityEngine;
using Wayc.Rules;

namespace Wayc.Game
{
    /// <summary>Things that people rarely have two of the same of: a part that is one of several, or missing, and colours that go together.</summary>
    public sealed class Variety : MonoBehaviour
    {
        [Serializable]
        public sealed class Part
        {
            public GameObject[] options = new GameObject[0];
            [Tooltip("How often there is nothing there.")]
            [Range(0, 1)] public float none;
        }

        [Serializable]
        public sealed class Paint
        {
            public Renderer[] parts = new Renderer[0];
            public Color[] colours = new Color[0];
            [Tooltip("Does not go together with the others, but has a colour of its own.")]
            public bool alone;
        }

        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        [SerializeField] private Part[] parts = new Part[0];
        [SerializeField] private Paint[] paints = new Paint[0];

        public void Choose(SeededRandom random)
        {
            foreach (Part part in parts)
            {
                int chosen = random.Chance(part.none) ? -1 : random.Index(part.options.Length);
                for (int i = 0; i < part.options.Length; i++) part.options[i].SetActive(i == chosen);
            }
            float together = random.Value();
            foreach (Paint paint in paints)
            {
                var look = new MaterialPropertyBlock();
                look.SetColor(BaseColor, paint.colours[(int)((paint.alone ? random.Value() : together) * paint.colours.Length)]);
                foreach (Renderer part in paint.parts) part.SetPropertyBlock(look);
            }
        }
    }
}
