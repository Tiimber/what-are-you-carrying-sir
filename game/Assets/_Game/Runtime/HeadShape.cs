using System;
using UnityEngine;
using Wayc.Rules;

namespace Wayc.Game
{
    /// <summary>
    /// The surface of a head. Positions on it are given as height, from -1 at the chin to 1 at the crown, and angle,
    /// from 0 at the nose to plus or minus pi at the back. Hair, beards and hats are the same surface, pushed out.
    /// </summary>
    public sealed class HeadShape
    {
        public const float Height = 1.7f;
        private const int Rows = 44, Columns = 56;
        private readonly Appearance look;

        public HeadShape(Appearance look) => this.look = look;

        public Vector3 Point(float height, float angle, float outward = 0)
        {
            float width = Width(height), depth = Depth(height);
            var point = new Vector3(width * Mathf.Sin(angle), height * Height * (height < 0 ? look.chinLength : 1), -depth * Mathf.Cos(angle));
            var normal = new Vector3(point.x / 1.82f, point.y / 2.9f, point.z / 2.1f).normalized;
            return point + normal * outward;
        }

        /// <summary>The point on the front of the face at x and y.</summary>
        public Vector3 Front(float x, float y, float outward = 0)
        {
            float height = Mathf.Clamp(y / Height / (y < 0 ? look.chinLength : 1), -.97f, .97f);
            return Point(height, Mathf.Asin(Mathf.Clamp(x / Width(height), -.95f, .95f)), outward);
        }

        private static float Round(float height) => Mathf.Pow(Mathf.Max(0, 1 - Mathf.Pow(Mathf.Abs(height), 2.5f)), .4f);

        private float Width(float height)
        {
            float jaw = height < 0 ? Mathf.Lerp(1, .88f * look.jawWidth, Mathf.SmoothStep(0, 1, -height * 1.25f)) : 1;
            return Mathf.Max(1e-4f, 1.35f * look.headWidth * Round(height) * jaw);
        }

        private static float Depth(float height) => 1.45f * Round(height) * (height < 0 ? Mathf.Lerp(1, .94f, -height) : 1);

        /// <summary>The whole surface, moved outwards by a thickness. Where that is negative it hides under the skin.</summary>
        public Mesh Build(Func<float, float, float> thickness = null)
        {
            var vertices = new Vector3[(Rows + 1) * Columns];
            var triangles = new int[Rows * Columns * 6];
            for (int row = 0, v = 0, t = 0; row <= Rows; row++)
                for (int column = 0; column < Columns; column++, v++)
                {
                    float height = Mathf.Sin(Mathf.PI * ((float)row / Rows - .5f));
                    float angle = 2 * Mathf.PI * column / Columns - Mathf.PI;
                    vertices[v] = Point(height, angle, thickness == null ? 0 : Mathf.Max(-.06f, thickness(height, angle)));
                    if (row == Rows) continue;
                    int next = row * Columns + (column + 1) % Columns;
                    triangles[t++] = v; triangles[t++] = v + Columns; triangles[t++] = next;
                    triangles[t++] = next; triangles[t++] = v + Columns; triangles[t++] = next + Columns;
                }
            var mesh = new Mesh { vertices = vertices, triangles = triangles };
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        /// <summary>How thick the hair is at a spot, or null for none at all.</summary>
        public static Func<float, float, float> Hair(HairStyle style)
        {
            if (style == HairStyle.Bald) return null;
            bool hangs = style is HairStyle.Bob or HairStyle.Long or HairStyle.Wavy;
            return (height, angle) =>
            {
                float side = Mathf.Abs(angle);
                float front = style == HairStyle.Receding ? Mathf.Lerp(.98f, .7f, Mathf.InverseLerp(0, .8f, Mathf.Abs(side - .1f)))
                    : style == HairStyle.Fringe ? .43f + .13f * Mathf.Sin(angle * 1.6f + .5f)
                    : style == HairStyle.SidePart ? .58f + .1f * Mathf.Sin(angle) : style == HairStyle.Bob ? .42f : hangs ? .56f + .12f * Mathf.Sin(angle + .3f) : .6f;
                float back = style switch { HairStyle.Bob => -.75f, HairStyle.Long or HairStyle.Wavy => -.95f, HairStyle.Afro => -.55f, _ => -.4f };
                float line = side < .8f ? front : side < 1.25f ? Mathf.Lerp(front, hangs ? back : .02f, Mathf.SmoothStep(0, 1, (side - .8f) / .45f))
                    : side < 1.9f ? Mathf.Lerp(hangs ? back : .02f, back, (side - 1.25f) / .65f) : back;
                float thick = style switch
                {
                    HairStyle.Buzz => .05f,
                    HairStyle.Quiff => .13f + .24f * Mathf.Clamp01(1.3f - side) * Mathf.Clamp01((height - .5f) * 3) * Mathf.Clamp01((1 - height) * 9),
                    HairStyle.SidePart => .16f + .16f * Mathf.Clamp01(height) * (1 + Mathf.Sin(angle)) / 2,
                    HairStyle.Fringe => .2f + .12f * Mathf.Clamp01(height) * (1 - .5f * Mathf.Sin(angle)),
                    HairStyle.Curly => .34f + .1f * Mathf.Sin(angle * 9) * Mathf.Sin(height * 13),
                    HairStyle.Bob => .3f, HairStyle.Long => .24f, HairStyle.Wavy => .3f + .05f * Mathf.Sin(height * 11 + angle * 2),
                    HairStyle.Afro => .78f + .03f * Mathf.Sin(angle * 11) * Mathf.Sin(height * 17),
                    HairStyle.Receding => .09f,
                    _ => .15f
                };
                return Mathf.Min(thick, (height - line) * (style == HairStyle.Buzz ? 1.2f : 2.2f));
            };
        }

        public static Func<float, float, float> Beard(BeardStyle style)
        {
            if (style == BeardStyle.None) return null;
            return (height, angle) =>
            {
                float side = Mathf.Abs(angle);
                float moustache = .11f - 1.1f * Mathf.Max(Mathf.Abs(height + .33f) - .035f, 0) - .5f * Mathf.Max(side - .3f, 0);
                if (style == BeardStyle.Moustache) return moustache + .04f;
                float reach = style == BeardStyle.Goatee ? .42f : 1.42f;
                // Lower at the cheeks, up along the jaw towards the ears.
                float top = style == BeardStyle.Goatee ? -.56f : Mathf.Lerp(-.3f, .02f, Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.35f, 1.25f, side)));
                float chin = Mathf.Min((top - height) * 1.1f, (reach - side) * .9f);
                float thick = style == BeardStyle.Stubble ? .022f : style == BeardStyle.Goatee ? .16f : .15f;
                return Mathf.Min(thick, Mathf.Max(chin, moustache));
            };
        }
    }
}
