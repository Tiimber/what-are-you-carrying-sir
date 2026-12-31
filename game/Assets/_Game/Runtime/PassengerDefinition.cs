using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Wayc.Rules;

namespace Wayc.Game
{
    /// <summary>Who someone is and what they tend to pack.</summary>
    [CreateAssetMenu(menuName = "Wayc/Passenger")]
    public sealed class PassengerDefinition : ScriptableObject
    {
        [Serializable]
        public struct Belonging
        {
            public ItemDefinition item;
            [Range(0, 1)] public float probability;
            [Min(1)] public int maxAmount;
        }

        [SerializeField] private string displayName;
        [SerializeField] private Belonging[] belongings = Array.Empty<Belonging>();
        [SerializeField] private ItemDefinition[] contraband = Array.Empty<ItemDefinition>();
        [SerializeField, Range(0, 1)] private float contrabandChance = 0.5f;

        public string DisplayName => displayName;
        public IEnumerable<ItemDefinition> AllItems => belongings.Select(b => b.item).Concat(contraband);

        public PackingList CreatePackingList() => new PackingList(
            belongings.Select(b => new PackingList.Entry(b.item.Spec, b.probability, b.maxAmount)).ToList(),
            contraband.Select(c => c.Spec).ToList(), contrabandChance);
    }
}
