"""Compare all packed custom-tagged GameObjects in the Windows Player to the original game."""
from argparse import ArgumentParser
from collections import Counter
from concurrent.futures import ThreadPoolExecutor
import json
from pathlib import Path
import re
import struct
import subprocess
import tempfile

from native_records import legacy_bundle
from serialized_v6 import SerializedFile
from tag_slots import COMPACT, ORIGINAL


def object_offsets(tool, source, cls, scratch):
    dest = scratch / (source.name + '.txt')
    subprocess.run([str(tool), str(source), str(dest), '-largebinaryhashonly'], check=True, stdout=subprocess.DEVNULL)
    pattern = rb'Object #\d+ \(ClassID: ' + str(cls).encode() + rb'\) at byte (\d+) without type tree'
    return [int(pos) for pos in re.findall(pattern, dest.read_bytes())]


def player_table(tool, data_dir, scratch):
    path = data_dir / 'globalgamemanagers'
    offsets = object_offsets(tool, path, 78, scratch)
    if len(offsets) != 1:
        raise ValueError('Expected one player TagManager')
    data = path.read_bytes()
    pos = offsets[0]
    count, = struct.unpack_from('<I', data, pos)
    pos += 4
    names = []
    for _ in range(count):
        size, = struct.unpack_from('<I', data, pos)
        names.append(data[pos + 4:pos + 4 + size].decode())
        pos = (pos + 4 + size + 3) & ~3
    if tuple(names) != COMPACT:
        raise ValueError('The player has an unexpected custom-tag lookup table.')
    return names


def packed_objects(tool, path, scratch, names):
    offsets = object_offsets(tool, path, 1, scratch)
    data = path.read_bytes()
    found = Counter()
    for off in offsets:
        count, = struct.unpack_from('<I', data, off)
        pos = off + 4 + 12 * count   # serialized PPtr: int32 file ID + int64 object ID
        layer, size = struct.unpack_from('<II', data, pos)
        if layer > 31 or size > 65535:
            raise ValueError(f'Unexpected Unity 6 GameObject layout in {path} at {off}')
        name = data[pos + 8:pos + 8 + size].decode()
        pos = (pos + 8 + size + 3) & ~3
        tag, active = struct.unpack_from('<HB', data, pos)
        if active > 1:
            raise ValueError('Invalid GameObject active bit')
        if tag >= 20000:
            index = tag - 20000
            text = names[index] if index < len(names) else f'(unassigned {tag})'
            found[(name, text, active)] += 1
    return found


def inspect(game, player, binary2text):
    packed = legacy_bundle.read(game)
    if legacy_bundle.sha(packed) != legacy_bundle.SOURCE_SHA:
        raise ValueError('Unexpected original game bundle')
    _, payload, entries, _, _ = legacy_bundle.unpack(packed)
    entries = {item['name'].lower(): item for item in entries}
    with tempfile.TemporaryDirectory(prefix='quest-tags-') as scratch:
        scratch = Path(scratch)
        names = player_table(binary2text, player, scratch)
        with ThreadPoolExecutor(max_workers=3) as executor:
            actual = list(executor.map(lambda n: packed_objects(binary2text, player / f'level{n}', scratch, names), range(27)))
    report = []
    for idx, observed in enumerate(actual):
        filename = 'maindata' if not idx else f'level{idx - 1}'
        item = entries[filename]
        start = item['offset']
        source = SerializedFile(payload[start:start + item['size']])
        expected = Counter()
        for key, (_, _, _, cls) in source.objects.items():
            if cls == 78 and tuple(source.object(key)['tags']) != ORIGINAL:
                raise ValueError('Unexpected original custom tags')
            if cls == 1:
                obj = source.object(key)
                if obj['m_Tag'] >= 20000:
                    expected[(obj['m_Name'], ORIGINAL[obj['m_Tag'] - 20000], obj['m_IsActive'])] += 1
        missing, extra = expected - observed, observed - expected

        def examples(counter):
            return [[*key, count] for key, count in counter.most_common(4)]

        report.append({'buildIndex': idx, 'source': filename, 'sourceTagged': expected.total(),
                       'playerTagged': observed.total(), 'missingCount': missing.total(), 'extraCount': extra.total(),
                       'missingExamples': examples(missing), 'extraExamples': examples(extra)})
    return {'customTags': names, 'matched': all(not s['missingCount'] and not s['extraCount'] for s in report),
            'sourceTagged': sum(s['sourceTagged'] for s in report), 'playerTagged': sum(s['playerTagged'] for s in report),
            'scenes': report}


if __name__ == '__main__':
    parser = ArgumentParser(description=__doc__)
    parser.add_argument('player_data', type=Path)
    parser.add_argument('binary2text', type=Path, help='Editor/Data/Tools/binary2text.exe in Unity 6000.3.30f1')
    parser.add_argument('report', type=Path)
    repo = Path(__file__).resolve().parents[3]
    parser.add_argument('--game', type=Path, default=repo / 'legacy/originals/d66ca361-8381-2257-70e7-1157e1ef6bd2-1711285296243.zip')
    args = parser.parse_args()
    result = inspect(args.game, args.player_data, args.binary2text)
    args.report.parent.mkdir(parents=True, exist_ok=True)
    args.report.write_text(json.dumps(result, indent=2) + '\n', encoding='utf-8')
    print(json.dumps({key: result[key] for key in ('matched', 'sourceTagged', 'playerTagged')}))
    raise SystemExit(0 if result['matched'] else 1)
