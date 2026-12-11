"""Exercise the room-start callbacks, active character and camera on additional campaign routes."""
import argparse
import json
import os
from pathlib import Path
import re
import subprocess
from test_campaign import prepare_player


def main(args):
    scratch, game, product, receipt = prepare_player(args, 'RouteProbe.cs.txt', 'RouteProbe')
    cases = ((0, 10), (1, 15), (2, 4), (3, 15))
    if args.campaign:
        # Alternate heroes within a faction to exercise all four existing player prefabs.
        first = 0 if args.campaign == 'republic' else 2
        cases = [(first + mission % 2, mission) for mission in range(1, 16)]
    for hero, mission in cases:
        log = scratch / f'hero-{hero}-mission-{mission}.log'
        env = dict(os.environ, QUEST_TEST_PRODUCT=product, QUEST_ROUTE_HERO=str(hero), QUEST_ROUTE_MISSION=str(mission))
        run = subprocess.run([str(game / args.player.name), '-batchmode', '-nographics', '-logFile', str(log)],
                             env=env, cwd=game, timeout=160, creationflags=subprocess.CREATE_NO_WINDOW)
        body = log.read_text(encoding='utf-8', errors='replace')
        lines = [line for line in body.splitlines() if line.startswith('[RouteTest]')]
        errors = sorted(set(re.findall(r'(?m)^\w+Exception:[^\n]*\n\s*at ([^\n]+?)(?: \[|\n)', body)))
        receipt['executions'].append(dict(hero=hero, mission=mission, exit=run.returncode, log=lines, exceptions=errors))
        (scratch / 'receipt.json').write_text(json.dumps(receipt, indent=2) + '\n', encoding='utf-8')
        print(*lines, sep='\n', flush=True)
        if run.returncode or '[RouteTest] PASS' not in lines:
            raise RuntimeError(f'Inspect {log}')
    if not args.allow_exceptions and any(run['exceptions'] for run in receipt['executions']):
        raise RuntimeError(f'Managed exceptions during the campaign routes; inspect {scratch / "receipt.json"}')


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    for key in ('project', 'editor', 'player', 'scratch'):
        parser.add_argument('--' + key, type=Path, required=True)
    parser.add_argument('--campaign', choices=('republic', 'separatists'), help='Start all 15 routes of the selected faction.')
    parser.add_argument('--allow-exceptions', action='store_true', help='Record failures in a known baseline while comparing room starts.')
    main(parser.parse_args())
