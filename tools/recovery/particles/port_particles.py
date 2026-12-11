"""Restore the three legacy particle components on each original owning object."""
import argparse
import itertools
import json
import re
from pathlib import Path


SCRIPT = "7728253af35d4cb2a2aaf8e9ac21013a"
HEADER = re.compile(r"^--- !u!(\d+) &(-?\d+)(?: stripped)?$", re.M)


def scalar(value):
    if isinstance(value, dict):
        return "{" + ", ".join(f"{key}: {scalar(number)}" for key, number in value.items()) + "}"
    if isinstance(value, bool):
        return str(int(value))
    return format(value, ".9g")


def component(owner, emitter, animator, renderer):
    e, a, r = (item["data"] for item in (emitter, animator, renderer))
    fields = {key: e[key] for key in (
        "minSize", "maxSize", "minEnergy", "maxEnergy", "minEmission", "maxEmission",
        "emitterVelocityScale", "worldVelocity", "localVelocity", "tangentVelocity")}
    fields.update(emitting=e["m_Emit"], oneShot=e["m_OneShot"], worldSpace=e["Simulate in Worldspace?"],
                  ellipsoid=e["m_Ellipsoid"], minRange=e["m_MinEmitterRange"], randomVelocity=e["rndVelocity"],
                  animateColor=a["Does Animate Color?"], sizeGrow=a["sizeGrow"], damping=a["damping"],
                  force=a["force"], randomForce=a["rndForce"], rendererEnabled=r["m_Enabled"],
                  sorted=r["m_StretchParticles"] == 2, maxParticleSize=r["m_MaxParticleSize"])
    if r["m_StretchParticles"] not in (0, 2) or a["autodestruct"] or a["stopSimulation"]:
        raise ValueError(f"Unported mode on {emitter['go_name']}")
    material, = renderer["resolved_refs"]["materials"]
    lines = [
        f"--- !u!114 &{emitter['id']}", "MonoBehaviour:",
        f"  m_GameObject: {{fileID: {owner}}}", "  m_Enabled: 1", "  m_EditorHideFlags: 0",
        f"  m_Script: {{fileID: 11500000, guid: {SCRIPT}, type: 3}}",
        "  m_Name:", "  m_EditorClassIdentifier:",
        *(f"  {name}: {scalar(value)}" for name, value in fields.items()), "  colors:"]
    for i in range(5):
        rgba = a[f"colorAnimation[{i}]"]["rgba"]
        color = {key: ((rgba >> (index * 8)) & 255) / 255
                 for index, key in enumerate("rgba")}
        lines.append("  - " + scalar(color))
    lines.append(f"  particleMaterial: {{fileID: 2100000, guid: {material['guid']}, type: 2}}")
    return "\n".join(lines) + "\n"


def edit_file(path, groups, links):
    original = path.read_bytes()
    newline = "\r\n" if b"\r\n" in original else "\n"
    source = original.decode("utf-8").replace("\r\n", "\n")
    matches = list(HEADER.finditer(source))
    preamble = source[:matches[0].start()]
    docs = {int(match[2]): source[match.start():following]
            for match, following in zip(matches, [m.start() for m in matches[1:]] + [len(source)])}
    if len(docs) != len(matches):
        raise ValueError(f"Duplicate object IDs in {path}")
    for group in groups:
        a, e, r = (group[key] for key in (12, 15, 26))
        owner = e["go_id"]
        if path.suffix == ".prefab":
            root, = re.findall(r"^  m_RootGameObject: \{fileID: (\d+)\}$", source, re.M)
            owner = int(root)
        go = docs[owner]
        if not go.startswith(f"--- !u!1 &{owner}\n") or f"  m_Name: {e['go_name']}\n" not in go:
            raise ValueError(f"Owner mismatch: {e['go_name']} in {path}")
        fid = e["id"]
        body = component(owner, e, a, r)
        if fid in docs and docs[fid] != body:
            raise ValueError(f"Object ID collision: {fid} in {path}")
        link = f"  - component: {{fileID: {fid}}}\n"
        if link not in go:
            if go.count("  m_Component:\n") != 1:
                raise ValueError(f"Missing component list on {owner}")
            docs[owner] = go.replace("  m_Component:\n", "  m_Component:\n" + link)
        docs[fid] = body
    for entry in links:
        field, target, ident = entry["field"], entry["target"]["id"], entry["component_id"]
        if target not in docs or f"guid: {SCRIPT}," not in docs[target]:
            raise ValueError(f"Invalid {field} target {target} in {path}")
        replacement = f"  {field}: {{fileID: {target}}}"
        if replacement + "\n" in docs[ident]:
            continue
        pattern = rf"^  {re.escape(field)}: {{fileID: 0, guid: 0000000deadbeef15deadf00d0000000, type: 3}}$"
        docs[ident], count = re.subn(pattern, replacement, docs[ident], flags=re.M)
        if count != 1:
            raise ValueError(f"Expected original missing reference for {field} in {path}")
    updated = (preamble + "".join(docs.values())).replace("\n", newline).encode("utf-8")
    if updated != original:
        path.write_bytes(updated)


def apply(assets, manifest):
    source = json.loads(Path(manifest).read_text(encoding="utf-8"))
    entries = sorted(source["particles"], key=lambda x: (x["file"], x["go_id"]))
    paths = {}
    count = 0
    for _, records in itertools.groupby(entries, lambda x: (x["file"], x["go_id"])):
        group = {r["class"]: r for r in records}
        e = group[15]
        path = assets / (e["scene"] or f"PrefabInstance/{e['go_name']}.prefab")
        paths.setdefault(path, []).append(group)
        count += 1
    for path, groups in paths.items():
        links = [entry for entry in source["script_fields"] if path == assets / entry["scene"]]
        edit_file(path, groups, links)
    return {"emitters": count, "files": len(paths), "script_links": len(source["script_fields"])}


if __name__ == "__main__":
    root = Path(__file__).resolve().parents[3]
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--assets", type=Path, default=root / "unity-project/Assets/Recovered")
    parser.add_argument("--manifest", type=Path, default=root / "manifests/recovery/legacy-particles.json")
    args = parser.parse_args()
    print(json.dumps(apply(args.assets, args.manifest)))
