using UnityEngine;
using UnityEngine.UIElements;

namespace Wayc.Game
{
    /// <summary>An arrow that hops up and down above whatever the supervisor is talking about.</summary>
    [UxmlElement]
    public sealed partial class PointerArrow : VisualElement
    {
        private const float Width = 56, Height = 62;

        public PointerArrow()
        {
            pickingMode = PickingMode.Ignore;
            style.position = Position.Absolute;
            style.width = Width;
            style.height = Height;
            generateVisualContent += Draw;
        }

        /// <param name="target">Where the tip goes, or null for nowhere.</param>
        public void PointAt(Vector2? target)
        {
            style.display = target.HasValue ? DisplayStyle.Flex : DisplayStyle.None;
            if (!target.HasValue) return;
            float hop = Mathf.Abs(Mathf.Sin(Time.unscaledTime * 4)) * 14;
            style.translate = new Translate(target.Value.x - Width / 2, Mathf.Max(4, target.Value.y - Height - 4 - hop));
        }

        private static void Draw(MeshGenerationContext context)
        {
            Painter2D pen = context.painter2D;
            pen.fillColor = Palette.ToyOrange;
            pen.strokeColor = Palette.Paper;
            pen.lineWidth = 5;
            pen.lineJoin = LineJoin.Round;
            pen.BeginPath();
            foreach (Vector2 p in new[] { new Vector2(18, 4), new Vector2(38, 4), new Vector2(38, 28), new Vector2(52, 28), new Vector2(28, 57), new Vector2(4, 28), new Vector2(18, 28) })
                if (p == new Vector2(18, 4)) pen.MoveTo(p); else pen.LineTo(p);
            pen.ClosePath();
            pen.Fill();
            pen.Stroke();
        }
    }
}
