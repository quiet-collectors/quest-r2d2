"""Refresh a verified source ZIP from its Git baseline and the current project."""
import argparse
import copy
import hashlib
import json
import os
from pathlib import Path, PurePosixPath
import subprocess
import tempfile
from zipfile import ZIP_DEFLATED, ZipFile, ZipInfo

PROJECT = 'unity-project/'
MEMBER = 'QuestForR2D2/'
ROOTS = ('Assets/', 'Packages/', 'ProjectSettings/')
REQUIRED = {'Packages/packages-lock.json', 'ProjectSettings/ProjectSettings.asset'}


def digest(path):
    with path.open('rb') as stream:
        return hashlib.file_digest(stream, 'sha256').hexdigest()


def paths(repo, arguments):
    cmd = ['git', '-C', str(repo), *arguments, '--', PROJECT]
    names = subprocess.check_output(cmd).decode('utf-8').split('\0')
    return {p[len(PROJECT):] for p in names if p.startswith(PROJECT) and p[len(PROJECT):].startswith(ROOTS)}


def archive_members(archive):
    by_name = {}
    seen = set()
    for info in archive.infolist():
        if not info.filename.startswith(MEMBER):
            raise ValueError(f'Unexpected member {info.filename}')
        name = info.filename[len(MEMBER):]
        rel = PurePosixPath(name)
        if not name.startswith(ROOTS) or '..' in rel.parts or '\\' in name or name.casefold() in seen:
            raise ValueError(f'Unexpected or duplicate archive path {info.filename}')
        seen.add(name.casefold())
        by_name[name] = info
    return by_name


def refresh(repo, baseline, archive_path, baseline_sha, plan_only, report_path, require_clean=False):
    if digest(archive_path) != baseline_sha.lower():
        raise ValueError('The destination ZIP differs from the verified baseline')
    head = subprocess.check_output(['git', '-C', str(repo), 'rev-parse', 'HEAD']).decode().strip()
    status_cmd = ['git', '-C', str(repo), 'status', '--porcelain', '-z', '--untracked-files=all', '--', PROJECT]
    dirty = bool(subprocess.check_output(status_cmd))
    if require_clean and dirty:
        raise ValueError('Current project has uncommitted changes')
    baseline_paths = paths(repo, ['ls-tree', '-r', '-z', '--name-only', baseline])
    affected = paths(repo, ['diff', '-z', '--no-renames', '--name-only', baseline])
    affected.update(paths(repo, ['ls-files', '-z', '--others', '--exclude-standard']))
    project = repo / PROJECT
    removed = {p for p in affected if not (project / p).is_file()}
    updated = affected - removed
    expected = (baseline_paths - removed) | updated
    if not REQUIRED.issubset(expected):
        raise ValueError('Project lacks the editor-generated package lock or player settings')
    with ZipFile(archive_path) as source:
        original = archive_members(source)
        if original.keys() != baseline_paths:
            raise ValueError('The verified baseline ZIP and commit differ in membership')
    report = {'baseline_commit': baseline, 'baseline_sha256': baseline_sha.lower(),
              'target_head': head, 'target_project_clean': not dirty,
              'baseline_members': len(original), 'members': len(expected),
              'updated': {p: digest(project / p) for p in sorted(updated)}, 'removed': sorted(removed)}
    if plan_only:
        return report
    if report_path and report_path.exists():
        raise FileExistsError(report_path)
    if not affected:
        raise ValueError('No project changes since the baseline')
    fd, scratch = tempfile.mkstemp(dir=archive_path.parent, prefix=archive_path.name + '.', suffix='.tmp')
    os.close(fd)
    temporary = Path(scratch)
    try:
        member_sha = {}
        with ZipFile(archive_path) as source, ZipFile(temporary, 'w', compression=ZIP_DEFLATED, compresslevel=5) as target:
            originals = archive_members(source)
            for name in sorted(expected):
                if name in updated:
                    data = (project / name).read_bytes()
                    info = copy.copy(originals[name]) if name in originals else ZipInfo.from_file(project / name, MEMBER + name)
                else:
                    info = copy.copy(originals[name])
                    data = source.read(originals[name])
                member_sha[name] = hashlib.sha256(data).hexdigest()
                if name in updated and member_sha[name] != report['updated'][name]:
                    raise ValueError(f'Source changed while packaging {name}')
                target.writestr(info, data, compress_type=ZIP_DEFLATED, compresslevel=5)
        with ZipFile(temporary) as check:
            members = archive_members(check)
            if members.keys() != expected or len(members) != len(member_sha):
                raise ValueError('Incomplete replacement ZIP')
            for name, info in members.items():
                # Reading an entry checks its recorded CRC. The SHA also verifies the chosen payload.
                if hashlib.sha256(check.read(info)).hexdigest() != member_sha[name]:
                    raise ValueError(f'Replacement ZIP has different bytes for {name}')
        if digest(archive_path) != report['baseline_sha256']:
            raise ValueError('Destination changed during the refresh')
        if require_clean and (subprocess.check_output(status_cmd) or
                subprocess.check_output(['git', '-C', str(repo), 'rev-parse', 'HEAD']).decode().strip() != head):
            raise ValueError('Target commit or project changed during the refresh')
        report['archive_sha256'] = digest(temporary)
        report['archive_bytes'] = temporary.stat().st_size
        report['verified_crc_and_sha256_members'] = len(member_sha)
        os.replace(temporary, archive_path)
        if digest(archive_path) != report['archive_sha256']:
            raise OSError('Published archive digest mismatch')
        if report_path:
            report_path.parent.mkdir(parents=True, exist_ok=True)
            with report_path.open('x', encoding='utf-8', newline='\n') as stream:
                json.dump(report, stream, ensure_ascii=False, indent=2)
                stream.write('\n')
        return report
    finally:
        temporary.unlink(missing_ok=True)


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('archive', type=Path)
    parser.add_argument('--repo', type=Path, default=Path(__file__).resolve().parents[2])
    parser.add_argument('--baseline', required=True, help='commit whose project matched the existing ZIP')
    parser.add_argument('--expected-sha256', required=True)
    parser.add_argument('--plan', action='store_true', help='check and list changes; leave the archive untouched')
    parser.add_argument('--require-clean', action='store_true', help='pin the source ZIP to the current project commit')
    parser.add_argument('--report', type=Path, help='write a new JSON receipt after a successful refresh')
    args = parser.parse_args()
    result = refresh(args.repo.resolve(), args.baseline, args.archive, args.expected_sha256, args.plan, args.report,
                     args.require_clean)
    print(json.dumps(result, ensure_ascii=True, indent=2))
