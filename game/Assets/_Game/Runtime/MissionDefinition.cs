using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Wayc.Rules;

namespace Wayc.Game
{
    public enum LaptopRule { AsUsual, Alone, Together }

    /// <summary>A stretch of work: where, and who comes with what. What is allowed is up to the airport, unless the mission says otherwise.</summary>
    [CreateAssetMenu(menuName = "Wayc/Mission")]
    public sealed class MissionDefinition : ScriptableObject
    {
        [SerializeField] private string displayName;
        [SerializeField] private AirportDefinition airport;
        [Tooltip("Shown on the TV before it starts, above the rules.")]
        [SerializeField, TextArea] private string briefing;
        [Tooltip("Rules that only apply here. They replace the airport's rule about the same kind.")]
        [SerializeField] private Rule[] extraRules = System.Array.Empty<Rule>();
        [Tooltip("The airport's rules that do not apply here.")]
        [SerializeField] private Threat[] droppedRules = System.Array.Empty<Threat>();
        [SerializeField] private LaptopRule laptops;
        [Tooltip("How many of the laptops have pirated films on them. Only a problem if there is a rule about it.")]
        [SerializeField, Range(0, 1)] private float piracy;
        [Tooltip("How many of the laptops show an empty battery instead of starting.")]
        [SerializeField, Range(0, 1)] private float emptyBatteries;
        [Tooltip("What goes wrong with the machine halfway through the shift.")]
        [SerializeField] private MachineFault fault;
        [Tooltip("What the supervisor says when it does.")]
        [SerializeField, TextArea] private string faultNotice;
        [Tooltip("How many of the passengers have nothing with them that is forbidden here, whatever they usually pack.")]
        [SerializeField, Range(0, 1)] private float honest;
        [Tooltip("Who comes. In a tutorial in this order, otherwise mixed: people with a name of their own come once.")]
        [SerializeField] private PassengerDefinition[] cast;
        [Tooltip("Comes last of all when it is part of the career. Usually nobody.")]
        [SerializeField] private PassengerDefinition finale;
        [Tooltip("Comes in the middle of the shift when it is part of the career. Usually nobody.")]
        [SerializeField] private PassengerDefinition halfway;
        [Tooltip("What two who travel together can have shared between them.")]
        [SerializeField] private ItemDefinition[] halves = System.Array.Empty<ItemDefinition>();
        [Tooltip("The same seed gives the same people and bags. 0 is different every time.")]
        [SerializeField] private int seed;
        [Tooltip("Ends after the last passenger. A passenger who was handled wrongly comes again.")]
        [SerializeField] private bool tutorial;

        private Protocol protocol;

        public string DisplayName => displayName;
        public AirportDefinition Airport => airport;
        public string Briefing => briefing;
        public Protocol Protocol => protocol ??= airport.Protocol.With(extraRules, droppedRules, laptops == LaptopRule.AsUsual ? (bool?)null : laptops == LaptopRule.Alone);
        public float Piracy => piracy;
        public float EmptyBatteries => emptyBatteries;
        public MachineFault Fault => fault;
        public string FaultNotice => faultNotice;
        public float Honest => honest;
        public IReadOnlyList<PassengerDefinition> Cast => cast;
        public PassengerDefinition Finale => finale;
        public PassengerDefinition Halfway => halfway;
        /// <summary>Whether it is your own suitcase that they have with them.</summary>
        public bool IsYours(PassengerDefinition passenger) => passenger != null && (passenger == finale || passenger == halfway);
        public IReadOnlyList<ItemDefinition> Halves => halves;
        public int Seed => seed;
        public bool IsTutorial => tutorial;
        public IEnumerable<ItemDefinition> AllItems => cast.Append(finale).Append(halfway).Where(c => c != null).SelectMany(c => c.AllItems).Concat(halves);

        /// <summary>Mistakes in words, for the log. Those of the same kind share a line.</summary>
        public string Describe(IEnumerable<Mistake> mistakes) =>
            string.Join("\n", mistakes.GroupBy(m => Lines.Log(m.Kind, Protocol.For(m.Threat)), NameOf).Select(g => $"{string.Join(", ", g)}: {g.Key}"));

        private string NameOf(Mistake mistake)
        {
            string name = AllItems.First(i => i.Spec == mistake.Item).DisplayName.Split(',')[0];
            return mistake.Threat == mistake.Item.Threat ? name : name + mistake.Threat switch
            {
                Threat.Piracy => " (or what was on it)",
                Threat.Drugs when mistake.Item.Id is "PillBottle" or "CoughSyrup" => " (which was not what it said)",
                Threat.Undocumented => " (without a valid note)",
                Threat.Forged => " (with a false note)",
                Threat.None => "",
                _ => " (or what was in it)"
            };
        }

        private void OnValidate() => protocol = null;
    }
}
