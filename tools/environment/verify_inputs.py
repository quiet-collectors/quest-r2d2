"""Verify supplied archives and their game members against the research manifest."""
import argparse, datetime, hashlib, json, pathlib, zipfile

def sha(data):
    return hashlib.sha256(data).hexdigest()

def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument('--manifest', type=pathlib.Path, required=True)
    p.add_argument('--game', type=pathlib.Path, required=True)
    p.add_argument('--htdocs', type=pathlib.Path, required=True)
    p.add_argument('--runtime', type=pathlib.Path, required=True)
    p.add_argument('--out', type=pathlib.Path, required=True)
    a = p.parse_args(); m = json.loads(a.manifest.read_text(encoding='utf-8-sig'))
    rows = []
    for path, ref in zip((a.game, a.htdocs, a.runtime), m['inputs'][:3]):
        blob = path.read_bytes()
        with zipfile.ZipFile(path) as z:
            crc_error = z.testzip()
            row = dict(path=str(path), size_bytes=len(blob), sha256=sha(blob),
                       expected_sha256=ref['sha256'], zip_crc_error=crc_error,
                       entries=len(z.infolist()), files=sum(not i.is_dir() for i in z.infolist()),
                       unpacked_bytes=sum(i.file_size for i in z.infolist()))
            row['matches'] = row['sha256'] == ref['sha256'] and len(blob) == ref['size_bytes'] and crc_error is None
            if path == a.game:
                row['members'] = []
                for member in m['game_files']:
                    data = z.read(member['path'])
                    row['members'].append(dict(path=member['path'], sha256=sha(data),
                                               size_bytes=len(data), matches=sha(data) == member['sha256'] and len(data) == member['size_bytes']))
        rows.append(row)
    result = dict(captured_at=datetime.datetime.now().astimezone().isoformat(), archives=rows)
    a.out.parent.mkdir(parents=True, exist_ok=True)
    a.out.write_text(json.dumps(result, indent=2), encoding='utf-8')
    print(json.dumps(result, indent=2))
    if not all(r['matches'] and all(i['matches'] for i in r.get('members', [])) for r in rows):
        raise SystemExit(1)

if __name__ == '__main__':
    main()
