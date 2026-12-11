"""Install editable assets from a completed Quest export and audit serialized links."""
import argparse
from collections import Counter, defaultdict
import csv
import hashlib
import json
from pathlib import Path
import re
import shutil
import sys

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE.parent / 'audio'))
sys.path.insert(0, str(HERE.parent / 'shaders'))
from restore_audio import restore_audio
from port_shaders import port
from tag_slots import compact_tags

GUID = re.compile(rb'guid: ([0-9a-f]{32})')
DOCUMENT = re.compile(rb'^--- !u!(\d+) &([-\d]+)', re.M)
LOCAL = re.compile(rb'\{fileID: (-?\d+)\}')
MISSING = b'0000000deadbeef15deadf00d0000000'


def save_fresh(path, data):
    if path.exists():
        if path.read_bytes() != data:
            raise ValueError(f'Preserving different existing file: {path}')
        return
    path.parent.mkdir(parents=True, exist_ok=True)
    with path.open('xb') as stream:
        stream.write(data)


def script_map(export):
    mapping = {}
    rows = []
    with Path(str(export) + '-scripts.tsv').open(encoding='utf-8-sig', newline='') as source:
        for file, path_id, name, assembly, old, source_path in csv.reader(source, delimiter='\t'):
            if assembly not in ('Assembly - CSharp', 'Assembly - UnityScript'):
                continue
            assembly += '.dll'
            new = hashlib.md5(f'quest-r2d2:script:{assembly}:{name}'.encode('utf-8')).hexdigest()
            mapping[old.encode()] = new.encode()
            rows.append(dict(serialized_file=file, path_id=int(path_id), type=name, assembly=assembly, guid=new))
    if len(mapping) != 415:
        raise ValueError(f'Expected 415 original game MonoScripts, found {len(mapping)}')
    return mapping, rows


def target_path(source, base):
    relative = source.relative_to(base)
    if relative.parts[0] == 'Scene':
        return Path(*relative.parts[1:])
    if relative.parts[0] != 'Resources' and len(relative.name) > 85:
        identity = GUID.search(source.with_name(source.name + '.meta').read_bytes()).group(1).decode()
        return relative.with_name(relative.stem[:62].rstrip(' .') + '-' + identity[:12] + relative.suffix)
    return relative


def folder_meta(relative):
    guid = hashlib.md5(('quest-r2d2:folder:' + relative.as_posix()).encode()).hexdigest()
    return (f'fileFormatVersion: 2\nguid: {guid}\nfolderAsset: yes\nDefaultImporter:\n'
            '  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n').encode()


def collect_links(data, path, refs, missing_fields):
    file_ids = {match[1] for match in DOCUMENT.findall(data)}
    dangling = sorted({n for n in LOCAL.findall(data) if n != b'0' and n not in file_ids})
    for guid in GUID.findall(data):
        refs[guid] += 1
    if MISSING in data:
        for line in data.splitlines():
            if MISSING in line:
                # The PPtr and field name identify the unresolved reference without duplicating long scene files.
                name = line.strip().split(b'{')[0].strip().decode('utf-8', errors='replace')
                file_id = re.search(rb'fileID: (-?\d+)', line)
                missing_fields[(path.suffix, name, file_id[1].decode() if file_id else '')] += 1
    return dangling


def integrate(export, project, report_dir):
    export, project = export.resolve(), project.resolve()
    base = export / 'Assets'
    out = project / 'Assets' / 'Recovered'
    out.mkdir(parents=True, exist_ok=True)
    mapping, scripts = script_map(export)
    output_guids = set()
    folders = {out}
    refs = Counter()
    missing_fields = Counter()
    dangling_files = {}
    counts = Counter()
    scenes = {}
    renamed = {}
    for src in sorted(base.rglob('*')):
        relative = src.relative_to(base)
        if relative.parts[0] == 'Scripts' or not src.is_file() or src.suffix in ('.meta', '.fsb'):
            continue
        target = target_path(src, base)
        if not relative == target and relative.parts[0] != 'Scene':
            renamed[relative.as_posix()] = target.as_posix()
        dest = out / target
        original_meta = src.with_name(src.name + '.meta').read_bytes()
        meta = re.sub(rb'(?m)^timeCreated: [^\n]*\n', b'', original_meta)
        own_guid = GUID.search(meta).group(1)
        if own_guid in output_guids:
            raise ValueError(f'Duplicate output asset GUID {own_guid!r}, asset {target}')
        output_guids.add(own_guid)
        data = src.read_bytes()
        if data.lstrip(b'\xef\xbb\xbf').startswith(b'%YAML'):
            data = GUID.sub(lambda m: b'guid: ' + mapping.get(m[1], m[1]), data)
            dangling = collect_links(data, target, refs, missing_fields)
            if dangling:
                dangling_files[target.as_posix()] = [x.decode() for x in dangling]
            if target.suffix == '.unity':
                by_class = Counter(int(i) for i, _ in DOCUMENT.findall(data))
                scenes[target.as_posix()] = {'guid': own_guid.decode(), 'game_objects': by_class[1],
                                             'mono_behaviours': by_class[114], 'documents': sum(by_class.values())}
        save_fresh(dest, data)
        save_fresh(dest.with_name(dest.name + '.meta'), meta)
        folders.update(p for p in dest.parents if p == out or out in p.parents)
        counts[(target.parts[0], target.suffix)] += 1
    audio = restore_audio(base, out)
    for item in audio['files']:
        output_guids.add(item['guid'].encode())
        path = Path(item['path'])
        counts[(path.parts[0], path.suffix)] += 1
        folders.update(p for p in (out / path).parents if p == out or out in p.parents)
    for folder in sorted(folders):
        meta_file = folder.with_name(folder.name + '.meta')
        # A Unity import or script-only sibling generator may already own the shared Recovered folder.
        if folder != out or not meta_file.exists():
            save_fresh(meta_file, folder_meta(folder.relative_to(project / 'Assets')))
    port(out)
    settings = {'EditorBuildSettings.asset': 'EditorBuildSettings.asset', 'InputManager.asset': 'InputManager.asset',
                'TagManager.asset': 'TagManager.asset', 'TimeManager.asset': 'TimeManager.asset',
                'PhysicsManager.asset': 'DynamicsManager.asset', 'QualitySettings.asset': 'QualitySettings.asset'}
    build_order = []
    for source_name, target_name in settings.items():
        data = (export / 'ProjectSettings' / source_name).read_bytes()
        if source_name == 'EditorBuildSettings.asset':
            data = data.replace(b'path: Assets/Scenes/', b'path: Assets/Recovered/Scenes/')
            for name, guid in re.findall(rb'path: Assets/Recovered/([^\r\n]+)[\r\n]+\s*guid: ([a-f0-9]{32})', data):
                name = name.decode()
                if name not in scenes or scenes[name]['guid'] != guid.decode():
                    raise ValueError(f'Scene output missing or mismatched: {name}')
                build_order.append(name)
            if len(build_order) != 27:
                raise ValueError(f'Expected 27 actual build scenes, found {len(build_order)}')
        if source_name == 'TagManager.asset':
            data = compact_tags(data)
        save_fresh(project / 'ProjectSettings' / target_name, data)
    unresolved = {g.decode(): n for g, n in sorted(refs.items())
                  if g not in output_guids and g not in mapping.values() and g.strip(b'0') not in (b'f', b'e', b'')}
    record = {'build_order': build_order, 'scenes': scenes, 'exported_asset_guids': len(output_guids),
              'counts': {f'{a} {b}': n for (a, b), n in sorted(counts.items())},
              'source_monoscripts': len(scripts), 'referenced_game_script_guids': len(set(refs) & set(mapping.values())),
              'external_reference_occurrences': sum(refs.values()), 'unresolved_guid_occurrences': unresolved,
              'unresolved_field_occurrences': {f'{a} {b} {c}': n for (a, b, c), n in sorted(missing_fields.items())},
              'dangling_local_file_ids_by_asset': dangling_files, 'shortened_asset_paths': renamed,
              'project_settings': settings}
    report_dir.mkdir(parents=True, exist_ok=True)
    for name, report in [('exported-assets', record), ('script-links', scripts)]:
        save_fresh(report_dir / (name + '.json'), (json.dumps(report, indent=2, ensure_ascii=False) + '\n').encode())
    for label in ('dependencies', 'component-reads', 'unread-components'):
        source = Path(str(export) + '-' + label + '.tsv')
        if source.exists():
            save_fresh(report_dir / (label + '.tsv'), source.read_bytes())
    print(f'{len(scenes)} scenes, {len(output_guids)} editable assets, {len(scripts)} original script IDs.')


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('export', type=Path)
    parser.add_argument('project', type=Path)
    parser.add_argument('report_dir', type=Path)
    args = parser.parse_args()
    integrate(args.export, args.project, args.report_dir)
