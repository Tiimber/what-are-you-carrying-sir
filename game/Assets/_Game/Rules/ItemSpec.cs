using System;

namespace Wayc.Rules
{
    /// <summary>The rules' view of an item type: how big it is and how it should be handled.</summary>
    public sealed class ItemSpec
    {
        public string Id { get; }
        public float Width { get; }
        public float Height { get; }
        public float Depth { get; }
        public Verdict Correct { get; }
        public Threat Threat { get; }
        public bool RequiresTray { get; }

        public ItemSpec(string id, float width, float height, float depth,
            Verdict correct = Verdict.Ok, Threat threat = Threat.None, bool requiresTray = false)
        {
            if (string.IsNullOrEmpty(id)) throw new ArgumentException("An item needs an id.", nameof(id));
            if (width <= 0 || height <= 0 || depth <= 0) throw new ArgumentException($"{id} needs a positive size.");
            if (correct == Verdict.Undecided) throw new ArgumentException($"{id} needs a correct verdict.");
            if (correct == Verdict.Ok != (threat == Threat.None))
                throw new ArgumentException($"{id}: prohibited items need a threat, and allowed items must not have one.");
            Id = id;
            Width = width;
            Height = height;
            Depth = depth;
            Correct = correct;
            Threat = threat;
            RequiresTray = requiresTray;
        }
    }
}
