using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using Wayc.Rules;

namespace Wayc.Game
{
    /// <summary>What the body scanner shows: always the same drawing, like a biscuit, with a spot for everything that was found.</summary>
    [UxmlElement]
    public sealed partial class BodyPicture : VisualElement
    {
        private const float Width = 150, Height = 232, Reach = 26;

        /// <summary>A spot, and whether it has been looked at.</summary>
        public readonly struct Spot
        {
            public readonly BodyPlace Place;
            public readonly Color Colour;
            public readonly bool Checked;
            public Spot(BodyPlace place, Color colour, bool isChecked) { Place = place; Colour = colour; Checked = isChecked; }
        }

        private readonly List<Spot> spots = new List<Spot>();

        public event Action<BodyPlace> Tapped;

        public BodyPicture()
        {
            style.width = Width;
            style.height = Height;
            generateVisualContent += Draw;
            RegisterCallback<ClickEvent>(e =>
            {
                int best = -1;
                float closest = Reach;
                for (int i = 0; i < spots.Count; i++)
                {
                    float distance = Vector2.Distance(At(spots[i].Place), e.localPosition);
                    if (distance < closest) { closest = distance; best = i; }
                }
                if (best >= 0) Tapped?.Invoke(spots[best].Place);
            });
            // Spots that nobody has looked at keep blinking.
            schedule.Execute(MarkDirtyRepaint).Every(50);
        }

        public void Show(IEnumerable<Spot> found)
        {
            spots.Clear();
            spots.AddRange(found);
            MarkDirtyRepaint();
        }

        private static Vector2 At(BodyPlace place) => place switch
        {
            BodyPlace.Hat => new Vector2(75, 14), BodyPlace.Chest => new Vector2(86, 92), BodyPlace.LeftPocket => new Vector2(58, 134),
            BodyPlace.RightPocket => new Vector2(93, 134), _ => new Vector2(58, 212)
        };

        private void Draw(MeshGenerationContext context)
        {
            Painter2D pen = context.painter2D;
            pen.lineCap = LineCap.Round;
            pen.lineJoin = LineJoin.Round;
            // Twice, the first time a bit thicker, so that the parts melt together.
            foreach ((Color colour, float extra) in new[] { (Palette.MachineTrim, 7f), (Palette.Wall, 0f) })
            {
                pen.fillColor = pen.strokeColor = colour;
                Disc(pen, new Vector2(75, 40), 25 + extra / 2);
                Line(pen, 50 + extra, new Vector2(75, 92), new Vector2(75, 122));
                Line(pen, 20 + extra, new Vector2(58, 82), new Vector2(22, 118));
                Line(pen, 20 + extra, new Vector2(92, 82), new Vector2(128, 118));
                Line(pen, 24 + extra, new Vector2(62, 130), new Vector2(58, 212));
                Line(pen, 24 + extra, new Vector2(88, 130), new Vector2(92, 212));
            }
            pen.fillColor = Palette.Shadow;
            Disc(pen, new Vector2(66, 38), 2.6f);
            Disc(pen, new Vector2(84, 38), 2.6f);
            pen.strokeColor = Palette.Shadow;
            Line(pen, 2.5f, new Vector2(68, 50), new Vector2(82, 50));
            foreach (Spot spot in spots)
            {
                float beat = spot.Checked ? 0 : .5f + .5f * Mathf.Sin(Time.unscaledTime * 6);
                pen.fillColor = new Color(spot.Colour.r, spot.Colour.g, spot.Colour.b, spot.Checked ? .35f : .9f);
                Disc(pen, At(spot.Place), 10 + 2.5f * beat);
                if (spot.Checked) continue;
                pen.strokeColor = Palette.SodaRed;
                pen.lineWidth = 2.5f;
                pen.BeginPath();
                pen.Arc(At(spot.Place), 15 + 2 * beat, 0, 360);
                pen.Stroke();
            }
        }

        private static void Disc(Painter2D pen, Vector2 middle, float radius)
        {
            pen.BeginPath();
            pen.Arc(middle, radius, 0, 360);
            pen.Fill();
        }

        private static void Line(Painter2D pen, float width, Vector2 from, Vector2 to)
        {
            pen.lineWidth = width;
            pen.BeginPath();
            pen.MoveTo(from);
            pen.LineTo(to);
            pen.Stroke();
        }
    }
}
