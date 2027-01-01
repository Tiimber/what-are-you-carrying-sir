using System;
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
            transform.localScale = Vector3.one * look.height;
            Material skin = parts.OwnMaterial(Palette.Skin(look), .25f);
            Color top = police ? Palette.PoliceUniform : Palette.Clothes[look.top];
            Color trousers = police ? Palette.PoliceUniform : Palette.Clothes[look.trousers] * .7f;
            trousers.a = 1;
            bool stripes = !police && look.topStyle == TopStyle.Stripes;
            if (stripes) trousers = top;
            float girth = look.girth;

            upper = parts.Pivot(transform, new Vector3(0, HipHeight, 0));
            GameObject torso = parts.Add(upper, Lathe(30, true, new Vector2(0, 0), new Vector2(1.3f, .05f), new Vector2(1.38f, 1.2f), new Vector2(1.42f, 2.4f),
                new Vector2(1.3f, 3.4f), new Vector2(.85f, 4.05f), new Vector2(.48f, 4.3f), new Vector2(0, 4.4f)), Vector3.zero, top, .1f);
            torso.transform.localScale = new Vector3(girth, 1, .74f * girth);
            parts.Add(upper, Capsule(1.16f, 2.32f, 30), new Vector3(0, .1f, 0), trousers, .1f).transform.localScale = new Vector3(girth * 1.12f, .72f, .8f * girth);
            parts.Add(upper, Cylinder(1.32f, .26f, 30), new Vector3(0, .02f, 0), Palette.Shadow, .3f).transform.localScale = new Vector3(girth, 1, .76f * girth);
            parts.Add(upper, Cylinder(.5f, 1, 20), new Vector3(0, 4.5f, 0), skin);
            bool shirt = police || look.topStyle == TopStyle.Shirt;
            if (shirt) AddCollarAndButtons(top, girth);
            if (police) parts.Add(upper, Cylinder(.24f, .08f, 6), new Vector3(.6f, 3f, -1.0f * girth), Palette.ToyOrange, .8f, new Vector3(80, 0, 0));

            float shoulder = 1.28f * Mathf.Lerp(1, girth, .8f);
            for (int i = 0; i < 2; i++)
            {
                int side = i == 0 ? -1 : 1;
                float limb = Mathf.Lerp(1, girth, .5f);
                thighs[i] = parts.Pivot(transform, new Vector3(side * .62f * girth, HipHeight, 0));
                parts.Add(thighs[i], Capsule(.56f * limb, 2.5f), new Vector3(0, -.95f, 0), trousers, .1f);
                shins[i] = parts.Pivot(thighs[i], new Vector3(0, -1.9f, 0));
                parts.Add(shins[i], Capsule(.45f * limb, 2.4f), new Vector3(0, -.8f, 0), trousers, .1f);
                parts.Add(shins[i], RoundedBox(.85f, .52f, 1.6f, .25f, 5), new Vector3(0, -1.94f, -.3f), Palette.Shadow, .4f);

                arms[i] = parts.Pivot(upper, new Vector3(side * shoulder, ShoulderHeight - HipHeight, 0));
                parts.Add(arms[i], Capsule(.43f * limb, 2.1f), new Vector3(0, -.75f, 0), top, .1f);
                forearms[i] = parts.Pivot(arms[i], new Vector3(0, -1.55f, 0));
                parts.Add(forearms[i], Capsule(.34f * limb, 1.9f), new Vector3(0, -.65f, 0), shirt || stripes ? parts.OwnMaterial(top, .1f) : skin);
                parts.Add(forearms[i], Capsule(.36f, .95f), new Vector3(0, -1.65f, 0), skin);
            }

            if (stripes) AddStripes(girth);
            head = parts.Pivot(upper, new Vector3(0, HeadHeight - HipHeight, -.1f));
            BuildHead(look, skin, police);
            Update();
        }

        /// <summary>Clothes for those who are easy to find.</summary>
        private void AddStripes(float girth)
        {
            void Band(Transform limb, float y, float radius, float depth = 1)
            {
                GameObject band = parts.Add(limb, Cylinder(radius, .34f, 26), new Vector3(0, y, 0), Palette.Shadow, .1f);
                band.transform.localScale = new Vector3(1, 1, depth);
            }
            foreach (Vector2 at in new[] { new Vector2(.62f, 1.36f), new Vector2(1.36f, 1.41f), new Vector2(2.1f, 1.44f), new Vector2(2.84f, 1.42f) })
                Band(upper, at.x, at.y * girth, .74f);
            float width = Mathf.Lerp(1, girth, .5f);
            for (int i = 0; i < 2; i++)
            {
                foreach (float y in new[] { -.35f, -1f }) Band(arms[i], y, .455f * width);
                foreach (float y in new[] { -.25f, -.9f }) Band(forearms[i], y, .365f * width);
                foreach (float y in new[] { -.75f, -1.4f }) Band(thighs[i], y, .585f * width);
                foreach (float y in new[] { -.45f, -1.1f }) Band(shins[i], y, .475f * width);
            }
        }

        private void AddCollarAndButtons(Color cloth, float girth)
        {
            Color fold = Color.Lerp(cloth, Color.white, .14f);
            parts.Add(upper, Lathe(28, true, new Vector2(.5f, 0), new Vector2(.74f, -.06f), new Vector2(.62f, .42f), new Vector2(.5f, .42f)), new Vector3(0, 4.12f, 0), fold, .1f);
            foreach (int side in new[] { -1, 1 })
                parts.Add(upper, RoundedBox(.5f, .1f, .44f, .04f), new Vector3(side * .34f, 4.12f, -.62f), fold, .1f, new Vector3(-62, side * 24, side * 14));
            // The front of the chest, from the collar down: height and how far out it is.
            foreach (Vector2 at in new[] { new Vector2(3.5f, 1.2f), new Vector2(2.8f, 1.37f), new Vector2(2.1f, 1.41f), new Vector2(1.4f, 1.39f), new Vector2(.7f, 1.35f) })
                parts.Add(upper, Cylinder(.075f, .06f, 12), new Vector3(0, at.x, -at.y * .74f * girth), Palette.Paper, .5f, new Vector3(90, 0, 0));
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
                parts.Add(head, shape.Build((h, a) => headwear != Headwear.None && h > .25f ? Mathf.Min(growth(h, a), .04f) : growth(h, a)), Vector3.zero, hair, .3f);
                if (look.hairStyle == HairStyle.Bun && headwear == Headwear.None) parts.Add(head, Capsule(.55f, 1.1f), new Vector3(0, 1.75f, .5f), hair, .3f);
                if (look.hairStyle == HairStyle.Long) parts.Add(head, RoundedBox(2.5f, 3.4f, .9f, .42f, 6), new Vector3(0, -1.15f, .95f), hair, .3f);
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
                float leg = swing * side;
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

            Vector3 look = Interest != null ? transform.InverseTransformDirection(Interest.position - head.position) : new Vector3(0, -.1f, -1);
            float yaw = Mathf.Clamp(Mathf.Atan2(-look.x, -look.z) * Mathf.Rad2Deg, -55, 55);
            float pitch = Mathf.Clamp(Mathf.Atan2(look.y, new Vector2(look.x, look.z).magnitude) * Mathf.Rad2Deg, -30, 30);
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
