using UnityEngine;

namespace Wayc.Game
{
    /// <summary>The room at one airport, with its window and whatever goes on outside. Says where the rest should be.</summary>
    public sealed class Hall : MonoBehaviour
    {
        [Tooltip("Where the TV hangs.")]
        [SerializeField] private Vector3 tv;
        [Tooltip("How far to the right the officer stands. The further, the more to the left the machine ends up.")]
        [SerializeField] private float officer;

        public Vector3 Tv => tv;
        public float Officer => officer;
    }
}
