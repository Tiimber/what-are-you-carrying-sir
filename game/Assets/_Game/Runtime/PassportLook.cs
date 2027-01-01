using UnityEngine;
using UnityEngine.UIElements;
using Wayc.Rules;

namespace Wayc.Game
{
    /// <summary>What makes one country's passport different from another's: the cover, the flag, the pattern on the page and the lines for machines.</summary>
    public sealed class PassportLook
    {
        private readonly VisualElement passport, page, flag;
        private readonly Label title, first, last;
        private Country country;

        public PassportLook(VisualElement passport)
        {
            this.passport = passport;
            title = passport.Q<Label>("passportTitle");
            page = passport.Q("passportPage");
            flag = passport.Q("flag");
            first = passport.Q<Label>("machineFirst");
            last = passport.Q<Label>("machineLast");
            flag.generateVisualContent += DrawFlag;
            page.generateVisualContent += DrawPattern;
        }

        public void Show(Person person)
        {
            country = person.Country;
            passport.EnableInClassList("official", country != null);
            passport.EnableInClassList("turned", country != null && country.Code[2] % 3 == 0);
            passport.style.backgroundColor = country != null ? Palette.Dye(country.CoverColour) : new StyleColor(StyleKeyword.Null);
            title.text = country != null ? country.Cover : "PASSPORT, PROBABLY";
            if (country != null)
            {
                string[] lines = country.MachineLines(person.Name, person.DateOfBirth, person.Woman);
                first.text = lines[0]; last.text = lines[1];
            }
            flag.MarkDirtyRepaint();
            page.MarkDirtyRepaint();
        }

        private void DrawFlag(MeshGenerationContext context)
        {
            if (country == null) return;
            Painter2D pen = context.painter2D;
            Vector2 size = flag.contentRect.size;
            Vector2 At(float x, float y) => flag.contentRect.position + new Vector2(x * size.x / 3, y * size.y / 2);
            void Area(Color colour, params Vector2[] corners)
            {
                pen.fillColor = colour;
                pen.BeginPath();
                pen.MoveTo(corners[0]);
                for (int i = 1; i < corners.Length; i++) pen.LineTo(corners[i]);
                pen.ClosePath();
                pen.Fill();
            }
            void Box(float x, float y, float w, float h, Color colour) => Area(colour, At(x, y), At(x + w, y), At(x + w, y + h), At(x, y + h));
            foreach (FlagShape shape in country.Flag)
            {
                float[] n = shape.Numbers;
                Color colour = Palette.Dye(shape.Colours[0]);
                switch (shape.Kind)
                {
                    case 'h': for (int i = 0; i < shape.Colours.Length; i++) Box(0, 2f * i / shape.Colours.Length, 3, 2f / shape.Colours.Length, Palette.Dye(shape.Colours[i])); break;
                    case 'v': for (int i = 0; i < shape.Colours.Length; i++) Box(3f * i / shape.Colours.Length, 0, 3f / shape.Colours.Length, 2, Palette.Dye(shape.Colours[i])); break;
                    case 'r': Box(n[0], n[1], n[2], n[3], colour); break;
                    case 'c':
                        pen.fillColor = colour;
                        pen.BeginPath();
                        pen.Arc(At(n[0], n[1]), n[2] * size.y / 2, 0, 360);
                        pen.Fill();
                        break;
                    case 's':
                        var star = new Vector2[10];
                        for (int i = 0; i < 10; i++)
                        {
                            float a = i * Mathf.PI / 5, r = n[2] * (i % 2 == 0 ? 1 : .42f);
                            star[i] = At(n[0] + Mathf.Sin(a) * r, n[1] - Mathf.Cos(a) * r);
                        }
                        Area(colour, star);
                        break;
                    case 'p':
                        var corners = new Vector2[n.Length / 2];
                        for (int i = 0; i < corners.Length; i++) corners[i] = At(n[i * 2], n[i * 2 + 1]);
                        Area(colour, corners);
                        break;
                }
            }
        }

        /// <summary>The thin lines that are so hard to copy. Every country has its own.</summary>
        private void DrawPattern(MeshGenerationContext context)
        {
            if (country == null) return;
            Painter2D pen = context.painter2D;
            Vector2 size = page.contentRect.size + new Vector2(18, 18);
            int kind = country.Code[0] + country.Code[1] * 3 + country.Code[2] * 7;
            Color ink = Palette.Dye(country.CoverColour);
            ink.a = .13f;
            pen.strokeColor = ink;
            pen.lineWidth = 1;
            float waves = 1.5f + kind % 4, high = 4 + kind % 5 * 1.5f;
            if (kind % 3 == 0)
                for (float r = 12; r < size.x * .62f; r += 9)
                {
                    bool drawing = false;
                    pen.BeginPath();
                    for (int i = 0; i <= 90; i++)
                    {
                        float a = i * Mathf.PI / 45, d = r + Mathf.Sin(a * (5 + kind % 6)) * high * .7f;
                        Vector2 p = new Vector2(size.x * .68f + Mathf.Cos(a) * d, size.y * .5f + Mathf.Sin(a) * d);
                        bool inside = p.x > 0 && p.x < size.x && p.y > 0 && p.y < size.y;
                        if (inside && drawing) pen.LineTo(p); else if (inside) pen.MoveTo(p);
                        drawing = inside;
                    }
                    pen.Stroke();
                }
            else
                for (float y = 6; y < size.y - 4; y += 8)
                    for (int twin = 0; twin < (kind % 3 == 1 ? 2 : 1); twin++)
                    {
                        pen.BeginPath();
                        for (float x = 0; x <= size.x; x += 5)
                        {
                            float d = y + Mathf.Sin(x / size.x * Mathf.PI * 2 * waves + twin * Mathf.PI + y * .05f) * high;
                            var p = new Vector2(x, Mathf.Clamp(d, 0, size.y));
                            if (x == 0) pen.MoveTo(p); else pen.LineTo(p);
                        }
                        pen.Stroke();
                    }
        }
    }
}
