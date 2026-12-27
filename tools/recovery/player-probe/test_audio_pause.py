"""Exercise the pause-menu sliders, a delayed combat cue and resuming a playing cue."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import re
import subprocess

from test_campaign import prepare_player


def parse(text):
    rows = {}
    for line in text.splitlines():
        if not line.startswith("[AudioPause] ") or "=" not in line:
            continue
        _, label, *fields = line.split()
        row = {}
        for field in fields:
            key, value = field.split("=", 1)
            try:
                value = json.loads(value.lower())
            except ValueError:
                pass
            row[key] = value
        rows[label] = row
    return rows


def check(rows, mute, destination, objective):
    def require(ok, label):
        if not ok:
            raise ValueError(f"Audio check failed at {label}")

    def near(a, b):
        return abs(a - b) < .001

    for loop, clip, gain in (("ship", "ShipInteriorLoop", .2), ("planet", "WorldAmbienceLoop", .4)):
        for i, master in enumerate((0, .5, 1)):
            key = loop + str(i)
            a, b = rows[key + "Paused"], rows[key + "Resumed"]
            require(a["paused"] and not b["paused"] and b["bgPlaying"] and b["musicPlaying"], key)
            for row in (a, b):
                require(near(row["master"], master) and row["bg"] == clip
                        and near(row["bgVolume"], master * gain) and near(row["musicVolume"], master * .7), key)
            # Loops may cross a clip boundary. A restart would instead jump to sample zero.
            advance = (b["bgSample"] - a["bgSample"]) % b["bgLength"]
            require(advance > 0 and abs(advance / b["bgHz"] - (b["time"] - a["time"])) < .15, key + " continuity")

    contact, held, still = (rows[k] for k in ("contact", "held", "stillHeld"))
    require((objective or contact["enemies"] > 0) and 0 < contact["musicVolume"] < .7, "fade started")
    for row in (contact, held, still):
        require(row["music"] == "MusicExplorationBrightSideV3" and row["pending"] == 1
                and not row["combat"], "pending transition")
    require(still["time"] - held["time"] > 1 and held["paused"] and still["paused"]
            and not still["musicPlaying"] and still["musicSample"] == held["musicSample"]
            and near(still["musicVolume"], contact["musicVolume"]), "pause during fade")
    if destination:
        after = rows["exit"]
        restart = destination == "restart"
        require(not after["paused"] and after["musicPlaying"] and after["pending"] == 0
                and after["music"] == ("MusicExplorationBrightSideV3" if restart else "LobbyLoop")
                and near(after["musicVolume"], .7 if restart else .2)
                and after["bgPlaying"] == restart and (not restart or near(after["bgVolume"], .2)), destination)
        return
    fading = rows["fading"]
    require(fading["musicPlaying"] and fading["musicSample"] > still["musicSample"]
            and fading["pending"] == 1 and fading["music"] == "MusicExplorationBrightSideV3"
            and (near(fading["musicVolume"], 0) if mute else 0 < fading["musicVolume"] < still["musicVolume"]),
            "remaining fade")
    switched, playing, continued = (rows[k] for k in ("switched", "playing", "continued"))
    for row in (switched, playing, continued):
        require(row["music"] == "MusicCombatV3LM" and row["combat"] and row["musicPlaying"]
                and row["pending"] == 0 and near(row["musicVolume"], 0 if mute and row is switched else .7),
                "combat playback")
    require(playing["musicPeak"] > .001 and playing["listenerPeak"] > .001, "audio output")
    mid, frozen = rows["midSong"], rows["stillMidSong"]
    require(mid["paused"] and frozen["paused"] and not frozen["musicPlaying"]
            and switched["musicSample"] < playing["musicSample"] <= mid["musicSample"]
            and mid["musicSample"] == frozen["musicSample"] < continued["musicSample"], "mid-song resume")


def main(args):
    folder, game, product, receipt = prepare_player(args, "AudioPauseProbe.cs.txt", "AudioPauseProbe")
    env = dict(os.environ, QUEST_TEST_PRODUCT=product, QUEST_MUTE_FADE="1" if args.mute_fade else "0",
               QUEST_EXIT_PAUSED=args.exit_to or "", QUEST_OBJECTIVE_FADE="1" if args.objective else "0")
    log = folder / "audio.log"
    mode = ["-force-d3d11", "-screen-width", "750", "-screen-height", "500"] if args.render else ["-nographics"]
    result = subprocess.run([str(game / args.player.name), "-batchmode", *mode, "-logFile", str(log)],
                            cwd=game, env=env, timeout=120, creationflags=subprocess.CREATE_NO_WINDOW)
    text = log.read_text(encoding="utf-8", errors="replace")
    if result.returncode or "[AudioPause] DONE" not in text or re.search(r"(?m)^\w*Exception:", text):
        raise RuntimeError(f"Inspect {log}")
    rows = parse(text)
    check(rows, args.mute_fade, args.exit_to, args.objective)
    receipt["executions"].append(dict(args=mode, mute_during_transition=args.mute_fade, exit_to=args.exit_to,
                                     objective=args.objective, observations=rows,
                                     log_sha256=hashlib.sha256(log.read_bytes()).hexdigest()))
    (folder / "receipt.json").write_text(json.dumps(receipt, indent=2) + "\n", encoding="utf-8", newline="\n")
    print("PASS. Background gains", [rows[k + str(i) + "Resumed"]["bgVolume"]
                                     for k in ("ship", "planet") for i in range(3)])
    print("Listener peaks with Master at zero", [rows[k + "0Resumed"]["listenerPeak"] for k in ("ship", "planet")])
    if args.exit_to:
        print("After transition", rows["exit"])
    else:
        print("Combat source and listener peaks", rows["playing"]["musicPeak"], rows["playing"]["listenerPeak"])


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for key in ("project", "editor", "player", "scratch"):
        parser.add_argument("--" + key, required=True, type=Path)
    parser.add_argument("--render", action="store_true")
    choices = parser.add_mutually_exclusive_group()
    choices.add_argument("--mute-fade", action="store_true", help="Mute during transition, restore after the switch.")
    choices.add_argument("--exit-to", choices=("lobby", "restart"), help="Leave a pending transition via the pause menu.")
    parser.add_argument("--objective", action="store_true", help="Leave during an objective fade instead of combat.")
    args = parser.parse_args()
    if args.objective and not args.exit_to:
        parser.error("--objective requires --exit-to")
    main(args)
