using UnityEngine;
using UnityEngine.UIElements;

namespace Wayc.Game
{
    public enum GlyphKind { Folder, Film, Page, Photo, Bapple, Sun, Camera, Clock, Heart, House, Mail, Note, Bin, Battery, Play, Panes, Clip }

    /// <summary>Small pictures for the screens in the game, drawn in its own style.</summary>
    public sealed class Glyph : VisualElement
    {
        private readonly GlyphKind kind;
        private readonly Color colour, second;

        public Glyph(GlyphKind kind, Color colour, Color second)
        {
            this.kind = kind; this.colour = colour; this.second = second;
            pickingMode = PickingMode.Ignore;
            AddToClassList("glyph");
            generateVisualContent += Draw;
        }

        private void Draw(MeshGenerationContext context)
        {
            Painter2D p = context.painter2D;
            float w = contentRect.width, h = contentRect.height;
            Vector2 At(float x, float y) => new Vector2(x * w, y * h);
            void Shape(Color fill, params (float x, float y)[] points)
            {
                p.fillColor = fill;
                p.BeginPath();
                p.MoveTo(At(points[0].x, points[0].y));
                for (int i = 1; i < points.Length; i++) p.LineTo(At(points[i].x, points[i].y));
                p.ClosePath();
                p.Fill();
            }
            void Box(Color fill, float x, float y, float width, float height) => Shape(fill, (x, y), (x + width, y), (x + width, y + height), (x, y + height));
            void Dot(Color fill, float x, float y, float radius)
            {
                p.fillColor = fill;
                p.BeginPath();
                p.Arc(At(x, y), radius * w, 0, 360);
                p.Fill();
            }
            void Line(Color ink, float width, params (float x, float y)[] points)
            {
                p.strokeColor = ink;
                p.lineWidth = width * w;
                p.lineCap = LineCap.Round;
                p.lineJoin = LineJoin.Round;
                p.BeginPath();
                p.MoveTo(At(points[0].x, points[0].y));
                for (int i = 1; i < points.Length; i++) p.LineTo(At(points[i].x, points[i].y));
                p.Stroke();
            }

            switch (kind)
            {
                case GlyphKind.Folder:
                    Shape(second, (.06f, .2f), (.4f, .2f), (.48f, .3f), (.94f, .3f), (.94f, .84f), (.06f, .84f));
                    Shape(colour, (.06f, .4f), (.94f, .4f), (.94f, .86f), (.06f, .86f));
                    break;
                case GlyphKind.Film:
                    Box(colour, .08f, .18f, .84f, .64f);
                    for (int i = 0; i < 6; i++) { Box(second, .13f + i * .135f, .22f, .07f, .08f); Box(second, .13f + i * .135f, .7f, .07f, .08f); }
                    Shape(second, (.42f, .37f), (.62f, .5f), (.42f, .63f));
                    break;
                case GlyphKind.Page:
                    Shape(colour, (.2f, .08f), (.62f, .08f), (.8f, .26f), (.8f, .92f), (.2f, .92f));
                    Shape(second, (.62f, .08f), (.8f, .26f), (.62f, .26f));
                    for (int i = 0; i < 4; i++) Box(second, .29f, .4f + i * .11f, i == 3 ? .24f : .42f, .045f);
                    break;
                case GlyphKind.Photo:
                    Box(colour, .08f, .16f, .84f, .68f);
                    Box(second, .13f, .21f, .74f, .58f);
                    Dot(colour, .68f, .36f, .07f);
                    Shape(colour, (.13f, .79f), (.38f, .42f), (.56f, .66f), (.66f, .55f), (.87f, .79f));
                    break;
                case GlyphKind.Bapple:
                    // Bitten on both sides, because it costs more.
                    Dot(colour, .5f, .56f, .36f);
                    Dot(second, .1f, .5f, .15f);
                    Dot(second, .9f, .5f, .15f);
                    Shape(colour, (.48f, .2f), (.56f, .03f), (.64f, .06f), (.54f, .22f));
                    break;
                case GlyphKind.Sun:
                    for (int i = 0; i < 8; i++)
                    {
                        float a = i * Mathf.PI / 4;
                        Line(colour, .07f, (.5f + Mathf.Cos(a) * .32f, .5f + Mathf.Sin(a) * .32f), (.5f + Mathf.Cos(a) * .42f, .5f + Mathf.Sin(a) * .42f));
                    }
                    Dot(colour, .5f, .5f, .23f);
                    break;
                case GlyphKind.Camera:
                    Box(colour, .1f, .3f, .8f, .5f);
                    Box(colour, .34f, .2f, .32f, .14f);
                    Dot(second, .5f, .55f, .17f);
                    Dot(colour, .5f, .55f, .1f);
                    break;
                case GlyphKind.Clock:
                    Dot(colour, .5f, .5f, .4f);
                    Line(second, .06f, (.5f, .24f), (.5f, .5f), (.68f, .6f));
                    break;
                case GlyphKind.Heart:
                    Dot(colour, .33f, .37f, .2f);
                    Dot(colour, .67f, .37f, .2f);
                    Shape(colour, (.155f, .47f), (.33f, .4f), (.5f, .36f), (.67f, .4f), (.845f, .47f), (.5f, .88f));
                    break;
                case GlyphKind.House:
                    Shape(colour, (.5f, .1f), (.94f, .5f), (.8f, .5f), (.8f, .88f), (.2f, .88f), (.2f, .5f), (.06f, .5f));
                    Box(second, .42f, .6f, .16f, .28f);
                    break;
                case GlyphKind.Mail:
                    Box(colour, .08f, .22f, .84f, .58f);
                    Line(second, .05f, (.1f, .25f), (.5f, .57f), (.9f, .25f));
                    break;
                case GlyphKind.Note:
                    Dot(colour, .3f, .74f, .14f);
                    Dot(colour, .7f, .66f, .14f);
                    Line(colour, .08f, (.4f, .72f), (.4f, .22f), (.8f, .14f), (.8f, .64f));
                    break;
                case GlyphKind.Bin:
                    Shape(colour, (.22f, .3f), (.78f, .3f), (.72f, .92f), (.28f, .92f));
                    Box(colour, .14f, .17f, .72f, .08f);
                    Box(colour, .4f, .08f, .2f, .08f);
                    foreach (float x in new[] { .4f, .5f, .6f }) Line(second, .035f, (x, .42f), (x, .8f));
                    break;
                case GlyphKind.Battery:
                    Line(colour, .05f, (.08f, .3f), (.86f, .3f), (.86f, .7f), (.08f, .7f), (.08f, .3f));
                    Box(colour, .9f, .42f, .06f, .16f);
                    Box(second, .13f, .36f, .06f, .28f);
                    break;
                case GlyphKind.Panes:
                    // A window with curtains, so that nobody sees what it is doing.
                    Box(colour, .12f, .14f, .76f, .72f);
                    for (int i = 0; i < 4; i++) Box(second, i % 2 == 0 ? .18f : .53f, i < 2 ? .2f : .53f, .29f, .27f);
                    Shape(colour, (.12f, .14f), (.42f, .14f), (.3f, .5f), (.12f, .66f));
                    Shape(colour, (.88f, .14f), (.58f, .14f), (.7f, .5f), (.88f, .66f));
                    Line(colour, .06f, (.05f, .13f), (.95f, .13f));
                    break;
                case GlyphKind.Clip:
                    var wire = new System.Collections.Generic.List<(float x, float y)> { (.4f, .4f) };
                    void Bend(float x, float y, float radius, float from, float to)
                    {
                        for (int i = 0; i <= 10; i++) { float a = Mathf.Lerp(from, to, i / 10f) * Mathf.Deg2Rad; wire.Add((x + Mathf.Cos(a) * radius, y + Mathf.Sin(a) * radius)); }
                    }
                    Bend(.49f, .7f, .09f, 180, 0);
                    Bend(.45f, .24f, .13f, 0, -180);
                    Bend(.5f, .76f, .18f, 180, 0);
                    wire.Add((.68f, .36f));
                    Line(colour, .055f, wire.ToArray());
                    foreach (float x in new[] { .37f, .61f })
                    {
                        Dot(Palette.Paper, x, .34f, .115f);
                        Dot(second, x + .02f, .36f, .05f);
                    }
                    // Hopeful eyebrows.
                    Line(second, .035f, (.26f, .2f), (.42f, .15f));
                    Line(second, .035f, (.56f, .15f), (.72f, .2f));
                    break;
                case GlyphKind.Play:
                    Shape(colour, (.25f, .15f), (.85f, .5f), (.25f, .85f));
                    break;
            }
        }
    }
}
