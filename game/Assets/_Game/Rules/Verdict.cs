namespace Wayc.Rules
{
    /// <summary>What the officer decided about an item. Undecided items count as Ok when the bag leaves.</summary>
    public enum Verdict { Undecided, Ok, Bin, Police }

    /// <summary>What kind of thing an item is. Whether that is a problem is up to the Protocol. Add new kinds last.</summary>
    public enum Threat { None, Liquid, Replica, Drugs, Weapon, Piracy, Food, Dummy, Undocumented, Forged, Cash, Animal }

    /// <summary>How well a passenger was handled, from by the book to what the book is there to prevent.</summary>
    public enum Grade { A, B, C, D, F }

    public enum MistakeKind
    {
        /// <summary>A prohibited item reached the gates.</summary>
        LetThrough,
        /// <summary>Something that called for the police was only thrown away.</summary>
        NotReported,
        /// <summary>A harmless item was thrown away.</summary>
        WrongConfiscation,
        /// <summary>The police were called on someone who did not deserve it.</summary>
        FalseArrest,
        /// <summary>An item that must be scanned on its own never was.</summary>
        SkippedTray
    }
}
