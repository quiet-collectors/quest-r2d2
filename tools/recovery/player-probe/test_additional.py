"""Reproduce the three independent Windows findings in four private profiles."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import subprocess

from test_campaign import prepare_player


def main(args):
    root = args.scratch
    root.mkdir(exist_ok=False)
    modes = ("control", "pause", "volume")
    if not args.audio_only:
        modes += ("score",)
    for mode in modes:
        args.scratch = root / mode
        folder, game, product, report = prepare_player(args, "AdditionalChecks.cs.txt", "OptionalProbe")
        log = folder / "game.log"
        env = dict(os.environ, QUEST_TEST_MODE=mode, QUEST_TEST_PRODUCT=product)
        result = subprocess.run([str(game / args.player.name), "-batchmode", "-nographics", "-logFile", str(log)],
                                cwd=game, env=env, timeout=130, creationflags=subprocess.CREATE_NO_WINDOW)
        lines = log.read_text(encoding="utf-8", errors="replace").splitlines()
        observations = [s for s in lines if s.startswith("[Optional]") or "Exception:" in s]
        print(*observations, sep="\n", flush=True)
        report.update(mode=mode, exit=result.returncode, observations=observations,
                      log_sha256=hashlib.sha256(log.read_bytes()).hexdigest())
        (folder / "receipt.json").write_text(json.dumps(report, indent=2)+"\n", encoding="utf-8")
        if result.returncode or "[Optional] DONE" not in observations or any("Exception:" in s for s in observations):
            raise RuntimeError(f"Inspect {log}")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("project", "editor", "player", "scratch"):
        parser.add_argument("--" + name, required=True, type=Path)
    parser.add_argument("--audio-only", action="store_true", help="Run the audio controls without the timer experiment.")
    main(parser.parse_args())
