"""Rebuild the two real GUISkin assets using the game and player type trees."""
import hashlib
import json
import math
from pathlib import Path
import re
import sys
import zipfile

ASSET_TOOLS = Path(__file__).resolve().parents[1] / 'assets'
sys.path.insert(0, str(ASSET_TOOLS))
from native_records import asset_guid
from serialized_v6 import SerializedFile

DEFAULT_RESOURCES = 'unity default resources'
RUNTIME_MEMBER = 'UnityWebPlayer/Unity3d2.x/player/2.x.x/Data/' + DEFAULT_RESOURCES
RESOURCE_SHA = '89d6bda84e1756fc78738c87a83fc04af6d6a9d5a2db9a42874c1bebbdb2cc75'
ENGINE_GUID = '0000000000000000e000000000000000'
GUID = re.compile(rb'^guid: ([0-9a-f]{32})\s*$', re.M)
OBJECT = re.compile(rb'^--- !u!(\d+) &(\d+)\s*$', re.M)


def original_resources(runtime):
    if runtime.suffix.lower() == '.zip':
        with zipfile.ZipFile(runtime) as archive:
            data = archive.read(RUNTIME_MEMBER)
    else:
        data = runtime.read_bytes()
    if hashlib.sha256(data).hexdigest() != RESOURCE_SHA:
        raise ValueError('Different Web Player 2.6.1 default resources')
    return SerializedFile(data)


def dependency_assets(export_assets):
    result = {}
    for kind in ('Texture2D', 'Font'):
        for meta in (export_assets / kind).glob('*.asset.meta'):
            guid = GUID.search(meta.read_bytes()).group(1).decode()
            if guid in result:
                raise ValueError('Duplicate exported GUID ' + guid)
            asset = meta.with_suffix('')
            with asset.open('rb') as stream:
                intro = stream.read(1024)
            cls, internal_id = map(int, OBJECT.search(intro).groups())
            expected = 28 if kind == 'Texture2D' else 128
            if cls != expected:
                raise ValueError(f'{asset.name} has class {cls}, expected {expected}')
            result[guid] = {'fileID': internal_id, 'guid': guid, 'type': 2}
    return result


def migrate(data, owner, dependencies, assets):
    def pointer(field, value):
        id_ = value['m_PathID']
        if not id_:
            return {'fileID': 0}
        file_id = value['m_FileID']
        filename = dependencies[file_id - 1][0].removeprefix('library/') if file_id else owner
        if field == 'm_Script' and (filename, id_) == (DEFAULT_RESOURCES, 12001):
            return {'fileID': 12001, 'guid': ENGINE_GUID, 'type': 0}
        guid = asset_guid(filename, id_)
        if guid not in assets:
            raise ValueError(f'{owner}: unresolved {field} pointer {filename}/{id_}')
        return assets[guid].copy()

    def convert(field, item):
        if isinstance(item, list):
            return [convert(field, entry) for entry in item]
        if not isinstance(item, dict):
            return item
        if 'm_PathID' in item:
            return pointer(field, item)
        converted = {key: convert(key, val) for key, val in item.items()}
        if 'm_Background' in item:
            converted['m_ScaledBackgrounds'] = []
        if 'm_ClipOffset' in item:
            if converted.pop('m_ClipOffset') != {'x': 0, 'y': 0}:
                raise ValueError('Unity 6 cannot preserve a nonzero legacy GUIStyle clip offset')
            # Unity 2 used the assigned bitmap font at its native size and displayed literal text.
            converted.update(m_FontSize=0, m_FontStyle=0, m_RichText=0)
        return converted

    out = convert('', data)
    out['m_CustomStyles'] = out.pop('customStyles')
    return {'m_ObjectHideFlags': 0, 'm_CorrespondingSourceObject': {'fileID': 0},
            'm_PrefabInstance': {'fileID': 0}, 'm_PrefabAsset': {'fileID': 0},
            'm_EditorHideFlags': 0, 'm_EditorClassIdentifier': '', **out}


def scalar(value):
    if isinstance(value, float):
        if not math.isfinite(value):
            raise ValueError('Unexpected nonfinite GUI value')
        return format(value, '.9g')
    if isinstance(value, int):
        return str(value)
    return json.dumps(value, ensure_ascii=False)


def yaml_fields(mapping, indent=2):
    for key, value in mapping.items():
        prefix = ' ' * indent + key + ':'
        if isinstance(value, dict):
            if all(not isinstance(v, (list, dict)) for v in value.values()):
                # GUIDs are plain hexadecimal in Unity's serialized PPtr representation.
                body = ', '.join(f'{k}: ' + (v if k == 'guid' else scalar(v)) for k, v in value.items())
                yield prefix + ' {' + body + '}'
            else:
                yield prefix
                yield from yaml_fields(value, indent + 2)
        elif isinstance(value, list):
            if value:
                yield prefix
                for entry in value:
                    first, *rest = yaml_fields(entry, indent + 2)
                    yield ' ' * indent + '- ' + first.lstrip()
                    yield from rest
            else:
                yield prefix + ' []'
        else:
            yield prefix + ' ' + scalar(value)


def restore_skins(hud_record, runtime, export_assets):
    """Return original placeholder paths mapped to complete .guiskin payload bytes."""
    assets = dependency_assets(export_assets)
    player = original_resources(runtime)
    if (hud_record['file'], hud_record['id'], hud_record['size']) != ('sharedassets0.assets', 1319, 7080):
        raise ValueError('Unexpected HUD skin record')
    if player.objects[11000][1:] != (7064, -1, 114):
        raise ValueError('Unexpected GameSkin layout')
    records = [(hud_record['file'], hud_record['id'], hud_record['dependencies'], hud_record['data']),
               (DEFAULT_RESOURCES, 11000, player.dependencies, player.object(11000))]
    results = {}
    for filename, id_, dependencies, original in records:
        name = original['m_Name']
        rel = f'ScriptableObject/{name}.asset'
        meta = (export_assets / (rel + '.meta')).read_bytes()
        if GUID.search(meta).group(1).decode() != asset_guid(filename, id_):
            raise ValueError('Unexpected exported skin GUID for ' + rel)
        updated = migrate(original, filename, dependencies, assets)
        if updated['m_Script'] != {'fileID': 12001, 'guid': ENGINE_GUID, 'type': 0}:
            raise ValueError('Unexpected GUISkin script')
        header = ['%YAML 1.1', '%TAG !u! tag:unity3d.com,2011:', '--- !u!114 &11400000', 'MonoBehaviour:']
        results[rel] = ('\n'.join([*header, *yaml_fields(updated)]) + '\n').encode()
    return results


if __name__ == '__main__':
    import argparse
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('hud_record', type=Path)
    parser.add_argument('runtime', type=Path)
    parser.add_argument('export_assets', type=Path)
    parser.add_argument('output', type=Path, help='fresh scratch directory')
    args = parser.parse_args()
    results = restore_skins(json.loads(args.hud_record.read_text(encoding='utf-8')), args.runtime, args.export_assets)
    args.output.mkdir(parents=True, exist_ok=False)
    for name, blob in results.items():
        path = args.output / Path(name).with_suffix('.guiskin').name
        path.write_bytes(blob)
        print(path.name, len(blob), hashlib.sha256(blob).hexdigest())
