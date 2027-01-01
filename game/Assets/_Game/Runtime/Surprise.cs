using UnityEngine;

namespace Wayc.Game
{
    /// <summary>Something that was not supposed to be in there. Changes nothing, apart from the day.</summary>
    public sealed class Surprise : MonoBehaviour
    {
        public enum Way { Drop, Flutter, Pop }

        [Tooltip("The key of what its owner says about it.")]
        [SerializeField] private string id;
        [SerializeField] private Way way;
        [Tooltip("Where it ends up, seen from the item.")]
        [SerializeField] private Vector3 beside = new Vector3(1.2f, .5f, 0);
        [SerializeField] private Transform[] wings = new Transform[0];
        [SerializeField] private Noise noise = Noise.Rustle;
        [Tooltip("Far too much foam.")]
        [SerializeField] private bool foams;
        private Vector3 from, size;
        private float age;

        public string Id => id;
        public Noise Noise => noise;
        public bool Foams => foams;
        public bool Happened { get; private set; }

        public void Appear()
        {
            Happened = true;
            from = transform.localPosition;
            size = transform.localScale;
            age = 0;
            transform.localScale = Vector3.zero;
            gameObject.SetActive(true);
        }

        /// <summary>It does not go back in. Nobody knows how it got there.</summary>
        public void Leave() => gameObject.SetActive(false);

        private void Update()
        {
            age += Time.deltaTime;
            float out_ = 1 - Mathf.Exp(-4 * age), settle = Mathf.Exp(-1.6f * age);
            transform.localScale = size * Mathf.Min(1, age * 5) * (way == Way.Pop ? 1 + Mathf.Sin(age * 16) * settle * .25f : 1);
            switch (way)
            {
                case Way.Drop:
                    transform.localPosition = Vector3.Lerp(from, beside, out_) + Vector3.forward * (Mathf.Sin(Mathf.Min(1, age) * Mathf.PI) * .5f);
                    transform.localRotation = Quaternion.Euler(Mathf.Sin(age * 3) * 24 * settle, Mathf.Sin(age * 2.3f) * 40 * settle + 6, Mathf.Sin(age * 3.7f) * 18 * settle);
                    break;
                case Way.Pop:
                    transform.localPosition = Vector3.Lerp(from, beside, out_);
                    break;
                case Way.Flutter:
                    // Towards the lamp, which is somewhere above you.
                    transform.localPosition = Vector3.Lerp(from, beside, out_) + new Vector3(Mathf.Sin(age * 2.1f) * .7f, Mathf.Sin(age * 5.3f) * .2f, Mathf.Cos(age * 1.7f) * .6f);
                    transform.localRotation = Quaternion.Euler(0, age * 80 + Mathf.Sin(age * 4) * 60, 0);
                    for (int i = 0; i < wings.Length; i++) wings[i].localRotation = Quaternion.Euler(0, 0, (i % 2 == 0 ? 1 : -1) * (20 + 50 * Mathf.Sin(age * 46)));
                    break;
            }
        }
    }
}
