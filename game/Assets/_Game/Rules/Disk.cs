using System.Collections.Generic;
using System.Linq;

namespace Wayc.Rules
{
    public enum FileKind { Folder, Film, Text, Photo }

    public sealed class DiskFile
    {
        public string Name { get; }
        public FileKind Kind { get; }
        /// <summary>What it says inside, or what the photo shows.</summary>
        public string Text { get; }
        public bool IsPirated { get; }
        public IReadOnlyList<DiskFile> Files { get; }

        public DiskFile(string name, FileKind kind, string text = null, bool pirated = false) { Name = name; Kind = kind; Text = text; IsPirated = pirated; Files = new DiskFile[0]; }
        public DiskFile(string name, params DiskFile[] files) { Name = name; Kind = FileKind.Folder; Files = files; }

        public IEnumerable<DiskFile> Everything => Files.SelectMany(f => f.Everything).Prepend(this);
    }

    /// <summary>Fills somebody's laptop with what they think nobody will ever see.</summary>
    public static class Disk
    {
        public static readonly string[] Pirated =
        {
            "Die.Very.Hard.5.SCREENER.avi", "The.Godmother.FROM.PIRATESITE.avi", "Scary.Otter.ILLEGAL.CAM.avi",
            "Loading.Public.Ryan.TELESYNC.avi", "THE.LEON.KING.HDRip.avi", "Forward.to.the.Past.CAM.avi"
        };

        private static readonly string[] Home =
        {
            "Little Nelson turns 3", "Me at the concert, mostly thumbs", "Mr. Brown eats waffles", "The boat ride home, Friday 13th",
            "My divorce, the aftermath", "My beautiful car", "Die Very Hard (bought, with receipt)", "The cat, 4 hours"
        };

        private static readonly (string, string)[] Letters =
        {
            ("Complaint", "To whom it may concern.\n\nThis is my ninth letter about the armrest in seat 23B. I was there first.\n\n(Page 1 of 86)"),
            ("Resignation, draft 14", "Dear boss,\n\nI quit.\n\nPS. Not until after the summer party."),
            ("Passwords", "Bank: password\nMail: password1\nThis computer: it did not ask."),
            ("My novel", "Chapter 1\n\nIt was a dark and stormy queue.\n\nChapter 2\n\n(to be written)"),
            ("Packing list", "Shirts: 2\nSocks: yes\nLaptop: this one\nThe thing: do NOT write down the thing"),
            ("Speech for wedding", "I have known the groom since the taxi here.")
        };

        private static readonly (string, string)[] Photos =
        {
            ("IMG 0001", "My thumb."), ("IMG 0002", "My thumb, but at the beach."), ("IMG 0417", "The wing of the plane. There are 416 more."),
            ("IMG 0988", "Lunch."), ("IMG 0989", "The same lunch, from above."), ("IMG 1204", "Somebody else's dog.")
        };

        public static DiskFile Create(SeededRandom random, bool pirated)
        {
            List<T> Some<T>(IEnumerable<T> from, int count)
            {
                var pile = from.ToList();
                while (pile.Count > count) pile.RemoveAt(random.Index(pile.Count));
                return pile;
            }
            List<DiskFile> loot = pirated ? Some(Pirated, 3).Select(n => new DiskFile(n, FileKind.Film, pirated: true)).ToList() : new List<DiskFile>();
            // Either they never thought about it, or they thought about it a little too much.
            bool careless = random.Chance(.5f);
            List<DiskFile> films = Some(Home, 3).Select(n => new DiskFile(n, FileKind.Film)).ToList();
            if (careless) films.AddRange(loot);
            DiskFile boring = careless || !pirated
                ? new DiskFile("Really boring", new DiskFile("Tax 2009", FileKind.Text, "It really is boring. What did you expect?"))
                : new DiskFile("Really boring", loot.ToArray());
            List<DiskFile> letters = Some(Letters, 3).Select(l => new DiskFile(l.Item1, FileKind.Text, l.Item2)).ToList();
            letters.Add(new DiskFile("Tax returns", boring));
            return new DiskFile("Desktop",
                new DiskFile("Films", films.ToArray()),
                new DiskFile("Documents", letters.ToArray()),
                new DiskFile("Photos", Some(Photos, 4).Select(p => new DiskFile(p.Item1, FileKind.Photo, p.Item2)).ToArray()),
                new DiskFile("Do not open", new DiskFile("I knew it", FileKind.Text, "I knew you would.\n\nThere is nothing here. But now we both know what kind of person you are.")));
        }
    }
}
