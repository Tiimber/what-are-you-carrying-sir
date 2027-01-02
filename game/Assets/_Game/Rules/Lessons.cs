using System.Collections.Generic;

namespace Wayc.Rules
{
    /// <summary>What the supervisor says. Written, not spoken: they are in another room, with their coffee.</summary>
    public static class Lessons
    {
        public const string Smuggled = "NotAPistol", Computer = "Laptop", Drink = "WaterBottle";

        /// <summary>For three passengers: one with nothing to hide, one who has not read the signs, and one in stripes.</summary>
        public static readonly IReadOnlyList<Lesson> Tutorial = new[]
        {
            new Lesson(Signal.Arrived, 0, null, "belt",
                new Prompt("Welcome to your first day. I am your supervisor. I will be brief, because my coffee is getting cold."),
                new Prompt("This is Norma. She looks harmless, but so did the last one. Hold the forward button, or the space bar, to run her bag into the machine.", Signal.Scanned, Spot.BeltForward)),
            new Lesson(Signal.Scanned, 0, null, "materials",
                new Prompt("On the screen, blue is metal, orange is organic and green is liquid. Everything else is pale.", Signal.Acknowledged, Spot.Monitor),
                new Prompt("Too much on top of each other? Tap a lamp, or press 1 to 4, to hide a material. 0 brings everything back.", Signal.Filtered, Spot.Lamps),
                new Prompt("For a closer look, tap the screen or press Z. The same again takes you back.", Signal.Zoomed, Spot.Monitor),
                new Prompt("Nothing wrong in there. Run the belt on. It stops by itself at your desk.", Signal.AtDesk, Spot.BeltForward)),
            new Lesson(Signal.AtDesk, 0, null, "desk",
                new Prompt("Let us have a look anyway. It is what we are paid for. Open the bag.", Signal.Opened, Spot.Open)),
            new Lesson(Signal.Opened, 0, null, "opening",
                new Prompt("Pick something up. Anything.", Signal.Picked, Spot.Bag)),
            new Lesson(Signal.Picked, 0, null, null,
                new Prompt("Drag to turn it around. Things look different from behind.", Signal.LookedAt),
                new Prompt("Harmless. Press OK, and it goes back.", Signal.Approved, Spot.Ok),
                new Prompt("You don't have to check everything. What you never touch counts as OK. So does what you never noticed."),
                new Prompt("That will do. Run the belt forward to let her go.", Signal.Left, Spot.BeltForward)),

            new Lesson(Signal.Arrived, 1, null, null,
                new Prompt("Next. This one has not read the signs. They never read the signs. Scan the bag.", Signal.Scanned, Spot.BeltForward)),
            new Lesson(Signal.Scanned, 1, null, null,
                new Prompt("A lot of green, so more than 100 millilitres. And a laptop, which hides whatever is under it.", Signal.Acknowledged, Spot.Monitor),
                new Prompt("Take the bag to your desk and open it.", Signal.Opened, Spot.BeltForward)),
            new Lesson(Signal.Opened, 1, null, "laptop",
                new Prompt("Pick up the laptop.", Signal.Picked, Spot.Item, Computer),
                new Prompt("Laptops are scanned alone. Press Tray to send it around again.", Signal.SentToTray, Spot.Tray, Computer),
                new Prompt("Now pick up the water.", Signal.Picked, Spot.Item, Drink),
                new Prompt("Half a litre. It could be anything. It is water. Press Bin.", Signal.Binned, Spot.Bin, Drink),
                new Prompt("Run the belt until the tray has passed the machine and stops here.", Signal.TrayAtDesk, Spot.BeltForward),
                new Prompt("Only a laptop. Tap it and press OK.", Signal.Approved, Spot.Item, Computer),
                new Prompt("Run the belt forward to let him go.", Signal.Left, Spot.BeltForward)),
            new Lesson(Signal.Binned, 1, Drink, "liquid"),

            new Lesson(Signal.Arrived, 2, null, null,
                new Prompt("Now. I am not saying anything. I am only saying: stripes."),
                new Prompt("Scan the bag, please.", Signal.Scanned, Spot.BeltForward)),
            new Lesson(Signal.Scanned, 2, null, null,
                new Prompt("There is a file in that cake. And the other thing is not a sandwich.", Signal.Acknowledged, Spot.Monitor),
                new Prompt("Take the bag to your desk and open it.", Signal.Opened, Spot.BeltForward)),
            new Lesson(Signal.Opened, 2, null, null,
                new Prompt("Pick up the one with the note on it.", Signal.Picked, Spot.Item, Smuggled)),
            new Lesson(Signal.Picked, 2, Smuggled, "weapon",
                new Prompt("Read the note. I wish they all came with one."),
                new Prompt("Weapons go to the police, and so does their owner. Toys and drinks only go in the bin. Press Police.", Signal.Police, Spot.Police)),
            new Lesson(Signal.Police, 2, null, null,
                new Prompt("Well done. You are now fully trained. I am as surprised as you are."))
        };

        /// <summary>Said in any mission, the first time something turns up.</summary>
        public static readonly IReadOnlyList<Lesson> Introductions = new[]
        {
            new Lesson(Signal.Arrived, null, null, "belt", new Prompt("Hold the forward button, or the space bar, to run the bag through the X-ray.", Signal.Scanned, Spot.BeltForward)),
            new Lesson(Signal.Scanned, null, null, "materials", new Prompt("Blue is metal, orange is organic, green is liquid. Tap a lamp, or press 1 to 4, to hide one. 0 brings all back.", Signal.Acknowledged, Spot.Lamps),
                new Prompt("For a closer look, tap the screen or press Z. The same again takes you back.", Signal.Acknowledged, Spot.Monitor)),
            new Lesson(Signal.AtDesk, null, null, "desk", new Prompt("Open the bag to check it by hand, or run the belt forward to let them go.", Signal.Opened, Spot.Open)),
            new Lesson(Signal.Opened, null, null, "opening", new Prompt("Tap an item to pick it up. Drag to turn it around. Tap beside it to put it back.", Signal.Picked, Spot.Bag)),
            new Lesson(Signal.Opened, null, null, "queue", new Prompt("The queue is in the upper left corner. It grows while you search. When it is full, somebody misses their flight.")),
            new Lesson(Signal.Picked, null, "laptop", "laptop", new Prompt("Your first laptop. It has to be scanned alone: press Tray, and run the belt until it comes back.", Signal.Acknowledged, Spot.Tray)),
            new Lesson(Signal.Picked, null, "liquid", "liquid", new Prompt("More than 100 millilitres. It goes in the bin, whatever they say it is.", Signal.Acknowledged, Spot.Bin)),
            new Lesson(Signal.Picked, null, "replica", "replica", new Prompt("It is a toy, but it looks like a weapon. Toys like that go in the bin. The police have asked us to stop calling.", Signal.Acknowledged, Spot.Bin)),
            new Lesson(Signal.Picked, null, "weapon", "weapon", new Prompt("That is a weapon. Weapons go to the police, and so does their owner.", Signal.Acknowledged, Spot.Police)),
            new Lesson(Signal.Picked, null, "piracy", "piracy", new Prompt("An illegal copy. Around here, that is the worst thing you can have in a bag. Call the police.", Signal.Acknowledged, Spot.Police)),
            new Lesson(Signal.Picked, null, "food", "food", new Prompt("Fruit. Or worse, a plant. Here it could end an entire ecosystem before lunch. Call the police.", Signal.Acknowledged, Spot.Police)),
            new Lesson(Signal.Picked, null, "laptop", "screens", new Prompt("You can look inside, too. Tap the laptop to open it, and tap again to turn it on.")),
            new Lesson(Signal.Picked, null, "Bapplephone", "phones", new Prompt("Tap the phone to turn it on. Be careful with what you press. Or don't.")),
            new Lesson(Signal.Picked, null, "medicine", "medicine", new Prompt("Medicine. Compare the label with the passport and the doctor's note. Tap the bottle to see the pills."),
                new Prompt("No note, or one that has expired: bin. A note that lies, or is signed by somebody's mum: police.")),
            new Lesson(Signal.Picked, null, "DoctorsNote", "doctor's note", new Prompt("A doctor's note. There is a copy below the passport now, to compare with the medicine.")),
            new Lesson(Signal.Picked, null, "hideout", "hideout", new Prompt("The X-ray showed something in there. Tap it. Heels, bears, hats and linings open, if you ask them.")),
            new Lesson(Signal.Picked, null, "HairDryer", "hair dryer", new Prompt("It looks like a pistol in the X-ray. It is a hair dryer. We have apologised to many people.")),
            new Lesson(Signal.Picked, null, "Lipstick", "lipstick", new Prompt("It looks like a bullet in the X-ray. That is why we open bags before we shout.")),
            new Lesson(Signal.Picked, null, "Toothpaste", "small liquid", new Prompt("75 millilitres. Under 100 is allowed. Read the label, they never lie."))
        };

        /// <summary>What a better machine can do, the first time there is a bag in one.</summary>
        public static IEnumerable<Lesson> About(int machine)
        {
            foreach ((MachineFeature feature, string text) in Machines)
                if (Machine.Can(machine, feature))
                    yield return new Lesson(feature == MachineFeature.BodyScanner ? Signal.BodyScanned : Signal.Scanned, null, null, "machine " + feature, new Prompt(text));
            if (Machine.LetsAside(machine))
                yield return new Lesson(Signal.Tested, null, null, "aside", new Prompt("You can ask them to step aside while it thinks, and take the next one. There is room for one. Do not forget them. We did, once."));
            if (Machine.HasOtherRoom(machine))
                yield return new Lesson(Signal.Tested, null, null, "other room", new Prompt("When the answer is unclear you can send them to the other room. If you are right, they stay there. If you are wrong, we will hear about it."));
        }

        private static readonly (MachineFeature, string)[] Machines =
        {
            (MachineFeature.Print, "This machine prints. Go close to the picture and press Print, and you can look at it with the bag open. Three sheets per bag. Paper is not free."),
            (MachineFeature.SideView, "There is a second camera, from the side. Close to the picture, tap the small one to swap them. Ignore the sandwich. It is yours."),
            (MachineFeature.DensityAlarm, "Red stripes mark whatever the rays cannot get through. It can be lead. It is usually cheese."),
            (MachineFeature.Analyser, "We have an analyser for powders and pills. Hold something and press Test. You get one quick question for each thing, and a no only rules out that. Everything takes longer, and is certain."),
            (MachineFeature.SharpPicture, "Sharper than before. Go close, and then tap the picture to get even closer. You can read people's diaries. Please do it quietly."),
            (MachineFeature.Peel, "Close to the picture, drag down to peel it layer by layer. Drag up to put the layers back. The owner should not feel anything."),
            (MachineFeature.BodyScanner, "The passengers are scanned as well, on the left. Tap a spot to ask for whatever it is. It only shows a drawing. We had complaints, from the officers."),
            (MachineFeature.Turn, "Close to the picture, drag sideways to turn the whole bag around. Not too fast. It has been eating."),
            (MachineFeature.Assistant, "We have bought an assistant. It tells you what is in the bag, and it is never in doubt. It is wrong one time in five."),
            (MachineFeature.Updates, "This machine can do everything. It also installs updates, for every third passenger. We have asked it not to.")
        };
    }
}
