using System.Collections.Generic;

namespace Wayc.Rules
{
    /// <summary>What passengers say, and what the airport tells everybody. Mostly from the original phrase list.</summary>
    public static class Lines
    {
        public static readonly string[] Greeting =
        {
            "Hi.", "Hello.", "I hope everything is OK.", "Good morning.", "This is taking forever.",
            "What is taking so long?", "Airtight security.", "Here we go again."
        };

        public static readonly string[] Waiting =
        {
            "Come on!", "Can you please hurry up?", "I have a plane to catch.", "No need to check more, I'm clean.",
            "There's nothing hidden in my stuff.", "Why do you guys always go through my stuff?",
            "I would never bring anything dangerous.", "Will you be done anytime soon?", "Are you finished soon?"
        };

        public static readonly string[] Approved =
        {
            "Told you.", "Thank you!", "See? Harmless.", "Finally, some common sense.", "You have good taste.", "Eagle eyes!"
        };

        public static readonly string[] Tray =
        {
            "I didn't know that had to be separated.", "No one told me to put that in a tray.", "Oh, what else should be separated?",
            "Do you ever get tired of your job?", "Hope it doesn't explode due to radiation.",
            "With the extra dose of radiation, it might develop super powers.", "Should I put everything in a separate tray?",
            "Are you trying to make me miss my plane?", "Do you get paid extra for taking more time?", "Can I look at the X-ray of that one?"
        };

        public static readonly string[] Binned =
        {
            "I needed that!", "Hey, that's mine!", "Now I have to buy a new one.", "You can't do that!",
            "Are you going to keep that for yourself?", "That was a present for my partner!", "Do I get it back when I return?",
            "Why don't you just throw away my whole bag?", "Can I keep anything?", "Why aren't you looking for real criminals?",
            "I just bought that!", "Do you know how much that cost?"
        };

        public static readonly string[] Police =
        {
            "What did I do wrong?", "You are going to lose your job!", "I haven't done nothing!", "I have a license for that!",
            "No! Let me explain!", "Now I'm definitely missing my plane!", "You will hear from my lawyer!", "Am I going to jail?",
            "It's criminal to do something illegal!", "What you are doing is illegal!"
        };

        public static readonly string[] GoodbyeHappy = { "Have a nice day!", "That went well.", "Best checkpoint this week." };
        public static readonly string[] GoodbyeSour = { "This security is stupid.", "I start to not like you anymore.", "I'm reporting you!", "Never again. Until Thursday." };

        private static readonly string[] Consoles =
        {
            "Please don't press pause.", "I'm on the last boss. Have been since 2017.", "It's for work.", "Careful, I haven't saved.",
            "You can be player two.", "It's for my kids. I don't have any kids.", "Have you tried blowing in it?"
        };

        private static readonly Dictionary<string, string[]> Items = new Dictionary<string, string[]>
        {
            ["Shirt"] = new[] { "I cleaned it this morning.", "Watch out, it might be dirty.", "I don't think it will fit you.", "Want to try it on?", "Hey, it looks like yours!" },
            ["Slippers"] = new[] { "Do you think I have big feet?", "Those are my favourite pair.", "I hope they don't smell too much.", "What size do you have?" },
            ["Laptop"] = new[] { "Oh crap, did I forget to lock it?", "Did you just hack my computer?", "I use it to mine Bitcoin.", "Don't look in my picture folder!", "Don't take out the floppy disk.", "Can you install anti-virus software for me?" },
            ["PillBottle"] = new[] { "It's for my allergies.", "It's for my phobophobia.", "It's for my arithmophobia. I'm supposed to take 2 every 4 hours, but I take 3 1/2 every 5 hours instead.", "Just take a pill, and no being ill." },
            ["NailClippers"] = new[] { "My nails are way too long.", "I take care of myself.", "Careful. They clip." },
            ["SodaCan"] = new[] { "One needs to drink.", "Hydrate regularly.", "Thirsty?", "That's my favourite!" },
            ["GameConsole"] = Consoles, ["GameConsoleSlight"] = Consoles, ["BlameBoy"] = Consoles, ["DualScream"] = Consoles,
            ["Book"] = new[] { "I've read it at least 20 times.", "Don't spoil it, I haven't read it yet.", "I read everything by this author.", "I love how the main person did the thing with the other thing.", "Haven't you read it? It's great, everyone dies at the end." },
            ["ChefKnife"] = new[] { "I'm a chef.", "It's only for vegetables.", "Want me to make you a salad?", "It's not really sharp.", "I'm a nice person." },
            ["Pistol"] = new[] { "It's a cigarette lighter in the shape of a gun.", "It's not mine.", "Do you like it?", "It's broken.", "It's a water pistol." },
            ["WaterPistol"] = new[] { "It's not loaded.", "It's a toy.", "The safety is on.", "I have bigger ones at home." }
        };

        private static readonly string[] AnyItem = { "Is that really necessary?", "Nothing is wrong with that one.", "That one is not dangerous." };

        public static string[] About(ItemSpec item) => Items.TryGetValue(item.Id, out string[] lines) ? lines : AnyItem;

        public static readonly string[] Announcements =
        {
            "Welcome to {0}. We apologise in advance.",
            "This is an announcement to all passengers. Please don't leave your luggage unattended.",
            "To all passengers on flight PU 404: there is a small delay of 2 hours. Please buy some drinks and chillax while waiting.",
            "Personal announcement to Otto Pilot. Please go to gate 9B urgently. They cannot find the other one.",
            "The moving walkway is now a walkway.",
            "Would the owner of a grey suitcase please describe it in more detail."
        };

        /// <summary>What the loudspeaker says about something that got through, by how often it has happened.</summary>
        public static string Announcement(Threat threat, int severity)
        {
            string[] lines = threat switch
            {
                Threat.Weapon => new[]
                {
                    "Due to an oversight at security, please report anyone acting suspicious. More suspicious than usual.",
                    "Gate 7 has been evacuated to the information desk. The information desk has no further information.",
                    "Medical staff, please go to gate 7. Cleaning staff, please go to gate 7 after that."
                },
                Threat.Liquid => new[]
                {
                    "Someone has brought more than 100 millilitres past security. Please remain calm.",
                    "A second beverage has been reported. Row 12 is sticky.",
                    "The aircraft at gate 4 is now carbonated. Passengers are asked not to shake it."
                },
                Threat.Replica => new[]
                {
                    "The person with the water pistol is asked to stop. You know who you are.",
                    "The crew of flight PU 404 is wet. Boarding is delayed.",
                    "The captain has surrendered to a toy. All flights are cancelled until morale improves."
                },
                _ => new[]
                {
                    "Some substances were let through by mistake. Please be prepared for an additional check.",
                    "Would whoever is flying without an aircraft please come down.",
                    "The duty free shop is closed due to unexpected competition."
                }
            };
            return lines[System.Math.Clamp(severity, 1, lines.Length) - 1];
        }

        /// <summary>Everything that is said out loud, once each, with the airport's name filled in.</summary>
        public static IEnumerable<SpokenLine> Spoken(IEnumerable<string> airports)
        {
            var seen = new HashSet<string>();
            IEnumerable<SpokenLine> New(IEnumerable<string> texts, Tone tone)
            {
                foreach (string text in texts) if (seen.Add(text)) yield return new SpokenLine(text, tone);
            }
            var groups = new List<(IEnumerable<string>, Tone)>
            {
                (Greeting, Tone.Calm), (Waiting, Tone.Annoyed), (Approved, Tone.Cheerful), (Tray, Tone.Annoyed), (Binned, Tone.Upset),
                (Police, Tone.Upset), (GoodbyeHappy, Tone.Cheerful), (GoodbyeSour, Tone.Annoyed), (AnyItem, Tone.Calm)
            };
            foreach (string[] lines in Items.Values) groups.Add((lines, Tone.Calm));
            foreach (string airport in airports)
                foreach (string line in Announcements) groups.Add((new[] { string.Format(line, airport) }, Tone.Loudspeaker));
            foreach (Threat threat in System.Enum.GetValues(typeof(Threat)))
                for (int severity = 1; severity <= 3; severity++) groups.Add((new[] { Announcement(threat, severity) }, Tone.Loudspeaker));
            foreach ((IEnumerable<string> texts, Tone tone) in groups)
                foreach (SpokenLine line in New(texts, tone)) yield return line;
        }

        /// <summary>What the boss writes about mistakes nobody else needs to hear about.</summary>
        public static string Memo(MistakeKind kind) => kind switch
        {
            MistakeKind.WrongConfiscation => "You threw away something harmless. The complaint form is 14 pages.",
            MistakeKind.FalseArrest => "The police would like you to look up the word \"police\".",
            MistakeKind.NotReported => "Weapons go to the police, not in the bin. The bin has quit.",
            MistakeKind.SkippedTray => "Laptops are scanned alone. See protocol, page 3, the big letters.",
            _ => "Something got through."
        };
    }
}
