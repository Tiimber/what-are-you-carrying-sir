using System;
using System.Collections.Generic;

namespace Wayc.Rules
{
    [Serializable]
    public struct Book
    {
        public string title, author;
        public Book(string title, string author) { this.title = title; this.author = author; }
    }

    /// <summary>What the passport says, what the face looks like and what they read.</summary>
    public sealed class Person
    {
        public string Name { get; }
        public string Nationality { get; }
        public string DateOfBirth { get; }
        /// <summary>Every passport has one. Nobody at the passport office remembers why.</summary>
        public string IdPhrase { get; }
        public Appearance Appearance { get; }
        public IReadOnlyList<Book> Books { get; }

        public Person(string name, string nationality, string dateOfBirth, string idPhrase, Appearance appearance, IReadOnlyList<Book> books)
        {
            Name = name; Nationality = nationality; DateOfBirth = dateOfBirth; IdPhrase = idPhrase;
            Appearance = appearance; Books = books;
        }

        public static Person Random(SeededRandom random)
        {
            string Pick(string[] from) => from[random.Index(from.Length)];
            return new Person(Pick(Names), Pick(Nationalities),
                $"{random.Index(60) + 1945}-{random.Index(12) + 1:00}-{random.Index(28) + 1:00}",
                Pick(Phrases), Appearance.Random(random), Array.Empty<Book>());
        }

        private static readonly string[] Names =
        {
            "Terry Minal", "Gate Ehtien", "Carrie Onn", "Paige Turner", "Bill Ding", "Otto Pilot", "Anna Conda", "Miles Away",
            "Justin Thyme", "Barry Cade", "Rhoda Runway", "Al Titude", "Lou Gage", "Sue Tkess", "Di Layed", "Ella Vator",
            "Jett Lagg", "Connie Vayer", "Phil Aisle", "Winnie Dowseat", "Wade Inline", "Stan Dby", "Holly Day", "Cole Umbro"
        };

        private static readonly string[] Nationalities =
        {
            "Skåning", "Stockholmer, sadly", "Mostly Danish", "European-ish", "Business class", "Transit zone",
            "Undecided", "Ask my mother", "Pending", "Citizen of row 34", "Duty free", "Swedish, but cheerful"
        };

        private static readonly string[] Phrases =
        {
            "I packed it myself. Mostly.", "My other passport is a library card.", "I was told there would be snacks.",
            "This photo was taken before coffee.", "Window seat or nothing.", "I have been here since Tuesday.",
            "It is always my bag, isn't it?", "I once met a pilot.", "I am not a morning person. Or an evening person.",
            "I clap when the plane lands.", "Ask me about my cousin.", "It was like that when I got it."
        };
    }

    /// <summary>Hands out books to pack: a passenger's own first, then whatever the airport kiosk sells.</summary>
    public sealed class BookPile
    {
        private readonly List<Book> own, generic;
        private readonly SeededRandom random;

        public BookPile(IEnumerable<Book> own, IEnumerable<Book> generic, SeededRandom random)
        {
            this.own = new List<Book>(own);
            this.generic = new List<Book>(generic);
            this.random = random;
        }

        public Book Take()
        {
            List<Book> pile = own.Count > 0 ? own : generic;
            if (pile.Count == 0) return new Book("Untitled", "Anonymous");
            int index = random.Index(pile.Count);
            Book book = pile[index];
            pile.RemoveAt(index);
            return book;
        }
    }
}
