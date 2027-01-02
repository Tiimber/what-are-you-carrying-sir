using System.Collections.Generic;
using UnityEngine;
using Wayc.Rules;

namespace Wayc.Game
{
    /// <summary>One passenger with everything that belongs to them, so that they can be put aside while somebody else is checked.</summary>
    public sealed class Case
    {
        public PassengerDefinition Passenger;
        public Person Person;
        /// <summary>Null for those who have not met the officer before.</summary>
        public Regular Regular;
        /// <summary>The number that everything about them comes from.</summary>
        public int Identity;
        public Encounter Encounter;
        /// <summary>What they have because of that. Null when there is nothing.</summary>
        public ItemDefinition Extra;
        /// <summary>Somebody has looked in their bag.</summary>
        public bool Opened;
        public Mood Mood;
        public Figure Figure;
        public Bag Bag;
        public Inspection Inspection;
        public readonly List<Tray> Trays = new List<Tray>();
        public Talk Talk = new Talk();
        public float NextRemark;
        public bool AtDesk, BodyScanned;
        public string Posture;
        /// <summary>What the analyser said last about something of theirs.</summary>
        public Report Report;
        /// <summary>Something of theirs has been in the analyser. Nobody is asked to wait, or sent away, for less.</summary>
        public bool Tested;
        /// <summary>Carries the bag and the trays while they are not on the belt.</summary>
        public Transform Luggage;
        /// <summary>They have been in the other room, and it was nothing. Nobody goes there twice.</summary>
        public bool Searched;
        /// <summary>They are next.</summary>
        public bool Called;

        /// <summary>Takes it all off the belt.</summary>
        public void TakeLuggage(Transform load)
        {
            Luggage = new GameObject("Luggage of " + Person.Name).transform;
            Luggage.position = load.position;
            Bag.transform.SetParent(Luggage, false);
            foreach (Tray tray in Trays) { tray.transform.SetParent(Luggage, false); tray.gameObject.SetActive(false); }
        }

        /// <summary>Puts it back on again.</summary>
        public void ReturnLuggage(Transform load)
        {
            Bag.transform.SetParent(load, false);
            foreach (Tray tray in Trays) { tray.transform.SetParent(load, false); tray.gameObject.SetActive(true); }
            Object.Destroy(Luggage.gameObject);
            Luggage = null;
        }

        /// <summary>Nothing is left of them but a line in the log.</summary>
        public void Remove()
        {
            if (Figure != null) Object.Destroy(Figure.gameObject);
            if (Bag != null) Object.Destroy(Bag.gameObject);
            foreach (Tray tray in Trays) if (tray != null) Object.Destroy(tray.gameObject);
            if (Luggage != null) Object.Destroy(Luggage.gameObject);
        }
    }
}
