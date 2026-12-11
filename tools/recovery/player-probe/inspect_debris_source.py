"""Describe the exact effect prefab and its authored curves in the original game ZIP."""
import argparse
import hashlib
import json
from pathlib import Path
import re
import sys

sys.path.insert(0, str(Path(__file__).resolve().parents[1] / "assets"))
from native_records import SerializedFile, asset_guid, legacy_bundle, resolve


def inspect(game, recovered):
    packed = legacy_bundle.read(game)
    if hashlib.sha256(packed).hexdigest() != legacy_bundle.SOURCE_SHA:
        raise ValueError("Unexpected game bundle")
    _, payload, members, _, _ = legacy_bundle.unpack(packed)
    name = "sharedassets2.assets"
    member = next(row for row in members if row["name"].lower() == name)
    source = SerializedFile(payload[member["offset"]:member["offset"] + member["size"]])
    animation = source.object(307)
    owner = source.object(animation["m_GameObject"]["m_PathID"])
    ptr = animation["m_Animation"]
    if owner["m_Name"] != "explosion_generic" or ptr != {"m_FileID": 0, "m_PathID": 175}:
        raise ValueError("Unexpected effect or default animation")
    clip = source.object(ptr["m_PathID"])
    prefab = recovered / "PrefabInstance/explosion_generic.prefab"
    docs = re.findall(r"^--- !u!(\d+) &(\d+)\n(.*?)(?=^--- |\Z)", prefab.read_text(encoding="utf-8-sig"), re.M | re.S)
    owner_ids = {re.search(r"^  m_Name: (.+)$", body, re.M)[1]: key for kind, key, body in docs if kind == "1"}
    root_transform = source.object(next(row["second"]["m_PathID"] for row in owner["m_Component"] if row["first"] == 4))
    meshes = []
    for child in root_transform["m_Children"]:
        transform = source.object(child["m_PathID"])
        go = source.object(transform["m_GameObject"]["m_PathID"])
        child_name = go["m_Name"]
        if not child_name.startswith("Brick"):
            continue
        comps = {row["first"]: source.object(row["second"]["m_PathID"]) for row in go["m_Component"]}
        mesh = resolve(name, source, comps[33]["m_Mesh"])
        materials = [resolve(name, source, p) for p in comps[23]["m_Materials"]]
        modern = {int(kind): body for kind, _, body in docs if
                  f"  m_GameObject: {{fileID: {owner_ids[child_name]}}}\n" in body}
        mesh_guid = re.search(r"m_Mesh: \{fileID: 4300000, guid: (\w+)", modern[33])[1]
        material_guids = re.findall(r"^  - \{fileID: 2100000, guid: (\w+)", modern[23], re.M)
        if set(comps) != set(modern) or mesh_guid != mesh["guid"] or material_guids != [m["guid"] for m in materials]:
            raise ValueError(f"{child_name}: mesh, material or component inventory differs from the original")
        meshes.append({"name": child_name, "classes": sorted(comps), "originalMesh": mesh, "originalMaterials": materials})
    if len(meshes) != 9:
        raise ValueError("Expected nine brick mesh objects")
    tracks = []
    for channel in ("m_PositionCurves", "m_RotationCurves"):
        for curve in clip[channel]:
            keys = curve["curve"]["m_Curve"]
            tracks.append({"channel": channel, "path": curve["path"], "keyCount": len(keys),
                           "firstTime": keys[0]["time"], "lastTime": keys[-1]["time"],
                           "valueAt0": keys[0]["value"], "valueAtFrame12": keys[12]["value"]})
    return {"originalBundleSha256": legacy_bundle.SOURCE_SHA, "serializedFile": name,
            "animationPathId": 307, "gameObjectPathId": animation["m_GameObject"]["m_PathID"],
            "effect": owner["m_Name"], "playAutomatically": animation["m_PlayAutomatically"],
            "default": ptr, "registeredClips": animation["m_Animations"], "clip": clip["m_Name"],
            "exportedClipGuid": asset_guid(name, ptr["m_PathID"]), "sampleRate": clip["m_SampleRate"],
            "tracks": tracks, "matchedMeshRenderers": meshes}


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("game", type=Path)
    parser.add_argument("output", type=Path)
    parser.add_argument("--recovered", type=Path, default=Path(__file__).resolve().parents[3] / "unity-project/Assets/Recovered")
    args = parser.parse_args()
    args.output.write_text(json.dumps(inspect(args.game, args.recovered), indent=2) + "\n", encoding="utf-8")
