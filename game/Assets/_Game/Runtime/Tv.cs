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
        [Tooltip("Behind the heading.")]
        [SerializeField] private GameObject band;
        [Tooltip("The world and what belongs to it, instead of everything else.")]
        [SerializeField] private GameObject mapPage;
        [SerializeField] private WorldMap map;
        [SerializeField] private TMP_Text mapTitle, mapText;
        [Tooltip("Up to three choices, and then one step back and one step forward.")]
        [SerializeField] private TvButton[] mapButtons;
        [Tooltip("The middle of the picture. Z points into the screen.")]
        [SerializeField] private Transform screen;
        [SerializeField] private Vector2 size;
        [SerializeField] private QueueScreen queue;

        public Transform Screen => screen;
        public Vector2 Size => size;
        public WorldMap Map => map;
        /// <summary>How long a list can be.</summary>
        public int Rows => rows.Length;

        /// <summary>A page with choices.</summary>
        public void ShowMenu(string heading, string text, params (string label, Action action)[] choices)
        {
            queue.IsFree = false;
            queue.Hide();
            band.SetActive(true);
            mapPage.SetActive(false);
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

        /// <summary>A page with a list to the left, and a text and up to three buttons to the right.</summary>
        public void ShowList(string heading, string text, (string title, string stamp, Color colour, bool chosen, Action action)[] list, params (string label, Action action)[] choices)
        {
            ShowMenu(heading, null);
            aside.text = text;
            for (int i = 0; i < list.Length && i < rows.Length; i++) rows[i].Show(list[i].title, list[i].stamp, list[i].colour, list[i].chosen, list[i].action);
            for (int i = 0; i < choices.Length; i++) buttons[buttons.Length - choices.Length + i].Show(choices[i].label, choices[i].action);
        }

        /// <summary>The world, with something to say about the chosen airport. Without steps there is only that one.</summary>
        public void ShowMap(string heading, string text, Action<int> step, params (string label, Action action)[] choices)
        {
            ShowMenu(null, null);
            band.SetActive(false);
            mapPage.SetActive(true);
            mapTitle.text = heading;
            mapText.text = text;
            // From the right, where the thumb is.
            for (int i = 0; i < 3; i++)
            {
                int choice = i - (3 - choices.Length);
                mapButtons[i].Show(choice < 0 ? null : choices[choice].label, choice < 0 ? null : choices[choice].action);
            }
            mapButtons[3].Show(step == null ? null : "\u00ab", () => step(-1));
            mapButtons[4].Show(step == null ? null : "\u00bb", () => step(1));
        }

        /// <summary>Something large enough to be read from the desk.</summary>
        public void ShowSign(string heading, string text)
        {
            ShowMenu(heading, null);
            caption.text = text;
        }

        /// <summary>The sign during a shift: who is waiting, or a few words when nobody is.</summary>
        public void ShowWork(string heading, string text)
        {
            ShowSign(heading, text);
            queue.IsFree = true;
        }
    }
}
