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
        [Tooltip("The origin is the middle of the item's underside.")]
        [SerializeField] private GameObject prefab;
        private ItemSpec spec;

        public string DisplayName => displayName;
        public GameObject Prefab => prefab;
        public Vector3 Size => size;
        public ItemSpec Spec => spec ??= new ItemSpec(name, size.x, size.y, size.z, threat, requiresTray);

        private void OnValidate() => spec = null;
    }
}
