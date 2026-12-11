"""Preserve original data from components whose MonoScript PPtr was already null."""
import csv
import hashlib
import json
from pathlib import Path
from native_records import legacy_bundle
from serialized_v6 import SerializedFile


def preserve_unbound(game, export, destination):
    with Path(str(export) + '-unread-components.tsv').open(encoding='utf-8-sig', newline='') as stream:
        rows = [r for r in csv.reader(stream, delimiter='\t') if r[3].endswith(']MonoScript_0')]
    bundle = legacy_bundle.read(game)
    if legacy_bundle.sha(bundle) != legacy_bundle.SOURCE_SHA:
        raise ValueError('Unexpected original bundle')
    _, payload, entries, _, _ = legacy_bundle.unpack(bundle)
    records = []
    for member in entries:
        name = member['name'].lower()
        selected = [r for r in rows if r[0] == name]
        if not selected:
            continue
        begin = member['offset']
        source = SerializedFile(payload[begin:begin + member['size']])
        for _, path_id, _, _, owner in selected:
            key = int(path_id)
            offset, length, type_id, _ = source.objects[key]
            fields = source.object(key)
            if fields['m_Script'] != {'m_FileID': 0, 'm_PathID': 0}:
                raise ValueError(f'Expected an originally unbound script: {name}:{key}')
            records.append({'file': name, 'id': key, 'type_tree': type_id, 'owner': owner, 'offset': offset,
                            'bytes': length, 'sha256': hashlib.sha256(source.data[offset:offset + length]).hexdigest(),
                            'fields': fields})
    if len(records) != 196:
        raise ValueError(f'Expected 196 components from the verified original, found {len(records)}')
    output = destination / 'original-unbound-components.json'
    data = (json.dumps(records, ensure_ascii=False, indent=2) + '\n').encode()
    if output.exists() and output.read_bytes() != data:
        raise ValueError(f'Preserving different output {output}')
    output.write_bytes(data)
    return len(records)
