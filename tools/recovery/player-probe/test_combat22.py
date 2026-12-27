"""Exercise mission 2 deaths, healing station, paused menus and saber reflection on a private Windows player."""

import argparse
import hashlib
import json
import os
from pathlib import Path
import subprocess

from test_campaign import prepare_player


MODES = ('enemy-normal', 'enemy-bers1', 'enemy-bers35', 'enemy-pit', 'enemy-pitmove',
         'station', 'options', 'other', 'field', 'limits')


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ('project', 'editor', 'player', 'scratch'):
        parser.add_argument('--' + name, type=Path, required=True)
    parser.add_argument('--modes', nargs='+', choices=MODES, default=MODES)
    args = parser.parse_args()
    scratch, game, product, receipt = prepare_player(args, 'Combat22Probe.cs.txt', 'Combat22Probe')
    for index, mode in enumerate(args.modes, 1):
        log = scratch / f'{index:02d}-{mode}.log'
        env = dict(os.environ, QUEST_TEST_PRODUCT=product, QUEST_TEST_MODE=mode)
        run = subprocess.run([str(game / args.player.name), '-batchmode', '-nographics', '-logFile', str(log)],
                             cwd=game, env=env, timeout=180, creationflags=subprocess.CREATE_NO_WINDOW)
        lines = log.read_text(encoding='utf-8', errors='replace').splitlines()
        checks = [line for line in lines if line.startswith('[Combat22] ')]
        errors = [line for line in lines if 'Exception:' in line]
        print(mode, *checks, *errors, sep='\n', flush=True)
        receipt['executions'].append(dict(mode=mode, exit=run.returncode, observations=checks,
                                          exception_count=len(errors),
                                          log_sha256=hashlib.sha256(log.read_bytes()).hexdigest()))
        (scratch / 'receipt.json').write_text(json.dumps(receipt, indent=2) + '\n', encoding='utf-8')
        if run.returncode or errors or '[Combat22] PASS ' + mode not in checks:
            raise RuntimeError(f'Combat or station check failed, see {log}')


if __name__ == '__main__':
    main()
