using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using Wayc.Rules;

namespace Wayc.Game
{
    /// <summary>
    /// The camera of the machine. Looks along its own forward axis at everything below <see cref="contents"/> and shows
    /// the result on a monitor. Draws no pixel twice for lighting or sorting, so a full bag stays cheap on a phone.
    /// What can be done with the picture is up to <see cref="XRayMachine"/>.
    /// </summary>
    public sealed class XRayScanner : MonoBehaviour
    {
        private static readonly int ObjectId = Shader.PropertyToID("_XRayObject"), ViewProjectionId = Shader.PropertyToID("_XRayViewProjection"),
            MaterialId = Shader.PropertyToID("_XRayMaterial"), OriginId = Shader.PropertyToID("_XRayOrigin"), DirectionId = Shader.PropertyToID("_XRayDirection"), PeelId = Shader.PropertyToID("_XRayPeel"),
            ScanId = Shader.PropertyToID("_Scan"), VisibleId = Shader.PropertyToID("_Visible"), AlarmId = Shader.PropertyToID("_Alarm"), GreyId = Shader.PropertyToID("_Grey"),
            MirrorId = Shader.PropertyToID("_Mirror"), PowerId = Shader.PropertyToID("_Power"), EdgeId = Shader.PropertyToID("_Edge"), EdgeWidthId = Shader.PropertyToID("_EdgeWidth"), NoiseId = Shader.PropertyToID("_Noise");
        private const int PicturePass = 1, DensePass = 2, SmallPixelsHigh = 320, PrintPixelsHigh = 600;
        /// <summary>What absorbs more than this sets off the alarm.</summary>
        private const float TooDense = 4.6f;
        /// <summary>How far from the middle of the bag its outside is: seen from above, from the side, and turned.</summary>
        private const float HalfHeight = 1.15f, HalfDepth = 1.95f, HalfWidth = 2.8f;
        private static readonly Vector3 Middle = new Vector3(0, 1, 0);

        [SerializeField] private Shader thicknessShader;
        [SerializeField] private Renderer monitor;
        [SerializeField] private Transform contents;
        [Tooltip("Left in front of the side camera by the operator.")]
        [SerializeField] private Transform lunch;
        [Tooltip("Width and height of the scanned area.")]
        [SerializeField] private Vector2 area = new Vector2(7, 4.2f);
        [SerializeField] private float range = 8;

        private readonly bool[] visible = { true, true, true, true };
        private readonly List<XRayPart> parts = new List<XRayPart>();
        private Material thickness;
        private RenderTexture scan, smallScan, small, dense;
        private CommandBuffer commands;
        private MaterialPropertyBlock properties, look, smallLook;
        private bool sharp, askDense;
        private Action<bool> denseFound;

        public event Action<XRayMaterial, bool> VisibilityChanged;

        public Vector2 Area => area;
        public Transform Monitor => monitor.transform;
        /// <summary>A finer picture, which costs more to draw.</summary>
        public bool Sharp { get => sharp; set { if (sharp == value) return; sharp = value; MakeScan(); } }
        public bool MarksDense { get; set; }
        public bool HasSideView { get; set; }
        /// <summary>The view from the side is on the large screen, and the one from above on the small one.</summary>
        public bool Swapped { get; set; }
        public MachineFault Fault { get; set; }
        /// <summary>Dark while it is being restarted.</summary>
        public bool Off { get; set; }
        /// <summary>From 0, a whole bag, to 1, nothing left.</summary>
        public float Peeled { get; set; }
        /// <summary>Degrees around the upright axis of the picture.</summary>
        public float Turned { get; set; }
        /// <summary>How much closer than usual, and to which point of the picture.</summary>
        public float Zoom { get; set; } = 1;
        public Vector2 Focus { get; set; } = new Vector2(.5f, .5f);
        /// <summary>What the other camera sees. Null on a machine with only one.</summary>
        public Texture SmallPicture => small;
        private bool IsDark => Off || Fault == MachineFault.NoPicture;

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

        /// <summary>Tells whether the next picture contains anything that the rays cannot get through.</summary>
        public void LookForDense(Action<bool> found) { askDense = true; denseFound = found; }

        /// <summary>The picture as it is now, on paper. Whoever asks for it has to throw it away.</summary>
        public RenderTexture Print()
        {
            var paper = new RenderTexture(Mathf.RoundToInt(PrintPixelsHigh * area.x / area.y), PrintPixelsHigh, 0) { name = "X-ray print" };
            commands.Clear();
            Develop(paper, look, PicturePass);
            Graphics.ExecuteCommandBuffer(commands);
            return paper;
        }

        private void OnEnable()
        {
            thickness = new Material(thicknessShader) { hideFlags = HideFlags.HideAndDontSave };
            commands = new CommandBuffer { name = "X-ray" };
            properties = new MaterialPropertyBlock();
            look = new MaterialPropertyBlock();
            smallLook = new MaterialPropertyBlock();
            MakeScan();
            smallScan = NewScan(SmallPixelsHigh);
            small = new RenderTexture(Mathf.RoundToInt(SmallPixelsHigh * area.x / area.y), SmallPixelsHigh, 0) { name = "X-ray small screen" };
            dense = new RenderTexture(112, 68, 0, GraphicsFormat.R8G8B8A8_UNorm) { name = "X-ray alarm" };
        }

        private void OnDisable()
        {
            commands.Release();
            foreach (RenderTexture texture in new[] { scan, smallScan, small, dense })
            {
                texture.Release();
                Destroy(texture);
            }
            scan = null;
            Destroy(thickness);
        }

        private void MakeScan()
        {
            if (thickness == null) return;
            if (scan != null) { scan.Release(); Destroy(scan); }
            scan = NewScan((sharp ? 1800 : 1024) / (Application.isMobilePlatform ? 2 : 1));
        }

        private RenderTexture NewScan(int pixelsHigh) =>
            new RenderTexture(Mathf.RoundToInt(pixelsHigh * area.x / area.y), pixelsHigh, 0, RenderTextureFormat.ARGBHalf, RenderTextureReadWrite.Linear)
            {
                name = "X-ray scan", antiAliasing = 4, filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp
            };

        private void LateUpdate()
        {
            contents.GetComponentsInChildren(parts);
            commands.Clear();
            if (!IsDark)
            {
                Scan(scan, Swapped, true);
                if (HasSideView) Scan(smallScan, !Swapped, false);
            }
            Look(look, scan, sharp, !Swapped);
            monitor.SetPropertyBlock(look);
            if (HasSideView)
            {
                Look(smallLook, smallScan, false, Swapped);
                Develop(small, smallLook, PicturePass);
            }
            bool ask = askDense && !IsDark;
            if (ask) Develop(dense, look, DensePass);
            Graphics.ExecuteCommandBuffer(commands);
            if (!ask) return;
            askDense = false;
            Action<bool> found = denseFound;
            AsyncGPUReadback.Request(dense, 0, answer =>
            {
                if (answer.hasError || this == null) return;
                bool any = false;
                foreach (Color32 pixel in answer.GetData<Color32>()) any |= pixel.r > 127;
                found(any);
            });
        }

        /// <param name="aside">From the officer's side, instead of from above.</param>
        private void Scan(RenderTexture into, bool aside, bool handled)
        {
            (Vector3 eye, Quaternion direction) = Eye(aside);
            commands.SetRenderTarget(into);
            commands.ClearRenderTarget(false, true, Color.clear);
            commands.SetGlobalMatrix(ViewProjectionId, GL.GetGPUProjectionMatrix(Projection(handled), true) * View(eye, direction));
            // Depths are measured from the middle of the range, where half floats are most precise.
            commands.SetGlobalVector(OriginId, eye + direction * Vector3.forward * range / 2);
            commands.SetGlobalVector(DirectionId, direction * Vector3.forward);
            float outside = Mathf.Lerp(aside ? HalfDepth : HalfHeight, HalfWidth, Mathf.Abs(Mathf.Sin(Turned * Mathf.Deg2Rad))) + .05f;
            commands.SetGlobalFloat(PeelId, handled && Peeled > 0 ? Mathf.Lerp(-outside, outside, Peeled) : -1000);
            Matrix4x4 turn = handled ? Turn : Matrix4x4.identity;
            bool turned = handled && Turned != 0;
            foreach (XRayPart part in parts)
            {
                Matrix4x4 place = part.transform.localToWorldMatrix;
                // What is further back on the belt must not swing into the picture.
                if (turned && Mathf.Abs(place.m03 - transform.position.x) > HalfWidth + .6f) continue;
                Draw(part, turn * place);
            }
            if (!aside || lunch == null) return;
            foreach (XRayPart part in lunch.GetComponentsInChildren<XRayPart>()) Draw(part, part.transform.localToWorldMatrix);
        }

        private void Draw(XRayPart part, Matrix4x4 matrix)
        {
            Mesh mesh = part.Mesh;
            properties.SetMatrix(ObjectId, matrix);
            properties.SetVector(MaterialId, part.Channel);
            for (int i = 0; i < mesh.subMeshCount; i++) commands.DrawMesh(mesh, matrix, thickness, i, 0, properties);
        }

        // From the side, everything is on top of everything else, and all of it would be marked.
        private void Look(MaterialPropertyBlock block, RenderTexture what, bool fine, bool fromAbove)
        {
            block.SetTexture(ScanId, what);
            block.SetVector(VisibleId, new Vector4(visible[0] ? 1 : 0, visible[1] ? 1 : 0, visible[2] ? 1 : 0, visible[3] ? 1 : 0));
            block.SetFloat(AlarmId, MarksDense && fromAbove ? TooDense : 0);
            block.SetFloat(GreyId, Fault == MachineFault.NoColours ? 1 : 0);
            block.SetFloat(MirrorId, Fault == MachineFault.Mirrored ? 1 : 0);
            block.SetFloat(PowerId, IsDark ? 0 : 1);
            block.SetFloat(EdgeId, fine ? 2.3f : 1.4f);
            block.SetFloat(EdgeWidthId, fine ? 1.9f : 1.5f);
            block.SetFloat(NoiseId, fine ? .005f : .018f);
        }

        private void Develop(RenderTexture into, MaterialPropertyBlock block, int pass)
        {
            commands.SetRenderTarget(into);
            commands.DrawProcedural(Matrix4x4.identity, monitor.sharedMaterial, pass, MeshTopology.Triangles, 3, 1, block);
        }

        private (Vector3 eye, Quaternion direction) Eye(bool aside)
        {
            if (!aside) return (transform.position, transform.rotation);
            return (new Vector3(transform.position.x, Middle.y, -range / 2), Quaternion.identity);
        }

        private static Matrix4x4 View(Vector3 eye, Quaternion direction) => Matrix4x4.Scale(new Vector3(1, 1, -1)) * Matrix4x4.TRS(eye, direction, Vector3.one).inverse;

        private Matrix4x4 Projection(bool handled)
        {
            Vector2 middle = handled ? Vector2.Scale(Focus - Vector2.one / 2, area) : Vector2.zero, half = area / 2 / (handled ? Zoom : 1);
            return Matrix4x4.Ortho(middle.x - half.x, middle.x + half.x, middle.y - half.y, middle.y + half.y, 0, range);
        }

        /// <summary>Around the upright axis of the picture, through the middle of the machine.</summary>
        private Matrix4x4 Turn
        {
            get
            {
                Vector3 middle = new Vector3(transform.position.x, Middle.y, 0), up = Eye(Swapped).direction * Vector3.up;
                return Matrix4x4.Translate(middle) * Matrix4x4.Rotate(Quaternion.AngleAxis(Turned, up)) * Matrix4x4.Translate(-middle);
            }
        }

        /// <summary>A point on the screen as a point of the picture, whatever has been done to it. From 0 to 1, from the lower left.</summary>
        public Vector2 OnPicture(Vector2 screen)
        {
            if (Fault == MachineFault.Mirrored) screen.x = 1 - screen.x;
            return Focus + (screen - Vector2.one / 2) / Zoom;
        }

        /// <summary>Where on the large screen something is, from 0 to 1. False when it is not in the picture.</summary>
        public bool Find(Transform thing, out Rect frame)
        {
            (Vector3 eye, Quaternion direction) = Eye(Swapped);
            Matrix4x4 see = Projection(true) * View(eye, direction) * Turn;
            var low = Vector2.positiveInfinity;
            var high = Vector2.negativeInfinity;
            foreach (XRayPart part in thing.GetComponentsInChildren<XRayPart>())
            {
                Bounds box = part.Mesh.bounds;
                Matrix4x4 matrix = see * part.transform.localToWorldMatrix;
                for (int i = 0; i < 8; i++)
                {
                    Vector2 corner = matrix.MultiplyPoint3x4(box.center + Vector3.Scale(box.extents, new Vector3((i & 1) * 2 - 1, (i & 2) - 1, (i >> 2) * 2 - 1)));
                    low = Vector2.Min(low, corner);
                    high = Vector2.Max(high, corner);
                }
            }
            if (Fault == MachineFault.Mirrored) (low.x, high.x) = (-high.x, -low.x);
            frame = Rect.MinMaxRect(Mathf.Clamp01(low.x / 2 + .5f), Mathf.Clamp01(low.y / 2 + .5f), Mathf.Clamp01(high.x / 2 + .5f), Mathf.Clamp01(high.y / 2 + .5f));
            return frame.width > .01f && frame.height > .01f;
        }
    }
}
