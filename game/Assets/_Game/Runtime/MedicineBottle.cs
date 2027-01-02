using TMPro;
using UnityEngine;
using Wayc.Rules;

namespace Wayc.Game
{
    /// <summary>Medicine with a label on it. Open it to see what the pills look like.</summary>
    public sealed class MedicineBottle : Gadget
    {
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        [SerializeField] private bool liquid;
        [SerializeField] private TMP_Text label;
        [SerializeField] private Transform cap;
        [SerializeField] private Vector3 capOff = new Vector3(.3f, .1f, .35f);
        [Tooltip("A few of them, where they can be looked at. None for a liquid.")]
        [SerializeField] private Transform pills;
        [SerializeField] private Renderer[] first, second;
        [Tooltip("The letter on each pill.")]
        [SerializeField] private TMP_Text[] marks;
        [SerializeField] private Bounds opened;
        private Vector3 capHome, pillsHome;
        private float open;

        public bool IsLiquid => liquid;
        public Medicine Medicine { get; private set; }
        public override Bounds? Spread => IsOn && !liquid ? opened : (Bounds?)null;

        private void Awake()
        {
            capHome = cap.localPosition;
            if (pills == null) return;
            pillsHome = pills.localPosition;
            pills.gameObject.SetActive(false);
        }

        public void Print(Medicine medicine)
        {
            Medicine = medicine;
            label.text = medicine.Label;
            Paint(first, medicine.First);
            Paint(second, medicine.Second);
            foreach (TMP_Text mark in marks)
            {
                mark.text = medicine.Mark;
                mark.color = medicine.First is PillColour.Red or PillColour.Blue or PillColour.Green ? Palette.Paper : Palette.Shadow;
            }
        }

        private static void Paint(Renderer[] halves, PillColour colour)
        {
            var block = new MaterialPropertyBlock();
            block.SetColor(BaseColor, Palette.Pill(colour));
            foreach (Renderer half in halves) half.SetPropertyBlock(block);
        }

        public override void Use(Sounds sounds)
        {
            IsOn = !IsOn;
            sounds.Play(liquid ? Noise.Clunk : Noise.Rattle);
        }

        private void Update()
        {
            if (!IsOn && open <= 0) return;
            open = Mathf.MoveTowards(open, IsOn ? 1 : 0, Time.deltaTime * 2.8f);
            float t = Mathf.SmoothStep(0, 1, open);
            cap.localPosition = capHome + capOff * t + Vector3.up * (Mathf.Sin(t * Mathf.PI) * .25f);
            cap.localRotation = Quaternion.Euler(0, 0, -200 * t);
            if (pills == null) return;
            pills.gameObject.SetActive(open > .3f);
            float jump = Mathf.InverseLerp(.3f, 1, open);
            pills.localScale = Vector3.one * Mathf.Max(.01f, jump);
            pills.localPosition = pillsHome + Vector3.up * (Mathf.Sin(jump * Mathf.PI) * .3f);
        }
    }
}
