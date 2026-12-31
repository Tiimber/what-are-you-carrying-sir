using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Wayc.Rules;

namespace Wayc.Game
{
    /// <summary>The whole job, from the first day as a trainee.</summary>
    [CreateAssetMenu(menuName = "Wayc/Story")]
    public sealed class StoryDefinition : ScriptableObject
    {
        [Serializable]
        public sealed class Rank
        {
            public string title;
            [Tooltip("What the boss says about the promotion to it.")]
            [TextArea] public string letter;
            [Tooltip("How many have to be checked before you may go home.")]
            [Min(1)] public int passengers = 4;
            [Tooltip("One mission for each day.")]
            public MissionDefinition[] days;
        }

        [SerializeField] private Rank[] ranks;

        public IReadOnlyList<Rank> Ranks => ranks;

        public Career NewCareer() => new Career(ranks.Select(r => r.days.Length));
    }
}
