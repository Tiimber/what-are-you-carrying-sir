using UnityEngine;

namespace Wayc.Game
{
    /// <summary>Turns the checkpoint into another airport. Best done while the TV fills the view.</summary>
    public sealed class Surroundings : MonoBehaviour
    {
        [SerializeField] private AirportDefinition first;
        [SerializeField] private Tv tv;
        [SerializeField] private CameraRig rig;
        private AirportDefinition current;
        private Hall hall;

        private void Awake() => Show(first);

        public void Show(AirportDefinition airport)
        {
            if (airport == current) return;
            current = airport;
            if (hall != null) Destroy(hall.gameObject);
            hall = Instantiate(airport.Hall);
            tv.transform.position = hall.Tv;
            rig.Aside = hall.Officer;
            foreach (AirportSign sign in FindObjectsByType<AirportSign>(FindObjectsInactive.Include)) sign.Show(airport);
            foreach (AirportPaint paint in FindObjectsByType<AirportPaint>(FindObjectsInactive.Include)) paint.Show(airport);
        }
    }
}
