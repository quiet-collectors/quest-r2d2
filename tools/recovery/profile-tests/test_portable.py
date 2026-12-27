"""Exercise portable startup and migration with disposable Windows folders."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import stat
import subprocess

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[2]
STORE = ROOT / 'unity-project/Assets/Quest/Persistence/CampaignProfileStore.cs'
FIXTURE = (ROOT / 'evidence/2026-12-11/stage2-player'
           / 'player11-objective-save-reload/campaign.xml')
NAMES = ('campaign.xml', 'campaign.xml.bak')


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def snapshot(directory):
    return {p.name: (digest(p), p.stat().st_mtime_ns, p.stat().st_ino)
            for p in directory.glob('campaign.xml*') if p.is_file()}


def run(scratch):
    scratch = scratch.resolve()
    scratch.mkdir(parents=True, exist_ok=False)
    csc = Path(os.environ['WINDIR']) / 'Microsoft.NET/Framework64/v4.0.30319/csc.exe'
    harness = HERE / 'PortableSessions.cs'
    exe = scratch / 'PortableSessions.exe'
    subprocess.run([csc, '/nologo', '/platform:x64', '/out:' + exe.name, '/r:System.Xml.Linq.dll',
                    STORE, harness], cwd=scratch, check=True)

    if digest(FIXTURE) != 'a465c6d28d91fb39828d6656cdbc85ec9860e559361978164825d85092d84458':
        raise ValueError('Unexpected objective fixture')
    first = FIXTURE.read_bytes()
    second = first.replace(b'scr="1944"', b'scr="5450"')
    future = first.replace(b'schemaVersion="1"', b'schemaVersion="99"')
    broken = b'<truncated'
    results = []

    def seed(folder, pair):
        for name, contents in zip(NAMES, pair):
            if contents is not None:
                folder.mkdir(parents=True, exist_ok=True)
                (folder / name).write_bytes(contents)

    def check(label, old=(), portable=(), *, expected, mode='open', files=None, reuse=None):
        case = scratch / (reuse or label) / 'Архив игры'
        case.mkdir(parents=True, exist_ok=bool(reuse))
        legacy, saves = case / 'Legacy', case / 'Game/Saves'
        seed(legacy, old)
        seed(saves, portable)
        if mode == 'obstruction':
            saves.parent.mkdir(parents=True)
            saves.write_bytes(b'keep')
        if mode == 'legacy-write':
            (legacy / 'campaign.xml.lock').touch()
        readonly = {'old-readonly': legacy / NAMES[0], 'readonly': saves / NAMES[0],
                    'readonly-backup': saves / NAMES[1]}.get(mode)
        before, previous = snapshot(legacy), snapshot(saves)
        if readonly:
            readonly.chmod(stat.S_IREAD)
        try:
            child = subprocess.run([exe, mode], cwd=case, capture_output=True, text=True, timeout=20)
        finally:
            if readonly:
                readonly.chmod(stat.S_IWRITE)
        message = child.stdout.strip()
        if child.returncode != (19 if expected == 'blocked' else 0) or message.split(' ')[0] != expected.split(' ')[0]:
            raise ValueError((label, child.returncode, message, child.stderr))
        if expected != 'blocked' and expected != message:
            raise ValueError((label, message))
        if snapshot(legacy) != before:
            raise ValueError('Changed legacy data in ' + label)
        if files is None:
            if snapshot(saves) != previous:
                raise ValueError('Changed portable data in ' + label)
        elif tuple((saves / name).read_bytes() if (saves / name).exists() else None for name in NAMES) != files:
            raise ValueError('Wrong campaign bytes or generation in ' + label)
        if mode == 'obstruction' and saves.read_bytes() != b'keep':
            raise ValueError('Overwrote a file named Saves')
        if list(saves.glob('*.tmp')):
            raise ValueError('Temporary files left in ' + label)
        results.append(dict(case=label, result=message, exit=child.returncode))

    check('fresh', expected='empty')
    check('only-primary', (first,), expected='primary 1944', files=(first, None))
    check('two-generations', (second, first), expected='primary 5450', files=(second, first))
    check('conflict-after-import', (first,), expected='primary 5450', reuse='two-generations')
    check('damaged-source', (broken, first), expected='backup 1944', files=(None, first))
    check('missing-source-primary', (None, first), expected='backup 1944', files=(None, first))
    check('damaged-backup', (second, broken), expected='primary 5450', files=(second, None))
    check('source-readonly', (first,), expected='primary 1944', mode='old-readonly', files=(first, None))
    check('dest-readonly', (second,), (first,), expected='blocked', mode='readonly')
    check('dest-readonly-backup', (second,), (first, second), expected='blocked', mode='readonly-backup')
    check('invalid-source', (broken, broken), expected='blocked')
    check('future-source', (future, first), expected='blocked')
    check('portable-wins', (second,), (first,), expected='primary 1944')
    check('portable-backup-wins', (second,), (None, first), expected='backup 1944')
    check('portable-recovery', (second,), (broken, first), expected='backup 1944')
    check('bad-portable', (second,), (broken, broken), expected='blocked')
    check('future-portable', (second,), (future, first), expected='blocked')
    check('session-busy', (first,), expected='blocked', mode='busy')
    check('write-in-progress', (first,), expected='blocked', mode='legacy-write')
    check('legacy-busy', (first,), expected='blocked', mode='legacy-lock')
    check('legacy-released', expected='primary 1944', files=(first, None), reuse='legacy-busy')
    check('independent', (second,), (first,), expected='primary 1944', mode='legacy-lock')
    check('obstruction', (first,), expected='blocked', mode='obstruction')
    check('advance', (second, first), expected='primary 5450', mode='advance',
          files=(second.replace(b'scr="5450"', b'scr="7800"'), second))
    check('reload', expected='primary 7800', reuse='advance')

    receipt = dict(status='PASS', scope='Windows x64 desktop CLR, synthetic files and fresh processes. '
                   'Lock conflicts use exclusive file handles. No Unity player or real profile.',
                   campaign_store_sha256=digest(STORE), fixture_sha256=digest(FIXTURE),
                   legacy_xml_unchanged=True, cases=results)
    (scratch / 'receipt.json').write_text(json.dumps(receipt, indent=2) + '\n', encoding='utf-8', newline='\n')
    print('PASS', len(results), 'portable campaign scenarios')


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--scratch', type=Path, required=True, help='A new test directory')
    run(parser.parse_args().scratch)
