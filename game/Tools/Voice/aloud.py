"""Numbers as English words. A voice that reads English as if it were German also says "600" in German."""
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
    text = re.sub(r"\b(PU )(\d+)", lambda m: m[1] + digits(m[2]), text)                        # flights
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
