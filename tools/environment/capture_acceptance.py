"""Explicit, temporary capture of this game's logs before Unity deletes them.

Run before launching the game. Stops after the observed game process exits,
Ctrl+C, or the timeout. Does not launch anything, attach a debugger, change
network settings, or establish that a mission/offline acceptance test passed.
"""
import argparse
from datetime import datetime, timezone
import hashlib
import json
from pathlib import Path
import subprocess
import sys
import time

HERE = Path(__file__).resolve().parent
QUEST_URL = b"files.maskofdestiny.com/lego/gms/download/starwars/questforr2-d2.zip/questforr2-d2/"


def now():
    return datetime.now(timezone.utc).isoformat()


def plugin_processes(expected):
    # Only plugin host metadata is requested; other apps and command lines are not collected.
    script = ("@(Get-CimInstance Win32_Process -Filter \"Name='plugin-container.exe'\" "
              "| Select-Object ProcessId,ExecutablePath) | ConvertTo-Json -Compress")
    result = subprocess.run(["powershell.exe", "-NoProfile", "-NonInteractive", "-Command", script],
                            capture_output=True, text=True, timeout=20, check=True)
    rows = json.loads(result.stdout) if result.stdout.strip() else []
    if isinstance(rows, dict):
        rows = [rows]
    return [int(row["ProcessId"]) for row in rows
            if row.get("ExecutablePath") and Path(row["ExecutablePath"]).resolve() == expected]


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--host", type=Path, default=Path("D:/Flashpoint/FPSoftware/QuestR2D2/Browser"))
    parser.add_argument("--log-dir", type=Path,
                        default=Path.home() / "AppData/Local/Temp/UnityWebPlayer/log")
    parser.add_argument("--out", type=Path, required=True)
    parser.add_argument("--minutes", type=float, default=45)
    parser.add_argument("--label", default="manual-acceptance")
    args = parser.parse_args()
    if not 0 < args.minutes <= 120:
        parser.error("minutes must be between 0 and 120")
    expected = (args.host / "plugin-container.exe").resolve()
    if not expected.is_file():
        parser.error("Expected installed game host is missing")
    out = args.out.resolve()
    out.mkdir(parents=True, exist_ok=False)
    started = time.time()
    seen = set()
    snapshots = set()
    logs = {}
    absent_since = None
    reason = "timeout"
    journal = out / "events.jsonl"

    def event(kind, **fields):
        record = dict(time_utc=now(), event=kind, **fields)
        with journal.open("a", encoding="utf-8") as handle:
            handle.write(json.dumps(record) + "\n")

    event("capture_started", label=args.label, expected_host=str(expected),
          timeout_minutes=args.minutes, offline_verification="manual; not enforced by this collector")
    print(f"Capture ready: {out}\nLaunch Quest for R2-D2 in Flashpoint. Keep this collector running.", flush=True)
    try:
        while time.time() - started < args.minutes * 60:
            current = plugin_processes(expected)
            for pid in current:
                if pid not in seen:
                    seen.add(pid)
                    event("game_process_observed", pid=pid)
                # Retry until Unity and the graphics layer have finished loading.
                if pid not in snapshots:
                    target = out / f"modules-{pid}.json"
                    result = subprocess.run([sys.executable, "-X", "utf8", str(HERE / "snapshot_modules.py"),
                                             "--pid", str(pid), "--expected-exe", str(expected),
                                             "--out", str(target)], capture_output=True, encoding="utf-8", errors="replace", timeout=25)
                    if result.returncode == 0:
                        payload = json.loads(target.read_text(encoding="utf-8"))
                        names = {r["name"].lower() for r in payload["modules"]}
                        local_wrapper = any(r["name"].lower() == "d3d9.dll" and
                                            Path(r["path"]).resolve() == (args.host / "D3D9.dll").resolve() and
                                            r.get("sha256") == "060cb161eb7a0c608a520185f0b334db325ad71d69016bc26060c9d5b9651f7d"
                                            for r in payload["modules"])
                        if local_wrapper and {"mono-1-vc.dll", "webplayer_win.dll", "d3d11.dll"} <= names:
                            snapshots.add(pid)
                            event("loaded_modules_captured", pid=pid, path=target.name)
            for source in args.log_dir.glob("log_*.txt"):
                try:
                    if source.stat().st_mtime < started - 2 or source.stat().st_size > 25_000_000:
                        continue
                    data = source.read_bytes()
                except (FileNotFoundError, PermissionError):
                    continue
                if QUEST_URL not in data.lower():
                    continue
                digest = hashlib.sha256(data).hexdigest()
                if logs.get(source.name, {}).get("sha256") == digest:
                    continue
                (out / source.name).write_bytes(data)
                logs[source.name] = dict(sha256=digest, size=len(data), last_copied_utc=now())
            if seen and not current:
                absent_since = absent_since or time.time()
                if time.time() - absent_since >= 8:
                    reason = "observed_game_closed"
                    break
            else:
                absent_since = None
            time.sleep(2)
    except KeyboardInterrupt:
        reason = "user_stopped_capture"
    except Exception as error:
        reason = "capture_failed"
        event("capture_error", message=str(error))
        raise
    finally:
        record = dict(ended_utc=now(), reason=reason, label=args.label,
                      observed_pids=sorted(seen), module_snapshots=sorted(snapshots), logs=logs,
                      acceptance_status="Not assessed; review gameplay and offline observations separately")
        (out / "capture.json").write_text(json.dumps(record, indent=2) + "\n", encoding="utf-8")
        event("capture_ended", reason=reason)
        print(f"Capture saved: {out}. This is evidence, not an automatic acceptance verdict.", flush=True)


if __name__ == "__main__":
    main()
