using UnityEngine;

namespace Wayc.Game
{
    /// <summary>A tray for one item that has to go through the machine alone.</summary>
    public sealed class Tray : MonoBehaviour
    {
        [SerializeField] private Transform floor;

        public BagItem Item { get; private set; }

        public void Hold(BagItem item)
        {
            Item = item;
            item.Touchable = true;
            item.MoveTo(floor, Vector3.zero, Quaternion.identity);
        }

        public BagItem Release()
        {
            BagItem item = Item;
            Item = null;
            return item;
        }
    }
}
