using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UIElements;
using Wayc.Game;
using Wayc.Rules;
using static Wayc.Game.Shapes;
using Object = UnityEngine.Object;

namespace Wayc.EditorTools
{
    /// <summary>
    /// Builds all placeholder content from code: props, item definitions and the checkpoint scene. Running it again
    /// replaces what it made before, so change the code, not the result, until real art takes over.
    /// </summary>
    public static partial class ContentBuilder
    {
        private const string Root = "Assets/_Game";
        private const string ItemFolder = Root + "/Content/Items";
        private const string PrefabFolder = Root + "/Prefabs";
        private const string ScenePath = Root + "/Scenes/Checkpoint.unity";

        private static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        /// <summary>Only this airport gets a new hall, and the items are left as they are. Null builds everything.</summary>
        private static string[] only;

        /// <summary>Much faster, for work on the airports. Without names it makes the halls that do not exist yet.</summary>
        [MenuItem("Wayc/Build New Airports")]
        public static void BuildNewAirports() => BuildAirports();

        public static void BuildAirports(params string[] files)
        {
            only = files;
            try { Build(); }
            finally { only = null; }
        }

        [MenuItem("Wayc/Rebuild Placeholder Content")]
        public static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            // First, because opening a scene unloads every asset that only this script still refers to.
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            MakeFont();
            ItemDefinition shirt = Item(ItemProps.Shirt(), "Shirt", V(2.1f, .54f, 2.7f));
            ItemDefinition slippers = Item(ItemProps.Slippers(), "Slippers", V(2.04f, .5f, 2.5f));
            ItemDefinition laptop = Item(ItemProps.Laptop(), "Bapple laptop", V(3.1f, .2f, 2.1f), tray: true);
            ItemDefinition pills = Item(ItemProps.PillBottle(), "Pill bottle"), syrup = Item(ItemProps.CoughSyrup(), "Cough mixture, 200 ml", default, Threat.Liquid), note = Item(ItemProps.DoctorsNote(), "Doctor's note");
            foreach (ItemDefinition medicine in new[] { pills, syrup }) Set(medicine, ("paper", note));
            ItemDefinition clippers = Item(ItemProps.NailClippers(), "Nail clippers", V(.3f, .24f, .8f));
            ItemDefinition soda = Item(ItemProps.SodaCan(), "Can of soda", V(.68f, .68f, 1.26f), Threat.Liquid);
            ItemDefinition waterPistol = Item(ItemProps.WaterPistol(), "Light pistol", V(2f, .5f, 1.7f), Threat.Replica);
            ItemDefinition knife = Item(ItemProps.ChefKnife(), "Kitchen knife", V(3.1f, .2f, .5f), Threat.Weapon);
            ItemDefinition pistol = Item(ItemProps.Pistol(), "Heavy pistol", V(2.05f, .34f, 1.5f), Threat.Weapon);
            halves = new[] { Item(ItemProps.HalfPistol(true), "Half of something, heavy", default, Threat.Weapon), Item(ItemProps.HalfPistol(false), "Half of something, with a handle", default, Threat.Weapon) };

            ItemDefinition book = Item(ItemProps.Book(), "Book", V(1.4f, .34f, 2.05f));

            ItemDefinition console = Item(ItemProps.GameConsole(), "Nontendo Glitch", V(2.46f, .32f, 1.04f));
            ItemDefinition slight = Item(ItemProps.GameConsoleSlight(), "Nontendo Glitch Slight", V(2f, .26f, .88f));
            ItemDefinition blameBoy = Item(ItemProps.BlameBoy(), "Nontendo Blame Boy", V(.9f, .34f, 1.48f));
            ItemDefinition dualScream = Item(ItemProps.DualScream(), "Nontendo Dual Scream", V(1.32f, .18f, 1.5f));

            ItemDefinition bapplephone = Item(ItemProps.Bapplephone(), "Bapplephone"), slamsmug = Item(ItemProps.Slamsmug(), "Slamsmug, slightly warm");
            ItemDefinition jeans = Item(ItemProps.Jeans(), "Jeans"), socks = Item(ItemProps.Socks(), "Socks"), underpants = Item(ItemProps.Underpants(), "Underpants");
            ItemDefinition toothbrush = Item(ItemProps.Toothbrush(), "Toothbrush"), toothpaste = Item(ItemProps.Toothpaste(), "Toothpaste, 75 ml");
            ItemDefinition shampoo = Item(ItemProps.Shampoo(), "Shampoo, 250 ml", default, Threat.Liquid);
            ItemDefinition water = Item(ItemProps.WaterBottle(), "Water, half a litre", default, Threat.Liquid);
            ItemDefinition globe = Item(ItemProps.SnowGlobe(), "Snow globe", default, Threat.Liquid);
            ItemDefinition lipstick = Item(ItemProps.Lipstick(), "Lipstick"), teddy = Item(ItemProps.TeddyBear(), "Teddy bear"), keys = Item(ItemProps.Keys(), "Keys", V(1.66f, .34f, 2.1f));
            ItemDefinition headphones = Item(ItemProps.Headphones(), "Headphones"), camera = Item(ItemProps.Camera(), "Cannot camera"), dryer = Item(ItemProps.HairDryer(), "Hair dryer");
            ItemDefinition banana = Item(ItemProps.Banana(), "Banana", default, Threat.Food), umbrella = Item(ItemProps.Umbrella(), "Umbrella");
            ItemDefinition cake = Item(ItemProps.Cake(), "Cake with nothing in it", default, Threat.Weapon);
            ItemDefinition smuggled = Item(ItemProps.NotAPistol(), "Definitely not a pistol", default, Threat.Weapon);

            ItemDefinition tshirt = Item(ItemProps.TShirt(), "T-shirt"), sweater = Item(ItemProps.Sweater(), "Sweater"), towel = Item(ItemProps.Towel(), "Towel, borrowed for ever");
            ItemDefinition sneakers = Item(ItemProps.Sneakers(), "Trainers"), belt = Item(ItemProps.TrouserBelt(), "Belt"), pillow = Item(ItemProps.NeckPillow(), "Neck pillow");
            ItemDefinition toiletBag = Item(ItemProps.ToiletBag(), "Toilet bag"), deodorant = Item(ItemProps.Deodorant(), "Deodorant, 50 ml");
            ItemDefinition brush = Item(ItemProps.HairBrush(), "Hair brush"), razor = Item(ItemProps.Razor(), "Razor");
            ItemDefinition charger = Item(ItemProps.Charger(), "Phone charger"), powerBank = Item(ItemProps.PowerBank(), "Power bank"), sunglasses = Item(ItemProps.Sunglasses(), "Sunglasses");
            ItemDefinition wallet = Item(ItemProps.Wallet(), "Wallet"), notebook = Item(ItemProps.Notebook(), "Notebook"), pen = Item(ItemProps.Pen(), "Pen");
            ItemDefinition crisps = Item(ItemProps.Crisps(), "Crisps"), chocolate = Item(ItemProps.Chocolate(), "Chocolate"), tissues = Item(ItemProps.Tissues(), "Tissues"), sandwich = Item(ItemProps.Sandwich(), "Sandwich", default, Threat.Food);
            // Has the same name as the real one, because that is what they say it is.
            ItemDefinition dummy = Item(ItemProps.LaptopDummy(), "Bapple laptop", V(3.1f, .2f, 2.1f), Threat.Dummy, true), panes = Item(ItemProps.LaptopPanes(), "Dull laptop", V(3.1f, .2f, 2.1f), Threat.None, true), plant = Item(ItemProps.PotPlant(), "Gerald, a cactus", default, Threat.Food);
            ItemDefinition copy = Item(ItemProps.DiscCopy(), "Disc with handwriting on it", default, Threat.Piracy), film = Item(ItemProps.DiscBought(), "Die Very Hard 5, on disc");
            ItemDefinition script = Item(ItemProps.FilmScript(), "Film script", default, Threat.Piracy);

            ItemDefinition clock = Item(ItemProps.AlarmClock(), "Alarm clock"), blister = Item(ItemProps.BlisterPills(), "Painkillers, one missing");
            ItemDefinition cube = Item(ItemProps.PuzzleCube(), "Puzzle cube"), knickers = Item(ItemProps.Knickers(), "Lace underwear");
            ItemDefinition cheese = Item(ItemProps.Cheese(), "Cheese, probably");
            // It says book on the outside, so that is what the label says too.
            ItemDefinition hollow = Item(ItemProps.HollowBook(), "Book", V(1.4f, .34f, 2.05f), Threat.Drugs);

            // They look like what they look like, apart from what the machine says.
            ItemDefinition heels = Item(ItemProps.Sneakers(true), "Trainers"), stuffed = Item(ItemProps.TeddyBear(true), "Teddy bear"), lining = Item(ItemProps.Lining(), "The bottom of the bag");
            ItemDefinition thermos = Item(ItemProps.Thermos(false), "Thermos flask", default, Threat.Liquid), notCoffee = Item(ItemProps.Thermos(true), "Thermos flask"), hat = Item(ItemProps.Hat(), "Hat"), tin = Item(ItemProps.BakingTin(), "Muffin tin");
            Set(hat, ("hat", true));

            // What nearly everybody brings, and then the few things that make somebody's bag their own.
            var normal = new[]
            {
                (tshirt, .55f, 2), (underpants, .35f, 2), (knickers, .2f, 1), (socks, .5f, 2), (jeans, .4f, 1), (sweater, .35f, 1), (shirt, .3f, 1), (towel, .15f, 1), (sneakers, .2f, 1), (slippers, .08f, 1),
                (toiletBag, .4f, 1), (toothbrush, .5f, 1), (toothpaste, .4f, 1), (deodorant, .35f, 1), (brush, .25f, 1), (razor, .25f, 1), (charger, .6f, 1), (keys, .45f, 1),
                (wallet, .4f, 1), (sunglasses, .3f, 1), (pen, .35f, 1), (notebook, .2f, 1), (tissues, .3f, 1), (chocolate, .2f, 1), (sandwich, .2f, 1), (crisps, .1f, 1), (belt, .2f, 1), (pillow, .08f, 1)
            };
            var own = new[]
            {
                (laptop, .22f, 1), (panes, .2f, 1), (bapplephone, .22f, 1), (slamsmug, .18f, 1), (powerBank, .22f, 1), (headphones, .18f, 1), (pills, .2f, 1), (clippers, .2f, 1), (banana, .18f, 1),
                (soda, .1f, 1), (water, .18f, 1), (shampoo, .12f, 1), (globe, .04f, 1), (lipstick, .14f, 1), (teddy, .06f, 1), (camera, .08f, 1), (dryer, .1f, 1), (umbrella, .12f, 1),
                (blister, .2f, 1), (tin, .04f, 1), (clock, .1f, 1), (cube, .08f, 1), (cheese, .08f, 1)
            };
            var usual = normal.Concat(own).Concat(new[] { (book, .35f, 1), (console, .04f, 1), (slight, .04f, 1), (blameBoy, .04f, 1), (dualScream, .04f, 1) }).ToArray();
            var reader = normal.Concat(own).Concat(new[] { (book, 1f, 2) }).ToArray();
            var gadgets = new[]
            {
                (laptop, 1f, 1), (panes, .5f, 1), (console, .9f, 1), (slight, .3f, 1), (blameBoy, .45f, 1), (dualScream, .4f, 1), (book, 1f, 1), (tshirt, .6f, 1), (shirt, .5f, 1),
                (jeans, .5f, 1), (socks, .5f, 1), (underpants, .5f, 1), (toothbrush, .6f, 1), (deodorant, .5f, 1), (charger, 1f, 2), (powerBank, .8f, 1), (keys, .5f, 1), (wallet, .5f, 1),
                (headphones, .8f, 1), (camera, .4f, 1), (bapplephone, .8f, 1), (slamsmug, .5f, 1), (soda, .3f, 1), (chocolate, .3f, 1), (cube, .5f, 1), (clock, .3f, 1)
            };
            var trouble = new[] { waterPistol, knife, pistol, hollow };
            var sneaky = new[] { knife, hollow, heels, stuffed, notCoffee, lining, heels, stuffed, notCoffee, lining };
            PassengerDefinition anyone = Passenger("Anyone", usual, trouble, .6f);
            PassengerDefinition lars = Passenger("Lars Wide Mark", reader, trouble, .5f, "Norrlänning", "1980-12-31", "Modorööööv!", People.Lars,
                new Book("ScrumBut - By the Book", "Mister Rob Bean"), new Book("Lé biblis", "Gott ze Almightie"));
            PassengerDefinition rob = Passenger("Mister Rob Bean", gadgets, trouble, .3f, "Smålänning", "1983-03-31", "I made this :)", People.Robbin,
                new Book("ScrumBut - By the Book", "Mister Rob Bean"), new Book("How we created itsGame", "Anbbin Ivepper"));
            PassengerDefinition javier = Passenger("Javier Baristo", reader, trouble, .5f, "Argentinian", "2005-06-04", "I like my coffee as my women, hot!", People.Javier,
                new Book("I will be the greatest [INSERT SOMETHING HERE] ever!", "Dolan J Droumpf"), new Book("Tis but a scratch", "Montgomery P Y Thon"));

            var figure = FigurePrefab().GetComponent<Figure>();
            var weapons = new Rule(Threat.Weapon, Verdict.Police, "Weapons", "Knives, pistols, half a pistol, and cakes with something in them. They go to the police, and so does their owner. Nail clippers are fine, however suspicious they look.");
            var toys = new Rule(Threat.Replica, Verdict.Bin, "Toy weapons", "They look real to somebody without glasses. In the bin. The police have asked us to stop calling about them.");
            var drinks = new Rule(Threat.Liquid, Verdict.Bin, "Drinks and shampoo", "More than 100 millilitres goes in the bin, also when it is only water. It is always only water.");
            var powders = new Rule(Threat.Drugs, Verdict.Police, "Hidden substances", "Pills in a pill bottle are medicine. A bag inside a book is not. The machine sees the hole, and the book opens when you tap it.");
            var downloads = new Rule(Threat.Piracy, Verdict.Ok, "Downloaded films", "Not our problem. We have asked twice, and got a very short answer.");
            var films = new Rule(Threat.Piracy, Verdict.Police, "Pirated films", "Discs with handwriting, leaked scripts and downloads. Open the laptop, turn it on and look in the folders. Nobody names a home video Like.This.CAM.avi.");
            var props = new Rule(Threat.Replica, Verdict.Ok, "Toy weapons", "Those are props. Leave them alone. Last time, forty people had to wait for a rubber duck.");
            var fakes = new Rule(Threat.Dummy, Verdict.Police, "Fake computers", "Open it and turn it on. A real one shows something, if only that the battery is empty. If the screen stays black it is a fake, and one for the police. The X-ray can tell too: cogs and a clock instead of a computer. Either is enough.");
            var fruits = new Rule(Threat.Food, Verdict.Police, "Fruit, plants and lunch", "Bananas, sandwiches and anything with roots. One pip could end an entire ecosystem. Hamsters count as fruit. Chocolate and crisps are fine, as nothing in them has ever been alive.");
            var animals = new Rule(Threat.Animal, Verdict.Police, null, null);
            var papers = new Rule(Threat.Forged, Verdict.Police, "Medicine", "Compare the bottle with the doctor's note and the passport. No note, or one that has expired: bin. Wrong name, wrong colours, far too many pills, or signed by somebody's mum: police. Painkillers in a blister pack need nothing.");
            var noPapers = new Rule(Threat.Undocumented, Verdict.Bin, null, null);
            AirportDefinition malmo = Airport("MalmoPuruts", "Malmö Puruts Airport", "MMP", 55.5f, 13.4f, "Scan-o-Matic 1", Palette.Sign, Palette.Machine, Halls.Malmo, weapons, powders, toys, drinks, downloads);
            AirportDefinition losAngeless = Airport("LosAngeless", "Los Angeless International", "LAG", 33.9f, -118.4f, "Scan-o-Rama 4K", Palette.StudioTeal, Palette.StudioWall, a => Halls.LosAngeless(a, figure), films, weapons, powders, props, drinks);
            AirportDefinition london = Airport("LondonHeathrough", "London Heathrough", "LQQ", 51.5f, -.5f, "Royal Scanner", Palette.RoyalBlue, Palette.BrickGrey, Halls.London, fakes, weapons, powders, toys, drinks);
            AirportDefinition sydknee = Airport("Sydknee", "Sydknee Kingsford Myth", "SYK", -33.9f, 151.2f, "X-Roo 2000", Palette.Umbrella, Palette.Eucalyptus, Halls.Sydknee, fruits, animals, weapons, powders, toys, drinks);

            (ItemDefinition, float, int)[] Exactly(params ItemDefinition[] items) => items.Select(i => (i, 1f, 1)).ToArray();
            var nothing = new ItemDefinition[0];
            PassengerDefinition norma = Passenger("Norma Lee Honest", Exactly(teddy, socks, toothbrush, toothpaste, banana, book), nothing, 0, "Law-abiding", "1949-05-02", "I have never even jaywalked.", People.Norma,
                new Book("A Life Without Surprises", "Norma Lee Honest"));
            PassengerDefinition les = Passenger("Les Reading", Exactly(laptop, water, jeans, bapplephone, headphones, keys), nothing, 0, "Didn't fill this in", "1991-11-31", "There were signs?", People.Les);
            PassengerDefinition con = Passenger("Con Vict", Exactly(cake, smuggled, toothbrush, socks), nothing, 0, "Cell block C", "None of your business", "I was never here.", People.Con);
            // With this seed there is room for everything the supervisor talks about.
            MissionDefinition tutorial = Mission("Tutorial", malmo, "", 3, true, new[] { norma, les, con });
            MissionDefinition ordinary = Mission("An ordinary shift", malmo, "Nothing special today. Nothing special any day.\n\nTap a line to read more about it.",
                0, false, new[] { anyone, rob, anyone, lars, anyone, javier, anyone }, .25f, .1f);

            PassengerDefinition extra = Passenger("Extra", usual.Concat(new[] { (laptop, .4f, 1), (copy, .22f, 1), (film, .4f, 1), (script, .16f, 1), (waterPistol, .15f, 1) }).ToArray(), trouble, .3f);
            PassengerDefinition cam = Passenger("Cam Ripper", Exactly(laptop, camera, copy, film, powerBank, crisps, tshirt).Concat(new[] { (copy, .8f, 2), (script, .5f, 1) }).ToArray(), nothing, 0,
                "Seat J 14", "1999-12-24, in some countries earlier", "I'm only here for the popcorn.", People.Cam);
            MissionDefinition hollywood = Mission("Quiet on set", losAngeless, "The studios have had enough. Pirated films are now the worst crime there is.\n\nTap a line to read more about it.",
                0, false, new[] { extra, cam, extra, extra, rob, extra }, .45f, 0);

            PassengerDefinition commuter = Passenger("Commuter", usual.Where(u => u.Item1 != laptop).Concat(new[] { (laptop, .6f, 1), (dummy, .35f, 1), (umbrella, .5f, 1) }).ToArray(), trouble, .25f);
            MissionDefinition turnItOn = Mission("Please turn it on", london, "We have received information. It was mostly about the weather, but also about computers.\n\nTap a line to read more about it.",
                0, false, new[] { commuter, commuter, javier, commuter, commuter, lars, commuter }, .2f, .25f);

            PassengerDefinition patient = Passenger("Patient", usual.Where(u => u.Item1 != pills && u.Item1 != laptop).Concat(new[] { (pills, .75f, 1), (syrup, .5f, 1), (laptop, .35f, 1), (tissues, .8f, 1), (thermos, .2f, 1) }).ToArray(), new[] { knife, hollow }, .15f);
            PassengerDefinition backpacker = Passenger("Backpacker", usual.Where(u => u.Item1 != banana && u.Item1 != sandwich && u.Item1 != cheese).Concat(new[] { (banana, .3f, 1), (sandwich, .22f, 1), (plant, .22f, 1), (thermos, .15f, 1) }).ToArray(), sneaky, .5f);
            MissionDefinition fruit = Mission("No fruit, mate", sydknee, "Everything here can kill you, except fruit. Fruit can kill everything else.\n\nTap a line to read more about it.",
                0, false, new[] { backpacker, backpacker, backpacker, rob, backpacker, backpacker }, .2f, .1f);

            const string Read = "\n\nTap a line to read more about it.";
            MissionDefinition first = Mission("First day", malmo, "Welcome. Your badge says Kevin. So does everybody's. Your own suitcase was put on the belt by mistake. It will be back by lunch." + Read, 0, false, new[] { anyone, rob, lars, javier }, .25f, .1f);
            PassengerDefinition traveller = Passenger("Traveller", usual.Concat(new[] { (syrup, .1f, 1), (thermos, .1f, 1), (hat, .15f, 1), (tin, .15f, 1), (copy, .05f, 1), (film, .05f, 1), (dummy, .06f, 1), (plant, .05f, 1) }).ToArray(), trouble.Concat(sneaky).ToArray(), .45f);
            PassengerDefinition shady = Passenger("Shady", normal.Concat(new[] { (hat, .5f, 1), (tin, .2f, 1), (sunglasses, .7f, 1), (thermos, .25f, 1), (teddy, .25f, 1), (laptop, .3f, 1), (dummy, .15f, 1), (bapplephone, .4f, 1), (pills, .25f, 1) }).ToArray(), sneaky, .85f);
            PassengerDefinition collector = Passenger("Collector", usual.Concat(new[] { (waterPistol, .3f, 1), (globe, .5f, 1), (film, .35f, 1), (copy, .3f, 1), (script, .2f, 1), (cheese, .4f, 1), (plant, .25f, 1) }).ToArray(), sneaky, .3f);
            var cast = new Cast
            {
                Anyone = anyone, Lars = lars, Rob = rob, Javier = javier, Extra = extra, Cam = cam, Commuter = commuter, Patient = patient, Backpacker = backpacker, Traveller = traveller, Shady = shady, Collector = collector, Norma = norma,
                Weapons = weapons, Toys = toys, Drinks = drinks, Powders = powders, Downloads = downloads, Films = films, Props = props, Fakes = fakes, Fruits = fruits, Animals = animals, Papers = papers, NoPapers = noPapers
            };

            var story = LoadOrCreate<StoryDefinition>($"{Root}/Content/Story.asset");
            var journey = new (AirportDefinition airport, string letter, MissionDefinition free, MissionDefinition shift)[]
            {
                (malmo, "You start where everybody starts.", ordinary, first),
                (losAngeless, "You have been noticed. Mostly by the cleaner, but he spoke to somebody. The sun is included in your salary.", hollywood, hollywood),
                (london, "Los Angeless says you were adequate. Over there that is an insult.", turnItOn, turnItOn),
                (sydknee, "They need somebody who can tell a banana from a snake. We said that you could.", fruit, fruit)
            };
            var world = journey.Concat(Onwards(cast)).ToArray();
            PassengerDefinition lost = Passenger("Miss Placed", Exactly(shampoo, teddy, socks, toothbrush, sweater, slippers, notebook, clock), nothing, 0, "Lost property", "Handed in 1974", "Is this yours?", People.Placed,
                new Book("The Owner's Manual to Somebody Else's Things", "Miss Placed"));
            Set(world.Single(w => w.Item1.name == Route.Last().Airport).Item4, ("finale", lost));
            // The same things, apart from the shampoo: nobody who works here would have missed that.
            PassengerDefinition passing = Passenger("Ford Warding", Exactly(teddy, socks, toothbrush, sweater, slippers, notebook, clock), nothing, 0, "Lost property", "On the way", "Not mine. Nobody's.", People.Warding);
            MissionDefinition crossing = world.Single(w => w.Item1.name == Crossing).Item4;
            Set(crossing, ("halfway", passing));
            if (passing.AllItems.FirstOrDefault(i => crossing.Protocol.For(i.Spec.Threat) != Verdict.Ok) is { } wrong) throw new System.InvalidOperationException($"{wrong.DisplayName} may not pass at {Crossing}, and everything in your suitcase must.");
            WriteStory(story, world);

            if (only == null) BuildScene(malmo, figure, story, tutorial);
            else EditorSceneManager.OpenScene(ScenePath);
            AssetDatabase.SaveAssets();
        }

        private static ItemDefinition Item(PropBuilder prop, string displayName, Vector3 size = default,
            Threat threat = Threat.None, bool tray = false)
        {
            string name = prop.Root.name;
            if (only != null && AssetDatabase.LoadAssetAtPath<ItemDefinition>($"{ItemFolder}/{name}.asset") is { } made)
            {
                Object.DestroyImmediate(prop.Root);
                return made;
            }
            if (size == default) size = SizeOf(prop.Root);
            GameObject prefab = prop.Save(PrefabFolder + "/Items");
            var item = LoadOrCreate<ItemDefinition>($"{ItemFolder}/{name}.asset");
            var data = new SerializedObject(item);
            data.FindProperty("displayName").stringValue = displayName;
            data.FindProperty("size").vector3Value = size;
            data.FindProperty("threat").intValue = (int)threat;
            data.FindProperty("requiresTray").boolValue = tray;
            data.FindProperty("prefab").objectReferenceValue = prefab;
            data.ApplyModifiedPropertiesWithoutUndo();
            return item;
        }

        /// <summary>The box around everything in an item, seen from its origin.</summary>
        private static Vector3 SizeOf(GameObject prop)
        {
            Vector3 size = Vector3.zero;
            foreach (MeshFilter part in prop.GetComponentsInChildren<MeshFilter>())
                foreach (Vector3 corner in part.sharedMesh.vertices)
                {
                    Vector3 at = part.transform.TransformPoint(corner);
                    size = Vector3.Max(size, V(Mathf.Abs(at.x) * 2, at.y, Mathf.Abs(at.z) * 2));
                }
            return size;
        }

        private static AirportDefinition Airport(string file, string displayName, string code, float latitude, float longitude, string machineName, Color accent, Color machine, System.Func<AirportDefinition, GameObject> hall, params Rule[] rules)
        {
            var airport = LoadOrCreate<AirportDefinition>($"{Root}/Content/Airports/{file}.asset");
            Set(airport, ("displayName", displayName), ("code", code), ("latitude", latitude), ("longitude", longitude), ("machineName", machineName), ("accent", accent), ("machineColour", machine));
            if (only == null || airport.Hall == null || only.Contains(file)) Set(airport, ("hall", hall(airport).GetComponent<Hall>()));
            var data = new SerializedObject(airport);
            Fill(data.FindProperty("rules"), rules);
            data.ApplyModifiedPropertiesWithoutUndo();
            return airport;
        }

        private const int TvRows = 6;
        /// <summary>Passengers who have packed nothing that is forbidden. Others may happen to, so that in all about two of three are fine.</summary>
        private const float Honest = .45f;

        private static void WriteStory(StoryDefinition story, (AirportDefinition airport, string letter, MissionDefinition free, MissionDefinition shift)[] journey)
        {
            var ranks = new[]
            {
                ("Trainee", ""),
                ("Security officer", "You get a badge of your own. It still says Kevin, but now it has a photo of Kevin."),
                ("Senior officer", "You get a chair. It does not go up or down."),
                ("Supervisor", "You are now in charge of yourself. We expect you to be strict, but fair."),
                ("Deputy manager", "You may now use the word \"synergy\". Please do not."),
                ("Assistant to the deputy manager", "This is a step up. It only sounds like a step down. We have checked with the deputy manager, who is no longer here."),
                ("Global head of bags", "Every bag in the world is now your responsibility. Statistically, one of them is open right now."),
                ("Head of security for everything", "There is nothing above this. We have looked.")
            };
            var data = new SerializedObject(story);
            SerializedProperty list = data.FindProperty("ranks");
            list.arraySize = ranks.Length;
            for (int i = 0; i < ranks.Length; i++)
            {
                list.GetArrayElementAtIndex(i).FindPropertyRelative("title").stringValue = ranks[i].Item1;
                list.GetArrayElementAtIndex(i).FindPropertyRelative("letter").stringValue = ranks[i].Item2;
            }
            list = data.FindProperty("world");
            list.arraySize = journey.Length;
            for (int i = 0; i < journey.Length; i++)
            {
                SerializedProperty place = list.GetArrayElementAtIndex(i);
                place.FindPropertyRelative("airport").objectReferenceValue = journey[i].airport;
                place.FindPropertyRelative("free").objectReferenceValue = journey[i].free;
                // The further down the list, the better the machine. Airports in the career have the one that is new there.
                int level = Route.FirstOrDefault(l => l.Airport == journey[i].airport.name)?.Level ?? 1 + i * (Wayc.Rules.Machine.Levels - 1) / (journey.Length - 1);
                Set(journey[i].airport, ("machineLevel", level));
                if (Wayc.Rules.Machine.Can(level, MachineFeature.Analyser)) ExplainTests(journey[i].airport);
            }
            list = data.FindProperty("stops");
            list.arraySize = Route.Length;
            for (int i = 0; i < Route.Length; i++)
            {
                var there = journey.Single(j => j.airport.name == Route[i].Airport);
                SerializedProperty stop = list.GetArrayElementAtIndex(i);
                stop.FindPropertyRelative("airport").objectReferenceValue = there.airport;
                stop.FindPropertyRelative("letter").stringValue = Route[i].Letter ?? there.letter;
                stop.FindPropertyRelative("rank").intValue = i / StopsPerRank;
                stop.FindPropertyRelative("passengers").intValue = Lineup.Length(i, Route[i].Passengers);
                stop.FindPropertyRelative("shift").objectReferenceValue = there.shift;
                stop.FindPropertyRelative("calm").boolValue = !Route[i].Breaks;
            }
            data.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Where there is an analyser, not everything that looks forbidden is.</summary>
        private static void ExplainTests(AirportDefinition airport)
        {
            var data = new SerializedObject(airport);
            SerializedProperty rules = data.FindProperty("rules");
            for (int i = 0; i < rules.arraySize; i++)
            {
                SerializedProperty rule = rules.GetArrayElementAtIndex(i), details = rule.FindPropertyRelative("details");
                var kind = (Threat)rule.FindPropertyRelative("kind").intValue;
                if (kind == Threat.Drugs)
                    details.stringValue = "Powder and loose pills can be anything. Look at the grains, and at what else is in the bag. Then press Test. There is one quick question for each, and a no only rules out that. Police if it is forbidden. Flour goes back, with an apology.";
                else if (kind == Threat.Forged)
                    details.stringValue = "Compare the bottle with the doctor's note and the passport. No note, or an old one: bin. Wrong name or colours, far too many pills, or signed by somebody's mum: police. Real pills mostly have the first letter of the name on. If in doubt, test them.";
            }
            data.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>What two people can have shared.</summary>
        private static ItemDefinition[] halves;

        private static MissionDefinition Mission(string displayName, AirportDefinition airport, string briefing, int seed, bool tutorial, PassengerDefinition[] cast,
            float piracy = 0, float emptyBatteries = 0, Rule[] extra = null, Threat[] dropped = null, LaptopRule laptops = LaptopRule.AsUsual, MachineFault fault = MachineFault.None, string faultNotice = "")
        {
            string file = new string(displayName.Where(char.IsLetterOrDigit).ToArray());
            var mission = LoadOrCreate<MissionDefinition>($"{Root}/Content/Missions/{file}.asset");
            Set(mission, ("displayName", displayName), ("airport", airport), ("briefing", briefing), ("seed", seed), ("tutorial", tutorial), ("piracy", piracy), ("emptyBatteries", emptyBatteries), ("faultNotice", faultNotice), ("honest", tutorial ? 0f : Honest));
            var data = new SerializedObject(mission);
            Fill(data.FindProperty("cast"), cast);
            Fill(data.FindProperty("halves"), tutorial ? new ItemDefinition[0] : halves);
            SerializedProperty rules = data.FindProperty("extraRules"), gone = data.FindProperty("droppedRules");
            rules.arraySize = extra?.Length ?? 0;
            for (int i = 0; i < rules.arraySize; i++) rules.GetArrayElementAtIndex(i).boxedValue = extra[i];
            gone.arraySize = dropped?.Length ?? 0;
            for (int i = 0; i < gone.arraySize; i++) gone.GetArrayElementAtIndex(i).intValue = (int)dropped[i];
            data.FindProperty("laptops").intValue = (int)laptops;
            data.FindProperty("fault").intValue = (int)fault;
            data.ApplyModifiedPropertiesWithoutUndo();
            int lines = airport.Protocol.With(extra ?? new Rule[0], dropped ?? new Threat[0], laptops == LaptopRule.AsUsual ? (bool?)null : laptops == LaptopRule.Alone).Briefing.Count();
            if (lines > TvRows) throw new System.InvalidOperationException($"{displayName} has {lines} rules, but the TV only has room for {TvRows}.");
            return mission;
        }

        /// <summary>Gives a part the colour of the airport, or that of its machines.</summary>
        private static void Paint(GameObject part, bool housing, float glow = 0) =>
            Set(part.AddComponent<AirportPaint>(), ("part", part.GetComponent<Renderer>()), ("housing", housing), ("glow", glow));

        /// <summary>A text that changes with the airport.</summary>
        internal static void Sign(TMP_Text text, string format, AirportDefinition airport)
        {
            var sign = text.gameObject.AddComponent<AirportSign>();
            Set(sign, ("text", text), ("format", format));
            sign.Show(airport);
        }

        private static PassengerDefinition Passenger(string displayName, (ItemDefinition item, float probability, int max)[] belongings,
            ItemDefinition[] contraband, float contrabandChance, string nationality = null, string born = null, string phrase = null,
            Appearance appearance = null, params Book[] books)
        {
            var passenger = LoadOrCreate<PassengerDefinition>($"{Root}/Content/Passengers/{displayName.Replace(" ", "")}.asset");
            var data = new SerializedObject(passenger);
            data.FindProperty("anyone").boolValue = appearance == null;
            data.FindProperty("displayName").stringValue = displayName;
            data.FindProperty("nationality").stringValue = nationality;
            data.FindProperty("dateOfBirth").stringValue = born;
            data.FindProperty("idPhrase").stringValue = phrase;
            if (appearance != null) data.FindProperty("appearance").boxedValue = appearance;
            Fill(data.FindProperty("books"), books);
            data.FindProperty("contrabandChance").floatValue = contrabandChance;
            SerializedProperty list = data.FindProperty("belongings");
            list.arraySize = belongings.Length;
            for (int i = 0; i < belongings.Length; i++)
            {
                SerializedProperty entry = list.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative("item").objectReferenceValue = belongings[i].item;
                entry.FindPropertyRelative("probability").floatValue = belongings[i].probability;
                entry.FindPropertyRelative("maxAmount").intValue = belongings[i].max;
            }
            SerializedProperty bad = data.FindProperty("contraband");
            bad.arraySize = contraband.Length;
            for (int i = 0; i < contraband.Length; i++) bad.GetArrayElementAtIndex(i).objectReferenceValue = contraband[i];
            data.ApplyModifiedPropertiesWithoutUndo();
            return passenger;
        }

        private static GameObject Machine(AirportDefinition airport, out Vector3 monitorPosition, out Vector2 monitorSize)
        {
            const float width = 9.6f, height = 6.1f, depth = 6.4f, front = -depth / 2;
            monitorSize = new Vector2(7, 4.2f);
            monitorPosition = V(-.65f, 2.95f, front - .13f);
            var b = new PropBuilder("Machine");
            // The tunnel runs along X, so the housing is a front, a back and a roof.
            Paint(b.Add(RoundedBox(width, height + .5f, .7f, .3f, 5), V(0, height / 2 - .25f, front + .3f), Palette.Machine, smoothness: .45f), true);
            Paint(b.Add(RoundedBox(width, height + .5f, .7f, .3f, 5), V(0, height / 2 - .25f, -front - .3f), Palette.Machine, smoothness: .45f), true);
            Paint(b.Add(RoundedBox(width, 2.6f, depth, .5f, 6), V(0, height - .9f, 0), Palette.Machine, smoothness: .45f), true);
            Paint(b.Add(RoundedBox(width + .16f, .34f, depth + .16f, .16f), V(0, height - .55f, 0), Palette.Sign, smoothness: .5f), false);
            b.Add(RoundedBox(width - .6f, .1f, .1f, .05f), V(0, -.18f, front - .06f), Palette.OtherLamp, glow: 1.2f);
            foreach (int side in new[] { -1, 1 })
                for (int i = 0; i < 9; i++)
                    b.Add(RoundedBox(.05f, 3.9f, .5f, .02f, 1), V(side * (width / 2 - .3f), 1.98f, -2.1f + i * .525f), Palette.Shadow, smoothness: .2f);

            b.Add(RoundedBox(monitorSize.x + .5f, monitorSize.y + .5f, .3f, .14f), V(monitorPosition.x, monitorPosition.y, front + .03f), Palette.Shadow, smoothness: .6f);
            b.Add(RoundedBox(width - .5f, 3.9f, depth - .8f, .2f), V(0, -2.3f, 0), Palette.MachineTrim, smoothness: .4f);
            Sign(b.Text("", V(2.1f, -1.25f, front + .38f), new Vector2(4.4f, .7f), 4.5f, Palette.Paper), "{2}", airport);
            Sign(b.Text("", V(-.65f, height - .55f, front - .1f), new Vector2(6, .3f), 2.6f, Palette.Paper), "{1} SECURITY", airport);
            Color[] lamps = { Palette.MetalLamp, Palette.OrganicLamp, Palette.LiquidLamp, Palette.OtherLamp };
            for (int i = 0; i < lamps.Length; i++)
            {
                Vector3 at = V(3.95f, 4.5f - i * 1.03f, front - .08f);
                b.Add(Cylinder(.36f, .12f, 32), at, Palette.MachineTrim, V(90, 0, 0), .6f, .5f);
                b.Add(Cylinder(.27f, .2f, 32), at + V(0, 0, -.05f), lamps[i], V(90, 0, 0), .8f, 0, .9f).name = "Lamp " + (XRayMaterial)i;
                b.Text((i + 1).ToString(), at + V(0, 0, -.17f), new Vector2(.4f, .4f), 3.2f, Palette.Shadow);
            }
            Transform all = b.Pivot("Show all", V(3.95f, .42f, front - .08f));
            b.Add(RoundedBox(1.02f, .5f, .12f, .05f), Vector3.zero, Palette.MachineTrim, default, .6f, .5f, parent: all);
            Transform cap = new GameObject("Cap").transform;
            cap.SetParent(all, false);
            b.Add(RoundedBox(.88f, .38f, .16f, .06f), V(0, 0, -.06f), Palette.Paper, smoothness: .6f, parent: cap);
            b.Text("0 ALL", V(0, 0, -.15f), new Vector2(.8f, .3f), 2.4f, Palette.Shadow, parent: cap);
            b.Add(Cylinder(.28f, .24f, 24), V(3.6f, height + .5f, 0), Palette.MachineTrim, smoothness: .5f);
            b.Add(Capsule(.22f, .7f), V(3.6f, height + .8f, 0), Palette.ToyOrange, smoothness: .8f, glow: .5f);

            Transform lunch = b.Pivot("Lunch", V(2.55f, -.72f, -3.55f));
            // Two slices, something between them, an apple and a flask. Only the side camera has ever seen it.
            b.Hidden(RoundedBox(1, .13f, .9f, .05f), V(0, .1f, 0), parent: lunch).XRay(XRayMaterial.Organic, .5f);
            b.Hidden(RoundedBox(1.05f, .07f, .95f, .03f), V(0, .22f, 0), parent: lunch).XRay(XRayMaterial.Organic, 1.1f);
            b.Hidden(RoundedBox(1, .13f, .9f, .05f), V(0, .34f, 0), parent: lunch).XRay(XRayMaterial.Organic, .5f);
            b.Hidden(Capsule(.28f, .62f), V(-.9f, .34f, 0), parent: lunch).XRay(XRayMaterial.Organic, .8f);
            b.Hidden(Cylinder(.02f, .22f, 8), V(-.88f, .78f, 0), parent: lunch).XRay(XRayMaterial.Other, 5);
            return b.Save(PrefabFolder);
        }

        /// <summary>What lies on top of the picture: texts, and the frame around whatever the assistant is talking about.</summary>
        private static GameObject ScreenTexts(Vector2 size)
        {
            var b = new PropBuilder("Screen texts");
            TMP_Text caption = b.Text("", V(0, size.y / 2 - .2f, 0), new Vector2(size.x - .3f, .26f), 2, Palette.Sign);
            caption.name = "Caption";
            caption.alignment = TextAlignmentOptions.Left;
            TMP_Text message = b.Text("", Vector3.zero, new Vector2(size.x - .8f, 1.6f), 5, Palette.Paper);
            message.name = "Message";
            for (int i = 0; i < 4; i++)
            {
                GameObject side = b.Add(RoundedBox(1, 1, .01f, .001f, 1), Vector3.zero, Palette.Sign, smoothness: .1f, glow: .8f);
                side.name = "Side " + i;
            }
            TMP_Text guess = b.Text("", Vector3.zero, new Vector2(2.6f, .28f), 2.2f, Palette.Sign);
            guess.name = "Guess";
            return b.Save(PrefabFolder);
        }

        /// <summary>The body scanner. Passengers walk through it on their way to the desk.</summary>
        private static GameObject BodyScanner()
        {
            const float height = 8.6f, width = 1.5f, half = 2.1f;
            var b = new PropBuilder("Body scanner");
            foreach (int side in new[] { -1, 1 })
                b.Add(RoundedBox(width, height, .34f, .12f), V(0, height / 2, side * half), Palette.Machine, smoothness: .45f);
            b.Add(RoundedBox(width, .8f, half * 2 + .34f, .14f), V(0, height - .1f, 0), Palette.Sign, smoothness: .45f);
            b.Text("BODY\nSCANNER", V(0, height - .1f, -half - .2f), new Vector2(width - .2f, .66f), 3, Palette.Paper);
            b.Text("Please do\nnot pose", V(0, 5.9f, -half - .2f), new Vector2(width - .3f, .8f), 2.4f, Palette.Shadow);
            GameObject lamp = b.Add(Capsule(.2f, .35f), V(0, height + .45f, -half + .3f), Palette.MachineTrim, smoothness: .7f, glow: .5f);
            Set(b.Root.AddComponent<Arch>(), ("lamp", lamp.GetComponent<Renderer>()));
            return b.Save(PrefabFolder);
        }

        /// <summary>A coffee machine, more or less, for everything that is not coffee.</summary>
        private static GameObject AnalyserBox()
        {
            var b = new PropBuilder("Analyser");
            b.Add(RoundedBox(3, 6, 1.9f, .2f), V(0, -3.1f, 0), Palette.MachineTrim, smoothness: .4f);
            b.Add(RoundedBox(3.1f, 2.7f, 2, .3f), V(0, 1.3f, 0), Palette.Machine, smoothness: .5f);
            Paint(b.Add(RoundedBox(3.16f, .34f, 2.06f, .12f), V(0, 2.25f, 0), Palette.Sign, smoothness: .5f), false);
            b.Text("ANALYSER", V(0, 2.25f, -1.05f), new Vector2(2.6f, .3f), 2.2f, Palette.Paper);
            b.Add(RoundedBox(1.7f, .74f, .08f, .05f), V(-.45f, 1.45f, -1.01f), Palette.Shadow, smoothness: .8f);
            TMP_Text screen = b.Text("", V(-.45f, 1.45f, -1.07f), new Vector2(1.55f, .6f), 2.6f, Palette.LiquidLamp);
            GameObject lamp = b.Add(Capsule(.2f, .46f), V(1, 2.75f, 0), Palette.MachineTrim, smoothness: .7f, glow: .5f);
            // Where the sample goes, and a drum with little glasses that spins while it thinks.
            b.Add(RoundedBox(.72f, .5f, .1f, .06f), V(.95f, 1.45f, -1.02f), Palette.Steel, smoothness: .7f, metallic: .6f);
            b.Add(RoundedBox(.5f, .1f, .06f, .02f), V(.95f, 1.45f, -1.08f), Palette.Shadow);
            b.Add(Cylinder(.86f, .1f, 36), V(-.3f, 2.7f, 0), Palette.Steel, smoothness: .7f, metallic: .6f);
            Transform drum = b.Pivot("Drum", V(-.3f, 2.78f, 0));
            b.Add(Cylinder(.7f, .22f, 32), V(0, .08f, 0), Palette.Paper, smoothness: .5f, parent: drum);
            for (int i = 0; i < 8; i++)
            {
                float turn = i * Mathf.PI / 4;
                b.Add(Capsule(.1f, .42f, 14), V(Mathf.Cos(turn) * .5f, .3f, Mathf.Sin(turn) * .5f), i == 0 ? Palette.SodaRed : i % 2 == 0 ? Palette.ConsoleTeal : Palette.ConsoleYellow, smoothness: .9f, parent: drum);
            }
            b.Text("One sample at a time.\nNo soup.", V(0, .62f, -1.05f), new Vector2(2.5f, .5f), 1.7f, Palette.Shadow);
            var touch = b.Root.AddComponent<BoxCollider>();
            touch.center = V(0, 1.6f, 0);
            touch.size = V(3.2f, 3.4f, 2.1f);
            Set(b.Root.AddComponent<AnalyserBox>(), ("lamp", lamp.GetComponent<Renderer>()), ("drum", drum), ("screen", screen));
            return b.Save(PrefabFolder);
        }

        private static GameObject Tray()
        {
            const float width = 3.7f, depth = 2.8f;
            var b = new PropBuilder("Tray");
            Vector2[] outer = RoundedRect(width, depth, .35f), inner = RoundedRect(width - .2f, depth - .2f, .27f);
            b.Add(Extrude(.08f, outer), V(0, .04f, 0), Palette.MetalLamp, smoothness: .3f).XRay(XRayMaterial.Other, .8f);
            b.Add(Ring(.42f, outer, inner), V(0, .29f, 0), Palette.MetalLamp, smoothness: .3f).XRay(XRayMaterial.Other, .8f);
            Transform floor = b.Pivot("Floor", V(0, .08f, 0));
            Set(b.Root.AddComponent<Tray>(), ("floor", floor));
            return b.Save(PrefabFolder);
        }

        private static GameObject Conveyor()
        {
            var b = new PropBuilder("Belt");
            b.Add(RoundedBox(48, .4f, 5.2f, .15f), V(0, -.22f, 0), Palette.Belt, smoothness: .25f);
            Transform ribs = b.Pivot("Ribs", Vector3.zero);
            for (int i = -16; i <= 16; i++)
                b.Add(RoundedBox(.06f, .02f, 5.1f, .01f, 1), V(i * 1.5f, -.02f, 0), Palette.Shadow, smoothness: .1f, parent: ribs);
            foreach (int side in new[] { -1, 1 })
            {
                b.Add(RoundedBox(48, .55f, .35f, .15f), V(0, -.27f, side * 2.75f), Palette.Steel, smoothness: .65f, metallic: .6f);
                for (int i = -3; i <= 3; i++)
                    b.Add(RoundedBox(.4f, 3.9f, .4f, .1f), V(i * 6.4f - .4f, -2.3f, side * 2.5f), Palette.MachineTrim, smoothness: .5f);
            }
            Transform load = b.Pivot("Load", Vector3.zero);
            Set(b.Root.AddComponent<Belt>(), ("load", load), ("ribs", ribs));
            return b.Save(PrefabFolder);
        }

        private static GameObject Bin(AirportDefinition airport)
        {
            var b = new PropBuilder("Bin");
            b.Add(Ring(2.7f, RoundedRect(2.4f, 2, .3f), RoundedRect(2.2f, 1.8f, .22f)), V(0, 1.35f, 0), Palette.ToyOrange, smoothness: .3f);
            b.Add(Extrude(.1f, RoundedRect(2.4f, 2, .3f)), V(0, .05f, 0), Palette.ToyOrange, smoothness: .3f);
            Sign(b.Text("", V(0, 1.5f, -1.02f), new Vector2(2, 1.6f), 5, Palette.Shadow), "PROPERTY OF\n{1}\nNOW", airport);
            return b.Save(PrefabFolder);
        }

        private static GameObject FigurePrefab()
        {
            var root = new GameObject("Figure");
            Set(root.AddComponent<Figure>(), ("template", PropBuilder.MaterialFor(Color.white, .2f, 0, 0)));
            PropBuilder.EnsureFolder(PrefabFolder);
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, PrefabFolder + "/Figure.prefab");
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject Tv(AirportDefinition airport)
        {
            const float width = 7.2f, height = 4.05f, front = -.26f;
            var b = new PropBuilder("Tv");
            b.Add(RoundedBox(width + .5f, height + .5f, .5f, .2f), Vector3.zero, Palette.Shadow, smoothness: .6f);
            b.Add(RoundedBox(width, height, .04f, .02f, 1), V(0, 0, front + .01f), Palette.TvPicture, smoothness: .1f, glow: .8f);
            GameObject band = b.Add(RoundedBox(width, .72f, .02f, .01f, 1), V(0, 1.6f, front - .01f), Palette.Sign, smoothness: .1f, glow: .8f);
            Paint(band, false, .8f);
            foreach (int side in new[] { -1, 1 }) b.Add(Cylinder(.07f, 8, 10), V(side * 2.6f, height / 2 + 4.2f, 0), Palette.Steel);
            TMP_Text title = b.Text("", V(0, 1.6f, front - .04f), new Vector2(width - .6f, .62f), 4.6f, Palette.Paper);
            TMP_Text body = b.Text("", V(-1.75f, -.4f, front - .04f), new Vector2(3.1f, 2.8f), 2.3f, Palette.Paper);
            body.alignment = TextAlignmentOptions.TopLeft;
            TMP_Text caption = b.Text("", V(0, -.4f, front - .04f), new Vector2(width - .6f, 2), 7, Palette.Paper);
            var buttons = new TvButton[5];
            for (int i = 0; i < buttons.Length; i++)
            {
                Transform button = b.Pivot("Button " + (i + 1), V(1.75f, .78f - i * .6f, front - .02f));
                b.Add(RoundedBox(3.1f, .5f, .06f, .03f), Vector3.zero, Palette.Paper, smoothness: .1f, glow: .3f, parent: button);
                TMP_Text label = b.Text("", V(0, 0, -.05f), new Vector2(2.8f, .42f), 2.8f, Palette.Sign, parent: button);
                button.gameObject.AddComponent<BoxCollider>().size = V(3.1f, .6f, .3f);
                Set(buttons[i] = button.gameObject.AddComponent<TvButton>(), ("label", label));
            }
            // A list to the left of the buttons, for missions and rules.
            TMP_Text aside = b.Text("", V(1.8f, .44f, front - .04f), new Vector2(3, 1.44f), 2.2f, Palette.Paper);
            aside.alignment = TextAlignmentOptions.TopLeft;
            var rows = new TvRow[TvRows];
            for (int i = 0; i < rows.Length; i++)
            {
                Transform row = b.Pivot("Row " + (i + 1), V(-1.75f, .86f - i * .52f, front - .02f));
                GameObject back = b.Add(RoundedBox(3.4f, .45f, .06f, .03f), Vector3.zero, Palette.Paper, smoothness: .1f, glow: .3f, parent: row);
                GameObject chip = b.Add(RoundedBox(.78f, .33f, .05f, .02f), V(1.25f, 0, -.03f), Palette.Steel, smoothness: .1f, glow: .3f, parent: row);
                TMP_Text label = b.Text("", V(-.42f, 0, -.05f), new Vector2(2.4f, .38f), 2.3f, Palette.Shadow, parent: row);
                label.alignment = TextAlignmentOptions.Left;
                TMP_Text stamp = b.Text("", V(1.25f, 0, -.07f), new Vector2(.7f, .28f), 1.7f, Palette.Paper, parent: row);
                row.gameObject.AddComponent<BoxCollider>().size = V(3.4f, .5f, .3f);
                var button = row.gameObject.AddComponent<TvButton>();
                Set(button, ("label", label));
                Set(rows[i] = row.gameObject.AddComponent<TvRow>(), ("button", button), ("stamp", stamp), ("chip", chip.GetComponent<Renderer>()), ("back", back.GetComponent<Renderer>()));
            }
            Transform page = b.Pivot("Map page", V(0, 0, front));
            WorldMap map = Map(b, page, new Vector2(7, 7 * 65 / 144f), V(0, .42f, -.02f));
            TMP_Text mapTitle = b.Text("", V(-1.85f, -1.34f, -.04f), new Vector2(3.3f, .36f), 2.6f, Palette.Paper, parent: page);
            TMP_Text mapText = b.Text("", V(-1.85f, -1.74f, -.04f), new Vector2(3.3f, .44f), 1.25f, Palette.Sky, parent: page);
            mapTitle.alignment = TextAlignmentOptions.Left;
            mapText.alignment = TextAlignmentOptions.TopLeft;
            var mapButtons = new TvButton[5];
            for (int i = 0; i < mapButtons.Length; i++)
            {
                bool step = i > 2;
                Vector2 area = step ? new Vector2(.42f, .5f) : new Vector2(1.08f, .6f);
                Transform button = b.Pivot("Map button " + (i + 1), step ? V(i == 3 ? -3.33f : 3.33f, -.82f, front - .06f) : V(.63f + i * 1.16f, -1.58f, front - .02f));
                button.SetParent(page, true);
                b.Add(RoundedBox(area.x, area.y, .06f, .03f), Vector3.zero, Palette.Paper, smoothness: .1f, glow: .3f, parent: button);
                TMP_Text label = b.Text("", V(0, 0, -.05f), area * .86f, 2.1f, Palette.Sign, parent: button);
                button.gameObject.AddComponent<BoxCollider>().size = V(area.x + .08f, area.y + .1f, .3f);
                Set(mapButtons[i] = button.gameObject.AddComponent<TvButton>(), ("label", label));
            }
            Transform line = b.Pivot("Queue page", V(0, 0, front));
            GameObject picture = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.DestroyImmediate(picture.GetComponent<Collider>());
            picture.name = "Queue";
            picture.transform.SetParent(line, false);
            picture.transform.localPosition = V(0, .46f, -.02f);
            picture.transform.localScale = V(width - .5f, (width - .5f) * 224 / 1280, 1);
            picture.GetComponent<Renderer>().sharedMaterial = QueueMaterial();
            TMP_Text words = b.Text("", V(0, -1, -.04f), new Vector2(width - .6f, 1.5f), 4.4f, Palette.Paper, parent: line);
            line.gameObject.SetActive(false);
            var queue = b.Root.AddComponent<QueueScreen>();
            Set(queue, ("page", line.gameObject), ("picture", picture.GetComponent<Renderer>()), ("words", words), ("caption", caption), ("look", AssetDatabase.LoadAssetAtPath<PanelSettings>(Root + "/UI/Screen.asset")));
            b.Root.AddComponent<BoxCollider>().size = V(width + .5f, height + .5f, .4f);
            Transform screen = b.Pivot("Screen", V(0, 0, front));
            var tv = b.Root.AddComponent<Tv>();
            Set(tv, ("title", title), ("body", body), ("caption", caption), ("aside", aside), ("band", band), ("mapPage", page.gameObject), ("map", map), ("mapTitle", mapTitle), ("mapText", mapText), ("screen", screen), ("size", new Vector2(width, height)), ("queue", queue));
            var data = new SerializedObject(tv);
            Fill(data.FindProperty("buttons"), buttons);
            Fill(data.FindProperty("rows"), rows);
            Fill(data.FindProperty("mapButtons"), mapButtons);
            data.ApplyModifiedPropertiesWithoutUndo();
            Sign(b.Text("", V(0, -height / 2 - .13f, front), new Vector2(3, .14f), 1, Palette.Steel), "PROPERTY OF {1}. DO NOT CHANGE THE CHANNEL.", airport);
            return b.Save(PrefabFolder);
        }

        private static void BuildScene(AirportDefinition airport, Figure figure, StoryDefinition story, MissionDefinition tutorial)
        {
            GameObject machine = Place(Machine(airport, out Vector3 monitorPosition, out Vector2 monitorSize), V(Belt.Machine, 0, 0));
            Belt belt = Place(Conveyor(), Vector3.zero).GetComponent<Belt>();
            var tv = Place(Tv(airport), V(11.9f, 8.3f, 7)).GetComponent<Tv>();
            GameObject bin = Place(Bin(airport), V(4.7f, -4.2f, -4.2f));
            Transform mouth = new GameObject("Mouth").transform;
            mouth.SetParent(bin.transform, false);
            mouth.localPosition = V(0, .8f, 0);

            GameObject monitor = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.DestroyImmediate(monitor.GetComponent<Collider>());
            monitor.name = "Monitor";
            monitor.transform.SetParent(machine.transform, false);
            monitor.transform.localPosition = monitorPosition;
            monitor.transform.localScale = V(monitorSize.x, monitorSize.y, 1);
            monitor.GetComponent<Renderer>().sharedMaterial = MonitorMaterial();

            var scannerObject = new GameObject("X-ray source");
            scannerObject.transform.SetParent(machine.transform, false);
            scannerObject.transform.localPosition = V(0, 5, 0);
            scannerObject.transform.localRotation = Quaternion.Euler(90, 0, 0);
            var scanner = scannerObject.AddComponent<XRayScanner>();
            Set(scanner, ("thicknessShader", Shader.Find("Hidden/Wayc/XRayThickness")), ("monitor", monitor.GetComponent<Renderer>()),
                ("contents", belt.transform.Find("Load")), ("lunch", machine.transform.Find("Lunch")), ("area", monitorSize));
            GameObject texts = Place(ScreenTexts(monitorSize), machine.transform.position + monitorPosition + V(0, 0, -.04f));
            var gate = Place(BodyScanner(), V(5.2f, -4.2f, 5.2f)).GetComponent<Arch>();
            var analyser = Place(AnalyserBox(), V(15.2f, -.1f, 3.9f)).GetComponent<AnalyserBox>();

            Transform showAll = machine.transform.Find("Show all");
            showAll.gameObject.AddComponent<BoxCollider>().size = V(1.2f, .8f, .6f);
            Set(showAll.gameObject.AddComponent<ShowAllButton>(), ("scanner", scanner), ("cap", showAll.Find("Cap")));
            monitor.AddComponent<BoxCollider>().size = V(1, 1, .1f);

            Color[] colours = { Palette.MetalLamp, Palette.OrganicLamp, Palette.LiquidLamp, Palette.OtherLamp };
            for (int i = 0; i < colours.Length; i++)
            {
                Transform lamp = machine.transform.Find("Lamp " + (XRayMaterial)i);
                var button = new GameObject($"{(XRayMaterial)i} button");
                button.transform.SetParent(machine.transform, false);
                button.transform.localPosition = lamp.localPosition;
                button.AddComponent<BoxCollider>().size = V(1.2f, 1.02f, .6f);
                Set(button.AddComponent<LampButton>(), ("scanner", scanner), ("material", i), ("lamp", lamp.GetComponent<Renderer>()), ("colour", colours[i]));
            }

            Light();
            Camera camera = NewCamera("Main Camera", null);
            camera.tag = "MainCamera";
            camera.gameObject.AddComponent<AudioListener>();
            camera.GetUniversalAdditionalCameraData().renderPostProcessing = true;
            camera.GetUniversalAdditionalCameraData().antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            Transform hand = new GameObject("Hand").transform;
            hand.SetParent(camera.transform, false);
            hand.localPosition = V(-.95f, .15f, 7.5f);
            var rig = camera.gameObject.AddComponent<CameraRig>();
            Set(rig, ("hand", hand), ("monitor", monitor.transform));

            var booth = new GameObject("Photo booth").AddComponent<PassportPhoto>();
            booth.transform.position = V(0, -200, 0);
            Camera boothCamera = NewCamera("Booth camera", booth.transform);
            boothCamera.fieldOfView = 24;
            boothCamera.farClipPlane = 40;
            boothCamera.backgroundColor = Palette.Sky;
            boothCamera.enabled = false;
            Set(booth, ("booth", boothCamera), ("figurePrefab", figure));

            var snapshot = new GameObject("Snapshot").AddComponent<Snapshot>();
            Camera lens = NewCamera("Lens", snapshot.transform);
            lens.fieldOfView = 38;
            lens.farClipPlane = 200;
            lens.enabled = false;
            Set(snapshot, ("lens", lens));

            var game = new GameObject("Checkpoint");
            var hud = NewHud();
            var pointer = game.AddComponent<PointerInput>();
            Set(pointer, ("actions", AssetDatabase.LoadAssetAtPath<InputActionAsset>(Root + "/Runtime/Controls.inputactions")), ("hud", hud));
            var handling = game.AddComponent<Handling>();
            var sounds = game.AddComponent<Sounds>();
            Set(handling, ("rig", rig), ("sounds", sounds));
            var xray = game.AddComponent<XRayMachine>();
            Set(xray, ("scanner", scanner), ("belt", belt), ("sounds", sounds), ("caption", texts.transform.Find("Caption").GetComponent<TMP_Text>()),
                ("message", texts.transform.Find("Message").GetComponent<TMP_Text>()), ("guess", texts.transform.Find("Guess").GetComponent<TMP_Text>()));
            var sides = new SerializedObject(xray);
            Fill(sides.FindProperty("frame"), Enumerable.Range(0, 4).Select(i => texts.transform.Find("Side " + i)).ToArray());
            sides.ApplyModifiedPropertiesWithoutUndo();
            var checkpoint = game.AddComponent<Checkpoint>();
            var surroundings = game.AddComponent<Surroundings>();
            Set(surroundings, ("first", airport), ("tv", tv), ("rig", rig));
            Set(checkpoint, ("screen", DeviceScreen()), ("surroundings", surroundings), ("snapshot", snapshot), ("figurePrefab", figure), ("trayPrefab", Tray().GetComponent<Tray>()),
                ("belt", belt), ("handling", handling), ("pointer", pointer), ("hud", hud), ("rig", rig), ("photo", booth),
                ("sounds", sounds), ("scanner", scanner), ("machine", xray), ("arch", gate), ("box", analyser), ("queueScreen", tv.GetComponent<QueueScreen>()), ("bin", mouth),
                ("lamps", machine.transform.Find("Lamp Metal")), ("monitor", monitor.transform));
            var menu = game.AddComponent<TvMenu>();
            Set(menu, ("tv", tv), ("rig", rig), ("checkpoint", checkpoint), ("pointer", pointer), ("hud", hud), ("sounds", sounds),
                ("tutorial", tutorial), ("story", story));
            var data = new SerializedObject(checkpoint);
            Fill(data.FindProperty("bagPrefabs"), ItemProps.Suitcases(PrefabFolder + "/Bags", out int ordinary).Select(bag => bag.GetComponent<Bag>()).ToArray());
            data.FindProperty("ordinaryBags").intValue = ordinary;
            Fill(data.FindProperty("kioskBooks"), new[]
            {
                new Book("Hur jag lärde mig att andas", "Kristina Hysterisk"), new Book("Vem fan är Donald J Duck?", "Kristina Lögn"),
                new Book("Standing in Line: A Memoir", "Stan Dby"), new Book("War and Peas", "Leo Tallstory"), new Book("Fifty Shades of Luggage", "Lou Gage"),
                new Book("The Old Man and the Seat", "Ernest Legroom"), new Book("How to Pack Light, Volumes 1-12", "Carrie Onn"),
                new Book("Who Moved My Gate?", "Di Layed"), new Book("Everyone Dies at the End", "Spoyle R. Alert"), new Book("Learn to Fly in 24 Hours", "Otto Pilot")
            });
            data.ApplyModifiedPropertiesWithoutUndo();

            PropBuilder.EnsureFolder(Root + "/Scenes");
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        }

        private static Camera NewCamera(string name, Transform parent)
        {
            var camera = new GameObject(name).AddComponent<Camera>();
            camera.transform.SetParent(parent, false);
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Palette.Wall;
            camera.GetUniversalAdditionalCameraData().renderPostProcessing = false;
            return camera;
        }

        private static Hud NewHud()
        {
            string path = Root + "/UI/Panel.asset";
            var panel = LoadOrCreate<PanelSettings>(path);
            panel.themeStyleSheet = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(Root + "/UI/Theme.tss");
            panel.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            panel.referenceResolution = new Vector2Int(1600, 900);
            panel.match = .5f;
            EditorUtility.SetDirty(panel);
            var document = new GameObject("Hud").AddComponent<UIDocument>();
            document.panelSettings = panel;
            document.visualTreeAsset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(Root + "/UI/Hud.uxml");
            return document.gameObject.AddComponent<Hud>();
        }

        private static DeviceScreen DeviceScreen()
        {
            var panel = LoadOrCreate<PanelSettings>(Root + "/UI/Screen.asset");
            panel.themeStyleSheet = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(Root + "/UI/Theme.tss");
            panel.scaleMode = PanelScaleMode.ConstantPixelSize;
            panel.clearColor = true;
            EditorUtility.SetDirty(panel);
            var document = new GameObject("Device screen").AddComponent<UIDocument>();
            document.enabled = false;
            var screen = document.gameObject.AddComponent<DeviceScreen>();
            Set(screen, ("settings", panel), ("style", AssetDatabase.LoadAssetAtPath<StyleSheet>(Root + "/UI/Screen.uss")));
            return screen;
        }

        private static void MakeFont()
        {
            if (AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(PropBuilder.FontPath) != null) return;
            var source = AssetDatabase.LoadAssetAtPath<Font>(Root + "/Fonts/Roboto-Black.ttf");
            TMP_FontAsset font = TMP_FontAsset.CreateFontAsset(source, 72, 8, GlyphRenderMode.SDFAA, 1024, 1024);
            font.TryAddCharacters(new string(Enumerable.Range(32, 95).Concat(Enumerable.Range(161, 95)).Select(i => (char)i).ToArray()));
            // Otherwise every new letter seen while playing would change the asset.
            font.atlasPopulationMode = AtlasPopulationMode.Static;
            AssetDatabase.CreateAsset(font, PropBuilder.FontPath);
            font.atlasTexture.name = "Atlas";
            font.material.name = "Material";
            AssetDatabase.AddObjectToAsset(font.atlasTexture, font);
            AssetDatabase.AddObjectToAsset(font.material, font);
        }

        /// <summary>Fills in serialized fields by name.</summary>
        internal static void Set(Object target, params (string name, object value)[] fields)
        {
            var data = new SerializedObject(target);
            foreach ((string name, object value) in fields)
            {
                SerializedProperty field = data.FindProperty(name);
                switch (value)
                {
                    case Object thing: field.objectReferenceValue = thing; break;
                    case string text: field.stringValue = text; break;
                    case bool yes: field.boolValue = yes; break;
                    case int number: field.intValue = number; break;
                    case float number: field.floatValue = number; break;
                    case Vector2 vector: field.vector2Value = vector; break;
                    case Vector3 vector: field.vector3Value = vector; break;
                    case Color colour: field.colorValue = colour; break;
                    default: throw new System.ArgumentException($"{target.GetType().Name}.{name} got {value ?? "nothing"}.");
                }
            }
            data.ApplyModifiedPropertiesWithoutUndo();
        }

        internal static void Fill<T>(SerializedProperty list, T[] values)
        {
            list.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++)
            {
                SerializedProperty element = list.GetArrayElementAtIndex(i);
                if (values[i] is Object thing) element.objectReferenceValue = thing;
                else element.boxedValue = values[i];
            }
        }

        private static void Light()
        {
            var sun = new GameObject("Morning sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color32(0xFF, 0xF2, 0xDC, 255);
            sun.intensity = 1.45f;
            sun.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(44, 32, 0);
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color32(0xA9, 0xBE, 0xD8, 255);
            RenderSettings.ambientEquatorColor = new Color32(0x8D, 0x93, 0xA0, 255);
            RenderSettings.ambientGroundColor = new Color32(0x5C, 0x50, 0x50, 255);

            string path = Root + "/Art/CheckpointVolume.asset";
            AssetDatabase.DeleteAsset(path);
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, path);
            Effect<Tonemapping>(profile).mode.Override(TonemappingMode.Neutral);
            var bloom = Effect<Bloom>(profile);
            bloom.intensity.Override(.3f);
            bloom.threshold.Override(1.1f);
            Effect<Vignette>(profile).intensity.Override(.2f);
            var colour = Effect<ColorAdjustments>(profile);
            colour.postExposure.Override(.3f);
            colour.saturation.Override(12);
            colour.contrast.Override(8);
            var volume = new GameObject("Look").AddComponent<Volume>();
            volume.sharedProfile = profile;
        }

        private static T Effect<T>(VolumeProfile profile) where T : VolumeComponent
        {
            T effect = profile.Add<T>();
            AssetDatabase.AddObjectToAsset(effect, profile);
            return effect;
        }

        private static Material QueueMaterial()
        {
            const string path = Root + "/Art/Queue.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null) AssetDatabase.CreateAsset(material = new Material(Shader.Find("Universal Render Pipeline/Unlit")), path);
            return material;
        }

        private static Material MonitorMaterial()
        {
            string path = Root + "/Art/Monitor.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            var defaults = new Material(Shader.Find("Wayc/XRayMonitor"));
            if (material == null) AssetDatabase.CreateAsset(material = defaults, path);
            else material.CopyPropertiesFromMaterial(defaults);
            return material;
        }

        private static GameObject Place(GameObject prefab, Vector3 position)
        {
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            instance.transform.position = position;
            return instance;
        }

        private static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null) return asset;
            PropBuilder.EnsureFolder(path.Substring(0, path.LastIndexOf('/')));
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }
    }
}
