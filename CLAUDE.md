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

Desktop first (macOS and Windows), mobile (iOS and Android) later. Keep mobile
possible from the start:

- Everything must work with one pointer: tap, hold, drag. Keyboard shortcuts and
  hover are extras, never the only way to do something.
- Read input through Input System actions, not device checks in gameplay code.
- UI scales, respects safe areas and has touch-sized targets.
- Keep shaders, overdraw and physics affordable on a phone. The X-ray view is
  the main risk, since it stacks many transparent layers.

## Core loop

1. A passenger arrives and puts a bag on the conveyor.
2. The player runs the belt forwards or backwards through the X-ray machine.
3. The X-ray shows contents coloured by material: metal, liquid, organic, other.
   Each material can be toggled on and off.
4. The player can open a bag, pick up an item, rotate it and look closer. Some
   items do something when inspected.
5. Each item gets a verdict: **OK**, **bin**, **tray** (scan it again
   separately) or **police**.
6. A bag that leaves the belt is scored. An item that was never inspected counts
   as OK.
7. Mistakes have consequences: loudspeaker announcements that escalate each time,
   warnings for wrong confiscations, and false arrests.

Tone: dry, absurd humour. Passengers comment while they wait and react to
verdicts. Brands are parodies (Bapple, Slamsmug).

Ideas for later, not now: passports, missions with a clock and fail conditions,
a passenger queue, hidden compartments, story mode, more machines and bags.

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
unity test game --mode EditMode                             # needs the editor closed
```

- When the editor is open, change scenes, prefabs and assets through it. Do not
  hand-edit their YAML.
- Commit every `.meta` file together with its asset.
- Before calling something done: it compiles, tests pass, and visible changes
  have been checked in Play mode with a screenshot.
- If `unity test` refuses because the editor is open, ask before closing it.

## Git

- The GitHub repository is **public**. Never commit secrets, licensed assets that
  may not be redistributed, or photos of real people without permission.
- Large binaries in `game/` go through Git LFS (`game/.gitattributes`).
- Commit in small steps. Push only when asked.
