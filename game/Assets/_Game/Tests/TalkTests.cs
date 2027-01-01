using System;
using System.Linq;
using NUnit.Framework;

namespace Wayc.Rules.Tests
{
    public class TalkTests
    {
        [Test]
        public void NobodyInterruptsThemselves()
        {
            var talk = new Talk();
            Assert.IsTrue(talk.Wants("one", 0, Weight.Reaction, false));
            talk.Began(0, 3);
            Assert.IsFalse(talk.Wants("two", 1, Weight.Reaction, false));
            Assert.IsFalse(talk.Wants("three", 2, Weight.Important, false));
            Assert.IsNull(talk.Due(2.9f));
            Assert.AreEqual("three", talk.Due(3.3f));
            Assert.IsNull(talk.Due(3.4f));
        }

        [Test]
        public void TheFuriousDo()
        {
            var talk = new Talk();
            talk.Began(0, 3);
            talk.Wants("calm", 1, Weight.Important, false);
            Assert.IsTrue(talk.Wants("angry", 1.5f, Weight.Reaction, true));
            Assert.IsNull(talk.Due(9));
        }

        [Test]
        public void ReactionsAreMoreCommonThanSmallTalk()
        {
            for (float t = 0; t <= 1; t += .1f) Assert.Greater(Talk.Chance(Weight.Reaction, t), Talk.Chance(Weight.SmallTalk, t) + .2f);
            Assert.Less(Talk.Chance(Weight.SmallTalk, Person.Ordinary), .25f);
            Assert.Greater(Talk.Silence(0), Talk.Silence(1));
        }

        [Test]
        public void SomeTalkMoreThanOthers()
        {
            var random = new SeededRandom(3);
            Person[] crowd = Enumerable.Range(0, 4000).Select(_ => Person.Random(random)).ToArray();
            Assert.That(crowd.All(p => p.Talkative >= 0 && p.Talkative <= 1));
            Assert.That(crowd.Where(p => p.Country.Code != "USA").Average(p => p.Talkative), Is.EqualTo(Person.Ordinary).Within(.03f));
            Assert.Greater(crowd.Where(p => p.Country.Code == "USA").Average(p => p.Talkative), .55f);
        }

        [Test]
        public void AccentsFollowTheCountry()
        {
            Country From(string code) => Country.All.Single(c => c.Code == code);
            Assert.AreEqual("indian-woman", Accent.Of(From("IND")).VoiceOf(true));
            Assert.AreEqual("swedish-man", Accent.Of(From("SWE")).VoiceOf(false));
            Assert.IsNull(Accent.Of(From("FIN")));
            Assert.AreEqual(Accent.All.Count, Accent.All.Select(a => a.Id).Distinct().Count());
            foreach (Accent accent in Accent.All) Assert.That(Country.All.Any(c => Accent.Of(c) == accent), accent.Id + " belongs to nobody");
            Assert.IsNull(Accent.Of(null));
        }

        [Test]
        public void OldNewsIsNotSaid()
        {
            var talk = new Talk(2);
            talk.Began(0, 9);
            talk.Wants("late", 1, Weight.Important, false);
            Assert.IsNull(talk.Due(9.5f));
        }

        [Test]
        public void SoundsAreMadeEquallyLoud()
        {
            float[] Tone(float frequency, float volume) => Enumerable.Range(0, 11025).Select(i => volume * (float)Math.Sin(2 * Math.PI * frequency * i / 22050)).ToArray();
            foreach (float[] sound in new[] { Tone(200, .9f), Tone(3000, .02f), Tone(60, .5f) })
            {
                Loudness.Level(sound, 22050, -30);
                Assert.That(Loudness.Of(sound, 22050), Is.EqualTo(-30).Within(.1f));
            }
            Assert.Greater(Loudness.Of(Tone(3000, .1f), 22050), Loudness.Of(Tone(60, .1f), 22050));
        }
    }
}
