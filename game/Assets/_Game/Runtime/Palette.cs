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
        public static Color Luggage => Hex(0xEE4035);
        public static Color LuggageLining => Hex(0x8E2A2C);
        public static Color Passenger => Hex(0xF4F1EA);
        public static Color Steel => Hex(0xC3CBD4);
        public static Color Gunmetal => Hex(0x474D57);
        public static Color Wood => Hex(0x6B4630);
        public static Color Denim => Hex(0x4F76A8);
        public static Color ShirtCloth => Hex(0xA9CBE4);
        public static Color SlipperPink => Hex(0xF07BD8);
        public static Color ToyGreen => Hex(0x64D34E);
        public static Color ToyOrange => Hex(0xFF8A2B);
        public static Color Water => Hex(0x5CC8F0);
        public static Color PillAmber => Hex(0xF29A38);
        public static Color SodaRed => Hex(0xC9262E);
        public static Color Paper => Hex(0xFBFAF5);

        public static Color MetalLamp => Hex(0x3F6BFF);
        public static Color OrganicLamp => Hex(0xFF9A2E);
        public static Color LiquidLamp => Hex(0x3CCB6C);
        public static Color OtherLamp => Hex(0xB9C6D2);

        private static Color Hex(int rgb) => new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);
    }
}
