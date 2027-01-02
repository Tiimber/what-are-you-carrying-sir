using UnityEngine;
using UnityEngine.UIElements;
using Wayc.Rules;

namespace Wayc.Game
{
    /// <summary>The heads of those who wait. The longer the queue, the less they smile, and the places that are still free are only dots.</summary>
    [UxmlElement]
    public sealed partial class QueuePicture : VisualElement
    {
        private int length;
        private float irritation;
        private Stir mood;
        private float bounce;

        public QueuePicture()
        {
            pickingMode = PickingMode.Ignore;
            AddToClassList("queue");
            generateVisualContent += Draw;
        }

        public void Show(WaitingLine line, Crowd crowd)
        {
            float annoyed = crowd.Ease(line.Irritation);
            Stir now = crowd.IsHushed ? Stir.Hush : crowd.Cheer > .45f ? Stir.Laugh : Stir.None;
            bool laughing = now == Stir.Laugh;
            if (line.Length == length && Mathf.Abs(annoyed - irritation) < .01f && now == mood && !laughing) return;
            length = line.Length;
            irritation = annoyed;
            mood = now;
            bounce = laughing ? Time.time * 9 : 0;
            MarkDirtyRepaint();
        }

        private void Draw(MeshGenerationContext context)
        {
            Painter2D pen = context.painter2D;
            float step = contentRect.width / WaitingLine.Most, size = Mathf.Min(step * .42f, contentRect.height * .45f);
            pen.lineCap = LineCap.Round;
            void Dot(Color colour, Vector2 at, float radius)
            {
                pen.fillColor = colour;
                pen.BeginPath();
                pen.Arc(at, radius, 0, 360);
                pen.Fill();
            }
            for (int i = 0; i < WaitingLine.Most; i++)
            {
                var at = new Vector2(contentRect.x + step * (i + .5f), contentRect.center.y);
                if (mood == Stir.Laugh && i < length) at.y -= Mathf.Abs(Mathf.Sin(bounce + i * 1.7f)) * size * .18f;
                if (i >= length) { Dot(Palette.ScoreTrack, at, size * .28f); continue; }
                // Those who have stood there the longest are always the same, so that somebody new is noticed.
                Dot(Palette.HairColours[(i * 5 + 1) % 7], at + Vector2.down * (size * .18f), size);
                Dot(Color.Lerp(Palette.SkinTones[(i * 3 + 1) % 8], Palette.SodaRed, irritation * .35f), at + Vector2.up * (size * .12f), size * .86f);
                foreach (int side in new[] { -1, 1 })
                {
                    Vector2 eye = at + new Vector2(side * size * .33f, 0);
                    Dot(Palette.Shadow, eye, size * (mood == Stir.Hush ? .17f : .12f));
                    if (irritation < .5f) continue;
                    pen.strokeColor = Palette.Shadow;
                    pen.lineWidth = size * .14f;
                    pen.BeginPath();
                    pen.MoveTo(eye + new Vector2(side * size * .22f, -size * .34f));
                    pen.LineTo(eye + new Vector2(-side * size * .16f, -size * .2f));
                    pen.Stroke();
                }
                if (mood == Stir.Laugh)
                {
                    pen.fillColor = Palette.Shadow;
                    pen.BeginPath();
                    pen.Arc(at + Vector2.up * (size * .34f), size * .34f, 0, 180);
                    pen.Fill();
                    continue;
                }
                if (mood == Stir.Hush) { Dot(Palette.Shadow, at + Vector2.up * (size * .5f), size * .09f); continue; }
                float bend = Mathf.Lerp(.2f, -.24f, irritation) * size;
                Vector2 mouth = at + Vector2.up * (size * .52f);
                pen.strokeColor = Palette.Shadow;
                pen.lineWidth = size * .13f;
                pen.BeginPath();
                pen.MoveTo(mouth + new Vector2(-size * .28f, -bend / 2));
                pen.QuadraticCurveTo(mouth + new Vector2(0, bend), mouth + new Vector2(size * .28f, -bend / 2));
                pen.Stroke();
            }
        }
    }
}
