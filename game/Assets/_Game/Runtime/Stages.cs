using UnityEngine;

namespace Wayc.Game
{
    /// <summary>Something that there is less of every time, or more of a mess. It stays that way.</summary>
    public sealed class Stages : Gadget
    {
        [SerializeField] private GameObject[] stages;
        [SerializeField] private Noise noise;
        [SerializeField] private Bits bits;
        [Tooltip("Eaten, and noted as tested.")]
        [SerializeField] private bool food;
        private int stage;
        private float jolt;

        /// <summary>Crisps are, cheese is not.</summary>
        public bool IsCrunchy => noise == Noise.Crunch;

        public bool Touched => stage > 0;

        private void Awake() => Show();

        private void Show()
        {
            for (int i = 0; i < stages.Length; i++) stages[i].SetActive(i == stage);
        }

        public override void Use(Sounds sounds)
        {
            jolt = 1;
            bool more = stage < stages.Length - 1;
            // Says something about the first bite and about the last, but not about every crumb.
            IsOn = more && (stage == 0 || stage == stages.Length - 2);
            if (!more) { sounds.Play(Noise.Clunk); return; }
            stage++;
            Show();
            sounds.Play(noise);
            if (bits != null) bits.Burst();
            if (food) Cause(Effect.Tasted);
        }

        private void Update()
        {
            if (jolt <= 0) return;
            jolt = Mathf.MoveTowards(jolt, 0, Time.deltaTime * 4);
            float press = Mathf.Sin(jolt * Mathf.PI) * .05f;
            foreach (GameObject step in stages) step.transform.localScale = new Vector3(1 + press, 1 - press, 1 + press);
        }
    }
}
