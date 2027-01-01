using System.Linq;
using NUnit.Framework;
using Wayc.Rules;

namespace Wayc.Tests
{
    public sealed class SpokenLineTests
    {
        private static readonly SpokenLine[] All = Lines.Spoken(new[] { "Test Airport", "Other Airport" }).ToArray();

        [Test]
        public void EveryLineHasAFileOfItsOwn() => Assert.That(All.Select(l => l.Id), Is.Unique);

        [Test]
        public void FileNamesNeverChangeByThemselves() => Assert.That(SpokenLine.IdOf("Told you."), Is.EqualTo("told-you-31d3c1e3"));

        [Test]
        public void TheLoudspeakerNamesTheAirport()
        {
            Assert.That(All.Any(l => l.Tone == Tone.Loudspeaker && l.Text.Contains("Other Airport")));
            Assert.That(All.All(l => !l.Text.Contains("{0}")));
        }

        [Test]
        public void EveryToneIsUsed() => Assert.That(All.Select(l => l.Tone).Distinct().Count(), Is.EqualTo(5));

        [Test]
        public void AnnouncementsAboutMistakesAreSpoken() =>
            Assert.That(All.Select(l => l.Text), Does.Contain(Lines.Announcement(Threat.Weapon, 3)));

        [Test]
        public void NobodySpeaksInTheRecordedVoiceItself() => Assert.That(Voice.All.All(v => v.Pitch != 0 && v.HeadSize != 0));

        [TestCase(.55f, "huge"), TestCase(1f, "middle"), TestCase(1.03f, "light"), TestCase(1.25f, "soprano"), TestCase(1.45f, "tiny")]
        public void DeepPeopleGetDeepVoices(float pitch, string expected) => Assert.That(Voice.For(pitch).Id, Is.EqualTo(expected));
    }
}
