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
    public static class ContentBuilder
    {
        private const string Root = "Assets/_Game";
        private const string ItemFolder = Root + "/Content/Items";
        private const string PrefabFolder = Root + "/Prefabs";
        private const string ScenePath = Root + "/Scenes/Checkpoint.unity";

        private static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        [MenuItem("Wayc/Rebuild Placeholder Content")]
        public static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            // First, because opening a scene unloads every asset that only this script still refers to.
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            MakeFont();
            ItemDefinition shirt = Item(ItemProps.Shirt(), "Shirt", V(2.1f, .36f, 2.6f));
            ItemDefinition slippers = Item(ItemProps.Slippers(), "Slippers", V(2.04f, .5f, 2.5f));
            ItemDefinition laptop = Item(ItemProps.Laptop(), "Bapple laptop", V(3.1f, .2f, 2.1f), tray: true);
            ItemDefinition pills = Item(ItemProps.PillBottle(), "Pill bottle", V(.56f, .56f, .94f));
            ItemDefinition clippers = Item(ItemProps.NailClippers(), "Nail clippers", V(.3f, .24f, .8f));
            ItemDefinition soda = Item(ItemProps.SodaCan(), "Can of soda", V(.68f, .68f, 1.26f), Verdict.Bin, Threat.Liquid);
            ItemDefinition waterPistol = Item(ItemProps.WaterPistol(), "Water pistol", V(2f, .5f, 1.7f), Verdict.Bin, Threat.Replica);
            ItemDefinition knife = Item(ItemProps.ChefKnife(), "Kitchen knife", V(3.1f, .2f, .5f), Verdict.Police, Threat.Weapon);
            ItemDefinition pistol = Item(ItemProps.Pistol(), "Pistol", V(2.05f, .34f, 1.5f), Verdict.Police, Threat.Weapon);

            ItemDefinition book = Item(ItemProps.Book(), "Book", V(1.4f, .34f, 2.05f));

            ItemDefinition console = Item(ItemProps.GameConsole(), "Nontendo Glitch", V(2.46f, .32f, 1.04f));
            ItemDefinition slight = Item(ItemProps.GameConsoleSlight(), "Nontendo Glitch Slight", V(2f, .26f, .88f));
            ItemDefinition blameBoy = Item(ItemProps.BlameBoy(), "Nontendo Blame Boy", V(.9f, .34f, 1.48f));
            ItemDefinition dualScream = Item(ItemProps.DualScream(), "Nontendo Dual Scream", V(1.32f, .18f, 1.5f));

            var usual = new[] { (shirt, .55f, 4), (slippers, .4f, 1), (laptop, .6f, 1), (pills, .4f, 1), (clippers, .4f, 1), (soda, .35f, 1), (book, .45f, 1), (console, .1f, 1), (slight, .08f, 1), (blameBoy, .08f, 1), (dualScream, .08f, 1) };
            var reader = new[] { (shirt, .4f, 3), (slippers, .2f, 1), (laptop, .5f, 1), (pills, .3f, 1), (clippers, .4f, 1), (soda, .3f, 1), (book, 1f, 2) };
            var gadgets = new[] { (laptop, 1f, 1), (laptop, .35f, 1), (console, .9f, 1), (slight, .3f, 1), (blameBoy, .45f, 1), (dualScream, .4f, 1), (shirt, .6f, 3), (slippers, .2f, 1), (pills, .2f, 1), (clippers, .2f, 1), (soda, .35f, 1), (book, 1f, 1) };
            var trouble = new[] { waterPistol, knife, pistol };
            PassengerDefinition anyone = Passenger("Anyone", usual, trouble, .6f);
            PassengerDefinition lars = Passenger("Lars Wide Mark", reader, trouble, .5f, "Norrlänning", "1980-12-31", "Modorööööv!", People.Lars,
                new Book("ScrumBut - By the Book", "Mister Rob Bean"), new Book("Lé biblis", "Gott ze Almightie"));
            PassengerDefinition rob = Passenger("Mister Rob Bean", gadgets, trouble, .3f, "Smålänning", "1983-03-31", "I made this :)", People.Robbin,
                new Book("ScrumBut - By the Book", "Mister Rob Bean"), new Book("How we created itsGame", "Anbbin Ivepper"));
            PassengerDefinition javier = Passenger("Javier Baristo", reader, trouble, .5f, "Argentinian", "2005-06-04", "I like my coffee as my women, hot!", People.Javier,
                new Book("I will be the greatest [INSERT SOMETHING HERE] ever!", "Dolan J Droumpf"), new Book("Tis but a scratch", "Montgomery P Y Thon"));

            var airport = LoadOrCreate<AirportDefinition>($"{Root}/Content/Airports/MalmoPuruts.asset");
            Set(airport, ("displayName", "Malmö Puruts Airport"), ("code", "MMP"), ("machineName", "Scan-o-Matic 1"));

            BuildScene(airport, new[] { anyone, rob, anyone, lars, anyone, javier, anyone });
            AssetDatabase.SaveAssets();
        }

        private static ItemDefinition Item(PropBuilder prop, string displayName, Vector3 size,
            Verdict verdict = Verdict.Ok, Threat threat = Threat.None, bool tray = false)
        {
            string name = prop.Root.name;
            GameObject prefab = prop.Save(PrefabFolder + "/Items");
            var item = LoadOrCreate<ItemDefinition>($"{ItemFolder}/{name}.asset");
            var data = new SerializedObject(item);
            data.FindProperty("displayName").stringValue = displayName;
            data.FindProperty("size").vector3Value = size;
            data.FindProperty("correctVerdict").intValue = (int)verdict;
            data.FindProperty("threat").intValue = (int)threat;
            data.FindProperty("requiresTray").boolValue = tray;
            data.FindProperty("prefab").objectReferenceValue = prefab;
            data.ApplyModifiedPropertiesWithoutUndo();
            return item;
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

        private static GameObject Suitcase()
        {
            const float width = 5.4f, depth = 3.6f, corner = .7f, wall = .08f, seam = 1.18f, top = 1.8f, floor = .2f;
            var b = new PropBuilder("Suitcase");
            Vector2[] outer = RoundedRect(width, depth, corner), inner = RoundedRect(width - 2 * wall, depth - 2 * wall, corner - wall);
            Vector2[] rim = RoundedRect(width + .1f, depth + .1f, corner + .05f);

            void Shell(Transform parent, float from, float to, float plateY)
            {
                float height = to - from;
                b.Add(Ring(height, outer, inner), V(0, from + height / 2, 0), Palette.Luggage, smoothness: .5f, parent: parent).XRay(XRayMaterial.Other, .7f);
                b.Add(Extrude(.06f, outer), V(0, plateY, 0), Palette.Luggage, smoothness: .5f, parent: parent).XRay(XRayMaterial.Other, .7f);
            }

            Shell(null, 0, seam, .03f);
            b.Add(Extrude(.03f, inner), V(0, floor - .015f, 0), Palette.LuggageLining, smoothness: .05f).XRay(XRayMaterial.Other, .7f);
            b.Add(Ring(.07f, rim, inner), V(0, seam, 0), Palette.Steel, smoothness: .75f, metallic: .8f).XRay(XRayMaterial.Metal, 3);
            foreach (int side in new[] { -1, 1 })
            {
                // The telescopic handle runs under the floor, as it does in every cabin bag you have ever scanned.
                b.Hidden(Cylinder(.045f, width - .6f, 10), V(0, .11f, side * .62f), V(0, 0, 90)).XRay(XRayMaterial.Metal, 3);
                b.Hidden(Cylinder(.03f, width - .5f, 10), V(0, .11f, side * .62f), V(0, 0, 90)).XRay(XRayMaterial.Metal, -3);
                b.Add(Cylinder(.2f, .16f, 20), V(-width / 2 - .02f, .24f, side * 1.05f), Palette.Shadow, V(90, 0, 0)).XRay(XRayMaterial.Other, 3);
                b.Hidden(Cylinder(.05f, .3f, 10), V(-width / 2 - .02f, .24f, side * 1.05f), V(90, 0, 0)).XRay(XRayMaterial.Metal, 4);
            }
            b.Add(Extrude(.16f, Arch(1.3f, .36f, .11f)), V(0, .72f, -depth / 2), Palette.Shadow, V(0, 180, 0)).XRay(XRayMaterial.Other, 2);
            foreach (int side in new[] { -1, 1 })
                b.Add(RoundedBox(.5f, .34f, .1f, .05f), V(side * 1.7f, seam, -depth / 2 - .04f), Palette.Steel, default, .75f, .8f).XRay(XRayMaterial.Metal, 1.5f);

            Transform lid = b.Pivot("Lid", V(0, seam + .035f, depth / 2));
            Transform lidShell = new GameObject("Shell").transform;
            lidShell.SetParent(lid, false);
            lidShell.localPosition = V(0, -seam - .035f, -depth / 2);
            Shell(lidShell, seam + .035f, top, top - .03f);
            b.Add(Extrude(.02f, inner), V(0, top - .075f, 0), Palette.LuggageLining, smoothness: .05f, parent: lidShell);
            foreach (float z in new[] { -.7f, 0, .7f })
                b.Add(RoundedBox(4.1f, .1f, .2f, .05f), V(0, top, z), Palette.Luggage, smoothness: .5f, parent: lidShell).XRay(XRayMaterial.Other, .7f);

            Transform net = b.Pivot("Net", V(0, top - .09f, 0));
            net.SetParent(lid, true);
            net.localRotation = Quaternion.LookRotation(Vector3.down, Vector3.back);
            var shell = b.Root.AddComponent<BoxCollider>();
            shell.center = V(0, top / 2, 0);
            shell.size = V(width, top, depth);

            Transform interior = b.Pivot("Interior", V(0, floor, 0));
            var bag = new SerializedObject(b.Root.AddComponent<Bag>());
            bag.FindProperty("interior").objectReferenceValue = interior;
            bag.FindProperty("interiorSize").vector3Value = V(4.9f, 1.48f, 3.1f);
            bag.FindProperty("lid").objectReferenceValue = lid;
            bag.FindProperty("lidNet").objectReferenceValue = net;
            bag.FindProperty("shell").objectReferenceValue = shell;
            bag.ApplyModifiedPropertiesWithoutUndo();
            return b.Save(PrefabFolder);
        }

        private static GameObject Machine(AirportDefinition airport, out Vector3 monitorPosition, out Vector2 monitorSize)
        {
            const float width = 9.6f, height = 6.1f, depth = 6.4f, front = -depth / 2;
            monitorSize = new Vector2(7, 4.2f);
            monitorPosition = V(-.65f, 2.95f, front - .13f);
            var b = new PropBuilder("Machine");
            // The tunnel runs along X, so the housing is a front, a back and a roof.
            b.Add(RoundedBox(width, height + .5f, .7f, .3f, 5), V(0, height / 2 - .25f, front + .3f), Palette.Machine, smoothness: .45f);
            b.Add(RoundedBox(width, height + .5f, .7f, .3f, 5), V(0, height / 2 - .25f, -front - .3f), Palette.Machine, smoothness: .45f);
            b.Add(RoundedBox(width, 2.6f, depth, .5f, 6), V(0, height - .9f, 0), Palette.Machine, smoothness: .45f);
            b.Add(RoundedBox(width + .16f, .34f, depth + .16f, .16f), V(0, height - .55f, 0), Palette.Sign, smoothness: .5f);
            b.Add(RoundedBox(width - .6f, .1f, .1f, .05f), V(0, -.18f, front - .06f), Palette.OtherLamp, glow: 1.2f);
            foreach (int side in new[] { -1, 1 })
                for (int i = 0; i < 9; i++)
                    b.Add(RoundedBox(.05f, 3.9f, .5f, .02f, 1), V(side * (width / 2 - .3f), 1.98f, -2.1f + i * .525f), Palette.Shadow, smoothness: .2f);

            b.Add(RoundedBox(monitorSize.x + .5f, monitorSize.y + .5f, .3f, .14f), V(monitorPosition.x, monitorPosition.y, front + .03f), Palette.Shadow, smoothness: .6f);
            b.Add(RoundedBox(width - .5f, 3.9f, depth - .8f, .2f), V(0, -2.3f, 0), Palette.MachineTrim, smoothness: .4f);
            b.Text(airport.MachineName, V(2.1f, -1.25f, front + .38f), new Vector2(4.4f, .7f), 4.5f, Palette.Paper);
            b.Text($"{airport.Code} SECURITY", V(-.65f, height - .55f, front - .1f), new Vector2(6, .3f), 2.6f, Palette.Paper);
            Color[] lamps = { Palette.MetalLamp, Palette.OrganicLamp, Palette.LiquidLamp, Palette.OtherLamp };
            for (int i = 0; i < lamps.Length; i++)
            {
                Vector3 at = V(3.95f, 4.5f - i * 1.03f, front - .08f);
                b.Add(Cylinder(.36f, .12f, 32), at, Palette.MachineTrim, V(90, 0, 0), .6f, .5f);
                b.Add(Cylinder(.27f, .2f, 32), at + V(0, 0, -.05f), lamps[i], V(90, 0, 0), .8f, 0, .9f).name = "Lamp " + (XRayMaterial)i;
            }
            b.Add(Cylinder(.28f, .24f, 24), V(3.6f, height + .5f, 0), Palette.MachineTrim, smoothness: .5f);
            b.Add(Capsule(.22f, .7f), V(3.6f, height + .8f, 0), Palette.ToyOrange, smoothness: .8f, glow: .5f);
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
            b.Text($"PROPERTY OF\n{airport.Code}\nNOW", V(0, 1.5f, -1.02f), new Vector2(2, 1.6f), 5, Palette.Shadow);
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

        private static GameObject Hall(AirportDefinition airport)
        {
            var b = new PropBuilder("Hall");
            b.Add(RoundedBox(60, .4f, 40, .1f, 1), V(0, -4.4f, 5), Palette.Floor, smoothness: .55f);
            b.Add(RoundedBox(60, 30, .5f, .1f, 1), V(0, 8, 13), Palette.Wall, smoothness: .1f);
            b.Add(RoundedBox(60, 3.2f, .2f, .05f, 1), V(0, 3.4f, 12.7f), Palette.WallStripe, smoothness: .1f);
            b.Add(RoundedBox(60, .5f, .4f, .1f, 1), V(0, -4, 12.7f), Palette.MachineTrim);
            foreach (float x in new[] { -13f, 0, 13f })
            {
                b.Add(RoundedBox(10.6f, 7.2f, .3f, .3f), V(x, 10.6f, 12.7f), Palette.Machine, smoothness: .4f);
                b.Add(RoundedBox(10, 6.6f, .2f, .2f), V(x, 10.6f, 12.58f), Palette.Sky, smoothness: .9f, glow: .75f);
            }
            // The name hangs where everyone can see it. There is another one by the lifts, with a spelling mistake.
            b.Add(RoundedBox(17.5f, 1.9f, .4f, .2f), V(-1.5f, 9.6f, 9), Palette.Sign, smoothness: .4f);
            b.Text(airport.DisplayName, V(-1.5f, 9.6f, 8.78f), new Vector2(16.4f, 1.6f), 14, Palette.Paper);
            foreach (int side in new[] { -1, 1 }) b.Add(Cylinder(.07f, 8, 10), V(-1.5f + side * 7.5f, 14.5f, 9), Palette.Steel);
            b.Text($"Gates 1 - 9B »", V(14.5f, 3.4f, 12.55f), new Vector2(9, 1.6f), 10, Palette.Paper);
            return b.Save(PrefabFolder);
        }

        private static void BuildScene(AirportDefinition airport, PassengerDefinition[] cast)
        {
            Place(Hall(airport), Vector3.zero);
            GameObject machine = Place(Machine(airport, out Vector3 monitorPosition, out Vector2 monitorSize), V(Belt.Machine, 0, 0));
            Belt belt = Place(Conveyor(), Vector3.zero).GetComponent<Belt>();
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
                ("contents", belt.transform.Find("Load")), ("area", monitorSize));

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
            hand.localPosition = V(-1.6f, .15f, 7.5f);
            var rig = camera.gameObject.AddComponent<CameraRig>();
            Set(rig, ("hand", hand));

            var figure = FigurePrefab().GetComponent<Figure>();
            var booth = new GameObject("Photo booth").AddComponent<PassportPhoto>();
            booth.transform.position = V(0, -200, 0);
            Camera boothCamera = NewCamera("Booth camera", booth.transform);
            boothCamera.fieldOfView = 24;
            boothCamera.farClipPlane = 40;
            boothCamera.backgroundColor = Palette.Sky;
            boothCamera.enabled = false;
            Set(booth, ("booth", boothCamera), ("figurePrefab", figure));

            var game = new GameObject("Checkpoint");
            var hud = NewHud();
            var pointer = game.AddComponent<PointerInput>();
            Set(pointer, ("actions", AssetDatabase.LoadAssetAtPath<InputActionAsset>(Root + "/Runtime/Controls.inputactions")), ("hud", hud));
            var handling = game.AddComponent<Handling>();
            Set(handling, ("rig", rig));
            var checkpoint = game.AddComponent<Checkpoint>();
            Set(checkpoint, ("airport", airport), ("figurePrefab", figure), ("bagPrefab", Suitcase().GetComponent<Bag>()), ("trayPrefab", Tray().GetComponent<Tray>()),
                ("belt", belt), ("handling", handling), ("pointer", pointer), ("hud", hud), ("rig", rig), ("photo", booth),
                ("sounds", game.AddComponent<Sounds>()), ("scanner", scanner), ("bin", mouth));
            var data = new SerializedObject(checkpoint);
            Fill(data.FindProperty("cast"), cast);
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
        private static void Set(Object target, params (string name, object value)[] fields)
        {
            var data = new SerializedObject(target);
            foreach ((string name, object value) in fields)
            {
                SerializedProperty field = data.FindProperty(name);
                switch (value)
                {
                    case Object thing: field.objectReferenceValue = thing; break;
                    case string text: field.stringValue = text; break;
                    case int number: field.intValue = number; break;
                    case Vector2 vector: field.vector2Value = vector; break;
                    case Color colour: field.colorValue = colour; break;
                    default: throw new System.ArgumentException($"{target.GetType().Name}.{name} got {value ?? "nothing"}.");
                }
            }
            data.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void Fill<T>(SerializedProperty list, T[] values)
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
