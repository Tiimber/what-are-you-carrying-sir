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
        public void AnAirportHasItsOwnWelcomeEveryOtherTime()
        {
            const string stockholm = "Stockholm Arlater";
            Assert.IsTrue(Lines.HasWelcome(stockholm));
            Assert.AreNotEqual(Lines.WelcomeTo(stockholm), Lines.WelcomeTo(stockholm, true));
            Assert.AreEqual(Lines.WelcomeTo("Test Airport", true), Lines.WelcomeTo("Test Airport"));
            string[] spoken = Lines.Spoken(new[] { stockholm }).Select(l => l.Text).ToArray();
            foreach (bool again in new[] { false, true })
            {
                StringAssert.StartsWith("Welcome to Stockholm Arlater. ", Lines.WelcomeTo(stockholm, again));
                Assert.Contains(Lines.WelcomeTo(stockholm, again), spoken);
            }
        }

        [Test]
        public void NothingIsAnnouncedAgainBeforeEverythingElse()
        {
            var random = new SeededRandom(7);
            var deck = new Deck(Lines.Announcements);
            string[] first = Lines.Announcements.Select(_ => deck.Draw(random.Index)).ToArray();
            Assert.That(first, Is.EquivalentTo(Lines.Announcements));
            for (int i = 0; i < 300; i++)
            {
                string before = first[first.Length - 1], next = deck.Draw(random.Index);
                Assert.AreNotEqual(before, next);
                first[first.Length - 1] = next;
            }
            Assert.AreEqual("only", new Deck(new[] { "only" }).Draw(random.Index));
            Assert.Greater(Lines.Announcements.Length, 30);
            Assert.That(Lines.Announcements.Concat(Lines.Repeated), Is.SubsetOf(All.Select(l => l.Text)));
        }

        [Test]
        public void EveryToneIsUsed() => Assert.That(All.Select(l => l.Tone).Distinct().Count(), Is.EqualTo(5));

        [Test]
        public void EveryMistakeHasThreeAnnouncementsAndAllAreSpoken()
        {
            string[] spoken = All.Where(l => l.Tone == Tone.Loudspeaker).Select(l => l.Text).ToArray();
            var shirt = new ItemSpec("shirt", 1, 1, 1);
            var nobody = new Protocol(new Rule[0], true);
            foreach (MistakeKind kind in System.Enum.GetValues(typeof(MistakeKind)))
            {
                var mistake = new Mistake(kind, new Inspection(new[] { shirt }, nobody).Items[0]);
                string[] said = Enumerable.Range(1, ShiftLog.MaxSeverity).Select(s => Lines.Announcement(mistake, s)).ToArray();
                Assert.That(said.Distinct().Count(), Is.EqualTo(3));
                Assert.That(said, Is.SubsetOf(spoken));
            }
        }

        [Test]
        public void NobodySpeaksInTheRecordedVoiceItself() => Assert.That(Voice.All.All(v => v.Pitch != 0 && v.HeadSize != 0));

        [TestCase(.55f, "huge"), TestCase(1f, "middle"), TestCase(1.03f, "light"), TestCase(1.25f, "soprano"), TestCase(1.45f, "tiny")]
        public void DeepPeopleGetDeepVoices(float pitch, string expected) => Assert.That(Voice.For(pitch).Id, Is.EqualTo(expected));
    }
}
