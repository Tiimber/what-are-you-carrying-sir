# Voice studio

Makes the game's voices from a few recordings of one person. It runs on this Mac (Apple Silicon), and no sound is
uploaded anywhere. The idea and the method come from the author's earlier point-and-click game.

    Tools/Voice/setup.sh           once: installs the tools and the models
    Tools/Voice/studio.sh          opens the studio in the browser
    Tools/Voice/studio.sh --make   makes everything that is missing or out of date, without the page

1. **Record** five tones: calm, cheerful, annoyed, upset and loudspeaker. Each is a short text to read in character.
2. **Make**: every line is spoken in its tone (Chatterbox), checked by listening to it (Whisper), and tried up to three
   times. Passenger lines are then shifted to seven voices, from huge to tiny; alto and soprano are the women. Announcements get the loudspeaker effect. The recorded voice
   itself is never used: even the closest one is shifted a little.
3. **Listen and fix**: another attempt, another spelling, or your own acting of a single line.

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

The queue is kept in `private/queue.json`: after a crash or Ctrl+C, the studio goes on where it was the next time it
starts. "Stop" on the page empties it. The models run in a process of their own, which is replaced when it has grown past
15 GB (`MOST_MEMORY` in `studio.py`) or has died, and is closed when there is nothing left to say.
