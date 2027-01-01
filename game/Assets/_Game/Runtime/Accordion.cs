using UnityEngine;

namespace Wayc.Game
{
    /// <summary>A wallet with everything its owner has ever bought in it, on paper, and a little more for every tap.</summary>
    public sealed class Accordion : Gadget
    {
        [SerializeField] private Transform flap;
        [Tooltip("Each one hangs on the one before it.")]
        [SerializeField] private Transform[] joints;
        [SerializeField] private float flapAngle = 165;
        [SerializeField] private Bounds opened;
        private float[] out_;
        private float angle;
        private int pulled;

        public override Bounds? Spread => IsOn ? opened : (Bounds?)null;

        private void Awake()
        {
            out_ = new float[joints.Length];
            foreach (Transform joint in joints) joint.gameObject.SetActive(false);
        }

        public override void Use(Sounds sounds)
        {
            bool done = pulled > joints.Length;
            pulled = done ? 0 : pulled == 0 ? 2 : pulled + 3;
            IsOn = !done;
            sounds.Play(Noise.Rustle);
        }

        public override void Stop(Sounds sounds)
        {
            base.Stop(sounds);
            pulled = 0;
        }

        private void Update()
        {
            if (!IsOn && angle < .1f) return;
            angle = Mathf.Lerp(angle, IsOn ? flapAngle : 0, 1 - Mathf.Exp(-8 * Time.deltaTime));
            flap.localRotation = Quaternion.Euler(0, 0, angle);
            for (int i = 0; i < joints.Length; i++)
            {
                out_[i] = Mathf.MoveTowards(out_[i], i < pulled ? 1 : 0, Time.deltaTime * (IsOn ? 2.2f - i * .1f : 9));
                joints[i].gameObject.SetActive(out_[i] > .01f);
                float way = i % 2 == 0 ? 1 : -1, eased = Mathf.SmoothStep(0, 1, out_[i]);
                // Never quite flat: it has been in a back pocket.
                joints[i].localRotation = Quaternion.Euler(way * Mathf.Lerp(i == 0 ? 90 : 176, 24 + 4 * Mathf.Sin(Time.time * 1.7f + i), eased), 0, 0);
            }
        }
    }
}
