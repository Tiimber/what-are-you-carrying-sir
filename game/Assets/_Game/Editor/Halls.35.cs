using System.Linq;
using UnityEngine;
using Wayc.Game;
using static Wayc.EditorTools.Scenery;

namespace Wayc.EditorTools
{
    /// <summary>Airports 35 to 42.</summary>
    internal static partial class Halls
    {
        // Two falls or a missed connection.
        public static GameObject MexiGo(AirportDefinition a) => Make("Mexi-go City", a, new Look
        {
            Place = Place.RightOfMachine, Pane = Pane.Window, Wall = Wall.Diamonds, Board = Board.Framed, Walls = Palette.NeonPink, Second = Palette.ConsoleYellow, Floor = Palette.Terracotta, Tiles = Palette.Lagoon, Frame = Palette.Lagoon,
            Sky = Palette.Sunset, Ground = Palette.Sandstone, Name = Palette.Lagoon, Ink = Palette.Paper, Way = "« Ringside", Notice = "No wrestling in the queue", NoticeBoard = Palette.ConsoleYellow
        }, s =>
        {
            s.Mountain(.9f, 88, 50, 11, Palette.Dusk, Palette.Cloud);
            Transform old = s.At(.4f, 78, name: "Pyramid");
            for (int i = 0; i < 6; i++) s.Box(old, 0, .8f + i * 1.3f, 0, 20 - i * 3, 1.3f, 12 - i * 1.8f, i % 2 == 0 ? Palette.Ochre : Palette.Sand);
            s.Box(old, 0, 9, 0, 3, 1.6f, 2, Palette.Ochre);
            for (int i = 0; i < 14; i++)
            {
                // The audience.
                Doll fan = s.Person(s.At(.2f + i % 7 * .13f, 40 + i / 7 * 2.4f, i / 7 * .7f), Palette.Clothes[i * 4 % 9], 2, hat: i % 3 == 0 ? Palette.Bamboo : (Color?)null, skin: 2 + i % 4, hair: Palette.Shadow);
                s.Act(fan.Root, i * .4f).To(.3f, move: V(0), hop: .5f).Wait(1.1f + i % 4 * .3f);
                foreach (int k in new[] { 0, 1 }) fan.Arms[k].localRotation = Quaternion.Euler(0, 0, (k * 2 - 1) * (120 + i * 7 % 40));
            }
            const float loop = 15;
            Transform ring = s.At(.58f, 32, name: "Ring");
            s.Box(ring, 0, .5f, 0, 10, 1, 6, Palette.RoyalBlue);
            s.Box(ring, 0, 1.03f, 0, 9.8f, .1f, 5.8f, Palette.Cream);
            foreach (int x in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 }) s.Rod(ring, x * 4.7f, 2, z * 2.7f, .24f, 2.2f, x < 0 ? Palette.Tulip : Palette.Lagoon);
            for (int i = 0; i < 3; i++) { Color rope = new[] { Palette.Tulip, Palette.Paper, Palette.Leaves }[i]; s.Box(ring, 0, 1.6f + i * .55f, 2.7f, 9.4f, .08f, .08f, rope); foreach (int x in new[] { -1, 1 }) s.Box(ring, x * 4.7f, 1.6f + i * .55f, 0, .08f, .08f, 5.4f, rope); }

            Transform cactus = s.Joint(ring, -2.3f, 1.1f, -.3f, "El Espinoso");
            s.Rod(cactus, 0, 1.2f, 0, 1.25f, 2.4f, Palette.Leaves);
            s.Ball(cactus, 0, 2.4f, 0, V(1.25f, 1.3f, 1.25f), Palette.Leaves);
            for (int i = 0; i < 5; i++) s.Rod(cactus, (i - 2) * .26f, 1.3f, -.62f + Mathf.Abs(i - 2) * .09f, .07f, 2, Palette.Bamboo);
            s.Ball(cactus, 0, 2.5f, 0, V(1.36f, 1.22f, 1.36f), Palette.Tulip);
            s.Rod(cactus, 0, .7f, 0, 1.36f, .34f, Palette.ConsoleYellow, shine: .7f);
            s.Ball(cactus, 0, .72f, -.68f, V(.5f, .42f, .12f), Palette.Mustard, default, .8f);
            foreach (int side in new[] { -1, 1 })
            {
                s.Ball(cactus, side * .26f, 2.58f, -.6f, V(.38f, .3f, .14f), Palette.ConsoleYellow, V(0, 0, side * 18));
                s.Ball(cactus, side * .25f, 2.57f, -.66f, V(.22f, .18f, .12f), Palette.Paper);
                s.Ball(cactus, side * .23f, 2.56f, -.71f, .1f, Palette.Shadow);
                Transform arm = s.Joint(cactus, side * .6f, 1.5f, 0, "Arm");
                s.Ball(arm, side * .4f, 0, 0, V(1, .5f, .5f), Palette.Leaves);
                s.Ball(arm, side * .75f, .45f, 0, V(.5f, 1.3f, .5f), Palette.Leaves);
                s.Act(arm).From(swing: 1).Wait(loop).Swing(turn: V(0, 0, side * 12), rate: 1.7f);
            }
            s.Ball(cactus, .3f, 3.2f, 0, V(.5f, .4f, .5f), Palette.NeonPink);
            // Round each other, a charge, up on the ropes, and down.
            s.Act(cactus).To(1.2f, move: V(.5f, 0, -.6f)).To(1.2f, move: V(-.3f, 0, .5f)).To(.5f, move: V(-1, 0, 0)).Until(3.9f).To(.3f, move: V(-1.6f, 0, 0), turn: V(0, 0, 18)).To(.8f, move: V(0), turn: V(0), ease: Ease.Bouncy).Until(6).To(.6f, move: V(-1.9f, 2.1f, 0), hop: .6f).Until(7.4f)
                .To(.7f, move: V(3.9f, 1.2f, 0), turn: V(0, 0, -90), ease: Ease.Steady, hop: 1.8f).Until(10.2f).To(.7f, move: V(1, 0, -.4f), turn: V(0), hop: .6f).Until(12.5f).To(1, move: V(0)).Until(loop);

            Transform bag = s.Joint(ring, 2.2f, 1.1f, 0, "La Maleta"), lid = s.Joint(bag, 0, .35f, -.42f, "Front");
            s.Box(bag, 0, 1.45f, .1f, 1.9f, 2.3f, .9f, Palette.Indigo, round: 2);
            s.Box(lid, 0, 1.1f, 0, 1.9f, 2.3f, .3f, Palette.Indigo, round: 2);
            s.Box(lid, 0, 1.1f, -.16f, 1.5f, .1f, .08f, Palette.Steel);
            s.Box(lid, 0, .6f, -.16f, 1.5f, .1f, .08f, Palette.Steel);
            foreach (int side in new[] { -1, 1 })
            {
                s.Rod(bag, side * .5f, 2.85f, .1f, .1f, .6f, Palette.Steel);
                s.Ball(bag, side * .6f, .18f, 0, .36f, Palette.Shadow);
                s.Ball(lid, side * .36f, 1.65f, -.18f, V(.4f, .34f, .12f), Palette.Paper);
                s.Ball(lid, side * .34f, 1.62f, -.24f, .15f, Palette.Shadow);
                s.Box(lid, side * .36f, 1.88f, -.2f, .48f, .1f, .12f, Palette.Shadow, V(0, 0, side * 20), 1);
            }
            s.Rod(bag, 0, 3.15f, .1f, .16f, 1.1f, Palette.Shadow, V(0, 0, 90));
            s.Act(bag).To(1.2f, move: V(-.4f, 0, .6f)).To(1.2f, move: V(.3f, 0, -.6f)).To(.6f, move: V(1.2f, 0, 0), turn: V(0, 0, -10)).To(.5f, move: V(-2.9f, 0, 0), turn: V(0, 0, 14), ease: Ease.Falling).To(1, move: V(.3f, 0, 0), turn: V(0)).Until(7.5f).To(.6f, move: V(0), turn: V(0, 0, -6)).To(.2f, turn: V(0, 0, -84), move: V(.2f, .5f, 0), ease: Ease.Falling).Until(10.8f).To(.6f, turn: V(0, 0, -76)).To(.3f, turn: V(0, 0, -84)).Until(12.6f).To(.9f, turn: V(0), move: V(0)).Until(loop);
            s.Act(lid).Until(8.2f).To(.15f, turn: V(-75, 0, 0), ease: Ease.Falling).Until(13.4f).To(.4f, turn: V(0)).Until(loop);
            for (int i = 0; i < 7; i++)
            {
                Transform cloth = s.Joint(ring, 2.5f, 1.6f, -.6f, "Shirt");
                s.Box(cloth, 0, 0, 0, .7f, .08f, .5f, Palette.Clothes[i], V(0, i * 50, 0), 1);
                s.Act(cloth).From(size: V(.001f)).Until(8.2f).To(0, size: V(1)).To(1.1f + i * .06f, move: V((i - 3) * .75f, -.4f, -1.2f + i % 3 * .7f), turn: V(200, 90 * i, 0), ease: Ease.Steady, hop: 2.6f).Until(13).To(.3f, size: V(.001f)).Until(loop);
            }
            Doll referee = s.Person(s.Joint(ring, .2f, 1.1f, 1.6f), Palette.Paper, 2.2f, skin: 4, hair: Palette.Shadow);
            s.Act(referee.Root).To(3, move: V(1, 0, 0)).To(2, move: V(-.6f, 0, 0)).Until(8.5f).To(.6f, move: V(.9f, 0, -.2f)).Until(13).To(1, move: V(0)).Until(loop);
            Cue count = s.Act(referee.Arms[1]).Until(9);
            for (int i = 0; i < 3; i++) count.To(.25f, turn: V(0, 0, 165)).To(.25f, turn: V(0, 0, 60), ease: Ease.Falling).Wait(.35f);
            count.To(.3f, turn: V(0)).Until(loop);
        }, s => Bunting(s, Palette.Lagoon, Palette.ConsoleYellow, Palette.Leaves, Palette.Paper));

        // The delay was announced, regretted, and over.
        public static GameObject Zurich(AirportDefinition a) => Make("Zurich", a, new Look
        {
            Place = Place.NextToTv, Pane = Pane.Window, Wall = Wall.Planks, Board = Board.Letters, Walls = Palette.Cream, Second = Palette.Sandstone, Floor = Palette.Concrete, Frame = Palette.Wood,
            Sky = Palette.Sky, Ground = Palette.Grass, Name = Palette.SodaRed, Ink = Palette.Cream, Way = "14:02:31 »", Notice = "We apologise for the second", NoticeBoard = Palette.SodaRed, NoticeInk = Palette.Paper
        }, s =>
        {
            s.Mountain(.15f, 84, 50, 15, Palette.Koala, Palette.Cloud);
            s.Mountain(.6f, 90, 40, 20, Palette.Basalt, Palette.Cloud);
            s.Mountain(1, 82, 46, 14, Palette.Koala, Palette.Cloud);
            s.Hill(.3f, 66, 50, 4, Palette.Leaves);
            s.Hill(.95f, 64, 40, 3.4f, Palette.Lettuce);
            for (int i = 0; i < 5; i++) s.Fir(.02f + i * .25f, 54 + i % 2 * 4, 4);
            const float loop = 10;
            Transform clock = s.At(.62f, 33, name: "Cuckoo clock");
            s.Box(clock, 0, 3, 0, 4.6f, 5, 2.6f, Palette.Wood);
            s.Cutout(clock, 0, 5.3f, 0, 2.6f, Palette.Wood, P(-2.3f, 0), P(2.3f, 0), P(0, 1.9f));
            foreach (int side in new[] { -1, 1 })
            {
                s.Box(clock, side * 1.55f, 6.25f, -.2f, 3.9f, .35f, 3.4f, Palette.CarpetRed, V(0, 0, side * -40));
                for (int i = 0; i < 4; i++) s.Ball(clock, side * 2.35f, 1.3f + i * 1, -1.3f, V(.6f, .8f, .3f), Palette.Leaves, V(0, 0, side * 30));
            }
            s.Rod(clock, 0, 2.6f, -1.35f, 2.5f, .2f, Palette.Cream, V(90, 0, 0));
            for (int i = 0; i < 12; i++) s.Box(clock, Mathf.Sin(i * Mathf.PI / 6) * 1.02f, 2.6f + Mathf.Cos(i * Mathf.PI / 6) * 1.02f, -1.47f, .09f, i % 3 == 0 ? .3f : .16f, .05f, Palette.Shadow, V(0, 0, -i * 30));
            Transform minute = s.Joint(clock, 0, 2.6f, -1.52f, "Minute hand"), hour = s.Joint(clock, 0, 2.6f, -1.5f, "Hour hand"), second = s.Joint(clock, 0, 2.6f, -1.56f, "Second hand");
            s.Box(minute, 0, .4f, 0, .1f, .95f, .04f, Palette.Shadow);
            s.Box(hour, 0, .28f, 0, .14f, .68f, .04f, Palette.Shadow);
            s.Box(second, 0, .36f, 0, .05f, .95f, .04f, Palette.SodaRed);
            s.Ball(second, 0, .78f, 0, V(.2f, .2f, .05f), Palette.SodaRed);
            hour.localRotation = Quaternion.Euler(0, 0, -60);
            Cue tick = s.Act(second);
            for (int i = 0; i < 10; i++) tick.To(.12f, turn: V(0, 0, -36 * (i + 1)), ease: Ease.Landing).Until(i + 1);
            Transform pendulum = s.Joint(clock, 0, 1, -1.5f, "Pendulum");
            s.Rod(pendulum, 0, -.3f, 0, .07f, .9f, Palette.Mustard);
            s.Rod(pendulum, 0, -.72f, 0, .6f, .1f, Palette.Mustard, V(90, 0, 0), .8f);
            s.Act(pendulum).Swing(turn: V(0, 0, 24), rate: .5f);
            // The little door at the top. It is not for the bird.
            s.Box(clock, 0, 5.15f, -1.33f, 2, 1.7f, .1f, Palette.Shadow);
            foreach (int side in new[] { -1, 1 })
            {
                Transform door = s.Joint(clock, side * 1, 5.15f, -1.42f, "Door");
                s.Box(door, side * -.5f, 0, 0, .98f, 1.7f, .1f, Palette.CarpetRed);
                s.Ball(door, side * -.8f, 0, -.1f, .14f, Palette.Mustard);
                s.Act(door).Until(4.9f).To(.12f, turn: V(0, side * -115, 0), ease: Ease.Landing).Until(7.1f).To(.12f, turn: V(0), ease: Ease.Falling).Until(loop);
            }
            Transform plank = s.Joint(clock, 0, 4.3f, .2f, "Plank");
            s.Box(plank, 0, 0, 0, 1.8f, .1f, 2.4f, Palette.Timber);
            s.Act(plank).Until(5).To(.18f, move: V(0, 0, -2.1f), ease: Ease.Landing).Until(6.8f).To(.2f, move: V(0), ease: Ease.Falling).Until(loop);
            for (int i = 0; i < 3; i++)
            {
                Doll staff = s.Person(s.Joint(plank, (i - 1) * .58f, .05f, -.6f - i % 2 * .25f), Palette.SodaRed, 1.35f, hat: Palette.Shadow, skin: i * 2);
                s.Act(staff.Body).Until(5.45f).To(.2f, turn: V(-52, 0, 0)).Wait(.55f).To(.2f, turn: V(0)).Until(loop);
                s.Act(staff.Root).From(size: V(.001f)).Until(4.95f).To(0, size: V(1)).Until(7.05f).To(0, size: V(.001f)).Until(loop);
                foreach (Transform arm in staff.Arms) arm.localRotation = Quaternion.Euler(0, 0, 0);
            }
            Transform bubble = s.Sign(clock, "SORRY", 2.9f, 5.9f, -2, 2.3f, .9f, Palette.Paper, Palette.SodaRed);
            s.Act(bubble).From(size: V(.001f)).Until(5.4f).To(.12f, size: V(1)).Until(6.5f).To(.1f, size: V(.001f)).Until(loop);
            for (int i = 0; i < 2; i++)
            {
                // The passengers, who have set their watches.
                Doll waiting = s.Person(s.At(.38f + i * .09f, 28.5f), Palette.Clothes[i * 3 + 1], 2, skin: i * 3);
                waiting.Root.localRotation = Quaternion.Euler(0, -125, 0);
                s.Act(waiting.Arms[0]).Until(3).To(.4f, turn: V(95, 30, 0)).Until(4.8f).To(.4f, turn: V(0)).Until(7.4f).To(.4f, turn: V(95, 30, 0)).Until(9).To(.4f, turn: V(0)).Until(loop);
                s.Act(waiting.Head).Until(3).To(.4f, turn: V(18, 0, 0)).Until(4.8f).To(.3f, turn: V(-22, 0, 0)).Until(7.4f).To(.4f, turn: V(18, 0, 0)).Until(9).To(.4f, turn: V(0)).Until(loop);
            }
            Creature cow = s.Animal(s.At(.9f, 27), new Scenery.Shape { Long = 2.2f, Round = 1.15f, Legs = .8f, Neck = .5f, NeckAngle = 25, Skull = .6f, Snout = .5f, Ears = .3f, EarAngle = 80, Tail = .9f, TailAngle = -80, Fur = Palette.Coffee, Belly = Palette.Cream, Face = Palette.Cream });
            cow.Root.localRotation = Quaternion.Euler(0, 180, 0);
            s.Ball(cow.Head, -.1f, -.55f, 0, .4f, Palette.Mustard, .8f);
            s.Act(cow.Head).Swing(turn: V(0, 0, 9), rate: .5f);
        });

        // Flat 31 would like its shirts back.
        public static GameObject HongKong(AirportDefinition a) => Make("Hong Kong", a, new Look
        {
            Place = Place.Panorama, Pane = Pane.Window, Wall = Wall.Checks, Board = Board.Lit, Walls = Palette.PaleMint, Second = Palette.CarpetRed, Floor = Palette.Gunmetal, Tiles = Palette.Jade, Frame = Palette.Gunmetal,
            Sky = Palette.Dusk, Ground = Palette.Road, Name = Palette.NeonPink, Ink = Palette.ConsoleYellow, Way = "Laptops »", Notice = "Laundry\nclaim:\ngate 31", NoticeBoard = Palette.NeonPink, NoticeInk = Palette.Paper
        }, s =>
        {
            s.Hill(.3f, 90, 80, 9, Palette.Jade);
            Color[] walls = { Palette.Sakura, Palette.PaleMint, Palette.Cream, Palette.Lavender, Palette.Ice };
            for (int i = 0; i < 11; i++) s.Block(-.02f + i * .105f, 66, 3.4f, 10 + i * 7 % 5 * 1.4f, walls[i % 5], Palette.TvPicture, d: 3, panes: true, floors: 9);
            float[] at = { .24f, .42f, .6f, .79f, .98f };
            const float z = 42, loop = 13;
            for (int i = 0; i < at.Length; i++)
            {
                Transform tower = s.Block(at[i], z, 3.1f, 9 + i % 2 * 2.5f, walls[(i + 2) % 5], Palette.TvPicture, d: 3, panes: true, floors: 7);
                for (int k = 0; k < 6; k++) s.Box(tower, (k % 2 - .5f) * 1.5f, 1.9f + k * 1.1f, -1.7f, .5f, .35f, .4f, Palette.Smog);
                if (i % 2 == 0) s.Box(tower, 0, 1.6f, -2, .8f, 2.6f, .3f, new[] { Palette.NeonPink, Palette.ConsoleTeal, Palette.Banana }[i / 2], glow: 1.3f);
            }
            void Washing(Transform line, int seed, float gone = -1)
            {
                s.Box(line, 0, 0, 0, 2.6f, .04f, .04f, Palette.Paper);
                for (int i = 0; i < 4; i++) { Transform peg = s.Joint(line, -1 + i * .66f, 0, 0, "Shirt"); s.Box(peg, 0, -.4f, 0, .5f, .75f, .06f, Palette.Clothes[(seed + i * 2) % 9], round: 1); if (i % 2 == 0) s.Box(peg, 0, -.18f, 0, .8f, .22f, .06f, Palette.Clothes[(seed + i * 2) % 9], round: 1); s.Act(peg).Swing(turn: V(14, 0, 5), rate: .6f, phase: i * .2f); }
                if (gone > 0) s.Act(line).Until(gone).To(0, size: V(.001f)).Until(loop - .3f).To(.3f, size: V(1)).Until(loop);
            }
            for (int i = 0; i < 4; i++) Washing(s.B.Pivot("Washing", V((s.X(at[i], z) + s.X(at[i + 1], z)) / 2, Ground + (i == 2 ? 4.9f : 3 + i * .8f), z - .5f)), i * 3, i == 2 ? 6.15f : -1);
            // In behind one, out in front of the next.
            float from = s.X(-.25f, z), way = s.X(1.35f, z) - from;
            float Part(float p) => s.X(p, z) - from;
            Transform plane = s.B.Pivot("Aircraft", V(from, Ground + 3.3f, z));
            s.Act(plane).To(1.6f, move: V(Part(.14f), 1, 3.5f), ease: Ease.Steady).To(1.5f, move: V(Part(.33f), .6f, 0), turn: V(-24, 24, 0), ease: Ease.Steady).To(1.3f, move: V(Part(.51f), 1.1f, 3.6f), turn: V(26, -24, 0), ease: Ease.Steady).To(1.75f, move: V(Part(.7f), 0, -.6f), turn: V(-26, 24, 0), ease: Ease.Steady).To(1.4f, move: V(Part(.89f), .6f, 3.6f), turn: V(24, -22, 0), ease: Ease.Steady).To(1.9f, move: V(way, 2.4f, 0), turn: V(0), ease: Ease.Steady).Until(loop);
            s.Plane(plane, 4.6f, Palette.CarpetRed);
            Transform trail = s.Joint(plane, -3.9f, 1.2f, -.2f, "Somebody's washing");
            s.Box(trail, .3f, 0, 0, 3.4f, .04f, .04f, Palette.Paper);
            for (int i = 0; i < 4; i++) { Transform shirt = s.Joint(trail, -1.1f + i * .7f, 0, 0, "Shirt"); s.Box(shirt, -.3f, -.15f, 0, .7f, .45f, .06f, Palette.Clothes[(6 + i * 2) % 9], V(0, 0, 20), 1); s.Act(shirt).Swing(turn: V(20, 0, 14), rate: 2.6f, phase: i * .2f); }
            s.Act(trail).From(size: V(.001f)).Until(6.15f).To(0, size: V(1)).Until(loop);
            Doll owner = s.Person(s.B.Pivot("Owner", V(s.X(.6f, z) + .75f, Ground + 5, z - 1.9f)), Palette.Paper, 1.5f, skin: 1, hair: Palette.Shadow);
            s.Act(owner.Root).From(size: V(.001f)).Until(6.6f).To(.2f, size: V(1)).Until(11.5f).To(.2f, size: V(.001f)).Until(loop);
            foreach (int i in new[] { 0, 1 }) s.Act(owner.Arms[i]).From(turn: V(0, 0, i == 0 ? -130 : 130)).Wait(loop).Swing(turn: V(0, 0, 28), rate: 2.4f);
            s.Box(null, s.X(.6f, z) + .75f, Ground + 5.3f, z - 2.3f, 1.5f, .7f, .1f, Palette.Jade);
            for (int i = 0; i < 2; i++) { Vehicle tram = s.Car(s.At(-.2f, 30), i == 0 ? Palette.Tulip : Palette.ClubGreen, 4); s.Act(tram.Root, i * 7).To(14, move: V(s.X(1.3f, 30) - s.X(-.2f, 30), 0, 0), ease: Ease.Steady); s.Roll(tram, .6f); }
        }, s => Lanterns(s, Palette.CarpetRed, -5.2f, 21));

        // Please do not run. It upsets the schedule.
        public static GameObject Galapagoslow(AirportDefinition a) => Make("Galapagoslow", a, new Look
        {
            Place = Place.UnderName, Pane = Pane.Cushion, Wall = Wall.Waves, Board = Board.Framed, Walls = Palette.Aqua, Second = Palette.Turtle, Floor = Palette.Sand, Frame = Palette.Turtle,
            Sky = Palette.Ice, Ground = Palette.Savanna, Name = Palette.Turtle, Ink = Palette.Paper, Way = "« Eventually", Notice = "Your bag will be here shortly (1994)", NoticeBoard = Palette.Banana
        }, s =>
        {
            s.Strip(62, 94, Palette.Lagoon, shine: .8f);
            s.Mountain(.8f, 90, 50, 8, Palette.Basalt);
            const float z = 30;
            Transform train = s.At(.66f, z, name: "Train");
            Transform body = s.Joint(train, 0, 0, 0, "Tortoise");
            s.Dome(body, 0, .75f, 0, V(3.6f, 2.1f, 3), Palette.Turtle);
            s.Ball(body, 0, .85f, 0, V(3.7f, .6f, 3.1f), Palette.Mud);
            for (int i = 0; i < 9; i++) s.Ball(body, Mathf.Cos(i * .7f) * 1.15f, 1.55f + (i % 3) * .3f, -Mathf.Abs(Mathf.Sin(i * .7f)) * 1.1f - .1f, V(.75f, .6f, .35f), Palette.Jade);
            s.Box(body, .1f, 2.75f, 0, 1.3f, .1f, 1, Palette.SafetyYellow, round: 1);
            Transform neck = s.Joint(body, 1.6f, 1, 0, "Neck");
            s.Pole(neck, V(0, 0, 0), V(.95f, .75f, 0), .48f, Palette.Tundra);
            s.Ball(neck, 1.15f, .95f, 0, V(.95f, .7f, .7f), Palette.Tundra);
            foreach (int side in new[] { -1, 1 }) { s.Ball(neck, 1.3f, 1.08f, side * .29f, .17f, Palette.Shadow, .7f); s.Box(neck, 1.3f, 1.2f, side * .31f, .28f, .1f, .1f, Palette.Tundra, V(0, 0, -12), 1); }
            s.Box(neck, 1.5f, .8f, 0, .25f, .05f, .6f, Palette.Mud);
            s.Act(neck).To(4, turn: V(0, 0, 8)).To(3, turn: V(0, 0, -6)).To(2, turn: V(0, -28, -4)).Wait(1).To(3, turn: V(0));
            for (int i = 0; i < 4; i++)
            {
                Transform leg = s.Joint(body, (i % 2 * 2 - 1) * 1.15f, .75f, (i / 2 * 2 - 1) * .95f, "Leg");
                s.Ball(leg, 0, -.35f, 0, V(.7f, 1, .7f), Palette.Tundra);
                s.Act(leg).Swing(turn: V(0, 0, 14), rate: .12f, phase: (i % 2 + i / 2) * .5f);
            }
            s.Pole(train, V(-1.7f, .8f, 0), V(-2.7f, .5f, 0), .1f, Palette.Timber);
            s.Act(train).To(60, move: V(2.4f, 0, 0), ease: Ease.Steady).To(60, move: V(0), ease: Ease.Steady);
            for (int i = 0; i < 3; i++)
            {
                Transform wagon = s.Wagon(train, -3.9f - i * 2.7f, i + 3, 2.3f, 5 + i);
                // It was a while ago.
                for (int k = 0; k < 4; k++) s.Ball(wagon, -.8f + k * .5f, 1 + k % 2 * .35f, -.6f, V(.5f, .22f, .2f), Palette.Leaves);
                s.Cactus(0, z, 1.1f, s.Joint(wagon, .5f, 1.5f, 0));
            }
            s.Sign(s.At(.52f, 41), "ARRIVING\nsince 1994", 0, 3.9f, 0, 4.6f, 1.9f, Palette.TvPicture, Palette.Banana, 3);
            Doll skeleton = s.Person(s.At(.87f, 27), Palette.Lavender, 2, hat: Palette.Cream, skin: 0, hair: Palette.Paper);
            s.Ball(skeleton.Head, 0, -.18f, -.2f, V(.4f, .8f, .2f), Palette.Paper);
            skeleton.Root.localRotation = Quaternion.Euler(0, 65, 0);
            s.Act(skeleton.Arms[0]).To(5).To(.6f, turn: V(95, 30, 0)).Wait(2).To(.6f, turn: V(0)).Wait(4);
            Transform snail = s.At(.3f, 24.5f, name: "Snail");
            s.Ball(snail, 0, .12f, 0, V(1, .24f, .35f), Palette.Dawn);
            s.Rod(snail, -.1f, .48f, 0, .75f, .36f, Palette.Terracotta, V(90, 0, 0));
            s.Rod(snail, -.1f, .48f, -.19f, .42f, .04f, Palette.Cream, V(90, 0, 0));
            foreach (int side in new[] { -1, 1 }) s.Pole(snail, V(.4f, .2f, side * .08f), V(.56f, .56f, side * .12f), .05f, Palette.Dawn);
            // Overtaking.
            s.Act(snail).To(22, move: V(s.X(1.1f, 24.5f) - s.X(.3f, 24.5f), 0, 0), ease: Ease.Steady).To(0, move: V(s.X(.05f, 24.5f) - s.X(.3f, 24.5f), 0, 0)).To(7, move: V(0), ease: Ease.Steady).Swing(turn: V(0, 0, 2), rate: 1);
            s.Cactus(.1f, 46, 4.6f);
            s.Cactus(.95f, 48, 5);
        });

        // The runway has been closed since half past nine, out of respect.
        public static GameObject Istanbulky(AirportDefinition a) => Make("Istanbulky", a, new Look
        {
            Place = Place.TvOnWall, Pane = Pane.Arch, Wall = Wall.Arches, Board = Board.Letters, Walls = Palette.DeepSea, Second = Palette.Cream, Floor = Palette.CarpetRed, Tiles = Palette.Plum, Frame = Palette.Copper,
            Sky = Palette.Dawn, Ground = Palette.Grass, Name = Palette.Cream, Ink = Palette.DeepSea, Way = "Quietly »", Notice = "Shh. Runway asleep", NoticeBoard = Palette.Copper
        }, s =>
        {
            s.Strip(58, 74, Palette.Lagoon, shine: .8f);
            Transform mosque = s.At(.68f, 82, name: "Skyline");
            s.Box(mosque, 0, 2, 0, 15, 4, 5, Palette.Lavender);
            s.Dome(mosque, 0, 3.6f, 0, V(9, 5, 7), Palette.Koala);
            foreach (int side in new[] { -1, 1 }) { s.Dome(mosque, side * 5, 3.6f, 0, V(4.4f, 2.6f, 4), Palette.Koala); s.Rod(mosque, side * 8.6f, 5, 0, .9f, 10, Palette.Lavender); s.Cone(mosque, side * 8.6f, 10, 0, 1.2f, 2.6f, Palette.Koala); }
            Transform old = s.At(.2f, 78, name: "Tower");
            s.Rod(old, 0, 3, 0, 3.4f, 6, Palette.Sandstone);
            s.Cone(old, 0, 6, 0, 4, 3.6f, Palette.Indigo);
            s.Strip(25, 40, Palette.Road, .06f);
            for (int i = 0; i < 7; i++) if (i != 4) s.Box(s.At(-.04f + i * .15f, 32), 0, .08f, 0, 2, .04f, .35f, Palette.Paper);
            Transform cat = s.At(.58f, 32, .08f, "Cat"), chest = s.Joint(cat, 0, 0, 0, "Breathing");
            Color fur = Palette.ToyOrange, stripe = Palette.Terracotta;
            s.Ball(chest, -.3f, .95f, 0, V(4, 1.95f, 2.6f), fur);
            s.Ball(chest, -1.6f, .9f, 0, V(2, 1.8f, 2.4f), fur);
            for (int i = 0; i < 4; i++) s.Ball(chest, -1.4f + i * .65f, 1.12f, -.35f, V(.26f, 1.72f - i * .06f, 1.95f), stripe);
            s.Act(chest).To(1.6f, size: V(1.02f, 1.1f, 1.02f)).To(1.9f, size: V(1)).Wait(.3f);
            Transform head = s.Joint(cat, 1.9f, .85f, -.55f, "Head");
            s.Ball(head, 0, 0, 0, V(1.7f, 1.4f, 1.4f), fur);
            s.Ball(head, .05f, -.28f, -.55f, V(.85f, .5f, .5f), Palette.Cream);
            s.Ball(head, .05f, -.1f, -.8f, V(.2f, .13f, .1f), Palette.SlipperPink);
            foreach (int side in new[] { -1, 1 })
            {
                s.Cone(head, side * .5f, .45f, 0, .62f, .68f, fur, V(0, 0, side * -14));
                s.Cone(head, side * .5f, .48f, -.13f, .36f, .46f, Palette.SlipperPink, V(0, 0, side * -14));
                s.Box(head, .05f + side * .34f, .1f, -.66f, .36f, .07f, .08f, Palette.Shadow, V(0, side * -18, side * -8), 1);
                for (int k = 0; k < 2; k++) s.Pole(head, V(side * .35f, -.18f - k * .1f, -.72f), V(side * 1.15f, -.1f - k * .22f, -.7f), .03f, Palette.Paper);
                s.Ball(cat, 1.5f + side * .45f, .2f, -1.35f, V(.62f, .36f, .8f), Palette.Cream);
            }
            s.Act(head).Until(8).To(.15f, turn: V(0, 0, 5)).To(.15f, turn: V(0)).Until(14);
            Transform tail = s.Joint(cat, -2.4f, .4f, -.5f, "Tail");
            for (int i = 0; i < 9; i++) s.Ball(tail, Mathf.Sin(i * .22f) * 1.7f, 0, -Mathf.Cos(i * .22f) * .9f - .2f, .5f, i % 3 == 0 ? stripe : fur);
            s.Act(tail).Until(5).To(.3f, turn: V(0, 10, 0)).To(.5f, turn: V(0)).Until(9);
            for (int i = 0; i < 3; i++)
            {
                Transform z = s.Joint(cat, 2.6f, 2, -.6f, "Z");
                s.Text(z, "z", 0, 0, 0, 1, 1, Palette.Indigo);
                s.Act(z, i * 1.2f).From(size: V(.3f)).To(3.4f, move: V(1 + i * .2f, 2.8f, 0), size: V(1.3f), ease: Ease.Steady).To(0, size: V(.001f)).To(.2f);
            }
            for (int i = 0; i < 5; i++) { float w = i * Mathf.PI / 4; Transform cone = s.Joint(cat, Mathf.Cos(w) * 3.9f, 0, -Mathf.Sin(w) * 2.9f, "Cone"); s.Cone(cone, 0, 0, 0, .5f, .85f, Palette.SodaRed); s.Rod(cone, 0, .38f, 0, .36f, .16f, Palette.Paper); }
            // All traffic, on its toes.
            float z0 = 32, from = s.X(-.35f, z0), way = s.X(1.4f, z0) - from, cat0 = s.X(.58f, z0) - from;
            void Around(Transform what, float side, float delay, float loop)
            {
                s.Act(what, delay).To(loop * .24f, move: V(cat0 - 6.5f, 0, 0), ease: Ease.Steady).To(loop * .13f, move: V(cat0 - 3, 0, side), turn: V(0, side > 0 ? -35 : 35, 0), ease: Ease.Steady).To(loop * .15f, move: V(cat0 + 3.4f, 0, side), turn: V(0), ease: Ease.Steady).To(loop * .13f, move: V(cat0 + 6.5f, 0, 0), turn: V(0, side > 0 ? 35 : -35, 0), ease: Ease.Steady).To(loop * .2f, move: V(way, 0, 0), turn: V(0), ease: Ease.Steady).Until(loop);
            }
            Transform jet = s.B.Pivot("Jet", V(from, Ground, z0));
            s.Plane(jet, 7, Palette.Tulip, "TURKISH DELAY");
            Around(jet, 7, 0, 22);
            Transform cart = s.B.Pivot("Cart", V(from, Ground, z0));
            s.Roll(s.Tractor(cart, Palette.ConsoleYellow, 2.2f), .5f);
            s.Wagon(cart, -2.3f, 4, 1.9f);
            Around(cart, -5.4f, 11, 22);
            Doll guard = s.Person(s.At(.84f, 27), Palette.Leaves, 2.1f, true, skin: 3, hair: Palette.Shadow);
            s.Act(guard.Arms[0]).From(turn: V(125, 30, 0)).Wait(4);
            s.Act(guard.Arms[1]).Swing(turn: V(0, 0, 10), rate: .5f);
            s.Sign(guard.Root, "SHH", 1.3f, 1.9f, 0, 1.5f, .9f, Palette.Paper, Palette.Shadow, 1.4f);
        }, s => Lanterns(s, Palette.Copper, -7, 13.5f));

        // Nothing moves here. That has been checked.
        public static GameObject EasterEgg(AirportDefinition a) => Make("Easter Egg Island", a, new Look
        {
            Place = Place.LeftOfMachine, Pane = Pane.Window, Wall = Wall.Stripes, Board = Board.Framed, Walls = Palette.Tundra, Second = Palette.Sandstone, Floor = Palette.Basalt, Frame = Palette.Basalt,
            Sky = Palette.Dawn, Ground = Palette.Tundra, Name = Palette.Basalt, Ink = Palette.Cream, Way = "« Behind you", Notice = "The statues do not move. Please look again", NoticeBoard = Palette.Cream
        }, s =>
        {
            s.Strip(58, 94, Palette.DeepSea, shine: .8f);
            s.Hill(.1f, 56, 40, 5, Palette.Grass);
            s.Hill(.8f, 62, 50, 3, Palette.Leaves);
            var heads = new System.Collections.Generic.List<Transform>();
            (float part, float z, float size)[] places = { (.5f, 33, 1.15f), (.28f, 35, 1), (.73f, 35.5f, 1.05f), (.1f, 38, .95f), (.92f, 39, .9f) };
            foreach ((float part, float z, float size) in places)
            {
                Transform place = s.At(part, z, name: "Statue");
                s.Box(place, 0, .35f, 0, 3.2f, .7f, 2.6f, Palette.Basalt, round: 1);
                Transform head = s.Joint(place, 0, .6f, 0, "Head");
                head.localScale = V(size);
                // Made with the face away from the window. Only Shy turns them.
                Color stone = Palette.Koala, dark = Palette.Gunmetal;
                s.Box(head, 0, 1, 0, 2.5f, 2, 1.5f, stone, round: 2);
                s.Box(head, 0, 3.5f, 0, 1.75f, 3.9f, 1.5f, stone, V(-5, 0, 0), 2);
                s.Box(head, 0, 4.55f, .72f, 1.75f, .42f, .6f, stone, round: 2);
                s.Box(head, 0, 3.6f, .98f, .5f, 1.7f, .55f, stone, V(7, 0, 0), 2);
                s.Box(head, 0, 2.35f, .74f, 1.1f, .2f, .4f, dark, round: 1);
                s.Box(head, 0, 1.95f, .7f, 1.25f, .5f, .5f, stone, round: 2);
                foreach (int side in new[] { -1, 1 })
                {
                    s.Ball(head, side * .46f, 4.15f, .72f, V(.52f, .42f, .3f), dark);
                    s.Ball(head, side * .46f, 4.15f, .83f, V(.36f, .3f, .2f), Palette.Paper, default, .6f);
                    s.Ball(head, side * .46f, 4.15f, .91f, .15f, Palette.Shadow, .6f);
                    s.Box(head, side * .95f, 3.5f, -.05f, .22f, 2, .5f, stone, round: 2);
                }
                heads.Add(head);
            }
            s.Rod(heads[0], 0, 5.75f, 0, 1.7f, .75f, Palette.Terracotta);
            var shy = s.B.Root.AddComponent<Shy>();
            var data = new UnityEditor.SerializedObject(shy);
            ContentBuilder.Fill(data.FindProperty("heads"), heads.ToArray());
            data.ApplyModifiedPropertiesWithoutUndo();
            // The guide has not noticed either.
            Doll guide = s.Person(s.At(.4f, 25.5f), Palette.ToyOrange, 2, hat: Palette.Cream, skin: 3);
            s.Act(guide.Arms[1]).To(3, turn: V(0, 0, 0)).To(.5f, turn: V(0, 0, 115)).Wait(2.4f).To(.5f, turn: V(0)).Wait(2);
            s.Act(guide.Head).Swing(turn: V(0, 16, 0), rate: .25f);
            for (int i = 0; i < 3; i++) { Doll visitor = s.Person(s.At(.56f + i * .07f, 25 + i % 2), Palette.Clothes[i * 2 + 2], 1.9f, skin: i * 3); visitor.Root.localRotation = Quaternion.Euler(0, 75, 0); s.Act(visitor.Head, i).To(3, turn: V(0)).To(.4f, turn: V(0, 0, 9)).Wait(2).To(.4f, turn: V(0)); }
            s.Clouds(Palette.Cloud, 110, (.3f, 16, 1.2f), (.8f, 18, 1));
        });

        // Third, in a field of one.
        public static GameObject UlaanBarter(AirportDefinition a) => Make("Ulaan-Barter", a, new Look
        {
            Place = Place.Panorama, Pane = Pane.Window, Wall = Wall.Dado, Board = Board.Hanging, Walls = Palette.Ice, Second = Palette.RoyalBlue, Floor = Palette.Timber, Frame = Palette.ToyOrange,
            Sky = Palette.OutbackSky, Ground = Palette.Savanna, Name = Palette.RoyalBlue, Ink = Palette.ConsoleYellow, Way = "Gallop »", Notice = "Park your\nhorse in\nzone B", NoticeBoard = Palette.ToyOrange
        }, s =>
        {
            s.Hill(.2f, 88, 90, 6, Palette.Tundra);
            s.Hill(.85f, 84, 70, 4.6f, Palette.Ochre);
            for (int i = 0; i < 3; i++)
            {
                Transform camp = s.At(.3f + i * .17f, 66 + i % 2 * 6, name: "Camp");
                s.Rod(camp, 0, .8f, 0, 4, 1.6f, Palette.Cloud);
                s.Cone(camp, 0, 1.6f, 0, 4.4f, 1.3f, Palette.Cloud, top: .2f);
            }
            s.Strip(27, 40, Palette.Road, .05f);
            for (int i = 0; i < 10; i++) s.Box(s.At(-.04f + i * .12f, 33.5f), 0, .07f, 0, 1.8f, .04f, .3f, Palette.Paper);
            const float loop = 14;
            float Way(float part, float z) => s.X(part, z) - s.X(-.3f, z);
            Transform plane = s.At(-.3f, 37, name: "Aircraft");
            Vehicle hull = s.Plane(plane, 7.5f, Palette.ToyOrange, "MONGOLIAN SCARELINES");
            s.Act(plane).To(8.4f, move: V(Way(.82f, 37), 0, 0), ease: Ease.Steady).To(3, move: V(Way(1.4f, 37), 1.4f, 0), turn: V(0, 0, 8), ease: Ease.Steady).Until(loop);
            s.Act(hull.Body).Swing(move: V(0, .05f, 0), rate: 4);
            Transform track = s.At(-.3f, 32, name: "Horse");
            Creature horse = s.Animal(track, new Scenery.Shape { Long = 2.3f, Round = .95f, Legs = 1.15f, Neck = 1.1f, NeckAngle = 48, Skull = .52f, Snout = .6f, Ears = .28f, EarAngle = 15, Tail = 1, TailAngle = -40, TailThick = .2f, Fur = Palette.Coffee, Belly = Palette.Coffee, Face = Palette.Coffee });
            s.Trot(horse, 2.8f, 42);
            s.Act(horse.Body).Swing(move: V(0, .16f, 0), turn: V(0, 0, 4), rate: 2.8f);
            Doll rider = s.Person(s.Joint(horse.Body, -.1f, -.1f, 0), Palette.RoyalBlue, 1.8f, hat: Palette.Tulip, skin: 3);
            rider.Root.localRotation = Quaternion.Euler(0, -90, 0);
            foreach (int i in new[] { 0, 1 }) rider.Legs[i].localRotation = Quaternion.Euler(20, 0, i == 0 ? -38 : 38);
            s.Act(rider.Arms[1]).From(turn: V(0, 0, 160)).Wait(2).Swing(turn: V(30, 0, 20), rate: 1.6f);
            s.Act(rider.Head).Until(6.3f).To(.3f, turn: V(0, -70, 0)).Until(8).To(.3f, turn: V(0, 60, 0)).Until(9.6f).To(.3f, turn: V(0)).Until(loop);
            s.Act(track).Until(2).To(7.6f, move: V(Way(1.35f, 32), 0, 0), ease: Ease.Steady).Until(loop);
            // Nobody was told where the tent was going.
            Transform run = s.At(-.3f, 28, name: "Tent"), tent = s.Joint(run, 0, .7f, 0, "Tent");
            s.Rod(tent, 0, .95f, 0, 3.7f, 1.9f, Palette.Cream);
            s.Rod(tent, 0, .5f, 0, 3.78f, .18f, Palette.ToyOrange);
            s.Rod(tent, 0, 1.5f, 0, 3.78f, .18f, Palette.RoyalBlue);
            s.Cone(tent, 0, 1.9f, 0, 4.1f, 1.3f, Palette.Cloud, top: .22f);
            s.Rod(tent, .2f, 3.35f, 0, .28f, .9f, Palette.Gunmetal);
            s.Box(tent, .3f, .85f, -1.84f, .95f, 1.45f, .12f, Palette.ToyOrange, round: 1);
            for (int i = 0; i < 6; i++) { Transform foot = s.Joint(run, -1.25f + i % 3 * 1.25f, .85f, i / 3 * 1.4f - .9f, "Foot"); s.Rod(foot, 0, -.4f, 0, .24f, .8f, Palette.SkinTones[3]); s.Box(foot, .12f, -.77f, 0, .5f, .2f, .3f, Palette.Wood, round: 1); s.Act(foot).Swing(turn: V(0, 0, 46), rate: 3.4f, phase: i * .29f); }
            s.Act(tent).Swing(move: V(0, .2f, 0), turn: V(0, 0, 4), rate: 3.4f);
            s.Act(run).Until(5.4f).To(5, move: V(Way(1.35f, 28), 0, 0), ease: Ease.Steady).Until(loop);
            for (int i = 0; i < 4; i++) s.Act(s.Ball(run, -2, .2f, 0, .6f, Palette.Sand, 0).transform, i * .15f).To(.6f, move: V(-1.8f, .5f, 0), size: V(1.8f)).To(0, size: V(.001f));
            s.Clouds(Palette.Cloud, 60, (.25f, 15, 1.3f), (.7f, 17, 1.1f));
        });

        // The captain has asked for a moment. So has the co-pilot. So has the wind.
        public static GameObject SaintElsewhere(AirportDefinition a) => Make("Saint Elsewhere", a, new Look
        {
            Place = Place.TvOverMachine, Pane = Pane.Porthole, Wall = Wall.Band, Board = Board.Letters, Walls = Palette.Smog, Second = Palette.DeepSea, Floor = Palette.Mud, Frame = Palette.DeepSea,
            Sky = Palette.Koala, Ground = Palette.DeepSea, Name = Palette.DeepSea, Ink = Palette.Paper, Way = "Hold on »", Notice = "Hats are left at your own risk", NoticeBoard = Palette.Paper, NoticeInk = Palette.DeepSea
        }, s =>
        {
            for (int i = 0; i < 9; i++) { Transform wave = s.At(-.05f + i * .14f, 62 + i % 3 * 7); s.Ball(wave, 0, 0, 0, V(7, .7f, 2), Palette.Sea); s.Act(wave, i * .4f).Swing(move: V(.8f, .25f, 0), rate: .3f); }
            Transform island = s.At(.62f, 40, name: "Island");
            s.Cone(island, 0, 0, 0, 24, 2.2f, Palette.Basalt, top: .86f).transform.localScale = V(26, 2.2f, 15);
            s.Box(island, 0, 2.2f, 0, 22, .14f, 11, Palette.Leaves, round: 2);
            s.Box(island, -.5f, 2.3f, -1.5f, 20, .08f, 3.6f, Palette.Road);
            for (int i = 0; i < 7; i++) s.Box(island, -8.6f + i * 2.8f, 2.36f, -1.5f, 1.4f, .04f, .28f, Palette.Paper);
            s.ControlTower(s.Joint(island, 6.6f, 2.2f, 2.6f), 3.6f, Palette.Cream);
            const float loop = 18;
            Transform sock = s.Joint(island, -5.6f, 2.2f, -4, "Windsock");
            s.Rod(sock, 0, 1.3f, 0, .1f, 2.6f, Palette.Paper);
            Transform cloth = s.Joint(sock, 0, 2.5f, 0, "Sock");
            for (int i = 0; i < 5; i++) s.Cone(cloth, i * .42f, 0, 0, .62f - i * .07f, .44f, i % 2 == 0 ? Palette.ToyOrange : Palette.Paper, V(0, 0, -90), .88f);
            s.Act(cloth).To(4, turn: V(0, 0, -8)).To(.3f, turn: V(0, 170, 0)).To(4, turn: V(0, 180, 10)).To(.3f, turn: V(0, 90, 30)).To(3, turn: V(0, 80, 70)).To(.3f, turn: V(0)).Until(loop).Swing(turn: V(0, 12, 9), rate: 3);
            // Forwards, then sideways, then the other way.
            Transform plane = s.Joint(island, -18, 8.2f, -1.5f, "Aircraft");
            s.Act(plane).To(3, move: V(11, -2.6f, 0), turn: V(0, 0, -5), ease: Ease.Landing).To(1.1f, move: V(12.5f, -3.6f, 0), turn: V(28, 0, 6)).To(1.2f, move: V(14.5f, -2.2f, 1), turn: V(-20, 88, 0)).To(2, move: V(19, -4.1f, 0), turn: V(14, 94, 0), ease: Ease.Steady).To(.4f, move: V(20, -4.6f, 0), turn: V(0, 90, 4)).To(.8f, move: V(20.6f, -1.8f, 0), turn: V(-10, 120, 18), ease: Ease.Landing)
                .To(1.4f, move: V(18, -2.4f, 0), turn: V(8, 10, 10)).To(3, move: V(9, -4, 0), turn: V(-6, 0, 7), ease: Ease.Steady).To(.5f, move: V(7.6f, -5.55f, 0), turn: V(0, 0, 0), ease: Ease.Falling).To(1.2f, move: V(6, -5.55f, 0), ease: Ease.Landing).Until(16.4f).To(1.4f, move: V(-4, 1, 0), turn: V(0, 0, 14), ease: Ease.Falling).To(0, move: V(0)).Until(loop);
            Vehicle jet = s.Plane(plane, 6, Palette.DeepSea, "SAINT AIR");
            s.Act(jet.Body).Swing(turn: V(7, 3, 3), rate: .9f);
            Doll marshal = s.Person(s.Joint(island, 1.2f, 2.3f, -4.6f), Palette.ToyOrange, 2, true, skin: 4);
            s.Act(marshal.Root).From(turn: V(0, 0, 14)).Wait(3).To(.3f, turn: V(0, 0, 20)).To(3, turn: V(0, 0, 12)).Until(8).To(.4f, turn: V(0, 0, -16)).Until(14).To(.4f, turn: V(0, 0, 14)).Until(loop).Swing(turn: V(0, 0, 3), rate: 2);
            foreach (int i in new[] { 0, 1 }) s.Act(marshal.Arms[i]).From(turn: V(0, 0, i == 0 ? -90 : 90)).Until(4).To(.4f, turn: V(0, 0, i == 0 ? -160 : 20)).Until(8).To(.4f, turn: V(0, 0, i == 0 ? -20 : 160)).Until(12).To(.5f, turn: V(0, 0, i == 0 ? -140 : 140)).Until(16).To(.5f, turn: V(0, 0, i == 0 ? -90 : 90)).Until(loop);
            Transform hat = s.Joint(island, 1.2f, 4.5f, -4.6f, "Hat");
            s.Rod(hat, 0, 0, 0, .8f, .07f, Palette.Shadow);
            s.Rod(hat, 0, .18f, 0, .45f, .35f, Palette.Shadow);
            s.Act(hat).Until(4).To(3.4f, move: V(13, 2.6f, 0), turn: V(0, 400, 900), ease: Ease.Falling).To(0, size: V(.001f), move: V(0), turn: V(0)).Until(17).To(.2f, size: V(1)).Until(loop);
            foreach (int i in new[] { 0, 1, 2 }) { Transform tree = s.Joint(island, 3 + i * 2.2f, 2.2f, 3.8f, "Tree"); s.Pole(tree, V(0, 0, 0), V(.7f, 1.7f, 0), .18f, Palette.Wood); s.Ball(tree, 1.3f, 1.9f, 0, V(2, .8f, 1.3f), Palette.Turtle, V(0, 0, 10)); s.Act(tree).Swing(turn: V(0, 0, 5), rate: 1.4f, phase: i * .2f); }
            s.Clouds(Palette.Smog, 12, (.1f, 17, 1.3f), (.5f, 20, 1.2f), (.8f, 16, 1));
        });
    }
}
