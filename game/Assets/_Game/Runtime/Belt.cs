using System;
using System.Collections.Generic;
using UnityEngine;

namespace Wayc.Game
{
    /// <summary>The conveyor. Forwards is to the right: bags go in on the left and are inspected once they are out of the machine.</summary>
    public sealed class Belt : MonoBehaviour
    {
        public const float Entrance = -19, Start = -9.4f, Machine = -1.4f, Desk = 7.6f, Exit = 15;
        private const float TopSpeed = 6, OpenFrom = Desk - 1.4f, OpenTo = Desk + 1.4f;

        [Tooltip("Everything lying on the belt. The machine scans whatever is in here.")]
        [SerializeField] private Transform load;
        [SerializeField] private Transform ribs;
        private float speed;
        private bool empty, waiting;
        private readonly List<float> behind = new List<float>();

        /// <summary>1 is forwards, -1 backwards.</summary>
        public float Drive { get; set; }
        /// <summary>How far behind the bag the last tray is.</summary>
        public float Tail => behind.Count > 0 ? behind[^1] : 0;
        public Transform Load => load;
        /// <summary>Where the bag is.</summary>
        public float Position => load.localPosition.x;
        /// <summary>From 0 to 1.</summary>
        public float Speed => Mathf.Abs(speed) / TopSpeed;
        public bool CanOpenBag => Position >= OpenFrom && Position <= OpenTo;

        /// <summary>The last thing on the belt is gone.</summary>
        public event Action Emptied;

        public void Restart()
        {
            load.localPosition = new Vector3(Entrance, 0, 0);
            behind.Clear();
            waiting = false;
            speed = 0;
            Drive = 0;
            empty = false;
        }

        /// <summary>Places a tray some distance behind the bag. Each one must be further back than the last.</summary>
        public void Follow(Transform tray, float distance)
        {
            behind.Add(distance);
            tray.localPosition = new Vector3(-distance, 0, 0);
        }

        private bool ReachesDesk(float before, float now)
        {
            if (before < Desk && now >= Desk) return true;
            foreach (float distance in behind)
                if (before - distance < Desk && now - distance >= Desk) return true;
            return false;
        }

        private void Update()
        {
            // Everything stops at the desk once. Letting go and pressing again sends it on.
            if (Drive <= 0) waiting = false;
            if (waiting) Drive = 0;
            float wanted = empty && Position - Tail > Exit + 6 ? 0 : Drive * TopSpeed;
            // New bags roll in by themselves, and nothing backs out through the entrance.
            if (Position < Start) wanted = Mathf.Max(wanted, Mathf.Min(TopSpeed * 1.6f, 1 + (Start - Position) * 4));
            speed = Mathf.MoveTowards(speed, wanted, 24 * Time.deltaTime);
            float before = Position, now = before + speed * Time.deltaTime;
            if (now < Start && now < before) { now = Mathf.Min(before, Start); speed = 0; }
            if (!empty && ReachesDesk(before, now)) { waiting = true; speed = 0; }
            load.localPosition = new Vector3(now, 0, 0);
            ribs.localPosition = new Vector3(Mathf.Repeat(ribs.localPosition.x + now - before, 1.5f), 0, 0);
            if (empty || now - Tail < Exit) return;
            empty = true;
            Emptied?.Invoke();
        }
    }
}
