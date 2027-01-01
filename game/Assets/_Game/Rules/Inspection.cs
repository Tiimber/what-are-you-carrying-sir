using System;
using System.Collections.Generic;
using System.Linq;

namespace Wayc.Rules
{
    public sealed class InspectedItem
    {
        public ItemSpec Spec { get; }
        public Verdict Verdict { get; internal set; }
        public bool ScannedAlone { get; internal set; }
        /// <summary>What is on it, for things with a screen. Null for everything else.</summary>
        public DiskFile Disk { get; internal set; }
        /// <summary>What the label and the doctor's note say, where anybody cares. Null for everything else.</summary>
        public Medicine Medicine { get; internal set; }
        /// <summary>What has been hidden in it. Null when it is only what it looks like.</summary>
        public Threat? Hidden { get; internal set; }
        /// <summary>What kind of thing it is, counting what is stored on it, hidden in it and written about it.</summary>
        public Threat Threat => Medicine != null ? Medicine.Threat : Hidden.HasValue ? Hidden.Value : Disk != null && Disk.Everything.Any(f => f.IsPirated) ? Threat.Piracy : Spec.Threat;

        internal InspectedItem(ItemSpec spec) => Spec = spec;
    }

    public readonly struct Mistake
    {
        public readonly MistakeKind Kind;
        public readonly ItemSpec Item;
        public readonly Threat Threat;

        public Mistake(MistakeKind kind, InspectedItem item) { Kind = kind; Item = item.Spec; Threat = item.Threat; }
    }

    public sealed class InspectionResult
    {
        public int Points { get; }
        public IReadOnlyList<Mistake> Mistakes { get; }
        /// <summary>A weapon went on board. Nothing else that was done right counts after that.</summary>
        public bool WeaponMissed => Mistakes.Any(m => m.Kind == MistakeKind.LetThrough && m.Threat == Threat.Weapon);

        public InspectionResult(int points, IReadOnlyList<Mistake> mistakes) { Mistakes = mistakes; Points = WeaponMissed ? 0 : points; }
    }

    /// <summary>Everything one passenger brought, from the first scan until they walk away or are walked away.</summary>
    public sealed class Inspection
    {
        public const int PointsPerItem = 1000;

        private readonly List<InspectedItem> items = new List<InspectedItem>();

        public Protocol Protocol { get; }
        public IReadOnlyList<InspectedItem> Items => items;
        public bool PoliceCalled { get; private set; }
        public bool Finished { get; private set; }

        public Inspection(IEnumerable<ItemSpec> belongings, Protocol protocol)
        {
            Protocol = protocol;
            foreach (ItemSpec spec in belongings) items.Add(new InspectedItem(spec));
        }

        /// <summary>Puts something on an item with a screen.</summary>
        public void Store(InspectedItem item, DiskFile disk)
        {
            Check(item);
            item.Disk = disk;
        }

        public void Prescribe(InspectedItem item, Medicine medicine)
        {
            Check(item);
            if (Protocol.ChecksMedicine) item.Medicine = medicine;
        }

        public void Hide(InspectedItem item, Threat what)
        {
            Check(item);
            item.Hidden = what;
        }

        public bool IsForbidden(InspectedItem item) => Protocol.For(item.Threat) != Verdict.Ok;

        /// <summary>Changing your mind is fine until the bag leaves, except about the police.</summary>
        public void Judge(InspectedItem item, Verdict verdict)
        {
            Check(item);
            item.Verdict = verdict;
            if (verdict == Verdict.Police) PoliceCalled = true;
        }

        /// <summary>Sends an item back through the machine in a tray of its own. It still needs a verdict afterwards.</summary>
        public void SendToTray(InspectedItem item)
        {
            Check(item);
            item.ScannedAlone = true;
            item.Verdict = Verdict.Undecided;
        }

        public InspectionResult Finish()
        {
            if (Finished) throw new InvalidOperationException("This passenger has already left.");
            Finished = true;
            int points = 0;
            var mistakes = new List<Mistake>();
            foreach (InspectedItem item in items)
            {
                // Once the police take over, whatever was not judged is their problem.
                if (PoliceCalled && item.Verdict == Verdict.Undecided) continue;
                MistakeKind? mistake = Grade(item);
                if (mistake.HasValue) mistakes.Add(new Mistake(mistake.Value, item));
                else points += PointsPerItem;
            }
            return new InspectionResult(points, mistakes);
        }

        private MistakeKind? Grade(InspectedItem item)
        {
            Verdict verdict = item.Verdict == Verdict.Undecided ? Verdict.Ok : item.Verdict;
            Verdict correct = Protocol.For(item.Threat);
            if (verdict == correct)
                return verdict == Verdict.Ok && Protocol.LaptopsAlone && item.Spec.RequiresTray && !item.ScannedAlone ? MistakeKind.SkippedTray : (MistakeKind?)null;
            if (verdict == Verdict.Ok) return MistakeKind.LetThrough;
            if (verdict == Verdict.Police) return MistakeKind.FalseArrest;
            return correct == Verdict.Police ? MistakeKind.NotReported : MistakeKind.WrongConfiscation;
        }

        private void Check(InspectedItem item)
        {
            if (Finished) throw new InvalidOperationException("This passenger has already left.");
            if (PoliceCalled) throw new InvalidOperationException("The police have taken over.");
            if (!items.Contains(item)) throw new ArgumentException("That item belongs to someone else.", nameof(item));
        }
    }
}
