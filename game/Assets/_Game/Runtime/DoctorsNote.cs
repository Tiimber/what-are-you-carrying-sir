using TMPro;
using UnityEngine;
using Wayc.Rules;

namespace Wayc.Game
{
    /// <summary>A note from a doctor, or from somebody with a pen.</summary>
    public sealed class DoctorsNote : MonoBehaviour
    {
        [SerializeField] private TMP_Text text, signature;

        public Medicine Medicine { get; private set; }

        public void Print(Medicine medicine)
        {
            Medicine = medicine;
            text.text = medicine.NoteText;
            signature.text = medicine.Doctor;
        }
    }
}
