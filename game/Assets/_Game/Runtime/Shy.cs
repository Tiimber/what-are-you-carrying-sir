using UnityEngine;

namespace Wayc.Game
{
    /// <summary>Turns to look at you, but only while you are busy with something else.</summary>
    public sealed class Shy : MonoBehaviour
    {
        [SerializeField] private Transform[] heads;
        [SerializeField] private float turn = 180, step = 30;
        private CameraRig rig;
        private float turned;
        private bool wasBusy;

        private void Start() => rig = FindAnyObjectByType<CameraRig>();

        private void Update()
        {
            bool busy = rig != null && (rig.LookIntoBag || rig.AtMonitor || rig.AtTv);
            // One step closer every time you look up.
            if (busy && !wasBusy) turned = turned >= turn ? 0 : Mathf.Min(turn, turned + step);
            wasBusy = busy;
            if (!busy) return;
            for (int i = 0; i < heads.Length; i++) heads[i].localRotation = Quaternion.Euler(0, Mathf.Clamp(turned - i * 7, 0, turn), 0);
        }
    }
}
