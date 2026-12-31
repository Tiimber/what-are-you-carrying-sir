using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Wayc.Game;
using Wayc.Rules;
using static Wayc.EditorTools.Shapes;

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

            ItemDefinition shirt = Item(ItemProps.Shirt(), "Shirt", V(2.1f, .36f, 2.6f));
            ItemDefinition slippers = Item(ItemProps.Slippers(), "Slippers", V(2.04f, .5f, 2.5f));
            ItemDefinition laptop = Item(ItemProps.Laptop(), "Bapple laptop", V(3.1f, .2f, 2.1f), tray: true);
            ItemDefinition pills = Item(ItemProps.PillBottle(), "Pill bottle", V(.56f, .56f, .94f));
            ItemDefinition clippers = Item(ItemProps.NailClippers(), "Nail clippers", V(.3f, .24f, .8f));
            ItemDefinition soda = Item(ItemProps.SodaCan(), "Can of soda", V(.68f, .68f, 1.26f), Verdict.Bin, Threat.Liquid);
            ItemDefinition waterPistol = Item(ItemProps.WaterPistol(), "Water pistol", V(2f, .5f, 1.7f), Verdict.Bin, Threat.Replica);
            ItemDefinition knife = Item(ItemProps.ChefKnife(), "Kitchen knife", V(3.1f, .2f, .5f), Verdict.Police, Threat.Weapon);
            ItemDefinition pistol = Item(ItemProps.Pistol(), "Pistol", V(2.05f, .34f, 1.5f), Verdict.Police, Threat.Weapon);

            PassengerDefinition passenger = Passenger("Everyday Traveller", new[]
            {
                (shirt, .6f, 4), (slippers, .5f, 1), (laptop, .7f, 1), (pills, .5f, 1), (clippers, .5f, 1), (soda, .4f, 1)
            }, new[] { waterPistol, knife, pistol }, .6f);

            BuildScene(passenger, Suitcase(), Machine(out Vector3 monitorPosition, out Vector2 monitorSize), Traveller(), Hall(), monitorPosition, monitorSize);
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
            ItemDefinition[] contraband, float contrabandChance)
        {
            var passenger = LoadOrCreate<PassengerDefinition>($"{Root}/Content/Passengers/{displayName.Replace(" ", "")}.asset");
            var data = new SerializedObject(passenger);
            data.FindProperty("displayName").stringValue = displayName;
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

            Transform interior = b.Pivot("Interior", V(0, floor, 0));
            var bag = new SerializedObject(b.Root.AddComponent<Bag>());
            bag.FindProperty("interior").objectReferenceValue = interior;
            bag.FindProperty("interiorSize").vector3Value = V(4.9f, 1.48f, 3.1f);
            bag.FindProperty("lid").objectReferenceValue = lid;
            bag.ApplyModifiedPropertiesWithoutUndo();
            return b.Save(PrefabFolder);
        }

        private static GameObject Machine(out Vector3 monitorPosition, out Vector2 monitorSize)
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
            Color[] lamps = { Palette.MetalLamp, Palette.OrganicLamp, Palette.LiquidLamp, Palette.OtherLamp };
            for (int i = 0; i < lamps.Length; i++)
            {
                Vector3 at = V(3.95f, 4.5f - i * 1.03f, front - .08f);
                b.Add(Cylinder(.36f, .12f, 32), at, Palette.MachineTrim, V(90, 0, 0), .6f, .5f);
                b.Add(Cylinder(.27f, .2f, 32), at + V(0, 0, -.05f), lamps[i], V(90, 0, 0), .8f, 0, .9f);
            }
            b.Add(Cylinder(.28f, .24f, 24), V(3.6f, height + .5f, 0), Palette.MachineTrim, smoothness: .5f);
            b.Add(Capsule(.22f, .7f), V(3.6f, height + .8f, 0), Palette.ToyOrange, smoothness: .8f, glow: .5f);
            return b.Save(PrefabFolder);
        }

        private static GameObject Traveller()
        {
            var b = new PropBuilder("Traveller");
            Color skin = Palette.Passenger;
            GameObject head = b.Add(Capsule(1.45f, 3.6f, 36), V(0, 8.3f, 0), skin, smoothness: .3f);
            head.transform.localScale = V(1, 1, .92f);
            b.Add(Lathe(32, true, new[] { new Vector2(0, 0), new Vector2(1.25f, .1f), new Vector2(1.5f, 1.6f), new Vector2(1.55f, 3.6f), new Vector2(1.4f, 5f),
                new Vector2(.95f, 6f), new Vector2(.5f, 6.5f), new Vector2(0, 6.7f) }), V(0, .3f, 0), Palette.Denim, smoothness: .15f);
            foreach (int side in new[] { -1, 1 })
            {
                b.Add(Capsule(.42f, 3.6f), V(side * 1.62f, 4.5f, -.35f), Palette.Denim, V(16, 0, side * 9), .15f);
                b.Add(Capsule(.36f, .95f), V(side * 1.8f, 2.8f, -.85f), skin, V(20, 0, side * 8), .3f);
                b.Add(Capsule(.13f, .34f, 14), V(side * .46f, 8.6f, -1.3f), Palette.Shadow, smoothness: .8f);
                b.Add(RoundedBox(.52f, .1f, .12f, .05f), V(side * .48f, 9.06f, -1.24f), Palette.Shadow, V(0, 0, side * 7));
            }
            b.Add(RoundedBox(.62f, .08f, .1f, .04f), V(0, 7.72f, -1.3f), Palette.LuggageLining);
            return b.Save(PrefabFolder);
        }

        private static GameObject Hall()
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
            b.Add(RoundedBox(44, .5f, 5.2f, .2f), V(0, -.27f, 0), Palette.Belt, smoothness: .25f);
            foreach (int side in new[] { -1, 1 })
                b.Add(RoundedBox(44, .7f, .35f, .15f), V(0, -.3f, side * 2.75f), Palette.Steel, smoothness: .65f, metallic: .6f);
            b.Add(RoundedBox(44, 3.4f, 5, .3f), V(0, -2.4f, .1f), Palette.Machine, smoothness: .4f);
            for (int i = -5; i <= 5; i++)
                b.Add(RoundedBox(.08f, 3, .1f, .03f, 1), V(i * 4, -2.4f, -2.4f), Palette.MachineTrim);
            return b.Save(PrefabFolder);
        }

        private static void BuildScene(PassengerDefinition passenger, GameObject suitcase, GameObject machine, GameObject traveller, GameObject hall,
            Vector3 monitorPosition, Vector2 monitorSize)
        {
            Vector3 machineAt = V(-3.4f, 0, 0);
            Place(hall, Vector3.zero);
            GameObject machineObject = Place(machine, machineAt);
            Place(traveller, V(5.6f, -2.2f, 5));
            GameObject scanned = Place(suitcase, machineAt), open = Place(suitcase, V(5.6f, 0, -.4f));
            scanned.name = "Scanned suitcase";
            open.name = "Open suitcase";

            GameObject monitor = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.DestroyImmediate(monitor.GetComponent<Collider>());
            monitor.name = "Monitor";
            monitor.transform.SetParent(machineObject.transform, false);
            monitor.transform.localPosition = monitorPosition;
            monitor.transform.localScale = V(monitorSize.x, monitorSize.y, 1);
            monitor.GetComponent<Renderer>().sharedMaterial = MonitorMaterial();

            var scannerObject = new GameObject("X-ray source");
            scannerObject.transform.SetParent(machineObject.transform, false);
            scannerObject.transform.localPosition = V(0, 5, 0);
            scannerObject.transform.localRotation = Quaternion.Euler(90, 0, 0);
            var scanner = new SerializedObject(scannerObject.AddComponent<XRayScanner>());
            scanner.FindProperty("thicknessShader").objectReferenceValue = Shader.Find("Hidden/Wayc/XRayThickness");
            scanner.FindProperty("monitor").objectReferenceValue = monitor.GetComponent<Renderer>();
            scanner.FindProperty("contents").objectReferenceValue = scanned.transform;
            scanner.FindProperty("area").vector2Value = monitorSize;
            scanner.ApplyModifiedPropertiesWithoutUndo();

            var preview = new SerializedObject(new GameObject("Preview").AddComponent<CheckpointPreview>());
            preview.FindProperty("passenger").objectReferenceValue = passenger;
            preview.FindProperty("scannedBag").objectReferenceValue = scanned.GetComponent<Bag>();
            preview.FindProperty("openBag").objectReferenceValue = open.GetComponent<Bag>();
            preview.ApplyModifiedPropertiesWithoutUndo();

            Light();
            var camera = new GameObject("Main Camera") { tag = "MainCamera" }.AddComponent<Camera>();
            camera.gameObject.AddComponent<AudioListener>();
            camera.transform.SetPositionAndRotation(V(-.7f, 6.9f, -23.5f), Quaternion.Euler(9f, 0, 0));
            camera.fieldOfView = 32;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Palette.Wall;
            camera.GetUniversalAdditionalCameraData().renderPostProcessing = true;
            camera.GetUniversalAdditionalCameraData().antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;

            PropBuilder.EnsureFolder(Root + "/Scenes");
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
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
