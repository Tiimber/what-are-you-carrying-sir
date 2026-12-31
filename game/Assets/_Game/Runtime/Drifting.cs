using UnityEngine;

namespace Wayc.Game
{
    /// <summary>Goes the same way for ever: clouds, and gulls that are flying in the other direction.</summary>
    public sealed class Drifting : MonoBehaviour
    {
        [SerializeField] private Vector3 travel = new Vector3(40, 0, 0);
        [SerializeField] private float seconds = 30;
        [SerializeField] private float delay;
        [SerializeField] private float bob;
        [Tooltip("Flapped, if there are any.")]
        [SerializeField] private Transform[] wings = new Transform[0];
        private Vector3 start;

        private void Awake() => start = transform.localPosition;

        private void Update()
        {
            float t = Time.time + delay;
            transform.localPosition = start + travel * Mathf.Repeat(t / seconds, 1) + Vector3.up * (Mathf.Sin(t * 2.3f) * bob);
            for (int i = 0; i < wings.Length; i++) wings[i].localRotation = Quaternion.Euler(0, 0, (i == 0 ? -1 : 1) * (12 + 38 * Mathf.Sin(t * 13)));
        }
    }
}
