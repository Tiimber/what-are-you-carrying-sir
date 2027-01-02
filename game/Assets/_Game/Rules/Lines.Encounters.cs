namespace Wayc.Rules
{
    public static partial class Lines
    {
        /// <summary>The first of two.</summary>
        public static readonly string[] Couple = { "We're two, but not at once.", "My better half is right behind me. Be nicer to them.", "We always split things evenly. It's in the vows." };

        /// <summary>The second of them.</summary>
        public static readonly string[] Partner = { "I'm with the one before me. We share everything.", "Did that one behave? We're together.", "Same address, same holiday, different suitcase." };

        /// <summary>The second of them, when the first has not come any further.</summary>
        public static readonly string[] Abandoned = { "Where did you put my better half?", "I've never seen that person before. We've been married for nine years.", "Does this mean that I get the window seat?" };

        /// <summary>About something that was in the officer's bin a moment ago.</summary>
        public static readonly string[] FromTheBin = { "Look what I found in the bin over there! Somebody had just thrown it away.", "It was free. It was in that bin.", "You wouldn't believe what people throw away here." };

        /// <summary>Somebody who is proud of their packing.</summary>
        public static readonly string[] Perfect = { "You'll enjoy this one. It's in alphabetical order.", "I've packed by weight, colour and mood. Go on, have a look.", "I read the rules. All of them. I made a folder." };

        public static readonly string[] PerfectIgnored = { "You didn't even open it? I ironed the socks!", "Three evenings. Three evenings, and not one look.", "So anybody can just walk through? After all that folding?" };

        public static readonly string[] PerfectSeen = { "Did you see the corners? Everybody forgets the corners.", "Finally, somebody who understands luggage.", "You may take a picture, if you like." };

        /// <summary>A bag that has no owner with it.</summary>
        public static readonly string[] Halfway = { "This one is going on. Whoever owns it can't keep hold of it.", "Lost luggage, on its way to be lost somewhere else." };

        public const string YourSuitcase = "That is your suitcase. Staff may not claim luggage from the belt. It is in the handbook, which is in the suitcase. Treat it like any other bag.";
        /// <summary>It was not there in the middle of the journey, and somebody who works here would have noticed.</summary>
        public const string ToppedUp = "That is your suitcase again. Lost property is sorry about the delay, and has given you a new bottle of shampoo. Check it like any other bag.";
        public const string SuitcaseGone = "Your suitcase has left for the next airport. Nobody else here could have sent it on so correctly. So that is that.";
    }
}
