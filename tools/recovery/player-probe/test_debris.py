"""Measure an original breakable computer and scanner in an isolated rendered Windows player."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import subprocess

from test_campaign import prepare_player


def main(args):
    sources = []
    if args.source_project:
        # Reuse a private project's compiler cache while testing current release scripts.
        # The two files instrumented by prepare_player must agree in both projects.
        response, = (args.project / "Library/Bee/artifacts").glob("*P.dag/Assembly-CSharp.rsp")
        for line in response.read_text(encoding="utf-8-sig").splitlines():
            relative = line.strip('"')
            if not (relative.startswith("Assets/") and relative.endswith(".cs")):
                continue
            current = args.source_project / relative
            if current.read_bytes() != (args.project / relative).read_bytes():
                if relative.endswith(("/SceneMasterFG.cs", "/QuestBitmapText.cs")):
                    raise ValueError(f"Instrumented source differs between projects: {relative}")
                sources.append((relative, current))
    scratch, game, product, receipt = prepare_player(args, "DebrisProbe.cs.txt", "DebrisProbe", sources)
    log = scratch / "debris.log"
    env = dict(os.environ, QUEST_TEST_PRODUCT=product, QUEST_TEST_RESULTS=str(scratch))
    result = subprocess.run([str(game / args.player.name), "-batchmode", "-force-d3d11",
                             "-logFile", str(log)], env=env, cwd=game, timeout=100,
                            creationflags=subprocess.CREATE_NO_WINDOW)
    if result.returncode:
        raise RuntimeError(f"Player exited with {result.returncode}: {log}")
    body = log.read_text(encoding="utf-8", errors="replace")
    rows = [line.removeprefix("[Debris] ") for line in body.splitlines() if line.startswith("[Debris] ")]
    if "complete" not in rows:
        raise RuntimeError(f"Probe did not complete: {log}")
    measurement = json.loads((scratch / "sample.json").read_text())
    fixed = args.expect == "restored"
    expected_clip = "Take 001" if fixed else ""
    expected_motion = (all(d > .05 for d in measurement["maxPositionDelta"])
                       and all(d > 1 for d in measurement["maxRotationDegrees"])) if fixed else (
                           max(measurement["maxPositionDelta"]) < .001 and max(measurement["maxRotationDegrees"]) < .01)
    if (measurement["clip"] != expected_clip or measurement["allBricksMoved"] != fixed
            or measurement["isPlaying"] != fixed or not expected_motion
            or measurement["sampledScanners"] != 6
            or measurement["scannerNullReferences"] != (0 if fixed else measurement["sampledScanners"])):
        raise ValueError(f"{args.expect} assertions failed: {measurement}")
    receipt.update(variant=args.expect, renderedDevice=measurement["graphics"], sample=measurement,
                   releaseSourceOverrides={path: hashlib.sha256(source.read_bytes()).hexdigest() for path, source in sources},
                   rawLogSha256=hashlib.sha256(log.read_bytes()).hexdigest(),
                   screenshots={p.name: hashlib.sha256(p.read_bytes()).hexdigest()
                                for p in sorted(scratch.glob("bricks-*.png"))})
    (scratch / "receipt.json").write_text(json.dumps(receipt, indent=2) + "\n", encoding="utf-8")
    print(json.dumps(measurement))


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for argument in ("project", "player", "editor", "scratch"):
        parser.add_argument("--" + argument, required=True, type=Path)
    parser.add_argument("--source-project", type=Path, help="Supply newer release sources when using an older private compiler cache.")
    parser.add_argument("--expect", choices=("baseline", "restored"), required=True)
    main(parser.parse_args())
