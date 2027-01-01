"""Fetches the voices that lines are spoken in and converted to: 20 seconds each of some speakers in the CSTR VCTK Corpus, and
one sentence each from native speakers of other languages in FLEURS (both CC BY 4.0, see CREDITS.md). They are large, so
only the parts that are needed are read. What is already in private/speakers is kept."""
import json
import urllib.request
import zlib
from collections import defaultdict
from concurrent.futures import ThreadPoolExecutor
from pathlib import Path

import numpy as np

import speech as sp

HERE = Path(__file__).resolve().parent
FOLDER = HERE / "private/speakers"
PIECES = "https://huggingface.co/datasets/badayvedat/VCTK/resolve/main/audio/train-%02d.tar"
NATIVE = "https://huggingface.co/datasets/google/fleurs/resolve/main/data/%s/audio/%s.tar.gz"
# The clearest recordings that were found: language, part of the collection and file.
SENTENCES = {
    "arabic-man": "ar_eg/train/10189249521156497847.wav",
    "arabic-woman": "ar_eg/dev/10984428273373823081.wav",
    "chinese-man": "cmn_hans_cn/dev/11869603144267061918.wav",
    "chinese-woman": "cmn_hans_cn/dev/12443932414113215660.wav",
    "french-man": "fr_fr/dev/13120721376376584436.wav",
    "french-woman": "fr_fr/dev/10287816837959150787.wav",
    "german-man": "de_de/dev/10829590158907308643.wav",
    "german-woman": "de_de/train/10300743806525333941.wav",
    "italian-man": "it_it/dev/10020283897811844164.wav",
    "italian-woman": "it_it/dev/10055650398672901952.wav",
    "japanese-man": "ja_jp/dev/11838680664690327209.wav",
    "japanese-woman": "ja_jp/train/10222184869954729951.wav",
    "polish-man": "pl_pl/dev/12444068140580799811.wav",
    "polish-woman": "pl_pl/dev/12466508668345790586.wav",
    "eastern-man": "ru_ru/dev/10189896593749349276.wav",
    "eastern-woman": "ru_ru/dev/10267351211453560920.wav",
    "spanish-man": "es_419/dev/10953383748233911445.wav",
    "spanish-woman": "es_419/dev/1193954095328160401.wav",
    "swedish-man": "sv_se/dev/10569039890770092072.wav",
    "swedish-woman": "sv_se/train/10228025078673374724.wav",
}
ENOUGH, LENGTH = 9, 20      # recordings of each speaker, and seconds of them that are kept


def wanted() -> set[str]:
    s = json.loads((HERE / "script.json").read_text())
    return {"p374", *(v["speaker"] for v in s["voices"]), *(a[w] for a in s["accents"] for w in ("man", "woman"))}


def piece(where: tuple[int, int]) -> list[tuple[str, bytes]]:
    """Who speaks in the recordings that are whole in this part of a tar file, and the recordings."""
    number, at = where
    ask = urllib.request.Request(PIECES % number, headers={"Range": f"bytes={at}-{at + 700_000}", "User-Agent": "curl/8"})
    try:
        data = urllib.request.urlopen(ask, timeout=30).read()
    except OSError:         # past the end of the file, or the network had a bad moment
        return []
    found, i = defaultdict(dict), -at % 512
    while i + 512 <= len(data):
        head = data[i:i + 512]
        if head[257:262] != b"ustar":
            i += 512
            continue
        name, _, kind = head[:100].split(b"\0")[0].decode(errors="replace").partition(".")
        size = int(head[124:135].strip(b"\0 ") or b"0", 8)
        if i + 512 + size <= len(data):
            found[name][kind] = data[i + 512:i + 512 + size]
        i += 512 + (size + 511) // 512 * 512
    return [(f["speaker_id"].decode(), f["flac"]) for f in found.values() if "flac" in f and "speaker_id" in f]


def sentence(who: str) -> None:
    """Reads the archive from the beginning, until the recording turns up."""
    language, part, name = SENTENCES[who].split("/")
    ask = urllib.request.Request(NATIVE % (language, part), headers={"User-Agent": "curl/8"})
    unpack, data = zlib.decompressobj(31), b""
    with urllib.request.urlopen(ask, timeout=60) as r:
        while more := r.read(1 << 20):
            data += unpack.decompress(more)
            while len(data) >= 512:
                head = data[:512]
                size = int(head[124:135].strip(b"\0 ") or b"0", 8) if head[257:262] == b"ustar" else 0
                whole = 512 + (size + 511) // 512 * 512
                if len(data) < whole:
                    break
                if head[:100].split(b"\0")[0].decode(errors="replace").endswith("/" + name):
                    return sp.write(FOLDER / f"{who}.wav", sp.clean(sp.read(data[512:512 + size])))
                data = data[whole:]
    raise SystemExit(f"{who} was not found in FLEURS any more. Choose another recording in speakers.py.")


def main() -> None:
    missing = {who for who in wanted() if not (FOLDER / f"{who}.wav").exists()}
    sentences = sorted(missing & SENTENCES.keys())
    if sentences:
        print(f"Fetching {len(sentences)} native speakers")
        with ThreadPoolExecutor(5) as pool:
            list(pool.map(sentence, sentences))
    missing -= SENTENCES.keys()
    if not missing:
        return
    print(f"Fetching {len(missing)} voices")
    got: dict[str, list[bytes]] = defaultdict(list)
    with ThreadPoolExecutor(16) as pool:
        for some in pool.map(piece, [(n, at) for n in range(11) for at in range(0, 1_100_000_000, 40_000_000)]):
            for who, sound in some:
                if who in missing and len(got[who]) < ENOUGH:
                    got[who].append(sound)
    for who in sorted(missing):
        pause, parts = np.zeros(sp.RATE // 4, np.float32), []
        for sound in sorted(got[who], key=len, reverse=True):
            a = sp.trim(sp.clean(sp.read(sound)))
            if a is not None:
                parts += [a, pause]
        if sum(map(len, parts)) < 8 * sp.RATE:
            raise SystemExit(f"Too little was found of {who}. Try again, or choose somebody else in Voice.cs or Accent.cs.")
        sp.write(FOLDER / f"{who}.wav", np.concatenate(parts)[:LENGTH * sp.RATE])


if __name__ == "__main__":
    main()
