"""Exercise battle damage, kill attribution, crystal awards and mission 3 results on both sides."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import re
import subprocess

from test_campaign import prepare_player


def check_rows(hero, rows):
    # Counts from the same ten visits in evidence/2026-12-27/windows-018-audit/damage.json.
    roster = {
        1: [(19, 0), (15, 3), (14, 6), (16, 7), (17, 0)],
        2: [(19, 0), (10, 5), (17, 6), (14, 6), (17, 0)],
    }
    if [(r['mission'], r['step']) for r in rows] != [(2, 2), (4, 3), (5, 1), (5, 3), (3, 2)]:
        raise ValueError('Unexpected battle coverage')
    if [(r['ordinary'], r['above100']) for r in rows] != roster[hero]:
        raise ValueError('Health fixtures differ from the audited rosters')
    for row, allies in zip(rows, (0, 0, 0, 2, 1)):
        control = row['mission'] in (2, 4)
        if row['enemyControl'] != control or row['allies'] != allies:
            raise ValueError(f'Unexpected ally coverage: {row}')
        if allies and (row['allyHP'], row['allyAfterHit']) != (400, 380):
            raise ValueError(f'Ally took the wrong damage: {row}')
        deltas = (row['livingBefore'] - row['livingAfter'], row['killsAfter'] - row['killsBefore'],
                  row['itemDelta'], row['pointDelta'])
        expected = (1, 1, 1, 75) if control else (0, 0, 0, 0)
        correct_percent = (row['percentAfter'] > row['percentBefore'] if control
                           else row['percentAfter'] == row['percentBefore'])
        if deltas != expected or not correct_percent:
            raise ValueError(f'Unexpected enemy, kill, crystal, point or completion delta: {row}')


def main(args):
    scratch, game, product, receipt = prepare_player(args, 'BattleHealthProbe.cs.txt', 'BattleHealthProbe')
    receipt['scope'] = ('Direct room selection and 20 HP hits on full-health enemies and released allies. '
                        'Enemy controls use overkill and a repeated hit. Missions 3 and 5 use lethal damage '
                        'on allies. Mission 3 uses the building and exit handlers to verify the results UI. '
                        'Headless, no manual traversal or aiming.')
    for hero in (1, 2):
        log = scratch / f'hero{hero}.log'
        env = dict(os.environ, QUEST_TEST_PRODUCT=product, QUEST_TEST_HERO=str(hero))
        run = subprocess.run([str(game / args.player.name), '-batchmode', '-nographics', '-logFile', str(log)],
                             cwd=game, env=env, timeout=420, creationflags=subprocess.CREATE_NO_WINDOW)
        raw = log.read_bytes()
        lines = raw.decode('utf-8', errors='replace').splitlines()
        if run.returncode or any(re.match(r'^\w+Exception:', line) for line in lines):
            raise RuntimeError(f'Battle probe failed. Inspect {log}')
        rows = [json.loads(line.removeprefix('[BattleRoom] ')) for line in lines if line.startswith('[BattleRoom] ')]
        check_rows(hero, rows)
        win, = (line for line in lines if line.startswith('[BattleWin] '))
        if not re.fullmatch(rf'\[BattleWin\] hero={hero} mission=3 enemiesAlive=17 kills=0 items=0 completion=0 % score=[1-9]\d*', win):
            raise ValueError(f'Unexpected result: {win}')
        receipt['executions'].append(dict(hero=hero, exit=run.returncode, rooms=rows, result=win,
                                          log_sha256=hashlib.sha256(raw).hexdigest()))
        print(win, flush=True)
    rooms = [row for run in receipt['executions'] for row in run['rooms']]
    receipt['summary'] = {key: sum(row[key] for row in rooms) for key in ('ordinary', 'above100', 'allies', 'enemyControl')}
    (scratch / 'receipt.json').write_text(json.dumps(receipt, indent=2) + '\n', encoding='utf-8', newline='\n')
    print(receipt['summary'])


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    for key in ('project', 'editor', 'player', 'scratch'):
        parser.add_argument('--' + key, type=Path, required=True)
    main(parser.parse_args())
