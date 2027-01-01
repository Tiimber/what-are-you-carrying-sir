using System;
using UnityEngine;

namespace Wayc.Game
{
    /// <summary>How flat things bend. The same sums make the folded shirt in the bag and the one being unfolded.</summary>
    public static class Bending
    {
        /// <summary>A line that cloth is folded along, backwards. Everything on the far side goes with it.</summary>
        [Serializable]
        public struct Fold
        {
            [Tooltip("A point on the line, seen from above.")]
            public Vector2 at;
            [Tooltip("Towards what is folded away.")]
            public Vector2 away;
            [Tooltip("How tightly. It has to leave room for the layers that are in between.")]
            public float radius;
            [Tooltip("When it is unfolded: from 0, first, to 1.")]
            public float starts, ends;

            public Fold(Vector2 at, Vector2 away, float radius, float starts, float ends)
            {
                this.at = at; this.away = away; this.radius = radius; this.starts = starts; this.ends = ends;
            }

            /// <param name="closed">1 is folded flat, 0 is not folded at all.</param>
            public Vector3 Bend(Vector3 p, float closed)
            {
                float along = (p.x - at.x) * away.x + (p.z - at.y) * away.y, angle = Mathf.PI * closed;
                if (along <= 0 || Mathf.Abs(angle) < 1e-4f) return p;
                // A wide curve at first, which tightens as the layers meet.
                float round = radius + (1 - closed) * .25f, curve = Mathf.Min(along, round * angle), turned = curve / round, rest = along - curve;
                float reach = (round + p.y) * Mathf.Sin(turned) + rest * Mathf.Cos(turned) - along;
                return new Vector3(p.x + away.x * reach, (round + p.y) * Mathf.Cos(turned) - round - rest * Mathf.Sin(turned), p.z + away.y * reach);
            }
        }

        /// <param name="open">0 is folded, 1 is unfolded.</param>
        public static Vector3 Unfold(Vector3 p, Fold[] folds, float open)
        {
            foreach (Fold fold in folds) p = fold.Bend(p, 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(fold.starts, fold.ends, open)));
            return p;
        }

        /// <summary>A page that is hinged at x = 0 and lies along x.</summary>
        /// <param name="angle">Of the page where it is held, in radians. Half a turn is turned over.</param>
        /// <param name="curl">How much further the free edge has come than the hinge.</param>
        public static Vector3 Curl(Vector3 p, float angle, float curl, float width)
        {
            float bend = curl / width, at = angle + bend * p.x;
            Vector2 middle = Mathf.Abs(bend) < 1e-3f ? new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * p.x
                : new Vector2(Mathf.Sin(at) - Mathf.Sin(angle), Mathf.Cos(angle) - Mathf.Cos(at)) / bend;
            return new Vector3(middle.x - Mathf.Sin(at) * p.y, middle.y + Mathf.Cos(at) * p.y, p.z);
        }
    }
}
