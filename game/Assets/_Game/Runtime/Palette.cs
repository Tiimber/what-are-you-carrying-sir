using UnityEngine;

namespace Wayc.Game
{
    /// <summary>
    /// Every colour in the game. The style: a dull, well-kept institution in chunky rounded shapes, where the only
    /// loud things are what passengers bring with them. Malmö morning light through big windows.
    /// </summary>
    public static class Palette
    {
        public static Color Wall => Hex(0xDCE6EF);
        public static Color WallStripe => Hex(0x7E6478);
        public static Color Sky => Hex(0xBFE2F6);
        public static Color Floor => Hex(0x8994A3);
        public static Color Machine => Hex(0xE6E8EA);
        public static Color MachineTrim => Hex(0x9AA5B3);
        public static Color Belt => Hex(0x30363F);
        public static Color Shadow => Hex(0x2A3142);
        public static Color Sign => Hex(0x5439A8);
        public static Color TvPicture => Hex(0x24365F);
        public static Color Luggage => Hex(0xEE4035);
        public static Color LuggageLining => Hex(0x8E2A2C);
        public static Color Passenger => Hex(0xF4F1EA);
        public static Color Steel => Hex(0xC3CBD4);
        public static Color Gunmetal => Hex(0x474D57);
        public static Color Wood => Hex(0x6B4630);
        public static Color Denim => Hex(0x4F76A8);
        public static Color ConsoleCoral => Hex(0xF2564B);
        public static Color ConsoleTeal => Hex(0x22B3B8);
        public static Color ConsoleYellow => Hex(0xF4C430);
        public static Color BrickGrey => Hex(0xC9C6BC);
        public static Color PeaScreen => Hex(0x8C9A3B);
        public static Color BrickButton => Hex(0x9C2458);
        public static Color Teddy => Hex(0xB9824C);
        public static Color TeddyLight => Hex(0xE3BE8C);
        public static Color Banana => Hex(0xF2CB3A);
        public static Color BananaNeck => Hex(0xB9BE4A);
        public static Color BananaEdge => Hex(0xD8AE33);
        public static Color BananaBruise => Hex(0x5A3F22);
        public static Color Pill(Wayc.Rules.PillColour colour) => colour switch
        {
            Wayc.Rules.PillColour.Red => SodaRed, Wayc.Rules.PillColour.Blue => RoyalBlue, Wayc.Rules.PillColour.Yellow => ConsoleYellow,
            Wayc.Rules.PillColour.Green => ClubGreen, Wayc.Rules.PillColour.Pink => SlipperPink, _ => Paper
        };
        public static Color BananaFlesh => Hex(0xFBEFC4);
        public static Color Crust => Hex(0xB98345);
        public static Color Ham => Hex(0xEE9C97);
        public static Color Lettuce => Hex(0x86BF4B);
        public static Color Cheese => Hex(0xF6CB55);
        public static Color CheeseRind => Hex(0xD2743A);
        public static Color ChocolateBar => Hex(0x5B3423);
        public static Color Coffee => Hex(0x8A6242);
        public static Color Stitch => Hex(0xD98A3C);
        public static Color Sand => Hex(0xE0C38A);
        public static Color Icing => Hex(0xF5A9BC);
        public static Color Umbrella => Hex(0x2F6E5B);
        public static Color ShirtCloth => Hex(0xA9CBE4);
        public static Color SlipperPink => Hex(0xF07BD8);
        public static Color ToyGreen => Hex(0x64D34E);
        public static Color ToyOrange => Hex(0xFF8A2B);
        public static Color Water => Hex(0x5CC8F0);
        public static Color PillAmber => Hex(0xF29A38);
        public static Color SodaRed => Hex(0xC9262E);
        public static Color Paper => Hex(0xFBFAF5);

        // Outside the windows, and the rooms they are in.
        public static Color Grass => Hex(0x7DA65A);
        public static Color Sea => Hex(0x5E8FB0);
        public static Color DryHill => Hex(0xB59A62);
        public static Color Outback => Hex(0xC9683C);
        public static Color Road => Hex(0x565C66);
        public static Color Leaves => Hex(0x3F7D4A);
        public static Color Kangaroo => Hex(0xB3754A);
        public static Color Koala => Hex(0x8F969E);
        public static Color Cardboard => Hex(0xC09A66);
        public static Color BusRed => Hex(0xD0212B);
        public static Color Cloud => Hex(0xF5F8FA);
        public static Color GreySky => Hex(0xA9B6C2);
        public static Color Sunset => Hex(0xFFC98F);
        public static Color OutbackSky => Hex(0x8FD0F2);
        public static Color StudioWall => Hex(0xF3E3CE);
        public static Color StudioTeal => Hex(0x1C8C92);
        public static Color Brick => Hex(0xA8604C);
        public static Color ClubGreen => Hex(0x24483E);
        public static Color RoyalBlue => Hex(0x1F3A78);
        public static Color BushWall => Hex(0xE9DCC3);
        public static Color Timber => Hex(0xA9713F);
        public static Color Eucalyptus => Hex(0xA9BBA6);
        public static Color SafetyYellow => Hex(0xF3B61F);

        public static Color MetalLamp => Hex(0x3F6BFF);
        public static Color OrganicLamp => Hex(0xFF9A2E);
        public static Color LiquidLamp => Hex(0x3CCB6C);
        public static Color OtherLamp => Hex(0xB9C6D2);

        // People. The positions are what Appearance refers to, so add new ones last.
        public static readonly Color[] SkinTones = { Hex(0xF2CDB2), Hex(0xEDBE9B), Hex(0xE5AE86), Hex(0xCF9266), Hex(0xB0754B), Hex(0x8C5735), Hex(0x6A3F27), Hex(0x4B2C1D) };
        public static readonly Color[] HairColours = { Hex(0x241D1B), Hex(0x4A3224), Hex(0x6F4A2F), Hex(0x96683E), Hex(0xD3AA62), Hex(0xB5522B), Hex(0x8D8C8C), Hex(0xE4E1DB), Hex(0x7B4FA3) };
        public static readonly Color[] EyeColours = { Hex(0x4C3020), Hex(0x7A5A30), Hex(0x5E7F5F), Hex(0x5B8FBF), Hex(0x7C8B97) };
        public static readonly Color[] Clothes = { Hex(0x4F76A8), Hex(0xC8534A), Hex(0x33A433), Hex(0xF5BC42), Hex(0xE9E4D8), Hex(0x3C4252), Hex(0x8B6BB1), Hex(0xE58A3C), Hex(0x4FA39B), Hex(0x8A7763), Hex(0x3F5F94) };
        /// <summary>What folded clothes come in. Calmer than what people wear, because it has been washed.</summary>
        public static readonly Color[] Fabrics = { Hex(0x7FA9C9), Hex(0x3F5F94), Hex(0x3C4252), Hex(0x9AA5B3), Hex(0x2F6E5B), Hex(0x8E2F3A), Hex(0xC98A3A), Hex(0x7E6478), Hex(0x5E7F6A), Hex(0xD98C7A) };
        public static readonly Color[] BookCovers = { Hex(0x8C2F39), Hex(0x24566B), Hex(0x3F6B45), Hex(0x5B3F78), Hex(0xA65A1F), Hex(0x2C3350) };
        public static Color Lips => Hex(0xB4544F);
        public static Color Mouth => Hex(0x4A1C20);
        public static Color Flush => Hex(0xD9402F);
        public static Color PoliceUniform => Hex(0x1F3358);

        private static Color Hex(int rgb) => new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);
    }
}
