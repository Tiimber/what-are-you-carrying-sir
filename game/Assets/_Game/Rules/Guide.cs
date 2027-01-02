using System;
using System.Collections.Generic;
using System.Linq;

namespace Wayc.Rules
{
    /// <summary>Something the player did, or that happened to them.</summary>
    public enum Signal { Acknowledged, Arrived, Scanned, Filtered, Zoomed, AtDesk, Opened, Picked, LookedAt, Approved, Binned, SentToTray, TrayAtDesk, Police, Left, BodyScanned, Tested }

    /// <summary>What a prompt points at.</summary>
    public enum Spot { Nothing, BeltForward, Lamps, Monitor, Bag, Open, Ok, Tray, Bin, Police, Item }

    /// <summary>One instruction. It stays until the player has done what it asks for, or has read it.</summary>
    public sealed class Prompt
    {
        public string Text { get; }
        public Signal Until { get; }
        public Spot Spot { get; }
        /// <summary>Which item it is about: an id, or a kind as in <see cref="Guide.IsAbout"/>. Null is any.</summary>
        public string Item { get; }

        public Prompt(string text, Signal until = Signal.Acknowledged, Spot spot = Spot.Nothing, string item = null)
        {
            Text = text; Until = until; Spot = spot; Item = item;
        }
    }

    /// <summary>Prompts that belong together and what sets them off. Each lesson is given once.</summary>
    public sealed class Lesson
    {
        public Signal When { get; }
        /// <summary>Which passenger of the mission, from 0. Null is any.</summary>
        public int? Passenger { get; }
        public string Item { get; }
        /// <summary>What the player knows afterwards. Known topics are not explained again, in any mission.</summary>
        public string Topic { get; }
        public IReadOnlyList<Prompt> Prompts { get; }

        public Lesson(Signal when, int? passenger, string item, string topic, params Prompt[] prompts)
        {
            When = when; Passenger = passenger; Item = item; Topic = topic; Prompts = prompts;
        }
    }

    /// <summary>
    /// The supervisor. Queues up instructions as things happen. A step in a mission's own script replaces what is
    /// left of the step before, so whoever runs ahead is not held back. Anything else waits for its turn.
    /// </summary>
    public sealed class Guide
    {
        private readonly List<Lesson> waiting;
        private readonly IReadOnlyList<Lesson> all;
        private readonly HashSet<string> known;
        private readonly List<Prompt> queue = new List<Prompt>();

        public Prompt Current => queue.Count > 0 ? queue[0] : null;

        public event Action Changed;
        public event Action<string> Learned;

        public Guide(IEnumerable<Lesson> lessons, IEnumerable<string> knownTopics)
        {
            all = lessons.ToList();
            known = new HashSet<string>(knownTopics);
            waiting = all.ToList();
        }

        public void Acknowledge()
        {
            if (Current?.Until != Signal.Acknowledged) return;
            queue.RemoveAt(0);
            Changed?.Invoke();
        }

        /// <summary>Something that cannot wait for its turn.</summary>
        public void Interrupt(string text)
        {
            queue.Insert(0, new Prompt(text));
            Changed?.Invoke();
        }

        /// <param name="passenger">Which passenger of the mission this is about, from 0.</param>
        public void Tell(Signal signal, int passenger, ItemSpec item = null)
        {
            Prompt before = Current;
            if (signal == Signal.Left) queue.Clear();
            else queue.RemoveAll(p => p.Until == signal && IsAbout(item, p.Item));
            foreach (Lesson lesson in waiting.Where(l => l.When == signal && (l.Passenger ?? passenger) == passenger && IsAbout(item, l.Item)).ToList())
            {
                waiting.Remove(lesson);
                if (lesson.Topic != null)
                {
                    bool isNew = known.Add(lesson.Topic);
                    if (isNew) Learned?.Invoke(lesson.Topic);
                    // A script is followed even by those who have heard it before.
                    else if (lesson.Passenger == null) continue;
                }
                if (lesson.Passenger != null && lesson.Prompts.Count > 0) queue.Clear();
                queue.AddRange(lesson.Prompts);
            }
            if (before != Current) Changed?.Invoke();
        }

        /// <summary>The same passenger comes again, and so does everything that was said about them.</summary>
        public void Repeat(int passenger)
        {
            queue.Clear();
            waiting.RemoveAll(l => l.Passenger == passenger);
            waiting.AddRange(all.Where(l => l.Passenger == passenger));
            Changed?.Invoke();
        }

        /// <summary>Kinds of items are "laptop", "liquid", "replica", "weapon", "drugs", "piracy" and "food". Everything else is an id.</summary>
        public static bool IsAbout(ItemSpec item, string wanted) => wanted == null || item != null && (item.Id == wanted || wanted switch
        {
            "laptop" => item.RequiresTray,
            "medicine" => item.Id is "PillBottle" or "CoughSyrup",
            "hideout" => item.Id is "SneakersHeel" or "TeddyBearStuffed" or "ThermosHollow" or "Lining" or "Hat",
            _ => item.Threat != Threat.None && item.Threat == KindOf(wanted)
        });

        private static Threat KindOf(string wanted) => wanted switch
        {
            "liquid" => Threat.Liquid, "replica" => Threat.Replica, "weapon" => Threat.Weapon, "drugs" => Threat.Drugs, "piracy" => Threat.Piracy, "food" => Threat.Food, _ => Threat.None
        };

        /// <summary>Leaves out advice that the mission's instructions do not agree with.</summary>
        public static IEnumerable<Lesson> Agreeing(IEnumerable<Lesson> lessons, Protocol protocol) => lessons.Where(l =>
        {
            if (l.Item == "laptop") return protocol.LaptopsAlone;
            if (l.Item is "medicine" or "DoctorsNote") return protocol.ChecksMedicine;
            if (KindOf(l.Item) == Threat.None || l.Prompts.Count == 0) return true;
            Verdict advice = l.Prompts[l.Prompts.Count - 1].Spot switch { Spot.Bin => Verdict.Bin, Spot.Police => Verdict.Police, _ => Verdict.Ok };
            return advice == protocol.For(KindOf(l.Item));
        });
    }
}
