using System.Linq;
using UnityEngine;
using Wayc.Game;
using static Wayc.EditorTools.Scenery;

namespace Wayc.EditorTools
{
    /// <summary>Airports 10 to 19.</summary>
    internal static partial class Halls
    {
        // The gardener has been promised a colleague.
        public static GameObject Singapore(AirportDefinition a) => Make("Singapore", a, new Look
        {
            Place = Place.RightOfMachine, Pane = Pane.Cushion, Wall = Wall.Waves, Board = Board.Letters, Walls = Palette.PaleMint, Second = Palette.Leaves, Floor = Palette.Smog, Tiles = Palette.Paper, Frame = Palette.Paper,
            Sky = Palette.Aqua, Ground = Palette.Lettuce, Name = Palette.Jade, Way = "« Indoor jungle", Notice = "No chewing anything", NoticeBoard = Palette.SodaRed, NoticeInk = Palette.Paper
        }, s =>
        {
            for (int i = 0; i < 6; i++) s.Block(.02f + i * .2f, 76, 4, 5 + i * 5 % 4 * 1.2f, i % 2 == 0 ? Palette.Ice : Palette.Smog);
            // Three towers with a ship on top, because there was no room left for it in the harbour.
            for (int i = 0; i < 3; i++) s.Block(.12f + i * .12f, 66, 2.6f, 7.4f, Palette.Cream);
            Transform ship = s.At(.24f, 66, 7.8f);
            s.Ball(ship, 0, 0, 0, V(15, 1.3f, 3), Palette.Paper);
            foreach ((float part, float h) in new[] { (.86f, 7f), (1f, 5.6f), (.72f, 5f) })
            {
                Transform tree = s.At(part, 50, name: "Supertree");
                s.Cone(tree, 0, 0, 0, 1.3f, h * .8f, Palette.Plum, top: .5f);
                s.Cone(tree, 0, h * .72f, 0, 1, h * .3f, Palette.BrickButton, top: 1.5f).transform.localScale = V(3, h * .28f, 3);
                for (int i = 0; i < 8; i++) s.Pole(tree, V(0, h * .7f, 0), V(Mathf.Cos(i * .785f) * 2.6f, h * 1.02f, Mathf.Sin(i * .785f) * 2.6f), .12f, Palette.NeonPink);
            }
            const float z = 30, loop = 15;
            Transform hall = s.At(.45f, z, name: "Terminal");
            s.Box(hall, 0, 1.7f, 0, 9, 3.4f, 3, Palette.Paper);
            s.Box(hall, 0, 1.9f, -1.5f, 8.2f, 1.6f, .1f, Palette.TvPicture, shine: .8f);
            s.Box(hall, 0, 3.5f, 0, 9.8f, .3f, 3.8f, Palette.Steel, round: 1);
            s.Sign(hall, "TERMINAL 5", 0, 4.3f, -1.2f, 4, 1, Palette.Jade, Palette.Paper);
            for (int i = 0; i < 9; i++)
            {
                Transform vine = s.Joint(hall, -4.1f + i * 1.03f, 0, -1.75f, "Vine");
                float tall = 3.6f + i * 7 % 5 * .5f;
                for (int k = 0; k < 7; k++) s.Ball(vine, Mathf.Sin(k * 1.9f + i) * .3f, k / 6f * tall, 0, V(.95f, .8f, .6f), (k + i) % 3 == 0 ? Palette.Bamboo : Palette.Leaves);
                if (i % 2 == 0) s.Ball(vine, .2f, tall * .8f, -.35f, .42f, i % 4 == 0 ? Palette.NeonPink : Palette.Banana);
                // Cut from the left, and growing again before the right end is reached.
                float cut = 7.4f + i * .62f;
                s.Act(vine).From(size: V(1, .06f, 1)).To(cut - .2f, size: V(1), ease: Ease.Steady).To(.16f, size: V(1.1f, .06f, 1), ease: Ease.Falling).To(loop - cut + .04f, size: V(1, .06f, 1)).Swing(turn: V(0, 0, 2.5f), rate: .4f, phase: i * .2f);
            }
            Doll gardener = s.Person(s.B.Pivot("Gardener", V(s.X(.45f, z) - 6.6f, Ground, z - 3.2f)), Palette.Leaves, 2.5f, true, Palette.Banana, 3);
            Transform shears = s.Hand(gardener, 1);
            foreach (int side in new[] { -1, 1 }) s.Act(s.Box(shears, 0, -.45f, 0, .08f, 1.1f, .05f, Palette.Steel, V(0, 0, side * 14), 1, .8f).transform).Swing(turn: V(0, 0, side * 14), rate: 3);
            s.Act(gardener.Arms[1]).Swing(turn: V(8, 0, 0), rate: 3);
            gardener.Arms[1].localRotation = Quaternion.Euler(95, -20, 0);
            Cue round = s.Act(gardener.Root).From(swing: 1).Until(7.1f).To(5.7f, move: V(9.6f, 0, 0), ease: Ease.Steady).To(.1f, swing: 0).Wait(.8f).To(.2f, swing: 1).To(1.1f, move: V(0), ease: Ease.Steady).Until(loop);
            foreach (int i in new[] { 0, 1 }) s.Act(gardener.Legs[i], round).Swing(turn: V(i == 0 ? 25 : -25, 0, 0), rate: 2);
            s.Palm(.96f, 24, 5.6f, -.12f);
            s.Clouds(Palette.Cloud, 80, (.1f, 19, 1.4f), (.6f, 17, 1.2f));
        }, s => Flowerpot(s, 18.6f, Palette.Paper, Palette.Leaves));

        // The torch weighs more than it did in 1886.
        public static GameObject NewYolk(AirportDefinition a) => Make("New Yolk", a, new Look
        {
            Place = Place.TvOnWall, Wall = Wall.Bricks, Board = Board.Lit, Walls = Palette.Concrete, Second = Palette.Brick, Floor = Palette.Gunmetal, Frame = Palette.Shadow,
            Sky = Palette.Dawn, Ground = Palette.Sea, Name = Palette.ConsoleYellow, Ink = Palette.ConsoleYellow, Way = "Gates, move »", Notice = "Keep walking and talking", NoticeBoard = Palette.ConsoleYellow, NoticeInk = Palette.Shadow, Mullions = 0
        }, s =>
        {
            float[] heights = { 4, 7.4f, 5.4f, 9.2f, 6, 8, 4.8f, 7, 5 };
            for (int i = 0; i < heights.Length; i++)
            {
                Transform block = s.Block(-.02f + i * .13f, 66 + i % 2 * 5, 4, heights[i], new[] { Palette.WallStripe, Palette.Lavender, Palette.Koala }[i % 3], Palette.BananaFlesh);
                if (i == 3) { s.Box(block, 0, 9.8f, 0, 2.2f, 1.6f, 2, Palette.WallStripe); s.Cone(block, 0, 10.5f, 0, .7f, 2.4f, Palette.Steel); }
            }
            const float loop = 14;
            Transform island = s.At(.5f, 33, name: "Liberty");
            Color copper = Palette.Copper;
            s.Dome(island, 0, 0, 0, V(10, .8f, 7), Palette.Grass);
            s.Box(island, 0, 1, 0, 2.9f, 1.3f, 2.4f, Palette.Sandstone);
            s.Box(island, 0, 1.7f, 0, 3.2f, .25f, 2.7f, Palette.Sandstone);
            Transform lady = s.Joint(island, 0, 1.8f, 0, "Lady");
            s.Cone(lady, 0, 0, 0, 2, 2.9f, copper, top: .5f);
            for (int i = 0; i < 5; i++) s.Pole(lady, V(-.7f + i * .35f, 0, -.8f), V(-.3f + i * .15f, 2.5f, -.45f), .16f, Palette.Jade);
            s.Ball(lady, 0, 2.7f, 0, V(1.3f, 1.1f, .9f), copper);
            Transform head = s.Joint(lady, 0, 3.2f, 0, "Head");
            s.Ball(head, 0, .4f, 0, V(.82f, .95f, .82f), copper);
            foreach (int side in new[] { -1, 1 }) s.Ball(head, side * .17f, .45f, -.38f, .1f, Palette.Shadow);
            s.Rod(head, 0, .72f, 0, .95f, .16f, copper);
            for (int i = 0; i < 7; i++) s.Cone(head, Mathf.Cos(i * Mathf.PI / 6) * .42f, .76f + Mathf.Sin(i * Mathf.PI / 6) * .1f, 0, .14f, .55f, copper, V(0, 0, i * 30 - 90));
            s.Box(head, 0, .18f, -.4f, .22f, .04f, .05f, Palette.Shadow);
            s.Act(head).Until(3).To(.8f, turn: V(0, 0, 12)).Until(5.6f).To(.5f, turn: V(0)).Until(10).To(.8f, turn: V(0, 0, -12)).Until(12.6f).To(.5f, turn: V(0)).Until(loop);
            Transform[] arms = new[] { -1, 1 }.Select(side =>
            {
                Transform arm = s.Joint(lady, side * .62f, 2.95f, -.1f, "Arm");
                s.Ball(arm, 0, .75f, 0, V(.42f, 1.7f, .42f), copper);
                s.Ball(arm, 0, .2f, 0, V(.75f, .8f, .7f), copper);
                Transform torch = s.Joint(arm, 0, 1.5f, -.05f, "Torch");
                s.Cone(torch, 0, 0, 0, .3f, .55f, copper, top: 1.8f);
                s.Ball(torch, 0, .85f, 0, V(.45f, .85f, .45f), Palette.Banana, glow: 1.8f);
                // Passed over in front of the chest, where the arms meet.
                Cue hold = s.Act(torch);
                if (side < 0) hold.Until(6.6f).To(0, size: V(.001f)).Until(13.6f).To(0, size: V(1)).Until(loop);
                else hold.From(size: V(.001f)).Until(6.6f).To(0, size: V(1)).Until(13.6f).To(0, size: V(.001f)).Until(loop);
                return arm;
            }).ToArray();
            Vector3 up = V(0), tired = V(0, 0, 14), front = V(-38, 0, 0), down = V(0, 0, 168);
            s.Act(arms[0]).From(turn: up).Until(3).To(2, turn: tired).To(.9f, turn: V(-60, 0, -42)).Until(6.8f).To(.8f, turn: down).Until(12.8f).To(.8f, turn: V(-60, 0, -42)).To(.4f, turn: up).Until(loop).Swing(turn: V(0, 0, 1.5f), rate: 1.6f);
            s.Act(arms[1]).From(turn: V(0, 0, -168)).Until(5.1f).To(.8f, turn: V(-60, 0, 42)).Until(6.8f).To(.7f, turn: up).Until(10.3f).To(2, turn: V(0, 0, -14)).To(.9f, turn: V(-60, 0, 42)).Until(13.7f).To(.3f, turn: V(0, 0, -168)).Until(loop);
            Transform ferry = s.At(-.2f, 27, name: "Ferry");
            s.Box(ferry, 0, .4f, 0, 5, .9f, 1.8f, Palette.ToyOrange, round: 1);
            s.Box(ferry, 0, 1.2f, 0, 3.6f, .9f, 1.4f, Palette.Paper, round: 1);
            s.Box(ferry, 0, 1.25f, 0, 3.2f, .35f, 1.5f, Palette.TvPicture);
            s.Act(ferry).To(38, move: V(s.X(1.25f, 27) - s.X(-.2f, 27), 0, 0), ease: Ease.Steady).Swing(move: V(0, .06f, 0), turn: V(0, 0, 1), rate: .4f);
        });

        // Ground control to anybody: it has started on the radar.
        public static GameObject Nairobee(AirportDefinition a) => Make("Nairobee", a, new Look
        {
            Place = Place.UnderName, Pane = Pane.Arch, Wall = Wall.Checks, Board = Board.Hanging, Walls = Palette.Sandstone, Second = Palette.CarpetRed, Floor = Palette.Mud, Frame = Palette.Wood,
            Sky = Palette.Sunset, Ground = Palette.Savanna, Name = Palette.Shadow, Ink = Palette.ToyOrange, Way = "Gates »", Notice = "Do not feed the antenna", NoticeBoard = Palette.ToyOrange
        }, s =>
        {
            s.Mountain(.35f, 88, 60, 13, Palette.Dusk, Palette.Cloud);
            const float z = 31, loop = 15;
            Transform tower = s.At(.7f, z, name: "Control tower");
            s.ControlTower(tower, 6.6f, Palette.Cream);
            Transform antenna = s.Joint(tower, 0, 6.2f, 0, "Antenna");
            for (int i = 0; i < 4; i++)
            {
                Transform piece = s.Joint(antenna, 0, i * .5f, 0, "Piece");
                s.Rod(piece, 0, .25f, 0, .12f, .5f, Palette.SodaRed);
                s.Rod(piece, 0, .42f, 0, 1.1f - i * .22f, .08f, Palette.Steel, V(0, 0, 90));
                float bite = 3.1f + (3 - i) * 1.9f;
                s.Act(piece).Until(bite).To(.08f, size: V(.001f)).Until(12.6f + i * .35f).To(.3f, size: V(1), ease: Ease.Bouncy).Until(loop);
            }
            Creature g = s.Animal(s.B.Pivot("Giraffe", V(s.X(.7f, z) - 5.4f, Ground, z + .4f)), new Shape
            {
                Long = 2.3f, Round = 1.35f, Legs = 2.5f, Thick = .32f, Neck = 3.6f, NeckAngle = 62, Skull = .62f, Snout = .6f, Ears = .42f, EarAngle = 60, Tail = 1.2f, TailAngle = -72, Fur = Palette.Giraffe, Belly = Palette.Giraffe, Face = Palette.Giraffe
            });
            for (int i = 0; i < 13; i++) s.Ball(g.Body, Mathf.Sin(i * 2.1f) * .85f, Mathf.Cos(i * 3.7f) * .4f, -.5f - Mathf.Cos(i * 2.1f) * .06f, V(.42f, .36f, .14f), Palette.BananaBruise);
            Transform neck = g.Head.parent;
            for (int i = 0; i < 9; i++) s.Ball(neck, .1f + i * .17f + i % 2 * .1f, .15f + i * .33f, -.2f, V(.24f, .3f, .1f), Palette.BananaBruise);
            foreach (int side in new[] { -1, 1 }) s.Rod(g.Head, -.05f, .55f, side * .13f, .09f, .4f, Palette.BananaBruise);
            Cue bites = s.Act(neck).From(turn: V(0, 0, -6));
            Cue chew = s.Act(g.Head);
            for (int i = 0; i < 4; i++) { bites.Until(2.4f + i * 1.9f).To(.6f, turn: V(0, 0, -14 - i * 5)).Wait(.2f).To(.6f, turn: V(0, 0, 2)); }
            bites.Until(12).To(1, turn: V(0, 0, -6)).Until(loop).Swing(turn: V(0, 0, 1.2f), rate: .35f);
            chew.Wait(3).To(.1f, swing: 1).Until(loop).Swing(turn: V(0, 0, 9), rate: 2);
            s.Act(g.Tail).Swing(turn: V(0, 0, 18), rate: .7f);
            // Every time, somebody has to go up with a new one.
            Doll controller = s.Person(s.Joint(tower, .5f, 6.1f, -.5f, "Controller"), Palette.Paper, 1.5f, true, skin: 6);
            s.Act(controller.Root).From(move: V(0, -1.6f, 0)).Until(10.6f).To(.7f, move: V(0), ease: Ease.Landing).Wait(2.6f).To(.5f, move: V(0, -1.6f, 0)).Until(loop);
            foreach (int i in new[] { 0, 1 }) s.Act(controller.Arms[i]).From(turn: V(0, 0, i == 0 ? -140 : 140)).Wait(loop).Swing(turn: V(0, 0, 25), rate: 2.2f);
            foreach ((float part, float depth, float h) in new[] { (.06f, 42f, 4f), (.95f, 46f, 4.6f), (.28f, 58f, 3.6f) })
            {
                Transform tree = s.At(part, depth, name: "Acacia");
                s.Pole(tree, V(0, 0, 0), V(.3f, h * .8f, 0), .3f, Palette.Wood);
                s.Dome(tree, .3f, h * .8f, 0, V(h * 1.3f, h * .26f, h), Palette.Tundra);
            }
            Vehicle plane = s.Plane(s.At(.1f, 40), 6, Palette.CarpetRed, "STILL WAITING");
            s.Act(plane.Body).Swing(turn: V(0, 0, .4f), rate: .3f);
        });

        // He has the certificate. It is a little chewed.
        public static GameObject Anchorrage(AirportDefinition a) => Make("Anchorrage", a, new Look
        {
            Place = Place.TvOverMachine, Wall = Wall.Planks, Board = Board.Framed, Walls = Palette.Timber, Second = Palette.Wood, Floor = Palette.Mud, Frame = Palette.Wood,
            Sky = Palette.Lavender, Ground = Palette.Concrete, Name = Palette.Leaves, Ink = Palette.Paper, Way = "Gates »", Notice = "Hang bears here", NoticeBoard = Palette.Leaves, NoticeInk = Palette.Paper
        }, s =>
        {
            s.Mountain(.1f, 80, 40, 14, Palette.Indigo, Palette.Cloud);
            s.Mountain(.55f, 86, 50, 17, Palette.Dusk, Palette.Cloud);
            s.Mountain(.98f, 78, 36, 12, Palette.Indigo, Palette.Cloud);
            s.Strip(52, 76, Palette.Cloud, .12f);
            for (int i = 0; i < 9; i++) s.Fir(-.02f + i * .13f, 54 + i % 3 * 4, 4.4f + i * 5 % 3, true);
            for (int i = 0; i < 9; i++) s.Box(s.At(-.05f + i * .14f, 38), 0, .03f, 0, 2, .05f, .3f, Palette.ConsoleYellow);
            const float loop = 16;
            Transform at = s.At(.63f, 25, name: "Moose");
            s.Cone(at, 0, 0, 0, 2.3f, .6f, Palette.Paper, top: .74f);
            s.Text(at, "HEAD OF TRAFFIC", 0, .3f, -1.08f, 1.7f, .32f, Palette.Shadow, V(-20, 0, 0));
            Transform body = s.Joint(at, 0, .6f, 0, "Body");
            Color fur = Palette.Wood, dark = Palette.BananaBruise;
            foreach (int side in new[] { -1, 1 }) { s.Rod(body, side * .36f, .7f, 0, .32f, 1.4f, dark); s.Box(body, side * .36f, .08f, -.08f, .4f, .2f, .5f, Palette.Shadow, round: 2); }
            s.Ball(body, 0, 2, 0, V(1.5f, 2, 1.25f), fur);
            s.Box(body, 0, 2.1f, 0, 1.46f, 1.05f, 1.28f, Palette.SafetyYellow, round: 2);
            foreach (float y in new[] { 1.8f, 2.35f }) s.Box(body, 0, y, 0, 1.49f, .12f, 1.31f, Palette.Paper, round: 2, glow: .3f);
            Transform head = s.Joint(body, 0, 2.95f, -.1f, "Head");
            s.Ball(head, 0, .4f, 0, V(.8f, .9f, .9f), fur);
            s.Ball(head, 0, .08f, -.5f, V(.62f, .66f, .9f), fur);
            s.Ball(head, 0, -.02f, -.8f, V(.66f, .56f, .5f), Palette.Teddy);
            s.Ball(head, 0, -.5f, -.35f, V(.22f, .5f, .2f), dark);
            foreach (int side in new[] { -1, 1 })
            {
                s.Ball(head, side * .15f, .02f, -1.02f, .11f, Palette.Shadow);
                s.Ball(head, side * .28f, .5f, -.38f, .12f, Palette.Shadow, .7f);
                s.Ball(head, side * .5f, .62f, .05f, V(.5f, .2f, .16f), fur, V(0, 0, side * 20));
                s.Pole(head, V(side * .2f, .75f, 0), V(side * .9f, 1.15f, 0), .14f, Palette.Cream);
                s.Ball(head, side * 1.3f, 1.35f, 0, V(1.1f, .62f, .16f), Palette.Cream, V(0, 0, side * 28));
                for (int k = 0; k < 4; k++) s.Cone(head, side * (.95f + k * .25f), 1.45f + k * .12f, 0, .16f, .45f, Palette.Cream, V(0, 0, side * (6 - k * 10)));
                Transform arm = s.Joint(body, side * .7f, 2.55f, -.1f, "Arm");
                s.Ball(arm, 0, -.45f, 0, V(.36f, 1.1f, .36f), fur);
                s.Ball(arm, 0, -.95f, 0, .36f, Palette.Shadow);
                s.Rod(arm, 0, -1.5f, 0, .2f, 1, Palette.ToyOrange, glow: 1.6f);
                // Come on. Come on. Stop. That was my sandwich.
                s.Act(arm).From(turn: V(0, 0, side * 95), swing: 1).Until(5).To(.4f, turn: V(0, 0, side * 205), swing: 0).Until(8).To(.5f, turn: V(0, 0, side > 0 ? 95 : -20), swing: 1).Until(12).To(.5f, turn: V(0, 0, side * 95)).Until(loop).Swing(turn: V(0, 0, side * 38), rate: 1.1f);
            }
            s.Act(head).Until(5).To(.4f, turn: V(-8, 0, 0)).Until(8).To(.5f, turn: V(0, -35, 0)).Until(12).To(.5f, turn: V(0)).Until(loop).Swing(turn: V(0, 0, 3), rate: .55f);
            Vehicle plane = s.Plane(s.At(-.3f, 38), 9, Palette.Leaves, "ALASKAPE");
            float way = s.X(1.35f, 38) - s.X(-.3f, 38);
            s.Act(plane.Root).To(5, move: V(way * .46f, 0, 0), ease: Ease.Landing).To(.5f, move: V(way * .47f, 0, 0)).Until(8.3f).To(4.4f, move: V(way, 0, 0), ease: Ease.Falling).Until(loop);
        });

        // The architect was told to stop when it reached the sky.
        public static GameObject DoBuy(AirportDefinition a) => Make("Do Buy", a, new Look
        {
            Place = Place.NextToTv, Pane = Pane.Arch, Wall = Wall.Arches, Board = Board.Letters, Walls = Palette.Cream, Second = Palette.Mustard, Floor = Palette.Paper, Tiles = Palette.Mustard, Frame = Palette.Mustard,
            Sky = Palette.NightSky, Ground = Palette.Sand, Name = Palette.Mustard, Ink = Palette.Paper, Way = "Gold gates »", Notice = "Duty free, sense free", NoticeBoard = Palette.Shadow, NoticeInk = Palette.Mustard
        }, s =>
        {
            for (int i = 0; i < 40; i++) s.Ball(s.Sky(Mathf.Repeat(i * .618f, 1), .45f + Mathf.Repeat(i * .379f, .58f), 88), 0, 0, 0, .16f + i % 3 * .08f, Palette.Paper, glow: 1.5f);
            for (int i = 0; i < 8; i++) s.Block(-.04f + i * .15f, 62, 3, 3 + i * 7 % 5 * 1.1f, Palette.Indigo, Palette.Banana);
            const float z = 46, loop = 16;
            Transform tower = s.At(.45f, z, name: "Tower");
            float moonAt = s.Y(.83f, z) - Ground;
            s.Cone(tower, 0, 0, 0, 4, 1.6f, Palette.Steel, top: .7f);
            var floors = Enumerable.Range(0, 8).Select(i =>
            {
                Transform floor = s.Joint(tower, 0, 1.5f, 0, "Floors");
                float w = 2.5f - i * .24f;
                s.Box(floor, 0, 0, 0, w, 1.5f, w, Palette.Ice, V(0, i * 9, 0), shine: .7f);
                for (int k = 0; k < 3; k++) s.Box(floor, 0, -.5f + k * .48f, 0, w + .05f, .2f, w + .05f, Palette.ConsoleYellow, V(0, i * 9, 0), glow: .5f);
                return floor;
            }).ToArray();
            float step = (moonAt - 1.5f) / 7;
            for (int i = 0; i < 8; i++)
            {
                // Each pushes up the ones above it. The last one is the one that goes too far.
                Cue rise = s.Act(floors[i]).From(move: V(0, -1 + .1f * i, 0)).Wait(.5f);
                for (int k = 0; k < 7; k++) rise.To(.3f, move: V(0, Mathf.Max(0, i - (6 - k)) * step + (i - 7) * .02f, 0), ease: Ease.Bouncy).Wait(.55f);
                rise.To(.5f, move: V(0, i * step + .8f * i / 7, 0), ease: Ease.Landing).Until(12.6f).To(1.9f, move: V(0, -1 + .1f * i, 0), ease: Ease.Falling).Until(loop);
            }
            s.Cone(floors[7], 0, .7f, 0, .45f, 2, Palette.Steel, shine: .7f);
            Transform moon = s.B.Pivot("Moon", V(s.X(.45f, z), Ground + moonAt + 1.1f, z + 1.4f));
            s.Ball(moon, 0, 0, 0, 3.4f, Palette.Moon, glow: .8f);
            foreach ((float x, float y, float r) in new[] { (-.8f, .5f, .7f), (.6f, .8f, .5f), (.9f, -.3f, .6f), (-.4f, -.8f, .8f) }) s.Ball(moon, x, y, -1.35f + (x * x + y * y) * .3f, V(r, r, .2f), Palette.Smog, glow: .5f);
            Transform crack = s.Joint(moon, 0, -1.1f, -1.3f, "Crack");
            for (int i = 0; i < 5; i++) s.Box(crack, -.5f + i * .26f, i % 2 * .2f, 0, .36f, .09f, .1f, Palette.Gunmetal, V(0, 0, i % 2 == 0 ? 40 : -40));
            s.Act(crack).From(size: V(.001f)).Until(6.7f).To(.1f, size: V(1.2f)).Until(14.5f).To(.5f, size: V(.001f)).Until(loop);
            s.Act(moon).Until(6.6f).To(.25f, move: V(.15f, .7f, 0), turn: V(0, 0, -16), ease: Ease.Landing).To(.8f, move: V(0, .45f, 0), turn: V(0, 0, -11), ease: Ease.Bouncy).Until(13.2f).To(1.2f, move: V(0), turn: V(0)).Until(loop);
            Creature camel = s.Animal(s.At(.9f, 27), new Shape { Long = 1.9f, Round = 1, Legs = 1.2f, Neck = 1, NeckAngle = 55, Skull = .46f, Snout = .45f, Ears = .18f, Tail = .7f, TailAngle = -75, Fur = Palette.Sandstone, Belly = Palette.Sandstone, Face = Palette.Sandstone });
            foreach (int side in new[] { -1, 1 }) s.Ball(camel.Body, side * .4f, .5f, 0, V(.8f, .9f, .6f), Palette.Sandstone);
            camel.Root.localRotation = Quaternion.Euler(0, 180, 0);
            s.Act(camel.Head).Until(6.7f).To(.3f, turn: V(0, 0, 40)).Until(12).To(1, turn: V(0)).Until(loop).Swing(turn: V(0, 0, 5), rate: 1.5f);
            s.Palm(.06f, 26, 5.4f);
        });

        // Going down is allowed. It has just never been done before.
        public static GameObject Cuzco(AirportDefinition a) => Make("Cuzco", a, new Look
        {
            Place = Place.Panorama, Wall = Wall.Diamonds, Board = Board.Hanging, Walls = Palette.Cream, Second = Palette.Tulip, Floor = Palette.Terracotta, Frame = Palette.Lagoon,
            Sky = Palette.OutbackSky, Ground = Palette.Tundra, Name = Palette.Tulip, Ink = Palette.Banana, Way = "Up »", Notice = "Beware of\nthe llama\n(he knows)", NoticeBoard = Palette.Banana
        }, s =>
        {
            s.Mountain(.1f, 84, 50, 14, Palette.Jade, null);
            s.Mountain(.9f, 86, 46, 12, Palette.Tundra, null);
            const float z = 48;
            Transform hill = s.At(.55f, z + 5, name: "Mountain");
            s.Cone(hill, 0, 0, 0, 30, 7, Palette.Leaves, top: .16f).transform.localScale = V(30, 6.6f, 9);
            for (int i = 0; i < 5; i++) s.Box(hill, -2 + i * 1.1f, 6.9f, -1, .9f, .8f + i % 2 * .7f, 1, Palette.Concrete);
            for (int i = 0; i < 4; i++) s.Box(hill, 7.5f - i * 1.5f, 1 + i * 1.3f, -4 + i * .7f, 6 - i * .8f, .25f, 1.6f, Palette.Sandstone);
            Vector3 foot = V(s.X(.06f, z), Ground + .3f, z), top = V(s.X(.56f, z), Ground + 5.3f, z + 2.4f), way = top - foot;
            float angle = Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg;
            s.Pole(null, foot, top, 1.15f, Palette.Gunmetal);
            foreach (float d in new[] { -.75f, .75f }) s.Pole(null, foot + V(-.1f, .95f, d), top + V(-.1f, .95f, d), .22f, Palette.Shadow);
            const int steps = 18;
            for (int i = 0; i < steps; i++) { GameObject step = s.Box(null, foot.x, foot.y + .55f, foot.z, .7f, .28f, 1.2f, Palette.Steel, shine: .5f); s.Act(step.transform, i * 9f / steps).To(9, move: way, ease: Ease.Steady); }
            var llama = new Shape { Long = 1.3f, Round = .85f, Legs = .65f, Thick = .19f, Neck = .95f, NeckAngle = 78, Skull = .4f, Snout = .26f, Ears = .34f, EarAngle = 14, Tail = .3f, TailAngle = 30, TailThick = .2f };
            for (int i = 0; i < 5; i++)
            {
                llama.Fur = llama.Belly = llama.Face = new[] { Palette.Cloud, Palette.Teddy, Palette.Cream, Palette.Coffee, Palette.Cloud }[i];
                Creature l = s.Animal(s.B.Pivot("Llama", foot + V(0, .7f, 0)), llama, 1.05f);
                s.Box(l.Body, 0, .3f, 0, .7f, .4f, .9f, Palette.Clothes[i * 2 + 1], round: 1);
                s.Act(l.Root, i * 1.8f).To(9, move: way, ease: Ease.Steady);
                s.Act(l.Head, i * 2.3f).To(2, turn: V(0, 0, 0)).To(.3f, turn: V(0, 60, 0)).Wait(1).To(.3f, turn: V(0)).Wait(1).Swing(turn: V(0, 0, 4), rate: 2);
            }
            // Walks as fast as it goes up. It has been there since breakfast.
            llama.Fur = llama.Belly = llama.Face = Palette.Shadow;
            Creature rebel = s.Animal(s.B.Pivot("Rebel", foot + way * .62f + V(0, .7f, -.55f)), llama, 1.15f);
            rebel.Root.localRotation = Quaternion.Euler(0, 180, 0);
            s.Box(rebel.Body, 0, .3f, 0, .7f, .4f, .9f, Palette.ConsoleYellow, round: 1);
            s.Trot(rebel, 2.4f, 34);
            s.Act(rebel.Root).To(4, move: way * -.07f).To(4, move: way * .05f).To(4, move: way * -.04f).To(4, move: V(0));
            s.Sign(s.At(.8f, 31), "STAND ON THE RIGHT.\nSPIT ON THE LEFT.", 0, 1.9f, 0, 4, 1.4f, Palette.Banana, Palette.Shadow, 1.2f);
            s.Cactus(.97f, 27, 3);
            s.Clouds(Palette.Cloud, 70, (.2f, 12, 1.1f), (.8f, 15, 1.3f));
        }, s => Bunting(s, Palette.Tulip, Palette.Banana, Palette.Lagoon, Palette.NeonPink));

        // It wants shorter hours and a chair with a back.
        public static GameObject Paris(AirportDefinition a) => Make("Paris", a, new Look
        {
            Place = Place.TvOnWall, Pane = Pane.Arch, Wall = Wall.Dado, Board = Board.Framed, Walls = Palette.Cream, Second = Palette.Lavender, Floor = Palette.TeddyLight, Tiles = Palette.Coffee, Frame = Palette.Mustard,
            Sky = Palette.Sakura, Ground = Palette.Grass, Name = Palette.Indigo, Ink = Palette.Cream, Way = "Non »", Notice = "Open, in principle", NoticeBoard = Palette.Indigo, NoticeInk = Palette.Cream
        }, s =>
        {
            for (int i = 0; i < 8; i++)
            {
                Transform house = s.Block(-.04f + i * .155f, 62, 4.6f, 4 + i % 3 * .4f, i % 2 == 0 ? Palette.Cream : Palette.Sandstone, panes: true, floors: 3);
                s.Cone(house, 0, 4 + i % 3 * .4f, 0, 6, 1.2f, Palette.Koala, V(0, 45, 0), .8f);
            }
            for (int i = 0; i < 6; i++) s.Tree(.02f + i * .19f, 50, 2.8f);
            const float loop = 17;
            Color iron = Palette.Coffee, dark = Palette.Wood;
            Transform tower = s.At(.48f, 36, name: "The tower");
            Transform top = s.Joint(tower, 0, 2.7f, 0, "Upper part");
            s.Box(top, 0, 0, 0, 2.7f, .35f, 2.3f, dark);
            Vector3 C(int i, float w, float y) => V((i % 2 * 2 - 1) * w, y, (i / 2 * 2 - 1) * w);
            (float w, float y)[] rise = { (1.05f, .1f), (.6f, 1.9f), (.34f, 3.4f), (.12f, 5.6f) };
            for (int k = 0; k < 3; k++)
                for (int i = 0; i < 4; i++)
                {
                    s.Pole(top, C(i, rise[k].w, rise[k].y), C(i, rise[k + 1].w, rise[k + 1].y), .2f - k * .03f, iron);
                    if (i < 2) { s.Pole(top, C(i, rise[k].w, rise[k].y), C(1 - i, rise[k + 1].w, rise[k + 1].y), .1f, iron); }
                }
            s.Box(top, 0, 1.9f, 0, 1.6f, .24f, 1.6f, dark);
            s.Box(top, 0, 5, 0, .55f, .3f, .55f, dark);
            s.Rod(top, 0, 6, 0, .09f, 1, dark);
            Transform face = s.Joint(top, 0, 1, -1, "Face");
            foreach (int side in new[] { -1, 1 })
            {
                s.Ball(face, side * .32f, .2f, 0, V(.42f, .5f, .3f), Palette.Paper, default, .6f);
                s.Ball(face, side * .32f, .12f, -.12f, .17f, Palette.Shadow, .6f);
                s.Box(face, side * .32f, .42f, -.1f, .5f, .1f, .16f, dark, V(0, 0, side * -16), 1);
            }
            s.Box(face, 0, -.38f, 0, .55f, .09f, .1f, dark, round: 1);
            s.Dome(top, 0, 5.15f, 0, V(1.5f, .4f, 1.5f), Palette.Shadow);
            // First it stands, out of habit. Then it remembers.
            Cue down = s.Act(top).Until(3).To(.9f, move: V(0, -2.15f, 0), ease: Ease.Falling).To(.5f, move: V(0, -2.1f, 0), size: V(1), ease: Ease.Bouncy).Until(8).To(.5f, turn: V(0, 0, 4)).To(.5f, turn: V(0, 0, -4)).To(.5f, turn: V(0)).Until(14.6f).To(1.2f, move: V(0)).Until(loop);
            for (int i = 0; i < 4; i++)
            {
                int side = i % 2 * 2 - 1, back = i / 2 * 2 - 1;
                Transform leg = s.Joint(top, side * 1.05f, 0, back * .9f, "Leg");
                s.Pole(leg, V(0, 0, 0), V(side * .95f, -2.6f, back * .5f), .5f, iron);
                s.Box(leg, side * .98f, -2.62f, back * .5f, .95f, .3f, .95f, Palette.Concrete);
                s.Act(leg).Until(3).To(.9f, turn: V(back < 0 ? 76 : 70, side * (back < 0 ? 0 : -60), 0), ease: Ease.Falling).Until(14.6f).To(1.2f, turn: V(0)).Until(loop);
            }
            Transform placard = s.Joint(tower, 3.4f, 0, -1.5f, "Placard");
            s.Sign(placard, "ON STRIKE", 0, 2.6f, 0, 2.9f, 1.1f, Palette.Paper, Palette.SodaRed, 0, V(0, 0, 5));
            s.Rod(placard, 0, 1.1f, .1f, .13f, 2.4f, Palette.Timber);
            s.Act(placard).From(size: V(.001f)).Until(4.6f).To(.4f, size: V(1), ease: Ease.Bouncy).Until(14.3f).To(.3f, size: V(.001f)).Until(loop).Swing(turn: V(0, 0, 7), rate: .8f);
            Doll boss = s.Person(s.At(.13f, 30), Palette.Indigo, 1.9f, hat: Palette.Shadow);
            boss.Root.localRotation = Quaternion.Euler(0, -70, 0);
            Cue begging = s.Act(boss.Body).From(swing: 0).Until(5).To(.3f, swing: 1).Until(14).To(.3f, swing: 0).Until(loop).Swing(turn: V(16, 0, 0), rate: 1);
            foreach (int i in new[] { 0, 1 }) s.Act(boss.Arms[i]).Until(5).To(.4f, turn: V(88, 0, 0)).Until(14).To(.5f, turn: V(0)).Until(loop);
            s.Clouds(Palette.Cloud, 90, (.3f, 19, 1.2f));
        });

        // 9. 8. 9. And a 3, from her sister.
        public static GameObject Queuestown(AirportDefinition a) => Make("Queuestown", a, new Look
        {
            Place = Place.LeftOfMachine, Pane = Pane.Window, Wall = Wall.Planks, Board = Board.Letters, Walls = Palette.Cream, Second = Palette.Sandstone, Floor = Palette.Timber, Frame = Palette.Timber,
            Sky = Palette.Aqua, Ground = Palette.Grass, Name = Palette.Leaves, Ink = Palette.Shadow, Way = "« Jump", Notice = "Please jump one at a time", NoticeBoard = Palette.NeonPink, NoticeInk = Palette.Paper
        }, s =>
        {
            s.Mountain(.08f, 84, 44, 15, Palette.Basalt, Palette.Cloud);
            s.Mountain(.5f, 88, 50, 12, Palette.Dusk, Palette.Cloud);
            s.Mountain(.95f, 82, 44, 16, Palette.Basalt, Palette.Cloud);
            s.Strip(46, 72, Palette.Lagoon, shine: .8f);
            const float z = 36, loop = 14, high = 6.3f;
            foreach (int side in new[] { -1, 1 }) s.Dome(s.At(.5f + side * .52f, z + 2), 0, 0, 0, V(9, 7.3f, 8), Palette.Jade);
            Transform bridge = s.At(.5f, z, high, "Bridge");
            float span = s.X(.96f, z) - s.X(.04f, z);
            s.Box(bridge, 0, 0, 0, span, .25f, 1.6f, Palette.Timber);
            for (int i = 0; i < 9; i++) s.Rod(bridge, (i / 8f - .5f) * span, .55f, -.75f, .1f, 1, Palette.Wood);
            s.Box(bridge, 0, 1, -.75f, span, .09f, .09f, Palette.Wood);
            // Out, down, up again, and a little less every time.
            (float t, float y)[] bounces = { (1, -4.3f), (.8f, -1.6f), (.75f, -3.7f), (.7f, -2.1f), (.65f, -3.3f), (.6f, -2.6f), (.6f, -2.9f) };
            Transform place = s.Joint(bridge, .2f, .15f, -1.3f, "Jumper");
            Creature sheep = s.Sheep(place, 1.25f);
            Cue fall = s.Act(sheep.Root).Wait(2).To(.35f, move: V(0, .6f, 0)), rope = s.Act(s.Rod(s.Joint(bridge, .2f, .1f, -1.3f), 0, -.5f, 0, .09f, 1, Palette.NeonPink).transform.parent).From(size: V(1, .01f, 1)).Until(2.35f);
            bool first = true;
            foreach ((float t, float y) in bounces)
            {
                fall.To(t, move: V(0, y, 0), turn: V(0, first ? 0 : 20, -180), ease: first ? Ease.Falling : Ease.Smooth);
                rope.To(t, size: V(1, -y, 1), ease: first ? Ease.Falling : Ease.Smooth);
                first = false;
            }
            fall.Until(11).To(1.8f, move: V(0, .1f, 0)).To(.4f, move: V(0), turn: V(0)).Until(loop);
            rope.Until(11).To(1.8f, size: V(1, .01f, 1)).Until(loop);
            foreach (Transform leg in sheep.Legs) s.Act(leg).From(swing: 0).Until(2.3f).To(.1f, swing: 1).Until(5).To(1, swing: .1f).Until(loop).Swing(turn: V(0, 0, 50), rate: 4, phase: leg.GetSiblingIndex() * .25f);
            // The jury.
            for (int i = 0; i < 4; i++)
            {
                Transform seat = s.At(.17f + i * .215f, 25, name: "Judge");
                Creature judge = s.Sheep(seat, 1.2f);
                judge.Root.localRotation = Quaternion.Euler(0, i < 2 ? -35 : 215, 0);
                s.Act(judge.Head).Until(2.3f).To(1, turn: V(0, 0, -25)).To(.8f, turn: V(0, 0, 25)).Until(9).To(.6f, turn: V(0)).Until(loop);
                Transform score = s.Sign(seat, new[] { "9", "8", "9", "3" }[i], 0, 2.9f, .6f, 1.1f, 1.1f, Palette.Paper, i == 3 ? Palette.SodaRed : Palette.Shadow);
                s.Rod(score, 0, -1.1f, .05f, .1f, 1.4f, Palette.Timber);
                s.Act(score).From(move: V(0, -2.6f, 0), size: V(.001f)).Until(7.4f + i * .35f + (i == 3 ? .8f : 0)).To(0, size: V(1)).To(.3f, move: V(0), ease: Ease.Landing).Until(11.8f).To(.3f, move: V(0, -2.6f, 0)).To(0, size: V(.001f)).Until(loop);
            }
            s.Clouds(Palette.Cloud, 70, (.2f, 16, 1.2f), (.7f, 19, 1));
        });

        // They have gone through a great deal of glue since 1798.
        public static GameObject Cairo(AirportDefinition a) => Make("Cairo", a, new Look
        {
            Place = Place.RightOfMachine, Wall = Wall.Bricks, Board = Board.Hanging, Walls = Palette.Sandstone, Second = Palette.Sand, Floor = Palette.Ochre, Frame = Palette.Ochre,
            Sky = Palette.Sunset, Ground = Palette.Sand, Name = Palette.Lagoon, Ink = Palette.Paper, Way = "« Bless you", Notice = "Tissues: gate 4", NoticeBoard = Palette.Lagoon, NoticeInk = Palette.Paper
        }, s =>
        {
            const float loop = 15, hit = 4.3f;
            foreach ((float part, float z, float w) in new[] { (.1f, 74f, 20f), (.42f, 84f, 15f), (.98f, 72f, 17f) })
            {
                Transform pyramid = s.At(part, z, name: "Pyramid");
                s.Pyramid(pyramid, 0, 0, 0, w, w * .62f, Palette.Ochre);
                s.Act(pyramid).Until(hit).To(.12f, move: V(.7f, .3f, 0), turn: V(0, 0, -3)).To(.9f, move: V(0), turn: V(0), ease: Ease.Bouncy).Until(loop);
            }
            Transform sphinx = s.At(.34f, 32, name: "Sphinx");
            Color stone = Palette.Sandstone, shade = Palette.Ochre;
            s.Box(sphinx, 0, .2f, 0, 8.6f, .5f, 4, shade);
            s.Box(sphinx, -1.3f, 1.5f, .3f, 5.6f, 2.2f, 2.6f, stone, round: 2);
            s.Ball(sphinx, -3.4f, 1.5f, .3f, V(2.4f, 2.5f, 3), stone);
            s.Box(sphinx, 1, 2, 0, 1.9f, 2.9f, 2.4f, stone, round: 2);
            foreach (int side in new[] { -1, 1 }) s.Box(sphinx, 2.6f, .85f, side * .95f, 3.4f, .8f, .8f, stone, round: 2);
            Transform head = s.Joint(sphinx, 1.3f, 3.3f, 0, "Head");
            head.localRotation = Quaternion.Euler(0, 42, 0);
            // From here on it looks to the right and a little this way.
            s.Ball(head, .15f, .9f, 0, V(1.7f, 2, 1.7f), stone);
            s.Cone(head, -.72f, -.35f, 0, 2.5f, 1.9f, Palette.Mustard, top: .7f);
            s.Dome(head, -.3f, 1.4f, 0, V(1.9f, .75f, 1.95f), Palette.Mustard);
            for (int i = 0; i < 4; i++) foreach (int side in new[] { -1, 1 }) s.Box(head, -.7f, -.1f + i * .36f, side * (1.14f - i * .09f), 1.1f, .13f, .2f, Palette.Lagoon);
            foreach (int side in new[] { -1, 1 })
            {
                Transform eye = s.Joint(head, .9f, 1.12f, side * .36f, "Eye");
                s.Ball(eye, 0, 0, 0, V(.2f, .26f, .36f), Palette.Paper);
                s.Ball(eye, .08f, 0, 0, .15f, Palette.Shadow);
                s.Act(eye).Until(2.6f).To(.4f, size: V(1, .12f, 1)).Until(hit + .5f).To(.2f, size: V(1)).Until(loop);
            }
            s.Box(head, .93f, .42f, 0, .1f, .1f, .6f, shade, round: 1);
            s.Cone(head, .75f, -.5f, 0, .4f, .6f, Palette.Lagoon, top: .7f);
            s.Act(head).Until(1.6f).To(.5f, turn: V(0, 0, 12)).To(.3f, turn: V(0, 0, 8)).To(.5f, turn: V(0, 0, 18)).To(.3f, turn: V(0, 0, 14)).To(.7f, turn: V(0, 0, 32)).To(.3f, turn: V(0, 0, -30), ease: Ease.Falling).To(.9f, turn: V(0), ease: Ease.Bouncy).Until(loop);
            Transform nose = s.Joint(head, 1.08f, .78f, 0, "Nose");
            s.Box(nose, 0, 0, 0, .42f, .5f, .4f, shade, V(0, 0, 12), 2);
            s.Act(nose).Until(hit - .12f).To(0, size: V(.001f)).Until(12.2f).To(0, size: V(1)).Until(loop);
            Vector3 start = V(s.X(.34f, 32) + 2.3f, Ground + 3.9f, 31);
            Transform loose = s.B.Pivot("Flying nose", start);
            s.Box(loose, 0, 0, 0, .5f, .56f, .46f, shade, round: 2);
            float land = s.X(.9f, 28) - start.x;
            s.Act(loose).From(size: V(.001f)).Until(hit - .12f).To(0, size: V(1)).To(1.1f, move: V(land, -3.6f, -3), turn: V(0, 0, -900), ease: Ease.Steady, hop: 2).To(.35f, move: V(land + .7f, -3.6f, -3), turn: V(0, 0, -1080), hop: .6f).Until(7.8f).To(0, size: V(.001f)).Until(loop);
            for (int i = 0; i < 12; i++)
            {
                Transform dust = s.B.Pivot("Sneeze", start);
                s.Ball(dust, 0, 0, 0, .5f + i % 3 * .25f, Palette.Cream, 0, .2f);
                s.Act(dust).From(size: V(.001f)).Until(hit - .1f).To(0, size: V(.5f)).To(.8f + i % 4 * .15f, move: V(4 + i % 5 * 1.3f, Mathf.Sin(i * 2.2f) * 1.5f - .4f, Mathf.Cos(i * 2.2f) * 1.4f), size: V(1.6f), ease: Ease.Landing).To(.7f, size: V(.001f)).Until(loop);
            }
            // He has a bucket, a ladder and a pension in two years.
            Doll gluer = s.Person(s.At(1.12f, 27.5f), Palette.Lagoon, 2, true, Palette.Paper, 4);
            gluer.Root.localRotation = Quaternion.Euler(0, 90, 0);
            float reach = s.X(1.12f, 27.5f) - s.X(.9f, 28) - .7f, back = s.X(1.12f, 27.5f) - s.X(.34f, 32) - 3.6f;
            Cue job = s.Act(gluer.Root).Until(5.8f).To(1.8f, move: V(-reach, 0, 0), ease: Ease.Steady).To(.1f, swing: 0).Wait(.4f).To(.1f, swing: 1).To(2.3f, move: V(-back, 0, 2), ease: Ease.Steady).To(.1f, swing: 0).To(.8f, move: V(-back, 2.6f, 2.4f)).Wait(1.2f).To(.5f, move: V(-back, 0, 2)).To(0, swing: 1, turn: V(0, 180, 0)).To(1.6f, move: V(0), ease: Ease.Steady).Until(loop);
            s.Walk(gluer, 2, job);
            Transform carried = s.Joint(gluer.Body, 0, .5f, -.5f, "Nose again");
            s.Box(carried, 0, 0, 0, .5f, .56f, .46f, shade, round: 2);
            s.Act(carried).From(size: V(.001f)).Until(7.8f).To(0, size: V(1)).Until(12.2f).To(0, size: V(.001f)).Until(loop);
            Transform ladder = s.B.Pivot("Ladder", V(s.X(.34f, 32) + 3.5f, Ground, 29.9f));
            foreach (int side in new[] { -1, 1 }) s.Rod(ladder, side * .35f, 1.7f, 0, .1f, 3.4f, Palette.Timber);
            for (int i = 0; i < 7; i++) s.Box(ladder, 0, .3f + i * .48f, 0, .7f, .08f, .08f, Palette.Timber);
            s.Palm(.66f, 46, 4.4f);
            s.Palm(.74f, 48, 3.8f, -.1f);
        });

        // Most of the traffic goes straight across.
        public static GameObject LostWages(AirportDefinition a) => Make("Lost Wages", a, new Look
        {
            Place = Place.UnderName, Pane = Pane.Window, Wall = Wall.Stripes, Board = Board.Lit, Walls = Palette.Plum, Second = Palette.Mustard, Floor = Palette.CarpetRed, Tiles = Palette.Plum, Frame = Palette.Mustard,
            Sky = Palette.NightSky, Ground = Palette.Road, Name = Palette.NeonPink, Ink = Palette.Banana, Way = "« Luck", Notice = "Every bag is a winner", NoticeBoard = Palette.NeonPink, NoticeInk = Palette.Paper
        }, s =>
        {
            for (int i = 0; i < 26; i++) s.Ball(s.Sky(Mathf.Repeat(i * .618f, 1), .6f + Mathf.Repeat(i * .379f, .42f), 88), 0, 0, 0, .2f, Palette.Paper, glow: 1.5f);
            s.Hill(.3f, 84, 80, 5, Palette.Plum);
            Color[] neon = { Palette.NeonPink, Palette.ConsoleTeal, Palette.Banana, Palette.ToyOrange, Palette.LiquidLamp };
            for (int i = 0; i < 6; i++)
            {
                float h = 4 + i * 5 % 4;
                Transform block = s.Block(.02f + i * .19f, 64, 4, h, Palette.Indigo, neon[i % 5]);
                s.Act(s.Box(block, 0, h + .5f, -1, 3, .8f, .3f, neon[(i + 2) % 5], glow: 1.5f).transform, i * .7f).To(.6f, size: V(1)).To(0, size: V(1, .1f, 1)).To(.5f).To(0, size: V(1)).Wait(1);
            }
            s.Strip(25.4f, 30.6f, Palette.Gunmetal, .04f);
            const float z = 33.5f, loop = 15;
            void Chapel(float part, string name, string offer, Color wall, Color light, bool heart)
            {
                Transform house = s.At(part, z, name: name);
                s.Box(house, 0, 1.4f, .6f, 4.6f, 2.8f, 2.6f, wall);
                s.Box(house, 0, 2.9f, .6f, 3.35f, 3.35f, 2.7f, Palette.Gunmetal, V(0, 0, 45)).transform.localScale = V(3.3f, 3.3f, 2.7f);
                s.Box(house, 0, 2.5f, -.75f, 2.6f, 1.5f, .1f, wall);
                s.Box(house, 0, 1.2f, -.8f, 1.3f, 1.3f, .15f, Palette.BananaFlesh, glow: .9f);
                s.Box(house, 0, 1.97f, -1.2f, 2, .14f, 1, light, V(18, 0, 0));
                Transform sign = s.Sign(house, offer, 0, 5.9f, -.6f, 4.7f, 1.5f, Palette.Shadow, light);
                foreach (int side in new[] { -1, 1 }) s.Box(sign, 0, side * .7f, -.1f, 4.5f, .09f, .1f, light, glow: 1.6f);
                if (heart) s.Act(s.Joint(sign, 2.8f, .2f, 0)).Swing(turn: V(0, 0, 12), rate: .8f);
                Doll clerk = s.Person(s.Joint(house, 0, .3f, -.95f), heart ? Palette.Paper : Palette.Shadow, 1.6f, hair: Palette.Shadow);
                s.Act(clerk.Arms[1]).From(turn: V(0, 0, 120)).Wait(loop).Swing(turn: V(0, 0, 22), rate: 1.3f);
            }
            Chapel(.24f, "Chapel", "I DO\ndrive-through", Palette.Paper, Palette.NeonPink, true);
            Chapel(.76f, "Other chapel", "UNDO\ndrive-through", Palette.Koala, Palette.ConsoleTeal, false);
            float from = s.X(-.3f, 28), way = s.X(1.35f, 28) - from, one = s.X(.24f, 28) - from, two = s.X(.76f, 28) - from;
            for (int i = 0; i < 2; i++)
            {
                Vehicle car = s.Car(s.B.Pivot("Car", V(from, Ground, 28)), i == 0 ? Palette.SlipperPink : Palette.ConsoleTeal, 4.4f, true);
                s.Act(car.Root, i * loop / 2).To(2.2f, move: V(one, 0, 0), ease: Ease.Landing).Wait(2.3f).To(2.6f, move: V(two, 0, 0)).Wait(2.3f).To(2, move: V(way, 0, 0), ease: Ease.Falling).Until(loop);
                for (int k = 0; k < 3; k++)
                {
                    // Cans behind the car, and then no cans behind the car.
                    Transform can = s.Joint(car.Root, -2.6f - k * .5f, .15f, k % 2 * .4f, "Can");
                    s.Rod(can, 0, 0, 0, .26f, .34f, Palette.Steel, V(0, 0, 90), .8f);
                    s.Act(can, i * loop / 2).From(size: V(.001f)).Until(4).To(0, size: V(1)).Until(8.9f).To(0, size: V(.001f)).Until(loop).Swing(move: V(0, .1f, 0), rate: 4, phase: k * .3f);
                }
                for (int k = 0; k < 4; k++)
                {
                    Transform heart = s.Joint(car.Root, -.5f + k * .4f, 1.5f, -.4f, "Heart");
                    foreach (int side in new[] { -1, 1 }) s.Ball(heart, side * .11f, .08f, 0, V(.28f, .42f, .16f), Palette.NeonPink, V(0, 0, side * 35), glow: .8f);
                    s.Act(heart, i * loop / 2).From(size: V(.001f)).Until(3.1f + k * .3f).To(.2f, size: V(1.6f)).To(1.3f, move: V(0, 2.3f, 0), size: V(.001f)).Until(loop);
                }
                foreach (int side in new[] { -1, 1 })
                {
                    Transform head = s.Joint(car.Body, -.3f + side * .5f, 1.35f, -.1f, "Somebody");
                    s.Ball(head, 0, 0, 0, V(.5f, .55f, .5f), Palette.SkinTones[1 + i * 2]);
                    s.Dome(head, 0, .06f, 0, V(.56f, .3f, .56f), side < 0 ? Palette.Paper : Palette.Shadow);
                    s.Act(head, i * loop / 2).Until(2.6f).To(.5f, turn: V(0, 0, side * 14)).Until(6.5f).To(.5f, turn: V(0, 0, side * -18)).Until(loop);
                }
            }
        });
    }
}
