using System.Collections.Generic;

namespace Wayc.Rules
{
    public static partial class Lines
    {
        /// <summary>Instead of a greeting, when they have been standing there for a while.</summary>
        public static readonly string[] LongQueue =
        {
            "I was clean shaven when I joined this queue.", "We have elected a mayor back there.", "I've read all my books. And the sign.", "Somebody behind me has started knitting a roof.",
            "I came early. That was this morning.", "My sandwich was fresh when I got here.", "I know everybody in that queue now. I don't like them.", "Is it my turn? Really? I'm not ready.",
            "There are children back there who were born in this queue.", "I have a flight. I had a flight."
        };

        /// <summary>From somebody in the queue, when something has made their day.</summary>
        public static readonly string[] QueueLaughs = { "Do that again!", "I take it back. Worth the wait.", "Is this on the television?", "I nearly missed that. Like my flight.", "Best airport I've been to all day." };

        /// <summary>When they have seen it before.</summary>
        public static readonly string[] QueueBored = { "Yes, yes. We saw that one.", "That is the only trick there is.", "It was funny at ten o'clock.", "That's enough now." };

        /// <summary>When one more thing comes out of the same bag.</summary>
        public static readonly string[] QueueSighs = { "Every sock? Really? Every single sock?", "Some of us have a plane to catch.", "Now it is the labels. All of the labels.", "You could just ask what is in it!", "I've seen that bag more than my own family." };

        /// <summary>When the police have been there.</summary>
        public static readonly string[] QueueHushed = { "I didn't see anything.", "I like the queue. It's a good queue.", "Everybody stand up straight." };

        /// <summary>The loudspeaker, when somebody did not get to their flight because of the queue.</summary>
        public static readonly string[] Missed =
        {
            "A flight has left without one of its passengers. The passenger is in the queue at security. So is everybody else.",
            "Would security please look up. There are people behind that bag.",
            "The queue at security now has its own postcode. One of its residents has just missed a flight.",
            "We waved at the passenger in the queue as the aircraft left. They did not wave back.",
            "Another seat has flown alone. It is thanking security for the extra leg room.",
            "To the passenger who has just missed a flight: it was nothing personal. It was security.",
            "The end of the queue at security has reached gate 9B. Gate 9B has started boarding it.",
            "Flight PU 407 would like to know how many more it should wait for. We said none. It has left.",
            "Somebody in the queue has missed their flight, their connection and their sister's wedding. The cake was good.",
            "Security is being very thorough today. The sky is being very empty."
        };

        /// <summary>When a bit of something goes into the analyser.</summary>
        public static readonly string[] Sampled =
        {
            "You took the best bit.", "Do I get that piece back?", "It's allergic to machines.", "If it's good, can I have the recipe?", "I could have told you what it is. I'm not going to."
        };

        private static readonly Dictionary<Past, string[]> Returning = new Dictionary<Past, string[]>
        {
            [Past.Fine] = new[] { "Oh, it's you! I didn't know you worked here too.", "We have to stop meeting like this.", "New bag, same old face. Yours, I mean." },
            [Past.Binned] = new[] { "You. You still have something of mine.", "I know you. You're the one with the bin.", "I've bought a new one. Keep your hands off it." },
            [Past.Arrested] = new[] { "It was you! I spent a night in a cell because of you!", "I've written a song about you. It isn't nice.", "My lawyer has your picture on her wall." },
            [Past.Jailed] = new[] { "I'm out. I've changed. The bag has changed too.", "They let me go early. I was bad for the others.", "I still have the jumpsuit. It's very comfortable." },
            [Past.LetThrough] = new[] { "My favourite officer! Exactly as careful as last time, please.", "I was hoping it would be you.", "You're very good at this. Don't change anything." }
        };

        /// <summary>Somebody you have met before.</summary>
        public static string[] MetBefore(Past past) => Returning[past];

        /// <summary>From the lost property office, at the end of the world.</summary>
        public static readonly string[] Found =
        {
            "We believe that this one is yours. Please check it like any other.", "Your suitcase. It has been to fourteen airports, and nobody ever looked at the label.", "We found it. It was under everybody else's. Please, do your job."
        };
    }
}
