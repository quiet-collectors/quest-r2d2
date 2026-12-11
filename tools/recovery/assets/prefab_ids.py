"""Canonicalize uTinyRipper's random prefab sub-object IDs and their local/external references."""
from collections import Counter
from pathlib import Path
import re

HEADER = re.compile(rb'^--- !u!(\d+) &(-?\d+)', re.M)
GUID = re.compile(rb'guid: ([0-9a-f]{32})')
POINTER = re.compile(rb'\{fileID: (-?\d+)(?:, guid: ([0-9a-f]{32}), type: \d+)?\}')


def original_ids(exported_assets):
    maps = {}
    for path in exported_assets.rglob('*.prefab'):
        guid = GUID.search(path.with_name(path.name + '.meta').read_bytes())[1]
        ordinals = Counter()
        ids = {}
        for class_id, old in HEADER.findall(path.read_bytes()):
            cls = int(class_id)
            if cls == 1001:
                # The root Prefab asset has Unity's conventional main file ID.
                new = old
            else:
                ordinals[cls] += 1
                new = str(cls * 100000 + ordinals[cls]).encode()
            ids[old] = new
        if len(set(ids.values())) != len(ids):
            raise ValueError(f'Prefab ID collision in {path}')
        maps[guid] = ids
    return maps


def normalize(data, own_guid, maps):
    own = maps.get(own_guid, {})
    if own:
        data = HEADER.sub(lambda m: b'--- !u!' + m[1] + b' &' + own.get(m[2], m[2]), data)

    def pointer(match):
        target_ids = maps.get(match[2], {}) if match[2] else own
        old = match[1]
        new = target_ids.get(old, old)
        if new == old:
            return match[0]
        return match[0].replace(b'fileID: ' + old, b'fileID: ' + new, 1)

    return POINTER.sub(pointer, data)
