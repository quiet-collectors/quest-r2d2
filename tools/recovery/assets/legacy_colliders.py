"""Restore implicit collider enablement in original Unity 2 scenes and prefabs."""
import argparse
from collections import Counter
import json
from pathlib import Path
import re

from native_records import legacy_bundle
from serialized_v6 import SerializedFile

HERE = Path(__file__).resolve().parent
ORIGINAL_COUNTS = {64: 6068, 65: 11626, 135: 19}
COLLIDER = re.compile(rb'(?m)^--- !u!(64|65|135) &-?\d+\r?\n(?:Mesh|Box|Sphere)Collider:\r?\n(?: {2}[^\r\n]*\r?\n)*?  m_Enabled: ([01])(?=\r?$)')


def original_schemas(game):
    packed = legacy_bundle.read(game)
    if legacy_bundle.sha(packed) != legacy_bundle.SOURCE_SHA:
        raise ValueError('Different original game bundle')
    _, payload, entries, _, _ = legacy_bundle.unpack(packed)
    counts = Counter()
    class_fields = {}
    for entry in entries:
        if not (entry['name'].lower() == 'maindata' or entry['name'].lower().startswith(('level', 'sharedassets'))):
            continue
        offset = entry['offset']
        archive = SerializedFile(payload[offset:offset + entry['size']])
        for _, _, type_id, class_id in archive.objects.values():
            if class_id not in ORIGINAL_COUNTS:
                continue
            fields = [field.name for field in archive.types[type_id].children]
            if 'm_Enabled' in fields or fields != class_fields.setdefault(class_id, fields):
                raise ValueError(f'Unexpected original class {class_id} layout')
            counts[class_id] += 1
    if counts != ORIGINAL_COUNTS:
        raise ValueError(f'Different original collider counts: {counts}')
    return class_fields


def restore_colliders(game, recovered, report_dir):
    fields = original_schemas(game)
    counts = Counter()
    edits = []
    inventory = {}
    for path in sorted((*recovered.rglob('*.unity'), *recovered.rglob('*.prefab'))):
        raw = path.read_bytes()
        by_class = Counter()

        def enable(match):
            by_class[int(match[1])] += 1
            return match[0][:-1] + b'1'

        replacement = COLLIDER.sub(enable, raw)
        if by_class:
            inventory[path.relative_to(recovered).as_posix()] = dict(sorted(by_class.items()))
            counts.update(by_class)
        if replacement != raw:
            edits.append((path, replacement))
    if counts != ORIGINAL_COUNTS:
        raise ValueError(f'Exported collider inventory differs from original: {counts}')
    for path, replacement in edits:
        path.write_bytes(replacement)
    report = {'enabled_original_colliders': sum(counts.values()), 'class_counts': dict(sorted(counts.items())),
              'source_class_fields': dict(sorted(fields.items())), 'files': inventory}
    report_dir.mkdir(parents=True, exist_ok=True)
    (report_dir / 'legacy-colliders.json').write_text(json.dumps(report, indent=2) + '\n', encoding='utf-8')
    return {'restored': sum(counts.values()), 'files': len(inventory), 'files_changed': len(edits)}


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('recovered', type=Path, help='Assets/Recovered in the exported project')
    repo = HERE.parents[2]
    parser.add_argument('--game', type=Path, default=repo / 'legacy/originals/d66ca361-8381-2257-70e7-1157e1ef6bd2-1711285296243.zip')
    parser.add_argument('--report-dir', type=Path, default=repo / 'manifests/recovery')
    args = parser.parse_args()
    print(json.dumps(restore_colliders(args.game, args.recovered, args.report_dir)))
