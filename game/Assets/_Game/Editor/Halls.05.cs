using System.Linq;
using UnityEngine;
using Wayc.Game;
using static Wayc.EditorTools.Scenery;

namespace Wayc.EditorTools
{
    /// <summary>Airports 5 to 9.</summary>
    internal static partial class Halls
    {
        // Every day at the same time. The sheep has stopped counting.
        public static GameObject Reykjavik(AirportDefinition a) => Make("Reykjavik", a, new Look
        {
            Place = Place.UnderName, Pane = Pane.Cushion, Wall = Wall.Diamonds, Board = Board.Framed, Walls = Palette.Ice, Second = Palette.DeepSea, Floor = Palette.Basalt, Frame = Palette.Paper,
            Sky = Palette.Ice, Ground = Palette.Tundra, Name = Palette.DeepSea, Way = "Gate. »", Notice = "Warm water: everywhere", NoticeBoard = Palette.SodaRed, NoticeInk = Palette.Paper
        }, s =>
        {
            s.Mountain(.15f, 80, 34, 15, Palette.Basalt, Palette.Cloud);
            s.Mountain(.62f, 84, 44, 11, Palette.Koala, Palette.Cloud);
            s.Mountain(1f, 78, 26, 13, Palette.Basalt, Palette.Cloud);
            for (int i = 0; i < 4; i++)
            {
                Transform house = s.At(.04f + i * .1f, 52, name: "House");
                s.Box(house, 0, 1, 0, 2.6f, 2, 2.4f, new[] { Palette.Paper, Palette.SodaRed, Palette.Mustard, Palette.DeepSea }[i]);
                s.Box(house, 0, 2.15f, 0, 2, 2, 2.6f, new[] { Palette.SodaRed, Palette.Gunmetal, Palette.ClubGreen, Palette.Terracotta }[i], V(0, 0, 45));
                foreach (int side in new[] { -1, 1 }) s.Box(house, side * .6f, 1.1f, -1.22f, .5f, .6f, .1f, Palette.TvPicture, shine: .7f);
            }
            const float z = 27, loop = 13;
            Transform spring = s.At(.6f, z, name: "Geyser");
            s.Cone(spring, 0, -.1f, 0, 5, .65f, Palette.Koala, top: .5f);
            s.Rod(spring, 0, .5f, 0, 2.2f, .12f, Palette.Lagoon, shine: .9f);
            Transform water = s.Joint(spring, 0, .5f, 0, "Water");
            s.Rod(water, 0, 3, 0, .9f, 6, Palette.Cloud, glow: .2f);
            for (int i = 0; i < 9; i++) s.Ball(water, Mathf.Sin(i * 2.4f) * .5f * (1 + i * .12f), 1 + i * .62f, Mathf.Cos(i * 2.4f) * .5f, 1 + i * .13f, i % 3 == 0 ? Palette.Aqua : Palette.Cloud, 0, .2f);
            s.Act(water).From(size: V(1, .001f, 1)).Wait(3.4f).To(.35f, size: V(1, 1.05f, 1), ease: Ease.Landing).Wait(1.2f).To(1.3f, size: V(.6f, .001f, .6f), ease: Ease.Falling).Until(loop).Swing(move: V(.05f, .12f, 0), rate: 5);
            foreach (int i in new[] { 0, 1, 2 }) s.Act(s.Ball(spring, i - 1, 1, .3f, .7f, Palette.Cloud, 0, .3f).transform, i * 1.1f).To(3.3f, move: V(.8f, 3, 0), size: V(.01f), ease: Ease.Steady);

            Launch(s, spring, 0, .58f, loop);
            foreach ((float part, float depth, float size) in new[] { (.13f, 24f, 1.05f), (.3f, 33f, 1f), (.93f, 31f, 1.1f) })
            {
                Creature other = s.Sheep(s.At(part, depth), size);
                s.Act(other.Head, part * 9).To(3, turn: V(0, 0, -55)).Wait(3).To(1, turn: V(0, 0, 0)).Wait(2).Swing(turn: V(0, 0, 4), rate: 1.7f);
            }
            s.Clouds(Palette.Cloud, 90, (.2f, 17, 1.2f), (.7f, 19, 1));
        });

        /// <summary>Up it goes, and down again, without a break in the chewing.</summary>
        private static void Launch(Scenery s, Transform spring, float x, float y, float loop)
        {
            Creature sheep = s.Sheep(s.Joint(spring, x, y, 0), 1.15f);
            Cue life = s.Act(sheep.Root).From(swing: 0).Wait(3.4f).To(1, move: V(-1.2f, 5.2f, 0), turn: V(0, 0, 250), ease: Ease.Landing).To(.95f, move: V(-5.2f, -.6f, -.5f), turn: V(0, 0, 360), ease: Ease.Falling)
                .To(.12f, size: V(1.15f, .7f, 1.15f)).To(.5f, size: V(1), ease: Ease.Bouncy).Wait(2.2f).To(0, turn: V(0, 0, 0), swing: 1).To(3, move: V(0), ease: Ease.Steady).To(.1f, swing: 0).Until(loop);
            s.Trot(sheep, along: life);
            s.Act(sheep.Head).Swing(turn: V(0, 0, 7), rate: 1.8f);
        }

        // Lunch is served, weather permitting.
        public static GameObject CapeDown(AirportDefinition a) => Make("Cape Down", a, new Look
        {
            Place = Place.TvOverMachine, Pane = Pane.Window, Wall = Wall.Stripes, Board = Board.Hanging, Walls = Palette.Cream, Second = Palette.ConsoleYellow, Floor = Palette.Terracotta, Tiles = Palette.Sandstone, Frame = Palette.Leaves,
            Sky = Palette.OutbackSky, Ground = Palette.Savanna, Name = Palette.Leaves, Way = "« Table »", Notice = "Please wait to be seated", NoticeBoard = Palette.Shadow, NoticeInk = Palette.Paper
        }, s =>
        {
            s.Strip(40, 56, Palette.Sea, shine: .6f);
            const float z = 68, loop = 18, top = 5.4f;
            Transform table = s.At(.5f, z, name: "Table mountain");
            s.Cone(table, 0, 0, 0, 30, top, Palette.Mud, top: .74f).transform.localScale = V(30, top, 12);
            for (int i = 0; i < 9; i++) s.Cone(table, -12 + i * 3, 0, -4.4f, 3.4f, 3 + i * 5 % 3 * .8f, i % 2 == 0 ? Palette.Tundra : Palette.Mud, top: .2f);
            foreach (int side in new[] { -1, 1 }) s.Cone(table, side * 17.5f, 0, 2, 11, 4.2f, Palette.Mud);
            // The cloth comes in from the sea, as it does most days.
            Transform cloth = s.Joint(table, -11.1f, top + .05f, 0, "Cloth");
            s.Box(cloth, 11.1f, .1f, 0, 23, .3f, 9.4f, Palette.Paper, round: 1);
            for (int i = 0; i < 12; i++) s.Box(cloth, .9f + i * 1.86f, -.75f - i % 2 * .22f, -4.72f, 1.8f, 1.9f + i % 2 * .44f, .2f, i % 2 == 0 ? Palette.Paper : Palette.SodaRed, round: 1);
            s.Act(cloth).From(size: V(.001f, 1, 1)).Wait(1).To(2, size: V(1)).Until(13.4f).To(.35f, move: V(34, 1, 0), ease: Ease.Falling).To(0, size: V(.001f, 1, 1), move: V(0)).Until(loop);
            for (int i = 0; i < 4; i++)
            {
                Transform plate = s.Joint(table, new[] { -7.6f, -3.6f, 3.6f, 7.6f }[i], top + .4f, -2.6f, "Plate");
                s.Rod(plate, 0, .1f, 0, 3, .2f, Palette.Ice, shine: .8f);
                s.Rod(plate, 0, .22f, 0, 2, .12f, Palette.Paper, shine: .8f);
                s.Ball(plate, 0, .5f, 0, V(1.2f, .7f, 1), i % 2 == 0 ? Palette.Ham : Palette.Lettuce);
                foreach (int side in new[] { -1, 1 }) s.Box(plate, side * 1.75f, .1f, 0, .18f, .1f, 1.9f, Palette.Steel, shine: .8f);
                // Whoever pulls the cloth away has practised. Nearly everything stays.
                Cue cue = s.Act(plate).From(move: V(0, 9, 0), size: V(.001f)).Wait(3.3f + i * .6f).To(0, size: V(1)).To(.9f, move: V(0), ease: Ease.Falling).To(.5f, size: V(1), ease: Ease.Bouncy).Until(13.5f).To(.5f, move: V(0, -.3f, 0), hop: .9f);
                if (i == 3) cue.To(1.6f, move: V(9, -9, -3), turn: V(0, 0, -300), ease: Ease.Falling);
                cue.Until(16.5f).To(.6f, size: V(.001f)).Until(loop);
            }
            Transform candle = s.Joint(table, 0, top + .3f, 0, "Candle");
            s.Rod(candle, 0, .2f, 0, 2, .4f, Palette.ConsoleYellow, shine: .7f);
            s.Rod(candle, 0, 1.9f, 0, .8f, 3.2f, Palette.SodaRed, shine: .4f);
            Transform flame = s.Joint(candle, 0, 3.6f, 0, "Flame");
            s.Ball(flame, 0, .5f, 0, V(.55f, 1.3f, .55f), Palette.Banana, glow: 2);
            s.Act(flame).From(size: V(.001f)).Wait(7.6f).To(.4f, size: V(1), ease: Ease.Bouncy).Until(13.4f).To(.2f, size: V(.001f)).Until(loop).Swing(move: V(.05f, 0, 0), turn: V(0, 0, 6), rate: 2.3f);
            s.Act(candle).From(move: V(0, 10, 0), size: V(.001f)).Wait(5.9f).To(0, size: V(1)).To(1, move: V(0), ease: Ease.Falling).To(.5f, size: V(1), ease: Ease.Bouncy).Until(16.5f).To(.6f, size: V(.001f)).Until(loop);
            for (int i = 0; i < 7; i++) s.Block(-.02f + i * .17f, 58, 2.4f, 1.2f + i * 3 % 4 * .5f, i % 2 == 0 ? Palette.Paper : Palette.Sandstone, d: 2);
            s.Tree(.02f, 24, 4.2f, Palette.Tundra);
            s.Tree(.98f, 27, 5, Palette.Tundra);
        });

        // It has a ticket like everybody else.
        public static GameObject Tokyo(AirportDefinition a) => Make("Tokyo", a, new Look
        {
            Place = Place.NextToTv, Pane = Pane.Window, Wall = Wall.Planks, Board = Board.Lit, Walls = Palette.Cream, Second = Palette.Timber, Floor = Palette.TeddyLight, Frame = Palette.Wood,
            Sky = Palette.Sakura, Ground = Palette.Concrete, Name = Palette.NeonPink, Way = "Exact »", Notice = "We are sorry for the 4 second delay", NoticeBoard = Palette.Paper, NoticeInk = Palette.SodaRed
        }, s =>
        {
            s.Mountain(.2f, 88, 46, 15, Palette.Indigo, Palette.Cloud);
            for (int i = 0; i < 7; i++) s.Block(-.02f + i * .17f, 60 - i % 2 * 5, 4.4f, 3.4f + i * 7 % 5 * 1.1f, new[] { Palette.Smog, Palette.Ice, Palette.Concrete }[i % 3]);
            Transform tower = s.At(.93f, 56, name: "Tower");
            for (int i = 0; i < 4; i++) s.Cone(tower, 0, i * 2.4f, 0, 3.6f - i * .85f, 2.5f, i % 2 == 0 ? Palette.ToyOrange : Palette.Paper, top: .68f);

            const float z = 32, loop = 14;
            Transform monster = s.At(.52f, z, name: "Monster");
            monster.localRotation = Quaternion.Euler(0, -32, 0);
            Transform body = s.Joint(monster, 0, 0, 0, "Body");
            Color skin = Palette.Monster, belly = Palette.Bamboo;
            s.Ball(body, 0, 2.7f, 0, V(3, 4, 2.8f), skin);
            s.Ball(body, 0, 2.5f, -.3f, V(2.3f, 3.4f, 2.5f), belly);
            for (int i = 0; i < 4; i++) s.Box(body, 0, 1.6f + i * .62f, -1.5f + Mathf.Abs(i - 1.5f) * .08f, 1.5f, .07f, .14f, skin, round: 1);
            Transform head = s.Joint(body, 0, 4.5f, 0, "Head");
            s.Ball(head, 0, .7f, 0, V(1.9f, 1.8f, 1.9f), skin);
            s.Ball(head, 0, .4f, -.75f, V(1.6f, .95f, 1.4f), skin);
            s.Box(head, 0, .22f, -1.42f, 1, .06f, .12f, Palette.Shadow, round: 1);
            foreach (int side in new[] { -1, 1 })
            {
                s.Ball(head, side * .5f, 1.15f, -.62f, .46f, Palette.Paper, .7f);
                s.Ball(head, side * .5f, 1.1f, -.82f, .2f, Palette.Shadow, .7f);
                s.Cone(head, side * .3f, .2f, -1.35f, .16f, .2f, Palette.Paper, V(180, 0, 0));
                s.Ball(body, side * .95f, .45f, -.3f, V(1.2f, .9f, 1.9f), skin);
                for (int toe = -1; toe < 2; toe++) s.Cone(body, side * .95f + toe * .32f, .22f, -1.15f, .26f, .35f, Palette.Paper, V(-90, 0, 0));
            }
            for (int i = 0; i < 6; i++) s.Cone(body, 0, 1.2f + i * .85f, 1.35f - Mathf.Abs(i - 1.5f) * .22f, .9f, 1, Palette.Jade, V(60, 0, 0)).transform.localScale = V(.25f, 1, .9f);
            Transform tail = s.Joint(body, 0, 1, 1, "Tail");
            for (int i = 0; i < 5; i++) s.Ball(tail, i * i * .12f, -.25f - i * .07f, i * .7f, 1.5f - i * .25f, skin);
            s.Act(tail).Swing(turn: V(0, 16, 0), rate: .35f);
            // Looks at its watch. Says nothing about it.
            Transform left = s.Joint(body, -1.35f, 3.6f, -.4f, "Arm"), right = s.Joint(body, 1.35f, 3.6f, -.4f, "Arm");
            foreach (Transform arm in new[] { left, right }) { s.Ball(arm, 0, -.5f, -.3f, V(.6f, 1.5f, .7f), skin, V(30, 0, 0)); s.Ball(arm, 0, -1.05f, -.65f, .6f, skin); }
            s.Box(right, 0, -.85f, -.85f, .64f, .2f, .5f, Palette.Shadow, V(30, 0, 0), 1);
            s.Box(left, 0, -1.15f, -1.05f, .62f, .9f, .06f, Palette.Paper, V(-10, 0, 0));
            s.Text(left, "A 4711", 0, -1.15f, -1.1f, .5f, .4f, Palette.SodaRed, V(-10, 0, 0));
            s.Act(right).Wait(2).To(.8f, turn: V(-62, 26, 0)).Wait(2).To(.8f, turn: V(0)).Until(loop);
            s.Act(head).Wait(2.3f).To(.7f, turn: V(18, 22, 0)).Wait(1.7f).To(.7f, turn: V(0)).Until(8).To(.6f, turn: V(0, -34, 0)).Wait(1).To(.6f, turn: V(0)).Until(loop);
            s.Act(body).Until(10.4f).To(.9f, turn: V(-24, 0, 0)).Wait(.8f).To(.9f, turn: V(0)).Until(loop).Swing(turn: V(0, 0, .8f), rate: .22f);

            Transform barrier = s.At(.52f, z - 6, name: "Barrier");
            foreach (int i in new[] { -2, -1, 0, 1, 2 }) { s.Rod(barrier, i * 1.4f, .45f, 0, .1f, .9f, Palette.Steel, shine: .8f); if (i < 2) s.Box(barrier, i * 1.4f + .7f, .78f, 0, 1.4f, .1f, .03f, Palette.SodaRed); }
            s.Sign(barrier, "Queue here. Thank you.", 0, 1.5f, 0, 2.9f, .8f, Palette.Paper, Palette.Shadow, .6f);
            for (int i = 0; i < 4; i++)
            {
                Doll next = s.Person(s.At(.8f + i * .08f, z - 5 + i * .3f), Palette.Clothes[i * 2 + 1], 1.7f, hair: Palette.Shadow, skin: 1);
                next.Root.localRotation = Quaternion.Euler(0, 60, 0);
                s.Act(next.Head, i).To(3, turn: V(0, 0, 0)).To(.4f, turn: V(0, 40, 0)).Wait(.7f).To(.4f, turn: V(0)).Wait(2);
            }
            s.Tree(.06f, 25, 4.6f, Palette.Sakura);
        }, s => Lanterns(s, Palette.SodaRed, 11.8f, 13.6f));

        // Nobody has ever asked why the coffee tastes of cable car.
        public static GameObject Rio(AirportDefinition a) => Make("Rio", a, new Look
        {
            Place = Place.Panorama, Pane = Pane.Cushion, Wall = Wall.Waves, Board = Board.Letters, Walls = Palette.Banana, Second = Palette.Jade, Floor = Palette.Cream, Tiles = Palette.Shadow, Frame = Palette.Paper,
            Sky = Palette.OutbackSky, Ground = Palette.Leaves, Name = Palette.Jade, Ink = Palette.Paper, Way = "Gates, maybe »", Notice = "Dancing\nin lane 2\nonly", NoticeBoard = Palette.NeonPink, NoticeInk = Palette.Paper
        }, s =>
        {
            s.Strip(28, 94, Palette.Sea, shine: .7f);
            s.Dome(s.At(.14f, 52), 0, 0, 0, V(9, 6, 8), Palette.Tundra);
            s.Dome(s.At(.87f, 52), 0, 0, 0, V(10, 8.6f, 8), Palette.Mud);
            s.Dome(s.At(.97f, 50), 0, 0, 0, V(11, 3.4f, 8), Palette.Leaves);
            s.Hill(.45f, 88, 60, 7, Palette.Tundra);
            s.Hill(.1f, 84, 40, 10, Palette.Jade);
            Transform statue = s.At(.3f, 82, 8, "Somebody with open arms");
            s.Rod(statue, 0, 1.6f, 0, .8f, 3.4f, Palette.Paper);
            s.Box(statue, 0, 2.5f, 0, 4, .6f, .5f, Palette.Paper, round: 1);
            s.Ball(statue, 0, 3.6f, 0, .8f, Palette.Paper);
            for (int i = 0; i < 9; i++) s.Box(s.At(.2f + i * .06f, 80), 0, .7f, 0, 1.6f, 1.2f + i * 5 % 3, 1, i % 3 == 0 ? Palette.Sakura : Palette.Paper);

            const float z = 46, loop = 16;
            float from = s.X(.15f, z), to = s.X(.86f, z), middle = (from + to) / 2;
            Transform cup = s.B.Pivot("Cup", V(middle, Ground, z));
            s.Cone(cup, 0, .1f, 0, 3.6f, 3.1f, Palette.Paper, top: 1.5f, shine: .7f);
            s.Rod(cup, 0, 3.16f, 0, 5, .08f, Palette.Coffee, shine: .9f);
            s.Rod(cup, 0, .1f, 0, 7.4f, .3f, Palette.Paper, shine: .7f);
            s.Hoop(cup, 3.1f, 1.8f, 0, 2, .14f, Palette.Paper);
            s.Text(cup, "40 000 litres,\nsmall", 0, 1.6f, -2.5f, 3, 1.1f, Palette.Wood, V(-12, 0, 0));
            for (int i = 0; i < 3; i++) s.Act(s.Ball(cup, i - 1, 3.4f, .5f, .9f, Palette.Cloud, 0, .2f).transform, i * 1.3f).To(4, move: V(.5f, 3.4f, 0), size: V(.01f), ease: Ease.Steady);
            // The cable follows the car down. Nobody had budgeted for a shorter one.
            float high = 6.1f, higher = 8.7f;
            Transform car = s.B.Pivot("Cable car", V(from, Ground + high, z));
            s.Box(car, 0, -1.25f, 0, 2.3f, 1.3f, 1.3f, Palette.ConsoleYellow, round: 1, shine: .5f);
            s.Box(car, 0, -1.1f, 0, 2.34f, .55f, 1.34f, Palette.TvPicture, round: 0, shine: .8f);
            s.Rod(car, 0, -.35f, 0, .12f, .7f, Palette.Gunmetal);
            float half = middle - from;
            Cue ride = s.Act(car).Wait(1).To(3, move: V(half, 3.2f - high + .9f, 0)).To(.7f, move: V(half, 3.2f - high + .15f, 0)).To(.7f, move: V(half, 3.2f - high + .9f, 0)).To(3, move: V(half * 2, higher - high, 0)).Wait(1.2f)
                .To(5, move: V(0), ease: Ease.Smooth).Until(loop).Swing(turn: V(0, 0, 3), rate: .5f);
            for (int i = 0; i < 4; i++) s.Act(s.Ball(car, -.7f + i * .45f, -2, 0, .24f, Palette.Coffee, .7f).transform).From(size: V(.001f)).Until(5.4f + i * .3f).To(0, size: V(1)).To(.9f, move: V(0, -4, 0), ease: Ease.Falling).To(0, size: V(.001f), move: V(0)).Until(loop);
            s.Pole(null, V(from - 2, Ground + high, z), V(middle, Ground + high - .6f, z + .1f), .07f, Palette.Gunmetal);
            s.Pole(null, V(middle, Ground + high - .6f, z + .1f), V(to, Ground + higher, z), .07f, Palette.Gunmetal);
            s.Act(s.Rod(cup, 0, 3.2f, 0, .6f, .05f, Palette.TeddyLight).transform).From(size: V(.001f, 1, .001f)).Until(4.6f).To(1.2f, size: V(7, 1, 7), ease: Ease.Landing).To(.3f, size: V(.001f, 1, .001f)).Until(loop);
            s.Palm(.02f, 24, 6);
            s.Palm(.09f, 27, 4.6f, -.1f);
            s.Palm(.99f, 22, 5.4f, -.16f);
        }, s => Bunting(s, Palette.Jade, Palette.Banana, Palette.RoyalBlue));

        // There is a concert tonight. It has not been decided where.
        public static GameObject Stockholm(AirportDefinition a) => Make("Stockholm", a, new Look
        {
            Place = Place.LeftOfMachine, Pane = Pane.Window, Wall = Wall.Dado, Board = Board.Hanging, Walls = Palette.Cream, Second = Palette.Aqua, Floor = Palette.TeddyLight, Frame = Palette.Cardboard,
            Sky = Palette.Sky, Ground = Palette.Grass, Name = Palette.RoyalBlue, Ink = Palette.ConsoleYellow, Way = "« Lagom", Notice = "Keep 2 metres apart, as always", NoticeBoard = Palette.ConsoleYellow, NoticeInk = Palette.RoyalBlue, Mullions = 2
        }, s =>
        {
            s.Strip(56, 78, Palette.Sea, shine: .6f);
            Color[] walls = { Palette.Ochre, Palette.Terracotta, Palette.Cream, Palette.Mustard, Palette.Brick, Palette.Sandstone };
            const float z = 44, loop = 18;
            float from = s.X(-.3f, z), to = s.X(1.3f, z), way = to - from;
            for (int i = 0; i < 9; i++)
            {
                float part = -.06f + i * .14f, w = 2.7f, h = 2.6f + i * 7 % 4 * .5f;
                Transform house = s.At(part, z + 3.4f, name: "House");
                s.Box(house, 0, h / 2, 0, w, h, 2, walls[i % walls.Length]);
                s.Box(house, 0, h, 0, w * .72f, w * .72f, 2.1f, Palette.Gunmetal, V(0, 0, 45));
                for (int k = 0; k < 4; k++) s.Box(house, (k % 2 - .5f) * 1.3f, .9f + k / 2 * 1.1f, -1.02f, .5f, .62f, .08f, Palette.TvPicture, shine: .7f);
                // Jumps when it rolls by, and comes down again a little embarrassed.
                float when = 1 + (s.X(part, z + 3.4f) - from) / way * 6.4f, again = 10 + (to - s.X(part, z + 3.4f)) / way * 6.4f;
                s.Act(house).Until(when).To(.18f, size: V(1.1f, .55f, 1)).To(.7f, size: V(1), ease: Ease.Bouncy).Until(again).To(.18f, size: V(1.1f, .55f, 1)).To(.7f, size: V(1), ease: Ease.Bouncy).Until(loop);
            }
            foreach ((float part, float h) in new[] { (.3f, 10f), (.78f, 8.5f) })
            {
                Transform spire = s.At(part, 54, name: "Church");
                s.Box(spire, 0, h * .3f, 0, 2, h * .6f, 2, Palette.Brick);
                s.Cone(spire, 0, h * .6f, 0, 2.2f, h * .4f, Palette.Copper);
            }
            Transform globe = s.B.Pivot("Globe", V(from, Ground + 3.4f, z)), ball = s.Joint(globe, 0, 0, 0, "Ball");
            s.Ball(ball, 0, 0, 0, 6.8f, Palette.Paper, .3f);
            for (int i = 0; i < 6; i++) s.Hoop(ball, 0, 0, 0, 6.9f, .012f, Palette.MachineTrim, V(0, i * 30, 0));
            s.Hoop(ball, 0, 0, 0, 6.9f, .02f, Palette.RoyalBlue, V(90, 0, 0));
            s.Text(ball, "TONIGHT:\nKENT EVEN", 0, 0, -3.5f, 3.4f, 1.8f, Palette.RoyalBlue);
            s.Box(ball, 0, 0, -3.3f, 3.8f, 2.1f, .3f, Palette.Paper, round: 1);
            float turns = way / (6.8f * Mathf.PI) * 360;
            s.Act(globe).Wait(1).To(6.4f, move: V(way, 0, 0), ease: Ease.Steady).Until(10).To(6.4f, move: V(0), ease: Ease.Steady).Until(loop);
            s.Act(ball).Wait(1).To(6.4f, turn: V(0, 0, -turns), ease: Ease.Steady).Until(10).To(6.4f, turn: V(0), ease: Ease.Steady).Until(loop);
            // Running ahead of it, in an orderly line.
            for (int i = 0; i < 4; i++)
            {
                Doll runner = s.Person(s.B.Pivot("Runner", V(from + 5 + i * 1.5f, Ground, z - 2)), Palette.Clothes[i * 2], 1.8f, hair: Palette.HairColours[4]);
                runner.Root.localRotation = Quaternion.Euler(0, -90, 0);
                Cue run = s.Act(runner.Root).Wait(1).To(6.4f, move: V(way, 0, 0), ease: Ease.Steady).Until(10).To(0, turn: V(0, 180, 0), move: V(way - 10 - i * 3, 0, 0)).To(6.4f, move: V(-10 - i * 3, 0, 0), ease: Ease.Steady).Until(loop);
                s.Walk(runner, 2.6f, run);
            }
            s.Fir(.03f, 27, 4.6f);
            s.Fir(.97f, 25, 4);
            s.Clouds(Palette.Cloud, 80, (.1f, 15, 1.2f), (.6f, 17, 1.4f));
        });
    }
}
