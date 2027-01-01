using System.Linq;
using UnityEngine;
using Wayc.Game;
using static Wayc.EditorTools.Scenery;

namespace Wayc.EditorTools
{
    /// <summary>Airports 20 to 29.</summary>
    internal static partial class Halls
    {
        // Green lasts for four seconds. It takes five to get going.
        public static GameObject Cantmandu(AirportDefinition a) => Make("Cantmandu", a, new Look
        {
            Place = Place.NextToTv, Pane = Pane.Cushion, Wall = Wall.Checks, Board = Board.Framed, Walls = Palette.Cream, Second = Palette.CarpetRed, Floor = Palette.Wood, Frame = Palette.CarpetRed,
            Sky = Palette.RoyalBlue, Ground = Palette.Cloud, Name = Palette.Mustard, Ink = Palette.Paper, Way = "Higher »", Notice = "Base camp: please take a number", NoticeBoard = Palette.ConsoleYellow
        }, s =>
        {
            s.Mountain(.02f, 84, 44, 13, Palette.Koala, Palette.Cloud);
            s.Mountain(1, 86, 46, 14, Palette.Koala, Palette.Cloud);
            const float z = 52, loop = 12;
            Transform peak = s.At(.6f, z + 6, name: "The mountain");
            s.Cone(peak, 0, 0, 0, 26, 6.4f, Palette.Basalt, top: .07f).transform.localScale = V(26, 6.4f, 12);
            for (int i = 0; i < 9; i++) s.Cone(peak, -8 + i * 2, 0, -5, 4, 1.2f + i * 5 % 4 * .4f, Palette.Cloud);
            s.Cone(peak, 0, 4.36f, 0, 8.6f, 2.08f, Palette.Cloud, top: .21f).transform.localScale = V(8.9f, 2.08f, 4.4f);
            // The way up, one person wide.
            Vector3 foot = V(s.X(.08f, z), Ground + .2f, z - 1), top = V(s.X(.6f, z + 6) - 1, Ground + 6.1f, z + 3.4f);
            s.Pole(null, foot, top, .5f, Palette.Ice);
            Transform light = s.B.Pivot("Traffic light", top + V(1.3f, .2f, -.4f));
            s.Rod(light, 0, .8f, 0, .14f, 1.8f, Palette.Gunmetal);
            s.Box(light, 0, 2.2f, 0, .8f, 1.9f, .5f, Palette.Shadow, round: 1);
            void Lamp(float y, Color colour, float from, float to)
            {
                s.Ball(light, 0, y, -.24f, .46f, Palette.Gunmetal);
                s.Act(s.Ball(light, 0, y, -.3f, .5f, colour, 0, 2.2f).transform).From(size: V(from == 0 ? 1 : .001f)).Until(from).To(0, size: V(1)).Until(to).To(0, size: V(.001f)).Until(loop);
            }
            Lamp(2.75f, Palette.SodaRed, 0, 8);
            Lamp(1.65f, Palette.LiquidLamp, 8, 11.4f);
            const int climbers = 13;
            Vector3 step = (top - foot) / climbers;
            for (int i = 0; i < climbers; i++)
            {
                Doll d = s.Person(s.B.Pivot("Climber", foot + step * i), Palette.Clothes[i * 3 % 9], 1.5f, hat: Palette.Clothes[(i * 5 + 2) % 9], skin: i * 3 % 7);
                d.Root.localRotation = Quaternion.Euler(0, -60, 0);
                s.Ball(d.Body, 0, .4f, .32f, V(.55f, .8f, .4f), Palette.Clothes[(i * 3 + 4) % 9]);
                s.Rod(s.Hand(d, 1), 0, -.1f, 0, .06f, 1.3f, Palette.Timber);
                // It spreads from the front, as it does in every queue.
                float go = 8 + (climbers - i) * .17f;
                s.Act(d.Root).Until(go).To(.8f, move: step, hop: .2f).Until(loop - .01f).To(0, move: V(0)).Until(loop);
                s.Act(d.Head, i * 1.7f).To(2, turn: V(0)).To(.4f, turn: V(0, 35, 0)).Wait(1).To(.4f, turn: V(0)).Wait(1.4f);
            }
            s.Sign(s.At(.17f, 30), "SUMMIT\n6 h from this point", 0, 1.9f, 0, 3.6f, 1.5f, Palette.Leaves, Palette.Paper, 1.2f);
            Color[] flags = { Palette.RoyalBlue, Palette.Paper, Palette.Tulip, Palette.Leaves, Palette.Banana };
            for (int i = 0; i < 13; i++)
            {
                Transform flag = s.Sky(-.02f + i * .09f, .93f - Mathf.Sin(i / 12f * Mathf.PI) * .13f, 24, "Flag");
                s.Box(flag, 0, -.4f, 0, .8f, .8f, .04f, flags[i % 5]);
                s.Act(flag).Swing(turn: V(25, 0, 6), rate: .7f, phase: i * .13f);
            }
        }, s => Lanterns(s, Palette.Mustard, 12.4f));

        // It knows the way home, and is in more of a hurry.
        public static GameObject Havanap(AirportDefinition a) => Make("Havanap", a, new Look
        {
            Place = Place.Panorama, Pane = Pane.Window, Wall = Wall.Stripes, Board = Board.Letters, Walls = Palette.Lagoon, Second = Palette.Cream, Floor = Palette.Cream, Tiles = Palette.Tulip, Frame = Palette.Cream,
            Sky = Palette.Dawn, Ground = Palette.Concrete, Name = Palette.Paper, Ink = Palette.Shadow, Way = "Later »", Notice = "Siesta\n9 to 5", NoticeBoard = Palette.Tulip, NoticeInk = Palette.Paper
        }, s =>
        {
            s.Strip(60, 94, Palette.Lagoon, shine: .8f);
            Color[] walls = { Palette.Sakura, Palette.Lagoon, Palette.Banana, Palette.Terracotta, Palette.PaleMint, Palette.Lavender };
            for (int i = 0; i < 8; i++)
            {
                float h = 4.2f + i * 5 % 3 * .7f;
                Transform house = s.At(-.02f + i * .15f, 48, name: "House");
                s.Box(house, 0, h / 2, 0, 3.9f, h, 3, walls[i % 6]);
                s.Box(house, 0, h, 0, 4.1f, .25f, 3.3f, Palette.Paper);
                for (int k = 0; k < 3; k++) { s.Box(house, -1.2f + k * 1.2f, .95f, -1.52f, .75f, 1.6f, .1f, k == 1 ? Palette.Wood : Palette.Gunmetal, round: 1); s.Box(house, -1.2f + k * 1.2f, h * .68f, -1.52f, .7f, 1.1f, .1f, Palette.Jade); }
                s.Box(house, 0, h * .46f, -1.9f, 3.5f, .1f, .8f, Palette.Paper);
                for (int k = 0; k < 8; k++) s.Rod(house, -1.6f + k * .46f, h * .46f + .3f, -2.25f, .05f, .55f, Palette.Gunmetal);
                s.Box(house, 0, h * .46f + .58f, -2.25f, 3.5f, .07f, .07f, Palette.Gunmetal);
            }
            s.Strip(25, 36, Palette.Road, .06f);
            const float z = 30, loop = 15;
            float from = s.X(-.3f, z), way = s.X(1.35f, z) - from, stop = s.X(.5f, z) - from;
            Vehicle car = s.Car(s.B.Pivot("Car", V(from, Ground, z)), Palette.ConsoleTeal, 5.6f, true);
            s.Act(car.Root).To(3, move: V(stop * .7f, 0, 0), ease: Ease.Steady).To(2, move: V(stop, 0, 0), ease: Ease.Landing).Until(9.6f).To(3.6f, move: V(way, 0, 0), ease: Ease.Falling).Until(loop);
            s.Act(car.Body).Until(3).To(.3f, turn: V(0, 0, -7), move: V(0, -.18f, 0), ease: Ease.Bouncy).Until(9).To(.4f, turn: V(0), move: V(0), ease: Ease.Bouncy).Until(loop).Swing(move: V(0, .05f, 0), rate: 2.2f);
            for (int i = 0; i < 4; i++) if (i != 2) s.Act(car.Wheels[i].GetChild(2)).To(3, turn: V(0, 0, -1400), ease: Ease.Steady).To(2, turn: V(0, 0, -1900), ease: Ease.Landing).Until(9.6f).To(3.6f, turn: V(0, 0, -3600), ease: Ease.Falling).Until(loop);
            Transform loose = s.Joint(car.Wheels[2].parent, car.Wheels[2].localPosition.x, car.Wheels[2].localPosition.y, car.Wheels[2].localPosition.z - .25f, "Loose wheel");
            Act_(s, car.Wheels[2].gameObject.transform, loop);
            Transform wheel = s.B.Pivot("Runaway wheel", V(from + 5.6f * .31f, Ground + .476f, z - 1.25f)), rim = s.Wheel(wheel, 0, 0, 0, .95f);
            s.Act(wheel).From(size: V(.001f)).To(3, move: V(stop * .7f, 0, 0), ease: Ease.Steady).To(0, size: V(1)).To(1.2f, move: V(stop + 4.5f, 0, -1.3f), ease: Ease.Steady, hop: .7f).To(2.2f, move: V(way, 0, -1.6f), ease: Ease.Steady).To(0, size: V(.001f)).Until(loop);
            s.Act(rim).To(1, turn: V(0, 0, -720), ease: Ease.Steady);
            Object.DestroyImmediate(loose.gameObject);
            Transform driver = s.Joint(car.Body, .2f, 1.55f, -.2f, "Driver");
            s.Ball(driver, 0, 0, 0, V(.62f, .7f, .6f), Palette.SkinTones[4]);
            s.Rod(driver, 0, .22f, 0, .95f, .06f, Palette.Cream);
            s.Rod(driver, 0, .36f, 0, .55f, .28f, Palette.Cream);
            s.Box(driver, .32f, -.1f, -.12f, .5f, .09f, .09f, Palette.Wood, round: 1);
            s.Act(driver).Until(5.4f).To(.4f, move: V(0, .25f, -.25f), turn: V(20, 40, 0)).Until(7.6f).To(.5f, move: V(0), turn: V(0, -50, 0)).To(.8f, turn: V(0)).Until(loop);
            for (int i = 0; i < 6; i++) s.Act(s.Ball(car.Root, -3, .5f, 0, .5f, Palette.Koala, 0).transform, i * .25f).To(1.5f, move: V(-1.8f, .8f, 0), size: V(2.2f)).To(0, size: V(.001f));
            s.Palm(.05f, 24, 5.6f);
            s.Palm(.95f, 23, 5, -.14f);
        }, s => Bunting(s, Palette.Tulip, Palette.Paper, Palette.RoyalBlue));

        /// <summary>The wheel that is there until it is not.</summary>
        private static void Act_(Scenery s, Transform wheel, float loop) => s.Act(wheel).Until(3).To(0, size: V(.001f)).Until(9).To(.3f, size: V(1), ease: Ease.Bouncy).Until(loop);

        // It was hired to speed things up.
        public static GameObject BeijingTaxiing(AirportDefinition a) => Make("Beijing", a, new Look
        {
            Place = Place.TvOverMachine, Pane = Pane.Porthole, Wall = Wall.Diamonds, Board = Board.Hanging, Walls = Palette.CarpetRed, Second = Palette.Mustard, Floor = Palette.Shadow, Tiles = Palette.Basalt, Frame = Palette.Mustard,
            Sky = Palette.Smog, Ground = Palette.Tundra, Name = Palette.Mustard, Ink = Palette.CarpetRed, Way = "Gates »", Notice = "Do not lean on the bamboo", NoticeBoard = Palette.Bamboo
        }, s =>
        {
            s.Hill(.2f, 84, 50, 8, Palette.Jade);
            s.Hill(.8f, 86, 60, 10, Palette.Tundra);
            for (int i = 0; i < 13; i++) { Transform wall = s.At(-.02f + i * .09f, 72, 2.4f + Mathf.Sin(i * .8f) * 1.7f); s.Box(wall, 0, 0, 0, 3.6f, 1.3f, 1.4f, Palette.Sandstone, V(0, 0, Mathf.Cos(i * .8f) * 22)); if (i % 3 == 0) s.Box(wall, 0, .7f, 0, 1.6f, 2.4f, 1.8f, Palette.Ochre); }
            const float z = 34, loop = 16;
            Transform site = s.At(.58f, z, name: "Site");
            s.Box(site, 0, 3.4f, 2.6f, 8.4f, 6.8f, 3, Palette.Concrete);
            for (int i = 0; i < 12; i++) s.Box(site, -3 + i % 4 * 2, 1.2f + i / 4 * 2.1f, 1.08f, 1.1f, 1.2f, .1f, Palette.Gunmetal);
            for (int i = 0; i < 6; i++) s.Rod(site, -4.5f + i * 1.8f, 3.4f, 0, .2f, 6.8f, Palette.Bamboo);
            for (int i = 0; i < 4; i++) if (i != 3) s.Rod(site, 0, .8f + i * 1.75f, -.1f, .18f, 9.6f, Palette.Bamboo, V(0, 0, 90));
            foreach (int side in new[] { -1, 1 }) s.Pole(site, V(side * 4.5f, .8f, -.15f), V(side * 1, 4.2f, -.15f), .15f, Palette.Bamboo);
            // What it sits on, and then what it has sat on.
            Transform seat = s.Joint(site, -.2f, 5.1f, -.7f, "Platform");
            for (int i = 0; i < 6; i++)
            {
                GameObject cane = s.Rod(seat, 2.1f - i * .3f, 0, 0, .2f, 1.7f, Palette.Bamboo, V(90, 0, 0));
                s.Act(cane.transform).Until(1.6f + i * 1.1f).To(.15f, size: V(.001f)).Until(14).To(.4f, size: V(1)).Until(loop);
            }
            for (int i = 0; i < 9; i++) s.Act(s.Rod(seat, .3f - i * .26f, 0, 0, .2f, 1.7f, Palette.Bamboo, V(90, 0, 0)).transform).Until(8.9f).To(.25f, move: V(0, -5, 0), turn: V(0, 0, 30 * (i % 3 - 1)), ease: Ease.Falling).Until(13.8f).To(0, size: V(.001f), move: V(0), turn: V(0)).To(.4f, size: V(1)).Until(loop);
            Transform panda = s.Joint(site, -.9f, 5.2f, -.9f, "Panda");
            s.Ball(panda, 0, .95f, 0, V(1.9f, 2, 1.7f), Palette.Paper);
            s.Ball(panda, 0, 1.45f, 0, V(1.85f, .8f, 1.66f), Palette.Shadow);
            Transform head = s.Joint(panda, 0, 1.95f, -.1f, "Head");
            s.Ball(head, 0, .42f, 0, V(1.5f, 1.25f, 1.3f), Palette.Paper);
            s.Ball(head, 0, .2f, -.55f, V(.6f, .42f, .4f), Palette.Cloud);
            s.Ball(head, 0, .32f, -.74f, V(.22f, .15f, .14f), Palette.Shadow);
            foreach (int side in new[] { -1, 1 })
            {
                s.Ball(head, side * .58f, .95f, 0, V(.5f, .5f, .3f), Palette.Shadow);
                s.Ball(head, side * .32f, .48f, -.52f, V(.36f, .44f, .24f), Palette.Shadow, V(0, 0, side * 24));
                s.Ball(head, side * .29f, .5f, -.64f, .12f, Palette.Paper, .7f);
                s.Ball(panda, side * .65f, .25f, -.8f, V(.62f, .62f, 1), Palette.Shadow);
                s.Ball(panda, side * .65f, .25f, -1.28f, V(.4f, .4f, .12f), Palette.Koala);
                Transform arm = s.Joint(panda, side * .8f, 1.5f, -.2f, "Arm");
                s.Ball(arm, 0, -.45f, -.1f, V(.46f, 1.15f, .5f), Palette.Shadow);
                if (side > 0) s.Act(s.Rod(arm, 0, -.9f, -.3f, .18f, 1.3f, Palette.Bamboo, V(70, 0, 0)).transform).Until(8.9f).To(0, size: V(1)).Until(loop);
                Cue eat = s.Act(arm).From(turn: V(-20, 0, side * -20));
                if (side > 0) for (int i = 0; i < 6; i++) eat.Until(1.2f + i * 1.1f).To(.35f, turn: V(-8, 0, 45)).To(.35f, turn: V(-105, -35, 0));
                eat.Until(8.9f).To(.2f, turn: V(0, 0, side * 150)).Until(10.1f).To(.5f, turn: V(-20, 0, side * -20)).Until(loop);
            }
            s.Act(head).Until(8.3f).To(.3f, turn: V(18, 0, 0)).To(.3f, turn: V(-8, 0, 0)).Until(10.6f).To(.5f, turn: V(0, 0, 10)).Until(13).To(.5f, turn: V(0)).Until(loop).Swing(turn: V(4, 0, 0), rate: 1.9f);
            s.Act(panda).Until(9).To(.55f, move: V(0, -5, 0), ease: Ease.Falling).To(.15f, size: V(1.15f, .75f, 1.1f)).To(.6f, size: V(1), ease: Ease.Bouncy).Until(12).To(1.9f, move: V(0), turn: V(0), ease: Ease.Smooth).Until(loop);
            Doll foreman = s.Person(s.At(.24f, 29), Palette.Indigo, 2, true, Palette.ConsoleYellow, 2);
            foreman.Root.localRotation = Quaternion.Euler(0, -40, 0);
            s.Act(foreman.Head).Until(9).To(.3f, turn: V(0, 0, 0)).Until(loop).Swing(turn: V(0, 14, 0), rate: .5f);
            foreach (int i in new[] { 0, 1 }) s.Act(foreman.Arms[i]).Until(9.1f).To(.3f, turn: V(0, 0, i == 0 ? -165 : 165)).Until(11.5f).To(.6f, turn: V(0)).Until(loop);
        }, s => Lanterns(s, Palette.Tulip, -6.5f, 19.6f));

        // For the last time: the other side.
        public static GameObject Pisa(AirportDefinition a) => Make("Pisa", a, new Look
        {
            Place = Place.RightOfMachine, Pane = Pane.Arch, Wall = Wall.Arches, Board = Board.Framed, Walls = Palette.Terracotta, Second = Palette.Cream, Floor = Palette.Sandstone, Tiles = Palette.Terracotta, Frame = Palette.Cream,
            Sky = Palette.Sky, Ground = Palette.Grass, Name = Palette.Leaves, Ink = Palette.Paper, Way = "« Straight", Notice = "Please stand upright", NoticeBoard = Palette.Paper, NoticeInk = Palette.Leaves
        }, s =>
        {
            s.Hill(.1f, 84, 50, 6, Palette.Tundra);
            s.Hill(.8f, 86, 60, 7, Palette.Jade);
            Transform church = s.At(.12f, 54, name: "Cathedral");
            s.Box(church, 0, 2, 0, 7, 4, 4, Palette.Paper);
            s.Box(church, 0, 4, 0, 5, 5, 4.1f, Palette.Terracotta, V(0, 0, 45)).transform.localScale = V(4.9f, 4.9f, 4.1f);
            s.Dome(church, 3, 4, 2, V(4, 3, 4), Palette.Terracotta);
            for (int i = 0; i < 5; i++) s.Box(church, -2.6f + i * 1.3f, 1.3f, -2.02f, .8f, 1.8f, .1f, Palette.Koala, round: 2);
            const float z = 35, loop = 13;
            Transform tower = s.At(.56f, z, name: "Tower");
            tower.localRotation = Quaternion.Euler(0, 0, -5);
            for (int i = 0; i < 7; i++)
            {
                float w = i == 6 ? 1.7f : 2.3f;
                s.Rod(tower, 0, .55f + i * .98f, 0, w * .82f, .98f, Palette.Cream);
                s.Rod(tower, 0, .1f + i * .98f, 0, w + .25f, .16f, Palette.Paper);
                for (int k = 0; k < 9; k++) s.Rod(tower, Mathf.Cos(Mathf.PI * (1 + k / 8f)) * w / 2, .55f + i * .98f, Mathf.Sin(Mathf.PI * (1 + k / 8f)) * w / 2, .15f, .8f, Palette.Paper);
            }
            s.Rod(tower, 0, 7.05f, 0, 1.95f, .18f, Palette.Paper);
            Cue lean = s.Act(tower);
            for (int i = 0; i < 4; i++) lean.Until(1 + i * 1.9f).To(.5f, turn: V(0, 0, -3.2f * (i + 1))).To(.5f, turn: V(0, 0, -3.2f * (i + 1) + 1.1f));
            lean.Until(9.4f).To(1.6f, turn: V(0), ease: Ease.Bouncy).Until(loop);
            for (int i = 0; i < 4; i++)
            {
                Doll t = s.Person(s.B.Pivot("Tourist", V(s.X(.56f, z) - 2.2f - i * .95f, Ground, z - .8f + i % 2 * .5f)), Palette.Clothes[i * 2 + 1], 1.9f, hat: i % 2 == 0 ? Palette.Cream : (Color?)null, skin: i * 2);
                t.Root.localRotation = Quaternion.Euler(0, -90, 0);
                foreach (Transform arm in t.Arms) s.Act(arm).From(turn: V(84, 0, 0)).Wait(loop);
                Cue push = s.Act(t.Root).From(turn: V(-10, 0, 0));
                for (int k = 0; k < 4; k++) push.Until(1 + k * 1.9f).To(.5f, move: V(.45f, 0, 0), turn: V(-24, 0, 0)).To(.6f, move: V(0), turn: V(-10, 0, 0));
                push.Until(9.4f).To(.4f, move: V(-.8f, 0, 0), turn: V(12, 0, 0)).Until(11.5f).To(.8f, move: V(0), turn: V(-10, 0, 0)).Until(loop);
            }
            // Has been holding it up since ten o'clock.
            Doll poser = s.Person(s.At(.82f, 25), Palette.SlipperPink, 2.1f, hair: Palette.HairColours[4]);
            poser.Root.localRotation = Quaternion.Euler(0, 25, 0);
            foreach (int i in new[] { 0, 1 }) s.Act(poser.Arms[i]).From(turn: V(0, 0, i == 0 ? -95 : -100)).Wait(loop).Swing(turn: V(0, 0, 3), rate: .6f);
            Doll photographer = s.Person(s.At(.31f, 23), Palette.Denim, 2, hat: Palette.Tulip, skin: 5);
            photographer.Root.localRotation = Quaternion.Euler(0, -115, 0);
            foreach (Transform arm in photographer.Arms) arm.localRotation = Quaternion.Euler(95, 0, 0);
            s.Box(photographer.Body, 0, .75f, -.75f, .4f, .28f, .12f, Palette.Shadow, round: 1);
            s.Act(photographer.Body).To(2, turn: V(0, 0, 9)).Wait(1).To(2, turn: V(6, 0, -9)).Wait(1);
            s.Sign(s.At(.93f, 40), "DO NOT HELP", 0, 1.5f, 0, 2.6f, .9f, Palette.Paper, Palette.SodaRed, .9f);
        });

        // It is not clear what he is ordering.
        public static GameObject Fidget(AirportDefinition a) => Make("Fidget", a, new Look
        {
            Place = Place.LeftOfMachine, Pane = Pane.Cushion, Wall = Wall.Waves, Board = Board.Letters, Walls = Palette.Cream, Second = Palette.Lagoon, Floor = Palette.Sand, Frame = Palette.Bamboo,
            Sky = Palette.Aqua, Ground = Palette.Lagoon, Name = Palette.DeepSea, Way = "« Soon", Notice = "Shoes: optional. Passport: preferred", NoticeBoard = Palette.Bamboo
        }, s =>
        {
            s.Strip(44, 94, Palette.DeepSea, .08f, .8f);
            s.Hill(.12f, 88, 20, 4, Palette.Jade);
            s.Hill(.85f, 90, 30, 6, Palette.Jade);
            s.Dome(s.At(.2f, 17), 0, -.3f, 0, V(26, 1, 6), Palette.Sand);
            s.Palm(.02f, 20, 6);
            const float z = 31;
            float from = s.X(-.35f, z), way = s.X(1.35f, z) - from;
            Transform island = s.B.Pivot("Island", V(from, Ground, z)), ground = s.Joint(island, 0, 0, 0, "Ground");
            s.Dome(ground, 0, -.1f, 0, V(6, 1.1f, 4), Palette.Sand);
            s.Dome(ground, 0, -.12f, 0, V(7.2f, .3f, 5), Palette.Aqua);
            Transform palm = s.Joint(ground, .9f, .8f, .4f, "Palm");
            for (int i = 0; i < 5; i++) s.Pole(palm, V(i * i * .05f, i * .85f, 0), V((i + 1) * (i + 1) * .05f, (i + 1.05f) * .85f, 0), .36f - i * .03f, i % 2 == 0 ? Palette.Wood : Palette.Teddy);
            for (int i = 0; i < 7; i++) { Transform leaf = s.Joint(palm, 1.25f, 4.25f, 0, "Leaf"); leaf.localRotation = Quaternion.Euler(0, i * 51, 0); s.Box(leaf, .7f, .1f, 0, 1.4f, .07f, .5f, Palette.Leaves, V(0, 0, 10), 1); s.Box(leaf, 1.75f, -.2f, 0, 1.2f, .06f, .4f, Palette.Leaves, V(0, 0, -42), 1); }
            const float loop = 10;
            Doll castaway = s.Person(s.Joint(ground, -.9f, .85f, -.6f), Palette.Cream, 2.1f, hair: Palette.HairColours[2], trousers: Palette.Sandstone);
            s.Ball(castaway.Head, 0, .05f, -.12f, V(.5f, .5f, .42f), Palette.HairColours[2]);
            // Waves for help, and then snaps his fingers for the bill.
            s.Act(castaway.Arms[0]).From(turn: V(0, 0, -150), swing: 1).Until(5).To(.4f, turn: V(0, 0, -20), swing: 0).Until(9.5f).To(.5f, turn: V(0, 0, -150), swing: 1).Until(loop).Swing(turn: V(0, 0, 28), rate: 1.6f);
            s.Act(castaway.Arms[1]).From(turn: V(0, 0, 150), swing: 1).Until(5).To(.4f, turn: V(0, 0, 168), swing: 0).To(.3f, move: V(0, .12f, 0)).To(.2f, move: V(0)).To(.3f, move: V(0, .12f, 0)).To(.2f, move: V(0)).Until(9.5f).To(.5f, turn: V(0, 0, 150), swing: 1).Until(loop).Swing(turn: V(0, 0, -28), rate: 1.6f);
            s.Act(castaway.Root).From(swing: 1).Until(5).To(.1f, swing: 0).Until(9.5f).To(.1f, swing: 1).Until(loop).Swing(move: V(0, .12f, 0), rate: 1.6f);
            Transform table = s.Joint(ground, .1f, .95f, -1, "Table");
            s.Rod(table, 0, .35f, 0, .1f, .7f, Palette.Timber);
            s.Rod(table, 0, .72f, 0, .95f, .08f, Palette.Paper);
            s.Rod(table, .15f, .95f, 0, .16f, .4f, Palette.ToyOrange);
            s.Sign(ground, "HELP\n(or service)", 2.2f, 1.7f, -.9f, 1.9f, 1, Palette.Timber, Palette.Paper, .7f, V(0, 0, -4));
            s.Act(island, 12).To(30, move: V(way, 0, 0), ease: Ease.Steady).Swing(move: V(0, .12f, 0), turn: V(0, 0, 1.6f), rate: .28f);
            // The waiter is on his way, on the next wave.
            Transform board = s.B.Pivot("Waiter", V(from, Ground + .1f, z - 5));
            Doll waiter = s.Person(board, Palette.Shadow, 1.9f, hair: Palette.Shadow, skin: 5);
            waiter.Root.localRotation = Quaternion.Euler(0, -60, 0);
            waiter.Arms[1].localRotation = Quaternion.Euler(0, 0, 130);
            s.Rod(s.Hand(waiter, 1), 0, -.1f, 0, .8f, .06f, Palette.Steel, V(0, 0, -130), .8f);
            s.Ball(board, 0, 0, 0, V(3, .18f, .9f), Palette.ConsoleYellow);
            s.Act(board, 9).To(22, move: V(way, 0, 0), ease: Ease.Steady).Swing(move: V(0, .15f, 0), turn: V(0, 0, 5), rate: .4f);
            Transform fin = s.At(.1f, 42);
            s.Cone(fin, 0, 0, 0, 1, 1, Palette.Koala, V(0, 0, 14)).transform.localScale = V(1, 1, .2f);
            s.Act(fin).To(12, move: V(13, 0, 0)).To(0, turn: V(0, 180, 0)).To(12, move: V(0)).To(0, turn: V(0));
            s.Clouds(Palette.Cloud, 100, (.3f, 16, 1.2f), (.8f, 18, 1));
        });

        // Red at all heights.
        public static GameObject Marraketchup(AirportDefinition a) => Make("Marraketchup", a, new Look
        {
            Place = Place.UnderName, Pane = Pane.Arch, Wall = Wall.Diamonds, Board = Board.Hanging, Walls = Palette.Dawn, Second = Palette.DeepSea, Floor = Palette.DeepSea, Tiles = Palette.Cream, Frame = Palette.DeepSea,
            Sky = Palette.Sunset, Ground = Palette.Terracotta, Name = Palette.CarpetRed, Ink = Palette.Banana, Way = "« Carpets", Notice = "Roll up your vehicle", NoticeBoard = Palette.DeepSea, NoticeInk = Palette.Paper
        }, s =>
        {
            s.Mountain(.3f, 88, 60, 11, Palette.Dusk, Palette.Cloud);
            s.Mountain(.9f, 86, 50, 9, Palette.Dusk, Palette.Cloud);
            for (int i = 0; i < 8; i++)
            {
                float h = 2.6f + i * 5 % 3 * .9f;
                Transform house = s.At(-.02f + i * .15f, 50, name: "House");
                s.Box(house, 0, h / 2, 0, 3.8f, h, 3, i % 2 == 0 ? Palette.Terracotta : Palette.Sandstone);
                for (int k = 0; k < 5; k++) s.Box(house, -1.6f + k * .8f, h + .15f, -1.3f, .4f, .4f, .4f, i % 2 == 0 ? Palette.Terracotta : Palette.Sandstone);
                foreach (int side in new[] { -1, 1 }) s.Box(house, side * .9f, h * .55f, -1.52f, .6f, .95f, .08f, Palette.DeepSea, round: 2);
            }
            Transform minaret = s.At(.85f, 46, name: "Tower");
            s.Box(minaret, 0, 3.4f, 0, 1.9f, 6.8f, 1.9f, Palette.Ochre);
            s.Box(minaret, 0, 7.3f, 0, 1.1f, 1.2f, 1.1f, Palette.Ochre);
            const float z = 29, loop = 15;
            Transform post = s.At(.66f, z + 1.4f, name: "Traffic light");
            s.Rod(post, 0, 3, 0, .2f, 6, Palette.Gunmetal);
            s.Box(post, 0, 5.4f, 0, .95f, 2.3f, .6f, Palette.Shadow, round: 1);
            void Lamp(float y, Color colour, float on, float off)
            {
                s.Ball(post, 0, y, -.3f, .55f, Palette.Gunmetal);
                s.Act(s.Ball(post, 0, y, -.35f, .6f, colour, 0, 2.2f).transform).From(size: V(.001f)).Until(on).To(0, size: V(1)).Until(off).To(0, size: V(.001f)).Until(loop);
            }
            Lamp(6, Palette.SodaRed, .5f, 10);
            Lamp(4.8f, Palette.LiquidLamp, 10.3f, 14.8f);
            float from = s.X(-.3f, z), way = s.X(1.35f, z) - from, stop = s.X(.5f, z) - from;
            Transform carpet = s.B.Pivot("Carpet", V(from, Ground + 3.1f, z));
            for (int i = 0; i < 9; i++)
            {
                Transform strip = s.Joint(carpet, -1.8f + i * .45f, 0, 0, "Strip");
                s.Box(strip, 0, 0, 0, .5f, .1f, 2, i % 2 == 0 ? Palette.CarpetRed : Palette.Mustard);
                s.Box(strip, 0, .02f, 0, .5f, .1f, 1, i % 3 == 0 ? Palette.Lagoon : Palette.CarpetRed);
                s.Act(strip).Swing(move: V(0, .13f, 0), turn: V(0, 0, 9), rate: .9f, phase: -i * .13f);
            }
            s.Act(carpet).To(3.2f, move: V(stop, 0, 0), ease: Ease.Landing).Until(10.4f).To(3.2f, move: V(way, .6f, 0), ease: Ease.Falling).Until(loop).Swing(move: V(0, .12f, 0), rate: .35f);
            Transform rider = s.Joint(carpet, -.1f, .15f, 0, "Rider");
            s.Cone(rider, 0, 0, 0, 1.5f, 1.3f, Palette.Cream, top: .45f);
            s.Ball(rider, 0, 1.55f, 0, V(.6f, .66f, .58f), Palette.SkinTones[4]);
            s.Ball(rider, .05f, 1.42f, -.08f, V(.5f, .5f, .5f), Palette.HairColours[7]);
            s.Ball(rider, 0, 1.85f, 0, V(.85f, .5f, .8f), Palette.DeepSea);
            Transform hand = s.Joint(rider, .45f, .75f, -.3f, "Hand");
            s.Ball(hand, .3f, 0, 0, V(.7f, .2f, .2f), Palette.Cream);
            s.Act(hand).From(swing: 0).Until(5).To(.1f, swing: 1).Until(10).To(.1f, swing: 0).Until(loop).Swing(turn: V(0, 0, 22), rate: 2.4f);
            s.Act(rider).Until(3).To(.3f, turn: V(0, 0, -12)).To(.5f, turn: V(0)).Until(6).To(.5f, turn: V(0, -50, 0)).Wait(.8f).To(.5f, turn: V(0)).Until(10.5f).To(.4f, turn: V(0, 0, 14)).To(1, turn: V(0)).Until(loop);
            // Nobody is crossing. Somebody is thinking about it.
            Creature camel = s.Animal(s.At(.78f, 25), new Scenery.Shape { Long = 1.9f, Round = 1, Legs = 1.2f, Neck = 1, NeckAngle = 55, Skull = .46f, Snout = .45f, Ears = .18f, Tail = .7f, TailAngle = -75, Fur = Palette.Teddy, Belly = Palette.Teddy, Face = Palette.Teddy });
            s.Ball(camel.Body, 0, .5f, 0, V(1, 1, .7f), Palette.Teddy);
            camel.Root.localRotation = Quaternion.Euler(0, 160, 0);
            s.Act(camel.Head).To(6, turn: V(0)).To(.6f, turn: V(0, 50, 0)).Wait(2).To(.6f, turn: V(0)).Until(loop).Swing(turn: V(0, 0, 6), rate: 1.3f);
            s.Palm(.14f, 25, 5);
        }, s => Lanterns(s, Palette.ToyOrange, -4.6f, -3));

        // The warranty does not cover aircraft.
        public static GameObject LostSeoul(AirportDefinition a) => Make("Lost Seoul", a, new Look
        {
            Place = Place.TvOnWall, Pane = Pane.Cushion, Wall = Wall.Dado, Board = Board.Lit, Walls = Palette.Paper, Second = Palette.Lavender, Floor = Palette.Ice, Frame = Palette.Paper,
            Sky = Palette.Lavender, Ground = Palette.Concrete, Name = Palette.ConsoleTeal, Ink = Palette.Paper, Way = "5G ates »", Notice = "The floor is being cleaned. So is the rest", NoticeBoard = Palette.ConsoleTeal, NoticeInk = Palette.Paper
        }, s =>
        {
            s.Hill(.25f, 88, 60, 7, Palette.Jade);
            Transform needle = s.At(.25f, 84, 6.6f);
            s.Cone(needle, 0, 0, 0, 1, 6, Palette.Paper, top: .4f);
            s.Rod(needle, 0, 4, 0, 2.4f, 1, Palette.SodaRed);
            Color[] neon = { Palette.NeonPink, Palette.ConsoleTeal, Palette.Banana };
            for (int i = 0; i < 8; i++) s.Block(-.02f + i * .15f, 66, 3.6f, 3.4f + i * 7 % 5 * .9f, Palette.Paper, i % 3 == 0 ? neon[i % 2] : Palette.TvPicture);
            for (int i = 0; i < 8; i++) s.Box(s.At(-.04f + i * .15f, 31), 0, .03f, 0, 1.7f, .05f, .3f, Palette.Paper);
            const float z = 31, loop = 17;
            float left = s.X(.2f, z), right = s.X(.95f, z), plane = s.X(.74f, z);
            Transform robot = s.B.Pivot("Robot", V(left, Ground, z));
            s.Rod(robot, 0, .5f, 0, 4.4f, .75f, Palette.Paper, shine: .5f);
            s.Rod(robot, 0, .5f, 0, 4.5f, .3f, Palette.Shadow);
            s.Rod(robot, 0, .9f, 0, 2.2f, .14f, Palette.Gunmetal, shine: .7f);
            s.Rod(robot, 0, 1.05f, 0, .8f, .3f, Palette.Shadow, shine: .7f);
            foreach (int side in new[] { -1, 1 }) s.Ball(robot, side * .55f, .72f, -2.1f, V(.5f, .22f, .2f), Palette.ConsoleTeal, glow: 1.6f);
            s.Act(s.Joint(robot, 0, 0, 0)).Swing(turn: V(0, 30, 0), rate: 1);
            // Up and down the runway, then a soft bump, and then a decision.
            s.Act(robot).To(3, move: V(7, 0, -4.5f)).To(.7f, turn: V(0, 120, 0)).To(3, move: V(0, 0, -4.5f)).To(.6f, turn: V(0, 200, 0)).To(1.4f, move: V(1, 0, 0)).To(2, move: V(plane - left - 4.7f, 0, 0), ease: Ease.Steady).To(.35f, move: V(plane - left - 5.4f, 0, 0), ease: Ease.Landing).Until(12)
                .To(.9f, move: V(plane - left - 1.5f, 0, 0), ease: Ease.Falling).To(.25f, size: V(1.1f, 1.6f, 1.1f)).To(.6f, size: V(1), ease: Ease.Bouncy).Until(15.2f).To(1.8f, move: V(0), turn: V(0, 360, 0)).Until(loop);
            Vehicle jet = s.Plane(s.B.Pivot("Jet", V(plane, Ground, z + .4f)), 7.5f, Palette.NeonPink, "AIR SORRY");
            s.Act(jet.Root).Until(12).To(.3f, turn: V(0, 0, 5)).To(.75f, move: V(-.9f, .3f, -.4f), size: V(.02f), turn: V(0, 0, -70), ease: Ease.Falling).To(0, size: V(.001f), move: V(7, 0, 0), turn: V(0)).Until(15.3f).To(0, size: V(1)).To(1.6f, move: V(0), ease: Ease.Landing).Until(loop);
            for (int i = 0; i < 9; i++)
            {
                Transform dirt = s.B.Pivot("Dirt", V(left + 1 + i * .8f, Ground + .1f, z - 5.6f + i % 3 * .7f));
                s.Ball(dirt, 0, 0, 0, V(.35f, .14f, .3f), Palette.Mud);
                s.Act(dirt).Until(.35f + i * .32f).To(.1f, size: V(.001f)).Until(15).To(.5f, size: V(1)).Until(loop);
            }
            Doll pilot = s.Person(s.At(.95f, 26), Palette.Shadow, 2, hat: Palette.Indigo, skin: 1);
            pilot.Root.localRotation = Quaternion.Euler(0, 55, 0);
            foreach (int i in new[] { 0, 1 }) s.Act(pilot.Arms[i]).Until(12.6f).To(.3f, turn: V(0, 0, i == 0 ? -150 : 150)).Until(14.5f).To(.5f, turn: V(0)).Until(loop);
            s.Act(pilot.Root).Until(12.4f).To(.3f, move: V(0), hop: .6f).Until(loop);
        });

        // Flight 404 to Madrid has been delayed by eight bars.
        public static GameObject BuenosErrors(AirportDefinition a) => Make("Buenos Errors", a, new Look
        {
            Place = Place.NextToTv, Pane = Pane.Window, Wall = Wall.Bricks, Board = Board.Hanging, Walls = Palette.Aqua, Second = Palette.Paper, Floor = Palette.Shadow, Tiles = Palette.Paper, Frame = Palette.Shadow,
            Sky = Palette.Dusk, Ground = Palette.Concrete, Name = Palette.Shadow, Ink = Palette.Aqua, Way = "Tango »", Notice = "It takes two forms of ID", NoticeBoard = Palette.Tulip, NoticeInk = Palette.Paper
        }, s =>
        {
            Color[] walls = { Palette.Tulip, Palette.Banana, Palette.RoyalBlue, Palette.Leaves, Palette.ToyOrange, Palette.Lagoon };
            for (int i = 0; i < 8; i++)
            {
                float h = 3.4f + i % 3 * .9f;
                Transform house = s.At(-.02f + i * .15f, 52, name: "House");
                s.Box(house, 0, h / 2, 0, 3.4f, h, 3, walls[i % 6]);
                for (int k = 0; k < 4; k++) s.Box(house, (k % 2 - .5f) * 1.6f, 1 + k / 2 * 1.5f, -1.52f, .8f, .95f, .1f, walls[(i + 2 + k) % 6]);
            }
            const float z = 31, loop = 16;
            Transform floor = s.At(.5f, z, name: "Dance floor");
            s.Rod(floor, 0, .03f, 0, 12, .05f, Palette.Banana, glow: .25f).transform.localScale = V(12, .05f, 9);
            Transform couple = s.Joint(floor, 0, 0, 0, "Couple");
            s.Act(couple).To(3, turn: V(0, -180, 0)).Wait(.6f).To(2.4f, turn: V(0, -540, 0)).Wait(1.9f).To(2.6f, turn: V(0, -360, 0)).Wait(.5f).To(3.4f, turn: V(0, -720, 0)).Until(loop);
            for (int i = 0; i < 2; i++)
            {
                int side = i * 2 - 1;
                Transform place = s.Joint(couple, side * 2, 0, 0, "Partner");
                place.localRotation = Quaternion.Euler(0, i == 0 ? 0 : 180, 0);
                Vehicle truck = s.Tractor(place, i == 0 ? Palette.Shadow : Palette.Tulip, 2.7f);
                // Closer, apart, and closer. One of them bends backwards, and it has no joints.
                s.Act(truck.Root).To(1.5f, move: V(.55f, 0, 0)).To(1.5f, move: V(-1.4f, 0, 0)).To(.6f, move: V(.5f, 0, 0)).To(2.4f).To(.5f, turn: V(0, 0, i == 0 ? -22 : 32), move: V(i == 0 ? .7f : 0, i == 0 ? 0 : .35f, 0)).Wait(.9f).To(.5f, turn: V(0), move: V(0)).To(2.6f, move: V(-1, 0, 0)).To(.5f, move: V(.55f, 0, 0)).Until(14).To(.4f, move: V(-.6f, 0, 0), hop: .7f).Until(loop);
                foreach (Transform wheel in truck.Wheels) s.Act(wheel).Swing(turn: V(0, 0, 90), rate: .35f);
                foreach (int eye in new[] { -1, 1 }) { s.Ball(truck.Body, 1.28f, .95f, eye * .42f, .34f, Palette.Paper, .5f, .4f); s.Ball(truck.Body, 1.42f, .95f, eye * .42f, .15f, Palette.Shadow, .5f); }
                if (i == 0) { s.Rod(truck.Body, 1.42f, .55f, 0, .1f, .9f, Palette.Leaves, V(90, 0, 0)); s.Ball(truck.Body, 1.42f, .55f, -.5f, .3f, Palette.Tulip); s.Rod(truck.Body, -.5f, 2.35f, 0, 1.2f, .08f, Palette.Gunmetal); s.Rod(truck.Body, -.5f, 2.55f, 0, .75f, .4f, Palette.Gunmetal); }
                else for (int k = 0; k < 5; k++) s.Ball(truck.Body, -1.2f, .3f + k % 2 * .2f, -.6f + k * .3f, .45f, Palette.Mustard);
                s.Suitcase(truck.Body, -.75f, .95f, 0, i * 2, .8f);
            }
            Transform band = s.At(.13f, 26, name: "Band");
            Doll player = s.Person(band, Palette.Shadow, 2, hat: Palette.Gunmetal, skin: 2);
            foreach (int i in new[] { 0, 1 }) s.Act(player.Arms[i]).From(turn: V(70, i == 0 ? 20 : -20, 0)).Wait(loop).Swing(turn: V(0, i == 0 ? 22 : -22, 0), rate: .6f);
            for (int i = 0; i < 6; i++) { Transform fold = s.Joint(player.Body, 0, .35f, -.6f, "Fold"); s.Box(fold, (i - 2.5f) * .12f, 0, 0, .07f, .5f, .4f, i % 5 == 0 ? Palette.Wood : Palette.Tulip); s.Act(fold).Swing(move: V((i - 2.5f) * .07f, 0, 0), rate: .6f); }
            s.Act(player.Root).Swing(turn: V(0, 0, 4), rate: .6f);
            for (int i = 0; i < 3; i++) { Doll d = s.Person(s.At(.83f + i * .07f, 28 + i), Palette.Clothes[i * 3], 1.8f, true, skin: i * 3); d.Root.localRotation = Quaternion.Euler(0, 40, 0); foreach (int k in new[] { 0, 1 }) s.Act(d.Arms[k]).From(turn: V(75, k == 0 ? -28 : 28, 0)).Wait(loop).Swing(turn: V(0, k == 0 ? 14 : -14, 0), rate: 2.4f); }
        }, s => Bunting(s, Palette.Aqua, Palette.Paper));

        // Allow two people and 2400 years.
        public static GameObject Athinks(AirportDefinition a) => Make("Athinks", a, new Look
        {
            Place = Place.Panorama, Pane = Pane.Window, Wall = Wall.Dado, Board = Board.Letters, Walls = Palette.Paper, Second = Palette.RoyalBlue, Floor = Palette.Paper, Tiles = Palette.RoyalBlue, Frame = Palette.Paper,
            Sky = Palette.OutbackSky, Ground = Palette.Savanna, Name = Palette.RoyalBlue, Way = "Gate A-Z »", Notice = "I think,\ntherefore\nI queue", NoticeBoard = Palette.RoyalBlue, NoticeInk = Palette.Paper
        }, s =>
        {
            s.Strip(66, 94, Palette.Sea, shine: .7f);
            s.Hill(.15f, 90, 36, 6, Palette.Tundra);
            s.Hill(.9f, 88, 40, 5, Palette.Tundra);
            const float z = 40, loop = 19;
            Transform hill = s.At(.5f, z + 2, name: "Hill");
            s.Cone(hill, 0, 0, 0, 24, 1, Palette.Sandstone, top: .8f).transform.localScale = V(24, 1, 12);
            Transform temple = s.Joint(hill, -1, 1, -1, "Temple");
            for (int i = 0; i < 2; i++) s.Box(temple, 0, .15f + i * .25f, 0, 12.6f - i * .7f, .25f, 5.6f - i * .6f, Palette.Cream);
            Cue Drop(Transform what, float at, float height = 7) => s.Act(what).From(move: V(0, height, 0), size: V(.001f)).Until(at).To(0, size: V(1)).To(.45f, move: V(0), ease: Ease.Falling).To(.12f, size: V(1.1f, .9f, 1.1f)).To(.3f, size: V(1));
            void Column(Transform at) { s.Rod(at, 0, 1.45f, 0, .72f, 2.7f, Palette.Paper); s.Box(at, 0, 2.85f, 0, 1, .2f, 1, Palette.Paper); s.Box(at, 0, .08f, 0, .95f, .16f, .95f, Palette.Paper); for (int k = -1; k < 2; k++) s.Rod(at, k * .2f, 1.45f, -.33f + Mathf.Abs(k) * .05f, .07f, 2.6f, Palette.Smog); }
            for (int i = 0; i < 7; i++) { Transform column = s.Joint(temple, -5.1f + i * 1.7f, .52f, -1.7f, "Column"); Column(column); Drop(column, 1 + i * .7f).Until(16.9f).To(.8f, move: V(0, -.2f, 0), turn: V(0, 0, 85 - i * 3), ease: Ease.Falling).To(.3f, size: V(.001f)).Until(loop); }
            for (int i = 0; i < 6; i++) s.Box(temple, -4.25f + i * 1.7f, 1.9f, 1.2f, 1, 2.8f, .5f, Palette.Cream);
            Transform beam = s.Joint(temple, 0, 3.6f, 0, "Beam");
            s.Box(beam, 0, .25f, 0, 11.9f, .6f, 4.6f, Palette.Paper);
            for (int i = 0; i < 9; i++) s.Box(beam, -5.2f + i * 1.3f, .25f, -2.32f, .5f, .5f, .08f, i % 2 == 0 ? Palette.RoyalBlue : Palette.Terracotta);
            Drop(beam, 6.6f).Until(16.8f).To(.6f, move: V(0, -2.9f, 0), turn: V(0, 0, 5), ease: Ease.Falling).To(.5f).To(.3f, size: V(.001f)).Until(loop);
            Transform roof = s.Joint(temple, 0, 4.2f, 0, "Roof");
            s.Cutout(roof, 0, 0, 0, 4.8f, Palette.Paper, P(-6.2f, 0), P(6.2f, 0), P(0, 1.9f));
            s.Cutout(roof, 0, .25f, -2.42f, .1f, Palette.Terracotta, P(-4.6f, 0), P(4.6f, 0), P(0, 1.35f));
            Drop(roof, 7.8f).Until(16.7f).To(.7f, move: V(0, -3.3f, 0), turn: V(0, 0, -7), ease: Ease.Falling).To(.5f).To(.3f, size: V(.001f)).Until(loop);
            // One left over. It is always the important one.
            Transform box = s.At(.12f, 28, name: "Box");
            s.Box(box, 0, .5f, 0, 3.4f, 1, 1.5f, Palette.Cardboard);
            s.Text(box, "PARTHENÖN", 0, .58f, -.78f, 3, .6f, Palette.Shadow);
            Doll builder = s.Person(s.At(.82f, 29), Palette.Paper, 2.2f, hat: Palette.ConsoleYellow, skin: 3);
            builder.Root.localRotation = Quaternion.Euler(0, 20, 0);
            Transform left = s.Joint(builder.Root, 1.3f, 0, 0, "Left over");
            Column(left);
            s.Act(left).From(size: V(.6f)).Wait(loop);
            left.localScale = V(.95f);
            s.Box(builder.Body, -.05f, .42f, -.62f, .75f, .55f, .04f, Palette.Paper, V(25, 0, 0));
            s.Act(builder.Arms[0]).From(turn: V(62, 0, 0)).Wait(loop);
            s.Act(builder.Arms[1]).From(turn: V(62, 0, 0)).Until(10).To(.5f, turn: V(0, 0, 160), swing: 1).Until(14).To(.5f, turn: V(62, 0, 0)).Until(16.8f).To(.3f, turn: V(0, 0, 165)).Until(18.4f).To(.5f, turn: V(62, 0, 0)).Until(loop).Swing(turn: V(0, 0, 9), rate: 1.6f);
            s.Act(builder.Head).From(turn: V(18, 0, 0)).Until(9.4f).To(.4f, turn: V(0, -45, 0)).Wait(1).To(.4f, turn: V(0, 30, 0)).Until(14).To(.4f, turn: V(18, 0, 0)).Until(16.5f).To(.3f, turn: V(0, 30, 0)).Until(loop);
            for (int i = 0; i < 3; i++) s.Ball(s.At(.95f + i * .03f, 46 - i * 6), 0, 1.2f, 0, V(2, 2.6f, 2), Palette.Tundra);
        });
    }
}
