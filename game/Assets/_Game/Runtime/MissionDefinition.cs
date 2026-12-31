using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Wayc.Rules;

namespace Wayc.Game
{
    /// <summary>A stretch of work: where, who comes and what is allowed there.</summary>
    [CreateAssetMenu(menuName = "Wayc/Mission")]
    public sealed class MissionDefinition : ScriptableObject
    {
        [SerializeField] private string displayName;
        [SerializeField] private AirportDefinition airport;
        [Tooltip("Shown on the TV before it starts, above the rules.")]
        [SerializeField, TextArea] private string briefing;
        [Tooltip("What to look out for. Whatever is not mentioned is allowed.")]
        [SerializeField] private Rule[] rules = System.Array.Empty<Rule>();
        [SerializeField] private bool laptopsAlone = true;
        [Tooltip("How many of the laptops have pirated films on them. Only a problem if there is a rule about it.")]
        [SerializeField, Range(0, 1)] private float piracy;
        [Tooltip("How many of the laptops show an empty battery instead of starting.")]
        [SerializeField, Range(0, 1)] private float emptyBatteries;
        [Tooltip("Who comes, in order.")]
        [SerializeField] private PassengerDefinition[] cast;
        [Tooltip("The same seed gives the same people and bags. 0 is different every time.")]
        [SerializeField] private int seed;
        [Tooltip("Ends after the last passenger. A passenger who was handled wrongly comes again.")]
        [SerializeField] private bool tutorial;

        private Protocol protocol;

        public string DisplayName => displayName;
        public AirportDefinition Airport => airport;
        public string Briefing => briefing;
        public Protocol Protocol => protocol ??= new Protocol(rules, laptopsAlone);
        public float Piracy => piracy;
        public float EmptyBatteries => emptyBatteries;
        public IReadOnlyList<PassengerDefinition> Cast => cast;
        public int Seed => seed;
        public bool IsTutorial => tutorial;
        public IEnumerable<ItemDefinition> AllItems => cast.SelectMany(c => c.AllItems);

        private void OnValidate() => protocol = null;
    }
}
