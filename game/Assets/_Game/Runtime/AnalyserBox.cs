using TMPro;
using UnityEngine;
using Wayc.Rules;

namespace Wayc.Game
{
    /// <summary>The analyser beside the bag. It comes up when a bag is opened, and goes down again so that it is never in front of the window.</summary>
    public sealed class AnalyserBox : MonoBehaviour
    {
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor"), Emission = Shader.PropertyToID("_EmissionColor");

        [SerializeField] private Renderer lamp;
        [Tooltip("What spins while it thinks.")]
        [SerializeField] private Transform drum;
        [SerializeField] private TMP_Text screen;
        [Tooltip("How far down it waits.")]
        [SerializeField] private float depth = 11;
        private Vector3 home;
        private float up, speed;
        private Report last;

        public bool IsWanted { get; set; }

        private void Awake() => home = transform.position;

        public void Show(bool installed)
        {
            gameObject.SetActive(installed);
            up = 0;
            last = null;
        }

        public void Tell(Report report) => last = report;

        public void Work(Analyser analyser)
        {
            up = Mathf.MoveTowards(up, IsWanted ? 1 : 0, Time.deltaTime * 2.2f);
            transform.position = home + Vector3.down * (depth * (1 - Mathf.SmoothStep(0, 1, up)));
            speed = Mathf.MoveTowards(speed, analyser.IsBusy ? 620 : 0, Time.deltaTime * 500);
            drum.Rotate(0, speed * Time.deltaTime, 0, Space.Self);
            string text = analyser.IsBusy ? $"{Mathf.FloorToInt(analyser.Progress * 100)}%" : last == null ? "READY" : last.Answer == Answer.Forbidden ? "FORBIDDEN" : last.Answer == Answer.Open ? "NOT THAT" : "FINE";
            if (screen.text != text) screen.text = text;
            Color colour = analyser.IsBusy ? Palette.SafetyYellow : last == null ? Palette.MachineTrim : last.Answer == Answer.Forbidden ? Palette.SodaRed : last.Answer == Answer.Open ? Palette.MetalLamp : Palette.LiquidLamp;
            var look = new MaterialPropertyBlock();
            look.SetColor(BaseColor, colour);
            look.SetColor(Emission, colour.linear * (analyser.IsBusy ? .4f + .6f * Mathf.PingPong(Time.time * 2.5f, 1) : .8f));
            lamp.SetPropertyBlock(look);
        }
    }
}
