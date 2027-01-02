# What Are You Carrying, Sir?

A humorous airport security game. The player runs an X-ray checkpoint: scan
bags, spot what is wrong, inspect items by hand and decide what happens to them.

## Where to work

| Path | What it is |
|---|---|
| `game/` | **The new game. All work happens here.** Unity 6.7 LTS (`6000.7.1f1`), URP, new Input System |
| Everything else in the root (`Assets/`, `ProjectSettings/`, `Packages/`, ...) | The original 2018-2021 game. **Read-only reference for ideas and behaviour** |

- Do not edit, upgrade, reformat or delete the original, and do not open the
  repository root in Unity: a newer editor rewrites hundreds of files.
- The original may have uncommitted changes in the working tree. Leave them
  alone. Stage by path (`git add game CLAUDE.md`), never `git add -A`.
- This is a rewrite, not a port. Take ideas from the original, not its code
  structure. Its models, textures and materials do not need to be kept.
- Copy an asset from the original only when its licence is known. It contains
  paid and stock content (Obi, Adobe Stock and others).

## Target

A free game, released on Steam first. Around it come tools for players to create
their own content. They run locally to begin with and may be hosted later.

Desktop first (macOS and Windows), mobile (iOS and Android) later. Keep mobile
possible from the start:

- Everything must work with one pointer: tap, hold, drag. Keyboard shortcuts and
  hover are extras, never the only way to do something.
- Read input through Input System actions, not device checks in gameplay code.
- UI scales, respects safe areas and has touch-sized targets.
- Keep shaders, overdraw and physics affordable on a phone. The X-ray view is
  the main risk, since it stacks many transparent layers.

## Core loop

1. A passenger arrives from the left and puts a bag on the conveyor. Everything
   moves left to right: in, through the machine, inspected after it, out.
2. The player runs the belt forwards or backwards through the X-ray machine.
3. The X-ray shows contents coloured by material: metal, liquid, organic, other.
   Each material can be toggled on and off.
4. The player can open a bag, pick up an item, rotate it and look closer. Some
   items do something when inspected.
5. Each item gets a verdict: **OK**, **bin**, **tray** (scan it again
   separately) or **police**. After a rightful call to the police, nothing else in that bag counts.
6. A bag that leaves the belt is graded, A to F. An item that was never inspected counts
   as OK. The next passenger comes by itself.
7. Mistakes have consequences: loudspeaker announcements that escalate each time. They are
   the main feedback, and can only be heard: what is said over the loudspeaker is never shown as text while you work. The grade pops up in the corner with a picture per kind of mistake
   (`MistakeIcon`), and "What happened" on the TV has all of it in words (`ShiftLog`).
   There are no points, and the shift does not end before everything has been announced.

What is allowed depends on the airport, never on the item: an item only says what kind of
thing it is, and the airport's `Protocol` says what to do with that kind. A mission can add,
replace and remove rules for itself. In Hollywood,
pirated films are the worst crime there is and toy weapons are props. The TV lists what to
look out for before a mission and during a break, with details for each rule. New kinds
of trouble need material: items, lines, announcements and an airport that cares.

The ordinary protocol: weapons go to the police. Replicas and toys are banned too, but
are only binned. So are liquids over 100 ml. Laptops must be scanned alone in a
tray, which goes back to the start and passes the machine again by itself. Nail clippers are fine, however suspicious they look.

## Menus, missions and prompts

- All menus are on a TV that hangs in the checkpoint and is always at least partly
  in view (`Tv`, `TvMenu`). A mission is set up while the TV fills the view, then the
  camera backs away to the desk. A break moves back to the TV and stops time.
- A `MissionDefinition` says where, who comes and with what. The rules are the
  airport's, with the mission's own changes. The tutorial has three fixed passengers: one
  with nothing to hide, one who has not read the signs, and a prisoner in stripes. A
  passenger who is handled wrongly there comes again.
- The story is a `Career` (rules) through a `StoryDefinition` (ranks, and a stop for every airport with one
  shift each). It goes to 15 of the 50 airports: the list is `Editor/Route.cs`, and changing a line there is all it takes to swap one. Your own lost suitcase is always one airport ahead. It comes past on your own belt in Tokyo, where the right thing to do is to send it on (`MissionDefinition.Halfway`), and then not until the last passenger of the last shift (`Finale`), with a new bottle of shampoo in it. The first shift is 12 passengers and they grow slowly to 20, with up to 30 at busy airports (`Lineup.Length`). More than one mistake for every second passenger is a
  warning, and the shift is done again. Three warnings lead back to where the rank began. Weapons and false arrests
  count extra. After the last airport it all goes round again. How much is left is a thin bar, never a number.
- A `WaitingLine` is the price of every opened bag: it grows while somebody is checked and shrinks with everybody who leaves. It makes people irritated, and when it is full
  somebody misses their flight, which is announced and counts as one ordinary mistake. It is shown as faces, never a number, stands still during breaks and does not exist in the tutorial.
- The `Crowd` is what the queue thinks of what it sees: it laughs at silly things and forgets the time for a while (the same joke again is half as funny), sighs at the seventh thing from the same bag
  and goes quiet after an arrest. It only knows what can be seen, and never whether you are right. The TV shows them all during a shift (`QueueScreen`), and what somebody says stays there until you look up from the bag.
- Labels describe and never reveal: "white powder in it", "heavy pistol". What it really is has to be found out, and the `Analyser` (from machine level 5) answers a `Question`. Yes or no takes
  3 seconds, and a no only rules out that one thing; everything takes 12. There is one quick question for each thing, so it has to be the right one, and glittering powder can be both a drug and an explosive. What a powder or pill really is, is a `Substance`. Its look is a hint (grains, colour, a letter on the pill, a muffin tin beside it)
  and never a proof: everything forbidden has something innocent that can look the same. Look-alikes only exist where there is an analyser, as do pills that are not what the papers say
  (`Paperwork.Swapped`). It never tells that something is hidden.
- `Encounters` makes one or two things in a shift different, never on the first day: two who travel together and may have half a pistol each, somebody with what you have just put in the bin, and somebody
  who has packed perfectly and is offended if you do not look. What they say gives nothing away, because most of them are innocent.
- What people carry never depends on where they are from. A test checks that nothing that packs a bag is even told.
- Everything about one passenger is a `Case`, so that somebody can wait beside the belt (`Step aside`) while the next one is checked. There is one place to wait, shared with the other room, so there are never more than
  two people to think of. It is possible once something of theirs has been tested, and from machine level 6 (`Machine.LetsAside`). Whoever is forgotten comes back by themselves at the end of the shift, angry.
- New tools come one at a time in the career: the analyser in Tokyo, the place beside the belt in Istanbulky and the other room in Berlin.
- What is carried goes over the belt and never through it (`Case.Carry`, `Case.Land`).
- The `OtherRoom` is for when you are still suspicious: from machine level 7, and only after an unclear answer about a powder or a pill (`Report.Unclear`). Right: they stay there and the queue gets shorter. Wrong: it costs time and nothing else, more for every time. Either they storm back and hold up the belt, or the
  officer from in there comes out and tells you off.
- A `Regular` has met the officer before and remembers how it went. The profile keeps the last 12, as the number that everything about a person comes from, and up to three come back in a shift.
  Those with a name of their own are kept by name and never forgotten.
- `Lineup` decides who comes: everybody with a name once, in a random place, and random people in between. Nearly half
  of all passengers are `honest` and have nothing forbidden at all; with those who happen not to, it is about 70 %.
- Airports are chosen on the `WorldMap` on the TV. Its land is dots in `Editor/WorldMap.txt`, made
  from Natural Earth (public domain). Every airport is open outside the career (`StoryDefinition.World`), and the career shows where it has been.
  For now that is to find the favourites among them. Later they may be locked until the story has been finished.
- The X-ray machine belongs to the airport and has a level from 1 to 11 (`MachineFeature`, table in
  `game/AIRPORTS.md`). `XRayScanner` draws the picture, `XRayMachine` does what better machines can:
  prints, side view, alarm, close-up, peeling, turning, the assistant and updates. What a
  passenger has in their pockets (`Pockets`) only matters where there is a body scanner. A
  `MachineFault` strikes halfway through the shift, and the supervisor tells about it then.
- Three players can share a game (`Profiles`): staff lockers on the first page of the TV, each with a career and what has been explained. `ProfileFile` saves them after
  every shift, with the file before as a backup. Nothing about a player goes in `PlayerPrefs`. An unfinished shift is not saved. A career is saved with the number of stops, and is moved to about the same place when the journey gets another length.
- Announcements are drawn from a `Deck`: everything is said once before anything is said again. One without a recording is mumbled through the loudspeaker. They are in `Lines.Airport.cs`.
- People come with one of 25 kinds of bag (`Editor/Suitcases.cs`), in different sizes and ways to open (`Bag.Panel`). Whoever owns something important that does
  not fit gets the first kind. All bags look about the same in the X-ray picture, and the bag never gives anything away.
- `Variety` gives a prop parts and colours that are not always the same. What hides something comes in the same variants as what does not.
- `Medicine` decides what the label and the doctor's note say. It is only checked where the protocol has a
  rule about `Threat.Undocumented`. A note that is picked up is pinned below the passport.
- A `Hideout` is an item that opens and has something in it: heels, bears, thermos flasks, hats and the lining
  of the bag. What is in it decides the verdict. Things people carry in all innocence look the same.
- A rule without a title is not shown on the TV, and belongs to a rule that mentions it.
- The TV has room for six rules, so a mission may not have more. `ContentBuilder` checks it.
- Things that do something in your hand are a `Device` (with a screen) or a `Gadget` (without): `Trinket`
  for small movements, `Garment` for what is folded, `Pages`, `Stages` (eaten step by step), `Squirter`,
  `Wearable` and a few of their own. What they do to you is an `Effect`, drawn on top of everything by `Glass`.
- `Quirks` are rolled when a bag is packed: a flaw in the clothes, and rarely a `Surprise` that falls out.
  They are only for fun and never change what the right verdict is.
- `Antics` notices what the officer does with things that has nothing to do with security (again and again, shaking,
  staring), and `Manners` has the gestures (`Gesture`, moved by `Movement`) and the noises (`Grunt`) of people. Nobody may give away that
  something is hidden or forbidden. The officer never says a word, only noises.
- Nobody interrupts themselves: `Talk` decides. What is `Important` waits for its turn, the rest is dropped, and only the furious break
  off. The loudspeaker talks no matter what. People are mostly quiet (`Person.Talkative`, more so for some): reactions are more common than small talk.
- Calculated sounds are levelled by `Loudness`, well below the voices at -19 dB. Give a new one a level, not a volume.
- Instructions are written in `Lessons.cs` and queued by `Guide`. Add a `Lesson` to
  `Introductions` when a mission brings something new: it is shown once per player.

## Tone

"A humorous take on the job of a security officer by the x-ray machines."

- The officer and the airport are deadpan and follow protocol. The absurdity
  comes from passengers, their excuses ("I'm a chef") and what they pack.
- The workplace is as dull as any airport: slow belts, the same announcements
  again and again, people who have queued forever.
- Consequences are told, not shown: a calm loudspeaker voice, never gore.
- Brands are parodies: Bapple, Slamsmug, Wa-o-hey, Gurgle, Chiao-you, Bocchia.
- Laugh at situations and bureaucracy, not at who people are.

## Look

Defined in `Palette.cs`, the only place colours are written: a dull, well-kept
institution in chunky rounded shapes, where the loud things are what passengers
bring. The X-ray picture imitates a real scanner: metal blue, organic orange,
liquid green, everything else pale. All art, voices and models may be made anew.

No emojis anywhere: not in the game, its texts, the code, commits or documents. If
a symbol is really needed, draw one in the game's own style.

## Long run, not now

- All 50 airports are built, spread over the whole world. The career goes to 15 and the rest are for free play. A map shows where they are and
  the flight path travelled in the story. Promotions never lead to the nearest airport: the
  journey goes back and forth over the globe. The list is in `game/AIRPORTS.md`.
- Several airports, each with its own X-ray machine. Better machines get better
  features (density alarms, side view and other perspectives, sharper picture), and a
  body scanner. Some can freeze the picture or save screenshots of it, to look at while
  the bag is being inspected.
- Players send missions to each other: a location, and passengers with luggage that are
  either seeded or decided in advance, with the actual luggage saved so that everybody gets
  the same. The sender decides what is on the laptops, the game does the packing. Rules
  come from the location, and the mission can add and remove some.
  Missions with a clock and fail conditions. First one: "My first work shift",
  08:00 to 12:00, failing at 3 weapons, 5 drugs or 1 false arrest.
- Passports, flagged people, a queue, hidden compartments, medicine checks.
- Laptops and phones that do something when inspected.
- Players can make their own passenger: name, luggage, book titles, voice, and a
  face extracted from a photo into an `Appearance`.
- Each airport is a parody of a real one, with traits of its country. Its name
  must be readable in several places around the checkpoint.
- Laptop and phone screens are drawn and animated in the game, not video files.
  More of them, to be discussed: a terminal, a playable console game, a useless assistant and cat photos.
- Every airport has something ridiculous going on outside the window.
- Loudspeaker voices in a few other languages. Until then all speech is English.

## Current milestone: one playable bag

One machine, one bag type, about 8 item types, the new X-ray look and all four
verdicts with scoring. Placeholder art is fine. Do not add later ideas until this
has been played and judged fun.

## Architecture

- Game rules (bag contents, verdicts, scoring, consequences) are plain C# with no
  scene dependency, covered by EditMode tests.
- MonoBehaviours stay thin: they show state and pass on input.
- Items, bags and passengers are ScriptableObjects. All content is local; the
  game must work offline.
- Bag generation is deterministic for a given seed.
- Use typed C# events, not string messages.
- No global `Game.instance`-style singletons.
- One MonoBehaviour per file, with the file named after the class.

## Useful places in the original

| Topic | File |
|---|---|
| Bag packing, opening, conveyor | `Assets/BagHandler.cs`, `Assets/BagProperties.cs` |
| Item inspection, verdicts, points | `Assets/BagContentProperties.cs` |
| Passenger reactions | `Assets/Person.cs` |
| Escalating announcements | `Assets/LoudspeakerLogic.cs` |
| Spoken lines and announcement ideas | `Assets/speaking_phrases.txt` |
| Feature ideas (Swedish) | `Assets/TODO.txt`, `Assets/Kickstarter.txt` |
| How it looked | `Kickstarter/*.png` |

## Working with Unity

Run from the repository root. Use the `unity:unity-cli` skill for details.

```bash
unity open game                                             # open the editor
unity status --until-ready --project-path "$PWD/game"       # wait for it
unity recompile game                                        # compile errors
unity commands --grep <word>                                # find a command
unity command test run --project-path "$PWD/game"           # EditMode tests, editor open
unity test game --mode EditMode                             # the same, editor closed
```

- Where people are from is a line in `Country.cs`: names, flag, passport cover and what most people there look like. Real
  countries, ordinary names, and now and then a name that is a pun. The joke is never the nationality.
- Nothing may float on a prop: print with `PropBuilder.Print` and stick things on with `Glue`, which follow the surface below.
  Only print what the real thing has printed on it. On clothes, use the `Tailor`. T-shirt prints are drawn in `Prints.cs`.
- Surfaces on top of each other need at least .004 between them, or they flicker.
- People are built by `Figure` from an `Appearance`, whether random or drawn from a
  photo. Women and men differ in shape, face, hair and clothes, and a test checks that most can be told apart. Faces show `Mood`. The photos themselves never go in the repository.
- Placeholder props, items and the checkpoint scene are generated by
  `game/Assets/_Game/Editor` (menu Wayc > Rebuild Placeholder Content). Change the
  code and rebuild; edits to the generated assets are overwritten.
- Airports 5 to 50 are made with a kit. `HallKit.cs` has the walls, windows, signs and places to choose from (`Look`),
  `Scenery.cs` has shapes, people, animals, vehicles and landscape, and `Act` plays what they do: a script of
  moments that repeats. Their halls are in `Halls.05.cs` and up, their rules, letters and days in `Journey.cs`.
  Menu Wayc > Build New Airports builds only what is missing.
- From level 8 the body scanner stands in front of the left fifth of most windows. Keep what matters to the right of it.
- Every airport has its own hall, built in `Halls.cs`: colours, signs and texts, where the
  window, the TV and the officer are (which moves the machine in the picture), and an
  animated scene outside. `Surroundings` swaps them. No two halls should look alike, and
  the airport's name must not end up behind the score card or the TV.
- `Voice` and `Accent` say who speaks with which voice. All of them are converted to other speakers, credited in `game/CREDITS.md`.
- Voices come from the voice studio, `game/Tools/Voice` (see its README). Whatever is
  said is a line in `Lines.cs`; a line without a clip is mumbled, so the game never
  waits for a recording. Recordings stay on the developer's computer, never in git.
- Passengers based on real people are caricatures with made-up details.
- X-ray meshes must be closed, because the machine measures the distance between
  front and back faces. See `XRayPart` and `XRayThickness.shader`.

- When the editor is open, change scenes, prefabs and assets through it. Do not
  hand-edit their YAML.
- Commit every `.meta` file together with its asset.
- Before calling something done: it compiles, tests pass, and visible changes
  have been checked in Play mode with a screenshot.
- Do not close the user's editor, or touch a Play mode session you did not start.

## Git

- The GitHub repository is **public**. Never commit secrets, licensed assets that
  may not be redistributed, or photos of real people without permission.
- Large binaries in `game/` go through Git LFS (`game/.gitattributes`).
- Commit in small steps. Push only when asked.
