using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Wayc.Rules;
using static Wayc.Game.Shapes;

namespace Wayc.Game
{
    /// <summary>A whole person, from hat to shoes, standing on their own origin. Breathes, walks, talks and sulks.</summary>
    public sealed class Figure : MonoBehaviour
    {
        private const float Speed = 7, HipHeight = 4.1f, ShoulderHeight = 7.6f, HeadHeight = 10.2f;

        [SerializeField] private Material template;

        private FigureParts parts;
        private Face face;
        private Transform upper, head;
        private readonly Transform[] thighs = new Transform[2], shins = new Transform[2], arms = new Transform[2], forearms = new Transform[2];
        private Appearance look;
        private float mood, shownMood, reaction, talkingUntil, stride, walking, handsUp, clock, since = 99;
        private Gesture gesture;
        private Vector3? destination;
        private Action arrived;

        /// <summary>From -1 to 1. The face follows a little later, as faces do.</summary>
        public float Mood { get => mood; set { if (Mathf.Approximately(value, mood)) return; reaction = Mathf.Clamp((value - mood) * 1.6f + reaction, -1, 1); mood = value; } }
        public bool HandsUp { get; set; }
        /// <summary>Something in the world to look at, usually whatever you are doing to their things.</summary>
        public Transform Interest { get; set; }
        public Vector3 HeadPosition => head.position;
        public float ShownMood => shownMood;

        public void Build(Appearance look, bool police = false)
        {
            parts = new FigureParts(template);
            this.look = look;
            transform.localScale = Vector3.one * look.height;
            Material skin = parts.OwnMaterial(Palette.Skin(look), .25f);
            Color top = police ? Palette.PoliceUniform : Palette.Clothes[look.top];
            Color trousers = police ? Palette.PoliceUniform : Palette.Clothes[look.trousers] * .7f;
            trousers.a = 1;
            bool stripes = !police && look.topStyle == TopStyle.Stripes;
            if (stripes) trousers = top;
            TopStyle style = police ? TopStyle.Shirt : look.topStyle;
            float girth = look.girth;

            upper = parts.Pivot(transform, new Vector3(0, HipHeight, 0));
            GameObject torso = parts.Add(upper, Lathe(30, true, Enumerable.Range(0, 28).Select(i => new Vector2(Around(i * .16f), i * .16f)).Prepend(Vector2.zero).Append(new Vector2(0, 4.4f)).ToArray()), Vector3.zero, top, .1f);
            torso.transform.localScale = new Vector3(girth, 1, .74f * girth);
            float hips = girth * look.hips;
            if (style == TopStyle.Dress)
            {
                // It begins inside the belt. Steps are shorter in it, so that no knee comes through.
                parts.Add(upper, Lathe(36, true, Enumerable.Range(0, 17).Select(i => i / 16f).Select(t => new Vector2(1.2f + .46f * Mathf.Sqrt(1 - t), (t - 1) * 2.6f + .1f)).Prepend(new Vector2(0, -2.45f)).Append(new Vector2(0, .1f)).ToArray()),
                    Vector3.zero, top, .1f).transform.localScale = new Vector3(hips, 1, .88f * hips);
                parts.Add(upper, Cylinder(1.33f, .24f, 30), new Vector3(0, .06f, 0), Color.Lerp(top, Palette.Shadow, .45f), .3f).transform.localScale = new Vector3(hips, 1, .8f * hips);
            }
            else
            {
                parts.Add(upper, Capsule(1.16f, 2.32f, 30), new Vector3(0, .1f, 0), trousers, .1f).transform.localScale = new Vector3(hips * 1.12f, .72f, .8f * hips);
                parts.Add(upper, Cylinder(1.32f, .26f, 30), new Vector3(0, .02f, 0), Palette.Shadow, .3f).transform.localScale = new Vector3(hips, 1, .76f * hips);
            }
            parts.Add(upper, Cylinder(.5f * look.neck, 1, 20), new Vector3(0, 4.5f, 0), skin);
            bool shirt = style == TopStyle.Shirt, sleeves = shirt || stripes || style == TopStyle.Cardigan;
            if (style is TopStyle.VNeck or TopStyle.Dress) parts.Add(upper, Front(y => .6f * Mathf.Sqrt(Mathf.Clamp01((y - 3.3f) / .6f)) + .6f * Mathf.SmoothStep(0, 1, (y - 3.75f) / .55f), 3.3f, 4.33f), Vector3.zero, skin);
            if (style == TopStyle.Cardigan)
            {
                Color under = look.top == 4 ? Palette.Clothes[0] : Palette.Clothes[4];
                parts.Add(upper, Front(y => .2f + .42f * Mathf.Clamp01((y - 1.6f) / 2), .1f, 4.3f), Vector3.zero, under, .1f);
                foreach (float y in new[] { .6f, 1.15f }) parts.Add(upper, Cylinder(.09f, .07f, 12), OnFront(.3f, y, .01f), Palette.Shadow, .5f, new Vector3(90, 0, 0));
            }
            if (shirt) AddCollarAndButtons(top);
            if (police) parts.Add(upper, Cylinder(.24f, .08f, 6), new Vector3(.6f, 3f, -1.0f * girth * look.shoulders), Palette.ToyOrange, .8f, new Vector3(80, 0, 0));

            float shoulder = 1.28f * Mathf.Lerp(1, girth, .8f) * look.shoulders;
            Material legs = style == TopStyle.Dress ? parts.OwnMaterial(Palette.Shadow, .1f) : parts.OwnMaterial(trousers, .1f);
            for (int i = 0; i < 2; i++)
            {
                int side = i == 0 ? -1 : 1;
                float limb = Mathf.Lerp(1, girth, .5f) * look.limbs;
                thighs[i] = parts.Pivot(transform, new Vector3(side * .62f * hips, HipHeight, 0));
                parts.Add(thighs[i], Capsule(.56f * limb, 2.5f), new Vector3(0, -.95f, 0), legs);
                shins[i] = parts.Pivot(thighs[i], new Vector3(0, -1.9f, 0));
                parts.Add(shins[i], Capsule(.45f * limb, 2.4f), new Vector3(0, -.8f, 0), legs);
                parts.Add(shins[i], RoundedBox(.85f, .52f, 1.6f, .25f, 5), new Vector3(0, -1.94f, -.3f), Palette.Shadow, .4f);

                arms[i] = parts.Pivot(upper, new Vector3(side * shoulder, ShoulderHeight - HipHeight, 0));
                parts.Add(arms[i], Capsule(.43f * limb, 2.1f), new Vector3(0, -.75f, 0), top, .1f);
                forearms[i] = parts.Pivot(arms[i], new Vector3(0, -1.55f, 0));
                parts.Add(forearms[i], Capsule(.34f * limb, 1.9f), new Vector3(0, -.65f, 0), sleeves ? parts.OwnMaterial(top, .1f) : skin);
                parts.Add(forearms[i], Capsule(.36f * Mathf.Lerp(1, look.limbs, .8f), .95f), new Vector3(0, -1.65f, 0), skin);
            }

            if (stripes) AddStripes(girth);
            head = parts.Pivot(upper, new Vector3(0, HeadHeight - HipHeight, -.1f));
            BuildHead(look, skin, police);
            Update();
        }

        /// <summary>How far out the body goes at a height above the hips, before how big they are.</summary>
        private float Around(float y)
        {
            float[] heights = { 0, 1.35f, 2.5f, 3.4f, 4.05f, 4.32f }, widths = { 1.3f * look.hips, 1.38f * look.waist, 1.42f * Mathf.Lerp(look.shoulders, 1, .35f), 1.3f * look.shoulders, .85f * Mathf.Lerp(look.shoulders, look.neck, .5f), .48f * look.neck };
            int i = 0;
            while (i < heights.Length - 2 && y > heights[i + 1]) i++;
            return Mathf.Lerp(widths[i], widths[i + 1], Mathf.SmoothStep(0, 1, Mathf.InverseLerp(heights[i], heights[i + 1], y)));
        }

        /// <summary>A place on the front of the body: how far round, how high, and how far outside it.</summary>
        private Vector3 OnFront(float angle, float y, float outside)
        {
            float radius = Around(y) * look.girth;
            return new Vector3(Mathf.Sin(angle) * (radius + outside), y, -Mathf.Cos(angle) * (radius * .74f + outside));
        }

        /// <summary>A piece of something else on the front of the clothes, which follows the body.</summary>
        private Mesh Front(Func<float, float> halfAngle, float from, float to)
        {
            const int rows = 24, columns = 16;
            var vertices = new Vector3[(rows + 1) * (columns + 1)];
            var triangles = new List<int>();
            for (int row = 0, v = 0; row <= rows; row++)
            {
                float y = Mathf.Lerp(from, to, (float)row / rows), half = halfAngle(y);
                for (int column = 0; column <= columns; column++, v++)
                {
                    vertices[v] = OnFront(Mathf.Lerp(-half, half, (float)column / columns), y, .018f) + Vector3.up * .025f;
                    if (row < rows && column < columns) triangles.AddRange(new[] { v, v + columns + 1, v + 1, v + 1, v + columns + 1, v + columns + 2 });
                }
            }
            var mesh = new Mesh { vertices = vertices };
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        /// <summary>Clothes for those who are easy to find.</summary>
        private void AddStripes(float girth)
        {
            void Band(Transform limb, float y, float radius, float depth = 1)
            {
                GameObject band = parts.Add(limb, Cylinder(radius, .34f, 26), new Vector3(0, y, 0), Palette.Shadow, .1f);
                band.transform.localScale = new Vector3(1, 1, depth);
            }
            foreach (float y in new[] { .62f, 1.36f, 2.1f, 2.84f }) Band(upper, y, (Around(y) + .03f) * girth, .74f);
            float width = Mathf.Lerp(1, girth, .5f) * look.limbs;
            for (int i = 0; i < 2; i++)
            {
                foreach (float y in new[] { -.35f, -1f }) Band(arms[i], y, .455f * width);
                foreach (float y in new[] { -.25f, -.9f }) Band(forearms[i], y, .365f * width);
                foreach (float y in new[] { -.75f, -1.4f }) Band(thighs[i], y, .585f * width);
                foreach (float y in new[] { -.45f, -1.1f }) Band(shins[i], y, .475f * width);
            }
        }

        private void AddCollarAndButtons(Color cloth)
        {
            Color fold = Color.Lerp(cloth, Color.white, .14f);
            parts.Add(upper, Lathe(28, true, new Vector2(.5f, 0), new Vector2(.74f, -.06f), new Vector2(.62f, .42f), new Vector2(.5f, .42f)), new Vector3(0, 4.12f, 0), fold, .1f).transform.localScale = new Vector3(look.neck, 1, look.neck);
            foreach (int side in new[] { -1, 1 })
                parts.Add(upper, RoundedBox(.5f, .1f, .44f, .04f), new Vector3(side * .34f * look.neck, 4.12f, -.62f * look.neck), fold, .1f, new Vector3(-62, side * 24, side * 14));
            foreach (float y in new[] { 3.5f, 2.8f, 2.1f, 1.4f, .7f })
                parts.Add(upper, Cylinder(.075f, .06f, 12), OnFront(0, y, .005f), Palette.Paper, .5f, new Vector3(90, 0, 0));
        }

        private void BuildHead(Appearance look, Material skin, bool police)
        {
            var shape = new HeadShape(look);
            Color hair = Palette.HairColours[look.hair], hat = police ? Palette.PoliceUniform : look.topStyle == TopStyle.Stripes ? Palette.Shadow : Palette.Clothes[(look.top + 5) % Palette.Clothes.Length];
            parts.Add(head, shape.Build(), Vector3.zero, skin);
            face = new Face(head, look, shape, parts, skin);
            foreach (int side in new[] { -1, 1 })
                parts.Add(head, Capsule(.3f, .8f), shape.Point(-.02f, side * 1.62f, .05f), skin, new Vector3(0, side * -20, side * -8)).transform.localScale
                    = new Vector3(.42f, .9f, .95f) * look.earSize;

            Headwear headwear = police ? Headwear.Cap : look.headwear;
            Func<float, float, float> growth = HeadShape.Hair(look.hairStyle);
            if (growth != null)
            {
                // A hat keeps everything above the ears close to the head.
                parts.Add(head, shape.Build((h, a) => headwear == Headwear.None ? growth(h, a) : Mathf.Min(growth(h, a), h > .25f ? .04f : .3f)), Vector3.zero, hair, .3f);
                if (look.hairStyle == HairStyle.Bun && headwear == Headwear.None) parts.Add(head, Capsule(.55f, 1.1f), new Vector3(0, 1.75f, .5f), hair, .3f);
                HangingHair(look.hairStyle, hair, look.headWidth, Palette.Clothes[(look.top + 3) % Palette.Clothes.Length]);
            }
            if (look.earrings != Earrings.None && look.hairStyle is not (HairStyle.Long or HairStyle.Wavy or HairStyle.Bob or HairStyle.Afro))
                foreach (int side in new[] { -1, 1 })
                {
                    Vector3 lobe = shape.Point(-.02f, side * 1.56f, .12f) + new Vector3(side * .06f, -.44f * look.earSize, -.04f);
                    parts.Add(head, Capsule(.075f, .15f, 12), lobe, Palette.ConsoleYellow, .8f);
                    if (look.earrings == Earrings.Hoops) parts.Add(head, Ring(.05f, Ellipse(.5f, .5f), Ellipse(.4f, .4f)), lobe + Vector3.down * .25f, Palette.ConsoleYellow, .8f, new Vector3(90, side * -50, 0));
                    if (look.earrings == Earrings.Drops) parts.Add(head, Capsule(.085f, .36f, 12), lobe + Vector3.down * .25f, Palette.Clothes[(look.top + 3) % Palette.Clothes.Length], .8f);
                }
            Func<float, float, float> beard = HeadShape.Beard(look.beard);
            if (beard != null)
            {
                Color colour = look.beard == BeardStyle.Stubble ? Color.Lerp(Palette.Skin(look), hair, .35f) : hair;
                parts.Add(head, shape.Build(beard), Vector3.zero, colour, .1f);
            }

            if (headwear == Headwear.Beanie)
            {
                parts.Add(head, shape.Build((h, a) => Mathf.Min(.2f + .1f * Mathf.Clamp01(h), (h - .34f) * 3)), Vector3.zero, hat, .05f);
                parts.Add(head, shape.Build((h, a) => .27f - Mathf.Abs(h - .47f) * 2.1f), Vector3.zero, hat * .85f, .05f);
            }
            else if (headwear != Headwear.None)
            {
                float forward = headwear == Headwear.CapBackwards ? 1 : -1;
                parts.Add(head, shape.Build((h, a) => Mathf.Min(.17f, (h - .4f) * 3)), Vector3.zero, hat, .1f);
                GameObject visor = parts.Add(head, Extrude(.09f, Ellipse(2.3f, 2.2f)), new Vector3(0, .82f, forward * 1.35f), police ? Palette.Shadow : hat * .8f, police ? .8f : .1f, new Vector3(forward * 12, 0, 0));
                visor.transform.localScale = new Vector3(1, 1, .9f);
                parts.Add(head, Capsule(.12f, .2f), new Vector3(0, HeadShape.Height + .17f, 0), hat * .8f);
            }

            if (look.glasses == GlassesStyle.None) return;
            float spacing = shape.Point(.1f, .4f * look.eyeSpacing).x;
            Vector2[] outer = look.glasses == GlassesStyle.Round ? Ellipse(.96f, .92f) : RoundedRect(1.04f, .74f, .16f, 5);
            Vector2[] inner = look.glasses == GlassesStyle.Round ? Ellipse(.8f, .76f) : RoundedRect(.86f, .56f, .1f, 5);
            float front = shape.Front(spacing, .15f, .3f).z;
            foreach (int side in new[] { -1, 1 })
            {
                parts.Add(head, Ring(.09f, outer, inner), new Vector3(side * Mathf.Max(spacing, .55f), .15f, front), Palette.Shadow, .7f, new Vector3(90, side * -8, 0));
                Vector3 hinge = new Vector3(side * (Mathf.Max(spacing, .55f) + .48f), .2f, front + .05f), ear = shape.Point(.1f, side * 1.6f, .12f), arm = ear - hinge;
                GameObject temple = parts.Add(head, RoundedBox(.07f, .1f, arm.magnitude, .03f, 1), hinge + arm / 2, Palette.Shadow, .7f);
                temple.transform.localRotation = Quaternion.LookRotation(arm);
            }
            parts.Add(head, Capsule(.045f, Mathf.Max(.2f, spacing * 2 - .85f), 10), new Vector3(0, .24f, front - .02f), Palette.Shadow, .7f, new Vector3(0, 0, 90));
        }

        /// <summary>What hangs below the head. Some of it is in front of the shoulders, or nobody would see it.</summary>
        private void HangingHair(HairStyle style, Color hair, float width, Color tie)
        {
            Mesh Lock(float radius, float length, float waves) => Lathe(18, true, Enumerable.Range(0, 25).Select(i => i / 24f)
                .Select(t => new Vector2(radius * Mathf.Pow(Mathf.Max(0, Mathf.Sin(Mathf.PI * Mathf.Lerp(.04f, 1, Mathf.Pow(t, .7f)))), .55f) * (1 + waves * Mathf.Sin(t * 19)), (t - 1) * length)).ToArray());
            switch (style)
            {
                case HairStyle.Long:
                case HairStyle.Wavy:
                    bool wavy = style == HairStyle.Wavy;
                    parts.Add(head, RoundedBox(2.5f * width, wavy ? 2.9f : 3.4f, .8f, .38f, 6), new Vector3(0, wavy ? -.9f : -1.15f, 1), hair, .3f);
                    foreach (int side in new[] { -1, 1 })
                        parts.Add(head, Lock(wavy ? .5f : .42f, wavy ? 3.4f : 3.9f, wavy ? .13f : 0), new Vector3(side * 1.3f * width, .35f, -.12f), hair, .3f, new Vector3(-7, 0, side * 2));
                    break;
                case HairStyle.Ponytail:
                    // Over one shoulder.
                    parts.Add(head, Capsule(.36f, .8f), new Vector3(1.05f * width, -.75f, .75f), hair, .3f);
                    parts.Add(head, Cylinder(.3f, .22f, 18), new Vector3(1.24f * width, -1.12f, .42f), tie, .2f, new Vector3(-28, 0, 12));
                    parts.Add(head, Lock(.42f, 2.9f, .03f), new Vector3(1.26f * width, -1.1f, .35f), hair, .3f, new Vector3(22, 0, -3));
                    break;
                case HairStyle.Plaits:
                    foreach (int side in new[] { -1, 1 })
                    {
                        for (int i = 0; i < 7; i++)
                            parts.Add(head, Capsule(.3f - i * .018f, .62f, 14), new Vector3(side * (1.34f * width + (i % 2 == 0 ? .05f : -.05f)), -.55f - i * .36f, .25f - i * .13f), hair, .3f, new Vector3(0, 0, i % 2 == 0 ? 28 : -28));
                        parts.Add(head, Cylinder(.2f, .16f, 16), new Vector3(side * 1.34f * width, -3.05f, -.64f), tie, .2f);
                        parts.Add(head, Capsule(.15f, .5f, 12), new Vector3(side * 1.34f * width, -3.3f, -.68f), hair, .3f);
                    }
                    break;
            }
        }

        public bool IsWalking => destination.HasValue;

        public void WalkTo(Vector3 place, Action whenThere = null) { destination = place; arrived = whenThere; }

        /// <summary>Does something with their whole body for a moment.</summary>
        public void Do(Gesture what) { if (what == Gesture.None) return; gesture = what; since = 0; }

        public void Talk(float seconds) => talkingUntil = Time.time + seconds;

        private void Update()
        {
            if (parts == null) return;
            float dt = Time.deltaTime;
            clock += dt;
            since += dt;
            Walk(dt);
            reaction = Mathf.MoveTowards(reaction, 0, dt * .45f);
            shownMood = Mathf.Lerp(shownMood, Mathf.Clamp(mood + reaction, -1, 1), 1 - Mathf.Exp(-7 * dt));
            handsUp = Mathf.MoveTowards(handsUp, HandsUp ? 1 : 0, dt * 3);
            Pose(dt);
        }

        private void Walk(float dt)
        {
            bool moving = destination.HasValue;
            if (moving)
            {
                Vector3 way = destination.Value - transform.position;
                transform.position = Vector3.MoveTowards(transform.position, destination.Value, Speed * dt);
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(way.sqrMagnitude > .01f ? -way : Vector3.forward), 1 - Mathf.Exp(-8 * dt));
                stride += dt * 8.5f;
                if (way.magnitude <= Speed * dt)
                {
                    destination = null;
                    Action then = arrived;
                    arrived = null;
                    then?.Invoke();
                }
            }
            else transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.identity, 1 - Mathf.Exp(-6 * dt));
            walking = Mathf.MoveTowards(walking, moving ? 1 : 0, dt * 4);
        }

        private void Pose(float dt)
        {
            float anger = Mathf.Max(0, -shownMood), swing = Mathf.Sin(stride) * walking;
            float breath = Mathf.Sin(clock * (2 + anger * 2.5f)) * (.03f + anger * .03f);
            // Furious people tap a foot.
            float tap = (1 - walking) * Mathf.Clamp01(anger * 2 - .8f) * Mathf.Max(0, Mathf.Sin(clock * 11)) * 13;
            upper.localPosition = new Vector3(0, HipHeight + breath + Mathf.Abs(swing) * .16f, 0);
            upper.localRotation = Quaternion.Euler(-anger * 5, 0, Mathf.Sin(clock * .8f) * 1.2f + swing * 2);
            for (int i = 0; i < 2; i++)
            {
                int side = i == 0 ? -1 : 1;
                float leg = swing * side * (look.topStyle == TopStyle.Dress ? .4f : 1);
                thighs[i].localRotation = Quaternion.Euler(leg * 32, 0, 0);
                shins[i].localRotation = Quaternion.Euler(-Mathf.Max(0, -leg) * 42 - (i == 0 ? tap : 0), 0, 0);
                Quaternion hanging = Quaternion.Euler(-leg * 26 + 4, 0, side * (9 + anger * 16)), raised = Quaternion.Euler(8, 0, side * 152);
                arms[i].localRotation = Quaternion.Slerp(hanging, raised, handsUp);
                // Hands on hips once they have had enough.
                forearms[i].localRotation = Quaternion.Slerp(Quaternion.Euler(18 + 10 * walking, 0, -side * anger * 48), Quaternion.Euler(0, 0, side * -14), handsUp);
            }

            Movement move = Movement.Of(gesture, since);
            upper.localPosition += new Vector3(0, move.Up, move.Forward);
            upper.localRotation *= Quaternion.Euler(move.Lean);
            for (int i = 0; i < 2; i++)
            {
                int side = i == 0 ? -1 : 1;
                (Vector3 arm, Vector3 forearm, float much) = i == 0 ? move.Left : move.Right;
                if (much <= 0) continue;
                arms[i].localRotation = Quaternion.Slerp(arms[i].localRotation, Quaternion.Euler(arm.x, arm.y * side, arm.z * side), much);
                forearms[i].localRotation = Quaternion.Slerp(forearms[i].localRotation, Quaternion.Euler(forearm.x, forearm.y * side, forearm.z * side), much);
            }

            Vector3 towards = Interest != null ? transform.InverseTransformDirection(Interest.position - head.position) : new Vector3(0, -.1f, -1);
            float yaw = Mathf.Clamp(Mathf.Atan2(-towards.x, -towards.z) * Mathf.Rad2Deg, -55, 55);
            float pitch = Mathf.Clamp(Mathf.Atan2(towards.y, new Vector2(towards.x, towards.z).magnitude) * Mathf.Rad2Deg, -30, 30);
            bool talking = Time.time < talkingUntil;
            float nod = talking ? Mathf.Sin(clock * 9) * 2.5f : 0;
            // Positive pitch looks up; the figure faces backwards along Z, so turning up is a positive turn around X.
            Quaternion turned = Quaternion.Euler(pitch * .55f + nod + move.Head.x, yaw * .6f + move.Head.y, move.Head.z);
            head.localRotation = Quaternion.Slerp(head.localRotation, turned, dt <= 0 ? 1 : 1 - Mathf.Exp(-6 * dt));
            float talk = talking ? Mathf.Abs(Mathf.Sin(clock * 13) * Mathf.Sin(clock * 7.3f + 1)) : 0;
            face.Show(shownMood, talk, new Vector2(Mathf.Clamp(-yaw * .4f, -24, 24), Mathf.Clamp(pitch * .45f, -16, 16)), dt);
        }

        private void OnDestroy() => parts?.Dispose();
    }
}
