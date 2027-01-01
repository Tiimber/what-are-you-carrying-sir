using TMPro;
using UnityEngine;

namespace Wayc.Game
{
    /// <summary>Bends a text around a bottle, also when it changes.</summary>
    [RequireComponent(typeof(TMP_Text))]
    public sealed class CurvedText : MonoBehaviour
    {
        [SerializeField] private float radius = 1;
        private TMP_Text text;

        private void Awake()
        {
            text = GetComponent<TMP_Text>();
            text.OnPreRenderText += Curve;
            text.SetAllDirty();
        }

        private void OnDestroy() => text.OnPreRenderText -= Curve;

        private void Curve(TMP_TextInfo info)
        {
            for (int i = 0; i < info.materialCount; i++)
            {
                Vector3[] points = info.meshInfo[i].vertices;
                for (int k = 0; k < points.Length; k++)
                {
                    float angle = points[k].x / radius;
                    points[k] = new Vector3(Mathf.Sin(angle) * radius, points[k].y, points[k].z + radius * (1 - Mathf.Cos(angle)));
                }
            }
        }
    }
}
