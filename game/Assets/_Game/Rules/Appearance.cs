using System;

namespace Wayc.Rules
{
    public enum HairStyle { Bald, Buzz, Short, Quiff, SidePart, Fringe, Receding, Curly, Bob, Long, Bun }
    public enum BeardStyle { None, Stubble, Moustache, Goatee, Full }
    public enum GlassesStyle { None, Round, Square }
    public enum TopStyle { TShirt, Shirt, Stripes }
    public enum Headwear { None, Cap, CapBackwards, Beanie }

    /// <summary>
    /// What someone looks like, in the terms the game can draw. Everyone is described this way, whether they were
    /// made up, drawn from a photo by hand or, later, imported by a player. Shape values are 1 for average.
    /// Colours are positions in the palettes.
    /// </summary>
    [Serializable]
    public sealed class Appearance
    {
        public const int SkinTones = 8, HairColours = 9, EyeColours = 5, ClothesColours = 11;

        public float height = 1, girth = 1;
        public float headWidth = 1, jawWidth = 1, chinLength = 1;
        public float eyeSize = 1, eyeSpacing = 1;
        public float noseWidth = 1, noseLength = 1, earSize = 1, mouthWidth = 1;
        public float browThickness = 1;
        /// <summary>How far the eyes are open when nothing is going on.</summary>
        public float alertness = 0.7f;
        public int skin, hair, eyes, top, trousers;
        public HairStyle hairStyle;
        public BeardStyle beard;
        public GlassesStyle glasses;
        public Headwear headwear;
        public TopStyle topStyle;
        /// <summary>How deep the voice is. 1 is average, higher is lighter.</summary>
        public float voicePitch = 1;

        public static Appearance Random(SeededRandom random)
        {
            float Around(float spread) => 1 + (random.Range(-spread, spread) + random.Range(-spread, spread)) / 2;
            bool beardChance = random.Chance(.45f);
            return new Appearance
            {
                height = Around(.12f), girth = Around(.3f),
                headWidth = Around(.14f), jawWidth = Around(.24f), chinLength = Around(.2f),
                eyeSize = Around(.22f), eyeSpacing = Around(.16f),
                noseWidth = Around(.45f), noseLength = Around(.4f), earSize = Around(.35f), mouthWidth = Around(.3f),
                browThickness = Around(.6f), alertness = random.Range(.45f, .95f),
                skin = random.Index(SkinTones), hair = random.Index(HairColours), eyes = random.Index(EyeColours),
                top = random.Index(ClothesColours), trousers = random.Index(ClothesColours),
                hairStyle = (HairStyle)random.Index(Enum.GetValues(typeof(HairStyle)).Length),
                beard = beardChance ? (BeardStyle)(1 + random.Index(Enum.GetValues(typeof(BeardStyle)).Length - 1)) : BeardStyle.None,
                glasses = random.Chance(.3f) ? (GlassesStyle)(1 + random.Index(2)) : GlassesStyle.None,
                headwear = random.Chance(.18f) ? (Headwear)(1 + random.Index(3)) : Headwear.None,
                voicePitch = Around(.45f), topStyle = random.Chance(.3f) ? TopStyle.Shirt : TopStyle.TShirt
            };
        }
    }
}
