"""Exercise the local campaign store in separate processes using the original game DLL."""
import argparse
from datetime import datetime, timezone
import hashlib
import json
import os
from pathlib import Path
import subprocess
import sys
import tempfile

HERE = Path(__file__).resolve().parent
REPO = HERE.parents[2]
sys.path.insert(0, str(REPO / 'tools/instrumentation'))
import legacy_bundle

GAME_ZIP = REPO / 'legacy/originals/d66ca361-8381-2257-70e7-1157e1ef6bd2-1711285296243.zip'
STORE = REPO / 'unity-project/Assets/Quest/Persistence/CampaignProfileStore.cs'
GAME_ZIP_SHA = 'a1e36ee241918a9fd69095d0dedfc250e2d06377ef00cb21973372e79146e0d6'
# This is the assembly identity embedded in the original PE metadata.
ASSEMBLY_NAME = 'c7123d452d066408a96ee4bbe9d233ae'


def sha256(data):
    return hashlib.sha256(data).hexdigest()


def require(condition, description):
    if not condition:
        raise ValueError(description)


def original_assembly():
    require(sha256(GAME_ZIP.read_bytes()) == GAME_ZIP_SHA, 'Unexpected game archive')
    bundle = legacy_bundle.read(GAME_ZIP)
    require(sha256(bundle) == legacy_bundle.SOURCE_SHA, 'Unexpected UnityWeb bundle')
    _, raw, entries, _, _ = legacy_bundle.unpack(bundle)
    member = next(item for item in entries if item['name'] == 'Assembly - CSharp.dll')
    assembly = raw[member['offset']:member['offset'] + member['size']]
    require(sha256(assembly) == legacy_bundle.DLL_SHA, 'Unexpected game assembly')
    return assembly


def compile_harness(directory):
    csc = Path(os.environ['WINDIR']) / 'Microsoft.NET/Framework/v4.0.30319/csc.exe'
    assembly = directory / (ASSEMBLY_NAME + '.dll')
    assembly.write_bytes(original_assembly())
    subprocess.run([csc, '/nologo', '/target:library', '/out:UnityEngine.dll', HERE / 'UnityLogStub.cs'],
                   cwd=directory, check=True)
    subprocess.run([csc, '/nologo', '/platform:x86', '/out:RoundTrip.exe', '/r:System.Xml.Linq.dll',
                    '/r:' + str(assembly), STORE, HERE / 'RoundTrip.cs'], cwd=directory, check=True)


def run():
    work = REPO / 'work'
    work.mkdir(exist_ok=True)
    directory = Path(tempfile.mkdtemp(prefix='campaign-roundtrip-', dir=work))
    compile_harness(directory)
    profile = directory / 'profile'
    primary = profile / 'campaign.xml'
    backup = profile / 'campaign.xml.bak'
    phases = []

    def phase(name):
        process = subprocess.run([directory / 'RoundTrip.exe', name, profile], cwd=directory,
                                 check=True, text=True, stdout=subprocess.PIPE)
        line = process.stdout.strip()
        require(line.startswith('PASS ' + name + ' pid='), 'Missing phase result: ' + line)
        phases.append({'phase': name, 'pid': int(line.rsplit('=', 1)[1])})

    phase('seed')
    generation_one = primary.read_bytes()
    phase('advance')
    generation_two = primary.read_bytes()
    require(generation_one != generation_two, 'The second mission did not change the stored campaign')
    require(backup.read_bytes() == generation_one, 'The backup should contain the previous campaign')
    phase('verify-primary')

    damaged = b'<truncated-test-profile'
    primary.write_bytes(damaged)
    phase('recover')
    archived = list(profile.glob('campaign.xml.damaged-*'))
    require(len(archived) == 1 and archived[0].read_bytes() == damaged,
            'Repair did not retain the damaged primary')
    require(backup.read_bytes() == generation_one and primary.read_bytes() == generation_two,
            'Repair lost the last valid backup or produced unexpected progress')
    phase('verify-repair')

    primary.write_bytes(damaged)
    broken_backup = b'<playerPrg/>'  # well-formed XML, missing all campaign slots
    backup.write_bytes(broken_backup)
    phase('refuse-corruption')
    require(primary.read_bytes() == damaged and backup.read_bytes() == broken_backup,
            'Corrupt user files were overwritten')

    return {'status': 'PASS', 'finished_utc': datetime.now(timezone.utc).isoformat(),
            'host': 'Windows .NET Framework x86 console', 'assembly_name': ASSEMBLY_NAME,
            'game_archive_sha256': GAME_ZIP_SHA, 'game_assembly_sha256': legacy_bundle.DLL_SHA,
            'campaign_store_source_sha256': sha256(STORE.read_bytes()), 'processes': phases,
            'original_campaign_roundtrip': '4 characters, 15 slots each, mission wins, scores, brick, counters, all upgrade types',
            'original_unlock_rule': 'mission 3 becomes available when missions 1 and 2 have been won',
            'backup_recovery': 'generation 1 restored, damaged primary and good backup retained, generation 2 re-saved and reloaded',
            'both_invalid': 'Load and Save refused, both files retained byte-for-byte',
            'generation_one_sha256': sha256(generation_one), 'generation_two_sha256': sha256(generation_two),
            'scope': 'Original campaign serialization and local file persistence. Synthetic gameplay state. No Unity scene, victory callback or standalone player ran.'}


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--report', type=Path, help='optional JSON report path')
    args = parser.parse_args()
    output = json.dumps(run(), indent=2) + '\n'
    if args.report:
        args.report.parent.mkdir(parents=True, exist_ok=True)
        args.report.write_text(output, encoding='utf-8')
    print(output, end='')
