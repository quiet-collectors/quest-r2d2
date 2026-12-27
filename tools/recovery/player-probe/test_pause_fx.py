"""Check rapid code re-entry, all seven FX channels and the Master/FX sliders in mission 1."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import re
import subprocess

from test_campaign import prepare_player


def main(args):
    folder, game, product, receipt = prepare_player(args, "PauseFxProbe.cs.txt", "PauseFxProbe")
    env = dict(os.environ, QUEST_TEST_PRODUCT=product)
    for mode in ("-nographics", "-force-d3d11"):
        log = folder / (mode[1:] + ".log")
        result = subprocess.run([str(game / args.player.name), "-batchmode", mode,
                                 "-screen-width", "750", "-screen-height", "500", "-logFile", str(log)],
                                cwd=game, env=env, timeout=150, creationflags=subprocess.CREATE_NO_WINDOW)
        text = log.read_text(encoding="utf-8", errors="replace")
        rows = [line for line in text.splitlines() if line.startswith("[PauseFX] ")]
        if result.returncode or "[PauseFX] PASS" not in rows or re.search(r"(?m)^\w*Exception:", text):
            raise RuntimeError(f"Pause FX probe failed. Inspect {log}")
        receipt["executions"].append(dict(mode=mode, exit=result.returncode, observations=rows,
                                          log_sha256=hashlib.sha256(log.read_bytes()).hexdigest()))
        print(mode, *rows, sep="\n", flush=True)
    (folder / "receipt.json").write_text(json.dumps(receipt, indent=2) + "\n", encoding="utf-8", newline="\n")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for key in ("project", "editor", "player", "scratch"):
        parser.add_argument("--" + key, required=True, type=Path)
    main(parser.parse_args())
