"""The voice studio: record a few tones of voice, and the game's lines are spoken in them.

Everything happens on this computer. The page only answers this computer, and nothing is uploaded.

    recording of a tone -> line spoken in that tone -> one clip per passenger voice, or the loudspeaker effect

Work files are in private/ (not in git): samples/<tone>.wav, takes/<line>.wav, lines/<line>.wav and state.json. The
finished clips go to Assets/_Game/Resources/Voices/<voice>/<line>.ogg.
"""
import argparse
import io
import hashlib
import itertools
import json
import os
import queue
import subprocess
import sys
import threading
import traceback
import webbrowser
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
from pathlib import Path
from urllib.parse import parse_qs, urlparse

import numpy as np
import soundfile as sf

import speech as sp

HERE = Path(__file__).resolve().parent
SCRIPT = HERE / "script.json"
PRIVATE = Path(os.environ.get("WAYC_VOICE_PRIVATE", HERE / "private"))
CLIPS = Path(os.environ.get("WAYC_VOICE_CLIPS", HERE.parents[1] / "Assets/_Game/Resources/Voices"))
STATE = PRIVATE / "state.json"
QUEUE = PRIVATE / "queue.json"      # what was still to be made, to go on with after a stop or a crash
PORT = 8770
MOST_MEMORY = 15    # gigabytes: when the process that speaks has grown past it, a new one takes over
EFFECTS = 3         # raise it when an effect in speech.py changes: all clips are then shifted again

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
pending: dict[str, int] = {}    # queued and running jobs; the number tells a stopped job from a new one
errors: dict[str, str] = {}


def script() -> dict:
    return json.loads(SCRIPT.read_text())


def load() -> dict:
    d = json.loads(STATE.read_text()) if STATE.exists() else {}
    return {k: d.get(k, {}) for k in ("made", "clips", "tries", "say", "check")}


def change(fn) -> None:
    with lock:
        d = load()
        fn(d)
        PRIVATE.mkdir(parents=True, exist_ok=True)
        new = STATE.with_suffix(".new")
        new.write_text(json.dumps(d, indent=1, ensure_ascii=False))
        new.replace(STATE)


def stamp(*parts) -> str:
    h = hashlib.sha1()
    for p in parts:
        h.update((p.read_bytes() if p.exists() else b"-") if isinstance(p, Path) else str(p).encode())
        h.update(b"|")
    return h.hexdigest()[:12]


def sample(tone: str) -> Path: return PRIVATE / "samples" / f"{tone}.wav"
def take(line: str) -> Path: return PRIVATE / "takes" / f"{line}.wav"
def spoken(line: str) -> Path: return PRIVATE / "lines" / f"{line}.wav"
def clip(voice: str, line: str) -> Path: return CLIPS / voice / f"{line}.ogg"


def voices_of(line: dict, voices: list[dict]) -> list[dict]:
    return [{"id": "loudspeaker"}] if line["tone"] == "loudspeaker" else voices


def recipe(line: dict, d: dict) -> str:
    """What the spoken line is made from. Empty when its tone has not been recorded."""
    if take(line["id"]).exists():
        return stamp("take", take(line["id"]))
    if not sample(line["tone"]).exists():
        return ""
    return stamp(line["text"], d["say"].get(line["id"], ""), d["tries"].get(line["id"], 0), TONES[line["tone"]][0], sample(line["tone"]))


def clip_recipe(line: dict, d: dict, voices: list[dict]) -> str:
    return stamp(recipe(line, d), EFFECTS, json.dumps(voices_of(line, voices)))


def finished(line: dict, d: dict, voices: list[dict]) -> bool:
    return bool(recipe(line, d)) and d["clips"].get(line["id"]) == clip_recipe(line, d, voices) \
        and all(clip(v["id"], line["id"]).exists() for v in voices_of(line, voices))


class Speaker:
    """The models, in a process of their own. When it dies a new one tries the same line once more."""
    process: subprocess.Popen | None = None

    def speak(self, **question) -> dict:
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
    if not wanted or finished(line, d, voices):
        return
    if d["made"].get(key) != wanted or not spoken(key).exists():
        check = None
        if take(key).exists():
            sp.write(spoken(key), sp.read(take(key)))
        else:
            say = d["say"].get(key) or line["text"]
            check = speaker.speak(text=line["text"], say=say, sample=str(sample(line["tone"])), lively=TONES[line["tone"]][0],
                                  seed=d["tries"].get(key, 0), out=str(spoken(key)))

        def done(d: dict) -> None:
            d["made"][key] = wanted
            d["check"].pop(key, None)
            if check:
                d["check"][key] = check
        change(done)
    a = sp.clean(sp.read(spoken(key)))
    target = clip_recipe(line, d, voices)
    for v in voices_of(line, voices):
        sp.write(clip(v["id"], key), sp.loudspeaker(a) if v["id"] == "loudspeaker" else sp.shift(a, v["pitch"], v["headSize"]))
    change(lambda d: d["clips"].__setitem__(key, target))


def tidy() -> int:
    """Removes clips of lines that are no longer in the game, but only ones the studio made."""
    s, removed = script(), 0
    lines = {l["id"]: l for l in s["lines"]}
    for key in [k for k in load()["clips"] if k not in lines]:
        for path in CLIPS.glob(f"*/{key}.ogg"):
            path.unlink()
            path.with_name(path.name + ".meta").unlink(missing_ok=True)
            removed += 1
        spoken(key).unlink(missing_ok=True)
        change(lambda d: [d[part].pop(key, None) for part in d])
    return removed


# --- the queue: one thing at a time, since the models fill the graphics processor ---

def add(name: str, fn, first: bool = False) -> None:
    with lock:
        errors.pop(name, None)
        number = next(order)
        pending[name] = number
    jobs.put((0 if first else 1, number, name, fn))


def remember() -> None:
    with lock:
        new = QUEUE.with_suffix(".new")
        new.write_text(json.dumps(sorted(pending, key=pending.get)))
        new.replace(QUEUE)


def go_on() -> None:
    """Puts back what was in the queue when the studio stopped."""
    known = {l["id"] for l in script()["lines"]}
    for key in json.loads(QUEUE.read_text()) if QUEUE.exists() else []:
        if key in known:
            add_line(key)
    if pending:
        print(f"Going on with the {len(pending)} lines that were left.", flush=True)


def worker() -> None:
    while True:
        if jobs.empty():
            speaker.close()         # the models take several gigabytes, also when they have nothing to say
        _, number, name, fn = jobs.get()
        with lock:
            if pending.get(name) != number:     # stopped, or asked for again later
                continue
        try:
            fn()
        except Exception as e:
            traceback.print_exc()
            with lock:
                errors[name] = f"{type(e).__name__}: {e}"
        finally:
            with lock:
                if pending.get(name) == number:
                    del pending[name]
                remember()


def add_line(key: str, first: bool = False) -> None:
    def run() -> None:
        s = script()                            # the text may have changed while it waited
        for line in s["lines"]:
            if line["id"] == key:
                make(line, s["voices"])
    add(key, run, first)


def view() -> dict:
    s = script()
    with lock:
        d, busy, wrong = load(), sorted(pending, key=pending.get), dict(errors)
    return {
        "busy": busy, "errors": wrong, "voices": s["voices"],
        "tones": [{"id": t, "how": how, "text": text, "sample": stamp(sample(t)) if sample(t).exists() else ""} for t, (_, how, text) in TONES.items()],
        "lines": [{**l, "say": d["say"].get(l["id"], ""), "check": d["check"].get(l["id"]), "take": take(l["id"]).exists(), "ready": bool(recipe(l, d)),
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
        if q.get("tone", "calm") not in TONES or ("line" in q and q["line"] not in {l["id"] for l in s["lines"]}) \
                or q.get("voice", "loudspeaker") not in {"loudspeaker", *(v["id"] for v in s["voices"])}:
            return self.reply(400, {"error": "unknown tone, line or voice"})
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
        if path == "/take":
            r = save_recording(body, int(q["rate"]), take(q["line"]), .3)
            if r["ok"]:
                add_line(q["line"], True)
                remember()
            return self.reply(200, r)
        if path == "/untake":
            take(q["line"]).unlink(missing_ok=True)
            add_line(q["line"], True)
        elif path == "/again":
            change(lambda d: d["tries"].__setitem__(q["line"], d["tries"].get(q["line"], 0) + 1))
            add_line(q["line"], True)
        elif path == "/say":
            text = " ".join(body.decode().split())[:400]
            change(lambda d: d["say"].__setitem__(q["line"], text) if text else d["say"].pop(q["line"], None))
            add_line(q["line"], True)
        elif path == "/make":
            tidy()
            s, d = script(), load()
            with lock:
                waiting = set(pending)
            seen: dict[str, int] = {}
            for line in s["lines"]:
                if q.get("tone", line["tone"]) != line["tone"] or line["id"] in waiting or finished(line, d, s["voices"]) or not recipe(line, d):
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
    ap.add_argument("--limit", type=int, default=1000, help="with --make: at most this many lines")
    ap.add_argument("--port", type=int, default=PORT)
    ap.add_argument("--quiet", action="store_true", help="don't open the browser")
    args = ap.parse_args()
    if args.make:
        print(f"{tidy()} old clips removed")
        s, d = script(), load()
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
