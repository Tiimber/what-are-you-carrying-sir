using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Wayc.Game;
using Wayc.Rules;

namespace Wayc.EditorTools
{
    /// <summary>Every airport after the first four: where it is, what it cares about, and what the boss says about being sent there.</summary>
    public static partial class ContentBuilder
    {
        /// <summary>The passengers and the rules that most airports share.</summary>
        private sealed class Cast
        {
            public PassengerDefinition Anyone, Lars, Rob, Javier, Extra, Cam, Commuter, Patient, Backpacker, Traveller, Shady, Collector, Norma;
            public Rule Weapons, Toys, Drinks, Powders, Downloads, Films, Props, Fakes, Fruits, Animals, Papers, NoPapers;
            /// <summary>Hidden in something, whatever it was called on the sign.</summary>
            public Rule[] Basics => new[] { Weapons, Powders };
            public Rule[] Medicine => new[] { Papers, NoPapers };
        }

        /// <summary>A day at an airport.</summary>
        private sealed class Shift
        {
            public string Name, Briefing;
            public PassengerDefinition[] Who;
            public float Films = .12f, Empty = .1f;
            public Rule[] Extra;
            public Threat[] Without;
            public LaptopRule Laptops = LaptopRule.AsUsual;
            public MachineFault Fault = MachineFault.None;
        }


        private static (AirportDefinition, string, MissionDefinition, MissionDefinition[]) At(string file, string name, string code, float latitude, float longitude, string machine, Color accent, Color housing,
            Func<AirportDefinition, GameObject> hall, string letter, Rule[] rules, params Shift[] days)
        {
            AirportDefinition airport = Airport(file, name, code, latitude, longitude, machine, accent, housing, hall, rules);
            MissionDefinition[] missions = days.Select(d => Mission(d.Name, airport, d.Briefing + "\n\nTap a line to read more about it.", 0, false, d.Who, d.Films, d.Empty, d.Extra, d.Without, d.Laptops, d.Fault)).ToArray();
            return (airport, letter, missions[0], missions);
        }

        private static Rule[] Rules(params object[] rules) => rules.SelectMany(r => r is Rule one ? new[] { one } : (Rule[])r).ToArray();
        private static Rule Ok(Threat kind, string title, string details) => new Rule(kind, Verdict.Ok, title, details);
        private static Rule Bin(Threat kind, string title, string details) => new Rule(kind, Verdict.Bin, title, details);
        private static Rule Police(Threat kind, string title, string details) => new Rule(kind, Verdict.Police, title, details);

        private static IEnumerable<(AirportDefinition, string, MissionDefinition, MissionDefinition[])> Onwards(Cast c) => From5(c).Concat(From10(c)).Concat(From20(c)).Concat(From35(c));

        private static (AirportDefinition, string, MissionDefinition, MissionDefinition[])[] From5(Cast c) => new[]
        {
            At("Reykjavik", "Reykjavik Keflavague", "KEF?", 64f, -22.6f, "Skannsson", Palette.DeepSea, Palette.Ice, Halls.Reykjavik,
                "Sydknee was too warm for you. We heard you say it, once, in March. This should help.",
                Rules(c.Weapons, c.Powders, c.Toys, Ok(Threat.Liquid, "Water", "Let them keep it. There is hot water coming out of the ground, the walls and, on Tuesdays, the ceiling."),
                    Ok(Threat.Animal, "Small animals", "They are everybody's. Put it back and say good morning.")),
                new Shift { Name = "Delayed by steam", Briefing = "All flights wait for the geyser. All sheep are accounted for, except one, and it will be down shortly.", Who = new[] { c.Backpacker, c.Traveller, c.Lars, c.Backpacker, c.Traveller } }),

            At("CapeDown", "Cape Down International", "CPD", -34f, 18.6f, "Table Scan", Palette.Leaves, Palette.Cream, Halls.CapeDown,
                "You are a security officer now. It means the same work in better shoes. The shoes are on their way.",
                Rules(c.Weapons, c.Powders, c.Toys, c.Drinks, Police(Threat.Food, "Packed lunches", "The mountain is being laid, and everybody is expected to eat there. Whoever brings their own food is insulting a mountain.")),
                new Shift { Name = "Table for two million", Briefing = "New here: the machine can print. Save a picture and look at it while the bag is open. The paper costs more than you do.", Who = new[] { c.Backpacker, c.Anyone, c.Collector, c.Backpacker, c.Rob } },
                new Shift { Name = "The colours are at lunch", Briefing = "The X-ray has no colours today. It happens when the mountain eats. Look at the shapes instead.", Fault = MachineFault.NoColours, Who = new[] { c.Traveller, c.Backpacker, c.Anyone, c.Shady } }),

            At("Tokyo", "Tokyo Hanedon't", "HND?", 35.5f, 139.8f, "Scan-chan", Palette.NeonPink, Palette.Paper, Halls.Tokyo,
                "They asked for somebody punctual. We sent you four seconds ago, and have already apologised.",
                Rules(c.Weapons, c.Powders, c.Drinks, Police(Threat.Replica, "Toy weapons", "The large gentleman outside is sensitive about small pistols. It goes back to his childhood, and to most of the city centre."), c.Papers, c.NoPapers),
                new Shift { Name = "Please queue nicely", Briefing = "There is somebody large in the queue. He has a number, like everybody else. Do not hurry him.", Who = new[] { c.Patient, c.Traveller, c.Collector, c.Patient, c.Commuter } }),

            At("Rio", "Rio de Janowhere", "GIGO", -22.8f, -43.2f, "Samba Scan", Palette.Jade, Palette.Banana, Halls.Rio,
                "Tokyo says that you were late by one second, and that they forgive you. Go somewhere where nobody has a watch.",
                Rules(c.Weapons, c.Powders, c.Toys, Bin(Threat.Liquid, "Drinks", "There is enough coffee in the bay. Nobody may bring their own, especially not instant."), Ok(Threat.Cash, "Large sums of money", "It is for carnival. It is always for carnival. Feathers cost a fortune.")),
                new Shift { Name = "Carnival in the queue", Briefing = "Half the queue is dancing. The other half is the same people, resting.", Who = new[] { c.Shady, c.Traveller, c.Javier, c.Collector, c.Shady } }),

            At("Stockholm", "Stockholm Arlater", "ARN'T", 59.7f, 17.9f, "Skanna", Palette.RoyalBlue, Palette.Cream, Halls.Stockholm,
                "You came back from Rio with a tan and no explanation. In Stockholm nobody will ask. Nobody will say anything at all.",
                Rules(c.Weapons, c.Powders, c.Toys, c.Drinks, Police(Threat.Piracy, "Downloaded films", "There used to be a bay for that here. It has been closed, several times, and everybody is very embarrassed.")),
                new Shift { Name = "Mind the arena", Briefing = "The arena has come loose again. Take a ticket, stand where you are and do not make eye contact with it.", Films = .4f, Who = new[] { c.Lars, c.Commuter, c.Cam, c.Rob, c.Extra } })
        };

        private static (AirportDefinition, string, MissionDefinition, MissionDefinition[])[] From10(Cast c) => new[]
        {
            At("Singapore", "Singapore Changeover", "SIN?", 1.4f, 104f, "Scan & Prune", Palette.Jade, Palette.PaleMint, Halls.Singapore,
                "Your desk has been sent ahead. It was last seen in a hedge, and has since become part of it.",
                Rules(c.Weapons, c.Powders, c.Toys, c.Drinks, Police(Threat.Food, "Plants and food", "We have a garden. It has read about other plants, and it gets jealous.")),
                new Shift { Name = "Overgrown", Briefing = "The terminal was finished in May, and had disappeared by June. Look under things. That is also where the gardener is.", Who = new[] { c.Backpacker, c.Traveller, c.Shady, c.Collector, c.Backpacker, c.Commuter } }),

            At("NewYolk", "New Yolk J.F. Okay", "JFK'D", 40.6f, -73.8f, "Scan-hattan", Palette.ConsoleYellow, Palette.Concrete, Halls.NewYolk,
                "You are going to the city that never sleeps. Neither will you. The lift is next to a drummer.",
                Rules(c.Weapons, c.Powders, c.Fakes, Ok(Threat.Replica, "Toy weapons", "Everybody here is in a film, or says so. Let them have their little pistols. Real ones are still real."), c.Drinks),
                new Shift { Name = "Arms up, please", Briefing = "New here: the machine sees the bag from the side as well, because things like to hide under other things.", Empty = .2f, Who = new[] { c.Commuter, c.Extra, c.Commuter, c.Shady, c.Lars, c.Traveller } },
                new Shift { Name = "Left is right", Briefing = "The lady outside holds the torch in the other hand today, and the X-ray is the wrong way round as well. We do not know who started it.", Fault = MachineFault.Mirrored, Who = new[] { c.Traveller, c.Shady, c.Anyone, c.Collector, c.Traveller } }),

            At("Nairobee", "Nairobee Jomo", "NBZZ", -1.3f, 36.9f, "Scan-aro", Palette.ToyOrange, Palette.Sandstone, Halls.Nairobee,
                "New Yolk says that you have a great attitude. We have looked it up, and it was not a compliment. Have some sunshine.",
                Rules(c.Weapons, c.Powders, c.Toys, c.Drinks, Police(Threat.Animal, "Animals in the luggage", "They live here. They are not souvenirs, whatever size they are. Look in the bears, the hats and the thermos flasks.")),
                new Shift { Name = "No contact with the tower", Briefing = "The tower has lost its antenna again. Aircraft are landing when they feel like it.", Who = new[] { c.Shady, c.Backpacker, c.Traveller, c.Shady, c.Collector, c.Rob } }),

            At("Anchorrage", "Anchorrage Ted Seasoned", "BRRR", 61.2f, -150f, "Ice-Ray", Palette.Leaves, Palette.Ice, Halls.Anchorrage,
                "They need somebody who can stand still in the cold. We thought of you at once, and of a moose, who had already been hired.",
                Rules(c.Weapons, c.Powders, c.Toys, Ok(Threat.Liquid, "Drinks", "It is frozen. A frozen drink is a solid object, and we have no rule about solid objects."), c.Papers, c.NoPapers),
                new Shift { Name = "Directed by a professional", Briefing = "The moose has the runway today. He has made fewer mistakes than you, and he can see your numbers.", Who = new[] { c.Patient, c.Traveller, c.Backpacker, c.Patient, c.Shady, c.Lars } }),

            At("DoBuy", "Do Buy International", "DXXXB", 25.3f, 55.4f, "Scan Supreme", Palette.Mustard, Palette.Cream, Halls.DoBuy,
                "You did well in the cold. Now please do well in the heat, which has been cooled down to the same temperature.",
                Rules(c.Weapons, c.Powders, c.Toys, c.Drinks, Ok(Threat.Cash, "Large sums of money", "That is called a wallet here. Close the bear again and wish them a pleasant flight.")),
                new Shift { Name = "One more floor", Briefing = "The tower outside is getting another floor. The Moon has been informed.", Who = new[] { c.Shady, c.Traveller, c.Shady, c.Commuter, c.Collector, c.Traveller } }),

            At("Cuzco", "Cuzco't Alejandro", "CUZZ", -13.5f, -71.9f, "Llama-tron", Palette.Tulip, Palette.Cream, Halls.Cuzco,
                "You seem to like heights, or at least you have not complained about them yet. Your colleagues there are mostly llamas.",
                Rules(c.Weapons, c.Powders, c.Toys, Bin(Threat.Liquid, "Drinks", "At this height everything fizzes, also milk. In the bin, gently, and take a step back."), c.Papers, c.NoPapers),
                new Shift { Name = "The escalator", Briefing = "Everybody is going up, except one. If he spits at you, he has the right of way.", Who = new[] { c.Collector, c.Patient, c.Backpacker, c.Shady, c.Patient, c.Javier } }),

            At("Paris", "Paris Charles de Gone", "CDGone", 49f, 2.5f, "Le Scan", Palette.Indigo, Palette.Cream, Halls.Paris,
                "Everybody in Paris is on strike, so there is an opening. Please do not tell them why you have come.",
                Rules(c.Weapons, c.Powders, c.Toys, Bin(Threat.Food, "Packed lunches", "A sandwich in a plastic bag? Here? In the bin with it, and close the lid so that nobody has to see it."), c.Drinks),
                new Shift { Name = "Industrial action", Briefing = "New here: an alarm that marks whatever is very dense. It cannot tell a pistol from a good cheese. Here, neither can anybody else.", Who = new[] { c.Backpacker, c.Commuter, c.Collector, c.Extra, c.Shady, c.Backpacker } },
                new Shift { Name = "The colours join in", Briefing = "The colours of the X-ray have gone on strike too. They have sent a list of demands, in grey.", Fault = MachineFault.NoColours, Who = new[] { c.Traveller, c.Shady, c.Collector, c.Commuter, c.Backpacker } }),

            At("Queuestown", "Queuestown Wakatipsy", "ZZQ", -45f, 168.7f, "Sheep Detector", Palette.Leaves, Palette.Cream, Halls.Queuestown,
                "The French have thanked you for your work by not mentioning it. Go as far away as it is possible to go.",
                Rules(c.Fruits, c.Animals, c.Weapons, c.Powders, c.Drinks),
                new Shift { Name = "Three, two, one, baa", Briefing = "There is a championship outside. Our passengers are late because they want to see the scores.", Who = new[] { c.Backpacker, c.Traveller, c.Backpacker, c.Shady, c.Backpacker, c.Lars } }),

            At("Cairo", "Cairopractor International", "CAIR", 30.1f, 31.4f, "Scan-khamun", Palette.Lagoon, Palette.Sandstone, Halls.Cairo,
                "Somebody has sneezed in Cairo. We are sending everybody who owns a broom, and you.",
                Rules(c.Weapons, c.Powders, c.Toys, c.Papers, c.NoPapers, Ok(Threat.Liquid, "Nose drops and other drinks", "Anything that might help is welcome. Anything that might not help as well.")),
                new Shift { Name = "Bless you", Briefing = "Something outside has a cold. If you hear a deep breath, hold on to the bags.", Who = new[] { c.Patient, c.Patient, c.Traveller, c.Shady, c.Patient, c.Collector } }),

            At("LostWages", "Lost Wages Harry Greed", "OOPS", 36.1f, -115.2f, "Jackpot 777", Palette.NeonPink, Palette.Plum, Halls.LostWages,
                "You are being sent to the desert with your salary in advance. Please write to us when it is gone. We have put a time in the calendar.",
                Rules(c.Weapons, c.Powders, c.Props, c.Drinks, Police(Threat.Cash, "Large sums of money", "Nobody leaves here with more than they came with. It has never happened, so it must be a crime. Look in heels, bears, hats and linings.")),
                new Shift { Name = "The house always scans", Briefing = "Somebody has won. We do not know how. Find them.", Who = new[] { c.Shady, c.Extra, c.Shady, c.Traveller, c.Shady, c.Commuter } })
        };

        private static (AirportDefinition, string, MissionDefinition, MissionDefinition[])[] From20(Cast c) => new[]
        {
            At("Cantmandu", "Can't-mandu", "KANT", 27.7f, 85.4f, "High Ray", Palette.Mustard, Palette.Cream, Halls.Cantmandu,
                "You lost everything in Lost Wages, including the way out. Here there is only one way, and it is up, and there is a queue.",
                Rules(c.Weapons, c.Powders, c.Toys, c.Drinks, Ok(Threat.Food, "Packed lunches", "It is a long queue. Let them eat. Some of them brought lunch for last year.")),
                new Shift { Name = "Red light at the top", Briefing = "Traffic to the summit is heavy this morning. Drivers are advised to have gone in May.", Who = new[] { c.Backpacker, c.Traveller, c.Backpacker, c.Shady, c.Collector, c.Backpacker } }),

            At("Havanap", "Havanap Jose Mañana", "ZZZ", 23f, -82.4f, "El Escaner", Palette.ConsoleTeal, Palette.Cream, Halls.Havanap,
                "The belt there was built in 1957, and is younger than the staff. Be gentle with both of them.",
                Rules(c.Weapons, c.Powders, c.Props, Ok(Threat.Liquid, "Drinks", "We have read the rule about liquids. Then we had a small sleep, and now nobody can find it."), Bin(Threat.Piracy, "Copied films", "We have one cinema and one film. Another film would only confuse people.")),
                new Shift { Name = "One wheel ahead", Briefing = "New here: a close-up of the picture. Hold the loupe over anything that looks odd. It was a jeweller's, and it is a little in love.", Films = .3f, Who = new[] { c.Collector, c.Extra, c.Traveller, c.Shady, c.Extra, c.Backpacker } },
                new Shift { Name = "No picture until tomorrow", Briefing = "The screen is having a siesta. Open the bags and use your eyes. They were invented before the X-ray, and need no warming up.", Fault = MachineFault.NoPicture, Who = new[] { c.Traveller, c.Anyone, c.Shady, c.Backpacker, c.Commuter } }),

            At("Beijing", "Beijing Taxiing", "PEKE", 40.1f, 116.6f, "Bamboo Ray", Palette.Mustard, Palette.CarpetRed, Halls.BeijingTaxiing,
                "Havanap says that you worked too fast, and that it was upsetting. You will like it here. They built the terminal on a Tuesday.",
                Rules(c.Weapons, c.Powders, c.Toys, c.Drinks, Police(Threat.Food, "Plants and food", "The panda outside can smell bamboo through a suitcase, and a suitcase through a wall. For everybody's safety: nothing edible.")),
                new Shift { Name = "Under construction", Briefing = "The new wing will be finished today. It was finished yesterday as well, and the day before.", Who = new[] { c.Backpacker, c.Commuter, c.Collector, c.Shady, c.Traveller, c.Backpacker } }),

            At("Pisa", "Pisa Galileaning", "PSST", 43.7f, 10.4f, "Scanner di Pisa", Palette.Leaves, Palette.Terracotta, Halls.Pisa,
                "Somebody has to hold things up in Pisa. Your colleagues mention that you have always been good at holding things up.",
                Rules(c.Weapons, c.Powders, c.Toys, c.Drinks, c.Papers, c.NoPapers),
                new Shift { Name = "The other way", Briefing = "Visitors are helping with the tower. Please do not help the visitors. Put round objects on the left of the belt.", Who = new[] { c.Patient, c.Backpacker, c.Collector, c.Patient, c.Shady, c.Javier } }),

            At("Fidget", "Fidget International", "FIJIT", -17.8f, 177.4f, "Coco Scan", Palette.DeepSea, Palette.Bamboo, Halls.Fidget,
                "You are going to an island. Not the one you can see drifting past. That one has somebody on it already.",
                Rules(c.Weapons, c.Powders, c.Toys, c.Fruits, c.Animals),
                new Shift { Name = "Help, or service", Briefing = "An island is passing outside. We have sent a boat and a menu, since we could not read the sign.", Who = new[] { c.Backpacker, c.Shady, c.Backpacker, c.Traveller, c.Lars, c.Backpacker } }),

            At("Marraketchup", "Marraketchup Menara", "RAK'D", 31.6f, -8f, "Magic Scanpet", Palette.CarpetRed, Palette.Dawn, Halls.Marraketchup,
                "Somebody has picked you up from the island. They would like to be paid, and have accepted that you work it off at a market.",
                Rules(c.Weapons, c.Powders, c.Toys, c.Drinks, Ok(Threat.Cash, "Large sums of money", "It is for a carpet. It is always for a carpet. Wish them luck, and do not ask what they paid.")),
                new Shift { Name = "Red carpet, red light", Briefing = "Carpets stop for red here. Passengers who have been sold something on the way in are not to be laughed at until they have left.", Who = new[] { c.Shady, c.Collector, c.Traveller, c.Shady, c.Backpacker, c.Commuter } }),

            At("LostSeoul", "Lost Seoul Incheonvenient", "ICNT", 37.5f, 126.4f, "Scan 12 Ultra", Palette.ConsoleTeal, Palette.Paper, Halls.LostSeoul,
                "They clean the airport every night, and they are missing three aircraft. We have told them that you look under things.",
                Rules(c.Weapons, c.Powders, c.Toys, c.Drinks, Police(Threat.Piracy, "Copied films", "We make very good series here, and people cry at the right places. A copy makes them cry at the wrong ones.")),
                new Shift { Name = "Emptying the bag", Briefing = "New here: the machine can take a layer off. Peel the bag, and see what was behind the first thing. Do not peel the passenger.", Films = .35f, Who = new[] { c.Extra, c.Commuter, c.Cam, c.Traveller, c.Shady, c.Extra } },
                new Shift { Name = "Updated in the mirror", Briefing = "The machine was cleaned during the night, and put together again by the robot. Left and right have changed places. It is sorry.", Fault = MachineFault.Mirrored, Who = new[] { c.Traveller, c.Shady, c.Commuter, c.Anyone, c.Shady, c.Collector } }),

            At("BuenosErrors", "Buenos Errors Ezeizoops", "404", -34.8f, -58.5f, "Tango & Scan", Palette.Aqua, Palette.Paper, Halls.BuenosErrors,
                "Lost Seoul has found its aircraft, and says thank you. Buenos Errors cannot be found. Please go there and check.",
                Rules(c.Weapons, c.Powders, c.Toys, c.Papers, c.NoPapers, c.Drinks),
                new Shift { Name = "Two trucks", Briefing = "Luggage is late because of a dance. Whoever's suitcase flies off must be considered part of it.", Who = new[] { c.Javier, c.Patient, c.Traveller, c.Shady, c.Patient, c.Collector } }),

            At("Athinks", "Athinks Therefore I Am", "HMM", 37.9f, 23.9f, "Scanocrates", Palette.RoyalBlue, Palette.Paper, Halls.Athinks,
                "You have been asking why. In the corridor, and once at the coffee machine. There is a city for people like you.",
                Rules(c.Weapons, c.Powders, c.Toys, c.Drinks, Police(Threat.Forged, "Invented doctors' notes", "A note from a doctor who does not exist. We have argued about whether he might. He does not."), c.NoPapers),
                new Shift { Name = "Some assembly required", Briefing = "The building outside will be ready in time. Nobody has asked in time for what. If you find a column in a bag, hand it in.", Who = new[] { c.Collector, c.Patient, c.Traveller, c.Patient, c.Shady, c.Rob } }),

            At("Honolulater", "Honolulater Daniel K. Anyway", "HNLTR", 21.3f, -157.9f, "Aloha Ray", Palette.NeonPink, Palette.Bamboo, Halls.Honolulater,
                "The Greeks could not prove that you exist, and have stopped your salary. Go and lie down somewhere. Not on the belt.",
                Rules(c.Weapons, c.Powders, c.Toys, Ok(Threat.Food, "Fruit", "It is raining pineapples. We cannot arrest everybody who was hit by one."), c.Animals, c.Drinks),
                new Shift { Name = "Cloudy, with pineapples", Briefing = "The volcano is awake. Helmets are in the shop, next to the juice.", Who = new[] { c.Backpacker, c.Traveller, c.Shady, c.Backpacker, c.Collector, c.Backpacker } }),

            At("Aggravation", "Aggra-vation Kheria", "AGRR", 27.2f, 78f, "Scan Mahal", Palette.BrickButton, Palette.Paper, Halls.Aggravation,
                "You have seen much of the world, and stood in front of most of it. In Aggra-vation you will meet somebody like you.",
                Rules(c.Weapons, c.Powders, c.Toys, c.Drinks, c.Papers, c.NoPapers),
                new Shift { Name = "Just one more", Briefing = "One of the wonders of the world is behind a man with a phone. He says he will be done in a minute. He has said so since March.", Who = new[] { c.Patient, c.Commuter, c.Collector, c.Shady, c.Patient, c.Extra, c.Traveller } }),

            At("Toronto", "Toronto Pardon", "SORY", 43.7f, -79.6f, "Scan, Eh", Palette.Tulip, Palette.Cream, Halls.TorontoPardon,
                "We are promoting you, and we are sorry about it. They are sorry too, and have sent a card.",
                Rules(c.Weapons, c.Powders, c.Toys, c.Drinks, Ok(Threat.Animal, "Small animals", "It was here first. Apologise, put it back, and hold the door for it.")),
                new Shift { Name = "After you", Briefing = "New here: a body scanner. People carry things in their pockets too. It draws a figure and says sorry about the posture.", Who = new[] { c.Shady, c.Commuter, c.Traveller, c.Shady, c.Lars, c.Backpacker, c.Shady } },
                new Shift { Name = "No colours, sorry", Briefing = "The colours were asked to go first, and they would not hear of it. The picture is grey until somebody gives in.", Fault = MachineFault.NoColours, Who = new[] { c.Traveller, c.Shady, c.Backpacker, c.Collector, c.Commuter, c.Shady } }),

            At("Antananana", "Antanananananarivo", "TNRNRNR", -18.8f, 47.5f, "Scananananner", Palette.Leaves, Palette.PaleMint, Halls.Antanana,
                "Your ticket is two tickets, taped together. That is because of the name. Do not fold it.",
                Rules(c.Weapons, c.Powders, c.Toys, c.Drinks, Police(Threat.Animal, "Animals in the luggage", "They copy everything. One of them has learned to pack itself. Look in the hats, the bears and the thermos flasks.")),
                new Shift { Name = "Everybody does what I do", Briefing = "The lemurs are on duty with the ground crew. Be careful what you do with your hands today.", Who = new[] { c.Shady, c.Backpacker, c.Traveller, c.Shady, c.Collector, c.Backpacker, c.Shady } }),

            At("Amsterdam", "Amsterdam Skip-All", "SKIP", 52.3f, 4.8f, "Van der Scan", Palette.ToyOrange, Palette.Gunmetal, Halls.Amsterdam,
                "The lemurs do your job now, and have asked for your chair. Amsterdam is below the sea, so you can only go up.",
                Rules(c.Weapons, Ok(Threat.Drugs, "Bags of powder", "It is for pancakes. We have checked, and we have had pancakes. Let it through with a smile."), c.Toys, c.Drinks, c.Papers, c.NoPapers),
                new Shift { Name = "A mill has left", Briefing = "One windmill has taken off without permission. It is over the tulips, and has been asked for its papers.", Who = new[] { c.Patient, c.Shady, c.Traveller, c.Commuter, c.Patient, c.Shady, c.Extra } }),

            At("Denpassport", "Denpassport Ngurah Why", "DPSSST", -8.7f, 115.2f, "Monkey Scan", Palette.Jade, Palette.Sandstone, Halls.Denpassport,
                "You may bring one pair of sunglasses. You will come home with four bananas. Accounting knows about it.",
                Rules(c.Weapons, c.Powders, c.Toys, Police(Threat.Food, "Bananas and other food", "It is not food here, it is currency. Whoever brings their own bananas is printing money."), c.Drinks),
                new Shift { Name = "The exchange rate", Briefing = "Two bananas for a pair of glasses. Hold on to yours. Do not look at the monkey, and do not accept a receipt.", Who = new[] { c.Backpacker, c.Traveller, c.Shady, c.Backpacker, c.Collector, c.Commuter, c.Backpacker } })
        };

        private static (AirportDefinition, string, MissionDefinition, MissionDefinition[])[] From35(Cast c) => new[]
        {
            At("MexiGo", "Mexi-go City", "MEXI", 19.4f, -99.1f, "El Scanador", Palette.Lagoon, Palette.ConsoleYellow, Halls.MexiGo,
                "The monkey has your badge. We are issuing a new one, and hope that you will be allowed to keep it until Mexi-go.",
                Rules(c.Weapons, c.Powders, c.Props, c.Drinks, Ok(Threat.Cash, "Large sums of money", "Somebody has bet on the cactus. So have we. Let it through, and do not tell the suitcase.")),
                new Shift { Name = "The main event", Briefing = "Tonight, without a time limit: El Espinoso against La Maleta. Bags are asked not to take sides.", Who = new[] { c.Collector, c.Shady, c.Traveller, c.Backpacker, c.Shady, c.Commuter, c.Extra } }),

            At("Zurich", "Zurich Clocked-in", "ZZRH", 47.5f, 8.6f, "Scanduhr", Palette.SodaRed, Palette.Cream, Halls.Zurich,
                "You are head of a region now, and regions open early. Be there at 06:00:00. You may come at 05:59:59, but then you will have to explain it.",
                Rules(c.Weapons, c.Powders, c.Toys, c.Drinks, Police(Threat.Cash, "Large sums of money", "It should have been handed in at the bank, where it is quiet. Carrying it in a teddy bear is an insult to both.")),
                new Shift { Name = "One second late", Briefing = "New here: you can turn the picture. Drag, and look at the bag from any side. Drag back when you are done, and leave it as you found it.", Who = new[] { c.Shady, c.Commuter, c.Traveller, c.Shady, c.Collector, c.Commuter, c.Lars } },
                new Shift { Name = "The wrong way round", Briefing = "The picture is mirrored today. It has been measured, and is mirrored very exactly.", Fault = MachineFault.Mirrored, Who = new[] { c.Traveller, c.Shady, c.Commuter, c.Collector, c.Shady, c.Anyone } }),

            At("HongKong", "Hong Kong Check Laptop", "HKCL", 22.3f, 113.9f, "Scan 888", Palette.NeonPink, Palette.PaleMint, Halls.HongKong,
                "Zurich thanks you for eleven days, four hours and nine seconds. In your next hotel, please take the washing in at night.",
                Rules(c.Weapons, c.Powders, c.Toys, c.Drinks, Police(Threat.Dummy, "Things that only look like a laptop", "We are called what we are called. An empty shell is a personal attack.")),
                new Shift { Name = "Low approach", Briefing = "Aircraft are coming in between the houses. If you are hit by a shirt, hand it in at gate 31.", Who = new[] { c.Commuter, c.Commuter, c.Extra, c.Shady, c.Commuter, c.Traveller, c.Collector } }),

            At("Galapagoslow", "Galápagoslow", "SLOOO", -.5f, -90.3f, "Darwin 1835", Palette.Turtle, Palette.Aqua, Halls.Galapagoslow,
                "You were very fast in Hong Kong. People talked about it. We have found a place where nobody will compare you.",
                Rules(c.Animals, c.Fruits, c.Weapons, c.Powders, c.Toys),
                new Shift { Name = "Arriving since 1994", Briefing = "The luggage from 1994 is nearly here. Its owners have asked whether it is still worth waiting. It is.", Who = new[] { c.Backpacker, c.Shady, c.Backpacker, c.Traveller, c.Shady, c.Backpacker, c.Collector } }),

            At("Istanbulky", "Istanbulky", "ISTT", 41.3f, 28.7f, "Cat Scan", Palette.Copper, Palette.Cream, Halls.Istanbulky,
                "You have learned patience from a tortoise. Now learn silence from a city of fifteen million people.",
                Rules(c.Weapons, c.Powders, c.Toys, c.Papers, c.NoPapers, Ok(Threat.Food, "Fish, cheese and packed lunches", "For the cat. Everybody brings something for the cat. Say that it is asleep, and let them through.")),
                new Shift { Name = "Runway asleep", Briefing = "All traffic goes around. Use your indoor voice, also outdoors. The machine is called what it is called.", Who = new[] { c.Patient, c.Backpacker, c.Shady, c.Collector, c.Patient, c.Traveller, c.Commuter } }),

            At("EasterEgg", "Easter Egg Island", "EGGG", -27.1f, -109.4f, "Moai Ray", Palette.Basalt, Palette.Cream, Halls.EasterEgg,
                "Somebody there has the feeling of being watched. Please go and have a look. Then look away, and look again.",
                Rules(c.Weapons, c.Powders, c.Toys, c.Drinks, Ok(Threat.Forged, "Invented doctors' notes", "There is no doctor here, so nobody can say that it is the wrong one."), c.NoPapers),
                new Shift { Name = "Nothing has moved", Briefing = "The statues stand with their backs to the airport. They always have. Keep your eyes on your bags.", Who = new[] { c.Patient, c.Collector, c.Shady, c.Traveller, c.Patient, c.Backpacker, c.Shady } }),

            At("UlaanBarter", "Ulaan-Barter", "UBN", 47.6f, 106.8f, "Khan Scan", Palette.RoyalBlue, Palette.Ice, Halls.UlaanBarter,
                "Every bag in the world is yours now. Most of them are here, on a horse, and they are moving.",
                Rules(c.Weapons, c.Powders, c.Toys, c.Drinks, Ok(Threat.Cash, "Large sums of money", "Nobody uses it here. Offer them a goat for it, or wish them a good journey.")),
                new Shift { Name = "Overtaken", Briefing = "New here: an assistant. It looks at the picture and tells you what it thinks. It is very sure. That is not the same as being right.", Who = new[] { c.Shady, c.Traveller, c.Backpacker, c.Shady, c.Collector, c.Rob, c.Traveller } },
                new Shift { Name = "No picture on the steppe", Briefing = "The screen is black. The assistant says that everything looks fine. Open the bags.", Fault = MachineFault.NoPicture, Who = new[] { c.Traveller, c.Shady, c.Commuter, c.Backpacker, c.Shady, c.Collector } }),

            At("SaintElsewhere", "Saint Elsewhere", "ELSE", -16f, -5.7f, "Napoleon 2", Palette.DeepSea, Palette.Smog, Halls.SaintElsewhere,
                "There is an island in the middle of the sea where nobody can land. We have booked you on the next flight.",
                Rules(c.Weapons, c.Powders, c.Toys, c.Papers, c.NoPapers, c.Drinks),
                new Shift { Name = "Nearly landed", Briefing = "The flight from Monday is trying again. Those who got off on the last attempt are in your queue, and are a little green.", Who = new[] { c.Patient, c.Patient, c.Traveller, c.Shady, c.Patient, c.Lars, c.Collector } }),

            At("Roswell", "Roswell That Ends Well", "UFOH", 33.3f, -104.5f, "X-File Ray", Palette.Monster, Palette.Gunmetal, Halls.Roswell,
                "You have been transferred to a place that does not exist. Your salary will be paid in the same way.",
                Rules(c.Weapons, Ok(Threat.Drugs, "White powder", "It fell from something round in 1947. We know what it is, and it is none of your business. Let it pass."), c.Toys, c.Drinks, Police(Threat.Piracy, "Copied films", "People keep leaving with films of the car park. There is nothing in the car park.")),
                new Shift { Name = "No parking", Briefing = "There is nothing in the sky. If it asks for change for the meter, we do not have any.", Films = .35f, Who = new[] { c.Extra, c.Shady, c.Cam, c.Traveller, c.Shady, c.Extra, c.Collector } }),

            At("Bangkok", "Bangkok Souvenir-bhumi", "BKKK", 13.7f, 100.7f, "Scan & Scan", Palette.Mustard, Palette.Lavender, Halls.Bangkok,
                "Nothing happened in Roswell, and you were not there. Well done. Bangkok needs somebody who can say stop.",
                Rules(c.Weapons, c.Powders, c.Fakes, c.Props, c.Animals, c.Drinks),
                new Shift { Name = "One more on top", Briefing = "Everybody has been shopping. What does not fit in the bag is on a small vehicle outside, and so is the next thing.", Who = new[] { c.Collector, c.Collector, c.Shady, c.Backpacker, c.Collector, c.Traveller, c.Extra } }),

            At("Berlin", "Berlin Eventually", "BERR", 52.4f, 13.5f, "Scanfräulein", Palette.SodaRed, Palette.Concrete, Halls.Berlin,
                "You will work in the new terminal. Until it opens, you will work next to it. Bring a book. Bring several.",
                Rules(c.Weapons, c.Powders, c.Toys, c.Drinks, c.Papers, c.NoPapers),
                new Shift { Name = "Opening soon", Briefing = "For every part that is put up, one falls down. Both are on schedule.", Who = new[] { c.Commuter, c.Patient, c.Traveller, c.Shady, c.Commuter, c.Patient, c.Shady } }),

            At("ElTooAlto", "El Too Alto", "LPUFF", -16.5f, -68.2f, "Scan Alto", Palette.Tulip, Palette.Sakura, Halls.ElTooAlto,
                "There is nothing above your new title. To make that easier to see, we have put it at four thousand metres.",
                Rules(c.Weapons, c.Powders, c.Toys, Bin(Threat.Liquid, "Drinks", "They were closed at sea level, and they remember it. In the bin, and point them away from you."), c.Papers, c.NoPapers),
                new Shift { Name = "Above the weather", Briefing = "New here: the machine updates itself. It does that while there is a bag in it. There is nobody to call, since they are updating too.", Who = new[] { c.Patient, c.Shady, c.Traveller, c.Patient, c.Collector, c.Shady, c.Backpacker, c.Traveller } },
                new Shift { Name = "Grey from the height", Briefing = "The machine has headache and sees no colours. Give it a moment, and give yourself one.", Fault = MachineFault.NoColours, Who = new[] { c.Traveller, c.Shady, c.Patient, c.Collector, c.Shady, c.Commuter, c.Backpacker } }),

            At("Maldives", "Maldives Below", "GLUB", 4.2f, 73.5f, "Aqua Scan", Palette.Lagoon, Palette.Ice, Halls.Maldives,
                "You have complained about the height. We listen to our staff. Bring rubber boots.",
                Rules(c.Weapons, c.Powders, c.Toys, Ok(Threat.Liquid, "Drinks", "You are standing in it. Let them keep a little of their own."), Police(Threat.Animal, "Animals in the luggage", "One of them may be a colleague. He works at high tide, and he wears a vest.")),
                new Shift { Name = "High tide", Briefing = "The runway is under water until this afternoon. A member of staff is directing traffic. Do not feed him.", Who = new[] { c.Shady, c.Backpacker, c.Traveller, c.Shady, c.Backpacker, c.Collector, c.Shady, c.Commuter } }),

            At("Longqueuebyen", "Longqueuebyen", "BRRRR", 78.2f, 15.5f, "Nordskan", Palette.CarpetRed, Palette.Paper, Halls.Longqueuebyen,
                "Your boots are wet, so they will freeze. That is good. They will keep their shape, and so will you.",
                Rules(c.Animals, c.Weapons, c.Powders, c.Toys, Ok(Threat.Liquid, "Drinks", "They will be solid before they reach the belt.")),
                new Shift { Name = "The next bus", Briefing = "There are two bus stops. One has a shelter, a bench and plenty of room. The other one is popular.", Who = new[] { c.Backpacker, c.Traveller, c.Shady, c.Lars, c.Backpacker, c.Shady, c.Collector, c.Traveller } }),

            At("Victoria", "Victoria Stumbles", "WHEE", -17.9f, 25.8f, "Zambeezy", Palette.Turtle, Palette.Savanna, Halls.Victoria,
                "You have waited for the bus long enough. In Victoria there is a faster way down, and no timetable.",
                Rules(c.Weapons, c.Powders, c.Toys, Police(Threat.Animal, "Animals in the luggage", "They have their own slide. Whoever hides one in a hat is skipping the queue for it."), c.Drinks),
                new Shift { Name = "Priority slide", Briefing = "The baggage slide is being used by hippos. Bags will come when they are done. They are not done.", Who = new[] { c.Shady, c.Backpacker, c.Shady, c.Traveller, c.Collector, c.Shady, c.Backpacker, c.Commuter } }),

            At("McMurky", "McMurky Field", "ICEE", -77.9f, 166.7f, "The Last Scan", Palette.ToyOrange, Palette.Paper, Halls.McMurky,
                "This is the last airport there is. After it there is only ice, and then the other side of the same airport. Dress well.",
                Rules(c.Weapons, c.Powders, c.Fakes, c.Animals, c.Papers, c.NoPapers, c.Drinks),
                new Shift { Name = "All flights", Briefing = "Everybody is here. The queue outside has been told that none of them can fly. They would like to hear it from the gate.", Who = new[] { c.Patient, c.Lars, c.Shady, c.Rob, c.Javier, c.Collector, c.Extra, c.Shady } })
        };
    }
}
