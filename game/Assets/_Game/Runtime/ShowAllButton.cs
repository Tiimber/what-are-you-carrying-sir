using UnityEngine;

namespace Wayc.Game
{
    /// <summary>The button below the lamps. Brings back every material that is hidden.</summary>
    public sealed class ShowAllButton : MonoBehaviour
    {
        [SerializeField] private XRayScanner scanner;
        [Tooltip("What moves when it is pressed.")]
        [SerializeField] private Transform cap;
        private Vector3 rest;
        private float press;

        public void Press()
        {
            scanner.ShowAll();
            press = 1;
        }

        private void Awake() => rest = cap.localPosition;

        private void Update()
        {
            press = Mathf.MoveTowards(press, 0, Time.deltaTime * 5);
            cap.localPosition = rest + new Vector3(0, 0, press * .06f);
        }
    }
}
