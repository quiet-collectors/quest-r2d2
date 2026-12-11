"""Compare independent Quest exports after removing importer timestamps and random prefab IDs."""
import argparse
from concurrent.futures import ThreadPoolExecutor
import json
from pathlib import Path
import re
from prefab_ids import GUID, normalize, original_ids


def files(root):
    return {p.relative_to(root).as_posix() for p in root.rglob('*') if p.is_file()}


def compare(first, second):
    roots = (first / 'Assets', second / 'Assets')
    paths = [files(r) for r in roots]
    maps = [original_ids(r) for r in roots]

    def equal(name):
        pair = [r / name for r in roots]
        data = [p.read_bytes() for p in pair]
        if data[0] == data[1]:
            return True
        if name.endswith('.meta'):
            data = [re.sub(rb'(?m)^timeCreated: [^\n]*\n', b'', d) for d in data]
        elif all(d.lstrip(b'\xef\xbb\xbf').startswith(b'%YAML') for d in data):
            guids = [GUID.search(p.with_name(p.name + '.meta').read_bytes())[1] for p in pair]
            data = [normalize(d, g, m) for d, g, m in zip(data, guids, maps)]
        return data[0] == data[1]

    common = sorted(paths[0] & paths[1])
    with ThreadPoolExecutor(max_workers=12) as workers:
        mismatches = [n for n, ok in zip(common, workers.map(equal, common)) if not ok]
    return {'compared_assets_and_meta': len(common), 'first_only': sorted(paths[0] - paths[1]),
            'second_only': sorted(paths[1] - paths[0]), 'content_differences': mismatches,
            'normalization': 'timeCreated excluded; prefab sub-object IDs canonicalized with external/local links'}


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('first', type=Path)
    parser.add_argument('second', type=Path)
    parser.add_argument('report', type=Path)
    args = parser.parse_args()
    result = compare(args.first, args.second)
    args.report.write_text(json.dumps(result, indent=2) + '\n', encoding='utf-8')
    print({k: len(v) if isinstance(v, list) else v for k, v in result.items()})
