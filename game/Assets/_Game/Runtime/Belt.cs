using System;
using System.Collections.Generic;
using UnityEngine;
using Wayc.Rules;

namespace Wayc.Game
{
    /// <summary>The conveyor. Forwards is to the right: bags go in on the left and are inspected once they are out of the machine.</summary>
    public sealed class Belt : MonoBehaviour
    {
        public const float Entrance = -19, Start = -9.4f, Machine = -1.4f, Desk = 7.6f, Exit = 15;
        /// <summary>How long things stop in the machine, so that there is time to look.</summary>
        private const float LookTime = .5f;
        private const float TopSpeed = 6, OpenFrom = Desk - 1.4f, OpenTo = Desk + 1.4f;

        [Tooltip("Everything lying on the belt. The machine scans whatever is in here.")]
        [SerializeField] private Transform load;
        [SerializeField] private Transform ribs;
        private float speed;
        private float lookUntil;
        private bool empty, waiting, scanned;
        private readonly List<Passing> passing = new List<Passing>();

        /// <summary>The bag, or a tray behind it, and where it still has to stop.</summary>
        private sealed class Passing
        {
            public float Behind;
            public readonly Station Machine = new Station(Belt.Machine, 2.6f), Desk = new Station(Belt.Desk, Belt.Desk - OpenFrom);
        }

        /// <summary>1 is forwards, -1 backwards.</summary>
        public float Drive { get; set; }
        /// <summary>How far behind the bag the last tray is.</summary>
        public float Tail => passing.Count > 0 ? passing[^1].Behind : 0;
        public Transform Load => load;
        /// <summary>Where the bag is.</summary>
        public float Position => load.localPosition.x;
        /// <summary>From 0 to 1.</summary>
        public float Speed => Mathf.Abs(speed) / TopSpeed;
        public bool CanOpenBag => Position >= OpenFrom && Position <= OpenTo;

        /// <summary>Stops the bag in the machine until the button is pressed again, the first time.</summary>
        public bool StopsInMachine { get; set; }

        /// <summary>The bag is in the machine, for the first time.</summary>
        public event Action Scanned;
        /// <summary>The bag, or a tray when true, has come to the desk.</summary>
        public event Action<bool> AtDesk;
        /// <summary>The last thing on the belt is gone.</summary>
        public event Action Emptied;

        public void Restart()
        {
            load.localPosition = new Vector3(Entrance, 0, 0);
            passing.Clear();
            passing.Add(new Passing());
            waiting = scanned = false;
            speed = lookUntil = 0;
            Drive = 0;
            empty = false;
        }

        /// <summary>Nothing is on it, and nothing comes until it is started again.</summary>
        public void Clear() => empty = true;

        /// <summary>A bag that has been lifted off is back at the desk, with its trays as far behind it as they were.</summary>
        public void Resume(IEnumerable<Transform> trays)
        {
            Restart();
            load.localPosition = new Vector3(Desk, 0, 0);
            scanned = true;
            foreach (Transform tray in trays) Follow(tray, -tray.localPosition.x);
        }

        /// <summary>Places a tray some distance behind the bag. Each one must be further back than the last.</summary>
        public void Follow(Transform tray, float distance)
        {
            passing.Add(new Passing { Behind = distance });
            tray.localPosition = new Vector3(-distance, 0, 0);
        }

        /// <summary>Stops for a moment in the machine, and at the desk until the button is pressed again.</summary>
        private void StopOnTheWay(float before, float now, bool stopped)
        {
            foreach (Passing thing in passing.ToArray())
            {
                float from = before - thing.Behind, to = now - thing.Behind;
                if (thing.Machine.Passes(from, to, stopped)) { lookUntil = Time.time + LookTime; speed = 0; }
                if (thing.Desk.Passes(from, to, stopped)) { waiting = true; speed = 0; }
                if (from < Desk && to >= Desk) AtDesk?.Invoke(thing.Behind > 0);
            }
        }

        private void Update()
        {
            // Everything stops at the desk once. Letting go and pressing again sends it on.
            bool stopped = Drive == 0 && speed == 0;
            if (Drive <= 0) waiting = false;
            if (Drive < 0) lookUntil = 0;
            if (waiting || Time.time < lookUntil) Drive = 0;
            float wanted = empty && Position - Tail > Exit + 6 ? 0 : Drive * TopSpeed;
            // New bags roll in by themselves, and nothing backs out through the entrance.
            if (Position < Start) wanted = Mathf.Max(wanted, Mathf.Min(TopSpeed * 1.6f, 1 + (Start - Position) * 4));
            speed = Mathf.MoveTowards(speed, wanted, 24 * Time.deltaTime);
            float before = Position, now = before + speed * Time.deltaTime;
            if (now < Start && now < before) { now = Mathf.Min(before, Start); speed = 0; }
            if (!empty) StopOnTheWay(before, now, stopped);
            if (!scanned && now >= Machine)
            {
                scanned = true;
                if (StopsInMachine) { waiting = true; speed = 0; }
                Scanned?.Invoke();
            }
            load.localPosition = new Vector3(now, 0, 0);
            ribs.localPosition = new Vector3(Mathf.Repeat(ribs.localPosition.x + now - before, 1.5f), 0, 0);
            if (empty || now - Tail < Exit) return;
            empty = true;
            Emptied?.Invoke();
        }
    }
}
