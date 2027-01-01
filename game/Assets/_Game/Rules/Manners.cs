using System.Collections.Generic;

namespace Wayc.Rules
{
    /// <summary>What people do with their hands when words are not enough.</summary>
    public enum Gesture { None, Startle, CoverEyes, Facepalm, Reach, ShakeHead, Lean, Surrender, Dance, Pose, Blown, Relief, Laugh }

    /// <summary>A sound somebody makes without saying anything.</summary>
    public enum Grunt { Mhm, Hmm, Aha, Oh, Ooh, Oops, Ugh, Gasp, Laugh, Sigh, Tsk, Yawn, Chew, Gulp, Sip, Burp, Cough, Sniff, Hum, Phew }

    /// <summary>
    /// How passengers behave when their things are handled. Only about what everybody can see already: nobody may give away
    /// that something is hidden or forbidden.
    /// </summary>
    public static class Manners
    {
        private static readonly Dictionary<string, Gesture> InUse = new Dictionary<string, Gesture>
        {
            ["Pistol"] = Gesture.Surrender, ["WaterPistol"] = Gesture.Surrender, ["NotAPistol"] = Gesture.Surrender, ["HairDryer"] = Gesture.Blown,
            ["Headphones"] = Gesture.Dance, ["AlarmClock"] = Gesture.Startle, ["Umbrella"] = Gesture.Startle, ["ChefKnife"] = Gesture.Startle, ["Razor"] = Gesture.Startle,
            ["Camera"] = Gesture.Pose, ["Sunglasses"] = Gesture.Laugh, ["NeckPillow"] = Gesture.Laugh, ["Lipstick"] = Gesture.Laugh, ["Hat"] = Gesture.Laugh,
            ["Underpants"] = Gesture.CoverEyes, ["Knickers"] = Gesture.CoverEyes, ["Notebook"] = Gesture.CoverEyes, ["TrouserBelt"] = Gesture.CoverEyes,
            ["Banana"] = Gesture.Reach, ["Sandwich"] = Gesture.Reach, ["Chocolate"] = Gesture.Reach, ["Crisps"] = Gesture.Reach, ["Cheese"] = Gesture.Reach, ["Cake"] = Gesture.Reach,
            ["WaterBottle"] = Gesture.Reach, ["Thermos"] = Gesture.Reach, ["TeddyBear"] = Gesture.Reach, ["PotPlant"] = Gesture.Reach, ["Wallet"] = Gesture.Reach,
            ["Toothpaste"] = Gesture.Facepalm, ["Shampoo"] = Gesture.Facepalm, ["PuzzleCube"] = Gesture.Facepalm, ["Charger"] = Gesture.Facepalm, ["Shirt"] = Gesture.Facepalm,
            ["Pen"] = Gesture.ShakeHead, ["PillBottle"] = Gesture.ShakeHead, ["BlisterPills"] = Gesture.ShakeHead, ["Socks"] = Gesture.ShakeHead, ["HairBrush"] = Gesture.ShakeHead,
            ["SnowGlobe"] = Gesture.Lean, ["Keys"] = Gesture.Lean, ["FilmScript"] = Gesture.Lean, ["Book"] = Gesture.Lean, ["Jeans"] = Gesture.Lean, ["TShirt"] = Gesture.Pose
        };

        public static Gesture Using(ItemSpec item) => InUse.TryGetValue(item.Id, out Gesture gesture) ? gesture : Gesture.None;

        /// <summary>When it is only held up for everybody to see.</summary>
        public static Gesture Shown(ItemSpec item) => item.Id is "Underpants" or "Knickers" ? Gesture.CoverEyes : Gesture.None;

        public static Gesture About(Antic antic) => antic switch
        {
            Antic.Again => Gesture.ShakeHead, Antic.Encore => Gesture.Facepalm, Antic.Noticed => Gesture.Laugh, Antic.Shaken => Gesture.Reach, Antic.Stared => Gesture.Lean, _ => Gesture.None
        };

        /// <summary>What can be heard from somebody who does that. Null is nothing.</summary>
        public static Grunt? Sound(Gesture gesture) => gesture switch
        {
            Gesture.Startle => Grunt.Gasp, Gesture.Surrender => Grunt.Gasp, Gesture.CoverEyes => Grunt.Ugh, Gesture.Facepalm => Grunt.Sigh, Gesture.ShakeHead => Grunt.Tsk,
            Gesture.Lean => Grunt.Hmm, Gesture.Dance => Grunt.Hum, Gesture.Relief => Grunt.Phew, Gesture.Laugh => Grunt.Laugh, _ => (Grunt?)null
        };

        /// <summary>Noises made with the voice, where you could hear who it is. They are converted to somebody else, like the lines. The rest have only breath or food in them.</summary>
        public static bool IsVoiced(Grunt grunt) => grunt is Grunt.Mhm or Grunt.Hmm or Grunt.Aha or Grunt.Oh or Grunt.Ooh or Grunt.Oops or Grunt.Ugh or Grunt.Hum or Grunt.Sigh;

        /// <summary>What to do in front of the microphone.</summary>
        public static string HowTo(Grunt grunt) => grunt switch
        {
            Grunt.Mhm => "Mhm. You agree, without really listening.",
            Grunt.Hmm => "Hmm. Something about this bag is not right.",
            Grunt.Aha => "Aha! You have found it.",
            Grunt.Oh => "Oh. You had not expected that.",
            Grunt.Ooh => "Ooh. That looks nice. Or tasty.",
            Grunt.Oops => "Oops. Nobody saw that.",
            Grunt.Ugh => "Ugh. It smells, or it is sticky.",
            Grunt.Gasp => "Gasp: a quick, frightened breath in.",
            Grunt.Laugh => "Ha-ha-ha! Short, and with a lot of voice, almost like words. Not only breath.",
            Grunt.Sigh => "Sigh: a long and tired one.",
            Grunt.Tsk => "Tsk, tsk. With the tongue.",
            Grunt.Yawn => "Yawn with your voice on: aaah-oooh-ah. Not only breath.",
            Grunt.Chew => "Chew on something crunchy, close to the microphone.",
            Grunt.Gulp => "Gulp: drink three big mouthfuls of water.",
            Grunt.Sip => "Sip something hot, loudly, and then: aah.",
            Grunt.Burp => "Burp. A small one. A real one is best.",
            Grunt.Cough => "Cough, as if somebody had sprayed you with perfume.",
            Grunt.Sniff => "Sniff at something, twice.",
            Grunt.Hum => "Hum a tune that nobody has written, for a few seconds.",
            _ => "Pheeew! Say it like a word, with your voice falling. Do not whistle or blow."
        };
    }
}
