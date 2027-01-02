"""Numbers and flights as English words. The model says "gate three to one" for "gate 31" and "poo" for "PU", and "600" in
German when it reads English as if it were German."""
import re

ONES = "zero one two three four five six seven eight nine ten eleven twelve thirteen fourteen fifteen sixteen seventeen eighteen nineteen".split()
TENS = "- - twenty thirty forty fifty sixty seventy eighty ninety".split()


def number(n: int) -> str:
    if n < 20:
        return ONES[n]
    if n < 100:
        return TENS[n // 10] + (f"-{ONES[n % 10]}" if n % 10 else "")
    for size, name in ((1_000_000, "million"), (1000, "thousand"), (100, "hundred")):
        if n >= size:
            rest = n % size
            return f"{number(n // size)} {name}" + (f"{' and' if rest < 100 else ''} {number(rest)}" if rest else "")


def year(n: int) -> str:
    """1987 and 2011, but not 2004 or 1900."""
    if 2000 <= n < 2010 or n % 100 < 10:
        return number(n)
    return f"{number(n // 100)} {number(n % 100)}"


def aloud(text: str) -> str:
    """The same line without any digits."""
    def digits(s: str) -> str:
        return " ".join("oh" if c == "0" else ONES[int(c)] for c in s)
    text = re.sub(r"\b(PU) (\d+)", lambda m: "P U " + digits(m[2]), text)                      # flights
    text = re.sub(r"\b(\d{1,2}):00\b", lambda m: f"{number(int(m[1]))} o'clock", text)
    text = re.sub(r"\b(\d{1,2}):(\d\d)\b", lambda m: f"{number(int(m[1]))} {'oh ' if m[2][0] == '0' else ''}{number(int(m[2]))}", text)
    text = re.sub(r"\b(\d+) 1/2", lambda m: f"{number(int(m[1]))} and a half", text)
    text = re.sub(r"\b1/2", "half a", text)
    text = re.sub(r"(\d)%", r"\1 percent", text)
    text = re.sub(r"(?<=\d),(?=\d{3}\b)", "", text)
    text = re.sub(r"\b(\d+)\.(\d+)", lambda m: f"{number(int(m[1]))} point {' '.join(ONES[int(c)] for c in m[2])}", text)
    text = re.sub(r"(\d+)(?=[A-Z]\b)", lambda m: number(int(m[1])) + " ", text)                # seats and gates
    text = re.sub(r"\b(1[1-9]\d\d|20\d\d)\b", lambda m: year(int(m[1])), text)
    text = re.sub(r"\d+", lambda m: number(int(m[0])), text)
    return re.sub(r"(^|[.!?] )([a-z])", lambda m: m[1] + m[2].upper(), text)


# Words that the model gets wrong, written the way they sound. Only the model sees this.
SOUNDS = {"heirloom": "airloom"}


def sounds(text: str) -> str:
    return re.sub(rf"\b({'|'.join(SOUNDS)})(?=s?\b)", lambda m: SOUNDS[m[0].lower()].capitalize() if m[0][0].isupper() else SOUNDS[m[0]], text, flags=re.IGNORECASE)


NUMBER = "|".join(sorted([*ONES, *TENS[2:], "oh", "hundred", "thousand", "million"], key=len, reverse=True))
SAME = {"o": "oh", "foro": "fouroh", "zero": "oh", "for": "four", "to": "two", "too": "two", "won": "one", "and": ""}


def plain(s: str) -> str:
    """What sounds the same, written the same."""
    return "".join(SAME.get(w, w) for w in re.sub(r"[^a-z]+", " ", s.lower().replace("'", "")).split())


def numbers(text: str) -> list[str]:
    """The numbers in a line, and the letters of a flight, as they should be heard. "One" alone is seldom a number."""
    found = re.findall(rf"\b(?:P U )?(?:{NUMBER})\b(?:(?:[ -]| and )(?:{NUMBER})\b)*", aloud(text), re.IGNORECASE)
    return [n for n in found if n.lower() not in ("one", "oh")]


def misread(text: str, got: str) -> list[str]:
    """The numbers that were not heard. In a long line they hardly lower the score."""
    def ways(n: str) -> list[str]:
        return [n, re.sub(r"^twenty (?=\w+teen|ten|eleven|twelve|twenty)", "two thousand ", n, flags=re.IGNORECASE)]     # 2017
    return [n for n in numbers(text) if not any(plain(w) in plain(got) for w in ways(n))]
