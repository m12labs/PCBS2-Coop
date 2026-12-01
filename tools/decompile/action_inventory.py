"""Count the game's methods, the ones that share native code, and what a method reaches by direct calls.

Usage:
    python -B tools/decompile/action_inventory.py counts
        Assembly-CSharp methods, MonoBehaviour types, shared (folded) bodies, argument shapes.
    python -B tools/decompile/action_inventory.py folded Case Slot WorkStation.Get
        Methods of a type (or one Type.Method) that share their native code with another method.
    python -B tools/decompile/action_inventory.py callers Case.OnChangePart
    python -B tools/decompile/action_inventory.py calls Case.OnChangePart
    python -B tools/decompile/action_inventory.py reach Case.OnChangePart
        The per-player and global calls reachable from a method (direct calls, depth 4).

Read-only. The last three need capstone and pefile. They see direct call/jmp targets only: virtual, interface,
delegate, generic and inlined calls and static fields are not seen, so a missing edge proves nothing.
"""
import csv
import re
import sys
from collections import Counter, defaultdict
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2] / "artiffacts" / "decompiled"
GAME = "Assembly-CSharp"
GLOBALS = re.compile(
    r"^(GameController\.(Get$|GetCurrentState|SetCurrentState|GoTo|Show|Add|Remove|Get)|WorkshopController\.Get|CareerStatus\.Get"
    r"|JobTutorialHintUi\.|\w*ActionBar|WorkStation\.|InputButton\.|Achievement|(UnityEngine\.)?Camera\.get_main"
    r"|(UnityEngine\.)?Time\.get_|(UnityEngine\.)?Random\.|(UnityEngine\.)?MonoBehaviour\.StartCoroutine"
    r"|SaveLoadSystem\.(FreebuildSave|AutoSave|SaveCurrentGame|CreateSaveGame)|MessageBox\.|PartsDatabase\.Init|\w*Audio\w*\.)")


def rows():
    with (ROOT / "indexes" / "methods.tsv").open(encoding="utf-8-sig", newline="") as f:
        return list(csv.DictReader(f, delimiter="\t", quoting=csv.QUOTE_NONE))


def short(row):
    m = re.search(r"([^\s(]+)\(", row["signature"])
    return row["type"] + "." + (m.group(1) if m else row["signature"])


seen_tokens, METHODS, BY_RVA = set(), [], defaultdict(list)
for r in rows():
    key = (r["assembly"], r["metadata_token"], r["rva"])
    # A property row repeats the get_/set_ method of the same token.
    if re.search(r"\b[gs]et \{ \}|\b(add|remove) \{ \}", r["signature"]) or key in seen_tokens:
        continue
    seen_tokens.add(key)
    METHODS.append(r)
    BY_RVA[int(r["rva"], 16)].append(r)


def bases():
    found = {}
    for path in (ROOT / "metadata/csharp/DiffableCs" / GAME).rglob("*.cs"):
        for m in re.finditer(r"\bclass ([\w`]+)(?:<[^>]*>)? : ([\w.]+)", path.read_text(encoding="utf-8-sig", errors="replace")):
            found.setdefault(m.group(1), m.group(2).split(".")[-1])
    return found


def counts():
    game = [r for r in METHODS if r["assembly"] == GAME]
    shared = lambda r: len(BY_RVA[int(r["rva"], 16)]) > 1
    print("Assembly-CSharp methods with code:", len(game), "| distinct native bodies:", len({r["rva"] for r in game}))
    print("share code with another method:", sum(map(shared, game)), "| own body:", len(game) - sum(map(shared, game)))

    def is_named(r):
        own = re.split(r"[.+]", r["type"])[-1].split("`")[0]
        return not re.search(r"<|\b[gs]et_|\b(add|remove)_", r["signature"] + r["type"]) and not re.search(r"\b%s\(" % re.escape(own), r["signature"])

    user = [r for r in game if is_named(r)]
    uf = [r for r in user if shared(r)]
    size = lambda r: int(r["length"], 16)
    print("named methods (no constructors, accessors, closures, generics):", len(user), "| sharing code:", len(uf))
    print("  sharing code, by size:", dict(Counter("<=16 bytes" if size(r) <= 16 else "<=64" if size(r) <= 64 else ">64" for r in uf)))
    print("coroutine/iterator MoveNext bodies:", sum("MoveNext(" in r["signature"] for r in game))
    print("closure methods:", sum("<>c" in r["type"] and "ctor" not in r["signature"] for r in game))
    base = bases()

    def mono(t):
        seen = set()
        while t in base and t not in seen:
            seen.add(t)
            t = base[t]
        return t in {"MonoBehaviour", "UIBehaviour", "Selectable", "Button", "Toggle", "Slider"}

    types = {r["type"] for r in game}
    behaviours = {t for t in types if mono(re.split(r"[.+]", t)[-1])}
    print("types with code:", len(types), "| MonoBehaviour-derived:", len(behaviours), "| methods on them:", sum(r["type"] in behaviours for r in game))
    print("per-frame named methods:", sum(bool(re.search(r"\b(Update|LateUpdate|FixedUpdate|OnGUI|\w*Tick)\(", r["signature"])) for r in user))
    plain = re.compile(r"^(bool|int|float|string|byte|long|uint|ulong|short|double|Vector[234]|Color|Quaternion)\b(?!\[)")
    kinds = Counter()
    for r in user:
        inner = re.search(r"\(([^)]*)\)", r["signature"]).group(1).strip()
        kinds["none" if not inner else "plain values" if all(plain.match(p.strip()) for p in inner.split(",")) else "objects"] += 1
    print("  arguments of named methods:", dict(kinds), "| static:", sum(" static " in r["signature"] for r in user))


def folded(names):
    for r in METHODS:
        if r["assembly"] == GAME and (r["type"] in names or short(r) in names):
            others = [short(o) for o in BY_RVA[int(r["rva"], 16)] if o is not r]
            if others:
                print(f'{r["rva"]} {r["length"]} {short(r)} = {len(others)} other(s): {", ".join(others[:4])}')


def graph():
    import pefile
    from capstone import CS_ARCH_X86, CS_MODE_64, Cs
    pe = pefile.PE(str(ROOT / "input" / "GameAssembly.dll"), fast_load=True)
    base, image, md, out = pe.OPTIONAL_HEADER.ImageBase, pe.get_memory_mapped_image(), Cs(CS_ARCH_X86, CS_MODE_64), {}
    for rva in {int(r["rva"], 16) for r in METHODS if r["assembly"] == GAME}:
        length, found = max(int(r["length"], 16) for r in BY_RVA[rva]), set()
        for _, _, op, arg in md.disasm_lite(image[rva:rva + length], base + rva):
            if op in ("call", "jmp") and arg.startswith("0x"):
                target = int(arg, 16) - base
                if target in BY_RVA and not rva <= target < rva + length:
                    found.add(target)
        out[rva] = found
    return out


def label(rva, limit=2):
    names = list(dict.fromkeys(short(r) for r in BY_RVA[rva]))
    return " | ".join(names[:limit]) + (f" | (+{len(names) - limit})" if len(names) > limit else "")


def targets(want):
    return sorted({int(r["rva"], 16) for r in METHODS if r["assembly"] == GAME and short(r) == want})


if __name__ == "__main__":
    mode, args = (sys.argv[1] if len(sys.argv) > 1 else "counts"), sys.argv[2:]
    if mode == "counts":
        counts()
    elif mode == "folded":
        folded(set(args))
    elif mode in ("callers", "calls", "reach"):
        calls = graph()
        for rva in (r for a in args for r in targets(a)):
            print(hex(rva), label(rva))
            if mode == "callers":
                print(*(f"    {a:#x} {label(a)}" for a in sorted(calls) if rva in calls[a]), sep="\n")
            elif mode == "calls":
                print(*(f"    {t:#x} {label(t)}" for t in sorted(calls[rva])), sep="\n")
            else:
                seen, edge, hits = {rva}, [rva], {}
                for depth in range(1, 5):
                    edge = [t for s in edge for t in sorted(calls.get(s, ())) if t not in seen and not seen.add(t)]
                    for t in edge:
                        if GLOBALS.match(label(t, 1)):
                            hits.setdefault(label(t, 1), depth)
                print(f"    reaches {len(seen) - 1}:", ", ".join(f"{k}@{d}" for k, d in sorted(hits.items(), key=lambda x: (x[1], x[0]))) or "no listed global")
    else:
        sys.exit(__doc__)
