using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;

namespace Wayc.Rules.Tests
{
    public class EncountersTests
    {
        private static readonly bool[] Everybody = Enumerable.Repeat(true, 15).ToArray();

        [Test]
        public void SomethingHappensOnceOrTwiceInEveryShift()
        {
            for (int seed = 0; seed < 500; seed++) Assert.That(Encounters.Plan(Everybody, new SeededRandom(seed)).Values.Count(e => e != Encounter.Partner), Is.InRange(1, 2));
        }

        [Test]
        public void TheSecondOfACoupleIsRightBehindTheFirst()
        {
            for (int seed = 0; seed < 500; seed++)
            {
                var plan = Encounters.Plan(Everybody, new SeededRandom(seed));
                foreach (var one in plan.Where(p => p.Value == Encounter.Couple)) Assert.AreEqual(Encounter.Partner, plan[one.Key + 1]);
                Assert.AreEqual(plan.Values.Count(e => e == Encounter.Couple), plan.Values.Count(e => e == Encounter.Partner));
            }
        }

        [Test]
        public void ItNeverHappensToSomebodyWithANameOfTheirOwn()
        {
            bool[] some = Everybody.Select((_, i) => i % 3 != 0).ToArray();
            for (int seed = 0; seed < 500; seed++) Assert.IsTrue(Encounters.Plan(some, new SeededRandom(seed)).Keys.All(i => some[i]));
            Assert.IsEmpty(Encounters.Plan(new bool[10], new SeededRandom(1)));
        }

        /// <summary>The joke is never the nationality, and neither is the suspicion. Whatever packs a bag must not even be told where somebody is from.</summary>
        [Test]
        public void WhatPeopleCarryNeverDependsOnWhereTheyAreFrom()
        {
            Assembly game = AppDomain.CurrentDomain.GetAssemblies().Single(a => a.GetType("Wayc.Game.Bag") != null);
            Type[] packers = { game.GetType("Wayc.Game.Bag"), game.GetType("Wayc.Game.Hideout"), typeof(PackingList), typeof(BagPacker), typeof(Pockets), typeof(Medicine), typeof(DiskFile), typeof(Disk), typeof(Encounters), typeof(Quirks) };
            Type[] secrets = { typeof(Person), typeof(Country), typeof(Appearance) };
            const BindingFlags all = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            foreach (Type packer in packers)
            {
                Assert.IsNotNull(packer);
                foreach (MethodBase method in packer.GetMethods(all).Cast<MethodBase>().Concat(packer.GetConstructors(all)))
                    Assert.IsFalse(method.GetParameters().Any(p => secrets.Contains(p.ParameterType)), $"{packer.Name}.{method.Name} knows who it is packing for.");
                Assert.IsFalse(packer.GetFields(all).Any(f => secrets.Contains(f.FieldType)), packer.Name);
            }
        }
    }
}
