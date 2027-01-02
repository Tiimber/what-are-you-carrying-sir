using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Wayc.Game;
using Wayc.Rules;
using static Wayc.Game.Shapes;
using static Wayc.Game.XRayMaterial;

namespace Wayc.EditorTools
{
    /// <summary>Medicine, and things that have something else in them.</summary>
    internal static partial class ItemProps
    {
        /// <summary>Everything that people hide. Each is about half a decimetre long, around its own origin.</summary>
        private static PropBuilder Hides(PropBuilder b, Transform hatch, Vector3 openTurn, Vector3 openShift, Vector3 inside, Vector3 outside, float sizeInside, float sizeOutside, Bounds opened, bool lining = false)
        {
            var things = new List<(Transform thing, Threat kind, string name, string report, bool alive, Threat looks, string substance)>();
            Transform New(Threat kind, string name, string report, bool alive = false)
            {
                Transform place = b.Pivot("Hidden " + kind, inside);
                place.localScale = Vector3.one * sizeInside;
                things.Add((place, kind, name, report, alive, kind, ""));
                return place;
            }
            // The first of each is what is found where nothing can be tested. Two substances may share a look, and then there is no telling them apart.
            void Substances(string name, Transform look, params Substance[] them)
            {
                foreach (Substance one in them) things.Add((look, one.IsForbidden ? Threat.Drugs : Threat.None, name, one.Finding, false, Threat.Drugs, one.Id));
            }
            Transform Bag(Color colour)
            {
                Transform place = b.Pivot("Hidden powder", inside);
                place.localScale = Vector3.one * sizeInside;
                b.Add(RoundedBox(.62f, .2f, .46f, .09f, 4), Vector3.zero, colour, smoothness: .8f, parent: place).XRay(Organic, 13);
                Tape(b, Vector3.zero, V(.62f, .2f, .46f), 0, place);
                return place;
            }
            // Grains, pressed against the plastic from the inside.
            void Grains(Transform bag, int seed, int count, float size, Color[] colours, float smoothness, float metallic = 0)
            {
                var random = new System.Random(seed);
                float Next(float most) => ((float)random.NextDouble() * 2 - 1) * most;
                foreach ((Color colour, int k) in colours.Select((c, k) => (c, k)))
                    b.Add(Merge(Enumerable.Range(0, count).Select(_ => (RoundedBox(size, size * .7f, size, size * .2f, 1),
                        Matrix4x4.TRS(V(Next(.2f), .096f, Next(.13f)), Quaternion.Euler(Next(25), Next(180), Next(25)), Vector3.one)))), Vector3.zero, colour, smoothness: smoothness, metallic: metallic, parent: bag);
            }
            Transform Pills(bool crowned)
            {
                Transform place = b.Pivot("Hidden pills", inside);
                place.localScale = Vector3.one * sizeInside;
                b.Add(RoundedBox(.56f, .1f, .44f, .045f), V(0, -.05f, 0), Palette.Water, smoothness: .9f, parent: place).XRay(Other, .5f);
                for (int i = 0; i < 11; i++)
                {
                    Vector3 at = V(-.2f + i % 4 * .13f, .02f + i % 3 * .012f, -.13f + i / 4 * .13f), turn = V(i * 31 % 24 - 12, 0, i * 17 % 24 - 12);
                    b.Add(Cylinder(.055f, .035f, 14), at, new[] { Palette.SlipperPink, Palette.ConsoleTeal, Palette.ConsoleYellow }[i % 3], turn, .4f, parent: place).XRay(Organic, 15);
                    if (!crowned) continue;
                    b.Add(Extrude(.008f, P(-.026f, -.02f), P(.026f, -.02f), P(.032f, .024f), P(.013f, .004f), P(0, .03f), P(-.013f, .004f), P(-.032f, .024f)),
                        at + Quaternion.Euler(turn) * V(0, .0185f, 0), Palette.Shadow, turn, .2f, parent: place);
                }
                return place;
            }

            Transform knife = New(Threat.Weapon, "a knife in it", "Steel, and sharp. I only do powders and pills. Use your eyes.");
            b.Add(Extrude(.04f, P(-.1f, .07f), P(.34f, .07f), P(.47f, .02f), P(.36f, -.07f), P(-.1f, -.07f)), Vector3.zero, Palette.Steel, smoothness: .85f, metallic: .9f, parent: knife).XRay(Metal, 11);
            b.Add(RoundedBox(.36f, .1f, .15f, .04f), V(-.26f, 0, 0), Palette.SodaRed, smoothness: .5f, parent: knife).XRay(Metal, 5);
            b.Add(RoundedBox(.07f, .012f, .02f, .004f, 1), V(-.26f, .052f, 0), Palette.Paper, parent: knife);
            b.Add(RoundedBox(.02f, .012f, .07f, .004f, 1), V(-.26f, .053f, 0), Palette.Paper, parent: knife);

            Transform white = Bag(Palette.Passenger), shiny = Bag(Palette.Passenger), specks = Bag(Palette.Passenger), grey = Bag(Palette.MachineTrim);
            Grains(shiny, 4, 30, .034f, new[] { Palette.Steel, Palette.Ice }, .95f, .3f);
            Grains(specks, 7, 22, .024f, new[] { Palette.MetalLamp }, .3f);
            Grains(grey, 11, 34, .03f, new[] { Palette.Shadow, Palette.Concrete }, .2f);
            Substances("white powder in it", white, Substance.Dull, Substance.Flour);
            Transform crowned = Pills(true), bare = Pills(false);
            Substances("loose pills in it", bare, Substance.Plain, Substance.Vitamins);

            Transform cash = New(Threat.Cash, "banknotes in it", "Paper, and the fingers of very many people.");
            for (int i = 0; i < 4; i++)
            {
                b.Add(RoundedBox(.56f, .05f, .27f, .008f, 1), V(0, -.07f + i * .052f, 0), i % 2 == 0 ? Palette.LiquidLamp : Palette.ClubGreen, V(0, i * 37 % 9 - 4, 0), .1f, parent: cash).XRay(Organic, 5);
                // The strip that makes a real one real. The machine sees every single one.
                b.Hidden(RoundedBox(.012f, .045f, .27f, .004f, 1), V(.12f, -.07f + i * .052f, 0), V(0, i * 37 % 9 - 4, 0), cash).XRay(Metal, 7);
            }
            b.Add(RoundedBox(.1f, .215f, .285f, .01f, 1), V(-.02f, .008f, 0), Palette.Paper, smoothness: .2f, parent: cash);
            b.Glue(Extrude(.003f, Ellipse(.11f, .15f)), V(.15f, .2f, 0), Palette.PaleMint, smoothness: .1f, parent: cash);
            b.Glue(Extrude(.003f, Ellipse(.045f, .06f, 14)), V(.15f, .21f, .01f), Palette.ClubGreen, smoothness: .1f, parent: cash);

            Transform hamster = New(Threat.Animal, "something furry in it", "Hamster. It has taken a sample of me.", true);
            b.Add(Capsule(.17f, .46f, 22), V(0, 0, -.04f), Palette.TeddyLight, FaceUp, .05f, parent: hamster).XRay(Organic, 2.6f);
            b.Add(Capsule(.14f, .3f, 20), V(0, .03f, .2f), Palette.Teddy, FaceUp, .05f, parent: hamster).XRay(Organic, 2);
            b.Add(Capsule(.1f, .21f, 16), V(0, -.06f, .24f), Palette.Paper, FaceUp, .05f, parent: hamster);
            b.Add(Capsule(.022f, .05f, 10), V(0, .03f, .355f), Palette.SlipperPink, smoothness: .5f, parent: hamster);
            foreach (int side in new[] { -1, 1 })
            {
                b.Add(Capsule(.05f, .11f, 12), V(side * .1f, .15f, .15f), Palette.SlipperPink, V(0, 0, side * -30), .1f, parent: hamster).XRay(Other, 3);
                b.Add(Capsule(.026f, .055f, 10), V(side * .075f, .09f, .3f), Palette.Shadow, smoothness: .9f, parent: hamster).XRay(Other, 9);
                b.Add(Capsule(.03f, .09f, 10), V(side * .09f, -.14f, .16f), Palette.SlipperPink, FaceUp, .2f, parent: hamster);
                b.Add(Capsule(.035f, .11f, 10), V(side * .11f, -.14f, -.14f), Palette.SlipperPink, FaceUp, .2f, parent: hamster);
            }
            // A backbone, so that it is not mistaken for a potato.
            for (int i = 0; i < 6; i++) b.Hidden(Capsule(.028f, .07f, 8), V(0, .07f, -.22f + i * .075f), parent: hamster).XRay(Other, 11);

            Transform biscuit = New(Threat.None, "a biscuit in it", "Biscuit. Best before the war.");
            b.Add(RoundedBox(.5f, .07f, .36f, .03f), Vector3.zero, Palette.Crust, smoothness: .15f, parent: biscuit).XRay(Organic, 4);
            for (int i = 0; i < 8; i++) b.Add(Cylinder(.016f, .01f, 8), V(-.165f + i % 4 * .11f, .037f, i / 4 * .15f - .075f), Palette.Wood, parent: biscuit);

            Substances("glittering white powder in it", shiny, Substance.Crystals, Substance.Sugar, Substance.Sparklers);
            Substances("blue-speckled white powder in it", specks, Substance.Washing, Substance.Mixed);
            Substances("coarse grey powder in it", grey, Substance.Fireworks, Substance.Pepper);
            Substances("loose pills in it, with crowns on", crowned, Substance.Party, Substance.Sweets);
            var untested = new[] { "", Substance.Dull.Id, Substance.Plain.Id };

            SerializedObject data = New<Hideout>(b);
            data.FindProperty("hatch").objectReferenceValue = hatch;
            data.FindProperty("openTurn").vector3Value = openTurn;
            data.FindProperty("openShift").vector3Value = openShift;
            data.FindProperty("outside").vector3Value = outside;
            data.FindProperty("sizeInside").floatValue = sizeInside;
            data.FindProperty("sizeOutside").floatValue = sizeOutside;
            data.FindProperty("opened").boundsValue = opened;
            data.FindProperty("lining").boolValue = lining;
            SerializedProperty list = data.FindProperty("contents");
            list.arraySize = things.Count;
            for (int i = 0; i < things.Count; i++)
            {
                SerializedProperty one = list.GetArrayElementAtIndex(i);
                one.FindPropertyRelative("thing").objectReferenceValue = things[i].thing.gameObject;
                one.FindPropertyRelative("kind").intValue = (int)things[i].kind;
                one.FindPropertyRelative("name").stringValue = things[i].name;
                one.FindPropertyRelative("alive").boolValue = things[i].alive;
                one.FindPropertyRelative("report").stringValue = things[i].report;
                one.FindPropertyRelative("looks").intValue = (int)things[i].looks;
                one.FindPropertyRelative("onlyTested").boolValue = !untested.Contains(things[i].substance);
                one.FindPropertyRelative("substance").stringValue = things[i].substance;
                things[i].thing.gameObject.SetActive(false);
            }
            return Done(b, data);
        }

        /// <summary>For muffins. Whoever has one of these may well have flour too.</summary>
        public static PropBuilder BakingTin()
        {
            var b = new PropBuilder("BakingTin");
            const float across = .66f, along = .68f;
            // One plate with a hole for every muffin, in as many pieces as there are holes.
            Vector2[] Around(System.Func<float, Vector2> at) => Enumerable.Range(0, 48).Select(k => at(k * Mathf.PI / 24)).ToArray();
            Vector2[] hole = Around(a => P(Mathf.Cos(a) * .275f, Mathf.Sin(a) * .275f));
            Vector2[] cell = Around(a => P(Mathf.Cos(a) * across / 2, Mathf.Sin(a) * along / 2) / Mathf.Max(Mathf.Abs(Mathf.Cos(a)), Mathf.Abs(Mathf.Sin(a))));
            b.Add(Ring(.07f, RoundedRect(across * 3 + .1f, along * 2 + .1f, .07f), RoundedRect(across * 3, along * 2, .02f)), V(0, .48f, 0), Palette.Steel, smoothness: .75f, metallic: .7f).XRay(Metal, 3);
            foreach (float z in new[] { -along / 2, along / 2 })
                for (int i = -1; i <= 1; i++)
                {
                    Vector3 at = V(i * across, 0, z);
                    b.Add(Ring(.03f, cell, hole), at + V(0, .49f, 0), Palette.Steel, smoothness: .75f, metallic: .7f).XRay(Metal, 3);
                    b.Add(Lathe(28, true, P(0, 0), P(.2f, 0), P(.285f, .5f), P(.27f, .5f), P(.185f, .03f), P(0, .03f)), at, Palette.Steel, smoothness: .75f, metallic: .7f).XRay(Metal, 2);
                    // Paper cups, all ready.
                    Color paper = new[] { Palette.SodaRed, Palette.Paper, Palette.ConsoleTeal }[(i + 1 + (z > 0 ? 1 : 0)) % 3];
                    b.Add(Lathe(36, true, P(0, .04f), P(.17f, .04f), P(.262f, .57f), P(.25f, .57f), P(.158f, .052f), P(0, .052f)), at, paper, smoothness: .05f).XRay(Organic, 1);
                    b.Add(Merge(Enumerable.Range(0, 24).Select(k => (RoundedBox(.022f, .5f, .016f, .005f, 1),
                        Matrix4x4.Rotate(Quaternion.Euler(0, k * 15, 0)) * Matrix4x4.TRS(V(0, .32f, .2045f), Quaternion.Euler(10, 0, 0), Vector3.one)))), at, paper, smoothness: .05f);
                }
            return b;
        }

        /// <summary>Coffee, or not.</summary>
        public static PropBuilder Thermos(bool hollow)
        {
            var b = new PropBuilder(hollow ? "ThermosHollow" : "Thermos");
            Vector3 middle = V(0, .36f, 0);
            b.Add(Lathe(36, true, P(0, -1), P(.3f, -1), P(.35f, -.95f), P(.35f, .5f), P(.27f, .62f), P(.27f, .66f), P(0, .66f)), middle, Palette.ClubGreen, FaceUp, .55f, .3f).XRay(Metal, 1.1f);
            b.Hidden(Lathe(30, true, P(0, -.93f), P(.29f, -.93f), P(.29f, .5f), P(0, .5f)), middle, FaceUp).XRay(Metal, -1.1f);
            foreach (float z in new[] { -.93f, .46f }) b.Add(Cylinder(.358f, .07f, 36), middle + V(0, 0, z), Palette.Steel, FaceUp, .8f, .8f);
            // Tartan, like the blanket that it is always kept with.
            Mesh Around(float from, float to) => Lathe(36, false, P(.34f, from), P(.3535f, from), P(.3535f, to), P(.34f, to));
            b.Add(Merge(new[] { -.72f, -.34f, .04f }.Select(z => (Around(z, z + .13f), Matrix4x4.identity))), middle, Palette.SodaRed, FaceUp, .4f);
            b.Add(Merge(new[] { -.66f, -.28f, .1f }.Select(z => (Around(z - .135f, z - .115f), Matrix4x4.identity))), middle, Palette.ConsoleYellow, FaceUp, .4f);
            b.Add(Merge(Enumerable.Range(0, 9).Select(i => (RoundedBox(.022f, .008f, 1.28f, .002f, 1), Matrix4x4.TRS(V(0, 0, -.235f), Quaternion.Euler(0, 0, i * 40), Vector3.one) * Matrix4x4.Translate(V(0, .354f, 0))))), middle, Palette.ConsoleYellow, smoothness: .4f);
            Transform cup = b.Pivot("Cup", middle + V(0, 0, .82f));
            b.Add(Lathe(32, true, P(0, -.2f), P(.3f, -.2f), P(.33f, -.15f), P(.3f, .2f), P(.26f, .24f), P(0, .24f)), Vector3.zero, Palette.Steel, FaceUp, .8f, .8f, parent: cup).XRay(Metal, 1);
            if (hollow) return Hides(b, cup, V(0, 50, 0), V(.75f, .1f, .25f), V(0, .36f, -.2f), V(-.1f, .5f, 1.35f), .8f, 1.35f, new Bounds(V(.3f, .4f, .35f), V(2.2f, 1, 2.9f)));
            b.Hidden(Lathe(30, true, P(0, -.92f), P(.28f, -.92f), P(.28f, .36f), P(0, .36f)), middle, FaceUp).XRay(Liquid, 2);
            return Drinkable(b, cup, 3, true, V(.72f, .15f, -.35f), V(180, 0, 0));
        }

        /// <summary>A second bottom, a little too clean.</summary>
        public static PropBuilder Lining()
        {
            var b = new PropBuilder("Lining");
            b.Add(RoundedBox(4.4f, .04f, 2.7f, .015f, 1), V(0, .02f, 0), Palette.LuggageLining, smoothness: .05f).XRay(Other, .5f);
            Transform sheet = b.Pivot("Sheet", V(0, .15f, 1.3f));
            b.Add(RoundedBox(4.4f, .035f, 2.66f, .015f, 1), V(0, 0, -1.3f), Palette.LuggageLining, smoothness: .05f, parent: sheet).XRay(Other, .5f);
            // The zip, and stripes that want to be overlooked.
            b.Add(RoundedBox(4.2f, .02f, .05f, .008f, 1), V(0, .02f, -2.5f), Palette.Shadow, parent: sheet).XRay(Metal, 2.5f);
            b.Add(RoundedBox(.08f, .03f, .24f, .01f, 1), V(1.9f, .035f, -2.42f), Palette.Steel, V(0, 30, 0), .8f, .8f, parent: sheet).XRay(Metal, 8);
            for (int i = 0; i < 9; i++) b.Add(RoundedBox(.018f, .008f, 2.3f, .003f, 1), V(-2 + i * .5f, .019f, -1.25f), Palette.SodaRed, parent: sheet);
            return Hides(b, sheet, V(-112, 0, 0), Vector3.zero, V(.9f, .1f, -.3f), V(0, .35f, -.2f), .55f, 2.2f, new Bounds(V(0, .5f, .4f), V(4.4f, 1.6f, 3.6f)), true);
        }

        /// <summary>Worn by people who have something on their mind.</summary>
        public static PropBuilder Hat()
        {
            var b = new PropBuilder("Hat");
            b.Add(Extrude(.05f, Ellipse(2.1f, 2.3f, 48)), V(0, .05f, 0), Palette.Shadow, smoothness: .1f).XRay(Other, 1.6f);
            b.Add(Lathe(40, true, P(0, .06f), P(.72f, .06f), P(.68f, .12f), P(.68f, .2f), P(0, .2f)), Vector3.zero, Palette.BrickButton, smoothness: .3f);
            Transform crown = b.Pivot("Crown", V(0, .1f, .62f));
            b.Add(Lathe(40, true, P(0, 0), P(.69f, 0), P(.64f, .62f), P(.54f, .78f), P(.3f, .74f), P(0, .68f)), V(0, 0, -.62f), Palette.Shadow, smoothness: .1f, parent: crown).XRay(Other, .8f);
            b.Add(Lathe(40, true, P(.6f, .02f), P(.7f, .02f), P(.685f, .2f), P(.6f, .2f)), V(0, 0, -.62f), Palette.BrickButton, smoothness: .3f, parent: crown);
            return Hides(b, crown, V(-105, 0, 0), Vector3.zero, V(0, .35f, 0), V(0, .5f, -.1f), 1, 1.5f, new Bounds(V(0, .6f, .3f), V(2.3f, 1.6f, 3)));
        }

        private static PropBuilder Medical(PropBuilder b, bool liquid, TMPro.TMP_Text label, Transform cap, Vector3 capOff, Transform pills, Renderer[] first, Renderer[] second, Bounds opened, params TMPro.TMP_Text[] marks)
        {
            SerializedObject data = New<MedicineBottle>(b);
            data.FindProperty("liquid").boolValue = liquid;
            data.FindProperty("label").objectReferenceValue = label;
            data.FindProperty("cap").objectReferenceValue = cap;
            data.FindProperty("capOff").vector3Value = capOff;
            data.FindProperty("pills").objectReferenceValue = pills;
            Fill(data.FindProperty("first"), first);
            Fill(data.FindProperty("second"), second);
            Fill(data.FindProperty("marks"), marks);
            data.FindProperty("opened").boundsValue = opened;
            return Done(b, data);
        }

        public static PropBuilder PillBottle()
        {
            var b = new PropBuilder("PillBottle");
            const float radius = .36f;
            Vector3 middle = V(0, radius, 0);
            Vector2[] outline = { P(0, -.52f), P(radius - .04f, -.52f), P(radius, -.47f), P(radius, .36f), P(.28f, .44f), P(0, .44f) };
            b.Add(Lathe(36, true, outline), middle, Palette.PillAmber, FaceUp, .8f).XRay(Other, 1.6f);
            b.Hidden(Lathe(32, true, outline.Select(p => p * .9f).ToArray()), middle, FaceUp).XRay(Other, -1.6f);
            b.Add(Lathe(36, true, P(.34f, -.43f), P(.367f, -.43f), P(.367f, .3f), P(.34f, .3f)), middle, Palette.Paper, FaceUp, .2f);
            b.Add(Lathe(36, true, P(.35f, .2f), P(.3695f, .2f), P(.3695f, .27f), P(.35f, .27f)), middle, Palette.MetalLamp, FaceUp, .2f);
            // Goes around the bottle, like the label that it is on.
            TMPro.TMP_Text label = b.Text("Placebex", V(0, radius * 2 + .012f, -.12f), P(.56f, .52f), 1.1f, Palette.Shadow, FaceUp);
            var curved = new SerializedObject(label.gameObject.AddComponent<CurvedText>());
            curved.FindProperty("radius").floatValue = radius + .012f;
            curved.ApplyModifiedPropertiesWithoutUndo();
            Transform cap = b.Pivot("Cap", middle + V(0, 0, .55f));
            b.Add(Cylinder(.33f, .24f, 30), Vector3.zero, Palette.Paper, FaceUp, .4f, parent: cap).XRay(Other, 2);
            for (int i = 0; i < 24; i++) b.Add(RoundedBox(.025f, .025f, .2f, .006f, 1), V(Mathf.Cos(i * Mathf.PI / 12) * .33f, Mathf.Sin(i * Mathf.PI / 12) * .33f, 0), Palette.Passenger, smoothness: .3f, parent: cap);
            var random = new SeededRandom(5);
            for (int i = 0; i < 16; i++)
            {
                float angle = random.Range(0, 2 * Mathf.PI), out_ = .2f * Mathf.Sqrt(random.Value());
                b.Hidden(Capsule(.055f, .19f, 10), middle + V(Mathf.Cos(angle) * out_, Mathf.Sin(angle) * out_ - .04f, random.Range(-.38f, .1f)), V(random.Range(0, 180), random.Range(0, 180), 0)).XRay(Organic, 9);
            }
            Transform pills = b.Pivot("Pills", V(.95f, .4f, -.1f));
            var first = new List<Renderer>();
            var second = new List<Renderer>();
            var marks = new List<TMPro.TMP_Text>();
            for (int i = 0; i < 3; i++)
            {
                Transform pill = b.Pivot("Pill", V(.05f * (i % 2), 0, .36f - i * .36f), pills);
                pill.localRotation = Quaternion.Euler(0, i * 47 % 30 - 15, 0);
                first.Add(b.Add(Capsule(.13f, .36f, 18), V(-.09f, 0, 0), Palette.Paper, V(0, 0, 90), .8f, parent: pill).GetComponent<Renderer>());
                second.Add(b.Add(Capsule(.137f, .36f, 18), V(.1f, 0, 0), Palette.Paper, V(0, 0, 90), .8f, parent: pill).GetComponent<Renderer>());
                // So small that it does not have to bend.
                TMPro.TMP_Text mark = b.Text("P", V(-.1f, .1335f, 0), P(.2f, .2f), 1.4f, Palette.Shadow, V(90, 0, 0), pill);
                marks.Add(mark);
            }
            pills.gameObject.SetActive(false);
            return Medical(b, false, label, cap, V(-.1f, .1f, .55f), pills, first.ToArray(), second.ToArray(), new Bounds(V(.45f, .36f, .15f), V(2, .9f, 1.75f)), marks.ToArray());
        }

        public static PropBuilder CoughSyrup()
        {
            var b = new PropBuilder("CoughSyrup");
            b.Add(RoundedBox(.9f, .56f, 1.35f, .16f, 5), V(0, .28f, -.18f), Palette.Wood, smoothness: .9f).XRay(Other, 1);
            b.Hidden(RoundedBox(.8f, .46f, 1.1f, .12f, 4), V(0, .28f, -.26f)).XRay(Liquid, 2.4f);
            b.Add(Cylinder(.2f, .3f, 24), V(0, .28f, .6f), Palette.Wood, FaceUp, .9f).XRay(Other, 1);
            b.Glue(Extrude(.004f, RoundedRect(.76f, .9f, .03f)), V(0, .7f, -.22f), Palette.Paper, smoothness: .15f);
            b.Glue(Extrude(.004f, P(-.37f, .05f), P(.37f, .05f), P(.37f, -.05f), P(-.37f, -.05f)), V(0, .7f, .15f), Palette.ClubGreen, smoothness: .15f);
            TMPro.TMP_Text label = b.Text("Coughnomore", V(0, .569f, -.27f), P(.57f, .72f), 1.3f, Palette.Shadow, FaceUp);
            Transform cap = b.Pivot("Cap", V(0, .28f, .8f));
            b.Add(Cylinder(.24f, .26f, 26), Vector3.zero, Palette.Paper, FaceUp, .4f, parent: cap).XRay(Other, 2);
            return Medical(b, true, label, cap, V(.5f, .1f, .1f), null, new Renderer[0], new Renderer[0], default).After(4, Effect.Woozy);
        }

        public static PropBuilder DoctorsNote()
        {
            var b = new PropBuilder("DoctorsNote");
            b.Add(RoundedBox(1.25f, .02f, 1.6f, .008f, 1), V(0, .012f, 0), Palette.Paper, smoothness: .05f).XRay(Organic, 1.4f);
            b.Glue(Extrude(.004f, P(-.6f, .05f), P(.6f, .05f), P(.6f, -.05f), P(-.6f, -.05f)), V(0, .1f, .725f), Palette.ConsoleTeal, smoothness: .05f);
            b.Print("DOCTOR'S NOTE", V(0, .0255f, .58f), P(1.1f, .16f), 1.3f, Palette.StudioTeal, FaceUp);
            TMPro.TMP_Text text = b.Text("Placebex", V(0, .0255f, .08f), P(1.1f, .78f), 1.15f, Palette.Shadow, FaceUp);
            b.Add(RoundedBox(.9f, .008f, .012f, .003f, 1), V(0, .024f, -.56f), Palette.MachineTrim);
            TMPro.TMP_Text signature = b.Text("Dr. Payne", V(0, .0255f, -.45f), P(.9f, .2f), 1.5f, Palette.RoyalBlue, V(90, -4, 0));
            signature.fontStyle = TMPro.FontStyles.Italic;
            SerializedObject data = New<DoctorsNote>(b);
            data.FindProperty("text").objectReferenceValue = text;
            data.FindProperty("signature").objectReferenceValue = signature;
            return Done(b, data);
        }
    }
}
