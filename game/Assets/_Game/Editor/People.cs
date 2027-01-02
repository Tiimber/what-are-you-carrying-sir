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

        public static Appearance Robbin => new Appearance
        {
            height = 1.02f, girth = 1.17f, headWidth = 1.04f, jawWidth = 1.08f, chinLength = 1.02f, eyeSize = .9f, noseWidth = 1.15f, noseLength = 1.05f, earSize = 1.1f,
            mouthWidth = 1.2f, browThickness = .95f, alertness = .68f, skin = 1, hair = 1, eyes = 3, top = 5, trousers = 10, topStyle = TopStyle.Shirt,
            hairStyle = HairStyle.Fringe, beard = BeardStyle.Full, glasses = GlassesStyle.Square, voicePitch = 1
        };

        /// <summary>Has worked at the lost property office for so long that somebody should have asked for her.</summary>
        public static Appearance Placed => new Appearance
        {
            height = .98f, girth = 1.02f, eyeSize = 1.05f, noseWidth = .95f, mouthWidth = 1.05f, browThickness = .7f, alertness = .62f, shoulders = .84f, waist = .9f, neck = .74f, limbs = .85f, jawWidth = .88f, lips = 1.2f, lashes = 1.3f, lipstick = 1, earrings = Earrings.Studs,
            skin = 2, hair = 6, eyes = 2, top = 5, trousers = 5, topStyle = TopStyle.Shirt, hairStyle = HairStyle.Bun, glasses = GlassesStyle.Square, voicePitch = 1.2f
        };

        /// <summary>Takes lost luggage from one airport to the next, and has never asked why.</summary>
        public static Appearance Warding => new Appearance
        {
            height = 1.03f, girth = 1.06f, eyeSize = .95f, noseWidth = 1.1f, mouthWidth = 1.1f, browThickness = 1.2f, alertness = .5f,
            skin = 4, hair = 2, eyes = 1, top = 8, trousers = 5, topStyle = TopStyle.Shirt, hairStyle = HairStyle.Short, glasses = GlassesStyle.None, voicePitch = .92f
        };

        /// <summary>Has nothing to hide.</summary>
        public static Appearance Norma => new Appearance
        {
            height = .95f, girth = 1.05f, headWidth = 1.05f, eyeSize = 1.12f, noseWidth = .9f, noseLength = .85f, mouthWidth = 1.15f, browThickness = .6f, alertness = .8f, shoulders = .82f, neck = .76f, limbs = .86f, jawWidth = .92f, lips = 1.25f, lashes = 1.35f, lipstick = 2, earrings = Earrings.Drops,
            skin = 1, hair = 7, eyes = 3, top = 6, trousers = 9, topStyle = TopStyle.Cardigan, hairStyle = HairStyle.Bun, glasses = GlassesStyle.Round, voicePitch = 1.25f
        };

        /// <summary>Has not read the signs.</summary>
        public static Appearance Les => new Appearance
        {
            height = 1.06f, girth = .95f, eyeSize = .95f, noseLength = 1.15f, mouthWidth = .95f, browThickness = 1.2f, alertness = .5f,
            skin = 5, hair = 0, eyes = 0, top = 7, trousers = 0, hairStyle = HairStyle.Curly, beard = BeardStyle.Goatee, voicePitch = .9f
        };

        /// <summary>Would like you not to look too closely.</summary>
        public static Appearance Con => new Appearance
        {
            girth = 1.18f, headWidth = 1.06f, jawWidth = 1.22f, chinLength = 1.1f, eyeSize = .85f, eyeSpacing = .92f, noseWidth = 1.3f, earSize = 1.2f, browThickness = 1.6f, alertness = .6f,
            skin = 0, hair = 0, eyes = 1, top = 4, trousers = 4, topStyle = TopStyle.Stripes, hairStyle = HairStyle.Buzz, beard = BeardStyle.Stubble, headwear = Headwear.Beanie, voicePitch = .65f
        };

        /// <summary>Has seen every film. Nobody has ever sold them a ticket.</summary>
        public static Appearance Cam => new Appearance
        {
            height = .98f, girth = 1.08f, eyeSize = 1.1f, eyeSpacing = 1.05f, noseWidth = 1.1f, mouthWidth = 1.05f, browThickness = 1.1f, alertness = .9f,
            skin = 2, hair = 5, eyes = 2, top = 5, trousers = 5, hairStyle = HairStyle.Curly, beard = BeardStyle.Stubble, glasses = GlassesStyle.Round, headwear = Headwear.CapBackwards, voicePitch = 1.03f
        };

        public static Appearance Javier => new Appearance
        {
            girth = .92f, headWidth = .93f, jawWidth = .95f, chinLength = 1.1f, eyeSize = .92f, noseWidth = .95f, noseLength = 1.25f, mouthWidth = 1.1f,
            browThickness = 1.2f, alertness = .64f, skin = 2, hair = 0, eyes = 0, top = 2, trousers = 0,
            hairStyle = HairStyle.Short, beard = BeardStyle.Full, glasses = GlassesStyle.Square, headwear = Headwear.CapBackwards, voicePitch = .95f
        };
    }
}
