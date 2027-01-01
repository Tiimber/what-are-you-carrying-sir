using UnityEngine;
using Wayc.Rules;

namespace Wayc.Game
{
    [CreateAssetMenu(menuName = "Wayc/Item")]
    public sealed class ItemDefinition : ScriptableObject
    {
        [SerializeField] private string displayName;
        [Tooltip("Outer size in decimetres. Y is up when the item lies in a bag.")]
        [SerializeField] private Vector3 size = Vector3.one;
        [Tooltip("What kind of thing it is. The mission decides what to do with that kind.")]
        [SerializeField] private Threat threat;
        [SerializeField] private bool requiresTray;
        [Tooltip("Sits on a head rather than in a bag, where people are scanned as well.")]
        [SerializeField] private bool hat;
        [Tooltip("Packed together with it, if its owner has one. A doctor's note, for medicine.")]
        [SerializeField] private ItemDefinition paper;
        [Tooltip("The origin is the middle of the item's underside.")]
        [SerializeField] private GameObject prefab;
        private ItemSpec spec;

        public string DisplayName => displayName;
        public GameObject Prefab => prefab;
        public Vector3 Size => size;
        public ItemDefinition Paper => paper;
        public ItemSpec Spec => spec ??= new ItemSpec(name, size.x, size.y, size.z, threat, requiresTray, hat);

        private void OnValidate() => spec = null;
    }
}
