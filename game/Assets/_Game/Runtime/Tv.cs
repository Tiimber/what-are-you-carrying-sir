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
        [Tooltip("Text beside a list.")]
        [SerializeField] private TMP_Text aside;
        [SerializeField] private TvButton[] buttons;
        [SerializeField] private TvRow[] rows;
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
            caption.text = aside.text = null;
            foreach (TvRow row in rows) row.Show(null, null, default, false, null);
            for (int i = 0; i < buttons.Length; i++)
            {
                if (i < choices.Length) buttons[i].Show(choices[i].label, choices[i].action);
                else buttons[i].Show(null, null);
            }
        }

        /// <summary>A page with a list to the left, and a text and up to two buttons to the right.</summary>
        public void ShowList(string heading, string text, (string title, string stamp, Color colour, bool chosen, Action action)[] list, params (string label, Action action)[] choices)
        {
            ShowMenu(heading, null);
            aside.text = text;
            for (int i = 0; i < list.Length && i < rows.Length; i++) rows[i].Show(list[i].title, list[i].stamp, list[i].colour, list[i].chosen, list[i].action);
            for (int i = 0; i < choices.Length; i++) buttons[buttons.Length - choices.Length + i].Show(choices[i].label, choices[i].action);
        }

        /// <summary>Something large enough to be read from the desk.</summary>
        public void ShowSign(string heading, string text)
        {
            ShowMenu(heading, null);
            caption.text = text;
        }
    }
}
