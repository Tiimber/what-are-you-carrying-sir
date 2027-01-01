using System;
using UnityEngine;

namespace Wayc.Game
{
    /// <summary>Something without a screen that does something when you tap it in your hand.</summary>
    public abstract class Gadget : MonoBehaviour
    {
        [Tooltip("Turns up the first time it is used, if it is one of the rare ones.")]
        [SerializeField] private Surprise surprise;

        [Tooltip("After how many times something larger happens. 0 is never.")]
        [SerializeField] private int patience;
        [SerializeField] private Effect finale;
        private int times;

        /// <summary>Something that others than the item itself will notice.</summary>
        public event Action<Effect> Happened;

        public Surprise Surprise => surprise;
        /// <summary>Being used right now, rather than just held.</summary>
        public bool IsOn { get; protected set; }
        /// <summary>The room it takes up in use, around its origin. Null when that is no different.</summary>
        public virtual Bounds? Spread => null;

        public abstract void Use(Sounds sounds);

        /// <summary>It has been used once more, and some things can only take so much.</summary>
        public void Wear() { if (patience > 0 && ++times % patience == 0) Cause(finale); }

        /// <summary>Put down, or taken away.</summary>
        public virtual void Stop(Sounds sounds) => IsOn = false;

        protected void Cause(Effect effect) => Happened?.Invoke(effect);
    }
}
