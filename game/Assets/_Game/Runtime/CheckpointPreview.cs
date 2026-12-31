using UnityEngine;

namespace Wayc.Game
{
    /// <summary>Fills the scene with one scanned and one opened bag, to judge the look before there is a game.</summary>
    public sealed class CheckpointPreview : MonoBehaviour
    {
        [SerializeField] private PassengerDefinition passenger;
        [SerializeField] private Bag scannedBag;
        [SerializeField] private Bag openBag;
        [SerializeField] private int seed = 0;

        private void Start()
        {
            scannedBag.Pack(passenger, seed);
            scannedBag.SetOpen(false);
            openBag.Pack(passenger, seed);
            openBag.SetOpen(true);
        }
    }
}
