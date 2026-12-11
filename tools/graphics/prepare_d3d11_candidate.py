"""Prepare a game-scoped dgVoodoo D3D11 candidate; never modifies Flashpoint."""

import argparse
import hashlib
import json
from pathlib import Path
import struct
import zipfile

ROOT = Path(__file__).resolve().parents[2]
ARCHIVE_SHA256 = "9afa493396feec7108f42a2d97661eef96bbaac5addf0dfb5cfbc3001cd76a0a"
DLL_SHA256 = "060cb161eb7a0c608a520185f0b334db325ad71d69016bc26060c9d5b9651f7d"
ORIGINAL_CONFIG_SHA256 = "45cc0eb8e6ed4f067aca1b2e4ac1268dfbd164bbbd06d264c53e8a60642c4dbf"
CONFIG_SHA256 = "0475551fd3dea34ace41bf445e116241fba471ee27b0f703ab13bf4b97a1f617"


def sha256(data):
    return hashlib.sha256(data).hexdigest()


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--archive", type=Path, default=ROOT / "tools/graphics/vendor/dgVoodoo2_87_6.zip")
    parser.add_argument("--output", type=Path, default=ROOT / "work/graphics/d3d11-candidate")
    args = parser.parse_args()
    if sha256(args.archive.read_bytes()) != ARCHIVE_SHA256:
        raise ValueError("Original dgVoodoo archive hash mismatch")
    with zipfile.ZipFile(args.archive) as archive:
        if archive.testzip() is not None:
            raise ValueError("Archive CRC failure")
        dll = archive.read("MS/x86/D3D9.dll")
        config = archive.read("dgVoodoo.conf")
    if sha256(dll) != DLL_SHA256 or sha256(config) != ORIGINAL_CONFIG_SHA256:
        raise ValueError("Original member hash mismatch")
    pe_offset = struct.unpack_from("<I", dll, 0x3C)[0]
    if struct.unpack_from("<H", dll, pe_offset + 4)[0] != 0x14C:
        raise ValueError("Expected x86 PE DLL")
    old = b"OutputAPI                            = bestavailable"
    new = b"OutputAPI                            = d3d11_fl11_0"
    if config.count(old) != 1:
        raise ValueError("Expected exactly one original OutputAPI setting")
    config = config.replace(old, new)
    if sha256(config) != CONFIG_SHA256:
        raise ValueError("Candidate configuration hash mismatch")
    targets = {"D3D9.dll": dll, "dgVoodoo.conf": config}
    for name, data in targets.items():
        target = args.output / name
        if target.exists() and target.read_bytes() != data:
            raise ValueError(f"Refusing unknown existing output: {target}")
    args.output.mkdir(parents=True, exist_ok=True)
    for name, data in targets.items():
        target = args.output / name
        if not target.exists():
            with target.open("xb") as stream:
                stream.write(data)
    print(json.dumps({
        "status": "PREPARED CANDIDATE; NOT INSTALLED OR VERIFIED IN GAME",
        "output": str(args.output.resolve()),
        "files": [{"name": name, "size_bytes": len(data), "sha256": sha256(data)}
                  for name, data in targets.items()],
    }, indent=2))


if __name__ == "__main__":
    main()
