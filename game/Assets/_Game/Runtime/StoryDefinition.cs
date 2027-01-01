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
            [Min(1)] public int passengers = 4;
            [Tooltip("One mission for each day.")]
            public MissionDefinition[] days;
            [Tooltip("What is played here outside the story.")]
            public MissionDefinition free;
        }

        [SerializeField] private Rank[] ranks;
        [SerializeField] private Stop[] stops;

        public IReadOnlyList<Rank> Ranks => ranks;
        public IReadOnlyList<Stop> Stops => stops;

        public Career NewCareer() => new Career(stops.Select(s => (s.days.Length, s.rank)));
    }
}
