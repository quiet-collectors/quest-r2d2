"""Rebuild native Unity Projector components from v6 payloads on their original owners."""
from collections import Counter, defaultdict
from pathlib import Path
import re

from native_records import legacy_bundle, resolve
from serialized_v6 import SerializedFile


def extract_projectors(game):
    bundle = legacy_bundle.read(game)
    if legacy_bundle.sha(bundle) != legacy_bundle.SOURCE_SHA:
        raise ValueError('Unexpected game bundle')
    _, payload, entries, _, _ = legacy_bundle.unpack(bundle)
    rows = []
    for member in entries:
        name = member['name'].lower()
        if not (name == 'maindata' or name.startswith(('level', 'sharedassets'))):
            continue
        begin = member['offset']
        source = SerializedFile(payload[begin:begin + member['size']])
        for key, (offset, size, _, class_id) in source.objects.items():
            if class_id != 119:
                continue
            data = source.object(key)
            owner = data['m_GameObject']['m_PathID']
            go = source.object(owner)
            if not any(c['first'] == 119 and c['second']['m_PathID'] == key for c in go['m_Component']):
                raise ValueError(f'Projector {key} has no matching owner')
            prefab_root = None
            if name.startswith('sharedassets'):
                transform = next(c['second']['m_PathID'] for c in go['m_Component'] if c['first'] == 4)
                parent = source.object(transform)['m_Father']
                parent_transform = source.object(parent['m_PathID'])
                if parent['m_FileID'] or parent_transform['m_Father']['m_PathID']:
                    raise ValueError(f'Unexpected prefab hierarchy at {name}:{key}')
                prefab_root = source.object(parent_transform['m_GameObject']['m_PathID'])['m_Name']
            rows.append({'file': name, 'id': key, 'go_id': owner, 'go_name': go['m_Name'], 'prefab_root': prefab_root,
                         'offset': offset, 'size': size, 'material': resolve(name, source, data['m_Material']),
                         'data': data})
    return rows


def projector_doc(row, owner, newline):
    source = row['data']
    material = row['material']
    ref = '{fileID: 0}' if not material else '{fileID: 2100000, guid: ' + material['guid'] + ', type: 2}'
    fields = ['--- !u!119 &' + str(row['id']), 'Projector:', '  m_GameObject: {fileID: ' + str(owner) + '}',
              '  m_Enabled: ' + str(int(source['m_Enabled'])), '  serializedVersion: 2']
    for name in ('m_NearClipPlane', 'm_FarClipPlane', 'm_FieldOfView', 'm_AspectRatio',
                 'm_Orthographic', 'm_OrthographicSize'):
        value = source[name]
        fields.append('  ' + name + ': ' + (str(int(value)) if isinstance(value, bool) else repr(value)))
    fields.extend(('  m_Material: ' + ref, '  m_IgnoreLayers:', '    serializedVersion: 2',
                   '    m_Bits: ' + str(source['m_IgnoreLayers']['m_Bits'])))
    return newline.join(fields) + newline


def restore_projectors(game, export, recovered):
    settings = (export / 'ProjectSettings/EditorBuildSettings.asset').read_text(encoding='utf-8-sig')
    paths = re.findall(r'path: Assets/([^\r\n]+)', settings)
    scene_paths = dict(zip(['maindata'] + ['level' + str(i) for i in range(26)], paths, strict=True))
    records = extract_projectors(game)
    by_path = defaultdict(list)
    for row in records:
        rel = ('PrefabInstance/' + row['prefab_root'] + '.prefab'
               if row['prefab_root'] else scene_paths[row['file']])
        by_path[recovered / rel].append(row)
    for path, group in by_path.items():
        original = path.read_bytes()
        newline = '\r\n' if b'\r\n' in original else '\n'
        text = original.decode('utf-8')
        docs = re.split(r'(?m)(?=^--- !u!)', text)
        heads = {}
        for index, blob in enumerate(docs):
            head = re.match(r'^--- !u!(\d+) &(-?\d+)', blob)
            if head:
                heads[int(head[2])] = (int(head[1]), index)
        for row in group:
            key, owner = row['id'], row['go_id']
            if row['prefab_root']:
                candidate = [i for i, (cls, index) in heads.items() if cls == 1
                             and ('  m_Name: ' + row['go_name'] + newline) in docs[index]]
                if len(candidate) != 1:
                    raise ValueError(f'Ambiguous owner in {path}: {candidate}')
                owner = candidate[0]
                transforms = {int(re.search(r'm_GameObject: \{fileID: (-?\d+)\}', docs[i])[1]): j
                              for j, (cls, i) in heads.items() if cls == 4}
                root_id = int(re.search(r'm_RootGameObject: \{fileID: (-?\d+)\}', text)[1])
                owner_transform = docs[heads[transforms[owner]][1]]
                if ('  m_Father: {fileID: ' + str(transforms[root_id]) + '}') not in owner_transform:
                    raise ValueError(f'Wrong hierarchy for projector {key} in {path}')
            cls, index = heads[owner]
            if cls != 1 or ('  m_Name: ' + row['go_name'] + newline) not in docs[index]:
                raise ValueError(f'Original Projector owner {owner} does not match {path}')
            reference = '  - component: {fileID: ' + str(key) + '}' + newline
            doc = projector_doc(row, owner, newline)
            if key in heads:
                existing, pos = heads[key]
                if existing != 119 or docs[pos] != doc or reference not in docs[index]:
                    raise ValueError(f'Existing Projector conflict at {path}, {key}')
                continue
            marker = '  m_Component:' + newline
            if docs[index].count(marker) != 1:
                raise ValueError('Missing component list')
            docs[index] = docs[index].replace(marker, marker + reference)
            docs.append(doc)
        updated = ''.join(docs).encode('utf-8')
        if updated != original:
            path.write_bytes(updated)
    return {'native_projectors': len(records), 'source_files': dict(Counter(r['file'] for r in records))}
