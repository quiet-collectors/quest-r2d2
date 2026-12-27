"""Compare mission ranks in the original and two unmodified Windows game assemblies."""
import argparse
from collections import Counter
from hashlib import sha256
import json
import os
from pathlib import Path
import shutil
import subprocess
import sys
from zipfile import ZipFile

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE.parent / 'profile-tests'))
import run as originals

# Each assembly runs in its own process. The legacy Strings type is internal.
DRIVER = r'''
using System;
using System.IO;
using System.Collections.Generic;

class TestRanks
{
    static void Main()
    {
        var assembly = typeof(CharacterProgress).Assembly;
        var strings = assembly.GetType("Strings", true);
        var keys = assembly.GetType("StringConsts", true);
        strings.GetMethod("LoadFromStream").Invoke(null, new object[] { File.ReadAllBytes("config.xml") });
        foreach (string key in File.ReadAllLines("keys.txt"))
            Console.WriteLine(strings.GetMethod("Get").Invoke(null, new object[] { Enum.Parse(keys, key) }));

        PlayerSession.Clear();
        using (var output = new StreamWriter("ranks.txt"))
        for (int hero = 0; hero < 4; hero++)
        {
            PlayerSession.selectedCharacter = hero;
            var character = PlayerSession.characterPrg[hero];
            var reachable = new HashSet<int> { 0 };
            // Winning a new mission always increases the mask, so this visits
            // every state allowed by the game's unlock rules in a single pass.
            for (int mask = 0; mask < 32768; mask++)
            {
                for (int n = 0; n < 15; n++)
                    character.levelProgress[n].won = (mask & (1 << n)) != 0;
                bool legal = reachable.Contains(mask);
                output.WriteLine((legal ? "+" : "-") + character.GetRankName());
                if (!legal) continue;
                for (int n = 1; n <= 15; n++)
                    if (!character.WonLevel(n) && LevelUnLockRules.GetLevelStatus(n) == LevelStatus.AVAILABLE)
                        reachable.Add(mask | (1 << (n - 1)));
            }
        }
    }
}
'''

LABELS = dict(INITIATE='INITIATE', WARRIOR='APPRENTICE', GUARDIAN='KNIGHT', SENTINEL='COMMANDER',
              KNIGHT='GENERAL', CHAMPION='MASTER', MASTER='GRAND MASTER')
THRESHOLDS = (0, 1, 3, 5, 7, 9, 13)
SAMPLES = (0, 2, 1, 3, 11, 7, 31, 127, 511, 8191, 32767)


def run_matrix(folder, config, player=None, corrected=False):
    folder.mkdir()
    fx = Path(os.environ['WINDIR']) / 'Microsoft.NET/Framework/v4.0.30319'
    csc = [fx / 'csc.exe', '/nologo']
    if player is None:
        dll = folder / (originals.ASSEMBLY_NAME + '.dll')
        dll.write_bytes(originals.original_assembly())
        subprocess.run(csc + ['/target:library', '/out:UnityEngine.dll', originals.HERE / 'UnityLogStub.cs'],
                       cwd=folder, check=True)
    else:
        data = player.resolve().with_name(player.stem + '_Data')
        if (data / 'StreamingAssets/Quest/config.xml').read_bytes() != config:
            raise ValueError('The Windows string table differs from the original archive')
        dll = folder / 'Assembly-CSharp.dll'
        for name in (dll.name, 'UnityEngine.CoreModule.dll', 'netstandard.dll'):
            shutil.copyfile(data / 'Managed' / name, folder / name)
        csc.append('/r:' + str(fx / 'netstandard.dll'))

    (folder / 'TestRanks.cs').write_text(DRIVER, encoding='utf-8')
    (folder / 'keys.txt').write_text('\n'.join(LABELS), encoding='ascii')
    (folder / 'config.xml').write_bytes(config)
    subprocess.run(csc + ['/platform:x86', '/out:TestRanks.exe', '/r:' + dll.name, 'TestRanks.cs'],
                   cwd=folder, check=True)
    labels = subprocess.check_output([folder / 'TestRanks.exe'], cwd=folder, text=True).splitlines()
    if labels != list(LABELS.values()):
        raise ValueError(f'Unexpected rank strings {labels}')
    rows = (folder / 'ranks.txt').read_text(encoding='utf-8').splitlines()
    if len(rows) != 4 * 32768:
        raise ValueError('Incomplete rank output')
    legal, counts, all_counts, samples = set(), Counter(), Counter(), {}
    for i, row in enumerate(rows):
        hero, mask = divmod(i, 32768)
        # An eligible higher mission overrides all lower thresholds.
        expected = labels[0]
        for threshold, name in zip(THRESHOLDS[1:], labels[1:]):
            if (corrected or threshold != 1) and mask & (1 << (threshold - 1)):
                expected = name
        if row != rows[mask] or row not in ('+' + expected, '-' + expected):
            raise ValueError(f'Hero {hero}, flags {mask}, expected {expected}, got {row}')
        all_counts[row[1:]] += 1
        if row.startswith('+'):
            legal.add(i)
            counts[row[1:]] += 1
        if hero == 0 and mask in SAMPLES:
            if i not in legal:
                raise ValueError(f'Unreachable sample {mask}')
            samples[str([n + 1 for n in range(15) if mask & (1 << n)])] = row[1:]
    if len(legal) != 92 or counts['APPRENTICE'] != (12 if corrected else 0):
        raise ValueError(f'Unexpected reachable counts {counts}')
    return dict(assembly_sha256=sha256(dll.read_bytes()).hexdigest(), states=len(rows),
                all_ranks=dict(all_counts), reachable=len(legal), reachable_ranks=dict(counts),
                wins_to_rank=samples), legal


def main(previous, current, scratch):
    scratch = scratch.resolve()
    scratch.mkdir(parents=True)
    with ZipFile(originals.GAME_ZIP) as archive:
        member, = [p for p in archive.namelist() if p.endswith('/config.xml')]
        config = archive.read(member)
    original, legal = run_matrix(scratch / 'original', config)
    prior, before = run_matrix(scratch / 'previous', config, previous)
    updated, after = run_matrix(scratch / 'current', config, current, True)
    if legal != before or before != after:
        raise ValueError('Reachable states changed')
    report = dict(status='PASS', scope='Desktop CLR. All 15-bit win sets per hero, four heroes per DLL. '
                  'Reachability from LevelUnLockRules with debug unlocks off. No save or scene access.',
                  game_archive_sha256=originals.GAME_ZIP_SHA, config_sha256=sha256(config).hexdigest(),
                  labels=LABELS, original=original, previous=prior, current=updated)
    (scratch / 'receipt.json').write_text(json.dumps(report, indent=2) + '\n', encoding='utf-8', newline='\n')
    print('PASS', updated['states'], 'states per assembly, reachable counts', updated['reachable_ranks'])


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    for key in ('previous', 'current', 'scratch'):
        parser.add_argument('--' + key, required=True, type=Path)
    main(**vars(parser.parse_args()))
