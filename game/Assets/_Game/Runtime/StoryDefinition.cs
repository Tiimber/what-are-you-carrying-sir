using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Wayc.Rules;

namespace Wayc.Game
{
    /// <summary>The whole job, from the first day as a trainee and round the world.</summary>
    [CreateAssetMenu(menuName = "Wayc/Story")]
    public sealed class StoryDefinition : ScriptableObject
    {
        [Serializable]
        public sealed class Rank
        {
            public string title;
            [Tooltip("What the boss says about the promotion to it.")]
            [TextArea] public string letter;
        }

        [Serializable]
        public sealed class Stop
        {
            public AirportDefinition airport;
            public int rank;
            [Tooltip("What the boss says about being sent here.")]
            [TextArea] public string letter;
            [Tooltip("How many have to be checked before you may go home.")]
            [Min(1)] public int passengers = Lineup.Ordinary;
            public MissionDefinition shift;
            [Tooltip("The machine behaves, because there is something else that is new today.")]
            public bool calm;
        }

        /// <summary>An airport that anybody can visit, whether the career ever leads there or not.</summary>
        [Serializable]
        public sealed class Destination
        {
            public AirportDefinition airport;
            public MissionDefinition free;
        }

        [SerializeField] private Rank[] ranks;
        [SerializeField] private Stop[] stops;
        [SerializeField] private Destination[] world;

        public IReadOnlyList<Rank> Ranks => ranks;
        public IReadOnlyList<Stop> Stops => stops;
        public IReadOnlyList<Destination> World => world;

        public Career NewCareer() => new Career(stops.Select(s => s.rank));
    }
}
