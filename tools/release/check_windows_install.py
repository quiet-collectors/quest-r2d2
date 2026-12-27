"""Check the Windows Setup handlers and every extracted file on a fresh private fixture."""
import argparse
import json
from pathlib import Path
import subprocess

from build_installers import WIN_MANIFEST, digest


def check(setup, scratch):
    manifest = json.loads(WIN_MANIFEST.read_text(encoding="utf-8"))
    title = f"The Quest for R2-D2 ({manifest['build']})"
    scratch = scratch.resolve()
    scratch.mkdir(exist_ok=False)

    def install(parent, exit_code, expected):
        result = subprocess.run([str(setup.resolve()), "--install", str(parent)], capture_output=True,
                                text=True, errors="replace", timeout=180)
        message = (result.stdout + result.stderr).strip()
        if result.returncode != exit_code or expected not in message:
            raise ValueError((result.returncode, message))
        return message

    target = scratch / "Игра"
    target.mkdir()
    first = install(target, 0, title + " is ready.")
    repeat = install(target, 0, title + " is already installed.")
    product = target / "QuestForR2D2"
    files = {p.relative_to(product).as_posix(): p for p in product.rglob("*") if p.is_file()}
    if files.keys() != manifest["files"].keys():
        raise ValueError("Unexpected installed file set")
    for key, path in files.items():
        entry = manifest["files"][key]
        if digest(path) != entry["sha256"] or path.stat().st_size != entry["size"]:
            raise ValueError(key)
    other = scratch / "other"
    sentinel = other / "QuestForR2D2/QuestForR2D2.exe"
    sentinel.parent.mkdir(parents=True)
    sentinel.write_bytes(b"preserve me")
    install(other, 1, "a different copy")
    if sentinel.read_bytes() != b"preserve me":
        raise ValueError("Unexpected modification of other installation")
    return dict(title=title, file=setup.name, bytes=setup.stat().st_size, setup_sha256=digest(setup),
                embedded_zip_sha256=manifest["archive_sha256"], verified_files=len(files),
                ready=first, repeat=repeat, other_copy_preserved=True, unicode_path=True)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for key in ("setup", "scratch", "report"):
        parser.add_argument("--" + key, type=Path, required=True)
    args = parser.parse_args()
    report = check(args.setup, args.scratch)
    print(report)
    with args.report.open("x", encoding="utf-8", newline="\n") as stream:
        json.dump(report, stream, indent=2)
        stream.write("\n")
