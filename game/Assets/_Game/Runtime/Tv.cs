using System;
using TMPro;
using UnityEngine;

namespace Wayc.Game
{
    /// <summary>The TV that hangs in every checkpoint. Shows menus when you are close and the score when you are not.</summary>
    public sealed class Tv : MonoBehaviour
    {
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text body;
        [SerializeField] private TMP_Text caption;
        [SerializeField] private TvButton[] buttons;
        [Tooltip("The middle of the picture. Z points into the screen.")]
        [SerializeField] private Transform screen;
        [SerializeField] private Vector2 size;

        public Transform Screen => screen;
        public Vector2 Size => size;

        /// <summary>A page with choices.</summary>
        public void ShowMenu(string heading, string text, params (string label, Action action)[] choices)
        {
            title.text = heading;
            body.text = text;
            caption.text = null;
            for (int i = 0; i < buttons.Length; i++)
            {
                if (i < choices.Length) buttons[i].Show(choices[i].label, choices[i].action);
                else buttons[i].Show(null, null);
            }
        }

        /// <summary>Something large enough to be read from the desk.</summary>
        public void ShowSign(string heading, string text)
        {
            ShowMenu(heading, null);
            caption.text = text;
        }
    }
}
