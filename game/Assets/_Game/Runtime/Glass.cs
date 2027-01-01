using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Wayc.Game
{
    /// <summary>Everything between the officer's eyes and the work: sunglasses, drops, foam, and a kiss.</summary>
    [UxmlElement]
    public sealed partial class Glass : VisualElement
    {
        private sealed class Blot
        {
            public Vector2 At;
            public float Size, Speed, Born, Life, Turn;
        }

        private const float KissLife = 14, DropLife = 7, FoamLife = 9, FlickerLife = .9f;
        private readonly List<Blot> drops = new List<Blot>(), kisses = new List<Blot>(), foam = new List<Blot>(), snow = new List<Blot>(), mist = new List<Blot>();
        private Effect worn = Effect.TakenOff, last;
        private float wearing, flickered = -10;

        public Glass()
        {
            style.position = Position.Absolute;
            style.left = style.right = style.top = style.bottom = 0;
            generateVisualContent += Draw;
            schedule.Execute(Tick).Every(16);
        }

        /// <param name="effect">What is put on, or that it is taken off.</param>
        public void Wear(Effect effect) { if (effect != Effect.TakenOff) { wearing = 0; last = effect; } worn = effect; MarkDirtyRepaint(); }

        public void Kiss() => kisses.Add(new Blot { At = new Vector2(Random.Range(.3f, .6f), Random.Range(.3f, .55f)), Size = 92, Born = Time.time, Life = KissLife, Turn = Random.Range(-.4f, .4f) });

        public void Flicker() => flickered = Time.time;

        public void Splash(int count)
        {
            for (int i = 0; i < count; i++)
                drops.Add(new Blot { At = new Vector2(Random.value, Random.Range(0, .7f)), Size = Random.Range(9, 34), Speed = Random.Range(.02f, .11f), Born = Time.time + Random.value * .2f, Life = DropLife * Random.Range(.6f, 1) });
        }

        public void Foam()
        {
            for (int i = 0; i < 70; i++)
                foam.Add(new Blot { At = new Vector2(Random.value, 1 + Random.value * .1f), Size = Random.Range(40, 120), Speed = Random.Range(.05f, .42f), Born = Time.time + Random.value * 1.4f, Life = FoamLife * Random.Range(.7f, 1) });
        }

        /// <summary>It was supposed to stay in the globe.</summary>
        public void Snow()
        {
            for (int i = 0; i < 110; i++)
                snow.Add(new Blot { At = new Vector2(Random.value, -Random.Range(.02f, .1f)), Size = Random.Range(3, 11), Speed = Random.Range(.09f, .22f), Born = Time.time + Random.value * 6, Life = 11, Turn = Random.value * 6 });
        }

        public void Mist()
        {
            for (int i = 0; i < 26; i++)
                mist.Add(new Blot { At = new Vector2(Random.Range(-.1f, 1.1f), Random.Range(.1f, 1)), Size = Random.Range(190, 380), Speed = Random.Range(-.02f, .02f), Born = Time.time + Random.value * .7f, Life = Random.Range(4, 7.5f) });
        }

        public void Clean()
        {
            drops.Clear(); kisses.Clear(); foam.Clear(); snow.Clear(); mist.Clear();
            worn = Effect.TakenOff;
            MarkDirtyRepaint();
        }

        private bool Busy => drops.Count + kisses.Count + foam.Count + snow.Count + mist.Count > 0 || wearing > 0 || worn != Effect.TakenOff || Time.time < flickered + FlickerLife + .1f;

        private void Tick()
        {
            if (!Busy) return;
            foreach (List<Blot> list in new[] { drops, kisses, foam, snow, mist }) list.RemoveAll(b => Time.time > b.Born + b.Life);
            wearing = Mathf.MoveTowards(wearing, worn != Effect.TakenOff ? 1 : 0, .07f);
            MarkDirtyRepaint();
        }

        private static Color With(Color colour, float alpha) { colour.a = alpha; return colour; }

        private void Draw(MeshGenerationContext context)
        {
            if (!Busy) return;
            Painter2D p = context.painter2D;
            float w = contentRect.width, h = contentRect.height, now = Time.time;
            void Round(Vector2 at, float radius, Color colour) { p.fillColor = colour; p.BeginPath(); p.Arc(at, radius, 0, 360); p.Fill(); }
            void Fill(Color colour)
            {
                p.fillColor = colour; p.BeginPath();
                p.MoveTo(Vector2.zero); p.LineTo(new Vector2(w, 0)); p.LineTo(new Vector2(w, h)); p.LineTo(new Vector2(0, h)); p.ClosePath(); p.Fill();
            }
            if (wearing > 0) { if (last == Effect.Cosy) Cosy(p, w, h); else Shades(p, w, h, Fill); }
            foreach (Blot b in mist)
            {
                float age = now - b.Born, left = b.Life - age;
                if (age < 0) continue;
                // Many thin circles, so that nobody can see where one ends.
                float thick = Mathf.Clamp01(age * 1.6f) * Mathf.Clamp01(left / 3) * .02f;
                for (int i = 1; i <= 9; i++) Round(new Vector2((b.At.x + b.Speed * age) * w, (b.At.y - age * .02f) * h), b.Size * (.7f + age * .08f) * i / 9, With(Palette.Paper, thick));
            }
            foreach (Blot b in snow)
            {
                float age = now - b.Born;
                if (age < 0) continue;
                Round(new Vector2((b.At.x + Mathf.Sin(age * 1.3f + b.Turn) * .018f) * w, (b.At.y + age * b.Speed) * h), b.Size, With(Palette.Cloud, .95f));
            }
            foreach (Blot b in foam)
            {
                float age = now - b.Born;
                if (age < 0) continue;
                float rise = (1 - Mathf.Exp(-age * 1.6f)) * b.Speed - Mathf.Max(0, age - b.Life * .6f) * .1f;
                var at = new Vector2(b.At.x * w, (b.At.y - rise) * h);
                Round(at, b.Size, With(Palette.MachineTrim, .35f));
                Round(at + new Vector2(0, -4), b.Size - 2, With(Palette.Paper, .96f));
                Round(at + new Vector2(-b.Size * .3f, -b.Size * .35f), b.Size * .22f, With(Palette.Water, .25f));
            }
            foreach (Blot b in drops)
            {
                float age = now - b.Born;
                if (age < 0) continue;
                float fade = Mathf.Clamp01((b.Life - age) * 1.5f);
                var at = new Vector2(b.At.x * w, (b.At.y + age * age * b.Speed * .12f) * h);
                Round(at, b.Size, With(Palette.Shadow, .16f * fade));
                Round(at + new Vector2(0, 1.5f), b.Size * .88f, With(Palette.Water, .3f * fade));
                Round(at + new Vector2(-b.Size * .3f, -b.Size * .35f), b.Size * .24f, With(Color.white, .8f * fade));
            }
            foreach (Blot b in kisses) Lips(p, new Vector2(b.At.x * w, b.At.y * h), b.Size, b.Turn, Mathf.Clamp01((b.Life - (now - b.Born)) / 3) * .85f);
            float dark = now - flickered;
            if (dark < FlickerLife && Mathf.PerlinNoise(dark * 17, .3f) < .52f) Fill(With(Palette.Shadow, .62f));
        }

        private void Shades(Painter2D p, float w, float h, System.Action<Color> fill)
        {
            // Slide down over your eyes.
            float above = (1 - Mathf.SmoothStep(0, 1, wearing)) * h * 1.2f;
            fill(With(Palette.Wood, .42f * wearing));
            p.strokeColor = Palette.Shadow;
            p.lineWidth = h * .055f;
            p.lineJoin = LineJoin.Round;
            foreach (int side in new[] { 0, 1 })
            {
                float left = w * (side == 0 ? -.03f : .514f), right = w * (side == 0 ? .486f : 1.03f), top = h * .0f - above, bottom = h * 1.02f - above, round = h * .34f;
                p.BeginPath();
                p.MoveTo(new Vector2(left, top)); p.LineTo(new Vector2(right, top));
                p.LineTo(new Vector2(right, bottom - round)); p.BezierCurveTo(new Vector2(right, bottom), new Vector2(right - round * .5f, bottom), new Vector2(right - round, bottom));
                p.LineTo(new Vector2(left + round, bottom)); p.BezierCurveTo(new Vector2(left + round * .5f, bottom), new Vector2(left, bottom), new Vector2(left, bottom - round));
                p.ClosePath(); p.Stroke();
            }
        }

        private void Cosy(Painter2D p, float w, float h)
        {
            // Many thin frames make one soft one.
            const int steps = 14;
            for (int i = 0; i < steps; i++)
            {
                float inset = h * .2f * wearing * i / steps, thick = h * .2f / steps + 1, breathe = Mathf.Sin(Time.time * 1.1f) * 4;
                p.strokeColor = With(Palette.Denim, .8f * wearing * Mathf.Pow(1 - (float)i / steps, 1.6f));
                p.lineWidth = thick + 1;
                float a = inset + thick / 2 + breathe, r = h * .22f;
                p.BeginPath();
                p.MoveTo(new Vector2(a + r, a)); p.ArcTo(new Vector2(w - a, a), new Vector2(w - a, h - a), r); p.ArcTo(new Vector2(w - a, h - a), new Vector2(a, h - a), r);
                p.ArcTo(new Vector2(a, h - a), new Vector2(a, a), r); p.ArcTo(new Vector2(a, a), new Vector2(w - a, a), r); p.ClosePath(); p.Stroke();
            }
        }

        private static void Lips(Painter2D p, Vector2 at, float size, float turn, float alpha)
        {
            Vector2 P(float x, float y) => at + new Vector2(x * Mathf.Cos(turn) - y * Mathf.Sin(turn), x * Mathf.Sin(turn) + y * Mathf.Cos(turn)) * size;
            p.fillColor = With(Palette.SodaRed, alpha);
            p.BeginPath();
            p.MoveTo(P(-1, 0)); p.BezierCurveTo(P(-.7f, -.25f), P(-.45f, -.55f), P(-.2f, -.52f)); p.BezierCurveTo(P(-.1f, -.5f), P(-.05f, -.42f), P(0, -.4f));
            p.BezierCurveTo(P(.05f, -.42f), P(.1f, -.5f), P(.2f, -.52f)); p.BezierCurveTo(P(.45f, -.55f), P(.7f, -.25f), P(1, 0));
            p.BezierCurveTo(P(.6f, -.1f), P(.3f, -.12f), P(0, -.06f)); p.BezierCurveTo(P(-.3f, -.12f), P(-.6f, -.1f), P(-1, 0)); p.Fill();
            p.BeginPath();
            p.MoveTo(P(-.92f, .06f)); p.BezierCurveTo(P(-.5f, .04f), P(-.25f, .08f), P(0, .07f)); p.BezierCurveTo(P(.25f, .08f), P(.5f, .04f), P(.92f, .06f));
            p.BezierCurveTo(P(.6f, .55f), P(.25f, .62f), P(0, .62f)); p.BezierCurveTo(P(-.25f, .62f), P(-.6f, .55f), P(-.92f, .06f)); p.Fill();
            // The lines that prove it was a real one.
            p.strokeColor = With(Palette.Paper, alpha * .35f);
            p.lineWidth = size * .025f;
            for (int i = -4; i <= 4; i++)
            {
                float x = i * .16f;
                p.BeginPath(); p.MoveTo(P(x, -.34f + Mathf.Abs(x) * .3f)); p.LineTo(P(x * .96f, -.13f)); p.Stroke();
                p.BeginPath(); p.MoveTo(P(x, .14f)); p.LineTo(P(x * .92f, .46f - Mathf.Abs(x) * .4f)); p.Stroke();
            }
        }
    }
}
