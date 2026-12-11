"""Archive the editable Unity project and verify every file against the checkout."""
import argparse
import hashlib
from pathlib import Path
from zipfile import ZIP_DEFLATED, ZipFile


def package(project, destination):
    project = project.resolve()
    roots = ("Assets", "Packages", "ProjectSettings")
    scenes = sorted((project / "Assets/Recovered/Scenes").rglob("*.unity"))
    if len(scenes) != 27 or sum(p.name == "PreloaderFullGame.unity" for p in scenes) != 1:
        raise ValueError("Incomplete recovered scene tree")
    for required in ("ProjectSettings/EditorBuildSettings.asset", "ProjectSettings/ProjectVersion.txt",
                     "Packages/manifest.json", "Assets/Quest/Persistence/CampaignProfileStore.cs",
                     "Assets/Quest/Editor/QuestWindowsBuild.cs"):
        if not (project / required).is_file():
            raise FileNotFoundError(required)
    members = sorted(path for root in roots for path in (project / root).rglob("*") if path.is_file())
    destination.parent.mkdir(parents=True, exist_ok=True)
    sums = {}
    with ZipFile(destination, "x", compression=ZIP_DEFLATED, compresslevel=5) as archive:
        for path in members:
            name = "QuestForR2D2/" + path.relative_to(project).as_posix()
            data = path.read_bytes()
            archive.writestr(name, data)
            sums[name] = hashlib.sha256(data).digest()
    with ZipFile(destination) as archive:
        if set(archive.namelist()) != sums.keys() or len(archive.infolist()) != len(sums):
            raise ValueError("Incomplete archive member list")
        for name, expected in sums.items():
            if hashlib.sha256(archive.read(name)).digest() != expected:
                raise ValueError(f"Archive differs from checkout: {name}")
    print(f"Verified {len(members)} files and {len(scenes)} scenes.")
    with destination.open("rb") as stream:
        print(f"SHA-256 {hashlib.file_digest(stream, 'sha256').hexdigest()}")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("project", type=Path)
    parser.add_argument("destination", type=Path)
    args = parser.parse_args()
    package(args.project, args.destination)
