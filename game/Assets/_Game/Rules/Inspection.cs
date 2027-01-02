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
        /// <summary>A weapon on board is the worst there is, and then a false arrest. Everything else is 1.</summary>
        public int Trouble => Kind == MistakeKind.LetThrough && Threat == Threat.Weapon ? 3 : Kind == MistakeKind.FalseArrest ? 2 : 1;

        public Mistake(MistakeKind kind, InspectedItem item) { Kind = kind; Item = item.Spec; Threat = item.Threat; }
    }

    public sealed class InspectionResult
    {
        public IReadOnlyList<Mistake> Mistakes { get; }
        public int Trouble => Mistakes.Sum(m => m.Trouble);
        /// <summary>After something really bad, nothing else that was done right counts.</summary>
        public Grade Grade => Mistakes.Any(m => m.Trouble > 1) ? Grade.F : (Grade)Math.Min(Mistakes.Count, (int)Grade.D);

        public InspectionResult(IReadOnlyList<Mistake> mistakes) => Mistakes = mistakes;
    }

    /// <summary>Everything one passenger brought, from the first scan until they walk away or are walked away.</summary>
    public sealed class Inspection
    {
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

        /// <summary>Somebody else has gone through all of it, and keeps whatever the police should have. Nobody may be handed over for nothing.</summary>
        public void HandOver()
        {
            InspectedItem[] wanted = items.Where(i => Protocol.For(i.Threat) == Verdict.Police).ToArray();
            if (wanted.Length == 0) throw new InvalidOperationException("There is nothing here for the police.");
            Check(wanted[0]);
            foreach (InspectedItem item in wanted) item.Verdict = Verdict.Police;
            PoliceCalled = true;
        }

        public InspectionResult Finish()
        {
            if (Finished) throw new InvalidOperationException("This passenger has already left.");
            Finished = true;
            var mistakes = new List<Mistake>();
            foreach (InspectedItem item in items)
            {
                // Once the police take over, they go through all of it again. Nothing else in the bag matters, however it was judged.
                if (PoliceCalled && item.Verdict != Verdict.Police) continue;
                MistakeKind? mistake = MistakeWith(item);
                if (mistake.HasValue) mistakes.Add(new Mistake(mistake.Value, item));
            }
            return new InspectionResult(mistakes);
        }

        private MistakeKind? MistakeWith(InspectedItem item)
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
