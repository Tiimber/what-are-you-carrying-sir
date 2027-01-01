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

        [Tooltip("Makes up a new name, face and passport every time. The fields below are then ignored.")]
        [SerializeField] private bool anyone;
        [Tooltip("0 only answers when they must, 1 has told everybody in the queue.")]
        [SerializeField, Range(0, 1)] private float talkative = Person.Ordinary;
        [SerializeField] private string displayName;
        [SerializeField] private string nationality;
        [SerializeField] private string dateOfBirth;
        [SerializeField] private string idPhrase;
        [SerializeField] private Appearance appearance = new Appearance();
        [SerializeField] private Book[] books = Array.Empty<Book>();
        [SerializeField] private Belonging[] belongings = Array.Empty<Belonging>();
        [SerializeField] private ItemDefinition[] contraband = Array.Empty<ItemDefinition>();
        [SerializeField, Range(0, 1)] private float contrabandChance = 0.5f;

        /// <summary>There is only one of them.</summary>
        public bool IsSomebody => !anyone;
        public IEnumerable<ItemDefinition> AllItems => belongings.Select(b => b.item).Concat(contraband).SelectMany(i => i.Paper != null ? new[] { i, i.Paper } : new[] { i });

        public Person CreatePerson(SeededRandom random) =>
            anyone ? Person.Random(random) : new Person(displayName, nationality, dateOfBirth, idPhrase, appearance, books, talkative: talkative);

        public PackingList CreatePackingList() => new PackingList(
            belongings.Select(b => new PackingList.Entry(b.item.Spec, b.probability, b.maxAmount)).ToList(),
            contraband.Select(c => c.Spec).ToList(), contrabandChance);
    }
}
