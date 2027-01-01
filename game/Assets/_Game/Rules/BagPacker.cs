using System;
using System.Collections.Generic;
using System.Linq;

namespace Wayc.Rules
{
    /// <summary>Where an item lies in a bag. The origin is the middle of the bag's floor; Y is the item's underside.</summary>
    public readonly struct Placement
    {
        public readonly ItemSpec Item;
        public readonly float X, Y, Z, YawDegrees;
        /// <summary>The upright box the turned item takes up.</summary>
        public readonly float Width, Depth;

        public float Top => Y + Item.Height;

        public Placement(ItemSpec item, float x, float y, float z, float yawDegrees, float width, float depth)
        {
            Item = item; X = x; Y = y; Z = z; YawDegrees = yawDegrees; Width = width; Depth = depth;
        }

        public bool CoversSameFloorAs(in Placement other) =>
            Math.Abs(X - other.X) * 2 < Width + other.Width - 1e-4f && Math.Abs(Z - other.Z) * 2 < Depth + other.Depth - 1e-4f;
    }

    public sealed class PackedBag
    {
        public IReadOnlyList<Placement> Placements { get; }
        /// <summary>Items there was no room for. They stay at home; they are never silently half in the bag.</summary>
        public IReadOnlyList<ItemSpec> LeftOut { get; }

        public PackedBag(IReadOnlyList<Placement> placements, IReadOnlyList<ItemSpec> leftOut)
        {
            Placements = placements;
            LeftOut = leftOut;
        }
    }

    /// <summary>
    /// Packs a bag the way people do: big flat things first, then everything else dropped where it lands lowest.
    /// Needs no physics, so the same seed always gives the same bag.
    /// </summary>
    public static class BagPacker
    {
        private const int Attempts = 48, TidyAttempts = 48;
        private const float MaxTilt = 14f;

        /// <param name="important">What else goes in first, because the bag would mean something different without it.</param>
        public static PackedBag Pack(IEnumerable<ItemSpec> items, float width, float height, float depth, SeededRandom random, ICollection<ItemSpec> important = null)
        {
            var placed = new List<Placement>();
            var leftOut = new List<ItemSpec>();
            // OrderBy is stable, so equal sizes keep their rolled order.
            // Contraband goes in first: a bag that rolled a problem must contain it.
            foreach (ItemSpec item in items.OrderBy(i => i.Threat == Threat.None && (important == null || !important.Contains(i)) ? 1 : 0).ThenByDescending(i => i.Width * i.Depth))
            {
                if (TryPlace(item, placed, width, height, depth, random, out Placement placement)) placed.Add(placement);
                else leftOut.Add(item);
            }
            return new PackedBag(placed, leftOut);
        }

        private static bool TryPlace(ItemSpec item, List<Placement> placed, float width, float height, float depth,
            SeededRandom random, out Placement best)
        {
            best = default;
            bool found = false;
            for (int i = 0; i < Attempts + TidyAttempts; i++)
            {
                float yaw = 90f * random.Index(4) + random.Range(-MaxTilt, MaxTilt) * (i < Attempts ? 1 : .2f);
                double radians = yaw * Math.PI / 180.0;
                float cos = (float)Math.Abs(Math.Cos(radians)), sin = (float)Math.Abs(Math.Sin(radians));
                float w = item.Width * cos + item.Depth * sin;
                float d = item.Width * sin + item.Depth * cos;
                float x = random.Range(-1f, 1f), z = random.Range(-1f, 1f);
                // If it does not land low enough when dropped, push it into the sides like everybody does.
                if (i >= Attempts) { x = x < 0 ? -1 : 1; if (i % 2 == 0) z = z < 0 ? -1 : 1; }
                if (w > width || d > depth) continue;

                var candidate = new Placement(item, x * (width - w) / 2, 0, z * (depth - d) / 2, yaw, w, d);
                float floor = 0;
                foreach (Placement other in placed)
                    if (candidate.CoversSameFloorAs(other)) floor = Math.Max(floor, other.Top);
                if (floor + item.Height > height || (found && floor >= best.Y)) continue;

                best = new Placement(item, candidate.X, floor, candidate.Z, yaw, w, d);
                found = true;
            }
            return found;
        }
    }
}
