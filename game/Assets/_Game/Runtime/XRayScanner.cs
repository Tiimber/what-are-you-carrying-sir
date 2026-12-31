using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Wayc.Game
{
    /// <summary>
    /// The machine. Looks along its own forward axis at everything below <see cref="contents"/> and shows the
    /// result on a monitor. Draws no pixel twice for lighting or sorting, so a full bag stays cheap on a phone.
    /// </summary>
    public sealed class XRayScanner : MonoBehaviour
    {
        private static readonly int ObjectId = Shader.PropertyToID("_XRayObject");
        private static readonly int ViewProjectionId = Shader.PropertyToID("_XRayViewProjection");
        private static readonly int MaterialId = Shader.PropertyToID("_XRayMaterial");
        private static readonly int OriginId = Shader.PropertyToID("_XRayOrigin");
        private static readonly int DirectionId = Shader.PropertyToID("_XRayDirection");
        private static readonly int ScanId = Shader.PropertyToID("_Scan");
        private static readonly int VisibleId = Shader.PropertyToID("_Visible");

        [SerializeField] private Shader thicknessShader;
        [SerializeField] private Renderer monitor;
        [SerializeField] private Transform contents;
        [Tooltip("Width and height of the scanned area.")]
        [SerializeField] private Vector2 area = new Vector2(7, 4.2f);
        [SerializeField] private float range = 8;
        [SerializeField, Range(256, 2048)] private int pixelsHigh = 1024;

        private readonly bool[] visible = { true, true, true, true };
        private Material thickness;
        private RenderTexture scan;
        private CommandBuffer commands;
        private MaterialPropertyBlock properties;
        private MaterialPropertyBlock monitorProperties;

        public event Action<XRayMaterial, bool> VisibilityChanged;

        public bool IsVisible(XRayMaterial material) => visible[(int)material];

        public void SetVisible(XRayMaterial material, bool show)
        {
            if (visible[(int)material] == show) return;
            visible[(int)material] = show;
            VisibilityChanged?.Invoke(material, show);
        }

        public void ShowAll()
        {
            for (int i = 0; i < visible.Length; i++) SetVisible((XRayMaterial)i, true);
        }

        private void OnEnable()
        {
            thickness = new Material(thicknessShader) { hideFlags = HideFlags.HideAndDontSave };
            int width = Mathf.RoundToInt(pixelsHigh * area.x / area.y);
            scan = new RenderTexture(width, pixelsHigh, 0, RenderTextureFormat.ARGBHalf, RenderTextureReadWrite.Linear)
            {
                name = "X-ray scan", antiAliasing = 4, filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp
            };
            commands = new CommandBuffer { name = "X-ray" };
            properties = new MaterialPropertyBlock();
            monitorProperties = new MaterialPropertyBlock();
        }

        private void OnDisable()
        {
            commands.Release();
            scan.Release();
            Destroy(scan);
            Destroy(thickness);
        }

        private void LateUpdate()
        {
            Matrix4x4 view = Matrix4x4.Scale(new Vector3(1, 1, -1)) * Matrix4x4.TRS(transform.position, transform.rotation, Vector3.one).inverse;
            Matrix4x4 projection = Matrix4x4.Ortho(-area.x / 2, area.x / 2, -area.y / 2, area.y / 2, 0, range);

            commands.Clear();
            commands.SetRenderTarget(scan);
            commands.ClearRenderTarget(false, true, Color.clear);
            commands.SetGlobalMatrix(ViewProjectionId, GL.GetGPUProjectionMatrix(projection, true) * view);
            // Depths are measured from the middle of the range, where half floats are most precise.
            commands.SetGlobalVector(OriginId, transform.position + transform.forward * range / 2);
            commands.SetGlobalVector(DirectionId, transform.forward);
            foreach (XRayPart part in contents.GetComponentsInChildren<XRayPart>())
            {
                Mesh mesh = part.Mesh;
                Matrix4x4 matrix = part.transform.localToWorldMatrix;
                properties.SetMatrix(ObjectId, matrix);
                properties.SetVector(MaterialId, part.Channel);
                for (int i = 0; i < mesh.subMeshCount; i++) commands.DrawMesh(mesh, matrix, thickness, i, 0, properties);
            }
            Graphics.ExecuteCommandBuffer(commands);

            monitorProperties.SetTexture(ScanId, scan);
            monitorProperties.SetVector(VisibleId, new Vector4(
                visible[0] ? 1 : 0, visible[1] ? 1 : 0, visible[2] ? 1 : 0, visible[3] ? 1 : 0));
            monitor.SetPropertyBlock(monitorProperties);
        }
    }
}
