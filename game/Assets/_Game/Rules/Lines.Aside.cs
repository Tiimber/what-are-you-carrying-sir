namespace Wayc.Rules
{
    public static partial class Lines
    {
        /// <summary>When somebody is asked to wait beside the belt.</summary>
        public static readonly string[] SteppedAside = { "Aside? I've just got to the front!", "Is this the naughty corner?", "Fine. I'll stand here and look guilty.", "Will you remember me?" };

        /// <summary>While they stand there.</summary>
        public static readonly string[] Aside =
        {
            "I'm still here, you know.", "That one didn't have to stand here.", "I've counted the ceiling tiles. Twice.", "People are looking at me.", "My foot has fallen asleep. It's the lucky one.",
            "Is there a chair in this corner?", "I used to have a flight."
        };

        /// <summary>When the machine has made up its mind and nobody has come for them.</summary>
        public static readonly string[] AsideDone = { "It went beep. What does beep mean?", "The machine is finished. Are you?", "Hello? It knows now. You could ask it." };

        public static readonly string[] CalledBack = { "Oh, you do remember me.", "Finally. I've grown a little.", "Where were we? Ah yes. My underwear." };

        /// <summary>On the way to the other room.</summary>
        public static readonly string[] SentAway = { "Another room? Has it got a window?", "I've done nothing! Recently.", "Can I bring my sandwich?", "Is this because of the thing with the shoes?" };

        /// <summary>On the way back from it.</summary>
        public static readonly string[] Storming =
        {
            "Nothing! They found nothing! Do you know where they looked?", "I want your name! And his name! And my belt!", "They were very polite, and I have never been so insulted!",
            "I'm going to stand here until somebody says sorry!", "I've written to the airport. I'm writing again right now."
        };

        /// <summary>The officer from the other room, who has been interrupted.</summary>
        public static readonly string[] ToldOff =
        {
            "A word. That was a person with a toothbrush. We do not need more toothbrushes.", "Was that a joke? We have a form for jokes. Please fill it in.", "I had just poured my coffee. I want you to think about that.",
            "We have one chair in there. Please only send us people who deserve it.", "Look at the bag first. Then at us. In that order."
        };

        /// <summary>The loudspeaker, when somebody was right about somebody.</summary>
        public static readonly string[] Kept =
        {
            "The other room would like to thank security. They have needed somebody to talk to.", "A passenger has decided to stay with us for a little longer.", "One seat is available on the next flight. The owner has made other plans."
        };
    }
}
