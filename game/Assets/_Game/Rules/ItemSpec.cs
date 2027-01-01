using System;

namespace Wayc.Rules
{
    /// <summary>The rules' view of an item type: how big it is and what kind of thing it is.</summary>
    public sealed class ItemSpec
    {
        public string Id { get; }
        public float Width { get; }
        public float Height { get; }
        public float Depth { get; }
        public Threat Threat { get; }
        public bool RequiresTray { get; }
        /// <summary>Worn on the head, by those who are scanned as well.</summary>
        public bool IsHat { get; }

        public ItemSpec(string id, float width, float height, float depth,
            Threat threat = Threat.None, bool requiresTray = false, bool isHat = false)
        {
            if (string.IsNullOrEmpty(id)) throw new ArgumentException("An item needs an id.", nameof(id));
            if (width <= 0 || height <= 0 || depth <= 0) throw new ArgumentException($"{id} needs a positive size.");
            Id = id;
            Width = width;
            Height = height;
            Depth = depth;
            Threat = threat;
            RequiresTray = requiresTray;
            IsHat = isHat;
        }
    }
}
