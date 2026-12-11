"""Transfer Unity 2's single texture wrap mode to both coordinates of 2D textures."""
import json
from pathlib import Path
import re

from native_records import asset_guid, legacy_bundle
from serialized_v6 import Cursor, SerializedFile


def restore_texture_wrap(game, recovered, report_dir):
    assets = {}
    for folder in ('Texture2D', 'Resources'):
        for meta in (recovered / folder).rglob('*.asset.meta'):
            guid = re.search(rb'(?m)^guid: ([a-f0-9]{32})', meta.read_bytes())[1].decode()
            assets[guid] = meta.with_suffix('')
    bundle = legacy_bundle.read(game)
    if legacy_bundle.sha(bundle) != legacy_bundle.SOURCE_SHA:
        raise ValueError('Unexpected source game')
    _, payload, entries, _, _ = legacy_bundle.unpack(bundle)
    clamped, checked = [], 0
    for entry in entries:
        name = entry['name'].lower()
        if not name.startswith(('maindata', 'level', 'sharedassets')):
            continue
        start = entry['offset']
        source = SerializedFile(payload[start:start + entry['size']])
        for key, (offset, _, tree_id, class_id) in source.objects.items():
            if class_id != 28:
                continue
            cursor = Cursor(source.data, offset)
            for field in source.types[tree_id].children:
                value = cursor.value(field)
                if field.name == 'm_TextureSettings':
                    wrap = value['m_WrapMode']
                    break
            else:
                raise ValueError(f'Missing original texture settings at {name}:{key}')
            asset = assets[asset_guid(name, key)]
            data = asset.read_bytes()
            match = re.search(rb'(?m)^    m_WrapU: (\d+)\r?\n    m_WrapV: (\d+)', data)
            if not match or int(match[1]) != wrap or wrap not in (0, 1):
                raise ValueError(f'Unexpected texture settings for {asset.name}')
            if int(match[2]) != wrap:
                asset.write_bytes(data[:match.start(2)] + str(wrap).encode() + data[match.end(2):])
            if wrap == 1:
                clamped.append({'source': name, 'pathId': key, 'asset': asset.name})
            checked += 1
    report = {'texturesChecked': checked, 'clampOnBothAxes': clamped}
    (report_dir / 'texture-wrap.json').write_text(json.dumps(report, indent=2) + '\n', encoding='utf-8')
    return checked
