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

        /// <summary>When somebody looks through their files.</summary>
        public static readonly string[] Snooping =
        {
            "Hey, that's private!", "You won't find anything. It's well hidden. I mean, there's nothing.", "Not that folder!",
            "My password is \"password\". Don't tell anyone.", "Those are my files. Mostly."
        };

        public static readonly string[] Caught =
        {
            "That's a backup. Of a friend's copy.", "I only downloaded it to see if it was illegal.", "It came with the computer.", "I was going to buy it afterwards. If it was good."
        };

        public static readonly string[] Crashed =
        {
            "It was working when I packed it.", "You said yes to him? Nobody says yes to him!", "I had 46 tabs open.", "Don't worry, it does that when somebody looks at it.", "That's work's computer. Leave it. I'm on holiday."
        };

        public static readonly string[] AppDeleted =
        {
            "No! Not that one!", "Nine years of progress!", "My mother was in that app!", "You can undo that, right?", "I paid for that one! No, I didn't. But still!"
        };

        /// <summary>When something from a pocket has to be handed over.</summary>
        public static readonly string[] Pocketed =
        {
            "Oh, that. That's been there since the wedding.", "I forgot I had pockets.", "How did you know?", "That's not mine. These aren't my trousers.", "Can I keep the fluff?"
        };

        /// <summary>When the machine has peeled everything off the picture.</summary>
        public static readonly string[] Peeled =
        {
            "I felt that.", "There's nothing left. Are you happy now?", "Could you put it back in the same order?", "My mother peels oranges slower than that."
        };

        /// <summary>When the picture of the bag has been spun around.</summary>
        public static readonly string[] Dizzy =
        {
            "Is my bag all right? It looks pale.", "It gets sick on carousels as well.", "You've spun it. Now it won't know which way up is."
        };

        /// <summary>When you lose at their game.</summary>
        public static readonly string[] GameLost =
        {
            "That was my last life!", "I had a streak of 412 days.", "You're supposed to jump.", "My nephew is better at this. He's a dog.", "Can I have it back before you do that again?"
        };

        public static readonly string[] Photographed =
        {
            "Not from below!", "I wasn't ready.", "I want to approve that one.", "Is that for the passport?", "Delete it. No, wait. Send it to me."
        };

        private static readonly Dictionary<string, string[]> InUse = new Dictionary<string, string[]>
        {
            ["HairDryer"] = new[] { "Could you do the back as well?", "That's the cold setting. It only has the cold setting.", "It works without a plug. I don't ask questions." },
            ["Headphones"] = new[] { "That's my own band. We've split up.", "It only knows one song.", "Louder. They can't hear it in the queue." },
            ["AlarmClock"] = new[] { "Five more minutes.", "It does that. It's never been right.", "Don't press snooze. It takes it personally." },
            ["TeddyBear"] = new[] { "He doesn't like that.", "Gently! He's older than you.", "That squeak is new." },
            ["PillBottle"] = new[] { "Shaken, not stirred.", "Now they're all awake.", "I'd counted those." },
            ["BlisterPills"] = new[] { "There should be ten. There are never ten.", "Take one. You look like you need it.", "The missing one was for the taxi." },
            ["SnowGlobe"] = new[] { "It's snowing at gate 9B again.", "Now it's delayed.", "Careful, there are people in there. Small ones." },
            ["PuzzleCube"] = new[] { "I was one move from finished!", "Nineteen years. Nineteen years!", "Put it back exactly the way it wasn't." },
            ["PowerBank"] = new[] { "It says full. It's an optimist.", "It charges my phone. Well, one per cent of it.", "It needs its own charger." },
            ["Book"] = new[] { "Don't lose my page!", "It gets better after page 600.", "Read it aloud. Do the voices." },
            ["HollowBook"] = new[] { "That's a very thick bookmark.", "I haven't got to that chapter yet.", "It's flour. It says so. Sort of." }
        };

        /// <summary>When something of theirs is switched on, shaken or opened. Null if they have nothing to say about it.</summary>
        public static string[] Using(ItemSpec item) => InUse.TryGetValue(item.Id, out string[] lines) ? lines : null;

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
            ["LaptopPanes"] = new[] { "It's from work. I had no say in it.", "Don't say yes to the paperclip.", "It's been updating since Easter.", "It gets warm. I use it for toast." },
            ["LaptopDummy"] = new[] { "It's only sleeping.", "The battery ran out. In 2011.", "It's heavy because of all the files.", "Please don't shake it. I mean, shake it, why would I care?" },
            ["PotPlant"] = new[] { "His name is Gerald.", "He needs a window seat.", "He's plastic. Please don't water him.", "We've been through a lot together." },
            ["PillBottle"] = new[] { "It's for my allergies.", "It's for my phobophobia.", "It's for my arithmophobia. I'm supposed to take 2 every 4 hours, but I take 3 1/2 every 5 hours instead.", "Just take a pill, and no being ill." },
            ["NailClippers"] = new[] { "My nails are way too long.", "I take care of myself.", "Careful. They clip." },
            ["SodaCan"] = new[] { "One needs to drink.", "Hydrate regularly.", "Thirsty?", "That's my favourite!" },
            ["GameConsole"] = Consoles, ["GameConsoleSlight"] = Consoles, ["BlameBoy"] = Consoles, ["DualScream"] = Consoles,
            ["Book"] = new[] { "I've read it at least 20 times.", "Don't spoil it, I haven't read it yet.", "I read everything by this author.", "I love how the main person did the thing with the other thing.", "Haven't you read it? It's great, everyone dies at the end." },
            ["Bapplephone"] = new[] { "It has the new, slightly rounder corners.", "I need it for my boarding pass. And for everything else.", "Don't answer it. It's my mother.", "It cost more than my ticket." },
            ["Slamsmug"] = new[] { "It's supposed to be that warm.", "Please don't bend it. Or charge it. Or look at it.", "It takes excellent pictures of fires.", "The battery is a bit swollen. So am I, after the buffet." },
            ["HollowBook"] = new[] { "It's a real page-turner. Don't turn the pages.", "I'm not much of a reader.", "It's heavier than it looks. The plot, I mean.", "Judge it by its cover. Please." },
            ["AlarmClock"] = new[] { "I'm a heavy sleeper.", "It's always 12:00 where I'm going.", "It's ticking? It's digital. That's odd.", "I bring my own. Hotels lie." },
            ["BlisterPills"] = new[] { "They're for headaches. I have one coming.", "One is missing. It was a long queue.", "Travelling with children. I don't have children, but the plane will." },
            ["PuzzleCube"] = new[] { "Don't touch it. I have a system.", "I only need the one side.", "I took the stickers off once. Nobody noticed." },
            ["Knickers"] = new[] { "Those are for special occasions. Like laundry day.", "They cost more per gram than gold.", "Could you hold them a bit less high?", "They're not mine. No, wait. That's worse." },
            ["Jeans"] = new[] { "They fit when I packed them.", "Check the pockets, I'm missing a sandwich.", "They were expensive. That's why there are holes in them.", "Those are my smart ones." },
            ["Socks"] = new[] { "One of them is lucky. I don't know which.", "There were three when I left home.", "They're clean on the outside.", "Wool. Hand-knitted. Regretted." },
            ["Underpants"] = new[] { "Do you have to hold them up like that?", "Those are my formal ones.", "My mother gave me those. Last week.", "Everyone in the queue can see them, you know." },
            ["Toothbrush"] = new[] { "I'm travelling light.", "It's electric, but the battery is me.", "That one is for the floor. No, wait.", "Please don't touch the bristles." },
            ["Toothpaste"] = new[] { "75 millilitres. I measured.", "It's mint. Do you want some? You might want some.", "It's under the limit. I read the signs.", "Nine out of ten dentists were unavailable for comment." },
            ["Shampoo"] = new[] { "But it's almost empty.", "It's not a liquid, it's a lifestyle.", "I have very thirsty hair.", "Can I just wash my hair here, quickly?" },
            ["WaterBottle"] = new[] { "It's just water.", "Can I drink it now? All of it? Watch me.", "It's frozen on the inside. Emotionally.", "They charge six euros for one in there!" },
            ["Lipstick"] = new[] { "It's called Emergency Exit Red.", "It's not my colour, it's evidence. Joke.", "Everybody asks about that one.", "What did you think it was?" },
            ["TeddyBear"] = new[] { "He has his own ticket.", "Don't squeeze him, he's nervous about flying.", "His name is Mr Carry-on.", "He packed the bag. Ask him." },
            ["Keys"] = new[] { "I've been looking for those for a year.", "No idea what the third one is for.", "Did I lock the door? Now I have to go home.", "It says so on the tag." },
            ["Headphones"] = new[] { "What?", "Sorry, did you say something?", "They cancel noise. And conversations.", "They're for the baby in row 12. The one that isn't mine." },
            ["Camera"] = new[] { "I have four thousand pictures of my lunch.", "Smile!", "Don't open it, you'll let the light in.", "It's from before phones. So am I." },
            ["HairDryer"] = new[] { "It's a hair dryer. It has always been a hair dryer.", "Everyone looks at me like that.", "Set it to cool shot. No, bad choice of words.", "I'm bald. It's a present." },
            ["Banana"] = new[] { "It's for scale.", "That's my lunch and my phone.", "It was green when I got in this queue.", "Potassium is not a crime." },
            ["Umbrella"] = new[] { "I'm going to Bergen.", "Don't open it indoors! Too late for me, but think of yourself.", "It's never been used. It's been lost eleven times.", "I was told there might be weather." },
            ["SnowGlobe"] = new[] { "It's a souvenir of this queue.", "The liquid is mostly snow.", "It's a very small amount of weather.", "Shake it. Go on. Everyone does." },
            ["TShirt"] = new[] { "I sleep in that one.", "It was a gift. I'm still angry.", "It shrank. Or I didn't.", "They were three for the price of two. I have nine." },
            ["Sweater"] = new[] { "It might be cold on the plane.", "My grandmother made it. She's not here to defend it.", "It itches, but it's wool.", "In case of Norway." },
            ["Towel"] = new[] { "The hotel said I could keep it. Not with words.", "It's only damp.", "You never know where you'll end up.", "It's my good towel." },
            ["Sneakers"] = new[] { "I'm going to run every morning. I never have.", "They're indoor shoes. In theory.", "Don't smell them. I said don't.", "The sand is a souvenir." },
            ["TrouserBelt"] = new[] { "That's why I'm holding my trousers.", "I took it off before you could ask.", "It's from a slimmer year.", "I always pack a spare. Long story." },
            ["ToiletBag"] = new[] { "It's all very personal in there.", "Something has leaked. I don't know what.", "I've had it since school.", "It's mostly hotel soap." },
            ["Deodorant"] = new[] { "You'll be glad I brought it.", "50 millilitres. A whole summer.", "I've been in this queue for two hours. I need that.", "It smells of mountains, apparently." },
            ["HairBrush"] = new[] { "I look like this after brushing.", "That's the dog's hair. Mostly.", "It's an heirloom.", "I also sing in it." },
            ["Razor"] = new[] { "I'm growing a beard. That's the backup plan.", "Five blades. Nobody needs five blades.", "It's a safety razor. It says so in the name.", "I shave on Sundays." },
            ["Charger"] = new[] { "I untangled it this morning.", "It fits every phone except mine.", "Is there a socket here somewhere?", "I have four more at home. This is the one that works." },
            ["PowerBank"] = new[] { "It charges my phone. I charge it. Nobody charges me.", "It's not ticking, is it?", "It has one light left.", "I bought it at the airport. The other airport." },
            ["Sunglasses"] = new[] { "I'm not famous. But thank you.", "It's always sunny above the clouds.", "I sat on them once.", "They were expensive, until I saw them on the beach for five euros." },
            ["Wallet"] = new[] { "There's nothing in it. I've been to the kiosk.", "Please count it where I can see you.", "It's thick because of the receipts.", "That's an old photo. Of the money." },
            ["Notebook"] = new[] { "It's my novel. It's about a queue.", "I bought it to become organised.", "Only the first page is used.", "Don't read the last page." },
            ["Pen"] = new[] { "It's from the bank. They know.", "It doesn't work, but I can't throw it away.", "You can borrow it. No, wait. You can't.", "I need it for the crossword." },
            ["Crisps"] = new[] { "It was full before we took off last time.", "They're for the flight. I mean for the queue.", "Please don't crush them.", "It's mostly air. Air is allowed." },
            ["Chocolate"] = new[] { "It's a present. It was two presents.", "It's for my nerves.", "I'm going to need that back.", "It has melted and come back several times." },
            ["Tissues"] = new[] { "I'm not ill. I'm sentimental.", "I always cry at the safety video.", "Take one. Please, take one.", "It's only a cold. Probably." },
            ["NeckPillow"] = new[] { "I've never slept with it. I've only carried it.", "It's shaped like regret.", "It's inflated with my own breath.", "I look ridiculous, but rested." },
            ["Sandwich"] = new[] { "I made it myself, so it's my fault.", "Eleven euros for a sandwich? I brought my own.", "It's from yesterday. Which yesterday, I couldn't say.", "It's still good. Smell it." },
            ["DiscCopy"] = new[] { "It's a home video. Of a film.", "My cousin made that. He's very talented.", "It's blank. Except for the film.", "The handwriting isn't mine." },
            ["DiscBought"] = new[] { "I paid for that. Actual money.", "I've kept the receipt since 2004.", "It's the director's cut. He cut most of it.", "Do you still have something to play it on?" },
            ["FilmScript"] = new[] { "I found it on a photocopier.", "He dies at the end. Sorry.", "It's my nephew's school play. With helicopters.", "I'm only holding it for a friend in the industry." },
            ["Cake"] = new[] { "It's a family recipe.", "Don't cut it! It's... for later.", "It says there's nothing in it.", "My aunt baked it. She's in the metal business." },
            ["NotAPistol"] = new[] { "I've never seen that note before.", "I was supposed to remove the note.", "It's a hole punch. For big holes.", "Step two. Act normal. Hello." },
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
                Threat.Food => new[]
                {
                    "A piece of fruit is on the loose. Do not approach it. Do not peel it.",
                    "The fruit has met other fruit. The nature reserve is closed until further notice.",
                    "The koalas have been evacuated. They did not notice."
                },
                Threat.Dummy => new[]
                {
                    "A computer without a computer in it has been let through. The IT department is relieved, but nobody else is.",
                    "Would the owner of the ticking laptop please return to security. The laptop would like to stop.",
                    "Gate 12 is closed. Gate 12 is also a little further away than it used to be."
                },
                Threat.Piracy => new[]
                {
                    "An illegal copy has been let through. Somewhere, a producer is crying into a swimming pool.",
                    "The film on flight PU 404 is now the same film as in seat 23B, but with people coughing in it.",
                    "The premiere is cancelled. Everybody has seen it. The ending was not worth it."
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
                (Police, Tone.Upset), (GoodbyeHappy, Tone.Cheerful), (GoodbyeSour, Tone.Annoyed), (AnyItem, Tone.Calm),
                (Snooping, Tone.Upset), (Caught, Tone.Annoyed), (AppDeleted, Tone.Upset), (Crashed, Tone.Annoyed),
                (GameLost, Tone.Upset), (Photographed, Tone.Annoyed), (Pocketed, Tone.Calm), (Peeled, Tone.Annoyed), (Dizzy, Tone.Annoyed)
            };
            foreach (string[] lines in InUse.Values) groups.Add((lines, Tone.Annoyed));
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
            MistakeKind.NotReported => "That was one for the police, not for the bin. The bin has quit.",
            MistakeKind.SkippedTray => "Laptops are scanned alone. See protocol, page 3, the big letters.",
            _ => "Something got through."
        };
    }
}
