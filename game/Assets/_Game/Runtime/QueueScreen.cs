using TMPro;
using UnityEngine;
using UnityEngine.UIElements;
using Wayc.Rules;

namespace Wayc.Game
{
    /// <summary>A camera points at the queue, and the TV shows it while you work: who is there, how they feel about you, and what they say.</summary>
    public sealed class QueueScreen : MonoBehaviour
    {
        private const int Width = 1280, Height = 224, Margin = 26;
        private static readonly int Map = Shader.PropertyToID("_BaseMap");

        [Tooltip("Everything that is only there when the queue is shown.")]
        [SerializeField] private GameObject page;
        [SerializeField] private Renderer picture;
        [SerializeField] private TMP_Text words;
        [Tooltip("What the TV says when there is no queue.")]
        [SerializeField] private TMP_Text caption;
        [Tooltip("Where the text styles come from.")]
        [SerializeField] private PanelSettings look;
        private QueuePicture queue;
        private RenderTexture texture;
        private PanelSettings panel;
        private float left;

        /// <summary>The TV has nothing more important to show.</summary>
        public bool IsFree { get; set; }

        /// <param name="line">Null when nobody waits.</param>
        /// <param name="seen">The officer is not busy with a bag. What somebody said stays there until it can be read.</param>
        public void Show(WaitingLine line, Crowd crowd, bool seen = true)
        {
            bool visible = IsFree && line != null;
            if (page.activeSelf != visible) { page.SetActive(visible); caption.enabled = !visible; }
            if (line == null) { words.text = null; left = 0; }
            if (!visible) return;
            if (queue == null) Draw();
            queue.Show(line, crowd);
            if (seen && left > 0 && (left -= Time.deltaTime) <= 0) words.text = null;
        }

        public void Hide()
        {
            page.SetActive(false);
            caption.enabled = true;
        }

        /// <summary>Somebody in the queue has a comment.</summary>
        public void Say(string text)
        {
            words.text = $"\"{text}\"";
            left = Hud.ReadingTime(text) + 2;
        }

        private void Draw()
        {
            texture = new RenderTexture(Width, Height, 24) { name = "Queue" };
            panel = Instantiate(look);
            panel.targetTexture = texture;
            panel.scaleMode = PanelScaleMode.ConstantPixelSize;
            panel.scale = 1;
            panel.clearColor = true;
            panel.colorClearValue = Palette.Sky;
            var document = new GameObject("Queue camera").AddComponent<UIDocument>();
            document.transform.SetParent(transform, false);
            document.panelSettings = panel;
            VisualElement root = document.rootVisualElement;
            root.pickingMode = PickingMode.Ignore;
            root.style.position = Position.Absolute;
            root.style.left = root.style.right = root.style.top = root.style.bottom = 0;
            queue = new QueuePicture();
            queue.style.position = Position.Absolute;
            queue.style.left = queue.style.right = queue.style.top = queue.style.bottom = Margin;
            root.Add(queue);
            picture.material.SetTexture(Map, texture);
        }

        private void OnDestroy()
        {
            if (texture != null) { texture.Release(); Destroy(texture); }
            if (panel != null) Destroy(panel);
        }
    }
}
