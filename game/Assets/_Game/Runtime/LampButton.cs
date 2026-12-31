using UnityEngine;

namespace Wayc.Game
{
    /// <summary>A lamp on the machine that shows or hides one material.</summary>
    public sealed class LampButton : MonoBehaviour
    {
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor"), Emission = Shader.PropertyToID("_EmissionColor");

        [SerializeField] private XRayScanner scanner;
        [SerializeField] private XRayMaterial material;
        [SerializeField] private Renderer lamp;
        [SerializeField] private Color colour;
        private Vector3 rest;
        private float press;

        public void Toggle()
        {
            scanner.SetVisible(material, !scanner.IsVisible(material));
            press = 1;
        }

        private void Start() { rest = lamp.transform.localPosition; Show(material, true); }
        private void OnEnable() => scanner.VisibilityChanged += Show;
        private void OnDisable() => scanner.VisibilityChanged -= Show;

        private void Show(XRayMaterial changed, bool on)
        {
            if (changed != material) return;
            var look = new MaterialPropertyBlock();
            look.SetColor(BaseColor, on ? colour : colour * .3f);
            look.SetColor(Emission, on ? colour.linear * .9f : Color.black);
            lamp.SetPropertyBlock(look);
        }

        private void Update()
        {
            press = Mathf.MoveTowards(press, 0, Time.deltaTime * 5);
            lamp.transform.localPosition = rest + new Vector3(0, 0, press * .1f);
        }
    }
}
