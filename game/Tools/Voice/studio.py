"""The voice studio: record a few tones of voice, and the game's lines are spoken in them.

Everything happens on this computer. The page only answers this computer, and nothing is uploaded.

    recording of a tone -> line spoken in that tone -> converted to each passenger voice, or to the loudspeaker
    a speaker with an accent -> line spoken in that accent, by a man -> converted to a woman, or by both
    recording of a noise -> cut up in attempts -> disguised for each passenger voice and the officer

Nobody in the game sounds like the person who recorded it. Work files are in private/ (not in git): samples/<tone>.wav,
takes/<line>.wav, lines/<line>.wav, noises/<noise>.wav, speakers/<speaker>.wav (speakers.py) and state.json. The finished clips go to Assets/_Game/Resources/Voices/<voice>/<line>.ogg.
"""
import argparse
import collections
import functools
import io
import hashlib
import itertools
import json
import os
import queue
import re
import subprocess
import sys
import threading
import time
import traceback
import webbrowser
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
from pathlib import Path
from urllib.parse import parse_qs, urlparse

import numpy as np
import soundfile as sf

import speech as sp
from aloud import aloud, sounds

HERE = Path(__file__).resolve().parent
SCRIPT = HERE / "script.json"
PRIVATE = Path(os.environ.get("WAYC_VOICE_PRIVATE", HERE / "private"))
CLIPS = Path(os.environ.get("WAYC_VOICE_CLIPS", HERE.parents[1] / "Assets/_Game/Resources/Voices"))
STATE = PRIVATE / "state.json"
QUEUE = PRIVATE / "queue.json"      # what was still to be made, to go on with after a stop or a crash
PORT = 8770
MOST_MEMORY = 15    # gigabytes: when the process that speaks has grown past it, a new one takes over
EFFECTS = 4         # raise it when an effect in speech.py changes: all clips are then shifted again

# The officer's noises: whom they are converted to, and semitones of pitch and head for those that are only shifted.
OFFICERS = [{"id": "officer", "speaker": "p334", "tune": 0, "pitch": -4, "headSize": 3},
            {"id": "officer-2", "speaker": "p232", "tune": 0, "pitch": -4, "headSize": 3}]
ENDINGS = 2         # raise it when speech.py gets better at hearing what does not belong: all lines are then listened to again
RESTS = 1           # raise it when speech.py gets better at pauses between sentences: accents that are read as English get them again
STRAY = .35         # seconds: an accent may hesitate a little longer between two words than you do
NOISES = 1          # raise it when the noises are made in another way
CLEAR, TURNS = .9, 4     # a woman who is made from a man has to be heard this well, and how many attempts she gets
LONGEST = 4         # seconds that a noise may last
ANNOUNCER = {"id": "loudspeaker", "speaker": "p374", "tune": -1}
ATTEMPTS = 4        # of each noise, so that it is not the same one every time

# How lively the model speaks (0.25 calm to 1 wild), how to act it, and something to read that brings out the tone.
TONES = {
    "calm": (.45, "Yourself on an ordinary day. A little tired, a little bored, answering a question.",
             "Hello. Yes, that is my bag. I packed it this morning, just after breakfast. There is a shirt, a book, and a pair of slippers. My flight leaves in about an hour, I think."),
    "cheerful": (.6, "In a really good mood. You are going on holiday, and everyone is nice today.",
                 "Oh, thank you so much! That was quick. See, I told you there was nothing to worry about! You have a lovely airport. I'm going to the beach, and I even remembered my sunglasses this time!"),
    "annoyed": (.55, "You have queued for forty minutes. Sighing, stressing the wrong words, still just about polite.",
                "Seriously? Again? I have been standing here for forty minutes. I took off my belt. I took off my shoes. What more do you want from me? Could we please just get this over with?"),
    "upset": (.75, "Somebody just threw away your things. Loud, hurt, and completely innocent.",
              "No, no, no! You can't do that! That was a present! I bought it yesterday, and it was expensive! I haven't done anything wrong! I want to speak to your manager, right now!"),
    "loudspeaker": (.3, "The calmest person at the airport. Slow, clear and polite, no matter what you are reading.",
                    "Good afternoon, ladies and gentlemen. This is an announcement for all passengers. The coffee machine at gate four is out of order. We apologise for any inconvenience. Thank you for your patience."),
}

lock = threading.RLock()        # held while the state is read, changed and written
jobs: queue.PriorityQueue = queue.PriorityQueue()
order = itertools.count()
pending: dict[str, tuple[int, int]] = {}    # queued and running jobs, in order; the number tells a stopped job from a new one
errors: dict[str, str] = {}
now: dict = {}                  # what is being made: its name, when it began and how far it has come
pace = collections.defaultdict(lambda: collections.deque(maxlen=30))    # seconds that the latest of each kind took


def script() -> dict:
    return json.loads(SCRIPT.read_text())


def load() -> dict:
    d = json.loads(STATE.read_text()) if STATE.exists() else {}
    return {k: d.get(k, {}) for k in ("made", "clips", "tries", "say", "check", "convert", "mark")}


def change(fn) -> None:
    with lock:
        d = load()
        fn(d)
        PRIVATE.mkdir(parents=True, exist_ok=True)
        new = STATE.with_suffix(".new")
        new.write_text(json.dumps(d, indent=1, ensure_ascii=False))
        new.replace(STATE)


def stamp(*parts) -> str:
    return digest(tuple((str(p),) if not isinstance(p, Path) else (p, p.stat().st_mtime_ns, p.stat().st_size) if p.exists() else (p,) for p in parts))


@functools.lru_cache(50_000)            # the page asks all the time, and the recordings are large
def digest(parts: tuple) -> str:
    h = hashlib.sha1()
    for p, *version in parts:
        h.update((p.read_bytes() if version else b"-") if isinstance(p, Path) else p.encode())
        h.update(b"|")
    return h.hexdigest()[:12]


def sample(tone: str) -> Path: return PRIVATE / "samples" / f"{tone}.wav"
def take(line: str) -> Path: return PRIVATE / "takes" / f"{line}.wav"
def spoken(line: str) -> Path: return PRIVATE / "lines" / f"{line}.wav"
def speaker_sample(who: str) -> Path: return PRIVATE / "speakers" / f"{who}.wav"
def noise(key: str) -> Path: return PRIVATE / "noises" / f"{key}.wav"
def accented(voice: str, line: str) -> Path: return PRIVATE / "accents" / voice / f"{line}.wav"
def clip(voice: str, line: str) -> Path: return CLIPS / voice / f"{line}.ogg"


def voices_of(line: dict, voices: list[dict]) -> list[dict]:
    return [ANNOUNCER] if line["tone"] == "loudspeaker" else voices


def respelled(line: dict, d: dict) -> list[str]:
    """Part of what a line is made from, when it has a word that the model needs help with."""
    say = d["say"].get(line["id"]) or line["text"]
    return [sounds(say)] if sounds(say) != say else []


def recipe(line: dict, d: dict) -> str:
    """What the spoken line is made from. Empty when its tone has not been recorded."""
    if take(line["id"]).exists():
        return stamp("take", take(line["id"]))
    if not sample(line["tone"]).exists():
        return ""
    return stamp(line["text"], d["say"].get(line["id"], ""), d["tries"].get(line["id"], 0), TONES[line["tone"]][0], sample(line["tone"]), *respelled(line, d))


def clip_recipe(line: dict, d: dict, voices: list[dict]) -> str:
    return stamp(recipe(line, d), EFFECTS, json.dumps(voices_of(line, voices)))


def finished(line: dict, d: dict, voices: list[dict]) -> bool:
    return bool(recipe(line, d)) and d["clips"].get(line["id"]) == clip_recipe(line, d, voices) \
        and all(clip(v["id"], line["id"]).exists() for v in voices_of(line, voices))


def listened(line: dict, d: dict) -> bool:
    """Whether somebody has checked that nothing is said after the line. What you say yourself is not checked."""
    return take(line["id"]).exists() or (d["check"].get(line["id"]) or {}).get("endings") == ENDINGS


def read_as(accent: dict, line: dict, d: dict) -> str:
    """What a speaker with an accent is given to read, when that changes how the clip is made. speech.py writes out the numbers for everybody."""
    say = d["say"].get(line["id"]) or line["text"]
    return say if accent["reading"] == "en" else aloud(say)


def accent_recipe(accent: dict, line: dict, d: dict) -> str:
    key = f"{accent['id']}/{line['id']}"
    return stamp(line["text"], d["say"].get(line["id"], ""), d["tries"].get(key, 0), TONES[line["tone"]][0], json.dumps(accent), EFFECTS, ENDINGS,
                 *([read_as(accent, line, d)] if read_as(accent, line, d) != (d["say"].get(line["id"]) or line["text"]) else []), *respelled(line, d))


def restless(accent: dict, line: dict, d: dict) -> bool:
    """Whether it was made before there were pauses between the sentences. Those who read it as their own language stop by themselves."""
    return accent["reading"] == "en" and re.search(sp.SENTENCES, line["text"]) is not None \
        and (d["check"].get(f"{accent['id']}/{line['id']}") or {}).get("rests") != RESTS


def accent_done(accent: dict, line: dict, d: dict) -> bool:
    return d["clips"].get(f"{accent['id']}/{line['id']}") == accent_recipe(accent, line, d) \
        and all(clip(f"{accent['id']}-{who}", line["id"]).exists() for who in ("man", "woman"))


def passengers(s: dict) -> list[dict]:
    return [l for l in s["lines"] if l["tone"] != "loudspeaker"]


class Speaker:
    """The models, in a process of their own. When it dies a new one tries the same line once more."""
    process: subprocess.Popen | None = None

    def ask(self, **question) -> dict:
        if not Path(question["sample"]).exists():
            raise RuntimeError(f"The voice {Path(question['sample']).stem} is missing. Run Tools/Voice/setup.sh again.")
        for _ in range(2):
            if self.process is None:
                self.process = subprocess.Popen([sys.executable, str(HERE / "speech.py")], stdin=subprocess.PIPE, stdout=subprocess.PIPE,
                                                text=True, start_new_session=True)
            try:
                self.process.stdin.write(json.dumps(question) + "\n")
                self.process.stdin.flush()
                answer = self.process.stdout.readline()
            except BrokenPipeError:
                answer = ""
            if not answer:
                print("The speech model stopped, probably out of memory. Starting it again.", flush=True)
                self.close()
                continue
            r = json.loads(answer)
            if r.pop("memory") > MOST_MEMORY:
                self.close()
            if "error" in r:
                raise RuntimeError(r["error"])
            return r
        raise RuntimeError("The speech model stopped twice, probably out of memory. Close something large and try again.")

    def close(self) -> None:
        if self.process:
            self.process.kill()
            self.process.wait()
            self.process = None


speaker = Speaker()


def make(line: dict, voices: list[dict]) -> None:
    """Speaks the line if anything it is made from has changed, and then makes its clips."""
    key, d = line["id"], load()
    wanted = recipe(line, d)
    if not wanted or finished(line, d, voices) and listened(line, d):
        return
    if d["made"].get(key) == wanted and spoken(key).exists() and not listened(line, d):
        now["step"] = "listening for what does not belong"
        r = speaker.ask(check=str(spoken(key)), text=line["text"], say=d["say"].get(key) or line["text"], sample=str(sample(line["tone"])))
        result = r.pop("result")

        def checked(d: dict) -> None:
            d["check"][key] = {**r, "endings": ENDINGS}
            if result != "clean":
                d["mark"].pop(key, None)
                d["clips"].pop(key, None)       # they have to be converted again
            if result == "spoiled":
                d["made"].pop(key, None)        # and this one spoken again
        change(checked)
        d = load()
        if finished(line, d, voices):
            return
    if d["made"].get(key) != wanted or not spoken(key).exists():
        check = None
        if take(key).exists():
            sp.write(spoken(key), sp.read(take(key)))
        else:
            say = d["say"].get(key) or line["text"]
            now["step"] = "speaking"
            check = speaker.ask(text=line["text"], say=say, sample=str(sample(line["tone"])), lively=TONES[line["tone"]][0],
                                  seed=d["tries"].get(key, 0), out=str(spoken(key)))

        def done(d: dict) -> None:
            d["made"][key] = wanted
            d["check"].pop(key, None)
            d["mark"].pop(key, None)            # it is another attempt now
            if check:
                d["check"][key] = {**check, "endings": ENDINGS}
        change(done)
    target = clip_recipe(line, d, voices)
    said, all_of = {}, len({v["speaker"] for v in voices_of(line, voices)})
    for v in voices_of(line, voices):
        if v["speaker"] not in said:                # two voices may share a speaker
            now["step"] = f"turning it into person {len(said) + 1} of {all_of}"
            said[v["speaker"]] = converted(spoken(key), v["speaker"], line["text"])
        a = sp.shift(said[v["speaker"]], v["tune"], v["tune"] * .6)
        sp.write(clip(v["id"], key), sp.loudspeaker(a) if v["id"] == "loudspeaker" else a)
    change(lambda d: d["clips"].__setitem__(key, target))


def converted(source: Path, who: str, text: str = "", seed: int = 1) -> np.ndarray:
    """The same words in somebody else's voice. Changing it adds clicks of its own after the last word of the text."""
    work = PRIVATE / "work"
    sp.write(work / "from.wav", sp.clean(sp.read(source)))
    speaker.ask(source=str(work / "from.wav"), sample=str(speaker_sample(who)), out=str(work / "to.wav"), seed=seed)
    a = sp.clean(sp.read(work / "to.wav"))
    return sp.without_clicks(a, aloud(text)) if text else a


def turned(accent: dict, line: dict) -> dict:
    """Turns the man into the woman. It may blur the words, so she is listened to, and the clearest attempt is kept → what was heard."""
    man, voice = accented(f"{accent['id']}-man", line["id"]), str(speaker_sample(accent["woman"]))
    best, trial = None, PRIVATE / "work" / "woman.ogg"       # heard the way the game plays it: packing can tip an unclear word over
    for seed in range(1, TURNS + 1):
        now["step"] = "the woman" + (f", attempt {seed}" if seed > 1 else "")
        a = converted(man, accent["woman"], line["text"], seed)
        sp.write(trial, a)
        check = speaker.ask(hear=str(trial), text=line["text"], sample=voice)
        if not best or check["score"] > best["score"]:
            best = check
            sp.write(clip(f"{accent['id']}-woman", line["id"]), a)
        if best["score"] >= CLEAR:
            break
    return {**best, "pauses": []}


def unheard(accent: dict, line: dict, d: dict) -> bool:
    """Whether nobody has listened to the woman who was made from the man."""
    return accent["reading"] == "en" and "woman" not in (d["check"].get(f"{accent['id']}/{line['id']}") or {})


def make_accent(accent: dict, line: dict) -> None:
    key, d = f"{accent['id']}/{line['id']}", load()
    if accent_done(accent, line, d):
        if restless(accent, line, d):
            rest_accent(accent, line)
        elif unheard(accent, line, d):
            her, his = turned(accent, line), d["check"].get(key) or {"score": 1, "heard": "", "pauses": []}
            change(lambda d: d["check"].__setitem__(key, {**his, **({"score": her["score"], "heard": her["heard"]} if her["score"] < his["score"] else {}), "woman": her["score"]}))
        return
    target, checks = accent_recipe(accent, line, d), []
    for who in ("man", "woman"):
        now["step"] = f"the {who}"
        voice, file = f"{accent['id']}-{who}", accented(f"{accent['id']}-man", line["id"])
        if who == "woman" and accent["reading"] == "en":        # he has the accent, and keeps it when he is turned into her
            checks.append(turned(accent, line))
            continue
        file = accented(voice, line["id"])
        checks.append(speaker.ask(text=line["text"], say=read_as(accent, line, d), sample=str(speaker_sample(accent[who])),
                                  lively=TONES[line["tone"]][0], seed=d["tries"].get(key, 0), reading=accent["reading"], stray=STRAY, out=str(file)))
        sp.write(clip(voice, line["id"]), sp.clean(sp.read(file)))
    worst = min(checks, key=lambda c: c["score"])
    odd = list(dict.fromkeys(p for c in checks for p in c["pauses"]))
    change(lambda d: (d["check"].__setitem__(key, {**worst, "pauses": odd, "rests": RESTS, "woman": checks[-1]["score"]}), d["mark"].pop(key, None)))
    change(lambda d: (d["clips"].pop(key, None), d["clips"].__setitem__(key, target)))       # last, as the newest
    list_accents()


def rest_accent(accent: dict, line: dict) -> None:
    """The same words, with pauses between the sentences."""
    key, man = f"{accent['id']}/{line['id']}", accented(f"{accent['id']}-man", line["id"])
    now["step"] = "pauses between the sentences"
    check = speaker.ask(rest=str(man), text=line["text"], stray=STRAY, sample=str(speaker_sample(accent["man"])))
    if check.pop("changed"):
        sp.write(clip(f"{accent['id']}-man", line["id"]), sp.without_clicks(sp.clean(sp.read(man)), aloud(line["text"])))
    her = turned(accent, line)
    worst = her if her["score"] < check["score"] else check
    change(lambda d: d["check"].__setitem__(key, {**worst, "pauses": check["pauses"], "rests": RESTS, "woman": her["score"]}))


def list_accents() -> None:
    """Tells the game which accents have nearly all of their lines. The others are not used yet."""
    s, d = script(), load()
    lines = passengers(s)
    ready = [a["id"] for a in s["accents"] if sum(accent_done(a, l, d) for l in lines) >= .9 * len(lines)]
    file = CLIPS / "accents.txt"
    if (file.read_text().split() if file.exists() else []) != ready:
        file.parent.mkdir(parents=True, exist_ok=True)
        file.write_text("\n".join(ready))


def converts(key: str, d: dict) -> bool:
    """Whether a noise is turned into somebody else, or only shifted. Decided by the game, unless it was changed on the page."""
    return d["convert"].get(key, next(g["voiced"] for g in script()["grunts"] if g["id"] == key))


def noise_recipe(key: str, voices: list[dict], d: dict) -> str:
    return stamp("noise", noise(key), NOISES, OFFICERS, converts(key, d), json.dumps(voices)) if noise(key).exists() else ""


def attempts(a: np.ndarray) -> list[np.ndarray]:
    """Cuts the recording where it is quiet for a while. What is much weaker than the rest is hardly a noise, but a chair or a breath."""
    parts = sp.speech(a, .6)
    level = [float(np.sqrt(np.mean(a[start:end] ** 2))) for start, end in parts]
    strong = [p for p, l in zip(parts, level) if l > max(level) / 4]
    found = []
    for start, end in sorted(sorted(strong, key=lambda p: p[0] - p[1])[:ATTEMPTS]):
        one = a[max(0, start - int(.04 * sp.RATE)):end + int(.08 * sp.RATE)][:LONGEST * sp.RATE].copy()
        if end - start > LONGEST * sp.RATE:
            one[-sp.RATE // 3:] *= np.linspace(1, 0, sp.RATE // 3, dtype=np.float32)
        found.append(one)
    return found


def make_noise(key: str, voices: list[dict]) -> None:
    """Disguises every attempt for everybody."""
    d = load()
    target = noise_recipe(key, voices, d)
    if not target or d["clips"].get(key) == target:
        return
    ones = attempts(sp.clean(sp.read(noise(key))))
    gap, work, said = np.zeros(sp.RATE // 2, np.float32), PRIVATE / "work", {}
    for v in [*OFFICERS, *voices]:
        if converts(key, d):
            if v["speaker"] not in said:        # all at once: the model wants more to go on than an "oh"
                sp.write(work / "noise.wav", np.concatenate([x for one in ones for x in (gap, one)] + [gap]))
                whole, at, said[v["speaker"]] = converted(work / "noise.wav", v["speaker"]), 0, []
                for one in ones:
                    at += len(gap)
                    said[v["speaker"]].append(whole[max(0, at - sp.RATE // 20):at + len(one) + sp.RATE // 10])
                    at += len(one)
            clips = [sp.shift(one, v["tune"], v["tune"] * .6) for one in said[v["speaker"]]]
        else:
            clips = [sp.shift(one, v["pitch"], v["headSize"]) for one in ones]
        for n, one in enumerate(clips, 1):
            sp.write(clip(v["id"], f"{key}-{n}"), one, -23)
        for n in range(len(clips) + 1, ATTEMPTS + 1):
            clip(v["id"], f"{key}-{n}").unlink(missing_ok=True)
            clip(v["id"], f"{key}-{n}").with_name(f"{key}-{n}.ogg.meta").unlink(missing_ok=True)
    change(lambda d: d["clips"].__setitem__(key, target))


def tidy() -> int:
    """Removes clips of lines that are no longer in the game, but only ones the studio made."""
    s, removed = script(), 0
    known = {l["id"] for l in s["lines"]} | {g["id"] for g in s["grunts"]}
    for whole in [k for k in load()["clips"] if k.split("/")[-1] not in known]:
        key = whole.split("/")[-1]
        for path in CLIPS.glob(f"*/{key}.ogg"):
            path.unlink()
            path.with_name(path.name + ".meta").unlink(missing_ok=True)
            removed += 1
        for file in (spoken(key), *(PRIVATE / "accents").glob(f"*/{key}.wav")):
            file.unlink(missing_ok=True)
        change(lambda d: [d[part].pop(whole, None) for part in d])
    return removed


# --- the queue: one thing at a time, since the models fill the graphics processor ---

NOW, ANNOUNCED, SOON, LATER = range(4)     # a few lines, announcements (they can only be heard), a portion of the rest, and everything that is missing


def add(name: str, fn, hurry: int) -> None:
    with lock:
        errors.pop(name, None)
        number = hurry, next(order)
        pending[name] = number
    jobs.put((number, name, fn))


def remember() -> None:
    with lock:
        new = QUEUE.with_suffix(".new")
        new.write_text(json.dumps(sorted(pending, key=pending.get)))
        new.replace(QUEUE)


def go_on() -> None:
    """Puts back what was in the queue when the studio stopped."""
    s = script()
    known = {l["id"] for l in s["lines"]} | {g["id"] for g in s["grunts"]} | {f"{a['id']}/{l['id']}" for a in s["accents"] for l in passengers(s)}
    for key in json.loads(QUEUE.read_text()) if QUEUE.exists() else []:
        if key in known:
            add_line(key)
    d = load()
    for g in s["grunts"]:                       # they are quickly made, also when the way they are made has changed
        if noise(g["id"]).exists() and d["clips"].get(g["id"]) != noise_recipe(g["id"], s["voices"], d):
            add_line(g["id"], NOW)
    for l in s["lines"]:
        if finished(l, d, s["voices"]) and not listened(l, d):
            add_line(l["id"], SOON)
    for a in s["accents"]:                      # made before, but not the way it would be made now
        for l in passengers(s):
            if f"{a['id']}/{l['id']}" in d["clips"] and (not accent_done(a, l, d) or restless(a, l, d) or unheard(a, l, d)):
                add_line(f"{a['id']}/{l['id']}", SOON)
    if pending:
        print(f"Going on with the {len(pending)} lines that were left.", flush=True)


def kind(key: str) -> str:
    return key.split("/")[0] if "/" in key else "noise" if key.startswith("grunt-") else "line"


def progress(busy: list[str]) -> dict | None:
    """What is being made, and how many seconds are left when the rest take as long as the latest ones did."""
    doing = dict(now)
    if "key" not in doing:
        return None
    took = {k: sum(p) / len(p) for k, p in list(pace.items()) if len(p) >= 3}
    usual = sum(took.values()) / len(took) if took else 0
    spent = time.time() - doing["since"]
    left = sum(took.get(kind(k), usual) for k in busy) - min(spent, took.get(kind(doing["key"]), usual))
    return {"key": doing["key"], "step": doing["step"], "seconds": round(spent), "left": round(left) if took else None}


def worker() -> None:
    while True:
        if jobs.empty():
            speaker.close()         # the models take several gigabytes, also when they have nothing to say
        number, name, fn = jobs.get()
        with lock:
            if pending.get(name) != number:     # stopped, or asked for again later
                continue
        began = time.time()
        now.update(key=name, since=began, step="")
        try:
            fn()
            if time.time() - began > .5:            # or it was finished already
                pace[kind(name)].append(time.time() - began)
        except Exception as e:
            traceback.print_exc()
            with lock:
                errors[name] = f"{type(e).__name__}: {e}"
        finally:
            now.clear()
            with lock:
                if pending.get(name) == number:
                    del pending[name]
                remember()


def add_line(key: str, hurry: int = LATER) -> None:
    def run() -> None:
        s = script()                            # the text may have changed while it waited
        accent, _, name = key.rpartition("/")
        if key in {g["id"] for g in s["grunts"]}:
            make_noise(key, s["voices"])
        for line in s["lines"]:
            if line["id"] == name and accent:
                make_accent(next(a for a in s["accents"] if a["id"] == accent), line)
            elif line["id"] == name:
                make(line, s["voices"])
    if hurry > NOW and any(l["id"] == key and l["tone"] == "loudspeaker" for l in script()["lines"]):
        hurry = ANNOUNCED
    add(key, run, hurry)


def portion(few: str | None) -> int:
    return LATER if few is None else NOW if int(few) < 10 else SOON


def spread(keys: list[str], few: int) -> list[str]:
    """Some of them, taken from here and there, to hear more than one temper."""
    return keys[::max(1, len(keys) // max(1, few))][:few]


past: dict = {"read": 0, "hours": []}


def history(s: dict, d: dict) -> list[dict]:
    """How many sounds were finished in each of the last 24 hours, by the clock. What was made more than once counts where it was made last."""
    if time.time() - past["read"] < 10:
        return past["hours"]
    files = [("accents", clip(f"{a['id']}-woman", l["id"])) for a in s["accents"] for l in passengers(s) if f"{a['id']}/{l['id']}" in d["clips"]]
    files += [("announcer" if l["tone"] == "loudspeaker" else "yours", clip(voices_of(l, s["voices"])[-1]["id"], l["id"])) for l in s["lines"] if l["id"] in d["clips"]]
    files += [("noises", clip("officer", f"{g['id']}-1")) for g in s["grunts"]]
    first = int(time.time() // 3600 - 23) * 3600
    hours = [{"from": first + n * 3600, "yours": 0, "announcer": 0, "noises": 0, "accents": 0} for n in range(24)]
    for what, file in files:
        try:
            n = int((file.stat().st_mtime - first) // 3600)
        except FileNotFoundError:
            continue
        if 0 <= n < 24:
            hours[n][what] += 1
    past.update(read=time.time(), hours=hours)
    return hours


def view() -> dict:
    s = script()
    with lock:
        d, busy, wrong = load(), sorted(pending, key=pending.get), dict(errors)
    when = {key: n for n, key in enumerate(d["clips"])}
    made = {a["id"]: sorted((l["id"] for l in passengers(s) if accent_done(a, l, d)), key=lambda i: when[f"{a['id']}/{i}"]) for a in s["accents"]}
    return {
        "now": progress(busy), "history": history(s, d), "busy": busy, "errors": wrong, "voices": s["voices"],
        "tones": [{"id": t, "how": how, "text": text, "sample": stamp(sample(t)) if sample(t).exists() else ""} for t, (_, how, text) in TONES.items()],
        "noises": [{**g, "sample": stamp(noise(g["id"])) if noise(g["id"]).exists() else "", "made": d["clips"].get(g["id"], ""), "converts": converts(g["id"], d),
                    "parts": sum(clip("officer", f"{g['id']}-{n}").exists() for n in range(1, ATTEMPTS + 1))} for g in s["grunts"]],
        "accents": [{"id": a["id"], "marks": {i: d["mark"][f"{a['id']}/{i}"] for i in made[a["id"]] if f"{a['id']}/{i}" in d["mark"]},
                     "made": {i: d["clips"][f"{a['id']}/{i}"] for i in made[a["id"]]},        # the newest last
                     "checks": {i: d["check"].get(f"{a['id']}/{i}") for i in made[a["id"]]}} for a in s["accents"]],
        "lines": [{**l, "say": d["say"].get(l["id"], ""), "check": d["check"].get(l["id"]), "mark": d["mark"].get(l["id"]), "take": take(l["id"]).exists(), "ready": bool(recipe(l, d)),
                   "done": finished(l, d, s["voices"]), "made": d["clips"].get(l["id"], "")} for l in s["lines"]],
    }


def save_recording(raw: bytes, rate: int, path: Path, shortest: float) -> dict:
    a = np.frombuffer(raw[:len(raw) // 4 * 4], "<f4").copy()
    if not len(a) or not np.isfinite(a).all() or np.abs(a).max() < .004:
        return {"ok": False, "note": "Nothing was heard. Is it the right microphone?"}
    peak = float(np.abs(a).max())
    if rate != sp.RATE:
        import librosa
        a = librosa.resample(a, orig_sr=rate, target_sr=sp.RATE)
    a = sp.trim(a)
    if a is None or len(a) < .3 * sp.RATE:
        return {"ok": False, "note": "No speech was found. Try again, a little louder."}
    seconds = len(a) / sp.RATE
    if seconds < shortest:
        return {"ok": False, "note": f"Only {seconds:.0f} seconds. Read the whole text, at least {shortest:.0f} seconds are needed."}
    if path.exists():
        path.replace(path.with_name(path.stem + ".before.wav"))
    sp.write(path, a)
    note = "It was so loud that it may crackle. Move back a little and try again." if peak > .985 else \
        "It was very quiet. Closer to the microphone would be better." if peak < .04 else ""
    return {"ok": True, "note": f"Saved, {seconds:.0f} seconds. {note}".strip()}


class Page(BaseHTTPRequestHandler):
    def log_message(self, *_) -> None:
        pass

    def reply(self, code: int, body, kind: str = "application/json") -> None:
        data = body if isinstance(body, bytes) else json.dumps(body, ensure_ascii=False).encode()
        self.send_response(code)
        for name, value in (("Content-Type", kind), ("Content-Length", str(len(data))), ("Cache-Control", "no-store")):
            self.send_header(name, value)
        self.end_headers()
        self.wfile.write(data)

    def handle_request(self, fn) -> None:
        # Only this page may talk to the server, not another website that is open in the browser.
        hosts = {f"{h}:{self.server.server_address[1]}" for h in ("127.0.0.1", "localhost")}
        origin = self.headers.get("Origin")
        if self.headers.get("Host") not in hosts or (origin is not None and origin.removeprefix("http://") not in hosts):
            return self.reply(403, {"error": "only from this computer"})
        url = urlparse(self.path)
        q = {k: v[0] for k, v in parse_qs(url.query).items()}
        s = script()
        # Whatever ends up in a file name has to exist already.
        sounds, accents = {g["id"] for g in s["grunts"]}, {a["id"] for a in s["accents"]}
        known = {"tone": TONES, "noise": sounds, "accent": accents,
                 "line": {l["id"] for l in s["lines"]} | {f"{g}-{n}" for g in sounds for n in range(1, ATTEMPTS + 1)},
                 "voice": {"loudspeaker", *(o["id"] for o in OFFICERS), *(v["id"] for v in s["voices"]), *(f"{a}-{w}" for a in accents for w in ("man", "woman"))}}
        if any(q[k] not in names for k, names in known.items() if k in q):
            return self.reply(400, {"error": "unknown tone, noise, accent, line or voice"})
        try:
            fn(url.path, q)
        except (BrokenPipeError, ConnectionResetError):
            pass
        except Exception as e:
            traceback.print_exc()
            self.reply(500, {"error": f"{type(e).__name__}: {e}"})

    def do_GET(self) -> None: self.handle_request(self.get)
    def do_POST(self) -> None: self.handle_request(self.post)

    def get(self, path: str, q: dict) -> None:
        if path == "/":
            return self.reply(200, (HERE / "studio.html").read_bytes(), "text/html; charset=utf-8")
        if path == "/state":
            return self.reply(200, view())
        file = sample(q["tone"]) if path == "/sample" and "tone" in q else clip(q["voice"], q["line"]) if path == "/clip" and {"voice", "line"} <= q.keys() else None
        if file is None or not file.exists():
            return self.reply(404, {"error": "not found"})
        if path == "/sample":                       # as the model hears it; the file itself is left as it was recorded
            heard = io.BytesIO()
            sf.write(heard, sp.clean(sp.read(file)), sp.RATE, format="WAV", subtype="PCM_16")
            return self.reply(200, heard.getvalue(), "audio/wav")
        self.reply(200, file.read_bytes(), "audio/ogg" if file.suffix == ".ogg" else "audio/wav")

    def post(self, path: str, q: dict) -> None:
        size = int(self.headers.get("Content-Length", 0))
        if size > 60_000_000:
            return self.reply(413, {"error": "that recording is too long"})
        body = self.rfile.read(size)
        if path == "/sample":
            return self.reply(200, save_recording(body, int(q["rate"]), sample(q["tone"]), 6))
        if path == "/noise":
            r = save_recording(body, int(q["rate"]), noise(q["noise"]), .2)
            if r["ok"]:
                add_line(q["noise"], NOW)
                remember()
            return self.reply(200, r)
        if path == "/take":
            r = save_recording(body, int(q["rate"]), take(q["line"]), .3)
            if r["ok"]:
                add_line(q["line"], NOW)
                remember()
            return self.reply(200, r)
        if path == "/untake":
            take(q["line"]).unlink(missing_ok=True)
            add_line(q["line"], NOW)
        elif path == "/again":
            key = f"{q['accent']}/{q['line']}" if "accent" in q else q["line"]
            change(lambda d: d["tries"].__setitem__(key, d["tries"].get(key, 0) + 1))
            add_line(key, NOW)
        elif path == "/say":
            text = " ".join(body.decode().split())[:400]
            change(lambda d: d["say"].__setitem__(q["line"], text) if text else d["say"].pop(q["line"], None))
            add_line(q["line"], NOW)
        elif path == "/accent":
            tidy()
            s, d = script(), load()
            accent = next(a for a in s["accents"] if a["id"] == q["accent"])
            with lock:
                waiting = set(pending)
            left = [k for l in passengers(s) if not accent_done(accent, l, d) and (k := f"{accent['id']}/{l['id']}") not in waiting]
            for key in spread(left, int(q.get("limit", len(left)))):
                add_line(key, portion(q.get("limit")))
        elif path == "/convert":                    # a noise: turned into somebody else, or only shifted
            change(lambda d: d["convert"].__setitem__(q["noise"], q["on"] == "1"))
            add_line(q["noise"], NOW)
        elif path == "/mark":                       # something odd about it: to come back to, or not a problem
            key = f"{q['accent']}/{q['line']}" if "accent" in q else q["line"]
            change(lambda d: d["mark"].__setitem__(key, q["as"]) if q["as"] in ("later", "fine") else d["mark"].pop(key, None))
        elif path == "/one":                        # before everything else, also when it was already waiting
            add_line(f"{q['accent']}/{q['line']}" if "accent" in q else q["line"], NOW)
        elif path == "/make":
            tidy()
            s, d = script(), load()
            with lock:
                waiting = set(pending)
            left = [l for l in s["lines"] if l["id"] not in waiting and recipe(l, d) and not finished(l, d, s["voices"])]
            if "next" in q:
                for key in spread([l["id"] for l in left], int(q["next"])):
                    add_line(key, portion(q["next"]))
                left = []
            seen: dict[str, int] = {}
            for line in left:
                if q.get("tone", line["tone"]) != line["tone"]:
                    continue
                seen[line["tone"]] = seen.get(line["tone"], 0) + 1
                if seen[line["tone"]] <= int(q.get("limit", 1000)):
                    add_line(line["id"])
        elif path == "/stop":
            with lock:
                pending.clear()
        else:
            return self.reply(404, {"error": "not found"})
        remember()
        self.reply(200, {"ok": True})


def main() -> None:
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("--make", action="store_true", help="make every line that is missing or out of date, without the page")
    ap.add_argument("--accent", help="with --make: this accent instead")
    ap.add_argument("--limit", type=int, default=1000, help="with --make: at most this many lines")
    ap.add_argument("--port", type=int, default=PORT)
    ap.add_argument("--quiet", action="store_true", help="don't open the browser")
    args = ap.parse_args()
    if args.make:
        print(f"{tidy()} old clips removed")
        s, d = script(), load()
        for accent in [a for a in s["accents"] if a["id"] == args.accent]:
            left = [l for l in passengers(s) if not accent_done(accent, l, d)][:args.limit]
            for i, line in enumerate(left, 1):
                make_accent(accent, line)
                print(f"{i}/{len(left)}  {line['text']}", flush=True)
        if args.accent:
            return speaker.close()
        for g in s["grunts"]:
            make_noise(g["id"], s["voices"])
        todo = [l for l in s["lines"] if recipe(l, d) and not finished(l, d, s["voices"])][:args.limit]
        for i, line in enumerate(todo, 1):
            make(line, s["voices"])
            print(f"{i}/{len(todo)}  {load()['check'].get(line['id'], {}).get('score', 'own')}  {line['text']}", flush=True)
        speaker.close()
        return
    try:
        server = ThreadingHTTPServer(("127.0.0.1", args.port), Page)
    except OSError:
        raise SystemExit(f"Port {args.port} is taken. The studio is probably already open: http://127.0.0.1:{args.port}")
    PRIVATE.mkdir(parents=True, exist_ok=True)
    go_on()
    threading.Thread(target=worker, daemon=True).start()
    print(f"Voice studio: http://127.0.0.1:{args.port}  (Ctrl+C stops it)", flush=True)
    if not args.quiet:
        webbrowser.open(f"http://127.0.0.1:{args.port}")
    try:
        server.serve_forever()
    except KeyboardInterrupt:
        with lock:                  # or the line that is stopped halfway would be taken out of the queue
            if speaker.process:
                speaker.process.kill()
            os._exit(0)


if __name__ == "__main__":
    main()
