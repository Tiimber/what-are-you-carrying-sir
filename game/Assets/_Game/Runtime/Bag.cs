using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Wayc.Rules;

namespace Wayc.Game
{
    /// <summary>A bag in the world. Knows its lid and the space inside it.</summary>
    public sealed class Bag : MonoBehaviour
    {
        [Tooltip("The origin is the middle of the floor inside the bag.")]
        [SerializeField] private Transform interior;
        [SerializeField] private Vector3 interiorSize = new Vector3(5, 1.5f, 3.2f);
        [SerializeField] private Transform lid;
        [SerializeField] private float openAngle = 105;

        public void Pack(PassengerDefinition passenger, int seed)
        {
            var random = new SeededRandom(seed);
            PackedBag packed = BagPacker.Pack(passenger.CreatePackingList().Roll(random),
                interiorSize.x, interiorSize.y, interiorSize.z, random);
            Dictionary<ItemSpec, ItemDefinition> definitions = passenger.AllItems.Distinct().ToDictionary(i => i.Spec);
            foreach (Placement p in packed.Placements)
            {
                GameObject item = Instantiate(definitions[p.Item].Prefab, interior);
                item.transform.SetLocalPositionAndRotation(new Vector3(p.X, p.Y, p.Z), Quaternion.Euler(0, p.YawDegrees, 0));
            }
        }

        public void SetOpen(bool open) => lid.localRotation = Quaternion.Euler(open ? openAngle : 0, 0, 0);
    }
}
