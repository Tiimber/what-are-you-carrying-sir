using System.Linq;
using UnityEngine;
using Wayc.Game;
using static Wayc.EditorTools.Scenery;

namespace Wayc.EditorTools
{
    /// <summary>Airports 29 to 34.</summary>
    internal static partial class Halls
    {
        // Geologists have asked for it to stop. Pizza makers have asked for more.
        public static GameObject Honolulater(AirportDefinition a) => Make("Honolulater", a, new Look
        {
            Place = Place.LeftOfMachine, Pane = Pane.Arch, Wall = Wall.Planks, Board = Board.Hanging, Walls = Palette.Bamboo, Second = Palette.Timber, Floor = Palette.Timber, Frame = Palette.Wood,
            Sky = Palette.Dawn, Ground = Palette.Sand, Name = Palette.NeonPink, Ink = Palette.Paper, Way = "« Aloha", Notice = "Falling fruit. Helmets in the shop", NoticeBoard = Palette.Banana
        }, s =>
        {
            s.Strip(30, 94, Palette.Lagoon, shine: .8f);
            const float z = 60, loop = 9;
            Transform volcano = s.At(.52f, z, name: "Volcano");
            s.Cone(volcano, 0, 0, 0, 26, 7, Palette.Mud, top: .2f);
            s.Cone(volcano, 0, 0, 0, 30, 2.6f, Palette.Leaves, top: .66f);
            s.Rod(volcano, 0, 6.98f, 0, 4.4f, .1f, Palette.Lava, glow: 1.8f);
            for (int i = 0; i < 5; i++) s.Pole(volcano, V(-1.6f + i * .8f, 7, -2), V(-4.4f + i * 2.2f, 3.4f - i % 2, -7.4f + Mathf.Abs(i - 2) * .6f), .55f, Palette.Lava);
            for (int i = 0; i < 10; i++)
            {
                Transform fruit = s.Joint(volcano, 0, 6.4f, -1, "Pineapple");
                s.Ball(fruit, 0, 0, 0, V(1.3f, 1.8f, 1.3f), Palette.Mustard);
                for (int k = 0; k < 5; k++) s.Cone(fruit, 0, .7f, 0, .42f, 1.2f, Palette.Leaves, V(Mathf.Cos(k * 1.26f) * 28, 0, Mathf.Sin(k * 1.26f) * 28));
                for (int k = 0; k < 4; k++) s.Box(fruit, 0, -.45f + k * .3f, 0, 1.28f - Mathf.Abs(k - 1.5f) * .17f, .05f, 1.28f - Mathf.Abs(k - 1.5f) * .17f, Palette.Ochre, V(0, k * 30, 0), 2);
                float far = (i % 2 == 0 ? -1 : 1) * (4 + i * 1.15f);
                s.Act(fruit, i * .9f).From(size: V(.3f)).To(2.6f, move: V(far, -6.2f, -9 - i % 4 * 3), turn: V(0, 0, far * -60), size: V(1), ease: Ease.Steady, hop: 7).To(.3f, size: V(1, .3f, 1)).To(0, size: V(.001f)).Until(loop);
            }
            for (int i = 0; i < 5; i++) s.Act(s.Ball(volcano, 0, 7.5f, 0, 2.4f, Palette.Koala, 0).transform, i * 1.4f).To(7, move: V(5, 7, 0), size: V(2), ease: Ease.Steady).To(0, size: V(.001f));
            Transform board = s.At(-.2f, 36, name: "Surfer");
            s.Ball(board, 0, .15f, 0, V(3.2f, .2f, .9f), Palette.NeonPink);
            Doll surfer = s.Person(s.Joint(board, 0, .2f, 0), Palette.ConsoleYellow, 2, hair: Palette.HairColours[4], skin: 4);
            surfer.Root.localRotation = Quaternion.Euler(0, -70, 0);
            foreach (int i in new[] { 0, 1 }) s.Act(surfer.Arms[i]).From(turn: V(0, 0, i == 0 ? -85 : 85)).Wait(2).Swing(turn: V(0, 0, 12), rate: .7f);
            s.Act(board).To(16, move: V(s.X(1.25f, 36) - s.X(-.2f, 36), 0, 0), ease: Ease.Steady).Swing(move: V(0, .2f, 0), turn: V(0, 0, 7), rate: .45f);
            s.Ball(board, -1.8f, -.1f, .4f, V(5, .7f, 1.4f), Palette.Aqua);
            Doll fan = s.Person(s.At(.24f, 24), Palette.Tulip, 2.1f, skin: 5, hair: Palette.Shadow);
            s.Cone(fan.Root, 0, .2f, 0, 1.1f, .8f, Palette.Bamboo, top: .5f);
            s.Act(fan.Body).Swing(move: V(.1f, 0, 0), turn: V(0, 0, 7), rate: .9f);
            foreach (int i in new[] { 0, 1 }) s.Act(fan.Arms[i]).From(turn: V(0, 0, i == 0 ? 75 : 100)).To(2, turn: V(0, 0, i == 0 ? -100 : -75)).To(2, turn: V(0, 0, i == 0 ? 75 : 100)).Swing(turn: V(0, 0, 12), rate: 1.2f);
            s.Palm(.05f, 26, 6.4f);
            s.Palm(.95f, 24, 5.4f, -.16f);
        });

        // Behind him is said to be one of the wonders of the world.
        public static GameObject Aggravation(AirportDefinition a) => Make("Aggravation", a, new Look
        {
            Place = Place.TvOverMachine, Pane = Pane.Arch, Wall = Wall.Arches, Board = Board.Framed, Walls = Palette.Sakura, Second = Palette.Paper, Floor = Palette.Cream, Tiles = Palette.Sakura, Frame = Palette.Paper,
            Sky = Palette.Dawn, Ground = Palette.Grass, Name = Palette.BrickButton, Ink = Palette.Paper, Way = "View »", Notice = "One photo per passenger. Please", NoticeBoard = Palette.BrickButton, NoticeInk = Palette.Paper
        }, s =>
        {
            const float z = 58, loop = 17;
            Transform palace = s.At(.56f, z, name: "Palace");
            s.Box(palace, 0, .4f, 0, 17, .8f, 8, Palette.Paper);
            s.Box(palace, 0, 2.6f, 0, 8, 3.8f, 5, Palette.Cream);
            s.Box(palace, 0, 2.5f, -2.55f, 2.3f, 3.3f, .2f, Palette.Koala, round: 2);
            foreach (int side in new[] { -1, 1 }) foreach (float y in new[] { 1.7f, 3.4f }) s.Box(palace, side * 2.6f, y, -2.55f, 1.2f, 1.3f, .2f, Palette.Koala, round: 2);
            s.Rod(palace, 0, 4.9f, 0, 3.4f, 1, Palette.Cream);
            s.Ball(palace, 0, 6.4f, 0, V(4.2f, 3.6f, 4.2f), Palette.Paper, default, .5f);
            s.Cone(palace, 0, 7.7f, 0, 1, 1.9f, Palette.Mustard);
            foreach (int side in new[] { -1, 1 })
            {
                s.Ball(palace, side * 3, 4.9f, 0, V(1.6f, 1.6f, 1.6f), Palette.Paper);
                Transform tower = s.Joint(palace, side * 7.4f, .8f, 0, "Tower");
                s.Cone(tower, 0, 0, 0, 1.1f, 5.6f, Palette.Paper, top: .7f);
                foreach (float y in new[] { 1.8f, 3.7f, 5.5f }) s.Rod(tower, 0, y, 0, 1.4f, .16f, Palette.Cream);
                s.Ball(tower, 0, 6, 0, 1, Palette.Paper);
            }
            s.Box(s.At(.56f, 42), 0, .05f, 0, 3, .08f, 14, Palette.Lagoon, shine: .9f);
            for (int i = 0; i < 8; i++) s.Ball(s.At(.56f, 34 + i / 2 * 5), (i % 2 * 2 - 1) * 3.2f, .9f, 0, V(.9f, 2.2f, .9f), Palette.Leaves);
            // Right there. Every time. For one second he is gone, and then it is his brother.
            for (int i = 0; i < 2; i++)
            {
                float middle = s.X(.56f, 15.5f);
                Doll man = s.Person(s.B.Pivot("Man with a phone", V(middle - .15f, Ground - 1.2f, 15.5f)), i == 0 ? Palette.ToyOrange : Palette.ConsoleTeal, 6.3f, hat: i == 0 ? Palette.Cream : (Color?)null, skin: 4, hair: Palette.Shadow);
                man.Root.localRotation = Quaternion.Euler(0, i == 0 ? 12 : -12, 0);
                Transform stick = s.Hand(man, 1);
                man.Arms[1].localRotation = Quaternion.Euler(0, 0, 118);
                s.Rod(stick, 0, -.75f, 0, .06f, 1.5f, Palette.Shadow);
                s.Box(stick, 0, -1.55f, 0, .5f, .28f, .05f, Palette.Shadow, V(0, 0, -28), 1);
                s.Ball(man.Head, 0, .12f, -.27f, V(.3f, .1f, .08f), Palette.Paper);
                Cue stand = s.Act(man.Root);
                if (i == 0) stand.To(1.5f, turn: V(0, 0, 4)).To(1.5f, turn: V(0, 0, -4)).To(1, turn: V(0)).Until(6.6f).To(.6f, move: V(0, -5.5f, 0)).Until(13.9f).To(.6f, move: V(0)).Until(loop);
                else stand.From(move: V(9, 0, 0)).Until(6.9f).To(.9f, move: V(0), ease: Ease.Landing).To(1.5f, turn: V(0, 0, 4)).To(1.5f, turn: V(0, 0, -4)).To(.8f, turn: V(0)).Until(13.1f).To(1, move: V(9, 0, 0)).Until(loop);
                s.Act(man.Head).Swing(turn: V(0, 9, 6), rate: .3f);
                Transform flash = s.Joint(stick, 0, -1.55f, -.1f, "Flash");
                s.Ball(flash, 0, 0, 0, .7f, Palette.Paper, 0, 3);
                s.Act(flash, i).From(size: V(.001f)).To(2.2f).To(.05f, size: V(1)).To(.15f, size: V(.001f)).To(1.1f);
            }
            Doll next = s.Person(s.At(.9f, 25), Palette.Leaves, 2, skin: 5, hair: Palette.Shadow);
            s.Act(next.Head).To(2, turn: V(0, 0, 0)).To(.4f, turn: V(0, 60, 0)).Wait(1.6f).To(.4f, turn: V(0)).Wait(1);
            s.Act(next.Legs[0]).Swing(turn: V(9, 0, 0), rate: 1.5f);
        });

        // After you. No, after you. No.
        public static GameObject TorontoPardon(AirportDefinition a) => Make("Toronto", a, new Look
        {
            Place = Place.Panorama, Pane = Pane.Window, Wall = Wall.Checks, Board = Board.Hanging, Walls = Palette.Cream, Second = Palette.Tulip, Floor = Palette.Timber, Frame = Palette.Wood,
            Sky = Palette.Sky, Ground = Palette.Grass, Name = Palette.Tulip, Ink = Palette.Paper, Way = "Sorry »", Notice = "Sorry for\nthis sign", NoticeBoard = Palette.Paper, NoticeInk = Palette.Tulip
        }, s =>
        {
            s.Strip(60, 94, Palette.Sea, shine: .7f);
            for (int i = 0; i < 9; i++) s.Block(-.02f + i * .13f, 62, 3.2f, 2.8f + i * 7 % 5 * .8f, i % 2 == 0 ? Palette.Ice : Palette.Koala);
            Transform tower = s.At(.32f, 58, name: "Tower");
            s.Cone(tower, 0, 0, 0, 1.6f, 7, Palette.Concrete, top: .36f);
            s.Cone(tower, 0, 5.3f, 0, 1.2f, .5f, Palette.Concrete, top: 2.2f);
            s.Rod(tower, 0, 6, 0, 2.6f, .6f, Palette.TvPicture, shine: .8f);
            s.Cone(tower, 0, 6.5f, 0, .4f, 2.4f, Palette.Paper);
            s.Strip(22, 36, Palette.Road, .05f);
            const float loop = 12;
            for (int i = 0; i < 6; i++) s.Box(s.At(.55f, 23.4f + i * 2.2f), 0, .07f, 0, 4.2f, .04f, 1, Palette.Paper);
            s.Sign(s.At(.82f, 37), "STOP\n(if you like)", 0, 3, 0, 2.6f, 1.6f, Palette.SodaRed, Palette.Paper, 2.2f);
            // All of them bow, all of them start, and all of them stop.
            void Polite(Transform who, Vector3 ahead, float late, Transform head)
            {
                s.Act(who, 0).Until(1 + late * .2f).To(.5f, move: ahead).To(.5f, move: V(0)).Until(4 + late * .7f).To(.4f, turn: V(0, 0, -14)).To(.5f, turn: V(0)).Until(7.4f).To(.4f, move: ahead * .8f).To(.5f, move: V(0)).Until(10.2f).To(.4f, turn: V(0, 0, -14)).To(.5f, turn: V(0)).Until(loop);
                s.Act(head).Swing(turn: V(0, 14, 5), rate: .5f, phase: late * .3f);
            }
            for (int i = 0; i < 2; i++)
            {
                Transform place = s.At(.36f - i * .03f, 27.5f + i * 2.6f, name: "Goose");
                Transform goose = s.Joint(place, 0, 0, 0, "Goose");
                s.Ball(goose, 0, .95f, 0, V(1.7f, 1, 1), Palette.Coffee);
                s.Ball(goose, .1f, .85f, 0, V(1.5f, .85f, .9f), Palette.Cream);
                s.Cone(goose, -.7f, 1, 0, .6f, .7f, Palette.Shadow, V(0, 0, 70));
                foreach (int side in new[] { -1, 1 }) { s.Rod(goose, 0, .25f, side * .22f, .09f, .5f, Palette.Shadow); s.Box(goose, .1f, .04f, side * .22f, .4f, .08f, .3f, Palette.Shadow, round: 1); }
                s.Pole(goose, V(.6f, 1.2f, 0), V(.95f, 2.3f, 0), .3f, Palette.Shadow);
                Transform head = s.Joint(goose, .98f, 2.35f, 0, "Head");
                s.Ball(head, .05f, .08f, 0, V(.55f, .42f, .4f), Palette.Shadow);
                s.Ball(head, 0, -.02f, -.13f, V(.3f, .24f, .2f), Palette.Paper);
                s.Cone(head, .25f, .04f, 0, .22f, .42f, Palette.Gunmetal, V(0, 0, -90));
                Polite(goose, V(1.1f, 0, 0), i, head);
            }
            Transform far = s.At(.76f, 28.5f, name: "Beaver");
            far.localRotation = Quaternion.Euler(0, 180, 0);
            Transform beaver = s.Joint(far, 0, 0, 0, "Beaver");
            s.Ball(beaver, 0, .9f, 0, V(1.3f, 1.7f, 1.2f), Palette.Wood);
            s.Ball(beaver, .2f, .8f, 0, V(1.1f, 1.3f, 1), Palette.Teddy);
            s.Box(beaver, -1.1f, .2f, 0, 1.6f, .16f, .9f, Palette.BananaBruise, V(0, 0, -8), 2);
            Transform face = s.Joint(beaver, .2f, 1.75f, 0, "Head");
            s.Ball(face, 0, .25f, 0, V(.95f, .85f, .9f), Palette.Wood);
            s.Ball(face, .38f, .1f, 0, V(.5f, .42f, .55f), Palette.Teddy);
            s.Ball(face, .62f, .22f, 0, .18f, Palette.Shadow);
            s.Box(face, .56f, -.16f, 0, .08f, .26f, .24f, Palette.Paper);
            foreach (int side in new[] { -1, 1 }) { s.Ball(face, .32f, .4f, side * .28f, .13f, Palette.Shadow, .7f); s.Ball(face, -.15f, .65f, side * .32f, .24f, Palette.Wood); s.Ball(beaver, .55f, .9f, side * .4f, V(.6f, .2f, .2f), Palette.Wood, V(0, 0, -20)); s.Ball(beaver, .3f, .12f, side * .32f, V(.7f, .24f, .34f), Palette.Shadow); }
            Polite(beaver, V(1.1f, 0, 0), 2, face);
            // The queue has been there since the spring, and nobody has sounded the horn.
            for (int i = 0; i < 2; i++) { Vehicle car = s.Car(s.At(.06f - i * .2f, 32), i == 0 ? Palette.Denim : Palette.Mustard, 3.8f); s.Act(car.Body).Swing(move: V(0, .02f, 0), rate: 5); }
            Vehicle other = s.Car(s.At(1.0f, 24.4f), Palette.ClubGreen, 3.8f);
            other.Root.localRotation = Quaternion.Euler(0, 180, 0);
            s.Tree(.98f, 44, 5, Palette.Tulip);
            s.Tree(.12f, 46, 4.6f, Palette.ToyOrange);
            s.Tree(.56f, 48, 4, Palette.Tulip);
        });

        // They have been offered jobs. They want to see the contract.
        public static GameObject Antanana(AirportDefinition a) => Make("Antananana", a, new Look
        {
            Place = Place.LeftOfMachine, Pane = Pane.Window, Wall = Wall.Band, Board = Board.Framed, Walls = Palette.PaleMint, Second = Palette.Terracotta, Floor = Palette.Terracotta, Tiles = Palette.Cream, Frame = Palette.Leaves,
            Sky = Palette.Aqua, Ground = Palette.Terracotta, Name = Palette.Leaves, Ink = Palette.Paper, Way = "« ananana", Notice = "Please spell it yourself", NoticeBoard = Palette.Terracotta, NoticeInk = Palette.Paper
        }, s =>
        {
            s.Hill(.5f, 88, 90, 6, Palette.Tundra);
            foreach ((float part, float z, float h) in new[] { (.06f, 46f, 7f), (.9f, 52f, 7.4f), (.3f, 66f, 7f) })
            {
                Transform tree = s.At(part, z, name: "Baobab");
                s.Cone(tree, 0, 0, 0, h * .36f, h * .8f, Palette.Teddy, top: .72f);
                for (int i = 0; i < 7; i++) { Vector3 end = V(Mathf.Cos(i * .9f) * h * .26f, h * (.92f + i % 2 * .07f), Mathf.Sin(i * .9f) * h * .2f); s.Pole(tree, V(0, h * .76f, 0), end, h * .05f, Palette.Teddy); s.Ball(tree, end.x, end.y, end.z, V(h * .22f, h * .08f, h * .2f), Palette.Leaves); }
            }
            Transform hall = s.At(.56f, 44, name: "Terminal");
            s.Box(hall, 0, 1.6f, 0, 11, 3.2f, 3, Palette.Cream);
            for (int i = 0; i < 6; i++) s.Box(hall, -4.5f + i * 1.8f, 1.3f, -1.52f, 1.2f, 1.5f, .1f, Palette.TvPicture, shine: .7f);
            s.Sign(hall, "ANTANANANANANA", 0, 3.9f, -1.3f, 10.6f, 1.3f, Palette.Leaves, Palette.Paper);
            Transform more = s.Sign(hall, "RIVO", 6.6f, 3.5f, -1.5f, 2.6f, 1.1f, Palette.Cardboard, Palette.Shadow, 0, V(0, 0, -9));
            s.Act(more).Swing(turn: V(0, 0, 4), rate: .3f);
            const float loop = 12;
            // What he does, they do. What he did at lunch, they also do.
            (Vector3 left, Vector3 right)[] moves = { (V(0, 0, -160), V(0, 0, 160)), (V(0, 0, -90), V(0, 0, 90)), (V(0, 0, -20), V(0, 0, 165)), (V(0, 0, -165), V(0, 0, 20)), (V(95, 0, 0), V(95, 0, 0)), (V(0), V(0)) };
            void Perform(Transform left, Transform right, Transform body, float late)
            {
                Cue l = s.Act(left).Until(late), r = s.Act(right).Until(late), b = s.Act(body).Until(late);
                for (int i = 0; i < moves.Length; i++) { l.Until(late + .3f + i * 1.75f).To(.3f, turn: moves[i].left); r.Until(late + .3f + i * 1.75f).To(.3f, turn: moves[i].right); if (i == 4) b.Until(late + .3f + i * 1.75f).To(.3f, turn: V(0, 180, 0)).Wait(.9f).To(.3f, turn: V(0, 360, 0)); }
                l.Until(loop); r.Until(loop); b.Until(loop);
            }
            Doll crew = s.Person(s.At(.2f, 27), Palette.Indigo, 2.5f, true, Palette.ToyOrange, 5);
            foreach (int i in new[] { 0, 1 }) s.Rod(s.Hand(crew, i), 0, -.3f, 0, .14f, .7f, Palette.Tulip, glow: 1.2f);
            Perform(crew.Arms[0], crew.Arms[1], crew.Root, 0);
            for (int k = 0; k < 4; k++)
            {
                Transform at = s.At(.4f + k * .135f, 26.5f + k % 2 * 1.3f, name: "Lemur"), lemur = s.Joint(at, 0, 0, 0, "Lemur");
                s.Ball(lemur, 0, .85f, 0, V(.8f, 1.2f, .72f), Palette.Koala);
                s.Ball(lemur, 0, .8f, -.12f, V(.6f, 1, .6f), Palette.Paper);
                foreach (int side in new[] { -1, 1 }) s.Ball(lemur, side * .24f, .18f, -.1f, V(.28f, .5f, .4f), Palette.Koala);
                Transform head = s.Joint(lemur, 0, 1.45f, 0, "Head");
                s.Ball(head, 0, .25f, 0, V(.72f, .66f, .62f), Palette.Paper);
                s.Cone(head, 0, .15f, -.22f, .26f, .32f, Palette.Shadow, V(-90, 0, 0), .4f);
                foreach (int side in new[] { -1, 1 })
                {
                    s.Ball(head, side * .17f, .3f, -.24f, V(.27f, .27f, .14f), Palette.Shadow);
                    s.Ball(head, side * .17f, .31f, -.3f, .14f, Palette.ToyOrange, .7f, .5f);
                    s.Ball(head, side * .3f, .58f, 0, V(.2f, .3f, .14f), Palette.Paper);
                }
                Transform tail = s.Joint(lemur, 0, .4f, .35f, "Tail");
                for (int i = 0; i < 9; i++) s.Ball(tail, Mathf.Sin(i * .5f) * .5f, i * .28f, .1f + i * .03f, .32f, i % 2 == 0 ? Palette.Shadow : Palette.Paper);
                s.Act(tail).Swing(turn: V(0, 0, 14), rate: .5f, phase: k * .2f);
                Transform[] arms = new[] { -1, 1 }.Select(side => { Transform arm = s.Joint(lemur, side * .36f, 1.25f, 0, "Arm"); s.Ball(arm, 0, -.36f, 0, V(.2f, .8f, .2f), Palette.Koala); s.Rod(arm, 0, -.9f, 0, .1f, .5f, Palette.Banana); return arm; }).ToArray();
                Perform(arms[0], arms[1], lemur, .35f + k * .16f);
            }
        });

        // Cleared for take-off. Nobody remembers by whom.
        public static GameObject Amsterdam(AirportDefinition a) => Make("Amsterdam", a, new Look
        {
            Place = Place.TvOverMachine, Pane = Pane.Window, Wall = Wall.Dado, Board = Board.Hanging, Walls = Palette.Paper, Second = Palette.ToyOrange, Floor = Palette.Gunmetal, Tiles = Palette.Concrete, Frame = Palette.Shadow,
            Sky = Palette.Sky, Ground = Palette.Grass, Name = Palette.Banana, Ink = Palette.Shadow, Way = "Gates A-Z »", Notice = "Bicycles have right of way indoors", NoticeBoard = Palette.ToyOrange, NoticeInk = Palette.Paper
        }, s =>
        {
            Color[] tulips = { Palette.Tulip, Palette.Banana, Palette.NeonPink, Palette.Lavender, Palette.ToyOrange };
            for (int i = 0; i < 7; i++) s.Strip(44 + i * 5, 47.4f + i * 5, tulips[i % 5], .5f, 0);
            for (int i = 0; i < 9; i++) { Transform house = s.At(-.02f + i * .13f, 86, name: "House"); s.Box(house, 0, 3, 0, 4, 6 + i % 3, 2, new[] { Palette.Brick, Palette.Gunmetal, Palette.Terracotta }[i % 3]); s.Box(house, 0, 6 + i % 3 * .5f, 0, 2.2f, 2, 2, Palette.Paper); }
            s.Strip(34, 40, Palette.DeepSea, .06f, .8f);
            const float z = 43, loop = 19;
            void Mill(Transform at, Transform[] spun)
            {
                s.Cone(at, 0, 0, 0, 3.1f, 4.2f, Palette.Brick, top: .62f);
                s.Cone(at, 0, 1.3f, 0, 2.95f, .3f, Palette.Paper, top: .96f);
                s.Dome(at, 0, 4.1f, 0, V(2.3f, 1.3f, 2.3f), Palette.Gunmetal);
                s.Box(at, 0, .8f, -1.45f, .8f, 1.5f, .2f, Palette.ClubGreen, round: 1);
                s.Box(at, 0, 2.7f, -1.2f, .6f, .7f, .2f, Palette.TvPicture);
                spun[0] = s.Joint(at, 0, 4.4f, -1.5f, "Sails");
                s.Ball(spun[0], 0, 0, 0, .5f, Palette.Wood);
                for (int i = 0; i < 4; i++) { Transform sail = s.Joint(spun[0], 0, 0, 0, "Sail"); sail.localRotation = Quaternion.Euler(0, 0, i * 90 + 20); s.Box(sail, 0, 1.6f, 0, .14f, 3.2f, .12f, Palette.Wood); s.Box(sail, .36f, 1.85f, 0, .62f, 2.4f, .06f, Palette.Paper); for (int k = 0; k < 4; k++) s.Box(sail, .36f, .9f + k * .62f, -.04f, .62f, .06f, .06f, Palette.Wood); }
            }
            var sails = new Transform[1];
            Transform mill = s.At(.55f, z, name: "Windmill");
            Mill(mill, sails);
            s.Act(sails[0]).To(3, turn: V(0, 0, -360), ease: Ease.Falling).To(3, turn: V(0, 0, -2160), ease: Ease.Steady).To(7, turn: V(0, 0, -7200), ease: Ease.Steady).To(4, turn: V(0, 0, -8640), ease: Ease.Landing).Until(loop);
            s.Act(mill).Until(3.6f).To(1.4f, turn: V(0, 0, 2)).To(.4f, turn: V(0, 0, -3)).To(.4f, turn: V(0, 0, 3)).To(2, move: V(0, 2.6f, 0), turn: V(0, 0, 5)).To(1.6f, move: V(-4.4f, 3.4f, 0), turn: V(0, 0, 12)).To(2.6f, move: V(4, 3.2f, 0), turn: V(0, 0, -12)).To(1.4f, move: V(0, 2.8f, 0), turn: V(0)).To(1.6f, move: V(0)).To(.5f, size: V(1.06f, .93f, 1.06f)).To(.5f, size: V(1), ease: Ease.Bouncy).Until(loop);
            var still = new Transform[1];
            Transform small = s.At(.95f, 66, name: "Another");
            Mill(small, still);
            s.Turning(still[0], .2f);
            for (int i = 0; i < 9; i++) { Transform clod = s.Joint(s.At(.55f, z), (i - 4) * .35f, .1f, -.8f, "Soil"); s.Ball(clod, 0, 0, 0, .42f, Palette.Mud); s.Act(clod).From(size: V(.001f)).Until(6 + i * .1f).To(0, size: V(1)).To(1, move: V((i - 4) * .5f, -.2f, -1), ease: Ease.Steady, hop: 1).Until(14.5f).To(.4f, size: V(.001f)).Until(loop); }
            // A miller, waving goodbye to most of what he owns.
            Doll miller = s.Person(s.At(.24f, 31), Palette.RoyalBlue, 2.1f, hat: Palette.Cream, skin: 1);
            miller.Root.localRotation = Quaternion.Euler(0, -30, 0);
            s.Act(miller.Arms[1]).Until(6.6f).To(.4f, turn: V(0, 0, 155), swing: 1).Until(14.5f).To(.5f, turn: V(0), swing: 0).Until(loop).Swing(turn: V(0, 0, 20), rate: 1.3f);
            Transform bike = s.At(-.15f, 28, name: "Bicycle");
            foreach (float x in new[] { -.75f, .75f }) s.Act(s.Joint(bike, x, .55f, 0)).To(1, turn: V(0, 0, -360), ease: Ease.Steady);
            foreach (float x in new[] { -.75f, .75f }) s.Hoop(bike, x, .55f, 0, 1.1f, .06f, Palette.Shadow);
            s.Pole(bike, V(-.75f, .55f, 0), V(-.1f, .6f, 0), .08f, Palette.Shadow); s.Pole(bike, V(-.1f, .6f, 0), V(.6f, 1.2f, 0), .08f, Palette.Shadow); s.Pole(bike, V(.6f, 1.4f, 0), V(.75f, .55f, 0), .08f, Palette.Shadow); s.Pole(bike, V(-.1f, .6f, 0), V(-.3f, 1.3f, 0), .08f, Palette.Shadow);
            Doll rider = s.Person(s.Joint(bike, -.25f, .55f, 0), Palette.Tulip, 1.9f, hair: Palette.HairColours[4], skin: 0);
            rider.Root.localRotation = Quaternion.Euler(0, -90, 0);
            foreach (Transform arm in rider.Arms) arm.localRotation = Quaternion.Euler(62, 0, 0);
            foreach (int i in new[] { 0, 1 }) { rider.Legs[i].localRotation = Quaternion.Euler(38, 0, 0); s.Act(rider.Legs[i]).Swing(turn: V(i == 0 ? 24 : -24, 0, 0), rate: 1.2f); }
            s.Act(bike).To(9, move: V(s.X(1.2f, 28) - s.X(-.15f, 28), 0, 0), ease: Ease.Steady).Until(13);
            s.Clouds(Palette.Cloud, 70, (.2f, 17, 1.3f), (.7f, 15, 1.1f));
        });

        // The rate is two bananas. It was one banana last year.
        public static GameObject Denpassport(AirportDefinition a) => Make("Denpassport", a, new Look
        {
            Place = Place.Panorama, Pane = Pane.Arch, Wall = Wall.Waves, Board = Board.Framed, Walls = Palette.Sandstone, Second = Palette.Jade, Floor = Palette.Mud, Frame = Palette.Basalt,
            Sky = Palette.Sakura, Ground = Palette.Lettuce, Name = Palette.Jade, Ink = Palette.Banana, Way = "Peace »", Notice = "Hold on to\nyour glasses", NoticeBoard = Palette.Banana
        }, s =>
        {
            s.Mountain(.7f, 88, 60, 12, Palette.Dusk);
            for (int i = 0; i < 5; i++) s.Dome(s.At(.3f, 82 - i * 6), 0, 0, 0, V(70 - i * 5, 5.2f - i * 1.05f, 8), i % 2 == 0 ? Palette.Leaves : Palette.Lettuce);
            foreach (int side in new[] { -1, 1 })
            {
                // Half a gate on each side, as if somebody had cut a temple in two.
                Transform gate = s.At(.5f, 44, name: "Gate");
                for (int i = 0; i < 6; i++) s.Box(gate, side * (1.5f + (3.4f - i * .55f) / 2), .55f + i * 1.05f, 0, 3.4f - i * .55f, 1.1f, 2.6f - i * .3f, i % 2 == 0 ? Palette.Basalt : Palette.Koala);
                for (int i = 0; i < 5; i++) s.Box(gate, side * (4.9f - i * .55f), 1.25f + i * 1.05f, 0, .5f, .5f, 1.6f, Palette.Terracotta, V(0, 0, 45));
            }
            const float z = 27, loop = 17;
            Doll tourist = s.Person(s.At(.62f, z), Palette.ToyOrange, 2.7f, hat: Palette.Cream, skin: 0, trousers: Palette.Sandstone);
            Transform Glasses(Transform parent, float x, float y, float d) { Transform g = s.Joint(parent, x, y, d, "Sunglasses"); foreach (int side in new[] { -1, 1 }) s.Ball(g, side * .13f, 0, 0, V(.25f, .2f, .08f), Palette.Shadow, default, .8f); s.Box(g, 0, .03f, 0, .5f, .04f, .05f, Palette.Shadow); return g; }
            s.Act(Glasses(tourist.Head, 0, .31f, -.3f)).Until(3.3f).To(0, size: V(.001f)).Until(13.2f).To(0, size: V(1)).Until(loop);
            s.Act(tourist.Head).Until(3.5f).To(.2f, turn: V(0, 30, 0)).To(.3f, turn: V(0, -40, 0)).To(.4f, turn: V(0, 50, 0)).Until(14).To(.5f, turn: V(0)).Until(loop);
            s.Act(tourist.Arms[0]).Until(3.4f).To(.2f, turn: V(0, 0, -150)).Until(5).To(.4f, turn: V(0)).Until(8).To(.5f, turn: V(0, 0, -75)).Until(11).To(.4f, turn: V(0)).Until(loop);
            s.Act(tourist.Arms[1]).Until(3.4f).To(.2f, turn: V(0, 0, 150)).Until(5).To(.4f, turn: V(0)).Until(loop);
            for (int i = 0; i < 2; i++) { Transform banana = s.Joint(s.Hand(tourist, 0), i * .16f - .08f, -.1f, 0, "Banana"); s.Ball(banana, 0, -.15f, 0, V(.16f, .6f, .17f), Palette.Banana, V(0, 0, 14)); s.Act(banana).From(size: V(.001f)).Until(7.8f).To(.1f, size: V(1)).Until(10 + i * .5f).To(0, size: V(.001f)).Until(loop); }
            Transform place = s.At(.25f, z, name: "Monkey"), monkey = s.Joint(place, 0, 0, 0, "Monkey");
            float reach = s.X(.62f, z) - s.X(.25f, z);
            Color fur = Palette.Koala, skin = Palette.Dawn;
            s.Ball(monkey, 0, .75f, 0, V(.85f, 1.15f, .8f), fur);
            s.Ball(monkey, 0, .7f, -.14f, V(.6f, .9f, .6f), Palette.Cloud);
            foreach (int side in new[] { -1, 1 }) s.Ball(monkey, side * .32f, .2f, -.15f, V(.3f, .4f, .6f), fur);
            Transform skull = s.Joint(monkey, 0, 1.3f, 0, "Head");
            s.Ball(skull, 0, .3f, 0, V(.8f, .76f, .7f), fur);
            s.Ball(skull, 0, .24f, -.16f, V(.6f, .54f, .5f), skin);
            s.Ball(skull, 0, .12f, -.32f, V(.34f, .22f, .22f), skin);
            s.Cone(skull, 0, .58f, 0, .4f, .3f, fur);
            foreach (int side in new[] { -1, 1 }) { s.Ball(skull, side * .13f, .32f, -.38f, .09f, Palette.Shadow, .7f); s.Ball(skull, side * .43f, .28f, 0, V(.16f, .28f, .2f), skin); }
            Transform tail = s.Joint(monkey, 0, .4f, .3f, "Tail");
            for (int i = 0; i < 7; i++) s.Ball(tail, -i * .22f, Mathf.Sin(i * .6f) * .5f, .1f, .2f, fur);
            s.Act(tail).Swing(turn: V(0, 14, 12), rate: .6f);
            s.Act(Glasses(skull, 0, .33f, -.44f)).From(size: V(.001f)).Until(3.3f).To(0, size: V(1.1f)).Until(12.9f).To(0, size: V(.001f)).Until(loop);
            s.Act(monkey).Until(1.8f).To(.5f, move: V(reach * .5f, 0, -.3f), hop: 1.3f).To(.6f, move: V(reach - .6f, 1.5f, -.5f), hop: 1).Wait(.5f).To(.5f, move: V(reach * .5f, 0, -.3f), hop: 1).To(.5f, move: V(0), hop: 1.2f).Until(9.4f).To(1, move: V(reach - 1.9f, 0, -.3f), hop: .5f).Until(11).To(.9f, move: V(reach * .55f, 0, -.3f)).Until(12.5f).To(.4f, move: V(reach - .6f, 1.5f, -.5f), hop: .8f).Wait(.4f).To(.5f, move: V(reach * .5f, 0, 0), hop: 1).To(.6f, move: V(0), hop: 1.2f).Until(loop);
            Transform[] arms = new[] { -1, 1 }.Select(side => { Transform arm = s.Joint(monkey, side * .38f, 1.1f, -.05f, "Arm"); s.Ball(arm, 0, -.4f, 0, V(.2f, .9f, .22f), fur); s.Ball(arm, 0, -.82f, 0, .2f, skin); return arm; }).ToArray();
            s.Act(arms[1]).Until(5.5f).To(.4f, turn: V(0, 0, 80), swing: 1).Until(9.3f).To(.3f, turn: V(0, 0, 90), swing: 0).Until(11).To(.4f, turn: V(75, -30, 0)).Until(loop);
            s.Act(arms[0]).Until(6).To(.5f, turn: V(0, 0, -45)).Until(9.3f).To(.3f, turn: V(0)).Until(loop);
            s.Act(skull).Until(5).To(.4f, turn: V(0, 0, 12)).Until(7).To(.4f, turn: V(0, -35, 0)).Until(9).To(.4f, turn: V(0)).Until(loop);
            for (int i = 0; i < 2; i++) { Transform banana = s.Joint(arms[1], i * .16f - .08f, -.9f, -.1f, "Banana"); s.Ball(banana, 0, -.15f, 0, V(.16f, .6f, .17f), Palette.Banana, V(0, 0, 14)); s.Act(banana).From(size: V(.001f)).Until(10 + i * .5f).To(0, size: V(1)).Until(15.5f + i * .7f).To(.3f, size: V(.001f)).Until(loop); }
            s.Sign(s.At(.43f, 33), "EXCHANGE\n1 glasses = 2 bananas", 0, 2.3f, 0, 3.6f, 1.4f, Palette.Timber, Palette.Banana, 1.6f);
            s.Palm(.94f, 30, 6, -.14f);
        });
    }
}
