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

        /// <summary>Null for those whose papers say something else than a country.</summary>
        public Country Country { get; }
        public bool Woman { get; }
        /// <summary>From 0, who only answers when they must, to 1, who has told everybody in the queue. See <see cref="Talk"/>.</summary>
        public float Talkative { get; }
        /// <summary>What is usual.</summary>
        public const float Ordinary = .3f;

        public Person(string name, string nationality, string dateOfBirth, string idPhrase, Appearance appearance, IReadOnlyList<Book> books, Country country = null, bool woman = false,
            float talkative = Ordinary)
        {
            Country = country; Woman = woman; Talkative = Math.Max(0, Math.Min(1, talkative));
            Name = name; Nationality = nationality; DateOfBirth = dateOfBirth; IdPhrase = idPhrase;
            Appearance = appearance; Books = books;
        }

        /// <summary>Somebody from somewhere. Most are called what people are called there; some have parents with a sense of humour.</summary>
        public static Person Random(SeededRandom random)
        {
            string Pick(string[] from) => from[random.Index(from.Length)];
            Country country = Country.Random(random);
            bool woman = random.Chance(.5f);
            string name = random.Chance(JokeNames) ? Pick(woman ? HerJokes : HisJokes) : country.NameFor(random, woman);
            // All ages fly, and the young more often.
            int born = Math.Max(random.Index(63), random.Index(63)) + 1945;
            return new Person(name, country.Nationality, $"{born}-{random.Index(12) + 1:00}-{random.Index(28) + 1:00}",
                Pick(Phrases), Appearance.Random(random, country, woman, 2027 - born), Array.Empty<Book>(), country, woman,
                Ordinary + (country.Code == "USA" ? .35f : 0) + (random.Value() - .5f) * .5f);
        }

        private const float JokeNames = .12f;

        private static readonly string[] HerJokes =
        {
            "Carrie Onn", "Paige Turner", "Anna Conda", "Rhoda Runway", "Sue Tkess", "Di Layed", "Ella Vator", "Connie Vayer", "Winnie Dowseat", "Holly Day",
            "Tess Ting", "Anita Visa", "Sandy Shoes", "Bea Longings", "Meg A. Byte", "Claire Ance", "Dee Parture", "Ivana Goholm", "May Day", "Terri Mynal",
            "Penny Less", "Gail Force", "Sunny Spells", "Ida Claire", "Wanda Roff", "Mona Lott", "Faye Lure", "Joy Ryder", "Marsha Mellow", "Eileen Overr"
        };

        private static readonly string[] HisJokes =
        {
            "Terry Minal", "Gate Ehtien", "Bill Ding", "Otto Pilot", "Miles Away", "Justin Thyme", "Barry Cade", "Al Titude", "Lou Gage", "Jett Lagg",
            "Phil Aisle", "Wade Inline", "Stan Dby", "Cole Umbro", "Ray Scanner", "Hugh Jested", "Rob Ottic", "Walter Bottle", "Ben Delayed", "Art Gallery",
            "Chuck Inn", "Rollo Case", "Mark Down", "Skip Thequeue", "Woody Ply", "Pete Zahutt", "Russell Papers", "Noah Visa", "Dusty Rhodes", "Earl E. Bird"
        };

        private static readonly string[] Phrases =
        {
            "I packed it myself. Mostly.", "My other passport is a library card.", "I was told there would be snacks.",
            "This photo was taken before coffee.", "Window seat or nothing.", "I have been here since Tuesday.",
            "It is always my bag, isn't it?", "I once met a pilot.", "I am not a morning person. Or an evening person.",
            "I clap when the plane lands.", "Ask me about my cousin.", "It was like that when I got it.",
            "I read the safety card. Twice.", "My knees arrive before I do.", "I have a system for belts.", "I only brought the essentials, all of them.",
            "I have never won anything.", "The seat was like that.", "I am here for the sandwiches.", "I boarded group 9 and lived.",
            "Somebody is meeting me. I hope.", "I still have the receipt.", "I collect small soaps.", "I know a shortcut. It isn't.",
            "My bag has seen more than I have.", "I would like to speak to the sky.", "I was young when I joined this queue.", "Please don't wake me for the meal.",
            "I said aisle.", "I took the stairs once.", "The dog is staying with my sister.", "I water my neighbour's plants. Usually.",
            "I fold my maps wrong on purpose.", "My suitcase and I are taking a break.", "I always sit next to the baby.", "I wave at the ground crew. They know me.", "I have a loyalty card for a loyalty card.",
            "I ask for tomato juice. Only up there.", "I have been to the lounge. By accident.", "My ears will pop next week.", "I can sleep in any chair but mine.", "I bring my own fork.",
            "I am allergic to small talk. And nuts.", "The armrest is mine.", "I have read the terms and conditions.", "I packed for the wrong weather, both ways.", "My umbrella has seen Paris. I have not.",
            "I am older than this airport.", "I never learned to whistle.", "I know what the pilot said.", "The middle seat has a name. It is mine.", "I count the emergency exits. Then I count them again.",
            "I have one good story. Ask me.", "I keep my change in a sock.", "I was first in line. In 1998.", "I left the oven on, as a light.", "I travel for the pretzels.",
            "I have never seen the wing.", "I speak to my luggage.", "It was cheaper with two stops.", "My neighbour thinks I am a spy.", "I am only here to change shoes.",
            "I have a spare of everything but time.", "I own a boat. In theory.", "I like queues. They go somewhere.", "I do my own stunts.", "I was told to act natural.",
            "I brought a jumper. It is never enough.", "I have met my seat before.", "I still print my tickets.", "I am on my way home from a shortcut.", "Nobody has asked me about the weather yet."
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
