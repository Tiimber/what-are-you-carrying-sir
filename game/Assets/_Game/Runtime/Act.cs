using System;
using UnityEngine;

namespace Wayc.Game
{
    public enum Ease { Smooth, Steady, Falling, Landing, Jump, Bouncy }

    /// <summary>
    /// Does the same thing over and over outside a window, without noticing that anybody is watching. Every moment says
    /// where to be by then, compared with where it stood from the beginning.
    /// </summary>
    public sealed class Act : MonoBehaviour
    {
        [Serializable]
        public struct Moment
        {
            public float at;
            public Vector3 move, turn, size;
            [Tooltip("How high it jumps on the way here.")]
            public float hop;
            [Tooltip("How much it swings, from 0 to 1.")]
            public float swing;
            public Ease ease;
        }

        [SerializeField] private float seconds = 10, delay;
        [SerializeField] private Moment[] moments;
        [Tooltip("A small movement that never stops: legs, waves, and heads that nod.")]
        [SerializeField] private Vector3 swingMove, swingTurn;
        [SerializeField] private float swingRate = 1, swingPhase;
        private Vector3 place, size;
        private Quaternion turn;

        private void Awake()
        {
            place = transform.localPosition;
            turn = transform.localRotation;
            size = transform.localScale;
        }

        private void Update()
        {
            float now = Time.time + delay, t = Mathf.Repeat(now, seconds);
            int next = 1;
            while (next < moments.Length && moments[next].at <= t) next++;
            Moment from = moments[next - 1], to = next < moments.Length ? moments[next] : from;
            float part = to.at > from.at ? (t - from.at) / (to.at - from.at) : 1, eased = Eased(to.ease, part);
            float wave = Mathf.Sin((now * swingRate + swingPhase) * Mathf.PI * 2) * Mathf.Lerp(from.swing, to.swing, part);
            Vector3 move = Vector3.LerpUnclamped(from.move, to.move, eased) + swingMove * wave + Vector3.up * (4 * part * (1 - part) * to.hop);
            Vector3 angles = Vector3.LerpUnclamped(from.turn, to.turn, eased) + swingTurn * wave;
            transform.SetLocalPositionAndRotation(place + move, turn * Quaternion.Euler(angles));
            transform.localScale = Vector3.Scale(size, Vector3.LerpUnclamped(from.size, to.size, eased));
        }

        private static float Eased(Ease ease, float t) => ease switch
        {
            Ease.Steady => t,
            Ease.Falling => t * t,
            Ease.Landing => 1 - (1 - t) * (1 - t),
            Ease.Jump => t < 1 ? 0 : 1,
            // Goes too far, and comes back.
            Ease.Bouncy => 1 + Mathf.Exp(-6 * t) * -Mathf.Cos(t * 14),
            _ => t * t * (3 - 2 * t)
        };
    }
}
