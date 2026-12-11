"""Extract particle components, script links and the original GUISkin using embedded type trees."""
import argparse
from collections import Counter
import hashlib
import json
from pathlib import Path
import re
import sys

from serialized_v6 import SerializedFile

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE.parents[1] / 'instrumentation'))
import legacy_bundle


def asset_guid(file_name, path_id):
    digest = hashlib.md5(f'quest-r2d2:asset:{file_name}:{path_id}'.encode()).digest()
    return ''.join(f'{(b >> 4) | ((b & 15) << 4):02x}' for b in digest)


def fields(node):
    yield node
    for child in node.children:
        yield from fields(child)


def resolve(file_name, source, pointer):
    file_id, path_id = pointer['m_FileID'], pointer['m_PathID']
    if not path_id:
        return None
    target = source.dependencies[file_id - 1][0].lower() if file_id else file_name
    return {'file': target.removeprefix('library/'), 'id': path_id,
            'guid': asset_guid(target.removeprefix('library/'), path_id)}


def extract(game_path, build_list):
    packed = legacy_bundle.read(game_path)
    if legacy_bundle.sha(packed) != legacy_bundle.SOURCE_SHA:
        raise ValueError('Unexpected bundle SHA-256')
    _, payload, entries, _, _ = legacy_bundle.unpack(packed)
    particles, links, skin = [], [], {}
    source_names = ['maindata'] + ['level' + str(i) for i in range(26)]
    scene_paths = dict(zip(source_names, build_list, strict=True))
    for item in entries:
        name = item['name'].lower()
        if not (name == 'maindata' or name.startswith(('level', 'sharedassets'))):
            continue
        start = item['offset']
        source = SerializedFile(payload[start:start + item['size']])
        particle_types = {12, 15, 26, 87}
        emitter_fields = {}
        for type_id, tree in source.types.items():
            if type_id < 0:
                # All original emitter fields are direct serialized PPtrs.
                for child in tree.children:
                    if child.type.startswith('PPtr<') and 'ParticleEmitter' in child.type:
                        emitter_fields.setdefault(type_id, []).append(child.name)
        for obj_id, (offset, size, type_id, class_id) in source.objects.items():
            if name == 'sharedassets0.assets' and obj_id == 1319:
                skin = {'file': name, 'id': obj_id, 'guid': asset_guid(name, obj_id),
                        'offset': offset, 'size': size, 'dependencies': source.dependencies, 'data': source.object(obj_id)}
            if class_id in particle_types:
                value = source.object(obj_id)
                go = value['m_GameObject']['m_PathID']
                refs = {}
                if class_id == 26:
                    refs['materials'] = [resolve(name, source, v) for v in value['m_Materials']]
                if class_id == 87:
                    refs.update({k: resolve(name, source, v) for k, v in value.items()
                                 if isinstance(v, dict) and 'm_PathID' in v and k != 'm_GameObject'})
                particles.append({'file': name, 'scene': scene_paths.get(name), 'id': obj_id, 'class': class_id,
                                  'go_id': go, 'go_name': source.object(go)['m_Name'], 'size': size,
                                  'offset': offset, 'data': value, 'resolved_refs': refs})
            if type_id in emitter_fields:
                value = source.object(obj_id)
                for field in emitter_fields[type_id]:
                    if value[field]['m_PathID']:
                        links.append({'file': name, 'scene': scene_paths.get(name), 'component_id': obj_id,
                                      'field': field, 'target': resolve(name, source, value[field])})
    return {'particles': particles, 'script_fields': links}, skin


def write_records(game, export, destination):
    settings = (export / 'ProjectSettings' / 'EditorBuildSettings.asset').read_text(encoding='utf-8-sig')
    scenes = re.findall(r'path: Assets/([^\r\n]+)', settings)
    particles, skin = extract(game, scenes)
    destination.mkdir(parents=True, exist_ok=True)
    for name, value in [('legacy-particles', particles), ('legacy-hud-skin', skin)]:
        p = destination / (name + '.json')
        data = (json.dumps(value, ensure_ascii=False, indent=2) + '\n').encode()
        if p.exists() and p.read_bytes() != data:
            raise ValueError('Different existing extraction: ' + str(p))
        p.write_bytes(data)
    print(Counter(p['class'] for p in particles['particles']), len(particles['script_fields']), skin['size'])


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('game', type=Path)
    parser.add_argument('export', type=Path)
    parser.add_argument('destination', type=Path)
    args = parser.parse_args()
    write_records(args.game, args.export, args.destination)
