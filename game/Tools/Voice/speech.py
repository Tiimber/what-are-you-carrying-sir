"""Sound in, sound out: speaks a text in a recorded voice, listens to the result, and shifts it to other voices."""
import ctypes
import difflib
import functools
import gc
import json
import os
import re
import subprocess
import sys
import tempfile
from pathlib import Path

import numpy as np
import soundfile as sf
from scipy.ndimage import uniform_filter
from scipy.signal import butter, fftconvolve, istft, sosfilt, stft

from aloud import aloud, misread, numbers, sounds

RATE = 24000                 # what the speech model makes
WHISPER = "mlx-community/whisper-large-v3-turbo"
# Without an example it leaves out a number at the end when it may not write digits.
IN_WORDS = "Flight B A seven oh three, row eight, since nineteen seventy-six. Ninety-nine! Number five."
GOOD, TRIES = 0.85, 3        # good enough to stop trying, and how often to try
MISREAD = 0.75               # the most a line can get when a number in it is wrong
SPOILED = 0.6                # the most a line can get when something is said after it
STRAY, SHORT, LONG = .22, .1, 1.0    # seconds: a pause between two words, one between two sentences, and one that is too long anywhere
RESTED, REST = .25, .38      # seconds: a pause between two sentences that is shorter than the first is made as long as the second
TITLES = "mr.", "mrs.", "ms.", "dr.", "st."
SENTENCES = r"[.!?][\"')]* "
QUIET = .03                  # of the loudest: less than this is a pause
LINGER = .45                 # seconds: sound that goes on for longer after the last word is something else. Usually it is .15
_model = _converter = None
_target = None                # whose voice the converter has now
_tones: dict = {}            # what the model has learned from each recorded tone
_longest = 1000              # steps for the line being made: the model sometimes babbles until it is stopped


# --- files ---

def read(source: Path | bytes) -> np.ndarray:
    """Any sound file as mono at RATE."""
    data = source if isinstance(source, bytes) else source.read_bytes()
    raw = subprocess.run(["ffmpeg", "-v", "error", "-i", "pipe:0", "-ac", "1", "-ar", str(RATE), "-f", "f32le", "-"],
                         input=data, check=True, capture_output=True).stdout
    return np.frombuffer(raw, np.float32).copy()


def write(path: Path, a: np.ndarray, loudness: float = -19) -> None:
    """Fades the ends and evens out the loudness, so no line jumps out. Written beside the old file, then swapped."""
    a = a.astype(np.float32).copy()
    fade = min(int(RATE * .012), len(a) // 4)
    if fade:
        a[:fade] *= np.linspace(0, 1, fade, dtype=np.float32)
        a[-fade:] *= np.linspace(1, 0, fade, dtype=np.float32)
    voiced = np.abs(a) > .05 * (np.abs(a).max() + 1e-9)
    rms = float(np.sqrt(np.mean(a[voiced] ** 2))) if voiced.any() else 0
    if rms > 1e-5:
        a *= 10 ** (loudness / 20) / rms
        # Peaks above the limit are rounded off instead of cut.
        a = np.where(np.abs(a) > .7, np.sign(a) * (.7 + .25 * np.tanh((np.abs(a) - .7) / .25)), a)
    path.parent.mkdir(parents=True, exist_ok=True)
    new = path.with_name(path.stem + ".new" + path.suffix)
    sf.write(new, a, RATE, **({"format": "OGG", "subtype": "VORBIS"} if path.suffix == ".ogg" else {"subtype": "PCM_16"}))
    new.replace(path)


def speech(a: np.ndarray, gap: float = .35) -> list[tuple[int, int]]:
    """Where someone is speaking, as sample positions. Pauses shorter than `gap` seconds are part of the speech."""
    hop = RATE // 50
    n = len(a) // hop
    if n < 3:
        return []
    rms = np.sqrt(np.mean(a[:n * hop].reshape(n, hop) ** 2, axis=1) + 1e-12)
    floor, top = np.percentile(rms, 10), rms.max()
    loud, quiet = rms > max(min(floor * 3, top * .3), top * .06), rms > max(min(floor * 2, top * .1), top * .004)
    parts, i = [], 0
    while i < n:
        if not loud[i]:
            i += 1
            continue
        start = i
        while start > 0 and quiet[start - 1]:   # a word's quiet beginning and end belong to it
            start -= 1
        while i < n and quiet[i]:
            i += 1
        if parts and (start * hop - parts[-1][1]) < gap * RATE:
            parts[-1][1] = i * hop
        else:
            parts.append([start * hop, i * hop])
    return [(s, e) for s, e in parts if e - s > .1 * RATE]


def trim(a: np.ndarray) -> np.ndarray | None:
    """Without the silence at both ends. None if nobody spoke."""
    parts = speech(a)
    return a[max(0, parts[0][0] - int(.06 * RATE)):parts[-1][1] + int(.14 * RATE)].copy() if parts else None


def clean(a: np.ndarray, most: float = 24) -> np.ndarray:
    """A recording without the room it was made in. Fans and air conditioning sound the same all the time, so what is
    heard in the pauses is what to take away from everything, by at most `most` dB: silence would sound like a fault."""
    if len(a) < RATE // 4 or np.abs(a).max() < 1e-5:
        return a
    size, hop = 1024, 256
    f, _, z = stft(a, RATE, nperseg=size, noverlap=size - hop)
    power = np.abs(z) ** 2
    level = power[(f > 150) & (f < 5000)].sum(0)
    real = np.flatnonzero(level > level.max() * 1e-9)       # not silence that was added afterwards
    pauses = real[np.argsort(level[real])[:max(6, len(real) // 12)]]
    noise = np.convolve(np.pad(power[:, pauses].mean(1), 2, mode="edge"), np.ones(5) / 5, "valid") * 1.3
    # A short word may have no pause. What is nearly as loud as the speech is speech.
    noise *= min(1, np.percentile(level, 90) * 10 ** -2.6 / (noise[(f > 150) & (f < 5000)].sum() + 1e-20))
    gain, before = np.empty_like(power), np.maximum(power[:, 0] / (noise + 1e-20) - 1, 0)
    for i in range(power.shape[1]):
        # Each moment is judged together with the one before it, or the noise that is left would twinkle.
        over = power[:, i] / (noise + 1e-20)
        guess = .96 * before + .04 * np.maximum(over - 1, 0)
        guess = (guess / (1 + guess)) ** 2 * over
        gain[:, i] = guess / (1 + guess)
        before = gain[:, i] ** 2 * over
    gain = np.maximum(uniform_filter(gain, (3, 1)), 10 ** (-most / 20))
    gain[f < 60] *= .05
    return istft(z * gain, RATE, nperseg=size, noverlap=size - hop)[1][:len(a)].astype(np.float32)


def without_ghost(a: np.ndarray, text: str) -> np.ndarray:
    """Cuts off what comes after the last word. With only a syllable or two to say, the model likes to add a breath or a
    murmur, too soon after the word to be a pause. More bursts of sound than syllables means that the last are extra."""
    hop = RATE // 100
    n = len(a) // hop
    level = 20 * np.log10(np.sqrt(np.mean(a[:n * hop].reshape(n, hop) ** 2, axis=1)) + 1e-6)
    level = np.convolve(np.pad(level, 2, mode="edge"), np.ones(5) / 5, "valid")
    top = level.max()
    bursts, i = [], 0               # start, end and how loud: between them the sound falls by at least 6 dB
    while i < n:
        if level[i] < top - 30:
            i += 1
            continue
        start = peak = i
        low = None
        while i < n and level[i] >= top - 34:
            if level[i] > level[peak]:
                peak = i
            if level[i] < level[peak] - 6 and i + 1 < n and level[i + 1:i + 12].max(initial=-99) > level[i] + 6 and level[i] <= level[i:i + 4].min():
                low = i
                break
            i += 1
        bursts.append((start, low or i, level[peak]))
        i = (low or i) + 1
    extra = len(bursts) - syllables(text)
    while extra > 0 and len(bursts) > 1 and bursts[-1][2] < top - 10 and bursts[-1][1] - bursts[-1][0] >= 5:
        bursts.pop()
        extra -= 1
        end = (bursts[-1][1] + 1) * hop
        a = a[:end].copy()
        fade = min(int(.05 * RATE), len(a))
        a[-fade:] *= np.linspace(1, 0, fade, dtype=np.float32)
    return a


def without_clicks(a: np.ndarray, text: str) -> np.ndarray:
    """Cuts off clicks and hiss that come when the last word is over and it has been silent: what is too short or too weak to be a
    word. A final "t" or "k" comes after a silence too, but a shorter one, and so does the end of "copy"."""
    hop = RATE // 200
    n = len(a) // hop
    if n < 40:
        return a
    level = np.sqrt(np.mean(a[:n * hop].reshape(n, hop) ** 2, axis=1) + 1e-12)
    level /= np.percentile(level, 95)

    def runs(on: np.ndarray) -> list[tuple[int, int]]:
        edge = np.diff(np.concatenate([[0], on.astype(int), [0]]))
        return list(zip(np.flatnonzero(edge == 1), np.flatnonzero(edge == -1)))
    last = re.sub(r"[^a-z]", "", (text.lower().split() or [""])[-1])
    pops = re.search(r"([ptkdbgcxq]|[ptkdbgc]e|ch|[ptkdbgc]e?s|ght)$", last)
    halves = re.search(r"([ptk]|th|[ptkdbg](y|ey|ie|er|en|le|o|a))$", last)      # "th" is a "t" in some accents
    word = max((end for start, end in runs(level > .06) if end - start >= 12), default=0)        # 60 ms of sound
    for start, end in runs(level < .004):
        more = np.sum(level[end:end + 30] > .02) >= 10       # 50 ms of sound: no click, but the rest of the word
        if start >= word and end - start >= (33 if more and halves else 26 if pops else 12) and end < n:
            a = a[:(start + 8) * hop].copy()
            a[-4 * hop:] *= np.linspace(1, 0, 4 * hop, dtype=np.float32)
            break
    return a


# --- effects ---

def shift(a: np.ndarray, pitch: float, head: float) -> np.ndarray:
    """Moves the pitch and the formants (the size of the head) separately, in semitones, at the same tempo."""
    if not pitch and not head:
        return a
    k = 2 ** (head / 12)
    with tempfile.TemporaryDirectory() as t:
        # Played k times faster, pitch and formants both move. Rubber Band brings back the tempo and does the rest of
        # the pitch while the formants stay.
        sf.write(f"{t}/a.wav", a / (np.abs(a).max() + 1e-9) * .8, round(RATE * k), subtype="PCM_16")
        subprocess.run(["rubberband", "-q", "-3", "-F", "-t", str(k), "-p", str(pitch - head), f"{t}/a.wav", f"{t}/b.wav"],
                       check=True, capture_output=True)
        return read(Path(f"{t}/b.wav"))


def loudspeaker(a: np.ndarray) -> np.ndarray:
    """A tired ceiling speaker in a large hall. """
    horn = sosfilt(butter(3, [380, 3600], "bandpass", fs=RATE, output="sos"), a)
    horn = np.tanh(2.2 * horn / (np.abs(horn).max() + 1e-9))
    n = int(1.3 * RATE)
    noise = np.random.default_rng(3).normal(0, 1, n) * np.exp(-np.arange(n) / RATE * 5)
    hall = sosfilt(butter(2, 2400, fs=RATE, output="sos"), noise)
    hall[:int(.03 * RATE)] = 0
    hall /= np.sqrt(np.sum(hall ** 2))
    dry = np.concatenate([horn, np.zeros(n)])
    # The next speaker along the ceiling is a little late.
    late = int(.11 * RATE)
    dry[late:] += .25 * dry[:-late].copy()
    echo = fftconvolve(horn, hall)
    dry[:len(echo)] += .38 * echo
    return dry.astype(np.float32)


# --- speaking and listening ---

def allow_short_lines() -> None:
    """The model looks for repeated words in all but the last five tokens of the text, and fails when there are no others,
    as in "What?". The check is skipped then. Done here and not in the package, which setup.sh may install again."""
    import inspect
    import textwrap
    from chatterbox.models.t3.inference import alignment_stream_analyzer as module
    source = textwrap.dedent(inspect.getsource(module.AlignmentStreamAnalyzer.step))
    check = "alignment_repetition = self.complete and ("
    if check in source:             # otherwise it is another version of the package
        exec(source.replace(check, "alignment_repetition = self.complete and S > 5 and ("), module.__dict__)
        module.AlignmentStreamAnalyzer.step = module.__dict__.pop("step")


def model():
    global _model
    if _model is None:
        from chatterbox.mtl_tts import ChatterboxMultilingualTTS
        allow_short_lines()
        _model = ChatterboxMultilingualTTS.from_pretrained(device="mps")
        inner = _model.t3.inference

        def limited(*args, **named):
            named["max_new_tokens"] = min(named.get("max_new_tokens") or 1000, _longest)
            try:
                return inner(*args, **named)
            finally:        # it listens to three layers for every line and never stops, so each line cost more memory
                for layer in _model.t3.tfmr.layers:
                    layer.self_attn._forward_hooks.clear()
        _model.t3.inference = limited
    return _model


def words(s: str) -> str:
    return re.sub(r"[^a-z0-9åäöéü]", "", s.lower())


@functools.cache
def digits() -> list[int]:
    """What the listener may not write. It would put "31" also when it heard "three to one"."""
    from mlx_whisper.tokenizer import get_tokenizer
    t = get_tokenizer(True, num_languages=100, language="en", task="transcribe")
    return [i for i in range(t.eot) if re.search(r"[0-9%$£€]", t.encoding.decode([i]))]


def heard(a: np.ndarray, spelled: bool = False) -> tuple[str, list[tuple[str, float, float]]]:
    """What a listener hears, and each word with its start and end. Spelled: with the numbers as words, just as they were said."""
    import librosa
    import mlx.core as mx
    import mlx_whisper
    r = mlx_whisper.transcribe(librosa.resample(a, orig_sr=RATE, target_sr=16000), path_or_hf_repo=WHISPER, language="en",
                               word_timestamps=True, condition_on_previous_text=False,
                               **({"suppress_tokens": [-1, *digits()], "initial_prompt": IN_WORDS} if spelled else {}))
    mx.clear_cache()
    return r["text"].strip(), [(w["word"], float(w["start"]), float(w["end"])) for s in r["segments"] for w in s.get("words", [])]


def belonging(text: str, got: list[str]) -> int:
    """How many of the words that were heard belong to the text. The model likes to go on with something of its own. A last
    word that was only misheard still belongs."""
    wanted, best, many, so = words(text), 0.0, len(got), ""
    for n, word in enumerate(got, 1):
        so += words(word)
        if difflib.SequenceMatcher(None, wanted[-6:], so[-6:], autojunk=False).ratio() < .5:
            continue
        same = difflib.SequenceMatcher(None, wanted, so, autojunk=False).ratio()
        if same > best + 1e-6:
            best, many = same, n
    return many


def silences(a: np.ndarray) -> list[tuple[float, float]]:
    """Where nothing is heard between the first and the last sound, in seconds. Compared with how loud the voice is, and
    not with how quiet the room is as in `speech`, so that it does not matter how much silence there is around it."""
    hop = RATE // 100
    level = np.sqrt(np.mean(a[:len(a) // hop * hop].reshape(-1, hop) ** 2, axis=1) + 1e-12)
    sound = np.flatnonzero(level > np.percentile(level, 95) * QUIET)
    return [(x / 100, y / 100) for x, y in zip(sound[:-1] + 1, sound[1:]) if y - x > 4]


def sentence_ends(text: str, each: list[tuple[str, float, float]]) -> list[float]:
    """When each sentence but the last one is over, in seconds: between two of the words that were heard."""
    wanted, so = words(text), "".join(words(w) for w, *_ in each)
    blocks = difflib.SequenceMatcher(None, wanted, so, autojunk=False).get_matching_blocks()
    between, at = [], 0                     # letters of the text before it, and when
    for (word, _, end), (_, start, _) in zip(each, each[1:]):
        at += len(words(word))
        before = [b for b in blocks if b.b < at]
        between.append((before[-1].a + min(at - before[-1].b, before[-1].size) if before else 0, (end + start) / 2))
    found, at = [], 0
    for word in text.split()[:-1]:
        at += len(words(word))
        bare = word.rstrip("\"')")
        if bare[-1:] in "!?." and bare.lower() not in TITLES and between:
            letters, when = min(between, key=lambda b: abs(b[0] - at))
            if abs(letters - at) <= 1:
                found.append(when)
    return found


def breathe(a: np.ndarray, text: str, each: list[tuple[str, float, float]]) -> np.ndarray:
    """Some speakers hardly stop between two sentences. Makes the pause longer in the quietest place there."""
    hop = RATE // 100
    level = np.sqrt(np.mean(a[:len(a) // hop * hop].reshape(-1, hop) ** 2, axis=1) + 1e-12)
    loud, quiet, soft = np.percentile(level, 95), silences(a), RATE // 100
    for when in reversed(sentence_ends(text, each)):
        near = [(x, y) for x, y in quiet if x - .15 <= when <= y + .15]
        x, y = max(near, key=lambda p: p[1] - p[0], default=(when, when))
        if y - x >= RESTED:
            continue
        if near:
            at = int((x + y) / 2 * RATE)
        else:
            first = max(0, int((when - .12) * 100))
            at = first + int(level[first:int((when + .12) * 100)].argmin())
            if level[at] > loud * .25:      # one word runs into the next
                continue
            at = at * hop + hop // 2
        left, right = a[:at].copy(), a[at:].copy()
        left[-soft:] *= np.linspace(1, 0, len(left[-soft:]), dtype=np.float32)
        right[:soft] *= np.linspace(0, 1, len(right[:soft]), dtype=np.float32)
        a = np.concatenate([left, np.zeros(int((REST - (y - x)) * RATE), np.float32), right])
    return a


def rested(a: np.ndarray, text: str, stray: float) -> tuple[np.ndarray, str, list[str], bool]:
    """With pauses between the sentences, unless that made it harder to understand → (sound, what was heard, odd pauses, whether it changed)."""
    spelled = bool(numbers(text))
    got, each = heard(a, spelled)
    b = breathe(a, text, each)
    if len(b) > len(a):
        now, those = heard(b, spelled)
        if score(text, now, len(a) / RATE) >= score(text, got, len(a) / RATE) - .04:
            return b, now, odd_pauses(b, text, those, stray), True
    return a, got, odd_pauses(a, text, each, stray), False


def odd_pauses(a: np.ndarray, text: str, each: list[tuple[str, float, float]], stray: float = STRAY) -> list[str]:
    """Pauses that are not where the text has them. After a comma both are fine."""
    shown = text.split()
    wanted, so = "".join(map(words, shown)), "".join(words(w) for w, *_ in each)
    blocks = difflib.SequenceMatcher(None, wanted, so, autojunk=False).get_matching_blocks()
    places, at = [], 0                      # between two words of the text: how many letters come before it, and the word
    for word in shown[:-1]:
        at += len(words(word))
        places.append((at, word))
    if not places:
        return []
    between, at = [], 0                     # the same for what was heard, but when, and counted in the letters of the text
    for (word, _, end), (_, start, _) in zip(each, each[1:]):
        at += len(words(word))
        before = [b for b in blocks if b.b < at]
        between.append(((end + start) / 2, before[-1].a + min(at - before[-1].b, before[-1].size) if before else 0))
    longest = [0.0] * len(places)
    for start, end in silences(a):
        if between:
            _, letters = min(between, key=lambda b: abs(b[0] - (end + start) / 2))
            n = min(range(len(places)), key=lambda n: abs(places[n][0] - letters))
            longest[n] = max(longest[n], end - start)
    bares = [word.rstrip("\"')") for _, word in places]
    for n, bare in enumerate(bares):        # a pause that seems to be one word off is only heard a little wrong
        if bare[-1:] in "!?." and longest[n] < SHORT:
            for near in (n - 1, n + 1):
                if 0 <= near < len(bares) and longest[near] >= stray and bares[near][-1:].isalnum():
                    longest[n], longest[near] = longest[near], 0
                    break
    odd = []
    for (_, word), bare, pause in zip(places, bares, longest):
        if pause > LONG:
            odd.append(f'a long pause after "{word}"')
        elif pause >= stray and not (len(bare) == 1 and bare in "PU") and bare[-1:] not in ".!?,;:-\u2026\u2013\u2014":
            odd.append(f'a pause after "{word}"')
        elif pause < SHORT and bare[-1:] in "!?." and bare.lower() not in TITLES:
            odd.append(f'no pause after "{word}"')
    return odd


def ending(a: np.ndarray, text: str, say: str, stray: float = STRAY) -> tuple[np.ndarray, str, str, list[str]]:
    """Cuts off what is said after the line → (sound, what was heard, "clean", "cut" or "spoiled" when it could not be cut, odd pauses)."""
    result = "clean"
    for _ in range(3):
        got, each = heard(a, bool(numbers(text)))
        if not each:
            return a, got, result, []
        many = max(belonging(t, [w for w, *_ in each]) for t in (text, say))
        end, parts = each[many - 1][2], speech(a, .06)
        if many == len(each) and (not parts or parts[-1][1] / RATE - end < LINGER):
            return a, got, result, odd_pauses(a, text, each, stray)
        # In the quietest place after the last word, if it is quiet there.
        hop = RATE // 100
        level = np.sqrt(np.mean(a[:len(a) // hop * hop].reshape(-1, hop) ** 2, axis=1) + 1e-12)
        level = np.convolve(np.pad(level, 1, mode="edge"), np.ones(3) / 3, "valid")
        first = max(0, int((end - .06) * 100))
        last = min(len(level), int((max(each[many][1], end) + .08 if many < len(each) else end + .4) * 100))
        if last - first < 2:
            break
        at = first + int(level[first:last].argmin())
        if level[at] > level.max() * .1 or at * hop < .15 * RATE:
            break
        a, result = a[:at * hop].copy(), "cut"
        soft = min(len(a), RATE // 25)
        a[-soft:] *= np.linspace(1, 0, soft, dtype=np.float32)
        a = np.concatenate([a, np.zeros(int(.1 * RATE), np.float32)])
    return a, got, "spoiled", odd_pauses(a, text, each, stray)


def score(text: str, got: str, seconds: float) -> float:
    """0 to 1: how much of the text was heard, lowered when it takes far longer than the words need."""
    same = difflib.SequenceMatcher(None, words(text), words(got), autojunk=False).ratio()
    points = same * min(1, (1.4 + syllables(text) * .45) / max(seconds, .01))
    return min(points, MISREAD) if misread(text, got) else points


def syllables(text: str) -> int:
    return max(1, len(re.findall(r"[aeiouyåäö]+|\d", text.lower())))


def speak(text: str, say: str, sample: Path, lively: float, seed: int, reading: str = "en", stray: float = STRAY) -> tuple[np.ndarray, float, str, list[str]]:
    """Says `say` in the voice and tone of the sample. English that is read as if it were another language gets its accent. Tries again when it can't be understood → (sound, score, what was heard, odd pauses)."""
    global _longest
    import torch
    text, say = aloud(text), sounds(aloud(say))
    m = model()
    tone = (str(sample), sample.stat().st_mtime_ns, lively)
    if tone not in _tones:                               # once per tone: learning it takes time, and memory that is not given back
        with tempfile.TemporaryDirectory() as t:
            sf.write(f"{t}/sample.wav", clean(read(sample)), RATE, subtype="PCM_16")
            m.prepare_conditionals(f"{t}/sample.wav", exaggeration=lively)
        _tones[tone] = m.conds
    m.conds = _tones[tone]
    _longest = int(25 * (3 + .5 * syllables(say)))      # 25 steps are a second
    best = None
    for i in range(TRIES * 2):
        if i >= TRIES and best and best[1] > SPOILED:
            break
        torch.manual_seed(seed * 100 + i + 1)
        out = m.generate(say, language_id=reading, exaggeration=lively).squeeze().detach().cpu().numpy().astype(np.float32)
        gc.collect()
        torch.mps.synchronize()
        torch.mps.empty_cache()                          # it keeps its work memory otherwise, and grows by gigabytes
        a = trim(out)
        if a is None:
            continue
        a, got, result, odd = ending(without_clicks(without_ghost(a, say), say), text, say, stray)
        points = max(score(text, got, len(a) / RATE), score(say, got, len(a) / RATE))
        if result == "spoiled":
            points = min(points, SPOILED)
        if best is None or points > best[1]:
            best = (a, points, got, odd)
        if points >= GOOD:
            break
    if best is None:
        raise RuntimeError("the model only made silence; record the tone again, a little louder")
    a, points, got, odd = best
    if re.search(SENTENCES, text):
        a, got, odd, _ = rested(a, text, stray)
    return a, points, got, odd


def convert(source: Path, sample: Path, seed: int = 1) -> np.ndarray:
    """What was said, with the timing and the temper it was said with, in the voice of the sample. Keeps the accent. Another seed
    may be clearer."""
    global _converter, _target
    import torch
    from chatterbox.vc import ChatterboxVC
    if _converter is None:
        _converter = ChatterboxVC(model().s3gen, "mps")
    if _target != str(sample):
        _converter.set_target_voice(str(sample))
        _target = str(sample)
    torch.manual_seed(seed)
    a = _converter.generate(str(source)).squeeze().cpu().numpy().astype(np.float32)
    gc.collect()
    torch.mps.synchronize()
    torch.mps.empty_cache()
    return a


# --- a process of its own, so that the studio survives when the models run out of memory ---

def memory() -> float:
    """Gigabytes used by this process, with what it has on the graphics processor."""
    usage = (ctypes.c_uint64 * 64)()
    ctypes.CDLL(None).proc_pid_rusage(os.getpid(), 0, usage)
    return usage[9] / 1e9


def serve() -> None:
    """Answers one question per line until the studio is gone: {text, say, sample, lively, seed, reading, out}, {check, text, say} for a line that was made before, {rest, text, stray} to get pauses between its sentences, {hear, text} for what is heard in a clip, or {source, sample, out, seed}."""
    answers = os.fdopen(os.dup(1), "w")
    os.dup2(2, 1)               # the libraries print whatever they like
    for question in sys.stdin:
        q = json.loads(question)
        try:
            if "source" in q:
                write(Path(q["out"]), convert(Path(q["source"]), Path(q["sample"]), q.get("seed", 1)))
                answer = {}
            elif "hear" in q:
                a, text = read(Path(q["hear"])), aloud(q["text"])
                got, _ = heard(a, bool(numbers(text)))
                answer = {"score": round(score(text, got, len(a) / RATE), 2), "heard": got}
            elif "rest" in q:
                text = aloud(q["text"])
                a, got, odd, changed = rested(read(Path(q["rest"])), text, q["stray"])
                if changed:
                    write(Path(q["rest"]), a)
                answer = {"score": round(score(text, got, len(a) / RATE), 2), "heard": got, "pauses": odd, "changed": changed}
            elif "check" in q:
                file, text, say = Path(q["check"]), aloud(q["text"]), aloud(q["say"])
                a, got, result, odd = ending(read(file), text, say)
                points = max(score(t, got, len(a) / RATE) for t in (text, say))
                if result == "cut" and points < .75:        # there was not much of the line itself
                    result = "spoiled"
                elif result == "cut":
                    write(file, a)
                answer = {"result": result, "score": round(points, 2), "heard": got, "pauses": odd}
            else:
                a, points, got, odd = speak(q["text"], q["say"], Path(q["sample"]), q["lively"], q["seed"], q.get("reading", "en"), q.get("stray", STRAY))
                write(Path(q["out"]), a)
                answer = {"score": round(points, 2), "heard": got, "pauses": odd}
        except Exception as e:
            answer = {"error": f"{type(e).__name__}: {e}"}
        print(json.dumps({**answer, "memory": round(memory(), 1)}), file=answers, flush=True)


if __name__ == "__main__":
    serve()
