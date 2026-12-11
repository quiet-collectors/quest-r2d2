"""Reproduce the two game assemblies' C# source and original type identities on Windows."""
import argparse
import base64
import hashlib
import json
import os
from pathlib import Path
import subprocess
import sys
import tempfile
import urllib.request
import zipfile

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[2]
sys.path.insert(0, str(ROOT / "tools/instrumentation"))
import legacy_bundle

PACKAGE_NAME = "ilspycmd.9.1.0.7988.nupkg"
PACKAGE_URL = "https://api.nuget.org/v3-flatcontainer/ilspycmd/9.1.0.7988/" + PACKAGE_NAME
PACKAGE_SHA512 = "Uq8QWnPLyhif4Qr3TzbUpwl2GHmwKpbJoIS6Q71wtF8cTyLZ6zJ4ZDlQQrlHzOzBvJ8MRQQbzvJzK+ePtBzkgQ=="
CECIL_SHA = "d2a23832aaa948ba9a01acc42b5726e34c5f995958f1b30d45c0e7c70b3a72d5"
ASSEMBLIES = {
    "CSharp": "65dd546e2f7b6c50818484b9e285c184a7223824dc5023949402a142c8ea196d",
    "UnityScript": "35925e2679d95728d5de3f4835195963ddcbd8e5a067a1c166bddb4236feee58",
}


def sha(data):
    return hashlib.sha256(data).hexdigest()


def json_file(path, data):
    path.write_text(json.dumps(data, indent=2, ensure_ascii=False) + "\n", encoding="utf-8", newline="\n")


def prepare_references(refs):
    inputs = json.loads((ROOT / "manifests/original-inputs.json").read_text(encoding="utf-8"))["inputs"]
    game, runtime = [ROOT / i["path"] for i in inputs[:2]]
    for path, entry in zip((game, runtime), inputs):
        if sha(path.read_bytes()) != entry["sha256"]:
            raise ValueError(f"Original archive hash mismatch: {path.name}")
    game_bytes = legacy_bundle.read(game)
    if sha(game_bytes) != legacy_bundle.SOURCE_SHA:
        raise ValueError("Original .unity3d hash mismatch")
    _, container, entries, _, _ = legacy_bundle.unpack(game_bytes)
    refs.mkdir()
    provenance = {}
    for member in entries:
        name = member["name"]
        if not name.endswith(".dll"):
            continue
        if Path(name).name != name:
            raise ValueError("Unexpected nested assembly name")
        offset = member["offset"]
        data = container[offset:offset + member["size"]]
        (refs / name).write_bytes(data)
        provenance[name] = {"origin": name, "container": "game", "sha256": sha(data)}
    with zipfile.ZipFile(runtime) as archive:
        for area, files in [("mono", ["mscorlib.dll"]), ("player", ["Boo.Lang.dll", "UnityEngine.dll", "UnityScript.Lang.dll"])]:
            for name in files:
                member = f"UnityWebPlayer/Unity3d2.x/{area}/2.x.x/Data/lib/{name}"
                data = archive.read(member)
                (refs / name).write_bytes(data)
                provenance[name] = {"origin": member, "container": "runtime", "sha256": sha(data)}
    return provenance


def prepare_tools(package, work):
    if not package.exists():
        package.parent.mkdir(parents=True, exist_ok=True)
        with urllib.request.urlopen(PACKAGE_URL, timeout=60) as response:
            payload = response.read()
        if base64.b64encode(hashlib.sha512(payload).digest()).decode() != PACKAGE_SHA512:
            raise ValueError("Downloaded ILSpy package differs from the NuGet catalog digest")
        package.write_bytes(payload)
    if base64.b64encode(hashlib.sha512(package.read_bytes()).digest()).decode() != PACKAGE_SHA512:
        raise ValueError("Local ILSpy package differs from the pinned release")
    cli = work / "ilspy"
    cli.mkdir()
    prefix = "tools/net8.0/any/"
    with zipfile.ZipFile(package) as archive:
        for member in archive.namelist():
            if member.startswith(prefix) and "/" not in member[len(prefix):] and not member.endswith("/"):
                (cli / member[len(prefix):]).write_bytes(archive.read(member))
    cecil = ROOT / "tools/instrumentation/vendor/mono.cecil.0.11.6.nupkg"
    if sha(cecil.read_bytes()) != CECIL_SHA:
        raise ValueError("Unexpected Mono.Cecil")
    with zipfile.ZipFile(cecil) as archive:
        (work / "Mono.Cecil.dll").write_bytes(archive.read("lib/net40/Mono.Cecil.dll"))
    csc = Path(os.environ["SystemRoot"]) / "Microsoft.NET/Framework64/v4.0.30319/csc.exe"
    indexer = work / "ReadGameMetadata.exe"
    subprocess.run([str(csc), "/nologo", "/out:" + str(indexer), "/reference:System.Web.Extensions.dll",
                    "/reference:" + str(work / "Mono.Cecil.dll"), str(HERE / "ReadGameMetadata.cs")], check=True)
    return cli / "ilspycmd.dll", indexer


def recover(package, out, work):
    refs = work / "refs"
    provenance = prepare_references(refs)
    cli, indexer = prepare_tools(package, work)
    manifest = {"bundle_sha256": legacy_bundle.SOURCE_SHA, "decompiler": "ilspycmd 9.1.0.7988",
                "nuget_package_sha512_base64": PACKAGE_SHA512, "language_version": "CSharp7_3",
                "references": dict(sorted(provenance.items())), "assemblies": {}}
    for family, expected in ASSEMBLIES.items():
        name = "Assembly - " + family + ".dll"
        if provenance[name]["sha256"] != expected:
            raise ValueError("Unexpected original game assembly: " + name)
        project = work / family
        subprocess.run(["dotnet", str(cli), "--disable-updatecheck", "-lv", "CSharp7_3", "-p", "-r",
                        str(refs), "-o", str(project), str(refs / name)], check=True)
        index = work / (family + ".json")
        subprocess.run([str(indexer), str(refs / name), str(index)], check=True)
        info = json.loads(index.read_text(encoding="utf-8"))
        source_hashes = {}
        for source in sorted(project.rglob("*.cs")):
            relative = source.relative_to(project)
            normalized = source.read_text(encoding="utf-8-sig").replace("\r\n", "\n")
            destination = out / family / relative
            destination.parent.mkdir(parents=True, exist_ok=True)
            destination.write_text(normalized, encoding="utf-8", newline="\n")
            source_hashes[relative.as_posix()] = sha(normalized.encode("utf-8"))
        top_level = {item["source_type"] for item in info["types"]}
        for item in info["types"]:
            # ILSpy inlines compiler-emitted static array data into its owning methods.
            if item["source_type"] == "<PrivateImplementationDetails>":
                item["source_file"] = None
                continue
            file_name = item["source_type"].split("`", 1)[0] + ".cs"
            if file_name not in source_hashes:
                raise ValueError("Missing original top-level type source: " + item["source_type"])
            item["source_file"] = file_name
        info["source_sha256_lf"] = source_hashes
        json_file(out / (family + ".identity.json"), info)
        manifest["assemblies"][family] = {
            "input": name, "sha256": expected, "assembly_identity": info["assembly"], "mvid": info["mvid"],
            "top_level_types": len(top_level), "type_definitions_including_nested": len(info["types"]),
            "method_definitions": sum(t["methods"] for t in info["types"]),
            "source_files_including_assembly_metadata": len(source_hashes),
        }
    json_file(out / "manifest.json", manifest)
    return manifest


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--out", type=Path, default=ROOT / "work/recovered-script-check")
    parser.add_argument("--package", type=Path, default=ROOT / "work/recovery-tools" / PACKAGE_NAME)
    args = parser.parse_args()
    out = args.out.resolve()
    if out.exists():
        parser.error("Choose a fresh output directory to preserve previous results")
    out.parent.mkdir(parents=True, exist_ok=True)
    scratch = ROOT / "work"
    scratch.mkdir(exist_ok=True)
    with tempfile.TemporaryDirectory(dir=scratch) as temp:
        work = Path(temp)
        stage = work / "sources"
        stage.mkdir()
        manifest = recover(args.package.resolve(), stage, work)
        stage.rename(out)
    print(json.dumps(manifest["assemblies"], indent=2))


if __name__ == "__main__":
    main()
