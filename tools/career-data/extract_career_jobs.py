"""Extract the PCBS2 Career job tables from an installed game.

The Career jobs, objectives, random-job templates and level table are spreadsheet
HTML exports stored as TextAssets in sharedassets0/1.assets. English job text is in
the I2 Localization source inside resources.assets.

Usage (needs UnityPy: pip install UnityPy):
    python -I tools/career-data/extract_career_jobs.py --game C:/Games/PCBS2 --out artiffacts/career-data

Writes into --out:
    sheets/*.html        raw TextAssets
    career-jobs.json     levels, story jobs (decoded objectives, effective level, order), random templates, replies
    story-table.md       ordered story-job table (the table in docs/research/career-jobs.md)
    random-jobs.md       random job template table
    replies.md           reply e-mails and the job each follows
The game files are only read.
"""
import argparse
import collections
import json
import os
import re
import sys

SHEETS0 = "sharedassets0.assets"
SHEETS1 = "sharedassets1.assets"
SHOWCASE = {"WC_GPU_SHOWCASE_1", "OC_CPU_SHOWCASE_1", "LED_SHOWCASE_1"}

# Jobs that start a guided tutorial the first time (JobTutorialHintUi.SetupOnboardingClasses, traced in native code).
ONBOARDING = {
    "START_B_1": "FirstDayProgressionOnboardings (virus scan, USB tools)",
    "CASE_BORED_1": "PaintCaseOnboarding, TabletOnboarding",
    "CASE_BORED_2": "ApplyStickerOnboarding",
    "START_C_1": "AirCoolerOnboardings",
    "START_C_2": "WillItRunOnboardings",
    "START_D_2": "InstallOSOnboarding",
    "ANIMALGIRL_1": "BenchmarkOnboarding",
    "BIRDMAN_3": "ApplyThemeOnboarding",
    "CASE_MATCHMY_2": "CustomCablesOnboardings",
    "OS_CLONE_1": "CloneOSOnboarding",
    "USE_TABLET_1": "ThermalAppOnboarding",
    "WC_INTRO_1": "WaterCooledGPUOnboardings",
    "WC_INTRO_2": "CWCRamOnboardings",
    "ICEMAN_1": "CWCMoboOnboardings",
    "ICEMAN_2": "CWCGpuOnboardings",
    "PERSON_3": "CWCCpuOnboardings",
    "DYNAMICDUO_1": "CinebenchOnboardings",
    "HAUNTED_LIBRARIAN_1": "FanAppOnboarding",
    "OVERCLOCKER_GEEK_1": "OverclockingGPUOnboarding",
    "OVERCLOCKER_GEEK_2": "OverclockingCPUOnboarding",
    "OVERCLOCKER_GEEK_3": "RamWizzOnboarding",
}


def dump_sheets(game, out_dir):
    import UnityPy

    os.makedirs(out_dir, exist_ok=True)
    for name in (SHEETS0, SHEETS1):
        env = UnityPy.load(os.path.join(game, "PCBS2_Data", name))
        for obj in env.objects:
            if obj.type.name != "TextAsset":
                continue
            data = obj.read()
            script = data.m_Script
            raw = script.encode("utf-8", "surrogateescape") if isinstance(script, str) else bytes(script)
            safe = re.sub(r'[<>:"/\\|?*]', "_", data.m_Name)
            with open(os.path.join(out_dir, f"{name}_{safe}.html"), "wb") as f:
                f.write(raw)


def parse_sheet(path):
    text = open(path, "rb").read().decode("utf-8", "replace")
    rows = [re.findall(r"<td(?: div=\"[^\"]*\")?>(.*?)</td>", r, re.S) for r in re.findall(r"<tr>(.*?)</tr>", text, re.S)]
    return [c.strip() for c in rows[0]], [[c.strip() for c in r] for r in rows[1:]]


def read_localization(game):
    """English strings of the I2 Localization source: key, then a 12-language array whose first entry is English."""
    data = open(os.path.join(game, "PCBS2_Data", "resources.assets"), "rb").read()
    out = {}
    for m in re.finditer(rb"([A-Za-z0-9_]+/[A-Za-z0-9_\-\.]+)", data):
        start, key = m.start(), m.group(1)
        if int.from_bytes(data[start - 4:start], "little") != len(key):
            continue
        pos = ((start + len(key) + 3) & ~3) + 8
        if int.from_bytes(data[pos:pos + 4], "little") != 12:
            continue
        length = int.from_bytes(data[pos + 4:pos + 8], "little")
        if 0 <= length < 20000:
            out[key.decode()] = data[pos + 8:pos + 8 + length].decode("utf-8", "replace")
    return out


def part_names(sheet_dir):
    names = {}
    for f in sorted(os.listdir(sheet_dir)):
        if not f.startswith(SHEETS0):
            continue
        try:
            hdr, rows = parse_sheet(os.path.join(sheet_dir, f))
        except Exception:
            continue
        if "ID" not in hdr or "Part Name" not in hdr or "Manufacturer" not in hdr:
            continue
        ii, ni, mi = hdr.index("ID"), hdr.index("Part Name"), hdr.index("Manufacturer")
        for r in rows:
            if len(r) > max(ii, ni, mi) and r[ii]:
                names[r[ii]] = (r[mi] + " " + r[ni]).strip()
    return names


def describe(obj, parts):
    t, tg, p = obj["type"], obj["target"], obj["param"]

    def part(pid):
        return "any " + pid[6:] if pid.startswith("DUMMY ") else f"{parts.get(pid, pid)} ({pid})"

    text = {
        "BENCHMARK_SCORE": f"3DMark Time Spy score {tg} or more",
        "CINEBENCH_SCORE": f"Cinebench multi-core score {tg} or more",
        "CAN_PLAY": f"PC can run {p}",
        "SPEND_LESS_THAN": f"spend less than {tg}",
        "TIME_LIMIT": f"finish within {tg} working days",
        "RAM": f"{tg} GB RAM or more",
        "STORAGE": f"{tg} GB storage or more",
        "STORAGE_HDD": f"{tg} GB HDD or more",
        "STORAGE_SSD": f"{tg} GB SSD or more",
        "STORAGE_M2": f"{tg} GB M.2 or more",
        "INSTALL_PART": "install " + part(p) + (f" x{tg}" if tg and tg != "1" else ""),
        "REPLACE_PART": f"replace the {p}",
        "REPLACE_FAULTY_PART": f"replace the faulty {p}",
        "UPGRADE_PART": f"upgrade the {p}",
        "RUN_SCAN": "remove viruses",
        "DIAGNOSE": "faults hidden: diagnose",
        "CLEAN": "clean the dust",
        "DELID_CPU": "delid the CPU",
        "APPLY_THERMAL_PASTE": "apply thermal paste",
        "PAINT_CASE": f"paint the case {p}",
        "APPLY_STICKERS": f"apply {tg} stickers from {p.replace('StickerGroupName_', '')}",
        "APPLY_SPECIFIC_STICKER": f"apply {tg} x sticker {p}",
        "APPLY_THEME": f"apply case theme {p.replace('THEME_', '')}",
        "CUSTOMISE_ON_GLASS": "don't customise the glass",
        "CABLES": f"cable colour {p}",
        "CUSTOM_CABLES": f"custom cables {p}",
        "INSTALL_LIGHTS": f"{tg} RGB parts lit {p}",
        "INSTALL_LIGHTS_ALL": f"all RGB lights {p}",
        "LOOP_COLOUR": f"loop colour {p}",
        "REPLACE_COOLANT": "replace the coolant",
        "MULTI_GPU": f"{tg} GPUs",
        "OVERCLOCK_CPU": f"overclock the CPU ({p})",
        "OVERCLOCK_GPU": f"overclock the GPU ({p})",
        "OVERCLOCK_CPU_ONBOARD": f"overclock the CPU ({p})",
        "OVERCLOCK_GPU_ONBOARD": f"overclock the GPU ({p})",
        "ADJUST_RAM_TIMINGS": f"RAM CAS latency {tg}",
        "CLONE_OS": f"clone the OS to the {p}",
        "SET_FAN_MODE": f"all fans {p}",
        "USE_CASE": f"use case {part(p)}",
        "SWAP_CASE": f"move into case {part(p)}",
    }.get(t)
    if text is None:
        text = "custom water-cool " + t[4:].replace("_", " + ") if t.startswith("CWC_") else t.replace("_", " ").lower()
    return text


def build(sheet_dir, loc):
    parts = part_names(sheet_dir)

    def sheet(name, file=SHEETS1):
        return parse_sheet(os.path.join(sheet_dir, f"{file}_{name}.html"))

    _, orows = sheet("Career - Objectives")
    objectives = {}
    for r in orows:
        if len(r) >= 6 and r[1] and r[2] and not r[0].startswith("//"):
            objectives[r[1]] = dict(type=r[2], target=r[3], misc=r[4], param=r[5])

    _, jrows = sheet("Career - Jobs")
    jobs = []
    for i, r in enumerate(jrows):
        r = r + [""] * (23 - len(r))
        jobs.append(dict(
            row=i, id=r[0], leave_out=r[1] == "Yes", min_level=int(r[2] or 0), xp=int(r[3] or 0),
            prerequisites=[x.strip() for x in r[4].split(",") if x.strip()], multi_master=r[5], type=r[6],
            is_multi_master=r[7] == "Yes", skippable=r[8] == "Yes", auto_accept=r[9] == "Yes",
            parts_provided=r[10] == "Yes", cash_labour=r[11], cash_parts=r[12], prebuild=r[14], persist_pc=r[15],
            objective_ids=[x for x in r[16:21] if x],
            subject=loc.get(f"Job/{r[0]}_SUBJECT", "").strip(), sender=loc.get(f"Job/{r[0]}_FROM", "").strip(),
        ))
    by_id = {j["id"]: j for j in jobs}
    for j in jobs:
        j["objectives"] = [
            dict(id=o, text=describe(objectives[o], parts) if o in objectives else f"{o} (not in the objective sheet)")
            for o in j["objective_ids"]
        ]
        j["onboarding"] = ONBOARDING.get(j["id"], "")

    def is_reply(j):
        return j["id"].endswith("_REPLY")

    story = [j for j in jobs if (j["type"] != "MESSAGE" or j["id"] in ("ZOO_MAN_3", "ZOO_MAN_4", "SUBJECT_N170_3"))
             and not j["id"].startswith(("TIM_SHEN", "SPAM_")) and not is_reply(j)]
    parents = [j for j in story if not j["multi_master"] and not j["leave_out"] and j["id"] not in SHOWCASE]
    parent_ids = {j["id"] for j in parents}
    effective = {}

    def eff(j):
        if j["id"] not in effective:
            effective[j["id"]] = max([j["min_level"]] + [eff(by_id[p]) for p in j["prerequisites"] if p in parent_ids])
        return effective[j["id"]]

    for j in parents:
        j["effective_level"] = eff(j)
    children = collections.defaultdict(list)
    for j in story:
        if j["multi_master"]:
            children[j["multi_master"]].append(j["id"])
    replies = collections.defaultdict(list)
    for j in jobs:
        if is_reply(j):
            j["subject"] = (loc.get(f"Job/{j['id'][:-6]}_REPLY_SUBJECT") or j["subject"]).strip()
            for p in j["prerequisites"]:
                replies[p].append(j["id"])

    done, order, remaining = set(), [], list(parents)
    while remaining:
        ready = [j for j in remaining if all(p in done or p not in by_id for p in j["prerequisites"])] or remaining
        j = min(ready, key=lambda x: (x["effective_level"], x["row"]))
        remaining.remove(j)
        done.add(j["id"])
        done.update(children[j["id"]])
        order.append(j["id"])
    for j in jobs:
        j["children"] = children.get(j["id"], [])
        j["replies"] = replies.get(j["id"], [])

    _, lrows = sheet("Level XP Balance", SHEETS0)
    levels = [dict(level=int(r[0]), xp_end=int(r[1]), max_pending=int(r[3]), day_budget=int(r[4])) for r in lrows if r and r[0].isdigit()]

    rhdr, rrows = sheet("Career - Random Jobs")
    random_jobs = []
    for r in rrows:
        if len(r) > 22 and r[1]:
            random_jobs.append(dict(id=r[1], min_level=r[2], max_level=r[3], leave_out=r[8] == "Yes", type=r[9],
                                    cash=f"{r[11]}/{r[12]}", xp=r[13], rating=f"{r[6]}-{r[7]}",
                                    objectives=[x for x in r[19:21] if x], optional=[x for x in r[21:23] if x]))

    sheet_ids = set(by_id)
    loc_only = sorted(k[4:-8] for k in loc if k.startswith("Job/") and k.endswith("_SUBJECT")
                      and not k.endswith("REPLY_SUBJECT") and k[4:-8] not in sheet_ids)
    return dict(levels=levels, jobs=jobs, order=order, showcase=sorted(SHOWCASE), random_jobs=random_jobs, loc_only=loc_only)


def write_tables(data, out_dir):
    by_id = {j["id"]: j for j in data["jobs"]}

    def row(n, j):
        objs = "; ".join(f"`{o['id']}` {o['text']}" for o in j["objectives"]) or "-"
        flags = ["auto-accept"] * j["auto_accept"] + ["skippable" if j["skippable"] else "non-skippable"]
        flags += ["parts provided"] * j["parts_provided"] + ([f"part of {j['multi_master']}"] if j["multi_master"] else [])
        persist = j["persist_pc"] and ("kept for later jobs" if j["persist_pc"] == j["id"] else "same PC as " + j["persist_pc"])
        pc = "; ".join(x for x in (j["prebuild"] and "prebuild " + j["prebuild"], persist) if x) or "-"
        lvl = f"L{j['min_level']}" + (f" (eff. L{j['effective_level']})" if j.get("effective_level", j["min_level"]) != j["min_level"] else "")
        return (f"| {n} | `{j['id']}` | {j['subject'] or '-'} | {j['sender'] or '-'} | {lvl} | {', '.join(j['prerequisites']) or '-'} "
                f"| {j['type']} | {objs} | {j['xp']} XP; labour {j['cash_labour'] or '-'}; parts {j['cash_parts'] or '-'} | {', '.join(flags)} | {pc} |")

    lines = ["| # | Job | Subject | From | Level | After | Type | Tasks | Reward | Flags | Customer PC |",
             "|---|---|---|---|---|---|---|---|---|---|---|"]
    for n, jid in enumerate(data["order"], 1):
        lines.append(row(n, by_id[jid]))
        for c in by_id[jid]["children"]:
            lines.append(row(f"{n}.{c[-1]}", by_id[c]))
    open(os.path.join(out_dir, "story-table.md"), "w", encoding="utf-8").write("\n".join(lines) + "\n")

    lines = ["| Template | Levels | Type | Objectives | Optional | Cash | XP | Rating | Left out |", "|---|---|---|---|---|---|---|---|---|"]
    for r in data["random_jobs"]:
        lines.append(f"| `{r['id']}` | L{r['min_level']}-{r['max_level']} | {r['type']} | {', '.join(r['objectives']) or '-'} "
                     f"| {', '.join(r['optional']) or '-'} | {r['cash']} | {r['xp']} | {r['rating']} | {'yes' if r['leave_out'] else ''} |")
    open(os.path.join(out_dir, "random-jobs.md"), "w", encoding="utf-8").write("\n".join(lines) + "\n")

    lines = ["| Reply | After | Subject |", "|---|---|---|"]
    for j in data["jobs"]:
        for rid in j["replies"]:
            lines.append(f"| `{rid}` | `{j['id']}` | {by_id[rid]['subject']} |")
    open(os.path.join(out_dir, "replies.md"), "w", encoding="utf-8").write("\n".join(lines) + "\n")


def main():
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("--game", default="C:/Games/PCBS2", help="game folder containing PCBS2_Data")
    ap.add_argument("--out", default="artiffacts/career-data", help="output folder (git-ignored by default)")
    ap.add_argument("--skip-dump", action="store_true", help="reuse sheets already in OUT/sheets")
    args = ap.parse_args()
    sheet_dir = os.path.join(args.out, "sheets")
    if not args.skip_dump:
        dump_sheets(args.game, sheet_dir)
    data = build(sheet_dir, read_localization(args.game))
    with open(os.path.join(args.out, "career-jobs.json"), "w", encoding="utf-8") as f:
        json.dump(data, f, indent=1, ensure_ascii=False)
    write_tables(data, args.out)
    print(f"{len(data['order'])} story jobs, {len(data['random_jobs'])} random templates, {len(data['loc_only'])} text-only job keys -> {args.out}")


if __name__ == "__main__":
    sys.exit(main())
