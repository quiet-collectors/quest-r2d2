"""Replay a three-hit saber chain and the game's arrow, arrow, X dash in an isolated Mono build."""
import argparse
import csv
import hashlib
import itertools
import json
import os
from pathlib import Path
import re
import subprocess

from test_campaign import prepare_player


def build(args):
    controls = args.scratch.with_name(args.scratch.name + "-controls")
    controls.mkdir(exist_ok=False)
    sources = []
    for name in ("PlayerStateMaster", "KeyCombo", "Combo", "Run"):
        rel = f"Assets/Recovered/Scripts/CSharp/{name}.cs"
        source = args.override if args.override and name == "Combo" else args.project
        original = (source / rel).read_text(encoding="utf-8-sig")
        script = original.replace("Input.GetAxisRaw(", "SceneMasterFG.FacingAxis(")
        script = script.replace("Input.GetAxis(", "SceneMasterFG.FacingAxis(")
        script = script.replace("Input.GetKeyDown(", "SceneMasterFG.FacingKeyDown(")
        assert script != original
        copy = controls / (name + ".cs")
        copy.write_text(script, encoding="utf-8")
        sources.append((rel, copy))
    return prepare_player(args, "FacingProbe.cs.txt", "FacingProbe", sources)


def measure(path, baseline=False):
    with path.open() as stream:
        frames = list(csv.DictReader(stream))
    trials = {}
    for key, group in itertools.groupby(frames, lambda r: r["case"]):
        rows = list(group)
        clips = [name for name, _ in itertools.groupby(rows, lambda r: r["clip"])]
        kind = "combo0" + str("ABC".index(key[-1]) + 1)
        chain = [kind + "_" + str(i) + "a" for i in (1, 2, 3)]
        dash = not key.startswith("full")
        expected = chain + (["dashStart", "dashAttack", "dashEnd"] if dash else [kind + "_3b"])
        first = clips.index(chain[0])
        if clips[first:first + len(expected)] != expected or "run" not in clips:
            raise ValueError((key, clips))
        after = rows[next(i for i, r in enumerate(rows) if r["clip"] == expected[3]):]
        residual = max(float(r["angle"]) for r in after)
        height = max(float(r["offset"]) for r in after)
        peak = max(float(r["angle"]) for r in rows)
        moving = [r for r in after if r["clip"] == "run" and float(r["controllerDot"]) > .97]
        if not moving or (key.endswith("C") and peak < 100):
            raise ValueError(f"Missing motion or spin in {key}")
        facing = min(float(r["rigDot"]) for r in moving)
        bad = baseline and key == "rightC"
        if bad:
            if residual < 145 or height < .2 or facing > -.8:
                raise ValueError("Expected the stuck ver. 0.15 pose")
        elif residual > .1 or height > .001 or facing < .96:
            raise ValueError(f"Residual spin or lift in {key}")
        if (any(r["halo"] == "1" for r in rows) != dash or rows[-1]["halo"] != "0"
                or max(float(r["damage"]) for r in rows) <= 0):
            raise ValueError(f"Unexpected dash collider or saber damage in {key}")
        trials[key] = dict(spin_peak_degrees=peak, residual_degrees=residual, residual_offset=height,
                           minimum_rig_dot_on_aligned_run=facing, aligned_samples=len(moving),
                           checked_clips=expected, dash_collider_active=dash)
    return trials


def main(args):
    scratch, game, product, receipt = build(args)
    for hero in args.heroes:
        folder = scratch / str(hero)
        folder.mkdir()
        log = folder / "player.log"
        env = dict(os.environ, QUEST_TEST_PRODUCT=product, QUEST_TEST_RESULTS=str(folder),
                   QUEST_FACING_HERO=str(hero), QUEST_FACING_CASES=args.cases,
                   QUEST_FACING_CONTACT="1" if args.contact else "0",
                   QUEST_FACING_WINDOW="1" if args.window else "0")
        mode = ["-batchmode", "-force-d3d11"] if args.render else ["-batchmode", "-nographics"]
        if args.window:
            mode = ["-force-d3d11", "-screen-fullscreen", "0", "-screen-width", "960", "-screen-height", "600"]
        p = subprocess.run([str(game / args.player.name), *mode, "-logFile", str(log)], env=env,
                           cwd=game, timeout=130, creationflags=subprocess.CREATE_NO_WINDOW)
        text = log.read_text(encoding="utf8", errors="replace")
        lines = [line for line in text.splitlines() if line.startswith("[Facing]")]
        if p.returncode or "[Facing] complete" not in lines or re.search(r"(?m)^\w*Exception:", text):
            raise RuntimeError(f"Inspect {log}")
        path = folder / "frames.csv"
        trials = measure(path, args.baseline)
        if list(trials) != args.cases.split(","):
            raise ValueError("Missing trials")
        print("Passed", hero, list(trials), flush=True)
        if args.contact:
            receipt["contact"] = next(line for line in lines if "droid contacts=" in line)
            print(receipt["contact"], flush=True)
        receipt["executions"].append(dict(hero=hero, trials=trials, args=mode,
            frames_sha256=hashlib.sha256(path.read_bytes()).hexdigest(),
            log_sha256=hashlib.sha256(log.read_bytes()).hexdigest()))
    (scratch / "receipt.json").write_text(json.dumps(receipt, indent=2)+"\n", encoding="utf8")


if __name__ == "__main__":
    ap = argparse.ArgumentParser(description=__doc__)
    for arg in ("project", "editor", "player", "scratch"):
        ap.add_argument("--"+arg, type=Path, required=True)
    ap.add_argument("--heroes", type=int, nargs="+", default=[1])
    ap.add_argument("--render", action="store_true")
    ap.add_argument("--window", action="store_true")
    ap.add_argument("--contact", action="store_true", help="Anakin rightC only. Place a live droid in the dash path.")
    ap.add_argument("--baseline", action="store_true", help="Expect a stuck pose after rightC only")
    ap.add_argument("--override", type=Path, help="Test a candidate Combo.cs with an earlier compiler cache")
    ap.add_argument("--cases", default="fullA,fullB,fullC,rightC")
    args = ap.parse_args()
    if args.contact and (args.cases != "rightC" or args.heroes != [1]):
        ap.error("--contact requires --cases rightC and hero 1 only")
    main(args)
