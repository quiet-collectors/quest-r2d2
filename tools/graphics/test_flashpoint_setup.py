"""Exercise the packaged Flashpoint Setup.exe against isolated, retained Windows fixtures."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import re
import shutil
import sqlite3
import subprocess
import sys
import tempfile
import xml.etree.ElementTree as ET

from manage_game_launch import EXPECTED, GAME_ID, ROW_ID, TARGET
from manage_persistent_install import PACK_HASH, PACK_NAME, RUNTIME, SECURE_PLAYER_HASH, TEMPLATE_NAME, source_manifest
from prepare_d3d11_candidate import CONFIG_SHA256, DLL_SHA256


SOFTWARE = Path("FPSoftware")
UNITY = SOFTWARE / "BrowserPlugins/UnityWebPlayer/Unity3d2.x"
HOST = SOFTWARE / "QuestR2D2"
TEMPLATES = SOFTWARE / "FlashpointSecurePlayerConfigs"
TEMPLATE = TEMPLATES / (TEMPLATE_NAME + ".config")
PACK = Path("Data/Games") / PACK_NAME
DB = Path("Data/flashpoint.sqlite")
NEIGHBOR = "a432bf56-066b-49e9-83a8-f550b19a215c"
PROFILE_NOTE = "qa-profile-note.txt"


class CheckFailed(Exception):
    """A message safe to display without exposing the source installation or user path."""


def require(condition, message):
    if not condition:
        raise CheckFailed(message)


def digest(path):
    with path.open("rb") as stream:
        return hashlib.file_digest(stream, "sha256").hexdigest()


def copy_input(source, destination, expected):
    require(source.is_file(), f"missing input: {source.name}")
    destination.parent.mkdir(parents=True, exist_ok=True)
    shutil.copyfile(source, destination)
    require(digest(destination) == expected, f"unexpected input hash: {source.name}")


def create_database(path, case):
    target_id = ROW_ID if case == "downloaded" else ROW_ID + 53
    other_id = ROW_ID if target_id != ROW_ID else ROW_ID + 1
    have_pack = case == "downloaded"
    original = dict(EXPECTED, id=target_id, presentOnDisk=int(have_pack), path=PACK_NAME if have_pack else "")
    if case == "unknown":
        original["launchCommand"] = "keep my existing custom launcher"
    decoy = dict(EXPECTED, id=other_id, gameId=NEIGHBOR, applicationPath="custom game loader", launchCommand="keep")
    previous = dict(EXPECTED, id=ROW_ID + 77, dateAdded="2018-01-01T00:00:00.000Z",
                    title="Other Data Pack", presentOnDisk=0, path="", applicationPath="previous loader")
    with sqlite3.connect(path) as db:
        db.executescript("""
            PRAGMA foreign_keys=ON;
            CREATE TABLE game(id TEXT PRIMARY KEY, title TEXT NOT NULL, activeDataId INTEGER,
              activeDataOnDisk BOOLEAN NOT NULL DEFAULT 0, activeGameConfigId INTEGER, activeGameConfigOwner TEXT,
              applicationPath TEXT, launchCommand TEXT);
            CREATE TABLE game_data(id INTEGER PRIMARY KEY AUTOINCREMENT, gameId TEXT NOT NULL REFERENCES game(id),
              title TEXT NOT NULL, dateAdded TEXT NOT NULL, sha256 TEXT NOT NULL, crc32 INTEGER NOT NULL,
              presentOnDisk BOOLEAN NOT NULL DEFAULT 0, path TEXT, size INTEGER NOT NULL, parameters TEXT,
              applicationPath TEXT, launchCommand TEXT, UNIQUE(gameId,dateAdded));
            CREATE TABLE user_note(k TEXT PRIMARY KEY, v TEXT);
            INSERT INTO user_note VALUES ('favorites', 'unchanged');
        """)
        # Flashpoint 14.0.3 can keep activeDataOnDisk=0 for an already present pack.
        db.executemany("INSERT INTO game VALUES (?,?,?,0,NULL,NULL,?,?)", [
            (GAME_ID, "The Quest for R2-D2", target_id, EXPECTED["applicationPath"], "base metadata"),
            (NEIGHBOR, "Other game", other_id, "custom game loader", "keep"),
        ])
        fields = ",".join(EXPECTED)
        values = ",".join(":" + key for key in EXPECTED)
        db.executemany(f"INSERT INTO game_data({fields}) VALUES({values})", [original, decoy, previous])
    return original


def snapshot(path):
    with sqlite3.connect(path.resolve().as_uri() + "?mode=ro", uri=True) as db:
        db.row_factory = sqlite3.Row
        return {name: [dict(row) for row in db.execute(f"SELECT * FROM {name} ORDER BY 1")]
                for name in ("game", "game_data", "user_note")}


def create_fixture(fp, source, case, browser):
    fp.mkdir()
    expected_files = {Path(browser["source_relative"]) / item["path"]: item["sha256"] for item in browser["files"]}
    expected_files.update({UNITY / name: sha for name, sha in RUNTIME.items()})
    expected_files[SOFTWARE / "FlashpointSecurePlayer.exe"] = SECURE_PLAYER_HASH
    version = source / "version.txt"
    require(version.read_text(encoding="utf-8-sig").strip() == "Flashpoint 14.0.3 Infinity - Kingfisher",
            "expected Flashpoint 14.0.3 Infinity")
    expected_files[Path("version.txt")] = digest(version)
    if case == "downloaded":
        expected_files[PACK] = PACK_HASH
    for relative, sha in expected_files.items():
        copy_input(source / relative, fp / relative, sha)
    (fp / PACK.parent).mkdir(parents=True, exist_ok=True)
    (fp / TEMPLATES).mkdir(parents=True)
    for relative, content in {
        Path("preferences.json"): '{"dataPacksFolderPath":"Data/Games","testNote":"keep"}',
        TEMPLATES / "other-game.config": "<other/>",
        PACK.parent / "other-game.zip": "Unrelated pack fixture",
        SOFTWARE / "fpnavigator-portable/User/fixture-only.txt": "Synthetic sentinel; no real user profile",
    }.items():
        path = fp / relative
        path.parent.mkdir(parents=True, exist_ok=True)
        path.write_text(content, encoding="utf-8")
        expected_files[relative] = digest(path)
    original = create_database(fp / DB, case)
    return original, expected_files


def verify_untouched(fp, expected_files):
    for relative, sha in expected_files.items():
        require((fp / relative).is_file() and digest(fp / relative) == sha, f"changed source or sentinel: {relative.name}")


def verify_install(fp, browser):
    expected = {item["path"]: item["sha256"] for item in browser["files"]}
    expected.update({"D3D9.dll": DLL_SHA256, "dgVoodoo.conf": CONFIG_SHA256})
    folder = fp / HOST / "Browser"
    for relative, sha in expected.items():
        require((folder / relative).is_file() and digest(folder / relative) == sha, f"invalid installed browser: {relative}")
    profile = fp / HOST / "Profile"
    prefs = (profile / "user.js").read_text(encoding="utf-8-sig")
    selected = dict(re.findall(r'user_pref\(\s*"([^"]+)"\s*,\s*([^;\n]+?)\s*\);', prefs))
    for key, value in {"network.proxy.type": 1, "network.proxy.http": "127.0.0.1",
                       "network.proxy.http_port": 22500, "browser.cache.disk.enable": False}.items():
        require(key in selected and json.loads(selected[key]) == value, f"invalid profile setting: {key}")
    xml = ET.parse(fp / TEMPLATE)
    item = xml.find(f".//template[@name='{TEMPLATE_NAME}']")
    require(item is not None, "invalid SecurePlayer template")
    mode = item.find("mode[@name='SOFTWARE']")
    command = mode.get("commandLine", "") if mode is not None else ""
    require(all(token in command for token in (f'"{folder / "flashpointnavigator.exe"}"', "-no-remote",
                                                f'-profile "{profile}"', '"%FP_URL%"')), "incorrect game-specific browser command")
    environment = {node.get("name"): node.get("value") for node in item.iter("environmentVariable")}
    require(environment.get("FP_UNITY_PATH") == str(fp / UNITY / "loader"), "wrong Unity plugin directory")
    require((fp / PACK).is_file() and digest(fp / PACK) == PACK_HASH, "expected original GameZIP")


def run_case(exe, source, job, case, browser, report):
    fp = job / case
    original, expected_files = create_fixture(fp, source, case, browser)
    before = snapshot(fp / DB)
    installed = {**before, "game_data": [dict(row) for row in before["game_data"]]}
    selected = next(row for row in installed["game_data"] if row["id"] == original["id"])
    selected.update(applicationPath=TARGET["applicationPath"], launchCommand=TARGET["launchCommand"],
                    presentOnDisk=1, path=PACK_NAME)
    report["local_pack_id"] = original["id"]
    report["calls"] = []

    def invoke(action, positive=True):
        logfile = job / f'{case}-{len(report["calls"]) + 1}-{action}.log'
        with logfile.open("xb") as output:
            process = subprocess.run([str(exe), "--" + action, str(fp)], cwd=job, stdin=subprocess.DEVNULL,
                                     stdout=output, stderr=subprocess.STDOUT, timeout=180, creationflags=subprocess.CREATE_NO_WINDOW)
        report["calls"].append({"action": action, "exit": process.returncode})
        require((process.returncode == 0) == positive, f"unexpected exit for {action}")
        verify_untouched(fp, expected_files)

    invoke("install", positive=case != "unknown")
    if case == "unknown":
        require(snapshot(fp / DB) == before, "unknown installation changed database")
        require(not any((fp / path).exists() for path in (HOST, TEMPLATE, PACK)), "unknown installation left active payload")
        report["rejected_without_changing_game"] = True
        return
    require(snapshot(fp / DB) == installed, "incorrect installed database or neighboring rows")
    verify_install(fp, browser)
    journal = fp / SOFTWARE / "QuestR2D2-install"
    runs = {path.name for path in journal.glob("run-*") if path.is_dir()}
    require((journal / "setup.json").is_file() and len(runs) == 1, "missing or ambiguous setup receipt")
    marker = fp / HOST / "Profile" / PROFILE_NOTE
    marker.write_text("test-only game profile changes", encoding="utf-8")
    marker_hash = digest(marker)
    template_hash = digest(fp / TEMPLATE)
    invoke("install")
    require(snapshot(fp / DB) == installed and digest(marker) == marker_hash, "repeated install reset game data")
    require({path.name for path in journal.glob("run-*") if path.is_dir()} == runs, "repeated install replaced its ownership receipt")
    require(digest(fp / TEMPLATE) == template_hash, "repeated install changed working template")
    verify_install(fp, browser)
    invoke("rollback")
    require(snapshot(fp / DB) == before, "rollback did not restore original database rows")
    require(not (fp / HOST).exists() and not (fp / TEMPLATE).exists(), "rollback left active host or template")
    archived = [path for path in (fp / SOFTWARE).rglob(PROFILE_NOTE) if path.is_file()]
    require(len(archived) == 1 and digest(archived[0]) == marker_hash, "rollback lost the test profile")
    if case == "downloaded":
        require((fp / PACK).is_file() and digest(fp / PACK) == PACK_HASH, "rollback moved a pre-existing game archive")
        pack_disposition = "pre-existing archive retained"
    else:
        require(not (fp / PACK).exists(), "setup-owned archive still active after rollback")
        archived_packs = [path for path in fp.rglob(PACK_NAME) if path.is_file()]
        require(len(archived_packs) == 1 and digest(archived_packs[0]) == PACK_HASH, "setup-owned archive not preserved in rollback")
        pack_disposition = "embedded archive installed, then archived"
    report.update(installed_bundle_verified=True, second_install_preserved_profile=True,
                  original_database_restored=True, unrelated_data_preserved=True,
                  archived_profile_verified=True, game_zip=pack_disposition)


def main(args):
    result = {"status": "failed", "cases": {}}
    try:
        require(os.name == "nt", "Windows is required")
        source = args.flashpoint.resolve(strict=True)
        executable = args.setup.resolve(strict=True)
        require(executable.is_file() and executable.suffix.lower() == ".exe", "expected packaged Setup.exe")
        workspace = args.workspace.resolve()
        require(not workspace.is_relative_to(source), "choose a workspace outside the source Flashpoint installation")
        workspace.mkdir(parents=True, exist_ok=True)
        job = Path(tempfile.mkdtemp(prefix="К Т-", dir=workspace))
        result.update(retained_directory=job.name, setup_sha256=digest(executable))
        browser = source_manifest()
        for case in ("pending", "downloaded", "unknown"):
            record = result["cases"][case] = {}
            run_case(executable, source, job, case, browser, record)
            record["status"] = "passed"
        result["status"] = "passed"
    except CheckFailed as error:
        result["error"] = str(error)
    except (OSError, sqlite3.Error, ValueError, ET.ParseError, subprocess.SubprocessError) as error:
        # Child output remains in the retained directory. Keep personal paths out of stdout.
        result["error"] = type(error).__name__
        if isinstance(error, OSError):
            result["errno"] = error.errno
    print(json.dumps(result, ensure_ascii=True, indent=2))
    return int(result["status"] != "passed")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("setup", type=Path, help="Packaged Windows Setup.exe")
    parser.add_argument("--flashpoint", type=Path, default=Path(r"D:\Flashpoint"), help="Read-only source of verified inputs")
    parser.add_argument("--workspace", type=Path, default=Path(tempfile.gettempdir()), help="Parent for a new, retained fixture folder")
    sys.exit(main(parser.parse_args()))
