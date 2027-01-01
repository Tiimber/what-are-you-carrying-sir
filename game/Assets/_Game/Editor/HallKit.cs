using System;
using System.Linq;
using TMPro;
using UnityEngine;
using Wayc.Game;
using static Wayc.Game.Shapes;

namespace Wayc.EditorTools
{
    /// <summary>The rooms that are put together from a list of choices. What goes on outside is in the other files.</summary>
    internal static partial class Halls
    {
        private enum Place { RightOfMachine, NextToTv, UnderName, Panorama, LeftOfMachine, TvOverMachine, TvOnWall }
        private enum Pane { Window, Arch, Porthole, Cushion }
        private enum Wall { Band, Checks, Planks, Arches, Diamonds, Waves, Bricks, Stripes, Dado }
        private enum Board { Hanging, Letters, Lit, Framed }

        private sealed class Look
        {
            public Place Place;
            public Pane Pane;
            public Wall Wall;
            public Board Board;
            public Color Walls = Palette.Wall, Second = Palette.WallStripe, Floor = Palette.Floor, Frame = Palette.Machine, Sky = Palette.Sky, Ground = Palette.Grass, Name = Palette.Sign, Ink = Palette.Paper;
            /// <summary>Every other tile, for those who have chosen to have tiles.</summary>
            public Color? Tiles;
            public string Way = "Gates »", Notice = "";
            public Color NoticeBoard = Palette.Paper, NoticeInk = Palette.Shadow;
            public int Mullions;
        }

        private static readonly (Rect window, float officer, Vector3 tv, Vector3 name, Vector3 way, Vector3 notice)[] Places =
        {
            (Rect.MinMaxRect(6.9f, -1.2f, 17.6f, 5.7f), 0, V(11.9f, 8.3f, 7), V(-1.5f, 9.6f, 17.5f), V(-14.5f, 3.4f, 7), V(-14.7f, 6.25f, 5.2f)),
            (Rect.MinMaxRect(3.7f, -1.1f, 14.2f, 6.4f), 4.4f, V(16.9f, 6.4f, 7), V(1.7f, 9.7f, 15.5f), V(18.2f, 3.4f, 5.6f), V(8.9f, 7.75f, 6.4f)),
            (Rect.MinMaxRect(5.9f, -1.2f, 18.6f, 5.4f), 2, V(.6f, 10, 7), V(10.7f, 8.9f, 13.5f), V(-15.4f, 3.4f, 5), V(12.2f, 6.75f, 7)),
            (Rect.MinMaxRect(4.3f, -1.5f, 21.5f, 5.2f), 5, V(12, 9, 7), V(1, 9.7f, 12.8f), V(-11, 3.4f, 4), V(20.4f, 8.2f, 2.8f)),
            (Rect.MinMaxRect(-18.6f, -1.3f, -5.2f, 5.7f), -6, V(3.4f, 10.1f, 7), V(-7.2f, 9.5f, 12.6f), V(-22.5f, 3.4f, 5), V(-11.9f, 7.15f, 7.4f)),
            (Rect.MinMaxRect(5.3f, -1.4f, 20.6f, 6), 3.6f, V(1.9f, 10, 7), V(12.6f, 9.4f, 12.6f), V(-13, 3.4f, 4), V(13, 7.35f, 8)),
            (Rect.MinMaxRect(3.5f, -1.4f, 15.9f, 6.2f), 5.2f, V(18.3f, 6.7f, 7), V(3.2f, 9.7f, 17), V(20.2f, 3.4f, 5), V(9.7f, 7.55f, 7.4f))
        };

        private static Vector2[] Opening(Pane shape, float w, float h, float more)
        {
            float half = Mathf.Min(w, h) / 2;
            (float top, float bottom) = shape switch { Pane.Arch => (half * 1.25f, .2f), Pane.Porthole => (half * .98f, half * .98f), Pane.Cushion => (half * .5f, half * .5f), _ => (.35f, .35f) };
            top = Mathf.Min(top, h - bottom - .1f, w / 2 - .01f);
            w += more * 2; h += more * 2; top += more; bottom += more;
            // The same number of points as any rounded rectangle, so that a wall can be put around it.
            return Enumerable.Range(0, 4).SelectMany(corner => Enumerable.Range(0, 9).Select(i =>
            {
                float r = corner < 2 ? top : bottom, a = Mathf.PI / 2 * (corner + i / 8f);
                return P((corner == 0 || corner == 3 ? 1 : -1) * (w / 2 - r) + Mathf.Cos(a) * r, (corner < 2 ? 1 : -1) * (h / 2 - r) + Mathf.Sin(a) * r);
            })).ToArray();
        }

        private static GameObject Make(string name, AirportDefinition airport, Look look, Action<Scenery> outside, Action<Scenery> inside = null)
        {
            var b = new PropBuilder("Hall " + name);
            (Rect window, float officer, Vector3 tv, Vector3 sign, Vector3 way, Vector3 notice) = Places[(int)look.Place];
            var s = new Scenery(b, window, officer);
            s.Box(null, 3, -4.4f, 5, 70, .4f, 40, look.Floor, shine: .55f);
            if (look.Tiles.HasValue)
                for (int i = 0; i < 48; i++)
                    if ((i % 12 + i / 12) % 2 == 0) s.Box(null, officer - 11 + i % 12 * 2.4f, -4.19f, 4.4f + i / 12 * 2.4f, 2.4f, .02f, 2.4f, look.Tiles.Value, shine: .55f);

            Vector2 middle = window.center;
            Vector2[] hole = Opening(look.Pane, window.width, window.height, 0), edge = RoundedRect(70, 30, .1f).Select(p => p + P(3 - middle.x, 8 - middle.y)).ToArray();
            NoShadow(b.Add(Ring(.5f, edge, hole), V(middle.x, middle.y, 13), look.Walls, FaceViewer, .1f));
            b.Add(Ring(.8f, Opening(look.Pane, window.width, window.height, .35f), hole), V(middle.x, middle.y, 12.9f), look.Frame, FaceViewer, .4f);
            if (look.Pane != Pane.Porthole) s.Box(null, middle.x, window.yMin - .3f, 12.5f, window.width + 1.2f, .3f, 1, look.Frame, round: 1, shine: .4f);
            for (int i = 1; i <= look.Mullions; i++) s.Box(null, window.xMin + window.width * i / (look.Mullions + 1), middle.y, 13, .16f, window.height, .2f, look.Frame, shine: .4f);
            Cover(s, look);
            s.Box(null, 3, -4, WallFront, 70, .5f, .4f, Palette.MachineTrim);
            Hang(s, airport, look, sign);
            b.Text(look.Way, V(way.x, way.y, 12.5f), P(way.z, 1.5f), 10, Readable(look.Ink, look.Wall == Wall.Planks ? look.Frame : look.Second));
            if (look.Notice != "")
            {
                bool narrow = notice.z < 4;
                Notice(b, look.Notice, notice.x, notice.y, P(notice.z, narrow ? 1.9f : .95f), look.NoticeBoard, look.NoticeInk, narrow ? -2 : 0);
            }

            NoShadow(s.Box(null, 20, 30, Horizon, 260, 90, 1, look.Sky, shine: 0, glow: .75f));
            s.Box(null, 20, Ground - .2f, (Horizon + 13.5f) / 2, 260, .4f, Horizon - 13.5f, look.Ground, shine: .05f);
            outside(s);
            inside?.Invoke(s);
            s.Finish();
            ContentBuilder.Set(b.Root.AddComponent<Hall>(), ("tv", tv), ("officer", officer));
            return b.Save("Assets/_Game/Prefabs/Halls");
        }

        /// <summary>The ink, or something that can be seen on that colour.</summary>
        private static Color Readable(Color ink, Color on) => Mathf.Abs(ink.grayscale - on.grayscale) > .22f ? ink : on.grayscale > .5f ? Palette.Shadow : Palette.Paper;

        /// <summary>What is on the wall, apart from where the window is.</summary>
        private static void Cover(Scenery s, Look look)
        {
            const float z = WallFront;
            Rect window = s.Window;
            float left = s.Officer - 22, right = s.Officer + 21;
            void Piece(float x, float y, float w, float h, Color colour, float tilt = 0, int round = 0)
            {
                if (x + w / 2 > window.xMin - .5f && x - w / 2 < window.xMax + .5f && y + h / 2 > window.yMin - .6f && y - h / 2 < window.yMax + .5f) return;
                s.Box(null, x, y, z, w, h, .16f, colour, V(0, 0, tilt), round);
            }
            void Sides(float y, float h, Color colour)
            {
                foreach ((float from, float to) in new[] { (-32f, window.xMin - .7f), (window.xMax + .7f, 38f) }) s.Box(null, (from + to) / 2, y, z, to - from, h, .2f, colour);
            }
            switch (look.Wall)
            {
                case Wall.Band: Sides(3.4f, 3.2f, look.Second); break;
                case Wall.Dado: Sides(.4f, 9, look.Second); Sides(5, .3f, look.Frame); break;
                case Wall.Checks:
                    Sides(3.4f, 1.8f, look.Second);
                    for (float x = left; x < right; x += 1) for (int row = 0; row < 2; row++) Piece(x + row * .5f, 4.55f + row * .5f, .5f, .5f, look.Second);
                    for (float x = left; x < right; x += 1) for (int row = 0; row < 2; row++) Piece(x + row * .5f, 1.75f + row * .5f, .5f, .5f, look.Second);
                    break;
                case Wall.Planks:
                    Sides(3.4f, 1.8f, look.Frame);
                    for (float x = left; x < right; x += 1.3f) Piece(x, 5, .14f, 17.5f, look.Second);
                    for (float x = left; x < right; x += 1.3f) Piece(x, 11, .14f, 7, look.Second);
                    break;
                case Wall.Arches:
                    Sides(3.4f, 1.6f, look.Second);
                    for (float x = left; x < right; x += 3.4f) { Piece(x, 6.6f, 2.2f, 2.6f, look.Second, 0, 2); Piece(x, 5.9f, 2.2f, 1.6f, look.Second); }
                    break;
                case Wall.Diamonds:
                    Sides(3.4f, 1.9f, look.Second);
                    for (float x = left; x < right; x += 2) foreach (float y in new[] { 1.2f, 5.6f, 7.6f }) Piece(x + (y > 7 ? 1 : 0), y, .95f, .95f, look.Second, 45);
                    break;
                case Wall.Waves:
                    Sides(3.4f, 1.7f, look.Second);
                    for (int i = 0; i < 44; i++) foreach (float y in new[] { 1.5f, 5.3f, 6.4f }) Piece(left + i, y + Mathf.Sin(i * .9f) * .35f, 1.15f, .3f, look.Second, Mathf.Cos(i * .9f) * 17, 2);
                    break;
                case Wall.Bricks:
                    Sides(3.4f, 1.8f, look.Frame);
                    for (int row = 0; row < 12; row++) for (float x = left; x < right; x += 3.1f) if ((row * 7 + Mathf.RoundToInt(x * 3)) % 5 < 2) Piece(x + row % 2 * .8f, 5.2f + row * .62f, 1.5f, .5f, look.Second);
                    break;
                case Wall.Stripes:
                    for (int i = 0; i < 3; i++) Sides(2.3f + i * 1.1f, .75f, i == 1 ? look.Second : look.Frame);
                    break;
            }
        }

        private static void Hang(Scenery s, AirportDefinition airport, Look look, Vector3 at)
        {
            float x = at.x, y = at.y, width = at.z;
            TMP_Text Write(float z, float size, Color ink)
            {
                TMP_Text text = s.B.Text("", V(x, y, z), P(width - 1.1f, size), 16, ink);
                ContentBuilder.Sign(text, "{0}", airport);
                return text;
            }
            switch (look.Board)
            {
                case Board.Hanging:
                    s.Box(null, x, y, 9, width, 1.9f, .4f, look.Name, round: 1, shine: .4f);
                    Write(8.72f, 1.6f, look.Ink);
                    foreach (int side in new[] { -1, 1 }) s.Rod(null, x + side * width * .43f, y + 4.9f, 9, .14f, 8, Palette.Steel);
                    break;
                case Board.Letters:
                    // Straight on the wall, with something to stand on.
                    Write(9, 2, look.Name);
                    s.Box(null, x, y - 1.05f, 9.1f, width * .96f, .18f, .2f, look.Name);
                    break;
                case Board.Lit:
                    s.Box(null, x, y, 9, width, 1.9f, .4f, Palette.Shadow, round: 1, shine: .6f);
                    foreach (int side in new[] { -1, 1 }) s.Box(null, x, y + side * .84f, 8.8f, width * .96f, .07f, .1f, look.Name, glow: 1.4f);
                    Write(8.72f, 1.35f, look.Ink);
                    foreach (int side in new[] { -1, 1 }) s.Rod(null, x + side * width * .3f, y + 4.9f, 9, .1f, 8, Palette.Gunmetal);
                    break;
                case Board.Framed:
                    s.Box(null, x, y, 9.05f, width + .4f, 2.1f, .3f, look.Frame, round: 1, shine: .4f);
                    s.Box(null, x, y, 8.9f, width - .1f, 1.6f, .3f, look.Name, shine: .3f);
                    Write(8.68f, 1.4f, look.Ink);
                    break;
            }
        }

        // --- Things that hang about inside ---

        private static void Lanterns(Scenery s, Color colour, params float[] at)
        {
            foreach (float x in at)
            {
                Transform lantern = s.B.Pivot("Lantern", V(x, 11.6f, 8.6f));
                s.Rod(lantern, 0, -.4f, 0, .04f, 1.2f, Palette.Shadow);
                s.Ball(lantern, 0, -1.3f, 0, V(1, .84f, 1), colour, glow: .5f);
                foreach (float y in new[] { -.9f, -1.7f }) s.Rod(lantern, 0, y, 0, .46f, .12f, Palette.ConsoleYellow);
                s.Act(lantern, x).Swing(turn: V(0, 0, 3), rate: .3f);
            }
        }

        private static void Bunting(Scenery s, params Color[] colours)
        {
            for (int i = 0; i < 26; i++)
            {
                float x = s.Officer - 15 + i * 1.15f, sag = Mathf.Abs(i % 9 - 4) * .07f;
                s.Cone(null, x, 11.1f + sag, 8.5f, .62f, .75f, colours[i % colours.Length], V(180, 0, 0)).transform.localScale = V(.62f, .75f, .06f);
            }
        }

        private static void Flowerpot(Scenery s, float x, Color pot, Color leaves)
        {
            Transform at = s.B.Pivot("Plant", V(x, -4.2f, 10.5f));
            s.Cone(at, 0, 0, 0, 1.2f, 1.6f, pot, top: 1.3f);
            for (int i = 0; i < 9; i++) s.Ball(at, Mathf.Sin(i * 2.4f) * .55f, 2.6f + i * .38f, Mathf.Cos(i * 2.4f) * .4f, V(.42f, 2, .2f), leaves, V(Mathf.Cos(i * 2.4f) * 28, 0, Mathf.Sin(i * 2.4f) * -32));
        }
    }
}
