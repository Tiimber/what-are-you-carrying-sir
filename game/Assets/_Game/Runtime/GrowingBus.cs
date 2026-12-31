using UnityEngine;

namespace Wayc.Game
{
    /// <summary>A red bus with one more deck every time it comes by, until there is one too many.</summary>
    public sealed class GrowingBus : MonoBehaviour
    {
        private const float TippingTime = 1.5f, DropTime = .35f, SilenceTime = 2.5f;

        [Tooltip("The one with the wheels first. Each stands on the one before it.")]
        [SerializeField] private Transform[] decks;
        [SerializeField] private Transform[] wheels;
        [SerializeField] private float distance = 40, speed = 6;
        [Tooltip("Half the length of a deck, its height, and how high above the road the first one is.")]
        [SerializeField] private float halfLength = 3, deckHeight = 1.35f, clearance = .45f;
        private Vector3 start;
        private float travelled, tipping;
        private int count = 2;

        private void Awake() { start = transform.localPosition; ShowDecks(); }

        private void ShowDecks()
        {
            for (int i = 0; i < decks.Length; i++) decks[i].gameObject.SetActive(i < count);
        }

        private void Update()
        {
            bool tooMany = count == decks.Length && travelled > distance * .24f;
            if (tooMany) tipping += Time.deltaTime;
            // Stops to see what that was, and then pushes it out of the way.
            float pace = !tooMany ? 1 : tipping < TippingTime ? 1 - tipping / TippingTime : tipping < TippingTime + DropTime + SilenceTime ? 0 : .7f;
            travelled += Time.deltaTime * speed * pace;

            float sway = Mathf.Sin(Time.time * 2.6f) * (count - 1) * .4f * (1 - Mathf.Clamp01(tipping / TippingTime));
            float tipped = Mathf.Clamp01(tipping / TippingTime), dropped = Mathf.Clamp01((tipping - TippingTime) / DropTime);
            for (int i = 1; i < decks.Length; i++) Lean(decks[i], i == 1 ? Mathf.Lerp(sway, -90, tipped * tipped * tipped) : sway * .5f);
            // Off the edge and down on the road.
            decks[1].localPosition += Vector3.down * ((deckHeight + clearance) * dropped * dropped);

            foreach (Transform wheel in wheels) wheel.localRotation = Quaternion.Euler(0, 0, -travelled * 80);
            transform.localPosition = start + Vector3.right * travelled;
            if (travelled < distance) return;
            travelled = tipping = 0;
            count = count == decks.Length ? 2 : count + 1;
            ShowDecks();
        }

        /// <summary>Tips a deck over its lower edge, so that it never sinks into the one below.</summary>
        private void Lean(Transform deck, float angle)
        {
            var edge = new Vector3(angle < 0 ? halfLength : -halfLength, 0, 0);
            deck.localRotation = Quaternion.Euler(0, 0, angle);
            deck.localPosition = Vector3.up * deckHeight + edge - deck.localRotation * edge;
        }
    }
}
