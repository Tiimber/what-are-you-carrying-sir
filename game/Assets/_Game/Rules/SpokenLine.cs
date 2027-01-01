using System.Text;

namespace Wayc.Rules
{
    /// <summary>How a line is said. Each tone is learned from a recording of its own.</summary>
    public enum Tone { Calm, Cheerful, Annoyed, Upset, Loudspeaker }

    /// <summary>Something said out loud, and the name of the sound file that says it.</summary>
    public readonly struct SpokenLine
    {
        public string Text { get; }
        public Tone Tone { get; }
        public string Id => IdOf(Text);

        public SpokenLine(string text, Tone tone) { Text = text; Tone = tone; }

        public static string IdOf(Grunt grunt) => "grunt-" + grunt.ToString().ToLowerInvariant();

        /// <summary>The first words, to be readable, and a number made from the whole text. A changed text is another file.</summary>
        public static string IdOf(string text)
        {
            uint hash = 2166136261;
            foreach (char c in text) hash = unchecked((hash ^ c) * 16777619);
            var name = new StringBuilder();
            foreach (char c in text.ToLowerInvariant())
            {
                if (name.Length >= 24) break;
                if (c is >= 'a' and <= 'z' or >= '0' and <= '9') name.Append(c);
                else if (c == ' ' && name.Length > 0 && name[^1] != '-') name.Append('-');
            }
            return $"{name.ToString().TrimEnd('-')}-{hash:x8}";
        }
    }
}
