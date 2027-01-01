using System.Collections.Generic;

namespace Wayc.Rules
{
    public static partial class Lines
    {
        /// <summary>When you have squirted something on their clothes.</summary>
        public static readonly string[] Stained =
        {
            "That was white this morning!", "Are you going to wash that?", "It wasn't like that when I packed it.", "I'm meeting my in-laws in that!",
            "You did that. I saw you do that.", "I'd like that noted somewhere."
        };

        /// <summary>When it was there already.</summary>
        public static readonly string[] OldStain =
        {
            "That wasn't there before!", "What have you done to it?", "That's new. That's definitely new. Don't smell it.", "You'll be paying for that.", "It came like that. From you."
        };

        public static readonly string[] Soaked =
        {
            "I told you not to shake it. Didn't I? I thought it.", "It's in my ears.", "Well, now nobody is thirsty.", "That was the last one!", "Is that how you check all the drinks?"
        };

        public static readonly string[] Squirted =
        {
            "Hey! In the eye!", "I surrender.", "That's holy water. Now you've done it.", "I had just dried.", "You're supposed to say freeze first."
        };

        private static readonly Dictionary<string, string[]> Surprised = new Dictionary<string, string[]>
        {
            ["Flower"] = new[] { "I've been looking for that since 1994.", "She loves me. She loves me not. Put it back." },
            ["BoardingPass"] = new[] { "1987! I'm still waiting for that flight.", "So that's why they never let me on." },
            ["LoveLetter"] = new[] { "That's... that's for you. Don't read it now.", "I was going to post it. Then I saw you every Thursday." },
            ["Moth"] = new[] { "Oh, he's back.", "That's Maurice. He eats sweaters." },
            ["OtherTowel"] = new[] { "I've never seen that towel before. Or that hotel.", "They come in pairs. Like crimes." },
            ["ThirdSock"] = new[] { "There it is!", "A third one? That explains a lot, and nothing." },
            ["Sandcastle"] = new[] { "Careful, there are people living in it.", "It took me all week to build that." },
            ["Photo"] = new[] { "I can explain the photo.", "You were having such a good day. I wanted to remember it." },
            ["Foam"] = new[] { "It says to use a small amount.", "It does stop. Usually before Monday." },
            ["BankPhone"] = new[] { "It's the bank. They want it back.", "Don't answer. They count them." },
            ["Sneeze"] = new[] { "Bless you, Gerald.", "He's allergic to uniforms." },
            ["Tooth"] = new[] { "I wondered where that went.", "Keep it. Or give it to the fairy." },
            ["Coin"] = new[] { "That's from a country that doesn't exist any more.", "Keep it. It's worth less than the pocket." },
            ["Ticket"] = new[] { "It's a parking ticket. From a boat.", "I was hoping you wouldn't find that one." },
            ["Ladybird"] = new[] { "He was there when I bought it.", "He has no passport. Please be kind." }
        };

        /// <summary>When something turns up that nobody had packed.</summary>
        public static string[] Surprise(string id) => Surprised[id];

        public static IEnumerable<string> SurpriseIds => Surprised.Keys;
    }
}
