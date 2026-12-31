using UnityEngine;

namespace Wayc.Game
{
    /// <summary>A famous twisted tower that turns a little more when it is windy. It is always windy.</summary>
    public sealed class TwistingTower : MonoBehaviour
    {
        [Tooltip("From the ground up.")]
        [SerializeField] private Transform[] storeys;
        private float twist = 90, speed;

        private void Update()
        {
            float dt = Mathf.Min(Time.deltaTime, .05f), t = Time.time;
            float wind = 90 + 60 * Mathf.Sin(t * .7f) + (t % 13 > 9 ? 420 : 0);
            // A stiff spring, so that it swings past and back after every gust.
            speed += ((wind - twist) * 5 - speed * 1.1f) * dt;
            twist += speed * dt;
            for (int i = 0; i < storeys.Length; i++)
            {
                float part = (float)i / (storeys.Length - 1);
                storeys[i].localRotation = Quaternion.Euler(0, twist * part, speed * .012f * part);
            }
        }
    }
}
