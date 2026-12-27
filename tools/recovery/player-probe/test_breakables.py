"""Measure all active damageable props and linked debris over both campaigns in private D3D11 players."""
import argparse
from collections import Counter, defaultdict
import hashlib
import json
import os
from pathlib import Path
import subprocess

from test_campaign import prepare_player


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def inspect(scratch, receipt, baseline):
    rows = []
    visits = Counter()
    runs = []
    for hero, team, expected in ((1, 'Republic', 701), (2, 'Separatists', 707)):
        log = scratch / f'hero{hero}.log'
        lines = log.read_text(encoding='utf-8', errors='replace').splitlines()
        rooms = [s.split()[1] for s in lines if s.startswith('[BreakageRoom] ')]
        hits = [dict(json.loads(s.removeprefix('[Breakage] ')), team=team)
                for s in lines if s.startswith('[Breakage] ')]
        if ('[BreakageTest] PASS' not in lines or 'Forcing GfxDevice: Direct3D 11' not in lines
                or len(rooms) != 43 or len(hits) != expected or any('Exception:' in s for s in lines)):
            raise ValueError(f'Unexpected coverage or error in {log}')
        rows.extend(hits)
        visits.update(rooms)
        runs.append(dict(team=team, hero=hero, visits=len(rooms), effects=len(hits),
                         log_sha256=sha(log), managed_exceptions=0))
    persisted = Counter((r['room'], r['prop']) for r in rows if r['survived'])
    expected = Counter({('room_12_pl', 'rock'): 4, ('room_13_pl', 'rock'): 4, ('room_17_pl', 'rock'): 4,
                        ('room_16_pl', 'obj_5_ant'): 1, ('room_17_pl', 'obj_5_ant'): 1})
    if persisted != (expected if baseline else Counter()):
        raise ValueError(f'Unexpected survivors {persisted}')
    groups = defaultdict(list)
    problem_cases = []
    for row in rows:
        alpha = row['fadeAlpha']
        if (row['bricks'] != 9 or row['moving'] != 9 or not row['sourceHidden']
                or (row['prop'] == 'rock' and not row['gemAtRock'])
                or not (alpha == 1 if row['survived'] else .4 < alpha < .6)):
            raise ValueError(f'Unexpected breakage behavior {row}')
        groups[row['prop'], row['mesh'], row['effect']].append(row)
        if row['prop'] in ('rock', 'obj_5_ant'):
            problem_cases.append(row)
    if len(problem_cases) != 14 or len(visits) != 22:
        raise ValueError('Incomplete case set')
    variants = []
    for (prop, mesh, effect), samples in sorted(groups.items()):
        variants.append(dict(prop=prop, mesh=mesh, effect=effect, samples=len(samples),
                             survivors=sum(s['survived'] for s in samples)))
    result = dict(receipt, executions=runs, control=baseline, visits_by_room=dict(sorted(visits.items())),
                  scope='Per room visit, apply lethal damage to active collidable BreakableObjects and to '
                        'each ObjDestroyMultiple hub. Also follow linked ObjDestroy antennas. '
                        'The driver selects room indices directly and retains game-side activation. '
                        'No traversal, aiming, non-colliding visors or standalone decorative trim.',
                  clock='30 simulation frames per second. Sample motion to frame 20, source visibility and '
                        'rock drops at frame 7, first brick material alpha at frame 75, surviving clones at frame 113.',
                  effects=len(rows), branches=dict(Counter(r['type'] for r in rows)),
                  distinct_names=len({r['prop'] for r in rows}), variants=variants,
                  all_nine_bricks_moved=True, rock_drops=sum(r['gemAtRock'] for r in rows),
                  survivors=sum(persisted.values()), rock_and_antenna_cases=problem_cases)
    (scratch / 'receipt.json').write_text(json.dumps(result, indent=2) + '\n', encoding='utf-8', newline='\n')
    print(f"{len(rows)} effects, {len(variants)} variants, {result['distinct_names']} names, "
          f"{result['rock_drops']} rock drops, {result['survivors']} survivors.")


def main(args):
    sources = []
    if args.source_project:
        relative = 'Assets/Recovered/Scripts/CSharp/BreakableObject.cs'
        sources.append((relative, args.source_project / relative))
    scratch, game, product, receipt = prepare_player(args, 'BreakablesProbe.cs.txt', 'BreakablesProbe', sources)
    receipt['source_overrides'] = {name: sha(path) for name, path in sources}
    for hero in (1, 2):
        log = scratch / f'hero{hero}.log'
        env = dict(os.environ, QUEST_TEST_PRODUCT=product, QUEST_TEST_HERO=str(hero))
        subprocess.run([str(game / args.player.name), '-batchmode', '-force-d3d11',
                        '-screen-width', '400', '-screen-height', '250', '-logFile', str(log)],
                       env=env, cwd=game, timeout=300, check=True, creationflags=subprocess.CREATE_NO_WINDOW)
        print(f'Finished hero {hero}', flush=True)
    inspect(scratch, receipt, args.baseline)


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    for key in ('project', 'editor', 'player', 'scratch'):
        parser.add_argument('--' + key, required=True, type=Path)
    parser.add_argument('--source-project', type=Path, help='Override only BreakableObject.cs for an A/B test.')
    parser.add_argument('--baseline', action='store_true', help='Expect the 14 persistent effects in ver. 0.15.')
    main(parser.parse_args())
