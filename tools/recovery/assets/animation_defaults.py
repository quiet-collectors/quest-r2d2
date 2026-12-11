"""Restore the original Animation.clip from Unity 2's serialized ClassID 111 pointers."""
import argparse
from collections import Counter, defaultdict
import json
from pathlib import Path
import re

from native_records import legacy_bundle, resolve
from serialized_v6 import SerializedFile


ANIMATION = re.compile(rb"^--- !u!111 &\d+\r?\n.*?(?=^--- |\Z)", re.M | re.S)
DEFAULT = re.compile(rb"(?m)^(  m_Animation: )(\{fileID: [^}]+\})\r?$")
CLIP = re.compile(rb"(?m)^  - \{fileID: 7400000, guid: ([a-f0-9]{32}), type: 2\}\r?$")
NULL = b"{fileID: 0}"


def original_choices(game):
    bundle = legacy_bundle.read(game)
    if legacy_bundle.sha(bundle) != legacy_bundle.SOURCE_SHA:
        raise ValueError("Unexpected game bundle")
    _, payload, entries, _, _ = legacy_bundle.unpack(bundle)
    counts = Counter()
    choices = {}
    owners = defaultdict(Counter)
    for member in entries:
        name = member["name"].lower()
        if name != "maindata" and not name.startswith(("level", "sharedassets")):
            continue
        start = member["offset"]
        source = SerializedFile(payload[start:start + member["size"]])

        def clip_guid(pointer):
            target = resolve(name, source, pointer)
            return target["guid"] if target else None

        for path_id, (_, _, _, class_id) in source.objects.items():
            if class_id != 111:
                continue
            value = source.object(path_id)
            clips = tuple(clip_guid(ptr) for ptr in value["m_Animations"])
            default = clip_guid(value["m_Animation"])
            if default and default not in clips:
                raise ValueError(f"Original default outside clip list: {name}:{path_id}")
            if clips in choices and choices[clips] != default:
                raise ValueError(f"Ambiguous default for ordered animation list: {name}:{path_id}")
            choices[clips] = default
            counts[clips] += 1
            owner = source.object(value["m_GameObject"]["m_PathID"])["m_Name"]
            owners[clips][owner] += 1
    return choices, counts, owners


def restore_animation_defaults(game, recovered, report_dir):
    choices, original, owners = original_choices(game)
    exported = Counter()
    edits = []
    inventory = {}
    paths = sorted((recovered / "PrefabInstance").glob("*.prefab"))
    paths += sorted((recovered / "Scenes").rglob("*.unity"))
    for path in paths:
        data = path.read_bytes()
        retained = 0

        def replace(match):
            nonlocal retained
            doc = match[0]
            clips = tuple(guid.decode() for guid in CLIP.findall(doc))
            default = choices[clips]
            exported[clips] += 1
            pointer = NULL if default is None else f"{{fileID: 7400000, guid: {default}, type: 2}}".encode()
            fields = list(DEFAULT.finditer(doc))
            if len(fields) != 1 or fields[0][2] not in (NULL, pointer):
                raise ValueError(f"Unexpected existing default: {path}")
            if default:
                retained += 1
            field = fields[0]
            return doc[:field.start(2)] + pointer + doc[field.end(2):]

        output = ANIMATION.sub(replace, data)
        if retained:
            inventory[path.relative_to(recovered).as_posix()] = retained
        if data != output:
            edits.append((path, data, output))
    if exported != original or sum(original.values()) != 2990:
        raise ValueError("The recovered Animation component inventory differs from the original")
    for path, before, after in edits:
        if path.read_bytes() != before:
            raise RuntimeError(f"File changed while comparing animation pointers: {path}")
        path.write_bytes(after)
    records = [{
        "clipGuids": list(clips), "defaultGuid": choices[clips], "count": original[clips],
        "owners": dict(sorted(owners[clips].items())) if clips else None,
    } for clips in sorted(choices)]
    report = {"originalBundleSha256": legacy_bundle.SOURCE_SHA, "totalComponents": sum(original.values()),
              "nonNullDefaults": sum(inventory.values()), "signatureCount": len(choices),
              "files": inventory, "orderedClipLists": records}
    report_dir.mkdir(exist_ok=True, parents=True)
    (report_dir / "animation-defaults.json").write_text(json.dumps(report, indent=2) + "\n", encoding="utf-8")
    return {"nonNullDefaults": report["nonNullDefaults"], "changedFiles": len(edits)}


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("game", "recovered", "report_dir"):
        parser.add_argument(name, type=Path)
    args = parser.parse_args()
    print(restore_animation_defaults(args.game, args.recovered, args.report_dir))
