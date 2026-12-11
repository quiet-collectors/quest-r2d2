"""Guarded launch override for exactly one existing Flashpoint game_data row.

No database is created. Only applicationPath and launchCommand are updated.
The exact row is backed up in the receipt before the transaction commits.
"""
import argparse
import json
import os
from pathlib import Path
import sqlite3
import subprocess
import uuid
from datetime import datetime, timezone

GAME_ID = "d66ca361-8381-2257-70e7-1157e1ef6bd2"
ROW_ID = 158789
URL = "http://files.maskofdestiny.com/LEGO/gms/download/StarWars/QuestForR2-D2.zip/QuestForR2-D2/Launcher.html"
EXPECTED = {
    "id": ROW_ID, "gameId": GAME_ID, "title": "Data Pack",
    "dateAdded": "2024-03-24T13:01:36.243804Z",
    "sha256": "a1e36ee241918a9fd69095d0dedfc250e2d06377ef00cb21973372e79146e0d6",
    "crc32": 0, "presentOnDisk": 1,
    "path": "d66ca361-8381-2257-70e7-1157e1ef6bd2-1711285296243.zip",
    "size": 12184792, "parameters": None,
    "applicationPath": "FPSoftware\\startUnity.bat",
    "launchCommand": "2.x " + URL,
}
TARGET = dict(EXPECTED, applicationPath="FPSoftware\\FlashpointSecurePlayer.exe",
              launchCommand="quest_r2d2_fixed " + URL)


def now():
    return datetime.now(timezone.utc).isoformat()


def write_json(path, value):
    path.parent.mkdir(parents=True, exist_ok=True)
    temporary = path.with_name(path.name + "." + uuid.uuid4().hex + ".tmp")
    with temporary.open("x", encoding="utf-8", newline="\n") as output:
        json.dump(value, output, ensure_ascii=False, indent=2)
        output.write("\n")
        output.flush()
        os.fsync(output.fileno())
    os.replace(temporary, path)


def reject_reparse(path):
    for item in (path, *path.parents):
        if item.exists() and (item.is_symlink() or
                             getattr(item.stat(), "st_file_attributes", 0) & 0x400):
            raise RuntimeError(f"Refusing reparse point: {item}")


def assert_closed(flashpoint_root):
    """Require stopped Flashpoint processes, including its out-of-tree Unity host.

    Process names/paths are returned; command lines are inspected only in memory.
    A failed CIM query or inaccessible path for a likely host fails closed.
    """
    if os.name != "nt":
        raise RuntimeError("Live process guard requires Windows")
    root = str(Path(flashpoint_root).resolve()).rstrip("\\/").lower() + "\\"
    script = ("$ErrorActionPreference='Stop'; "
              "@(Get-CimInstance Win32_Process | Select-Object Name,ProcessId,ExecutablePath,CommandLine) "
              "| ConvertTo-Json -Compress -Depth 3")
    result = subprocess.run(["powershell.exe", "-NoProfile", "-NonInteractive", "-Command", script],
                            capture_output=True, text=True, timeout=30, check=True)
    processes = json.loads(result.stdout)
    if isinstance(processes, dict):
        processes = [processes]
    if not isinstance(processes, list) or not processes:
        raise RuntimeError("Process enumeration returned no usable inventory")
    known = {"flashpoint.exe", "flashpointsecureplayer.exe", "flashpoint game server.exe",
             "flashpointnavigator.exe", "plugin-container.exe"}
    blockers = []
    unity_loader = root + "fpsoftware\\browserplugins\\unitywebplayer\\unity3d2.x\\loader\\npunity3d32.dll"
    for process in processes:
        name = (process.get("Name") or "").lower()
        executable = process.get("ExecutablePath")
        command = (process.get("CommandLine") or "").lower()
        belongs = bool(executable and str(executable).lower().startswith(root))
        active_unity = name == "plugin-container.exe" and unity_loader in command
        unreadable = name in known and not executable
        if belongs or active_unity or unreadable:
            blockers.append({"pid": process.get("ProcessId"), "name": process.get("Name"),
                             "executable_path": executable, "path_unreadable": unreadable})
    if blockers:
        raise RuntimeError("Close Flashpoint and its game hosts first: " + json.dumps(blockers))
    return {"checked_utc": now(), "flashpoint_root": str(Path(flashpoint_root).resolve()),
            "closed": True, "process_count": len(processes)}


def database_path(root):
    root = Path(root).resolve()
    path = root / "Data" / "flashpoint.sqlite"
    reject_reparse(path)
    if not path.is_file():
        raise RuntimeError(f"Existing Flashpoint database is required: {path}")
    return path


def connect(path, writable=False):
    connection = sqlite3.connect(path.as_uri() + ("?mode=rw" if writable else "?mode=ro"),
                                 uri=True, timeout=5, isolation_level=None)
    connection.row_factory = sqlite3.Row
    return connection


def read_row(connection):
    game = connection.execute(
        'SELECT id, activeDataId, activeGameConfigId, activeGameConfigOwner FROM game WHERE id=?',
        (GAME_ID,)).fetchone()
    if game is None or game["activeDataId"] != ROW_ID:
        raise RuntimeError("Game identity or activeDataId differs from the verified baseline")
    if game["activeGameConfigId"] is not None or game["activeGameConfigOwner"] is not None:
        raise RuntimeError("Game has an unexpected active configuration; refusing launch override")
    row = connection.execute('SELECT * FROM game_data WHERE id=?', (ROW_ID,)).fetchone()
    if row is None:
        raise RuntimeError("Expected game_data row does not exist")
    return dict(row)


def expect_row(actual, expected):
    if actual != expected:
        fields = sorted(key for key in actual.keys() | expected.keys()
                        if actual.get(key) != expected.get(key) or key not in actual or key not in expected)
        raise RuntimeError("Unexpected game_data row; differing fields: " + ", ".join(fields))


def load_receipt(path, db):
    value = json.loads(path.read_text(encoding="utf-8-sig"))
    if value.get("schema") != 1 or Path(value.get("database", "")).resolve() != db:
        raise RuntimeError("Receipt does not own this database update")
    if value.get("before") != EXPECTED or value.get("after") != TARGET:
        raise RuntimeError("Receipt does not describe the pinned game and two-field change")
    if value.get("status") not in {"prepared", "installed", "rolled_back"}:
        raise RuntimeError("Unrecognized receipt status")
    return value


def update_row(connection, before, after):
    # Full-row precondition in the same IMMEDIATE transaction, two-column UPDATE.
    expect_row(read_row(connection), before)
    cursor = connection.execute(
        'UPDATE game_data SET applicationPath=?, launchCommand=? '
        'WHERE id=? AND gameId=? AND applicationPath=? AND launchCommand=?',
        (after["applicationPath"], after["launchCommand"], ROW_ID, GAME_ID,
         before["applicationPath"], before["launchCommand"]))
    if cursor.rowcount != 1:
        raise RuntimeError("Expected exactly one updated row")
    expect_row(read_row(connection), after)


def run(mode, flashpoint, receipt_path):
    root = Path(flashpoint).resolve()
    if mode == "closed-check":
        return assert_closed(root)
    db = database_path(root)
    receipt_path = Path(receipt_path).resolve()
    reject_reparse(receipt_path)
    receipt = load_receipt(receipt_path, db) if receipt_path.exists() else None
    if mode in {"plan", "check"}:
        with connect(db) as connection:
            row = read_row(connection)
        if mode == "check":
            if not receipt or receipt["status"] != "installed":
                raise RuntimeError("Installed receipt is required")
            expect_row(row, TARGET)
        elif receipt and receipt["status"] in {"installed", "prepared"} and row == TARGET:
            expect_row(row, TARGET)
        else:
            expect_row(row, EXPECTED)
        return {"checked_utc": now(), "database": str(db), "game_data_id": ROW_ID,
                "state": "installed" if row == TARGET else "original", "row": row,
                "changes": {key: {"before": EXPECTED[key], "after": TARGET[key]}
                            for key in ("applicationPath", "launchCommand")}}
    closed = assert_closed(root)
    with connect(db, writable=True) as connection:
        connection.execute("BEGIN IMMEDIATE")
        try:
            row = read_row(connection)
            if mode == "install":
                if receipt and receipt["status"] in {"installed", "prepared"} and row == TARGET:
                    expect_row(row, TARGET)
                else:
                    if receipt and receipt["status"] == "installed":
                        raise RuntimeError("Installed receipt exists but its row was changed")
                    expect_row(row, EXPECTED)
                    if not receipt or receipt["status"] == "rolled_back":
                        receipt = {"schema": 1, "status": "prepared", "prepared_utc": now(),
                                   "database": str(db), "before": EXPECTED, "after": TARGET,
                                   "backup_scope": "Exact game_data row; rollback only these two launch fields",
                                   "closed_process_check": closed}
                        write_json(receipt_path, receipt)
                    update_row(connection, EXPECTED, TARGET)
                connection.commit()
                receipt.update(status="installed", installed_utc=now())
            else:
                if not receipt:
                    raise RuntimeError("Rollback requires the original ownership receipt")
                if receipt["status"] == "rolled_back":
                    expect_row(row, EXPECTED)
                elif row == EXPECTED:
                    # Recover install before its commit, or rollback after its
                    # commit but before the final receipt status was persisted.
                    pass
                else:
                    update_row(connection, TARGET, EXPECTED)
                connection.commit()
                receipt.update(status="rolled_back", rolled_back_utc=now())
            write_json(receipt_path, receipt)
            return {"status": receipt["status"], "receipt": str(receipt_path), "database": str(db),
                    "game_data_id": ROW_ID, "changed_columns": ["applicationPath", "launchCommand"]}
        except Exception:
            connection.rollback()
            raise


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("mode", choices=("plan", "closed-check", "install", "check", "rollback"))
    parser.add_argument("--flashpoint", type=Path, default=Path(r"D:\Flashpoint"))
    parser.add_argument("--receipt", type=Path, required=True)
    args = parser.parse_args()
    try:
        print(json.dumps(run(args.mode, args.flashpoint, args.receipt), ensure_ascii=False, indent=2))
    except Exception as error:
        parser.exit(1, f"ERROR: {error}\n")


if __name__ == "__main__":
    main()
