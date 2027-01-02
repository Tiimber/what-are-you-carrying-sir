namespace Wayc.EditorTools
{
    /// <summary>
    /// The career: which of the airports it goes to, in which order, and what is new at each. All the others can still be visited. To change the
    /// journey, change a line here and rebuild. Whoever is in the middle of it ends up about as far along as they were.
    /// </summary>
    public static partial class ContentBuilder
    {
        private sealed class Leg
        {
            public readonly string Airport, Letter;
            /// <summary>Of the machine. There is something new to learn at nearly every stop.</summary>
            public readonly int Level;
            public readonly int Passengers;
            /// <summary>Whether the machine breaks halfway, where the airport has a fault to offer. Never on a day with too much else that is new.</summary>
            public readonly bool Breaks;

            /// <param name="letter">What the boss says. Null is what has always been said about that airport.</param>
            public Leg(string airport, int level, string letter, int passengers = 20, bool breaks = false)
            {
                Airport = airport; Level = level; Letter = letter; Passengers = passengers; Breaks = breaks;
            }
        }

        private const int StopsPerRank = 2;

        // Through all of it, your own suitcase is one airport ahead of you.
        private static readonly Leg[] Route =
        {
            new Leg("MalmoPuruts", 1, "You start where everybody starts."),
            new Leg("LosAngeless", 1, "Your suitcase was not back by lunch. It is in Los Angeless. You are going to look for it anyway, so you may as well work there."),
            new Leg("CapeDown", 2, "Los Angeless sent your suitcase on, as it had no agent. It was last seen in Cape Down, below a mountain that is being laid for dinner."),
            new Leg("LondonHeathrough", 2, "Your suitcase has left Cape Down with a doggy bag. London has it now, or had it, and is terribly sorry in either case."),
            new Leg("NewYolk", 3, "London put your suitcase on a bus, and then the bus grew. New Yolk says that it is in a taxi. They always say that.", 25, true),
            new Leg("Sydknee", 3, "A suitcase like yours has been seen in Sydknee, in a fight with a koala. Please identify it from a distance."),
            new Leg("Paris", 4, "That was somebody else's suitcase. Yours is in Paris, where it has joined the strike. You are to talk to it.", 20, true),
            new Leg("Tokyo", 5, "Your suitcase gave in first, and was sent to Tokyo, where it arrived on time. That means that you are late."),
            new Leg("Havanap", 6, "Tokyo washed it, folded it and sent it to Havanap with a thank you note. Havanap has found the note.", 20, true),
            new Leg("LostSeoul", 7, "Your suitcase is in Lost Seoul, where a robot has tidied it away. The robot will not say where."),
            new Leg("Toronto", 8, "The robot has apologised, and so has Toronto, where your suitcase is now. Find out what for.", 25),
            new Leg("Zurich", 9, "Toronto let your suitcase go first. It reached Zurich at 06:00:00 exactly, and has been offered a permanent position."),
            new Leg("UlaanBarter", 10, "It resigned. It is now on a horse outside Ulaan-Barter, and the horse is faster than our van.", 20, true),
            new Leg("ElTooAlto", 11, "They traded it for a goat. The goat is yours. The suitcase is at four thousand metres, getting its breath back."),
            new Leg("McMurky", 11, "There is a place where all lost luggage ends up. We have never told anybody. It is the last airport there is. Dress well. Your warm clothes are in the suitcase.", 30)
        };
    }
}
