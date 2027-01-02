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
        /// <summary>Powders and pills of theirs that the analyser has given an unclear answer about.</summary>
        public readonly HashSet<InspectedItem> Doubts = new HashSet<InspectedItem>();
        /// <summary>They have been in the other room, and it was nothing. Nobody goes there twice.</summary>
        public bool Searched;
        /// <summary>They are next.</summary>
        public bool Called;
        /// <summary>How far back something has to be to be clear of the belt and the analyser, and how high it is lifted to get over it.</summary>
        private const float Clear = 7, Lift = .5f;
        private Transform landing;
        private Vector3 home;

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
            home = Bag.transform.localPosition;
            landing = load;
            Bag.transform.SetParent(load, true);
            foreach (Tray tray in Trays) { tray.transform.SetParent(load, false); tray.gameObject.SetActive(true); }
            Object.Destroy(Luggage.gameObject);
            Luggage = null;
        }

        /// <summary>Carries the bag beside its owner, and behind everybody who walks past.</summary>
        public void Carry(float step)
        {
            Vector3 owner = Figure.transform.position;
            Luggage.position = OverTheBelt(Luggage.position, new Vector3(owner.x + 3.3f, owner.y, Mathf.Max(owner.z + .6f, 7.6f)), step);
        }

        /// <summary>The last bit of the way, when it is put back on the belt.</summary>
        public void Land(float step)
        {
            if (landing == null) return;
            Vector3 to = landing.TransformPoint(home);
            Bag.transform.position = OverTheBelt(Bag.transform.position, to, step);
            if ((Bag.transform.position - to).sqrMagnitude > .0001f) return;
            Bag.transform.localPosition = home;
            landing = null;
        }

        /// <summary>Lifted across it, and never through it.</summary>
        private static Vector3 OverTheBelt(Vector3 from, Vector3 to, float step)
        {
            bool behind = from.z >= Clear;
            if (behind == to.z >= Clear) return Vector3.MoveTowards(from, to, step);
            if (!behind) return Vector3.MoveTowards(from, new Vector3(from.x, Lift, Clear), step);
            var over = new Vector3(to.x, Lift, Clear - .01f);
            return Vector3.MoveTowards(from, from.y < Lift - .01f ? new Vector3(from.x, Lift, from.z) : over, step);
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
