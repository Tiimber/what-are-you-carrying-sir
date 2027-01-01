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

        private static IEnumerable<(AirportDefinition, string, MissionDefinition, MissionDefinition[])> Onwards(Cast c) => From5(c).Concat(From10(c));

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
    }
}
