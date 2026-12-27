"""Build two offline Windows setup executables from the verified release inputs."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import re
import subprocess
import sys
import tempfile
from zipfile import ZipFile, ZipInfo, ZIP_DEFLATED


ROOT = Path(__file__).resolve().parents[2]
HERE = Path(__file__).resolve().parent
WIN_ZIP = ROOT / "releases/windows/QuestForR2D2-Windows-x64.zip"
WIN_MANIFEST = ROOT / "evidence/2026-12-27/windows-021/distribution.json"
GAME = "d66ca361-8381-2257-70e7-1157e1ef6bd2-1711285296243.zip"
PYTHON_SHA = "f6cca216a359be84797cabb54149ce5e062afb16cc7567eb7fc51cacb2d86b65"
GAME_SHA = "a1e36ee241918a9fd69095d0dedfc250e2d06377ef00cb21973372e79146e0d6"
COMPILER = Path(os.environ["SystemRoot"]) / "Microsoft.NET/Framework64/v4.0.30319/csc.exe"


def digest(path):
    with path.open("rb") as stream:
        return hashlib.file_digest(stream, "sha256").hexdigest()


def require(path, expected):
    if digest(path) != expected:
        raise ValueError(f"Unexpected SHA-256 for {path.name}. Check the input and Git LFS.")


def flashpoint_bundle(runtime, output):
    require(runtime, PYTHON_SHA)
    require(ROOT / "legacy/originals" / GAME, GAME_SHA)
    subprocess.run([sys.executable, ROOT / "tools/graphics/prepare_d3d11_candidate.py"],
                   check=True, stdout=subprocess.DEVNULL)
    files = [
        "tools/graphics/flashpoint_setup.py",
        "tools/graphics/manage_game_launch.py",
        "tools/graphics/manage_persistent_install.py",
        "tools/graphics/prepare_d3d11_candidate.py",
        "tools/graphics/browser-source.manifest.json",
        "tools/environment/prepare_graphics_host.py",
        "work/graphics/d3d11-game/D3D9.dll",
        "work/graphics/d3d11-game/dgVoodoo.conf",
        "legacy/originals/" + GAME,
    ]
    with ZipFile(runtime) as python, ZipFile(output, "w") as archive:
        for name in python.namelist():
            archive.writestr(ZipInfo("runtime/" + name), python.read(name), ZIP_DEFLATED)
        for name in files:
            archive.writestr(ZipInfo(name), (ROOT / name).read_bytes(), ZIP_DEFLATED)


def build(edition, payload, output, staging):
    title = "The Quest for R2-D2"
    file_version = "14.0.0.0"
    if edition == "Windows":
        manifest = json.loads(WIN_MANIFEST.read_text(encoding="utf-8"))
        require(payload, manifest["archive_sha256"])
        version = re.fullmatch(r"ver\. (0\.[1-9][0-9]*)", manifest["build"])
        if not version:
            raise ValueError("Expected a Windows release label such as ver. 0.21")
        title += f" ({manifest['build']})"
        file_version = version[1] + ".0.0"
    with ZipFile(payload) as archive:
        if edition == "Windows" and any(
                name.replace("\\", "/").casefold().startswith("questforr2d2/saves/")
                for name in archive.namelist()):
            raise ValueError("A Windows installer must never contain a player's Saves folder")
        if archive.testzip() is not None:
            raise ValueError("Corrupt payload")
    destination = output / f"QuestForR2D2-{edition}-Setup.exe"
    source = staging / "SetupData.cs"
    source.write_text(f"""using System.Reflection;
[assembly: AssemblyTitle("{title} Setup")]
[assembly: AssemblyProduct("{title}")]
[assembly: AssemblyVersion("{file_version}")]
internal static class SetupData
{{
    internal const string Title = "{title}";
    internal const string Sha256 = "{digest(payload).upper()}";
}}
""", encoding="ascii")
    generated = staging / destination.name
    subprocess.run([
        COMPILER, "/nologo", "/target:winexe", "/platform:x64", "/optimize+", "/codepage:65001",
        "/r:System.IO.Compression.dll", "/r:System.IO.Compression.FileSystem.dll",
        f"/resource:{payload},{edition}.zip", f"/out:{generated}", HERE / "Setup.cs", source
    ], check=True)
    generated.replace(destination)
    print(f"{digest(destination)}  {destination.name}")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--python-zip", type=Path, required=True)
    parser.add_argument("--output", type=Path, required=True)
    parser.add_argument("--edition", choices=["Windows", "Flashpoint"])
    args = parser.parse_args()
    output = args.output.resolve()
    output.mkdir(parents=True, exist_ok=True)
    with tempfile.TemporaryDirectory(dir=output) as temp:
        staging = Path(temp)
        if args.edition in (None, "Windows"):
            build("Windows", WIN_ZIP, output, staging)
        if args.edition in (None, "Flashpoint"):
            payload = staging / "Flashpoint.zip"
            flashpoint_bundle(args.python_zip, payload)
            build("Flashpoint", payload, output, staging)


if __name__ == "__main__":
    main()
