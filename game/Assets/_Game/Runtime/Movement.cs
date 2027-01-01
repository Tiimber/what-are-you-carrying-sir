using UnityEngine;
using Wayc.Rules;

namespace Wayc.Game
{
    /// <summary>Where a gesture has the body at one moment. Angles for the arms are for the right one, and mirrored for the left.</summary>
    public struct Movement
    {
        public float Up, Forward;
        public Vector3 Lean, Head;
        public (Vector3 arm, Vector3 forearm, float much) Left, Right;

        /// <param name="t">Seconds since it began.</param>
        public static Movement Of(Gesture gesture, float t)
        {
            var m = new Movement();
            float length = gesture switch { Gesture.Dance => 5, Gesture.Blown => 2.6f, Gesture.Facepalm => 2.4f, Gesture.Startle => 1.1f, _ => 1.9f };
            if (gesture == Gesture.None || t >= length) return m;
            float much = Mathf.SmoothStep(0, 1, t / .22f) * Mathf.SmoothStep(0, 1, (length - t) / .35f);
            void Both(Vector3 arm, Vector3 forearm) { m.Left = m.Right = (arm, forearm, much); }
            switch (gesture)
            {
                case Gesture.Startle:
                    m.Up = Mathf.Max(0, Mathf.Sin(Mathf.Min(1, t / .4f) * Mathf.PI)) * .8f;
                    m.Lean = new Vector3(-9 * much, 0, 0);
                    Both(new Vector3(50, 0, 42), new Vector3(85, 0, 0));
                    break;
                case Gesture.Surrender: Both(new Vector3(8, 0, 150), new Vector3(0, 0, -14)); m.Lean = new Vector3(-5 * much, 0, 0); break;
                case Gesture.CoverEyes: Both(new Vector3(132, 0, 8), new Vector3(58, 0, -42)); m.Head = new Vector3(-10 * much, 0, 0); break;
                case Gesture.Facepalm:
                    m.Right = (new Vector3(130, 0, 4), new Vector3(58, 0, -46), much);
                    m.Head = new Vector3(-16, Mathf.Sin(t * 5) * 9, 0) * much;
                    break;
                case Gesture.Reach:
                    Both(new Vector3(74 + Mathf.Sin(t * 9) * 5, 0, 8), new Vector3(14, 0, 0));
                    m.Forward = -.35f * much;
                    m.Lean = new Vector3(12 * much, 0, 0);
                    break;
                case Gesture.ShakeHead: m.Head = new Vector3(-4, Mathf.Sin(t * 10) * 20, 0) * much; break;
                case Gesture.Lean: m.Forward = -.5f * much; m.Lean = new Vector3(15 * much, 0, 0); m.Head = new Vector3(0, 0, 13 * much); break;
                case Gesture.Dance:
                    m.Up = Mathf.Abs(Mathf.Sin(t * 6.3f)) * .22f * much;
                    m.Lean = new Vector3(0, Mathf.Sin(t * 3.15f) * 12, Mathf.Sin(t * 3.15f) * 7) * much;
                    m.Head = new Vector3(Mathf.Sin(t * 12.6f) * 9 * much, 0, 0);
                    Both(new Vector3(48 + Mathf.Sin(t * 6.3f) * 18, 0, 20), new Vector3(88, 0, 0));
                    break;
                case Gesture.Pose:
                    m.Left = (new Vector3(0, 0, 48), new Vector3(0, 0, -95), much);
                    m.Right = (new Vector3(20, 0, 135), new Vector3(30, 0, 30), much);
                    m.Lean = new Vector3(0, 0, -9 * much);
                    m.Head = new Vector3(8, 0, 11) * much;
                    break;
                case Gesture.Blown:
                    m.Lean = new Vector3(-16 + Mathf.Sin(t * 31) * 1.5f, 0, 0) * much;
                    m.Head = new Vector3(9 + Mathf.Sin(t * 37) * 3, 0, 0) * much;
                    Both(new Vector3(-38 + Mathf.Sin(t * 29) * 5, 0, 30), new Vector3(8, 0, 0));
                    break;
                case Gesture.Relief:
                    m.Up = -.16f * much;
                    m.Head = new Vector3(12 * Mathf.Sin(Mathf.Min(1, t / .8f) * Mathf.PI), 0, 0);
                    m.Right = (new Vector3(140, 0, 6), new Vector3(56, 0, -40), much);
                    break;
                case Gesture.Laugh:
                    m.Up = Mathf.Abs(Mathf.Sin(t * 17)) * .07f * much;
                    m.Lean = new Vector3(6 + Mathf.Sin(t * 17) * 3, 0, 0) * much;
                    m.Left = (new Vector3(38, 0, 6), new Vector3(78, 0, -50), much);
                    m.Head = new Vector3(6 * much, 0, 0);
                    break;
            }
            return m;
        }
    }
}
