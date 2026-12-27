"""Verify and package one clean Windows player plus the four acceptance kit files."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import tempfile
from zipfile import ZIP_DEFLATED, ZipFile, ZipInfo

KIT = ('Profile.ps1', 'README.md', 'Run-Standalone.ps1', 'Start.cmd')
ROOT = 'QuestForR2D2/'
REQUIRED = {'QuestForR2D2.exe', 'UnityPlayer.dll', 'QuestForR2D2_Data/Managed/Assembly-CSharp.dll',
            'QuestForR2D2_Data/StreamingAssets/Quest/config.xml'}


def digest(path):
    with path.open('rb') as f:
        return hashlib.file_digest(f, 'sha256').hexdigest()


def files(folder):
    result = {}
    for path in folder.rglob('*'):
        if path.is_symlink() or path.is_junction():
            raise ValueError(f'Unexpected redirected path {path}')
        if path.is_file():
            result[path.relative_to(folder).as_posix()] = path
    return result


def guard(path, previous):
    if path.exists() and (previous is None or digest(path) != previous):
        raise FileExistsError(f'Output already exists with unverified contents: {path}')
    if previous is not None and not path.exists():
        raise FileNotFoundError(f'Expected previous archive {path}')


def package(build, product, kit, archive, report, label, link, previous=None):
    guard(archive, previous)
    if link:
        guard(link, previous)
    if report.exists():
        raise FileExistsError(report)
    expected = files(build)
    if any(path.split('/', 1)[0].casefold() == 'saves' for path in expected):
        raise ValueError('Refusing to package a player with private Saves files')
    if not REQUIRED.issubset(expected):
        raise ValueError('Selected directory is missing Windows player files')
    if set(files(kit)) != set(KIT):
        raise ValueError('Unexpected acceptance kit file set')
    expected.update({'Acceptance/' + name: kit / name for name in KIT})
    actual = files(product)
    if expected.keys() != actual.keys():
        raise ValueError(f'Distribution differs from the clean build and kit: {expected.keys() ^ actual.keys()}')
    managed = actual['QuestForR2D2_Data/Managed/Assembly-CSharp.dll'].read_bytes()
    if any(probe in managed for probe in (b'QuestSceneProbe', b'QuestInputTrace', b'SplashProbe',
                                          b'FacingProbe', b'BreakablesProbe', b'OptionalProbe', b'RockProbe',
                                          b'AudioPauseProbe', b'CombatAudioProbe', b'CampaignProbe',
                                          b'BattleHealthProbe', b'PauseInputProbe', b'LocalMapProbe', b'SessionProbe')):
        raise ValueError('A diagnostic probe is present in the player assembly')
    archive.parent.mkdir(parents=True, exist_ok=True)
    fd, temp_name = tempfile.mkstemp(prefix=archive.name + '.', suffix='.tmp', dir=archive.parent)
    os.close(fd)
    temp = Path(temp_name)
    rows = {}
    temp_link = None
    try:
        with ZipFile(temp, 'w', compression=ZIP_DEFLATED, compresslevel=5) as target:
            for name in sorted(actual):
                data = actual[name].read_bytes()
                sha = hashlib.sha256(data).hexdigest()
                if sha != digest(expected[name]):
                    raise ValueError(f'Distribution payload differs for {name}')
                info = ZipInfo(ROOT + name, date_time=(1980, 1, 1, 0, 0, 0))
                target.writestr(info, data, compress_type=ZIP_DEFLATED, compresslevel=5)
                rows[name] = {'sha256': sha, 'size': len(data)}
        with ZipFile(temp) as check:
            entries = check.infolist()
            if len(entries) != len(rows) or {e.filename for e in entries} != {ROOT + n for n in rows}:
                raise ValueError('Missing or duplicated ZIP entries')
            for entry in entries:
                with check.open(entry) as stream:
                    # The complete read checks the recorded ZIP CRC as well.
                    got = hashlib.file_digest(stream, 'sha256').hexdigest()
                if got != rows[entry.filename[len(ROOT):]]['sha256']:
                    raise ValueError(f'Archive verification failed for {entry.filename}')
        sha = digest(temp)
        size = temp.stat().st_size
        if link:
            link.parent.mkdir(parents=True, exist_ok=True)
            temp_link = link.parent / temp.name
            os.link(temp, temp_link)
        guard(archive, previous)
        if link:
            guard(link, previous)
        os.replace(temp, archive)
        if link:
            os.replace(temp_link, link)
            if not os.path.samefile(link, archive):
                raise ValueError('Expected the local download path to share the same archive')
        if digest(archive) != sha:
            raise OSError('Published archive digest mismatch')
        record = {'build': label, 'status_at_packaging': 'candidate', 'archive_sha256': sha,
                  'archive_bytes': size, 'verified_members': len(rows), 'acceptance_kit_files': list(KIT),
                  'files': rows}
        report.parent.mkdir(parents=True, exist_ok=True)
        with report.open('x', encoding='utf-8', newline='\n') as f:
            json.dump(record, f, ensure_ascii=False, indent=2)
            f.write('\n')
        print(f'{label}: {len(rows)} members; {size} bytes; SHA256 {sha}')
    finally:
        temp.unlink(missing_ok=True)
        if temp_link:
            temp_link.unlink(missing_ok=True)


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ('build', 'product', 'kit', 'archive', 'report'):
        parser.add_argument(name, type=Path)
    parser.add_argument('--label', required=True)
    parser.add_argument('--download-link', type=Path, help='second local path to the same file on this volume')
    parser.add_argument('--replace-sha256', help='required previous SHA-256 when updating the stable filename')
    args = parser.parse_args()
    package(args.build, args.product, args.kit, args.archive, args.report,
            args.label, args.download_link, args.replace_sha256)
