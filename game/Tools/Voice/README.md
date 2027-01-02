# Voice studio

Makes the game's voices from a few recordings of one person, whom nobody can recognise in the game. It runs on this Mac (Apple Silicon), and no sound is
uploaded anywhere. The idea and the method come from the author's earlier point-and-click game.

    Tools/Voice/setup.sh           once: installs the tools and the models
    Tools/Voice/studio.sh          opens the studio in the browser
    Tools/Voice/studio.sh --make   makes everything that is missing or out of date, without the page

1. **Record** five tones: calm, cheerful, annoyed, upset and loudspeaker. Each is a short text to read in character.
2. **Make**: every line is spoken in its tone (Chatterbox), checked by listening to it (Whisper), and tried up to three
   times. It is then converted to seven other voices, from huge to tiny; alto and soprano are the women. The timing and the
   temper stay, the person does not. Announcements are converted too, and get the loudspeaker effect.
3. **Noises**: mhm, gulp, burp and so on, three or four attempts in one recording with a second of silence in between. They
   are cut apart, and much weaker attempts are left out. Those made with the voice are converted like the lines, the others
   get another pitch and another size of head. The page can change which. The officer has two voices, one for each shift.
4. **Accents**: conversion keeps the accent of whoever spoke, so these lines are read from the text by a speaker from there,
   and converted to a woman. The model smooths accents out, unless English is read as if it were the speaker's own
   language (`Reading` in `Accent.cs`). Man and woman then speak for themselves. It takes both: a British speaker who
   reads as if it were French still sounds British. Numbers and flights are written out in words for all
   voices (`aloud.py`): "31" became "three to one", and "PU" "poo". An accent is used in the game when nine tenths of its lines are made (`accents.txt`).
   The model likes to go on after a line with something of its own. `ending` in `speech.py` listens for it and cuts it
   off, or the line is spoken again. Raise `ENDINGS` in `studio.py` when it gets better, and every line is checked again.
5. **Listen and fix**: another attempt, another spelling, or your own acting of a single line. Lines that were hard to
   understand, or have a pause where the text has none (`odd_pauses`), are shown as "to look at", with a button for each accent. Numbers are checked by themselves, spelled the way they were said.
   Speakers who run their sentences together get pauses between them afterwards (`rested`), unless it makes the words harder to hear. Clicks and hiss after the last word are cut off (`without_clicks`). A woman who is made from a man is listened to as well, and made again when she is less clear (`turned`). Keep them for later, or dismiss them.

The voices belong to speakers in the CSTR VCTK Corpus, recorded for this kind of use and free to use with credit: see
`CREDITS.md`. Native speakers of other languages come from FLEURS, on the same terms. `speakers.py` fetches them all. Who has which voice is decided in `Voice.cs` and `Accent.cs`.
The voices that are built into macOS can't be used: its licence only allows them for personal, non-commercial projects.

How much a clip sounds like the person, measured with the speech model's own voice fingerprint: the recorded voice 0.85,
only shifted in pitch and size 0.63 to 0.81, converted 0.49 to 0.72. Different people are at 0.56 to 0.76.

Steady noise, such as a fan or air conditioning, is learned from the pauses of each recording and taken away, both before
the model hears it and from every finished line. The recordings themselves are kept as they are. Voices in the
background, music and bangs are not steady, and stay.

Only what has changed is made again. A new recording, a new text or a changed voice makes just the lines it affects.

| Where | What |
|---|---|
| `script.json` | Every spoken line and voice. Written by Unity from `Lines.cs` and `Voice.cs`; don't edit it |
| `private/` | Recordings and work files. **Not in git: back it up**, the voices can't be remade without it |
| `Assets/_Game/Resources/Voices/` | The finished clips. A line without one is mumbled |

Tones and their texts are in `studio.py`, effects in `speech.py` (raise `EFFECTS` in `studio.py` after changing one).
Chatterbox is MIT-licensed and marks its speech with an inaudible watermark.

A word that the model says wrong is written as it sounds in `SOUNDS` in `aloud.py`, such as "airloom" for "heirloom".
Every line with it is then made again the next time the studio starts, except for those you have said yourself.

Announcements are made before everything else, except for single lines that you ask for, as they can only be heard.

The queue is kept in `private/queue.json`: after a crash or Ctrl+C, the studio goes on where it was the next time it
starts. "Stop" on the page empties it. The models run in a process of their own, which is replaced when it has grown past
15 GB (`MOST_MEMORY` in `studio.py`) or has died, and is closed when there is nothing left to say.
