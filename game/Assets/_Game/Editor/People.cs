using Wayc.Rules;

namespace Wayc.EditorTools
{
    /// <summary>People drawn by hand from a photo. The photos themselves are not part of the project.</summary>
    internal static class People
    {
        public static Appearance Lars => new Appearance
        {
            height = 1.03f, girth = 1.05f, jawWidth = 1.1f, chinLength = 1.08f, eyeSize = .88f, eyeSpacing = .98f, noseWidth = 1.1f, noseLength = 1.05f,
            earSize = 1.05f, mouthWidth = .95f, browThickness = 1.35f, alertness = .66f, skin = 0, hair = 2, eyes = 2, top = 3, trousers = 5,
            hairStyle = HairStyle.Quiff, beard = BeardStyle.Full, voicePitch = .8f
        };

        public static Appearance Javier => new Appearance
        {
            girth = .92f, headWidth = .93f, jawWidth = .95f, chinLength = 1.1f, eyeSize = .92f, noseWidth = .95f, noseLength = 1.25f, mouthWidth = 1.1f,
            browThickness = 1.2f, alertness = .64f, skin = 2, hair = 0, eyes = 0, top = 2, trousers = 0,
            hairStyle = HairStyle.Short, beard = BeardStyle.Full, glasses = GlassesStyle.Square, headwear = Headwear.CapBackwards, voicePitch = .95f
        };
    }
}
