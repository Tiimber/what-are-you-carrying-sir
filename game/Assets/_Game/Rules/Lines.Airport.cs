namespace Wayc.Rules
{
    /// <summary>What the loudspeaker says when nothing in particular has happened, which is most of the time.</summary>
    public static partial class Lines
    {
        /// <summary>At the start of every shift, with the name of the airport.</summary>
        public const string Welcome = "Welcome to {0}. We apologise in advance.";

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
