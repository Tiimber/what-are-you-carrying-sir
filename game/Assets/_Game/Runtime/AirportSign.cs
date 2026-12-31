using TMPro;
using UnityEngine;

namespace Wayc.Game
{
    /// <summary>Anything around the checkpoint with the airport's name on it. Changes when you are sent somewhere else.</summary>
    public sealed class AirportSign : MonoBehaviour
    {
        [SerializeField] private TMP_Text text;
        [Tooltip("{0} is the name, {1} the code and {2} the X-ray machine.")]
        [SerializeField] private string format;

        public void Show(AirportDefinition airport) => text.text = string.Format(format, airport.DisplayName, airport.Code, airport.MachineName);
    }
}
