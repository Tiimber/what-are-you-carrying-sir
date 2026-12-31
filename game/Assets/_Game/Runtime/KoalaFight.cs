using UnityEngine;

namespace Wayc.Game
{
    /// <summary>Two koalas who disagree. They take turns, because they are not animals.</summary>
    public sealed class KoalaFight : MonoBehaviour
    {
        private const float Punch = .55f;
        private const int Round = 9;

        [Tooltip("The left one and the right one. Each faces the other along its own X.")]
        [SerializeField] private Transform[] bodies;
        [SerializeField] private Transform[] heads;
        [Tooltip("Left koala's two arms, then the right one's.")]
        [SerializeField] private Transform[] arms;

        private void Update()
        {
            float beat = Time.time / Punch;
            int count = Mathf.FloorToInt(beat), inRound = count % (Round + 6), attacker = count % 2;
            // Pulls back slowly and hits fast.
            float t = beat - count, reach = t < .55f ? -.35f * t / .55f : Mathf.Sin((t - .55f) / .45f * Mathf.PI), hit = t > .7f ? Mathf.Sin((t - .7f) / .3f * Mathf.PI) : 0;
            bool fighting = inRound < Round;
            int loser = (count / (Round + 6)) % 2;
            for (int i = 0; i < 2; i++)
            {
                bool attacks = fighting && attacker == i, isHit = fighting && attacker != i;
                float down = 0;
                if (!fighting && i == loser)
                {
                    float since = inRound - Round + t;
                    down = since < 1 ? since * since : since > 5 ? 6 - since : 1;
                }
                bodies[i].localRotation = Quaternion.Euler(0, 0, (attacks ? -9 * reach : 0) + (isHit ? 10 * hit : 0) + 88 * down);
                heads[i].localRotation = Quaternion.Euler(0, isHit ? 25 * hit : 0, (isHit ? 28 * hit : 0) + Mathf.Sin(Time.time * 3 + i) * 3);
                bool cheers = !fighting && i != loser;
                for (int a = 0; a < 2; a++)
                {
                    bool swings = attacks && (count / 2 + a) % 2 == 0;
                    float raise = cheers ? 150 + 12 * Mathf.Sin(Time.time * 14 + a * 2) : swings ? 62 + 45 * reach : 48;
                    arms[i * 2 + a].localRotation = Quaternion.Euler(0, 0, raise);
                }
            }
        }
    }
}
