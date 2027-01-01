using UnityEngine;
using Wayc.Rules;

namespace Wayc.Game
{
    /// <summary>A place to work. The name is a parody of a real airport and has to be readable around the checkpoint.</summary>
    [CreateAssetMenu(menuName = "Wayc/Airport")]
    public sealed class AirportDefinition : ScriptableObject
    {
        [SerializeField] private string displayName;
        [SerializeField] private string code;
        [SerializeField] private string machineName;
        [Tooltip("What the machine can do, from 1 to 10.")]
        [SerializeField, Range(1, Machine.Levels)] private int machineLevel = 1;
        [Tooltip("Degrees north and east.")]
        [SerializeField] private float latitude, longitude;
        [Tooltip("What to look out for. Whatever is not mentioned is allowed.")]
        [SerializeField] private Rule[] rules = System.Array.Empty<Rule>();
        [SerializeField] private bool laptopsAlone = true;
        [Tooltip("The room, the window and what goes on outside.")]
        [SerializeField] private Hall hall;
        [SerializeField] private Color accent = Color.blue;
        [SerializeField] private Color machineColour = Color.white;

        private Protocol protocol;

        public string DisplayName => displayName;
        public string Code => code;
        public string MachineName => machineName;
        public int MachineLevel => machineLevel;
        public float Latitude => latitude;
        public float Longitude => longitude;
        public Hall Hall => hall;
        public Color Accent => accent;
        public Color MachineColour => machineColour;
        public Protocol Protocol => protocol ??= new Protocol(rules, laptopsAlone);

        private void OnValidate() => protocol = null;
    }
}
