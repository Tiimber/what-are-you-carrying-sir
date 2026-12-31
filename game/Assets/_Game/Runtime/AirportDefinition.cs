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

        public string DisplayName => displayName;
        public string Code => code;
        public string MachineName => machineName;
    }
}
