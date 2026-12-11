"""Install or roll back the fixed Quest Web Player route on Flashpoint 14.0.3 Infinity."""
import contextlib
import ctypes
from ctypes import wintypes
import errno
from hashlib import sha256
import io
import json
import os
from pathlib import Path
import re
import shutil
import sys
import uuid

# Embedded CPython's ._pth can omit the entry script's directory.
sys.path.insert(0, str(Path(__file__).resolve().parent))
import manage_game_launch as launch
import manage_persistent_install as host


@contextlib.contextmanager
def exclusive_setup(root):
    kernel = ctypes.WinDLL("kernel32", use_last_error=True)
    kernel.CreateMutexW.argtypes = [ctypes.c_void_p, wintypes.BOOL, wintypes.LPCWSTR]
    kernel.CreateMutexW.restype = wintypes.HANDLE
    kernel.WaitForSingleObject.argtypes = [wintypes.HANDLE, wintypes.DWORD]
    kernel.ReleaseMutex.argtypes = kernel.CloseHandle.argtypes = [wintypes.HANDLE]
    key = sha256(os.path.normcase(str(root)).encode()).hexdigest()
    handle = kernel.CreateMutexW(None, False, "Local\\QuestR2D2-FPSetup-" + key)
    if not handle:
        raise ctypes.WinError(ctypes.get_last_error())
    locked = False
    try:
        locked = kernel.WaitForSingleObject(handle, 0) in (0, 0x80)
        if not locked:
            raise RuntimeError("Another Quest setup is using this Flashpoint folder. Wait for it to finish.")
        yield
    finally:
        if locked:
            kernel.ReleaseMutex(handle)
        kernel.CloseHandle(handle)


class Installation:
    def __init__(self, root):
        if not root.is_absolute():
            raise ValueError("Choose the absolute path to the Flashpoint installation folder.")
        launch.reject_reparse(root)
        self.root = root.resolve(strict=True)
        self.state = host.checked_child(self.root / "FPSoftware/QuestR2D2-install", self.root)
        self.journal = self.state / "setup.json"
        self.pack = host.checked_child(self.root / "Data/Games" / host.PACK_NAME, self.root)
        self.destination = host.checked_child(self.root / "FPSoftware/QuestR2D2", self.root)
        self.template = host.checked_child(self.root / "FPSoftware/FlashpointSecurePlayerConfigs" /
                                           (host.TEMPLATE_NAME + ".config"), self.root)

    def record(self):
        if not self.state.exists():
            return None
        launch.reject_reparse(self.journal)
        if not self.journal.is_file():
            raise RuntimeError("An existing QuestR2D2-install folder has no setup receipt. Preserve it and choose the correct installation.")
        data = json.loads(self.journal.read_text(encoding="utf-8-sig"))
        if (data.get("schema") != 1 or data.get("game") != host.GAME_ID or data.get("root") != str(self.root)
                or not re.fullmatch(r"run-[0-9a-f]{32}", data.get("run", ""))
                or data.get("status") not in {"installing", "installed", "rolling_back", "rolled_back"}
                or data.get("pack") not in {"existing", "absent", "staged", "added", "archived"}):
            raise ValueError("The setup receipt does not identify this Flashpoint installation.")
        return data

    def run_dir(self, data):
        return host.checked_child(self.state / data["run"], self.state)

    def host_action(self, mode, data):
        receipt = self.run_dir(data) / "installation.json"
        launch.reject_reparse(receipt)
        launch.reject_reparse(receipt.with_name("game-launch-row.json"))
        # The legacy CLI prints the detailed row and check report. The GUI
        # exposes a short success/error and retains precise journals on disk.
        with contextlib.redirect_stdout(io.StringIO()):
            host.main(["--mode", mode, "--flashpoint-root", str(self.root), "--receipt", str(receipt)])

    def environment(self):
        version = self.root / "version.txt"
        if not version.is_file() or version.read_text(encoding="utf-8-sig").strip().split(" - ")[0] != "Flashpoint 14.0.3 Infinity":
            raise ValueError("Choose a Flashpoint 14.0.3 Infinity installation folder.")
        if not self.template.parent.is_dir():
            raise ValueError("Open Flashpoint Manager and install Unity support (including SecurePlayer and FPNavigator), then retry.")
        if self.pack.parent.exists() and not self.pack.parent.is_dir():
            raise ValueError("The expected Data/Games location is occupied by a file. It was preserved.")
        prefs = self.root / "preferences.json"
        if prefs.exists():
            configured = json.loads(prefs.read_text(encoding="utf-8-sig")).get("dataPacksFolderPath", "Data/Games")
            if not isinstance(configured, str) or (self.root / configured).resolve() != self.pack.parent:
                raise ValueError("This installer supports Flashpoint's standard Data/Games directory. The configured folder is different.")
        services = self.root / "Data/services.json"
        if services.is_file():
            config = json.loads(services.read_text(encoding="utf-8-sig"))
            for daemon in config.get("daemon", []):
                if Path(daemon.get("filename", "")).name.lower() != "flashpoint game server.exe":
                    continue
                arguments = " ".join(daemon.get("arguments", []))
                ports = re.findall(r'(?i)(?:^|\s)--?proxyport(?:\s*[:=]\s*|\s+)["\']?([^\s"\']+)', arguments)
                if any(port != "22500" for port in ports):
                    raise ValueError("The Flashpoint Game Server proxy is configured for a different port. This fix requires loopback port 22500.")

    def preflight(self):
        if self.destination.exists() or self.template.exists():
            raise ValueError("A Quest host or template already exists without this setup's active receipt. Keep it and use its original installer.")
        launch.run("plan", self.root, self.state / ("preflight-" + uuid.uuid4().hex + ".json"))
        if self.pack.exists() and (not self.pack.is_file() or host.sha(self.pack) != host.PACK_HASH):
            raise ValueError("The Quest GameZIP in Data/Games differs from the original. It was preserved.")
        source_pack = host.ROOT / "legacy/originals" / host.PACK_NAME
        if not self.pack.exists() and (not source_pack.is_file() or host.sha(source_pack) != host.PACK_HASH):
            raise ValueError("The original GameZIP is missing or damaged inside the installer.")
        try:
            host.verify_inputs(self.root, host.PERSISTENT_CANDIDATE_DIR, host.source_manifest(), require_pack=False)
        except ValueError as error:
            if "browser input" in str(error) or "SecurePlayer executable" in str(error) or "Unity runtime" in str(error):
                raise ValueError("Open Flashpoint Manager and install or repair Unity support (including FPNavigator and SecurePlayer), then retry. " +
                                 str(error)) from error
            raise
        return source_pack

    def install(self, data):
        self.environment()
        if data and data["status"] == "installed":
            self.host_action("check", data)
            return "The Quest for R2-D2 fix is already installed and verified."
        if data and data["status"] != "rolled_back":
            self.rollback(data)
        source_pack = self.preflight()
        if data is None:
            self.state.mkdir()
        run = "run-" + uuid.uuid4().hex
        data = {"schema": 1, "game": host.GAME_ID, "root": str(self.root), "run": run,
                "status": "installing", "pack": "existing" if self.pack.exists() else "absent", "created_games_dir": False}
        launch.write_json(self.journal, data)
        directory = self.run_dir(data)
        directory.mkdir()
        try:
            if not self.pack.parent.exists():
                self.pack.parent.mkdir()
                data["created_games_dir"] = True
                launch.write_json(self.journal, data)
            if data["pack"] == "absent":
                staged = directory / "original-game.staged"
                with source_pack.open("rb") as source, staged.open("xb") as target:
                    shutil.copyfileobj(source, target)
                    target.flush()
                    os.fsync(target.fileno())
                if host.sha(staged) != host.PACK_HASH:
                    raise ValueError("GameZIP verification failed during copying.")
                data["pack"] = "staged"
                launch.write_json(self.journal, data)
                # Windows rename is atomic and refuses an existing destination.
                staged.rename(self.pack)
                data["pack"] = "added"
                launch.write_json(self.journal, data)
            self.host_action("install", data)
            data["status"] = "installed"
            launch.write_json(self.journal, data)
        except Exception as error:
            try:
                self.rollback(data)
            except Exception as recovery_error:
                raise RuntimeError(f"{error} Recovery needs attention: {recovery_error}. Close Flashpoint and run Restore again.") from error
            raise
        return "Installed and verified. Open Flashpoint and play LEGO Star Wars: The Quest for R2-D2."

    def rollback(self, data):
        if not data:
            if self.destination.exists() or self.template.exists():
                raise ValueError("The existing Quest host is owned by a different installation. Use its original rollback.")
            return "This setup has no installation to roll back."
        if data["status"] == "rolled_back":
            return "This setup has already been rolled back."
        directory = self.run_dir(data)
        staged = directory / "original-game.staged"
        archive = directory / host.PACK_NAME
        for path in (staged, archive, directory / "installation.json"):
            launch.reject_reparse(path)
        # A completed rename consumes the staging file. A file that appeared
        # independently while staging remains present never belongs to us.
        owns_pack = data["pack"] == "added" or (data["pack"] == "staged" and not staged.exists())
        if owns_pack and self.pack.exists() and (archive.exists() or host.sha(self.pack) != host.PACK_HASH):
            raise ValueError("The installed GameZIP or its archive changed. Preserve the files and inspect the setup receipt.")
        data["status"] = "rolling_back"
        launch.write_json(self.journal, data)
        if (directory / "installation.json").exists():
            self.host_action("rollback", data)
        if owns_pack and self.pack.exists():
            self.pack.rename(archive)
        if owns_pack:
            data["pack"] = "archived"
        if data.get("created_games_dir") and self.pack.parent.is_dir():
            # Remove only the originally absent, still empty shared directory.
            # Windows rmdir preserves it if other games have arrived meanwhile.
            try:
                self.pack.parent.rmdir()
            except OSError as error:
                if error.errno not in (errno.ENOTEMPTY, errno.EEXIST):
                    raise
        data["status"] = "rolled_back"
        launch.write_json(self.journal, data)
        launch.write_json(directory / "completed-rollback.json", data)
        return "Original launch settings restored. The previous Quest profile and owned files were archived."


def main(argv):
    if len(argv) != 2 or argv[0] not in {"install", "rollback"}:
        raise ValueError("Expected install or rollback followed by the absolute Flashpoint folder.")
    if os.name != "nt":
        raise ValueError("This installer requires Windows.")
    state = Installation(Path(argv[1]))
    with exclusive_setup(state.root):
        launch.assert_closed(state.root)
        record = state.record()
        return state.install(record) if argv[0] == "install" else state.rollback(record)


if __name__ == "__main__":
    try:
        print(main(sys.argv[1:]))
    except Exception as error:
        message = str(error)
        if message.startswith("Close Flashpoint and its game hosts first:"):
            message = "Close Flashpoint and all of its games, then try again."
        print("Quest setup: " + message, file=sys.stderr)
        sys.exit(1)
