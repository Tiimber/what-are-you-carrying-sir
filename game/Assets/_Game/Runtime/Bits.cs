using UnityEngine;

namespace Wayc.Game
{
    /// <summary>Small things that fly out of something: sand, crumbs, foam, drops.</summary>
    public sealed class Bits : MonoBehaviour
    {
        [SerializeField] private Transform[] pool = new Transform[0];
        [SerializeField] private Vector3 direction = Vector3.up;
        [SerializeField] private float speed = 2, spread = .3f, life = 1;
        [Tooltip("Downwards, whichever way the thing itself is turned. Negative floats.")]
        [SerializeField] private float weight = 4;
        [Tooltip("How many come out each time.")]
        [SerializeField] private int amount = 10;
        [Tooltip("Over how many seconds.")]
        [SerializeField] private float during = .2f;
        private Vector3[] ways;
        private Vector3[] sizes;
        private float[] ages;
        private float left, due;
        private int next;

        private void Awake()
        {
            ways = new Vector3[pool.Length];
            sizes = new Vector3[pool.Length];
            ages = new float[pool.Length];
            for (int i = 0; i < pool.Length; i++) { sizes[i] = pool[i].localScale; ages[i] = life; pool[i].gameObject.SetActive(false); }
        }

        /// <param name="times">1 is the usual amount.</param>
        public void Burst(float times = 1) => left = amount * times;

        public void Stop()
        {
            left = 0;
            for (int i = 0; i < pool.Length; i++) { ages[i] = life; pool[i].gameObject.SetActive(false); }
        }

        private void Update()
        {
            due += left > 0 ? Time.deltaTime * amount / during : 0;
            while (due >= 1 && left > 0)
            {
                due--; left--;
                next = (next + 1) % pool.Length;
                ages[next] = 0;
                ways[next] = (direction.normalized + Random.insideUnitSphere * spread) * speed * Random.Range(.75f, 1.2f);
                pool[next].SetLocalPositionAndRotation(Random.insideUnitSphere * spread * .15f, Random.rotation);
                pool[next].gameObject.SetActive(true);
            }
            if (left <= 0) due = 0;
            Vector3 down = transform.InverseTransformDirection(Vector3.down) * weight;
            for (int i = 0; i < pool.Length; i++)
            {
                if (ages[i] >= life) continue;
                ages[i] += Time.deltaTime;
                if (ages[i] >= life) { pool[i].gameObject.SetActive(false); continue; }
                ways[i] += down * Time.deltaTime;
                pool[i].localPosition += ways[i] * Time.deltaTime;
                float old = ages[i] / life;
                pool[i].localScale = sizes[i] * (Mathf.Clamp01(old * 12) * Mathf.Clamp01((1 - old) * 4));
            }
        }
    }
}
