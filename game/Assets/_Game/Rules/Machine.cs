using System.Collections.Generic;
using System.Linq;

namespace Wayc.Rules
{
    /// <summary>What an X-ray machine, and what stands beside it, can do. The number is the level it comes with, and every machine can do what the ones before it could.</summary>
    public enum MachineFeature { Print = 2, SideView = 3, DensityAlarm = 4, Analyser = 5, SharpPicture = 6, Peel = 7, BodyScanner = 8, Turn = 9, Assistant = 10, Updates = 11 }

    /// <summary>What is wrong with the machine all day. Always announced before it, never a surprise.</summary>
    public enum MachineFault { None, NoColours, Mirrored, NoPicture }

    public static class Machine
    {
        public const int Levels = 11, Paper = 3;
        /// <summary>The one with updates installs them for every third passenger, always while there is a bag in it.</summary>
        private const int UpdateEvery = 3;
        /// <summary>One new thing at a time: the analyser first, then the place beside the belt, and last the other room.</summary>
        private const int AsideFrom = (int)MachineFeature.Analyser + 1, RoomFrom = AsideFrom + 1;

        public static bool Can(int level, MachineFeature feature) => level >= (int)feature;
        /// <summary>Whether somebody can wait beside the belt while the next one is checked.</summary>
        public static bool LetsAside(int level) => level >= AsideFrom;
        /// <summary>Whether another officer has a room to send people to.</summary>
        public static bool HasOtherRoom(int level) => level >= RoomFrom;
        public static bool UpdatesDuring(int level, int passenger) => Can(level, MachineFeature.Updates) && passenger % UpdateEvery == UpdateEvery - 1;

        public static readonly string[] Postures =
        {
            "Posture: a question mark.", "Posture: could be worse. Was worse.", "Stand up straight. This is an airport.", "Shoulders: two. Well done.",
            "Left knee: seen better days.", "Posture: as expected at this hour.", "Has been sitting. Will be sitting.", "Head: attached."
        };
    }

    /// <summary>Names what it sees. Wrong one time in five, and never in doubt.</summary>
    public static class Assistant
    {
        public const float Mistakes = .2f;

        /// <param name="names">Everything it has heard of.</param>
        public static (string name, int certainty) Look(string truth, IReadOnlyList<string> names, SeededRandom random)
        {
            string[] others = names.Where(n => n != truth).Distinct().ToArray();
            string name = random.Chance(Mistakes) && others.Length > 0 ? others[random.Index(others.Length)] : truth;
            return (name, 97 + random.Index(8));
        }
    }

    public enum BodyPlace { Hat, Chest, LeftPocket, RightPocket, Sock }

    /// <summary>Small things are not always in the bag. Only of interest where there is a body scanner.</summary>
    public static class Pockets
    {
        private const float Longest = 1.9f, Thickest = .8f, Chance = .55f;

        public static bool Fits(ItemSpec item) => item.Width <= Longest && item.Depth <= Longest && item.Height <= Thickest && !item.RequiresTray;

        /// <summary>Moves some things from the packing list to places on the body, at most one to each.</summary>
        public static List<(ItemSpec item, BodyPlace place)> Fill(List<ItemSpec> packed, int most, SeededRandom random)
        {
            var pockets = new List<(ItemSpec, BodyPlace)>();
            var free = new List<BodyPlace> { BodyPlace.Hat, BodyPlace.Chest, BodyPlace.LeftPocket, BodyPlace.RightPocket, BodyPlace.Sock };
            ItemSpec hat = packed.Find(i => i.IsHat);
            if (hat != null)
            {
                packed.Remove(hat);
                free.Remove(BodyPlace.Hat);
                pockets.Add((hat, BodyPlace.Hat));
            }
            for (int i = pockets.Count; i < most; i++)
            {
                if (!random.Chance(Chance)) continue;
                List<ItemSpec> small = packed.Where(Fits).ToList();
                if (small.Count == 0) break;
                ItemSpec item = small[random.Index(small.Count)];
                BodyPlace place = free[random.Index(free.Count)];
                packed.Remove(item);
                free.Remove(place);
                pockets.Add((item, place));
            }
            return pockets;
        }
    }
}
