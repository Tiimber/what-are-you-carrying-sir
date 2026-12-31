using System;
using TMPro;
using UnityEngine;

namespace Wayc.Game
{
    /// <summary>A button in the picture on the TV.</summary>
    public sealed class TvButton : MonoBehaviour
    {
        [SerializeField] private TMP_Text label;
        private Action pressed;

        public void Show(string text, Action whenPressed)
        {
            gameObject.SetActive(text != null);
            label.text = text;
            pressed = whenPressed;
        }

        public void Press() => pressed?.Invoke();
    }
}
