using UnityEngine;

namespace Wayc.Game
{
    /// <summary>Hops by, very pleased with itself, and falls flat on its face.</summary>
    public sealed class Kangaroo : MonoBehaviour
    {
        private const int Hops = 5;
        private const float HopTime = .62f, FallTime = .55f, LieTime = 2.2f, RiseTime = .7f;

        [Tooltip("Everything except the shadow it does not have. Turned around the feet.")]
        [SerializeField] private Transform body;
        [SerializeField] private Transform tail;
        [SerializeField] private Transform[] legs;
        [SerializeField] private float hop = 2.1f, height = 1.7f, distance = 26;
        private Vector3 start;
        private float clock, travelled;

        private void Awake() => start = transform.localPosition;

        private void Update()
        {
            clock += Time.deltaTime;
            float hopping = Hops * HopTime, up = 0, pitch = 0, legsBack = 0, wag = 0, forward = travelled;
            if (clock < hopping)
            {
                float t = clock / HopTime % 1;
                up = 4 * t * (1 - t) * height;
                pitch = Mathf.Lerp(-14, 16, t);
                legsBack = Mathf.Sin(t * Mathf.PI) * 55;
                wag = Mathf.Cos(t * Mathf.PI * 2) * 18;
                forward += clock / HopTime * hop;
            }
            else
            {
                float t = clock - hopping;
                forward += Hops * hop + Mathf.Clamp01(t / FallTime) * 1.1f;
                if (t < FallTime) { float f = t / FallTime; pitch = 92 * f * f; up = Mathf.Sin(f * Mathf.PI) * .7f; legsBack = 40 * f; }
                else if (t < FallTime + LieTime)
                {
                    float f = t - FallTime;
                    pitch = 92 - 7 * Mathf.Abs(Mathf.Sin(f * 9)) * Mathf.Exp(-f * 4);
                    // Still thinks it is hopping.
                    legsBack = 40 + 25 * Mathf.Sin(f * 16) * Mathf.Clamp01(1.6f - f);
                    wag = f > 1.7f ? 25 * Mathf.Sin(f * 20) : 0;
                }
                else if (t < FallTime + LieTime + RiseTime) { float f = (t - FallTime - LieTime) / RiseTime; pitch = 92 * (1 - f); legsBack = 40 * (1 - f); }
                else
                {
                    travelled = forward;
                    if (travelled > distance) travelled = 0;
                    clock = 0;
                }
            }
            transform.localPosition = start + new Vector3(forward, up, 0);
            body.localRotation = Quaternion.Euler(0, 0, -pitch);
            tail.localRotation = Quaternion.Euler(0, 0, wag);
            foreach (Transform leg in legs) leg.localRotation = Quaternion.Euler(0, 0, -legsBack);
        }
    }
}
