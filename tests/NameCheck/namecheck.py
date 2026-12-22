#!/usr/bin/env python3
"""Looks up every name Spool hands to the game as a string in the game's own data.

  namecheck.py <src dir> <game dir> [--all]

PlayMaker state, event and variable names, object names and paths, tool names and sprite names are not code: a
game update can rename them and Spool still compiles, then silently does nothing. This reads the string literals
from the calls that take such names, from comparisons with a name and from name constants (CALLS, COMPARED,
DECLARED), and searches the game's serialized data (asset bundles and
.assets files, decompressed) for each one as a whole string. Needs UnityPy (pip install UnityPy).

Exit code 1 when a name is not found. --all also prints the names that were found.
"""
import os
import re
import struct
import sys
from multiprocessing import Pool

# Calls whose string arguments are names of things in the game's data.
CALLS = (
    r"Fsm\.(?:State|Find|Action<\w+>)|FindFsm(?:Bool|Int|Float|String|GameObject)|GetFsm(?:Bool|Int|Float|String)"
    r"|SendEvent|\.Find|FindPath|Child|Copy|NameMatches|Relock|UnlockAny|UnlockFrom|Tracker|MenuIcons\.(?:Tool|Named)"
    r"|IconButton|s\.SetFloat|s\.Var|GetPaneIndex|GetToolByName|GetCrestByName|StopFsm"
)
# A name compared with a literal: `x.name == "..."`, `fsm.FsmName != "..."`, `eventName == "..."`.
COMPARED = r'(?:[Nn]ame|\.Value)\s*[!=]=\s*"((?:[^"\\]|\\.)*)"'
# Constants that hold a name: `const string InjectorBandName = "Quickbind"`, `string[] FadedFlashes = { ... }`.
DECLARED = r'string(?:\[\])?\s+\w*(?:Name|Names|Scene|Flashes)\s*=\s*(\{[^}]*\}|"(?:[^"\\]|\\.)*")'
# Names Spool gives to objects it creates itself.
OWN = re.compile(r"^Spool\b")


def literals(src_dir):
    """name -> places, for every string literal in an argument list of a call in CALLS."""
    found = {}
    call = re.compile(r"(?:%s)\s*\(" % CALLS)
    string = re.compile(r'"((?:[^"\\]|\\.)*)"')

    def add(value, where):
        value = value.removesuffix("(Clone)")       # an instance carries its prefab's name
        if len(value) < 2 or OWN.match(value) or "{" in value:   # {..}: built at run time
            return
        for part in value.split("/"):               # a path is one object name per step
            if part:
                found.setdefault(part, []).append(where)

    for name in sorted(os.listdir(src_dir)):
        if not name.endswith(".cs"):
            continue
        text = open(os.path.join(src_dir, name), encoding="utf-8").read()
        for m in re.finditer(COMPARED, text):
            add(m.group(1), f"{name}:{text.count(chr(10), 0, m.start()) + 1}")
        for m in re.finditer(DECLARED, text):
            for s in string.finditer(m.group(1)):
                add(s.group(1), f"{name}:{text.count(chr(10), 0, m.start()) + 1}")
        for m in call.finditer(text):
            # The argument list: up to the matching bracket.
            depth, i = 1, m.end()
            while i < len(text) and depth:
                c = text[i]
                if c == '"':
                    i = string.match(text, i).end() if string.match(text, i) else i + 1
                    continue
                depth += (c == "(") - (c == ")")
                i += 1
            line = text.count("\n", 0, m.start()) + 1
            end = i
            if m.group(0).startswith("MenuIcons.Tool"):
                # Its second argument is the tool's English display name, a fallback: not a name in the data.
                comma = text.find(",", m.end(), i)
                end = comma if comma != -1 else i
            for s in string.finditer(text, m.end(), end):
                add(s.group(1), f"{name}:{line}")
    return found


def needle(name):
    raw = name.encode("utf-8")
    return struct.pack("<i", len(raw)) + raw        # Unity writes a string as its length, then the bytes


def unity_version(data_dir):
    """The engine version the game was built with; its bundles are stripped of it and UnityPy needs one."""
    try:
        with open(os.path.join(data_dir, "globalgamemanagers"), "rb") as f:
            m = re.search(rb"\d{4}\.\d+\.\d+[abfp]\d+", f.read(4096))
        return m.group(0).decode() if m else None
    except OSError:
        return None


def scan(job):
    path, needles, version = job
    hits = set()

    def look(data):
        for i, n in enumerate(needles):
            if i not in hits and n in data:
                hits.add(i)

    try:
        with open(path, "rb") as f:
            head = f.read(8)
        if head.startswith(b"UnityFS"):
            import UnityPy
            from UnityPy.files import BundleFile

            if version:
                UnityPy.config.FALLBACK_UNITY_VERSION = version

            def walk(node):
                for key, inner in getattr(node, "files", {}).items():
                    if key.endswith((".resS", ".resource")):   # pixels and audio
                        continue
                    if isinstance(inner, BundleFile):
                        walk(inner)
                        continue
                    reader = getattr(inner, "reader", inner)
                    view = getattr(reader, "view", None)
                    if view is not None:
                        look(bytes(view))
                    elif hasattr(reader, "stream"):
                        reader.stream.seek(0)
                        look(reader.stream.read())

            walk(UnityPy.load(path).file)
        else:
            with open(path, "rb") as f:
                look(f.read())
    except Exception as e:                           # one unreadable file must not hide the rest
        return hits, f"{os.path.basename(path)}: {type(e).__name__}: {e}"
    return hits, None


def main():
    args = [a for a in sys.argv[1:] if not a.startswith("--")]
    if len(args) != 2:
        sys.exit(__doc__)
    src_dir, game = args
    names = literals(src_dir)
    order = sorted(names)
    needles = [needle(n) for n in order]

    data = next((os.path.join(game, d) for d in os.listdir(game) if d.endswith("_Data")), None)
    if data is None:
        sys.exit(f"no *_Data directory in {game}")
    files = []
    for root, _, fs in os.walk(data):
        if os.sep + "Managed" in root or os.sep + "Plugins" in root:
            continue
        for f in fs:
            if f.endswith((".bundle", ".assets")) or f.startswith(("level", "globalgamemanagers")) and "." not in f:
                files.append(os.path.join(root, f))
    files.sort(key=os.path.getsize, reverse=True)

    hits, errors = set(), []
    with Pool(min(6, os.cpu_count() or 1)) as pool:
        version = unity_version(data)
        for found, error in pool.imap_unordered(scan, [(f, needles, version) for f in files], chunksize=4):
            hits |= found
            if error:
                errors.append(error)

    missing = [n for i, n in enumerate(order) if i not in hits]
    if "--all" in sys.argv:
        for i, n in enumerate(order):
            if i in hits:
                print(f"found    {n}")
    for n in missing:
        print(f"MISSING  {n}    ({', '.join(sorted(set(names[n]))[:3])})")
    for e in errors[:10]:
        print(f"unreadable: {e}")
    print(f"{len(order)} names, {len(files)} files read, {len(errors)} unreadable, {len(missing)} missing")
    sys.exit(1 if missing else 0)


if __name__ == "__main__":
    main()
