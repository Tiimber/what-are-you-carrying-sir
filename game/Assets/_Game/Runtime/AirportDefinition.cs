using UnityEngine;

namespace Wayc.Game
{
    /// <summary>A place to work. The name is a parody of a real airport and has to be readable around the checkpoint.</summary>
    [CreateAssetMenu(menuName = "Wayc/Airport")]
    public sealed class AirportDefinition : ScriptableObject
    {
        [SerializeField] private string displayName;
        [SerializeField] private string code;
        [SerializeField] private string machineName;
        [Tooltip("The room, the window and what goes on outside.")]
        [SerializeField] private Hall hall;
        [SerializeField] private Color accent = Color.blue;
        [SerializeField] private Color machineColour = Color.white;

        public string DisplayName => displayName;
        public string Code => code;
        public string MachineName => machineName;
        public Hall Hall => hall;
        public Color Accent => accent;
        public Color MachineColour => machineColour;
    }
}
