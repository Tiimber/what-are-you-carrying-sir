using UnityEngine;

namespace Wayc.Game
{
    /// <summary>Tried on by the officer, to make sure.</summary>
    public sealed class Wearable : Gadget
    {
        [SerializeField] private Effect look = Effect.Shades;
        [Tooltip("Not in your hand while you wear it.")]
        [SerializeField] private GameObject thing;

        public override void Use(Sounds sounds)
        {
            IsOn = !IsOn;
            thing.SetActive(!IsOn);
            sounds.Play(Noise.Rustle);
            Cause(IsOn ? look : Effect.TakenOff);
        }

        public override void Stop(Sounds sounds)
        {
            if (!IsOn) return;
            base.Stop(sounds);
            thing.SetActive(true);
            Cause(Effect.TakenOff);
        }
    }
}
