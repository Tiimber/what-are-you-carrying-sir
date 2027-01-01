using System.Linq;
using UnityEngine;
using Wayc.Game;
using static Wayc.EditorTools.Scenery;

namespace Wayc.EditorTools
{
    /// <summary>Airports 43 to 50.</summary>
    internal static partial class Halls
    {
        // Four thousand light years, and then twenty minutes of this.
        public static GameObject Roswell(AirportDefinition a) => Make("Roswell", a, new Look
        {
            Place = Place.RightOfMachine, Pane = Pane.Porthole, Wall = Wall.Stripes, Board = Board.Lit, Walls = Palette.Gunmetal, Second = Palette.Monster, Floor = Palette.Concrete, Frame = Palette.Steel,
            Sky = Palette.NightSky, Ground = Palette.Outback, Name = Palette.LiquidLamp, Ink = Palette.LiquidLamp, Way = "« Classified", Notice = "You did not see this notice", NoticeBoard = Palette.Monster
        }, s =>
        {
            for (int i = 0; i < 46; i++) s.Ball(s.Sky(Mathf.Repeat(i * .618f, 1), .42f + Mathf.Repeat(i * .379f, .6f), 88), 0, 0, 0, .15f + i % 3 * .08f, Palette.Paper, glow: 1.6f);
            s.Box(s.At(.15f, 84), 0, 2.6f, 0, 12, 5.2f, 6, Palette.Terracotta, round: 1);
            s.Box(s.At(.9f, 86), 0, 2, 0, 16, 4, 6, Palette.Terracotta, round: 1);
            s.Strip(28, 44, Palette.Road, .05f);
            const float z = 35, loop = 20;
            float X(int i) => s.X(.25f + i * .17f, z);
            for (int i = 0; i < 6; i++) s.Box(null, (X(i) + X(i - 1)) / 2, Ground + .08f, z, .16f, .05f, 6, Palette.Paper);
            Color[] paint = { Palette.Denim, Palette.Mustard, Palette.Tulip, Palette.Cream, Palette.ClubGreen };
            Vehicle unlucky = null;
            for (int i = 0; i < 5; i++)
            {
                Transform place = s.B.Pivot("Parked", V(X(i), Ground, z + .5f));
                Vehicle car = s.Car(place, paint[i], 2.9f, i == 2);
                if (i == 3) unlucky = car;
            }
            s.Sign(s.At(.16f, 31), "P\nEarth permits only", 0, 3.4f, 0, 2.8f, 1.6f, Palette.RoyalBlue, Palette.Paper, 2.6f);
            Transform saucer = s.B.Pivot("Saucer", V(X(0) - 9, Ground + 5.6f, z)), hull = s.Joint(saucer, 0, 0, 0, "Hull");
            s.Ball(hull, 0, 0, 0, V(5.4f, 1, 5.4f), Palette.Steel, default, .8f);
            s.Rod(hull, 0, -.05f, 0, 5.6f, .14f, Palette.Gunmetal);
            s.Dome(hull, 0, .32f, 0, V(2.5f, .5f, 2.5f), Palette.Aqua, default, .9f);
            s.Ball(hull, 0, -.5f, 0, V(1.8f, .4f, 1.8f), Palette.LiquidLamp, default, .4f, 1.6f);
            for (int i = 0; i < 12; i++) s.Ball(hull, Mathf.Cos(i * .524f) * 2.35f, -.12f, Mathf.Sin(i * .524f) * 2.35f, .3f, i % 2 == 0 ? Palette.Banana : Palette.NeonPink, glow: 1.8f);
            s.Turning(hull, .25f, V(0, 1, 0));
            Transform pilot = s.Joint(saucer, 0, .6f, -.3f, "Pilot");
            s.Ball(pilot, 0, .65f, 0, V(.95f, 1.05f, .8f), Palette.Monster);
            s.Ball(pilot, 0, 0, 0, V(.5f, .6f, .4f), Palette.Lettuce);
            foreach (int side in new[] { -1, 1 }) s.Ball(pilot, side * .2f, .66f, -.34f, V(.3f, .4f, .14f), Palette.Shadow, V(0, 0, side * 28), .8f);
            s.Act(pilot).To(2, turn: V(0, 35, 0)).To(1.2f, turn: V(0, -35, 0)).To(1.8f, turn: V(0, 35, 12)).To(1, turn: V(0)).Until(10).To(.2f, turn: V(0, 0, 10)).To(.2f, turn: V(0, 0, -10)).To(.3f, turn: V(0)).Until(loop);
            Vector3 P3(int i, float y) => V(X(i) - X(0) + 9, y, 0);
            // Taken. Taken. Too small. Then a bit of force.
            s.Act(saucer).To(2.2f, move: P3(0, -1.4f)).Wait(.6f).To(1.4f, move: P3(1, -1.2f)).Wait(.6f).To(1.5f, move: P3(2, -1.4f)).Wait(.5f).To(1.3f, move: P3(4, -1)).Wait(.7f).To(1.2f, move: P3(3, 0)).Until(14.6f).To(1.4f, move: P3(3, -4.7f), ease: Ease.Landing).Until(18.3f).To(.5f, move: P3(3, 0)).To(1, move: P3(9, 7), ease: Ease.Falling).Until(loop).Swing(move: V(0, .1f, 0), turn: V(0, 0, 3), rate: .6f);
            Transform beam = s.B.Pivot("Beam", V(X(3), Ground, z));
            s.Cone(beam, 0, 0, 0, 3.6f, 5.2f, Palette.PaleMint, top: .4f).transform.localScale = V(1.8f, 5.2f, 1.8f);
            s.Act(beam).From(size: V(.001f)).Until(11).To(.2f, size: V(1)).Until(13).To(.15f, size: V(.001f)).Until(loop);
            s.Act(unlucky.Root).Until(11.2f).To(1.3f, move: V(0, 2.6f, 0), turn: V(0, 100, 10)).To(.5f, move: V(0, 3, 0), turn: V(0, 180, 0)).To(1.2f, move: V(2, 2.2f, 9), turn: V(0, 540, 300), ease: Ease.Steady, hop: 4).To(0, size: V(.001f)).Until(18.8f).To(0, move: V(0), turn: V(0)).To(.5f, size: V(1), ease: Ease.Bouncy).Until(loop);
            Doll warden = s.Person(s.At(1.1f, 28.5f), Palette.PoliceUniform, 2.2f, hat: Palette.Shadow, skin: 1);
            warden.Root.localRotation = Quaternion.Euler(0, 90, 0);
            float reach = X(3) - s.X(1.1f, 28.5f) + 1.6f;
            Cue round = s.Act(warden.Root).From(swing: 0).Until(14.4f).To(0, swing: 1).To(1.7f, move: V(reach, 0, 0), ease: Ease.Steady).To(.1f, swing: 0).To(.3f, turn: V(0, 60, 0)).Until(18.2f).To(.2f, turn: V(0, 180, 0), swing: 1).To(1.4f, move: V(0), ease: Ease.Steady).To(0, turn: V(0)).Until(loop);
            s.Walk(warden, 2, round);
            Transform ticket = s.Joint(saucer, .6f, .25f, -2.6f, "Ticket");
            s.Box(ticket, 0, 0, 0, .75f, .5f, .05f, Palette.Banana, V(0, 0, 8));
            s.Act(ticket).From(size: V(.001f)).Until(16.9f).To(.15f, size: V(1.4f)).Until(19.6f).To(.1f, size: V(.001f)).Until(loop);
            s.Cactus(.96f, 27, 3.4f);
        });

        // One more. And one more. And that one.
        public static GameObject Bangkok(AirportDefinition a) => Make("Bangkok", a, new Look
        {
            Place = Place.UnderName, Pane = Pane.Arch, Wall = Wall.Arches, Board = Board.Framed, Walls = Palette.Lavender, Second = Palette.Mustard, Floor = Palette.Plum, Tiles = Palette.Lavender, Frame = Palette.Mustard,
            Sky = Palette.Dawn, Ground = Palette.Concrete, Name = Palette.Plum, Ink = Palette.Banana, Way = "« Souvenirs", Notice = "It will fit. It always fits", NoticeBoard = Palette.Tulip, NoticeInk = Palette.Paper
        }, s =>
        {
            for (int i = 0; i < 3; i++)
            {
                Transform temple = s.At(.24f + i * .36f, 70 + i % 2 * 6, name: "Temple");
                s.Box(temple, 0, 1.2f, 0, 8, 2.4f, 5, Palette.Cream);
                for (int k = 0; k < 3; k++) s.Cutout(temple, 0, 2.4f + k * .9f, 1 - k, 4, k % 2 == 0 ? Palette.ToyOrange : Palette.Leaves, P(-4.6f + k * .9f, 0), P(4.6f - k * .9f, 0), P(0, 3.4f - k * .3f));
                s.Cone(temple, 6.4f, 0, 0, 4, 3.4f, Palette.Mustard, top: .5f, shine: .6f);
                s.Cone(temple, 6.4f, 3.4f, 0, 2, 6, Palette.Mustard, shine: .6f);
            }
            s.Strip(25, 38, Palette.Road, .05f);
            const float loop = 18, z = 31;
            Transform at = s.At(.58f, z, name: "Tuk-tuk"), tuk = s.Joint(at, -1.15f, .42f, 0, "On its back wheels");
            // Everything hangs on the back axle, which is where it ends.
            Transform body = s.Joint(tuk, 1.15f, -.42f, 0, "Body");
            s.Box(body, 0, .85f, 0, 3.4f, .7f, 1.9f, Palette.Tulip, round: 1, shine: .5f);
            s.Box(body, 1.5f, 1.15f, 0, .6f, 1.2f, 1.3f, Palette.Tulip, round: 2, shine: .5f);
            s.Box(body, -1, 1.5f, 0, 1.3f, .7f, 1.8f, Palette.Indigo, round: 1);
            foreach (int side in new[] { -1, 1 }) { s.Rod(body, 1.1f, 1.95f, side * .8f, .09f, 1.7f, Palette.Steel); s.Rod(body, -1.6f, 1.95f, side * .8f, .09f, 1.7f, Palette.Steel); }
            s.Box(body, -.25f, 2.85f, 0, 3.4f, .2f, 2.1f, Palette.ConsoleYellow, round: 1);
            s.Ball(body, 1.82f, 1.3f, 0, V(.16f, .4f, .4f), Palette.BananaFlesh, glow: 1);
            s.Text(body, "TUK IT IN", -.3f, .87f, -.98f, 2.4f, .5f, Palette.Banana);
            s.Wheel(body, 1.45f, .42f, 0, .84f);
            foreach (int side in new[] { -1, 1 }) s.Wheel(tuk, 0, 0, side * .85f, .84f);
            Doll driver = s.Person(s.Joint(body, .55f, .9f, 0), Palette.Lagoon, 1.7f, skin: 3, hair: Palette.Shadow);
            driver.Root.localRotation = Quaternion.Euler(0, -90, 0);
            s.Act(driver.Root).Until(12).To(.3f, move: V(.2f, .3f, 0)).Until(16).To(.4f, move: V(0)).Until(loop);
            foreach (int i in new[] { 0, 1 }) { driver.Legs[i].localRotation = Quaternion.Euler(70, 0, 0); s.Act(driver.Arms[i]).From(turn: V(70, 0, 0)).Until(11.9f).To(.3f, turn: V(165, 0, 0)).Until(16).To(.4f, turn: V(70, 0, 0)).Until(loop); }
            s.Act(tuk).Until(7.4f).To(.25f, turn: V(0, 0, 7)).To(.7f, turn: V(0), ease: Ease.Bouncy).Until(9.5f).To(.3f, turn: V(0, 0, 14)).To(.9f, turn: V(0, 0, 2), ease: Ease.Bouncy).Until(11.8f).To(.6f, turn: V(0, 0, 58), ease: Ease.Falling).To(.8f, turn: V(0, 0, 52), ease: Ease.Bouncy).Until(16.2f).To(.8f, turn: V(0), ease: Ease.Bouncy).Until(loop);
            float thrower = s.X(.3f, 29) - s.X(.58f, z);
            for (int i = 0; i < 9; i++)
            {
                float there = 1.1f + i * 1.22f;
                Vector3 place = V(-1.15f + i % 2 * .35f - i / 6 * .2f, 3.1f + i * .5f, (i % 3 - 1) * .2f);
                Transform load = s.Joint(body, place.x, place.y, place.z, "Souvenir"), thing = s.Joint(load, 0, 0, 0, "Thing");
                if (i % 4 == 3) { s.Ball(thing, 0, .25f, 0, V(1.5f, .6f, .9f), Palette.Mustard, default, .7f); s.Ball(thing, .75f, .5f, 0, .6f, Palette.Mustard, .7f); }
                else s.Box(thing, 0, .24f, 0, 1.7f - i % 3 * .3f, .5f, 1.3f, Palette.Clothes[i * 2 % 9], V(0, i * 13 % 20 - 10, 0), 1);
                s.Act(load).From(move: V(thrower - place.x + .8f, 1.6f - place.y, -1.6f), size: V(.001f)).Until(there).To(0, size: V(1)).To(.6f, move: V(0), ease: Ease.Steady, hop: 2).To(.1f, size: V(1.1f, .8f, 1.1f)).To(.2f, size: V(1)).Until(16.4f + i * .05f).To(.4f, size: V(.001f)).Until(loop);
            }
            Doll helper = s.Person(s.At(.3f, 29), Palette.ToyOrange, 2.1f, hat: Palette.Bamboo, skin: 3);
            helper.Root.localRotation = Quaternion.Euler(0, -75, 0);
            foreach (Transform arm in helper.Arms)
            {
                Cue toss = s.Act(arm).From(turn: V(45, 0, 0));
                for (int i = 0; i < 9; i++) toss.Until(.9f + i * 1.22f).To(.2f, turn: V(150, 0, 0), ease: Ease.Landing).To(.4f, turn: V(45, 0, 0));
                toss.Until(12.2f).To(.3f, turn: V(0)).Until(loop);
            }
            s.Act(helper.Head).Until(12.2f).To(.5f, turn: V(-25, 0, 12)).Until(16).To(.5f, turn: V(0)).Until(loop);
            Doll owner = s.Person(s.At(.85f, 27), Palette.NeonPink, 2, hat: Palette.Cream, skin: 0);
            owner.Root.localRotation = Quaternion.Euler(0, 50, 0);
            s.Act(owner.Arms[0]).To(1.2f, turn: V(0, 0, -95)).To(1.2f, turn: V(0, 0, -30));
            s.Palm(.94f, 42, 6);
        }, s => Lanterns(s, Palette.Tulip, -6, 19));

        // Opening 2012. 2013. 2017. Soon.
        public static GameObject Berlin(AirportDefinition a) => Make("Berlin", a, new Look
        {
            Place = Place.LeftOfMachine, Pane = Pane.Window, Wall = Wall.Bricks, Board = Board.Hanging, Walls = Palette.Concrete, Second = Palette.Smog, Floor = Palette.Gunmetal, Frame = Palette.SodaRed,
            Sky = Palette.Ice, Ground = Palette.Mud, Name = Palette.SodaRed, Ink = Palette.Paper, Way = "« Detour", Notice = "Wet paint (since 2011)", NoticeBoard = Palette.SafetyYellow
        }, s =>
        {
            Transform tv = s.At(.14f, 78, name: "Tower");
            s.Cone(tv, 0, 0, 0, 1.8f, 9, Palette.Concrete, top: .5f);
            s.Ball(tv, 0, 9.6f, 0, 3, Palette.Steel, .8f);
            s.Cone(tv, 0, 10.8f, 0, .5f, 5, Palette.SodaRed);
            for (int i = 0; i < 9; i++) s.Block(-.02f + i * .13f, 70, 4.6f, 3 + i * 5 % 4 * .6f, i % 2 == 0 ? Palette.WallStripe : Palette.Cream, panes: true, floors: 3);
            const float z = 37, loop = 16;
            Transform hall = s.At(.54f, z, name: "Terminal");
            s.Box(hall, 0, .15f, 0, 15, .3f, 5, Palette.Concrete);
            s.Box(hall, 0, 2, 1.6f, 14, 3.6f, .4f, Palette.Smog);
            for (int i = 0; i < 8; i++) s.Rod(hall, -6.5f + i * 1.86f, 2, -1.9f, .22f, 3.5f, Palette.Steel);
            string[] letters = { "O", "P", "E", "N", " ", "S", "O", "O", "N" };
            for (int i = 0; i < 9; i++)
            {
                if (letters[i] == " ") continue;
                Transform letter = s.Joint(hall, -4.4f + i * 1.1f, 4.8f, -2.2f, "Letter");
                s.Text(letter, letters[i], 0, 0, 0, 1.5f, 1.7f, Palette.SodaRed);
                if (i == 2 || i == 6) s.Act(letter).Until(i == 2 ? 3.2f : 11.2f).To(.3f, turn: V(0, 0, -50)).To(.5f, turn: V(0, 0, -40), ease: Ease.Bouncy).Until(i == 2 ? 9 : 15).To(.5f, turn: V(0)).Until(loop);
            }
            // Eight pieces of roof and wall. Seven are in place, and it is never the same seven.
            for (int i = 0; i < 8; i++)
            {
                Transform panel = s.Joint(hall, -6.1f + i * 1.75f, 0, 0, "Panel");
                bool roof = i % 2 == 0;
                Transform piece = s.Joint(panel, 0, roof ? 3.95f : 1.9f, roof ? -.3f : -2.1f, "Piece");
                if (roof) s.Box(piece, .87f, 0, 0, 3.4f, .25f, 4.6f, Palette.Gunmetal);
                else { s.Box(piece, 0, 0, 0, 1.68f, 3.2f, .14f, Palette.Aqua, shine: .8f); s.Box(piece, 0, 0, -.08f, 1.68f, .1f, .05f, Palette.Steel); }
                float fall = i * 2 + .3f, back = (i * 2 + 3.6f) % 16;
                Cue life = s.Act(piece);
                float drop = roof ? 3.7f : 1.7f;
                void Fall() => life.Until(fall).To(.15f, turn: V(-12, 0, 8)).To(.6f, move: V(0, -drop, -2.4f), turn: V(-95, 0, 12), ease: Ease.Falling).To(.5f).To(.3f, size: V(.001f)).To(0, move: V(0, 5, -1), turn: V(0));
                void Rise() => life.Until(back).To(.1f, size: V(1)).To(1.2f, move: V(0), ease: Ease.Landing);
                if (fall < back) { Fall(); Rise(); }
                else { life.From(move: V(0, 5, -1), size: V(.001f)); Rise(); Fall(); }
                life.Until(loop);
            }
            Transform crane = s.Joint(hall, 8.2f, 0, 1.5f, "Crane");
            s.Box(crane, 0, 3.9f, 0, .5f, 7.8f, .5f, Palette.ConsoleYellow);
            Transform jib = s.Joint(crane, 0, 7.8f, 0, "Arm");
            s.Box(jib, -3.4f, 0, 0, 9.4f, .35f, .35f, Palette.ConsoleYellow);
            s.Box(jib, 1.1f, -.3f, 0, .9f, .9f, .7f, Palette.Concrete);
            s.Rod(jib, -6, -1, 0, .05f, 2, Palette.Shadow);
            s.Act(jib).To(4, turn: V(0, 14, 0)).To(4, turn: V(0, -10, 0)).To(4, turn: V(0, 10, 0)).To(4, turn: V(0));
            Transform years = s.At(.13f, 29, name: "Board");
            s.Box(years, 0, 2, 0, 3, 3.2f, .15f, Palette.Paper);
            foreach (int side in new[] { -1, 1 }) s.Rod(years, side * 1.1f, .3f, .1f, .14f, 1.2f, Palette.Timber);
            s.Text(years, "GRAND OPENING", 0, 3.2f, -.1f, 2.7f, .5f, Palette.Shadow);
            for (int i = 0; i < 4; i++) { s.Text(years, new[] { "2011", "2012", "2017", "soon" }[i], 0, 2.65f - i * .5f, -.1f, 1.6f, .5f, Palette.Shadow); if (i < 3) s.Box(years, 0, 2.63f - i * .5f, -.12f, 1.4f, .07f, .03f, Palette.SodaRed, V(0, 0, 4 - i * 3)); }
            for (int i = 0; i < 3; i++)
            {
                Doll worker = s.Person(s.At(.36f + i * .2f, 27 + i % 2 * 1.4f), Palette.Denim, 2, true, Palette.ConsoleYellow, i * 2);
                worker.Root.localRotation = Quaternion.Euler(0, 150 - i * 20, 0);
                s.Act(worker.Head, i * 2).To(1.2f, turn: V(0)).To(.3f, turn: V(-20, 0, 0)).To(.8f, turn: V(14, 0, 0)).To(.5f, turn: V(0)).To(1.2f);
                if (i == 1) s.Act(worker.Arms[1]).From(turn: V(95, 0, 0)).Wait(loop).Swing(turn: V(20, 0, 0), rate: .25f);
            }
        });

        // Passengers are kindly asked to breathe one at a time.
        public static GameObject ElTooAlto(AirportDefinition a) => Make("El Too Alto", a, new Look
        {
            Place = Place.TvOnWall, Pane = Pane.Porthole, Wall = Wall.Checks, Board = Board.Framed, Walls = Palette.Sakura, Second = Palette.Indigo, Floor = Palette.Lavender, Tiles = Palette.Cream, Frame = Palette.Tulip,
            Sky = Palette.RoyalBlue, Ground = Palette.Cloud, Name = Palette.Tulip, Ink = Palette.Banana, Way = "Down »", Notice = "Oxygen: exact change only", NoticeBoard = Palette.Aqua
        }, s =>
        {
            for (int i = 0; i < 12; i++) s.Ball(s.Sky(.05f + Mathf.Repeat(i * .618f, 1), .78f + Mathf.Repeat(i * .379f, .2f), 90), 0, 0, 0, .2f, Palette.Paper, glow: 1.4f);
            s.Ball(s.Sky(.86f, .82f, 90), 0, 0, 0, 3, Palette.BananaFlesh, glow: 1.5f);
            s.Mountain(.15f, 84, 34, 9, Palette.Basalt, Palette.Paper);
            s.Mountain(.6f, 88, 30, 11, Palette.Basalt, Palette.Paper);
            s.Mountain(.97f, 78, 30, 7, Palette.Koala, Palette.Paper);
            // The ground is a long way down. This is the top of the weather.
            for (int i = 0; i < 26; i++)
            {
                float z = 30 + i % 6 * 9, size = 1 + i % 4 * .3f;
                Transform puff = s.At(-.35f + i % 7 * .1f, z, .2f, "Cloud");
                for (int k = 0; k < 3; k++) s.Ball(puff, (k - 1) * 2.1f * size, k % 2 * .5f, 0, V(4 * size, 1.9f * size, 2.6f * size), Palette.Paper, default, 0, .12f);
                s.Act(puff, i * 2.1f).To(54, move: V(s.X(1.5f, z) - s.X(-.35f, z), 0, 0), ease: Ease.Steady).Swing(move: V(0, .15f, 0), rate: .2f);
            }
            Transform rock = s.At(.56f, 32, name: "Rock");
            s.Cone(rock, 0, 0, 0, 7, 2.9f, Palette.Basalt, top: .42f);
            s.Box(rock, 0, 2.9f, 0, 2.7f, .25f, 2, Palette.Koala, round: 2);
            const float loop = 11;
            Transform bird = s.Joint(rock, 0, 3, 0, "Condor"), body = s.Joint(bird, 0, 1.2f, 0, "Body");
            s.Ball(body, 0, .25f, 0, V(1.5f, 2.1f, 1.3f), Palette.Shadow);
            s.Ball(body, 0, 1.2f, 0, V(1.25f, .55f, 1.15f), Palette.Paper);
            foreach (int side in new[] { -1, 1 })
            {
                s.Rod(bird, side * .3f, .25f, -.1f, .14f, .6f, Palette.Concrete);
                Transform wing = s.Joint(body, side * .6f, .95f, 0, "Wing");
                s.Box(wing, side * 1.1f, -.15f, 0, 2.3f, .9f, .22f, Palette.Shadow, round: 2);
                s.Box(wing, side * 1.1f, .12f, -.06f, 2, .3f, .2f, Palette.Paper, round: 2);
                for (int k = 0; k < 4; k++) s.Box(wing, side * (2.35f + k * .05f), .1f - k * .2f, 0, .9f, .15f, .12f, Palette.Shadow, V(0, 0, side * (14 - k * 9)), 1);
                // Out for a stretch, two flaps, and that will do.
                s.Act(wing).From(turn: V(0, 0, side * -78)).Until(6).To(.6f, turn: V(0, 0, side * 8)).To(.3f, turn: V(0, 0, side * 35)).To(.3f, turn: V(0, 0, side * -25), ease: Ease.Falling).To(.4f, turn: V(0, 0, side * 30)).To(.4f, turn: V(0, 0, side * -25), ease: Ease.Falling).To(.8f, turn: V(0, 0, side * -78)).Until(loop);
            }
            Transform head = s.Joint(body, 0, 1.5f, -.15f, "Head");
            s.Rod(head, 0, .15f, 0, .35f, .6f, Palette.Dawn);
            s.Ball(head, 0, .6f, 0, V(.7f, .7f, .7f), Palette.Dawn);
            s.Ball(head, 0, .95f, -.05f, V(.18f, .4f, .4f), Palette.Terracotta);
            foreach (int side in new[] { -1, 1 }) { s.Ball(head, side * .2f, .7f, -.28f, .17f, Palette.Paper); s.Ball(head, side * .2f, .7f, -.36f, .09f, Palette.Shadow); s.Box(head, side * .2f, .81f, -.3f, .24f, .08f, .1f, Palette.Terracotta, V(0, 0, side * -12)); }
            s.Act(head).Until(3).To(.5f, turn: V(0, 45, 0)).Wait(.8f).To(.5f, turn: V(0)).Until(8.6f).To(.5f, turn: V(24, 0, 0)).Until(10.2f).To(.5f, turn: V(0)).Until(loop);
            Transform mask = s.Joint(head, 0, .48f, -.36f, "Mask");
            s.Cone(mask, 0, 0, 0, .62f, .45f, Palette.Aqua, V(-90, 0, 0), .5f, .6f);
            s.Ball(mask, 0, -.35f, -.25f, V(.35f, .5f, .25f), Palette.Paper);
            s.Act(mask).To(.9f, size: V(1.12f)).To(.9f, size: V(1)).To(.1f);
            Transform tank = s.Joint(rock, 1.5f, 3, -.3f, "Oxygen");
            s.Rod(tank, 0, .75f, 0, .6f, 1.5f, Palette.Leaves, shine: .6f);
            s.Dome(tank, 0, 1.48f, 0, V(.6f, .25f, .6f), Palette.Leaves);
            s.Rod(tank, 0, 1.75f, 0, .18f, .3f, Palette.Steel);
            s.Text(tank, "AIR", 0, .8f, -.33f, .6f, .4f, Palette.Paper);
            s.Pole(tank, V(0, 1.8f, 0), V(-.7f, 2.2f, -.4f), .07f, Palette.Paper);
            s.Pole(tank, V(-.7f, 2.2f, -.4f), V(-1.4f, 2.9f, -.35f), .07f, Palette.Paper);
            // The cable car goes down, which is also where everybody else is.
            Vector3 low = V(s.X(1.1f, 56), Ground + 1, 56), high = V(s.X(.05f, 66), Ground + 11, 66);
            s.Pole(null, low, high, .08f, Palette.Shadow);
            for (int i = 0; i < 2; i++)
            {
                Transform cabin = s.B.Pivot("Cabin", i == 0 ? low : high);
                s.Box(cabin, 0, -1.3f, 0, 2.2f, 1.6f, 1.4f, i == 0 ? Palette.Tulip : Palette.ConsoleYellow, round: 1);
                s.Box(cabin, 0, -1.15f, -.05f, 2.25f, .6f, 1.45f, Palette.TvPicture, round: 1);
                s.Rod(cabin, 0, -.25f, 0, .1f, .6f, Palette.Gunmetal);
                s.Act(cabin).To(20, move: i == 0 ? high - low : low - high, ease: Ease.Steady).To(20, move: V(0), ease: Ease.Steady).Swing(turn: V(0, 0, 3), rate: .3f);
            }
            Transform post = s.At(.83f, 27, name: "Sign");
            s.Sign(post, "SEA LEVEL\n4061 m down", 0, 3.1f, 0, 3, 1.4f, Palette.Banana, Palette.Shadow, 2.6f);
        }, s => Bunting(s, Palette.Tulip, Palette.Banana, Palette.Leaves));

        // The runway is there. Twice a day you can even see it.
        public static GameObject Maldives(AirportDefinition a) => Make("Maldives Below", a, new Look
        {
            Place = Place.Panorama, Pane = Pane.Cushion, Wall = Wall.Waves, Board = Board.Letters, Walls = Palette.Ice, Second = Palette.Lagoon, Floor = Palette.Aqua, Tiles = Palette.Ice, Frame = Palette.Paper,
            Sky = Palette.Aqua, Ground = Palette.Sand, Name = Palette.Lagoon, Ink = Palette.DeepSea, Way = "Snorkels »", Notice = "Mind the\nwet floor\n(all of it)", NoticeBoard = Palette.SafetyYellow
        }, s =>
        {
            const float loop = 16;
            s.Strip(26, 42, Palette.Road, .05f);
            for (int i = 0; i < 9; i++) s.Box(s.At(-.04f + i * .135f, 34), 0, .07f, 0, 2, .04f, .4f, Palette.Paper);
            // High tide.
            Transform sea = s.B.Pivot("Sea", V(20, Ground - 1.6f, 58));
            s.Box(sea, 0, 0, 0, 260, 3, 74, Palette.Lagoon, shine: .85f);
            s.Act(sea).To(3.4f, move: V(0, 1.3f, 0)).Until(11).To(3.4f, move: V(0)).Until(loop).Swing(move: V(0, .07f, 0), rate: .35f);
            for (int i = 0; i < 7; i++) { Transform foam = s.Joint(sea, 0, 1.52f, -36 + i * 7, "Foam"); s.Box(foam, -20 + i * 4, 0, 0, 7, .05f, .25f, Palette.Paper, round: 1); s.Box(foam, 12 - i * 3, 0, 2, 5, .05f, .2f, Palette.Paper, round: 1); s.Act(foam, i).Swing(move: V(2, 0, 0), rate: .12f); }
            for (int i = 0; i < 4; i++)
            {
                Transform hut = s.At(.3f + i * .2f, 62, name: "Hut");
                foreach (int x in new[] { -1, 1 }) foreach (int d in new[] { -1, 1 }) s.Rod(hut, x * 1.3f, 1, d * 1, .2f, 2, Palette.Timber);
                s.Box(hut, 0, 2, 0, 3.6f, .2f, 3, Palette.Timber);
                s.Box(hut, 0, 2.8f, 0, 2.8f, 1.5f, 2.2f, Palette.Cream);
                s.Cone(hut, 0, 3.4f, 0, 4.4f, 1.9f, Palette.Ochre, top: .1f);
            }
            s.Dome(s.At(.95f, 52), 0, -.3f, 0, V(16, 1.9f, 8), Palette.Sand);
            s.Palm(.9f, 50, 6.4f);
            s.Palm(.99f, 49, 5.4f, -.16f);
            Transform berth = s.At(.72f, 37, name: "Aircraft");
            Vehicle plane = s.Plane(berth, 8.5f, Palette.NeonPink, "GLUG AIR");
            s.Act(plane.Root).Until(1).To(2.6f, move: V(0, .8f, 0)).Until(11).To(3, move: V(0)).Until(loop).Swing(move: V(0, .07f, 0), turn: V(0, 0, 1.5f), rate: .35f);
            s.Rod(plane.Body, 3.1f, 1, 0, .22f, 1.9f, Palette.ToyOrange);
            s.Rod(plane.Body, 3.1f, 1.95f, 0, .28f, .35f, Palette.SodaRed);
            s.Hoop(plane.Body, -.8f, -.1f, -.6f, 1.5f, .3f, Palette.Tulip, V(0, 20, 0));
            // On duty as soon as the office floods.
            Transform duty = s.At(.38f, 28.5f, .9f, "Duty"), fish = s.Joint(duty, 0, 0, 0, "Fish");
            s.Ball(fish, 0, 1, 0, V(1.9f, 1.9f, 1), Palette.ToyOrange);
            s.Ball(fish, 0, .95f, 0, V(1.95f, 1.1f, 1.06f), Palette.SafetyYellow);
            foreach (float y in new[] { .72f, 1.16f }) s.Ball(fish, 0, y, 0, V(1.97f, .16f, 1.1f), Palette.Paper, default, .3f, .3f);
            s.Cone(fish, 0, 1.75f, 0, .9f, .9f, Palette.Terracotta).transform.localScale = V(.9f, .9f, .25f);
            s.Dome(fish, 0, 1.72f, -.05f, V(1, .5f, .9f), Palette.Paper);
            foreach (int side in new[] { -1, 1 })
            {
                s.Ball(fish, side * .42f, 1.5f, -.38f, .42f, Palette.Paper, .7f);
                s.Ball(fish, side * .4f, 1.5f, -.57f, .18f, Palette.Shadow, .7f);
                s.Ball(fish, side * .4f, -.1f, .1f, V(.6f, .75f, .2f), Palette.Terracotta, V(0, 0, side * 25));
                Transform fin = s.Joint(fish, side * .9f, .95f, -.1f, "Fin");
                s.Ball(fin, side * .4f, 0, 0, V(.95f, .5f, .18f), Palette.Terracotta);
                s.Rod(fin, side * .85f, .45f, 0, .16f, .9f, Palette.Tulip, glow: 1.3f);
                s.Act(fin).From(swing: 1).Until(5.6f).To(.4f, turn: V(0, 0, side * 60), swing: .3f).Until(7.6f).To(.4f, turn: V(0), swing: 1).Until(loop).Swing(turn: V(0, 0, side * 34), rate: 1.2f);
            }
            s.Ball(fish, 0, 1.08f, -.52f, V(.42f, .26f, .16f), Palette.Lips);
            s.Act(duty).From(move: V(-9, -2, 0)).Until(2.6f).To(1.8f, move: V(0), hop: 1).Until(11.3f).To(1.6f, move: V(9, -3.5f, 0), hop: 1.4f).Until(loop).Swing(move: V(0, .12f, 0), turn: V(0, 0, 4), rate: .5f);
            for (int i = 0; i < 5; i++) s.Act(s.Ball(duty, .2f, 1.6f, -.5f, .26f, Palette.Ice, .8f, .3f).transform, i * .5f).To(2.3f, move: V(.3f - i % 2 * .6f, 2.4f, 0), size: V(1.6f)).To(.2f, size: V(.001f));
            Transform cone = s.At(.55f, 27.5f, name: "Cone");
            s.Cone(cone, 0, 0, 0, .8f, 1.3f, Palette.ToyOrange);
            s.Act(cone).Until(1.5f).To(2, move: V(0, 1, 0)).To(6, move: V(3.4f, 1, 0)).To(2.5f, move: V(3.8f, 0, 0), turn: V(0, 0, -80)).Until(15).To(.8f, move: V(0), turn: V(0)).Until(loop).Swing(turn: V(0, 0, 8), rate: .4f);
        });

        // It says hello every morning. It has very good manners.
        public static GameObject Longqueuebyen(AirportDefinition a) => Make("Longqueuebyen", a, new Look
        {
            Place = Place.TvOverMachine, Pane = Pane.Cushion, Wall = Wall.Planks, Board = Board.Hanging, Walls = Palette.CarpetRed, Second = Palette.Terracotta, Floor = Palette.Timber, Frame = Palette.Paper,
            Sky = Palette.NightSky, Ground = Palette.Cloud, Name = Palette.Paper, Ink = Palette.CarpetRed, Way = "Other stop »", Notice = "Please do not queue near the bear", NoticeBoard = Palette.SafetyYellow
        }, s =>
        {
            for (int i = 0; i < 30; i++) s.Ball(s.Sky(Mathf.Repeat(i * .618f, 1), .6f + Mathf.Repeat(i * .379f, .42f), 92), 0, 0, 0, .18f, Palette.Paper, glow: 1.5f);
            for (int i = 0; i < 16; i++) { Transform light = s.Sky(-.05f + i * .07f, .8f + Mathf.Sin(i * .7f) * .08f, 90, "Northern lights"); s.Box(light, 0, 0, 0, 2.7f, 5.5f, .2f, i % 3 == 0 ? Palette.ConsoleTeal : Palette.Jade, round: 2, glow: .9f); s.Act(light).Swing(move: V(0, 1, 0), rate: .12f, phase: i * .09f); }
            s.Mountain(.2f, 86, 50, 9, Palette.Indigo, Palette.Cloud);
            s.Mountain(.8f, 84, 56, 8, Palette.Indigo, Palette.Cloud);
            for (int i = 0; i < 5; i++) { Transform house = s.At(.28f + i * .16f, 58, name: "House"); Color wall = new[] { Palette.Tulip, Palette.ConsoleYellow, Palette.Leaves, Palette.ToyOrange, Palette.RoyalBlue }[i]; s.Box(house, 0, 1.4f, 0, 3.2f, 2.8f, 3, wall); s.Cutout(house, 0, 2.8f, 0, 3.2f, Palette.Paper, P(-1.9f, 0), P(1.9f, 0), P(0, 1.5f)); foreach (int side in new[] { -1, 1 }) s.Box(house, side * .8f, 1.5f, -1.55f, .7f, .8f, .1f, Palette.BananaFlesh, glow: 1.2f); }
            const float loop = 15;
            void Stop(Transform at, float w)
            {
                s.Box(at, 0, 1.5f, 1, w, 3, .12f, Palette.Aqua, shine: .8f);
                s.Box(at, 0, 3.1f, .3f, w + .5f, .2f, 2.2f, Palette.Gunmetal);
                s.Box(at, 0, 3.3f, .3f, w + .5f, .25f, 2.2f, Palette.Paper, round: 1);
                s.Box(at, 0, .75f, .6f, w - .5f, .15f, .7f, Palette.Timber);
                foreach (int side in new[] { -1, 1 }) s.Rod(at, side * w / 2, 1.5f, -.5f, .12f, 3, Palette.Gunmetal);
            }
            Transform one = s.At(.4f, 32, name: "Bus stop"), two = s.At(.86f, 33.5f, name: "The other bus stop");
            Stop(one, 4.6f);
            Stop(two, 3.2f);
            foreach (Transform at in new[] { one, two }) s.Sign(at, "BUS", at == one ? 3.1f : -2.4f, 3.3f, -.6f, 1.1f, .8f, Palette.RoyalBlue, Palette.Paper, 2.9f);
            Transform bear = s.Joint(one, 0, .7f, 0, "Polar bear");
            bear.localScale = V(.8f);
            Color fur = Palette.Cream;
            s.Ball(bear, 0, .9f, 0, V(2, 2.3f, 1.7f), fur);
            foreach (int side in new[] { -1, 1 }) { s.Ball(bear, side * .6f, .05f, -.7f, V(.75f, .7f, 1.3f), fur); s.Ball(bear, side * .6f, .05f, -1.33f, V(.5f, .5f, .12f), Palette.Koala); }
            Transform head = s.Joint(bear, 0, 1.95f, -.15f, "Head");
            s.Ball(head, 0, .35f, 0, V(1.15f, 1.05f, 1.1f), fur);
            s.Ball(head, 0, .2f, -.55f, V(.6f, .5f, .65f), Palette.Paper);
            s.Ball(head, 0, .3f, -.87f, V(.26f, .18f, .16f), Palette.Shadow);
            foreach (int side in new[] { -1, 1 }) { s.Ball(head, side * .24f, .52f, -.48f, .13f, Palette.Shadow, .7f); s.Ball(head, side * .46f, .8f, .05f, .34f, fur); }
            s.Rod(bear, 0, 1.85f, 0, 1.15f, .32f, Palette.Tulip);
            s.Box(bear, .45f, 1.35f, -.75f, .32f, .9f, .14f, Palette.Tulip, V(10, 0, 6));
            s.Act(head).Until(4).To(.5f, turn: V(0, -62, 0)).Until(8.2f).To(.6f, turn: V(0)).To(.5f, turn: V(18, 0, 0)).Until(13).To(.5f, turn: V(0)).Until(loop);
            Transform[] paws = new[] { -1, 1 }.Select(side => { Transform arm = s.Joint(bear, side * .85f, 1.5f, -.1f, "Arm"); s.Ball(arm, 0, -.5f, 0, V(.55f, 1.35f, .6f), fur); return arm; }).ToArray();
            s.Act(paws[0]).From(turn: V(50, 0, 0)).Wait(loop);
            s.Act(paws[1]).From(turn: V(50, 0, 0), swing: 0).Until(5).To(.5f, turn: V(0, 0, 150), swing: 1).Until(7.6f).To(.5f, turn: V(50, 0, 0), swing: 0).Until(loop).Swing(turn: V(0, 0, 20), rate: 1.6f);
            Transform bag = s.Suitcase(one, -1.7f, 0, -1, 4, 1);
            // Everybody else would rather wait here. They move as one.
            for (int i = 0; i < 8; i++)
            {
                Doll d = s.Person(s.Joint(two, -.9f + i % 4 * .62f, 0, -.9f + i / 4 * .7f), Palette.Clothes[i * 2 % 9], 1.75f + i % 3 * .12f, hat: Palette.Clothes[(i * 4 + 1) % 9], skin: i % 7);
                s.Act(d.Root).Until(4.8f + i * .03f).To(.25f, move: V(.55f, 0, 0), hop: .25f).Until(7.6f).To(1.5f, move: V(0)).Until(loop).Swing(turn: V(0, 0, 1.5f), rate: 3.5f, phase: i * .2f);
                s.Act(d.Head).From(turn: V(0, 50, 0)).Until(4.9f).To(.2f, turn: V(0, -40, 0)).Until(7.4f + i * .1f).To(.5f, turn: V(0, 50, 0)).Until(loop);
                if (i == 1) s.Act(d.Arms[0]).Until(5.8f).To(.4f, turn: V(0, 0, -95), swing: 1).Until(7.4f).To(.4f, turn: V(0), swing: 0).Until(loop).Swing(turn: V(0, 0, 10), rate: 1.6f);
            }
            for (int i = 0; i < 24; i++) { Transform flake = s.Sky(Mathf.Repeat(i * .618f, 1), 1.05f, 22 + i % 5 * 4, "Snow"); s.Ball(flake, 0, 0, 0, .13f, Palette.Paper, 0, .4f); s.Act(flake, i * .37f).To(9, move: V(1.5f, -10, 0), ease: Ease.Steady); }
        });

        // Keep your arms inside the hippo.
        public static GameObject Victoria(AirportDefinition a) => Make("Victoria Stumbles", a, new Look
        {
            Place = Place.LeftOfMachine, Pane = Pane.Arch, Wall = Wall.Diamonds, Board = Board.Letters, Walls = Palette.Savanna, Second = Palette.Terracotta, Floor = Palette.Mud, Tiles = Palette.Savanna, Frame = Palette.Turtle,
            Sky = Palette.OutbackSky, Ground = Palette.Lagoon, Name = Palette.BrickButton, Ink = Palette.Paper, Way = "« Splash zone", Notice = "Slide closed to luggage during hippos", NoticeBoard = Palette.Turtle, NoticeInk = Palette.Paper
        }, s =>
        {
            const float z = 46;
            // A cliff with a river on top, and rather a lot of water on the way down.
            s.Box(s.At(.5f, z + 10), 0, 3.6f, 0, 60, 7.2f, 12, Palette.Mud);
            s.Box(s.At(.5f, z + 10), 0, 7.25f, 0, 60, .2f, 12, Palette.Leaves);
            s.Box(s.At(.5f, z + 9), 0, 7.4f, 0, 20, .12f, 12, Palette.Aqua, shine: .8f);
            for (int i = 0; i < 12; i++)
            {
                float x = -9.3f + i * 1.7f;
                Transform fall = s.At(.5f, z + 3.6f, name: "Water");
                s.Box(fall, x, 3.7f, 0, 1.75f, 7.5f, .6f, i % 2 == 0 ? Palette.Aqua : Palette.Ice, shine: .6f);
                for (int k = 0; k < 2; k++) s.Act(s.Box(fall, x, 7, -.4f, .5f, 1.5f, .12f, Palette.Paper, round: 2).transform, i * .37f + k * .6f).To(1.2f, move: V(0, -6.6f, 0), ease: Ease.Falling).To(0, move: V(0));
                s.Act(s.Ball(fall, x, .2f, -1, V(2.4f, 1.3f, 1.6f), Palette.Paper, default, 0, .15f).transform, i * .2f).To(.7f, size: V(1.25f)).To(.7f, size: V(1));
            }
            Color[] bow = { Palette.Tulip, Palette.ToyOrange, Palette.Banana, Palette.Leaves, Palette.RoyalBlue };
            for (int c = 0; c < 5; c++) for (int i = 0; i < 16; i++) { float w = i / 15f * Mathf.PI, r = 15 - c * .4f; s.Box(s.At(.45f, 64), Mathf.Cos(w) * r, Mathf.Sin(w) * r * .8f, 0, .5f, 3.1f, .1f, bow[c], V(0, 0, w * Mathf.Rad2Deg), glow: .3f); }
            // The slide was ordered for suitcases, in three bends.
            Vector3[] path = { V(s.X(.3f, z), Ground + 7.6f, z), V(s.X(.42f, z), Ground + 6.6f, z - 2), V(s.X(.62f, z - 4), Ground + 4.3f, z - 4), V(s.X(.46f, z - 8), Ground + 2.3f, z - 8), V(s.X(.66f, z - 12), Ground + 1.1f, z - 12) };
            for (int i = 0; i < 4; i++)
            {
                s.Pole(null, path[i], path[i + 1], 1.5f, Palette.ConsoleYellow, .5f);
                Vector3 side = Vector3.Cross(path[i + 1] - path[i], Vector3.up).normalized * .75f;
                foreach (int k in new[] { -1, 1 }) s.Pole(null, path[i] + side * k + V(0, .6f, 0), path[i + 1] + side * k + V(0, .6f, 0), .28f, Palette.Tulip, .5f);
                s.Rod(null, path[i + 1].x, (path[i + 1].y + Ground) / 2 - .5f, path[i + 1].z + .3f, .3f, path[i + 1].y - Ground, Palette.Steel);
            }
            Creature Hippo(Transform at, float size)
            {
                Creature h = s.Animal(at, new Scenery.Shape { Long = 1.9f, Round = 1.55f, Legs = .42f, Thick = .42f, Neck = .25f, NeckAngle = 25, Skull = .85f, Snout = .8f, Ears = .2f, EarAngle = 30, Tail = .3f, Fur = Palette.Hippo, Belly = Palette.Sakura, Face = Palette.Hippo, Nose = Palette.Hippo }, size);
                s.Ball(h.Head, .62f, -.1f, 0, V(.85f, .7f, .95f), Palette.Hippo);
                foreach (int side in new[] { -1, 1 }) { s.Ball(h.Head, .95f, .15f, side * .22f, .14f, Palette.Shadow); s.Box(h.Head, .72f, -.4f, side * .3f, .12f, .25f, .12f, Palette.Paper); }
                return h;
            }
            const float loop = 12;
            for (int i = 0; i < 3; i++)
            {
                Transform ride = s.B.Pivot("Hippo", path[0] + V(0, .6f, 0));
                Creature h = Hippo(ride, .95f);
                if (i == 1) { s.Hoop(h.Body, 0, 0, 0, 2, .45f, Palette.NeonPink, V(0, 90, 0)); }
                if (i == 2) foreach (int side in new[] { -1, 1 }) s.Ball(h.Head, .32f, .3f, side * .3f, V(.34f, .3f, .2f), Palette.Shadow, default, .8f);
                Cue go = s.Act(ride, i * loop / 3).From(size: V(.001f)).To(.3f, size: V(1)).Wait(1.2f);
                for (int k = 1; k < 5; k++) go.To(k == 1 ? .7f : .62f, move: path[k] - path[0], turn: V(0, k == 3 ? 180 : 0, k == 3 ? 14 : -20), ease: Ease.Steady);
                go.To(.75f, move: path[4] - path[0] + V(3, -1.9f, -3), turn: V(0, 0, -45), ease: Ease.Steady, hop: 1.8f).To(0, size: V(.001f)).Until(loop);
                foreach (Transform leg in h.Legs) s.Act(leg, i * loop / 3).From(turn: V(0, 0, 0)).Wait(1.4f).To(.2f, turn: V(0, 0, 75)).Until(loop);
                for (int k = 0; k < 7; k++)
                {
                    Transform drop = s.B.Pivot("Splash", path[4] + V(3, -1, -3));
                    s.Ball(drop, 0, 0, 0, .7f, Palette.Paper, 0, .2f);
                    s.Act(drop, i * loop / 3).From(size: V(.001f)).Until(4.75f).To(0, size: V(1)).To(.8f, move: V((k - 3) * .9f, -.6f, (k % 3 - 1) * .8f), size: V(.5f), ease: Ease.Steady, hop: 2.2f + k % 2).To(0, size: V(.001f)).Until(loop);
                }
            }
            for (int i = 0; i < 2; i++) Hippo(s.B.Pivot("Next", path[0] + V(-2.6f - i * 2.5f, .3f, 1.2f)), .9f);
            Transform bather = s.At(.3f, 30, -.7f, "Done");
            Creature calm = Hippo(bather, 1.15f);
            s.Act(bather).Swing(move: V(0, .12f, 0), rate: .3f);
            s.Act(calm.Head).To(3, turn: V(0)).To(.5f, turn: V(0, 0, 22)).Wait(1.4f).To(.5f, turn: V(0)).Wait(2);
            Doll guard = s.Person(s.B.Pivot("Guard", path[4] + V(3.4f, -2.2f, 2.5f)), Palette.SodaRed, 2, true, Palette.Paper, 6);
            s.Dome(guard.Root, 0, -.25f, 0, V(2.6f, .6f, 2), Palette.Basalt);
            s.Act(guard.Arms[1]).To(1.3f, turn: V(0, 0, 0)).To(.3f, turn: V(0, 0, 155)).Wait(1.6f).To(.3f, turn: V(0)).Until(4);
        });

        // Boarding group one: everybody. Boarding group two: none of them, either.
        public static GameObject McMurky(AirportDefinition a) => Make("McMurky Field", a, new Look
        {
            Place = Place.Panorama, Pane = Pane.Porthole, Wall = Wall.Band, Board = Board.Lit, Walls = Palette.Paper, Second = Palette.ToyOrange, Floor = Palette.Ice, Frame = Palette.ToyOrange,
            Sky = Palette.Lavender, Ground = Palette.Cloud, Name = Palette.ToyOrange, Ink = Palette.Paper, Way = "The end »", Notice = "Please\nbring your\nown wings", NoticeBoard = Palette.ToyOrange, NoticeInk = Palette.Paper
        }, s =>
        {
            s.Mountain(.2f, 86, 60, 10, Palette.Ice, Palette.Paper);
            s.Mountain(.75f, 90, 70, 13, Palette.Koala, Palette.Paper);
            s.Strip(58, 70, Palette.DeepSea, .06f, .8f);
            foreach ((float part, float w, float h) in new[] { (.35f, 8f, 3.4f), (.92f, 6f, 2.6f) }) { Transform berg = s.At(part, 63); s.Cone(berg, 0, 0, 0, w, h, Palette.Aqua, top: .5f); s.Cone(berg, w * .2f, 0, -1, w * .6f, h * .7f, Palette.Paper, top: .4f); }
            const float z = 31, loop = 14, step = 1.75f;
            // The queue moves forward one place every time somebody has tried.
            float front = s.X(.6f, z);
            for (int i = 0; i < 11; i++)
            {
                Transform place = s.B.Pivot("Passenger", V(front - 2.2f - i * step, Ground, z));
                Creature p = s.Penguin(place, 1.25f);
                Transform luggage = s.Suitcase(place, -.75f, 0, -.35f, i * 3 + 1, .62f);
                s.Act(place).Until(11.2f + i * .12f).To(.9f, move: V(step, 0, 0)).Until(loop - .001f).To(0, move: V(0)).Until(loop);
                s.Act(p.Root).From(swing: 0).Until(11.2f + i * .12f).To(.05f, swing: 1).To(.85f).To(.05f, swing: 0).Until(loop).Swing(turn: V(9, 0, 0), rate: 3);
                if (p.Head != null) s.Act(p.Head, i * .9f).To(2, turn: V(0)).To(.3f, turn: V(0, 45, 0)).Wait(.8f).To(.3f, turn: V(0)).Wait(1.2f);
            }
            Transform gate = s.B.Pivot("Gate", V(front - .6f, Ground, z + 1.6f));
            s.Sign(gate, "GATE 1\nAll flights", 0, 4, 0, 3.4f, 1.5f, Palette.TvPicture, Palette.Banana, 3.2f);
            Transform ramp = s.B.Pivot("Ramp", V(front + 1, Ground, z));
            s.Pole(ramp, V(0, .1f, 0), V(5, 2.7f, 0), .35f, Palette.ToyOrange);
            s.Box(ramp, 2.5f, 1.62f, 0, 5.7f, .16f, 1.8f, Palette.Timber, V(0, 0, 27.5f));
            s.Rod(ramp, 4.7f, 1.2f, 0, .25f, 2.4f, Palette.Gunmetal);
            Transform heap = s.B.Pivot("Heap", V(front + 9.2f, Ground, z));
            s.Dome(heap, 0, -.1f, 0, V(5.4f, 1.5f, 4), Palette.Paper);
            // A run, a flap, a moment of hope.
            Transform run = s.B.Pivot("Pilot", V(front - .45f, Ground, z));
            Creature pilot = s.Penguin(run, 1.25f);
            s.Ball(pilot.Head != null ? pilot.Head : pilot.Body, 0, .35f, 0, V(.5f, .25f, .5f), Palette.Wood);
            s.Act(run).Until(2.6f).To(.7f, move: V(-.4f, 0, 0)).To(.6f, move: V(1.6f, .1f, 0), ease: Ease.Falling).To(.9f, move: V(6.2f, 2.9f, 0), turn: V(0, 0, 27), ease: Ease.Steady).To(.9f, move: V(7.6f, 4.3f, 0), turn: V(0, 0, 0), ease: Ease.Landing).Wait(1).To(.45f, move: V(9.6f, .2f, 0), turn: V(0, 0, -150), ease: Ease.Falling).Until(9.4f).To(.6f, move: V(10.4f, .8f, 0), turn: V(0), hop: .5f).Until(10.6f).To(1.6f, move: V(17, 0, 0), ease: Ease.Steady).Until(13.2f).To(0, move: V(0), size: V(.001f)).To(.1f).To(0, size: V(1)).Until(loop);
            foreach (int side in new[] { -1, 1 })
            {
                Transform wing = s.Joint(pilot.Body, 0, .35f, side * .38f, "Wing");
                s.Ball(wing, 0, 0, side * .35f, V(.34f, .1f, .85f), Palette.Shadow);
                s.Act(wing).From(size: V(.001f)).Until(3.4f).To(.1f, size: V(1)).Until(7.1f).To(.2f, size: V(.001f)).Until(loop).Swing(turn: V(side * 50, 0, 0), rate: 5);
            }
            for (int i = 0; i < 9; i++) { Transform snow = s.Joint(heap, 0, .8f, 0, "Snow"); s.Ball(snow, 0, 0, 0, .55f, Palette.Paper, 0, .1f); s.Act(snow).From(size: V(.001f)).Until(7.1f).To(0, size: V(1)).To(.9f, move: V((i - 4) * .6f, -.5f, i % 3 - 1), ease: Ease.Steady, hop: 1.8f).To(.1f, size: V(.001f)).Until(loop); }
            Transform judge = s.B.Pivot("Staff", V(front + 1.2f, Ground, z - 2.7f));
            Creature clerk = s.Penguin(judge, 1.35f);
            clerk.Root.localRotation = Quaternion.Euler(0, 130, 0);
            s.Ball(clerk.Body, 0, .1f, 0, V(.95f, .62f, .95f), Palette.SafetyYellow);
            Vehicle plane = s.Plane(s.At(.3f, 44), 8, Palette.ToyOrange, "SOUTH");
            s.Box(plane.Root, 0, .2f, 0, 5, .5f, 2.6f, Palette.Paper, round: 2);
            for (int i = 0; i < 20; i++) { Transform flake = s.Sky(Mathf.Repeat(i * .618f, 1), 1.05f, 22 + i % 5 * 4, "Snow"); s.Ball(flake, 0, 0, 0, .12f, Palette.Paper, 0, .3f); s.Act(flake, i * .41f).To(8, move: V(3, -10, 0), ease: Ease.Steady); }
        }, s => Bunting(s, Palette.ToyOrange, Palette.Ice, Palette.Banana));
    }
}
