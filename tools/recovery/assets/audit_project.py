"""Audit recovered scene/prefab references against the files actually present in a project."""
import argparse
from collections import Counter, defaultdict
from concurrent.futures import ThreadPoolExecutor
import hashlib
import json
from pathlib import Path
import re

from prefab_ids import HEADER, GUID, POINTER

BUILTINS = {b'0000000000000000e000000000000000', b'0000000000000000f000000000000000'}


def audit(project):
    assets = project / 'Assets'
    recovered = assets / 'Recovered'
    owners = {}
    duplicates = []
    metadata = sorted(assets.rglob('*.meta'))
    with ThreadPoolExecutor(max_workers=12) as workers:
        contents = list(workers.map(Path.read_bytes, metadata))
    for meta, content in zip(metadata, contents):
        match = GUID.search(content)
        if not match:
            continue
        path = meta.with_suffix('')
        if b'folderAsset: yes' in content:
            continue
        guid = match[1]
        if guid in owners:
            duplicates.append([str(owners[guid][0].relative_to(assets)), str(path.relative_to(assets))])
        owners[guid] = (path, content)
    declared = {}
    sources = {}
    hashes = []
    candidates = [(guid, path, meta) for guid, (path, meta) in owners.items()
                  if recovered in path.parents and path.suffix != '.cs']
    with ThreadPoolExecutor(max_workers=12) as workers:
        payloads = list(workers.map(Path.read_bytes, (p for _, p, _ in candidates)))
    for (guid, path, meta), raw in zip(candidates, payloads):
        relative = path.relative_to(assets).as_posix()
        hashes.append(hashlib.sha256(raw).hexdigest() + '  ' + relative)
        hashes.append(hashlib.sha256(meta).hexdigest() + '  ' + relative + '.meta')
        if raw.lstrip(b'\xef\xbb\xbf').startswith(b'%YAML'):
            declared[guid] = {node[1] for node in HEADER.findall(raw)}
            # Keep pointer rows only, not mesh and texture payloads.
            sources[guid] = list(POINTER.findall(raw))
    subassets = dict(declared)
    importer_ids = {'.cs': b'11500000', '.shader': b'4800000', '.ogg': b'8300000'}
    for guid, (path, _) in owners.items():
        if path.suffix in importer_ids:
            subassets[guid] = {importer_ids[path.suffix]}
    missing, invalid_local, invalid_subasset = defaultdict(Counter), defaultdict(Counter), defaultdict(Counter)
    occurrences = Counter()
    empty_scripts = 0
    script_guids = set()
    for owner, pointers in sources.items():
        source = owners[owner][0]
        rel = source.relative_to(assets).as_posix()
        if source.suffix in ('.unity', '.prefab', '.guiskin'):
            raw = source.read_bytes()
            empty_scripts += len(re.findall(rb'^  m_Script: \{fileID: 0\}', raw, re.M))
            script_guids.update(re.findall(rb'^  m_Script: \{fileID: 11500000, guid: ([a-f0-9]{32})', raw, re.M))
        for file_id, target in pointers:
            if target:
                occurrences['external'] += 1
                if target in BUILTINS:
                    occurrences['engine_builtin'] += 1
                elif target not in owners:
                    missing[target.decode()][rel] += 1
                elif file_id != b'0' and target in subassets and file_id not in subassets[target]:
                    invalid_subasset[rel][target.decode() + ':' + file_id.decode()] += 1
            elif file_id != b'0':
                occurrences['local'] += 1
                if file_id not in declared[owner]:
                    invalid_local[rel][file_id.decode()] += 1
    report = {'basis': 'on-disk project YAML and .meta files, before Unity Editor import',
              'scenes': len(list(recovered.rglob('*.unity'))), 'prefabs': len(list(recovered.rglob('*.prefab'))),
              'yaml_assets': len(declared), 'pointer_occurrences': occurrences,
              'referenced_script_guids': len(script_guids),
              'unbound_script_components': empty_scripts, 'duplicate_asset_guids': duplicates,
              'unresolved_external_guids': missing, 'unresolved_local_ids': invalid_local,
              'unresolved_external_subasset_ids': invalid_subasset}
    return report, sorted(hashes)


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('project', type=Path)
    parser.add_argument('out', type=Path)
    args = parser.parse_args()
    report, hashes = audit(args.project)
    args.out.mkdir(parents=True, exist_ok=True)
    (args.out / 'project-links.json').write_text(json.dumps(report, indent=2, ensure_ascii=False) + '\n', encoding='utf-8')
    (args.out / 'asset-files.sha256').write_text('\n'.join(hashes) + '\n', encoding='utf-8')
    print(json.dumps({k: (len(v) if k.startswith('unresolved') else v) for k, v in report.items()}))
