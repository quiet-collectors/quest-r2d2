"""Check the real splash at frame boundaries in an isolated Windows build and continue to the lobby."""
import argparse
import csv
import hashlib
import json
import os
from pathlib import Path
import re
import subprocess

from test_campaign import prepare_player


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def full(row):
    return row["width"] == 730 and row["height"] == 433 and row["drawWidth"] > 0 and row["drawHeight"] > 0


def measure(folder, mode):
    log = folder / "intro.log"
    text = log.read_text(encoding="utf-8", errors="replace")
    events = [s for s in text.splitlines() if s.startswith("[Intro]")]
    if ("[Intro] reached Lobby" not in events or "ReadPixels was called" in text
            or not any("Direct3D11" in s for s in events) or re.search(r"(?m)^\w*Exception:", text)):
        raise ValueError(f"Check rendering and lobby transition in {log}")
    with (folder / "frames.csv").open(encoding="utf-8") as stream:
        rows = [{k: float(v) for k, v in row.items()} for row in csv.DictReader(stream)]
    if any(b["frame"] != a["frame"] + 1 for a, b in zip(rows, rows[1:])):
        raise ValueError("Discontinuous frame capture")
    skip = mode == "skip"
    before = [r for r in rows if r["seconds"] < (.85 if skip else 4.6)]
    if not before or before[-1]["seconds"] < (.7 if skip else 4.4):
        raise ValueError("Incomplete pre-animation window")
    hidden = [r for r in before if all(r[k] == 0 for k in ("width", "height", "drawWidth", "drawHeight"))]
    if mode == "baseline":
        if not all(map(full, before)):
            raise ValueError("Expected the premature full-size art in the control")
    elif len(hidden) != len(before):
        raise ValueError("Visible character layer before its cue")
    if not all(map(full, rows[-3:])):
        raise ValueError("Characters did not settle at the original size")
    expected = {"early", "end"}
    moving = [r for r in rows if r["tweening"]]
    if not skip:
        expected.update(("before", "during"))
        if (not moving or moving[-1]["frame"] - moving[0]["frame"] + 1 != len(moving)
                or not 4.6 <= moving[0]["seconds"] <= 5
                or not .6 <= moving[-1]["seconds"] - moving[0]["seconds"] <= .9
                or not any(0 < r["width"] < 730 for r in moving)
                or not any(r["width"] > 730 for r in moving)):
            raise ValueError("Missing or mistimed elastic entrance")
        first = int(moving[0]["frame"] - rows[0]["frame"])
        if mode != "baseline" and any(r["width"] or r["height"] or r["drawWidth"] or r["drawHeight"]
                                      for r in rows[:first]):
            raise ValueError("Character flash immediately before the cue")
    elif rows[-1]["seconds"] < 1.5 or not all(full(r) for r in rows if r["seconds"] >= 1.1):
        raise ValueError("Skip did not finish the animation immediately")
    shots = {name + ".png": digest(folder / (name + ".png")) for name in sorted(expected)}
    if len(set(shots.values())) != len(expected):
        raise ValueError("Duplicate frame captures")
    return dict(mode=mode, events=events, frames=len(rows), early_frames=len(before),
                hidden_early_frames=len(hidden), initial_size=[rows[0]["width"], rows[0]["height"]],
                tween_seconds=[moving[0]["seconds"], moving[-1]["seconds"]] if moving else None,
                maximum_width=max(r["width"] for r in rows), final_size=[rows[-1]["width"], rows[-1]["height"]],
                frames_sha256=digest(folder / "frames.csv"), log_sha256=digest(log), images=shots)


def main(args):
    scratch, game, product, receipt = prepare_player(args, "SplashProbe.cs.txt", "SplashProbe")
    for mode in (("baseline",) if args.baseline else ("normal", "skip")):
        folder = scratch / mode
        folder.mkdir()
        env = dict(os.environ, QUEST_TEST_PRODUCT=product, QUEST_TEST_RESULTS=str(folder),
                   QUEST_TEST_SKIP="1" if mode == "skip" else "0")
        # Batch mode does not paint the GUI back buffer. Request a real D3D11 window.
        subprocess.run([str(game / args.player.name), "-force-d3d11", "-screen-fullscreen", "0",
                        "-screen-width", str(args.width), "-screen-height", str(args.height),
                        "-logFile", str(folder / "intro.log")], cwd=game, env=env, timeout=80, check=True)
        result = measure(folder, mode)
        receipt["executions"].append(result)
        print(mode, result["events"], result["initial_size"], result["tween_seconds"], result["final_size"], flush=True)
    (scratch / "receipt.json").write_text(json.dumps(receipt, indent=2) + "\n", encoding="utf-8")


if __name__ == "__main__":
    p = argparse.ArgumentParser(description=__doc__)
    for key in ("project", "editor", "player", "scratch"):
        p.add_argument("--" + key, type=Path, required=True)
    p.add_argument("--baseline", action="store_true", help="Expect the early full-size art in ver. 0.14.")
    p.add_argument("--width", type=int, default=960)
    p.add_argument("--height", type=int, default=600)
    main(p.parse_args())
