using System;

namespace Wayc.Rules
{
    public enum HairStyle { Bald, Buzz, Short, Quiff, SidePart, Fringe, Receding, Curly, Bob, Long, Bun, Wavy, Ponytail, Plaits, Afro }
    public enum BeardStyle { None, Stubble, Moustache, Goatee, Full }
    public enum GlassesStyle { None, Round, Square }
    public enum TopStyle { TShirt, Shirt, Stripes, VNeck, Cardigan, Dress }
    public enum Earrings { None, Studs, Hoops, Drops }
    public enum Headwear { None, Cap, CapBackwards, Beanie }

    /// <summary>
    /// What someone looks like, in the terms the game can draw. Everyone is described this way, whether they were
    /// made up, drawn from a photo by hand or, later, imported by a player. Shape values are 1 for average.
    /// Colours are positions in the palettes.
    /// </summary>
    [Serializable]
    public sealed class Appearance
    {
        public const int SkinTones = 8, Undertones = 4, HairColours = 9, EyeColours = 5, ClothesColours = 11, Lipsticks = 4;

        public float height = 1, girth = 1;
        /// <summary>The shape of the body, before how big it is.</summary>
        public float shoulders = 1, waist = 1, hips = 1, neck = 1, limbs = 1;
        public float headWidth = 1, jawWidth = 1, chinLength = 1;
        public float eyeSize = 1, eyeSpacing = 1;
        public float noseWidth = 1, noseLength = 1, earSize = 1, mouthWidth = 1;
        public float browThickness = 1;
        /// <summary>Lashes are only seen when they are longer than most.</summary>
        public float lips = 1, lashes = 1;
        /// <summary>0 is none.</summary>
        public int lipstick;
        public Earrings earrings;
        /// <summary>How far the eyes are open when nothing is going on.</summary>
        public float alertness = 0.7f;
        public int skin, hair, eyes, top, trousers;
        /// <summary>The same skin, but warmer, rosier or more olive. 0 is as it is.</summary>
        public int undertone;
        public HairStyle hairStyle;
        public BeardStyle beard;
        public GlassesStyle glasses;
        public Headwear headwear;
        public TopStyle topStyle;
        /// <summary>How deep the voice is. 1 is average, higher is lighter.</summary>
        public float voicePitch = 1;

        /// <summary>Somebody who might be from there. Most people look like their neighbours, and many have moved.</summary>
        public static Appearance Random(SeededRandom random, Country from = null, bool woman = false, int age = 40)
        {
            float Around(float spread) => 1 + (random.Range(-spread, spread) + random.Range(-spread, spread)) / 2;
            bool typical = from != null && random.Chance(.86f);
            int skin = typical ? from.LightestSkin + random.Index(from.DarkestSkin - from.LightestSkin + 1) : random.Index(SkinTones);
            bool fair = random.Chance(typical ? from.FairHair : skin < 3 ? .35f : .02f);
            int hair = random.Chance((age - 38) / 45f) ? 6 + random.Index(2) : random.Chance(.03f) ? 8 : fair ? 3 + random.Index(3) : random.Index(skin > 3 ? 2 : 3);
            int eyes = fair || skin < 3 && random.Chance(typical ? from.FairHair : .3f) ? 1 + random.Index(EyeColours - 1) : random.Index(2);
            bool bearded = !woman && random.Chance(.5f);
            HairStyle[] styles = woman ? HerHair : HisHair;
            var look = new Appearance
            {
                height = Around(.1f) + (woman ? -.04f : .02f), girth = Around(.3f),
                headWidth = Around(.14f), jawWidth = Around(.2f) + (woman ? -.07f : .07f), chinLength = Around(.2f) + (woman ? -.06f : .03f),
                eyeSize = Around(.22f) + (woman ? .1f : -.03f), eyeSpacing = Around(.16f),
                noseWidth = Around(.45f) - (woman ? .14f : 0), noseLength = Around(.4f) - (woman ? .12f : 0), earSize = Around(.35f) - (woman ? .15f : 0), mouthWidth = Around(.3f) - (woman ? .14f : 0),
                browThickness = woman ? Around(.3f) - .3f : Around(.5f) + .1f, alertness = Math.Min(1, random.Range(.55f, .98f) + (woman ? .08f : 0)),
                skin = skin, undertone = random.Index(Undertones), hair = hair, eyes = eyes,
                top = random.Index(ClothesColours), trousers = random.Index(ClothesColours),
                hairStyle = styles[random.Index(styles.Length)],
                beard = bearded ? (BeardStyle)(1 + random.Index(Enum.GetValues(typeof(BeardStyle)).Length - 1)) : BeardStyle.None,
                glasses = random.Chance(.2f + age * .004f) ? (GlassesStyle)(1 + random.Index(2)) : GlassesStyle.None,
                headwear = random.Chance(.18f) ? (Headwear)(1 + random.Index(3)) : Headwear.None,
                voicePitch = Voiced(Around(.18f), woman), topStyle = random.Chance(.3f) ? TopStyle.Shirt : TopStyle.TShirt
            };
            // Nobody is average, and some are the other way around.
            look.shoulders = Around(.13f) + (woman ? -.17f : .05f);
            look.waist = Around(.2f) + (woman ? -.15f : 0);
            look.hips = Around(.12f) + (woman ? .03f : -.04f);
            look.neck = Around(.12f) + (woman ? -.27f : .05f);
            look.limbs = Around(.12f) + (woman ? -.15f : .03f);
            look.lips = Around(.25f) + (woman ? .38f : -.1f);
            look.lashes = Around(.2f) + (woman ? .35f : -.15f);
            look.lipstick = woman && random.Chance(.5f) ? 1 + random.Index(Lipsticks) : 0;
            look.earrings = random.Chance(woman ? .6f : .06f) ? woman ? (Earrings)(1 + random.Index(3)) : Earrings.Studs : Earrings.None;
            if (random.Chance(.45f)) look.topStyle = woman && random.Chance(.5f) ? TopStyle.Dress : random.Chance(.5f) ? TopStyle.VNeck : TopStyle.Cardigan;
            return look;
        }

        /// <summary>Kept on either side of the line between the men's and the women's voices in <see cref="Voice"/>.</summary>
        private static float Voiced(float pitch, bool woman) => woman ? Math.Max(1.05f, pitch + .22f) : Math.Min(1.03f, pitch - .12f);

        private static readonly HairStyle[] HerHair = { HairStyle.Long, HairStyle.Long, HairStyle.Long, HairStyle.Wavy, HairStyle.Wavy, HairStyle.Wavy, HairStyle.Bob, HairStyle.Bob, HairStyle.Bob, HairStyle.Ponytail, HairStyle.Ponytail, HairStyle.Plaits, HairStyle.Bun, HairStyle.Bun, HairStyle.Afro, HairStyle.Curly, HairStyle.Fringe, HairStyle.Short };
        private static readonly HairStyle[] HisHair = { HairStyle.Short, HairStyle.Short, HairStyle.SidePart, HairStyle.SidePart, HairStyle.Buzz, HairStyle.Buzz, HairStyle.Quiff, HairStyle.Receding, HairStyle.Receding, HairStyle.Bald, HairStyle.Curly, HairStyle.Fringe, HairStyle.Afro, HairStyle.Long, HairStyle.Bun };
    }
}
