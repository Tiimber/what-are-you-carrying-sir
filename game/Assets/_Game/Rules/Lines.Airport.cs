using System.Collections.Generic;

namespace Wayc.Rules
{
    /// <summary>What the loudspeaker says when nothing in particular has happened, which is most of the time.</summary>
    public static partial class Lines
    {
        /// <summary>At the start of a shift, where the airport has nothing of its own to say or has just said it.</summary>
        private const string Welcome = "Welcome to {0}. We apologise in advance.";

        /// <summary>What the loudspeaker says at the start of a shift. The airport's own welcome comes first, and then every other time.</summary>
        /// <param name="again">It has just been said.</param>
        public static string WelcomeTo(string airport, bool again = false) => string.Format(again ? Welcome : Welcomes.TryGetValue(airport, out string own) ? own : Welcome, airport);

        public static bool HasWelcome(string airport) => Welcomes.ContainsKey(airport);

        /// <summary>By the name on the sign.</summary>
        private static readonly Dictionary<string, string> Welcomes = new Dictionary<string, string>
        {
            ["Malmö Puruts Airport"] = "Welcome to {0}. Please have your passport ready. We have had ours ready since six.",
            ["Los Angeless International"] = "Welcome to {0}. Please arrive three hours before your flight, and four hours before your close-up.",
            ["London Heathrough"] = "Welcome to {0}. The queue starts here. It also starts over there. Please choose one and stand by it.",
            ["Sydknee Kingsford Myth"] = "Welcome to {0}. You have been travelling for 24 hours. Please do not lie down until you are told to.",
            ["Reykjavik Keflavague"] = "Welcome to {0}. The floor is warm because of volcanic activity. This is a feature.",
            ["Cape Down International"] = "Welcome to {0}. Please wash your hands. We are not saying why.",
            ["Tokyo Hanedon't"] = "Welcome to {0}. Everything is running on time. Please do not be the exception.",
            ["Rio de Janowhere"] = "Welcome to {0}. The noise you hear is a rehearsal. So was the one yesterday.",
            ["Stockholm Arlater"] = "Welcome to {0}. If you have any questions, please consider whether they are really necessary.",
            ["Singapore Changeover"] = "Welcome to {0}. You may notice that everything is clean. We notice when it is not.",
            ["New Yolk J.F. Okay"] = "Welcome to {0}. Please keep moving. If you have stopped, somebody is already behind you.",
            ["Nairobee Jomo"] = "Welcome to {0}. Reception is poor today. We have spoken to the giraffe.",
            ["Anchorrage Ted Seasoned"] = "Welcome to {0}. Sunset was in November. Thank you for your patience.",
            ["Do Buy International"] = "Welcome to {0}. Security is on your left, after the perfume, the gold, the watches and the other gold.",
            ["Cuzco't Alejandro"] = "Welcome to {0}. Please walk slowly. There is not enough air for everybody to hurry.",
            ["Paris Charles de Gone"] = "Welcome to {0}. All our staff are on a break. This is a recording, and it would also like a break.",
            ["Queuestown Wakatipsy"] = "Welcome to {0}. Please do not jump off anything until you have signed the form.",
            ["Cairopractor International"] = "Welcome to {0}. Some of our signs are 4,000 years old. They are still more up to date than the screens.",
            ["Lost Wages Harry Greed"] = "Welcome to {0}. Nine out of ten bags arrive. Would you like to place a bet?",
            ["Can't-mandu"] = "Welcome to {0}. You are now higher up than most aircraft would like.",
            ["Havanap Jose Mañana"] = "Welcome to {0}. The spare parts have arrived. We are now waiting for the thing they belong to.",
            ["Beijing Taxiing"] = "Welcome to {0}. Your gate is a short walk away. Please bring food and water for the walk.",
            ["Pisa Galileaning"] = "Welcome to {0}. The floor is level. We have checked it, and it is you.",
            ["Fidget International"] = "Welcome to {0}. Please relax. This is not advice, it is an instruction.",
            ["Marraketchup Menara"] = "Welcome to {0}. To find the exit, turn left, turn left, turn left, and ask somebody.",
            ["Lost Seoul Incheonvenient"] = "Welcome to {0}. This announcement has been updated. There are no new words, but it is now 4 percent faster.",
            ["Buenos Errors Ezeizoops"] = "Welcome to {0}. Dinner is at eleven. Your flight is also at eleven. Please decide what matters.",
            ["Athinks Therefore I Am"] = "Welcome to {0}. Why are you travelling? Please take your time. It is a good question.",
            ["Honolulater Daniel K. Anyway"] = "Welcome to {0}. Shoes are optional. Trousers are not. We have had to add this.",
            ["Aggra-vation Kheria"] = "Welcome to {0}. The view is on your right. So is the back of the person who is photographing it.",
            ["Toronto Pardon"] = "Welcome to {0}. We are sorry. You have done nothing wrong, and neither have we. We are just sorry.",
            ["Antanananananarivo"] = "Welcome to {0}. This announcement would have been longer, but the name took all the time we had.",
            ["Amsterdam Skip-All"] = "Welcome to {0}. We are below sea level. Please do not pull out anything that looks like a plug.",
            ["Denpassport Ngurah Why"] = "Welcome to {0}. If your glasses are missing, please have some fruit ready and stay calm.",
            ["Mexi-go City"] = "Welcome to {0}. Tonight's match is in lane 3. Please do not take the side of the suitcase.",
            ["Zurich Clocked-in"] = "Welcome to {0}. This announcement was planned for one second ago. An inquiry has been started.",
            ["Hong Kong Check Laptop"] = "Welcome to {0}. If you have lost a shirt, please look at the left wing of flight PU 88.",
            ["Galápagoslow"] = "Welcome to {0}. Your luggage is on its way. Please tell your grandchildren what it looks like.",
            ["Istanbulky"] = "Welcome to {0}. Please lower your voice. Somebody is asleep, and we work around her.",
            ["Easter Egg Island"] = "Welcome to {0}. Nobody is looking at you. Please do not turn around to check.",
            ["Ulaan-Barter"] = "Welcome to {0}. The nearest other building is on Thursday.",
            ["Saint Elsewhere"] = "Welcome to {0}. Congratulations. Most flights only come close.",
            ["Roswell That Ends Well"] = "Welcome to {0}. Nothing has happened here. If you saw it, please stop having seen it.",
            ["Bangkok Souvenir-bhumi"] = "Welcome to {0}. The scales are broken. They were fine until your flight.",
            ["Berlin Eventually"] = "Welcome to {0}. We open soon. Until then, please use the airport as if it were finished.",
            ["El Too Alto"] = "Welcome to {0}. If you feel dizzy, that is the height. If you do not, please sit down, because something is wrong.",
            ["Maldives Below"] = "Welcome to {0}. The lower lounge is closed. It has fish in it.",
            ["Longqueuebyen"] = "Welcome to {0}. The night is four months long. Your delay will not feel like much.",
            ["Victoria Stumbles"] = "Welcome to {0}. That roar is the waterfall. The other roar is not, so please walk a little faster.",
            ["McMurky Field"] = "Welcome to {0}. All directions are north. Your gate is north."
        };

        public static readonly string[] Announcements =
        {
            "This is an announcement to all passengers. Please don't leave your luggage unattended.",
            "To all passengers on flight PU 404: there is a small delay of 2 hours. Please buy some drinks and chillax while waiting.",
            "Personal announcement to Otto Pilot. Please go to gate 9B urgently. They cannot find the other one.",
            "The moving walkway is now a walkway.",
            "Would the owner of a grey suitcase please describe it in more detail.",
            "Gate 14 has moved to gate 15. Gate 15 has been informed, and is not happy.",
            "The flight that is now boarding is full. Would those who are on it please look less surprised.",
            "Would the passenger who is running please stop. Your flight left yesterday.",
            "The lift is out of order. The stairs are also out of order, but you can't tell by looking.",
            "A left shoe has been found in the departure hall. We are now looking for somebody who is walking in a circle.",
            "Free wireless internet is available in the whole airport. It is not connected to anything.",
            "The quiet lounge is closed because of complaints about the noise.",
            "Priority boarding has begun. Everybody has priority. Please form one long queue.",
            "The information desk has run out of information. New information is expected on Thursday.",
            "Would Miss Connection please go to gate 22. It is too late, but they would like to meet you.",
            "Last call for flight PU 405. This is the third last call. We mean it less every time.",
            "Smoking is only allowed in the designated area, which is in another country.",
            "The clock in the departure hall is right. It is the flights that are wrong.",
            "Please keep your boarding pass ready. Please keep your passport ready. Please keep a hand free for the other things.",
            "The restaurant by gate 6 would like to apologise for the soup.",
            "We would like to thank those of you who are waiting patiently. Both of you.",
            "Luggage from flight PU 398 is now arriving on belt 3. Luggage from flight PU 399 is arriving on holiday.",
            "Please do not sit on the luggage belt. It goes further than you think.",
            "The captain of flight PU 406 has arrived. Would the aircraft please do the same.",
            "A pair of glasses has been found. If you cannot read the sign, they are probably yours.",
            "Passengers travelling with small children may board first. Passengers travelling away from small children may board now.",
            "The fire alarm will be tested at some point today. If you hear it, please guess.",
            "Water is available after security. It costs the same as a small car.",
            "Would the last person in the queue please let us know. We have lost sight of you.",
            "This is a reminder that reminders are given every few minutes.",
            "Gate 31 is a 25 minute walk from here. Your flight leaves from gate 31 in 20 minutes.",
            "The charging point by gate 8 is free again. Please approach it calmly, and one at a time.",
            "Would Mr Justin Time please hurry.",
            "The massage chair at gate 11 has not let go of a passenger. Staff are on their way with a coin.",
            "Today's weather at your destination is the same as here, but more expensive.",
            "The pet relief area has moved. The old one is now the business lounge. Please tell your pet.",
            "We have been asked to play some calming music. We do not have any.",
            "Please stand on the right and walk on the left. If you are on the ceiling, please contact staff.",
            "An umbrella has been handed in. It is raining, so it has also been handed out.",
            "This announcement was recorded earlier. Whatever you are doing now, we had nothing to do with it."
        };

        /// <summary>When the same kind of mistake has been made so many times that there is nothing left to say about it.</summary>
        public static readonly string[] Repeated =
        {
            "It has happened again. You know what we mean. Thank you.",
            "Regarding security: please see the previous announcement, and the one before that.",
            "Security has done it again. We have stopped counting, but we have not stopped noticing.",
            "For those who missed the last mistake at security, there is now a new one.",
            "The sign that says how long it has been since the last mistake has been taken down. It kept saying zero.",
            "This is no longer an announcement. It is a tradition.",
            "There has been another one. We would tell you more, but we are tired.",
            "The same thing has gone wrong at security. At least they are consistent."
        };
    }
}
