"""Photograph an original mission-5 rock before and after damage, pause and fade in a private Windows player."""
import argparse
import json
import os
from pathlib import Path
import re
import subprocess

from test_campaign import prepare_player
from test_breakables import sha


def main(args):
    overrides = []
    if args.breakable:
        overrides.append(('Assets/Recovered/Scripts/CSharp/BreakableObject.cs', args.breakable))
    scratch, game, product, receipt = prepare_player(args, 'RockProbe.cs.txt', 'RockProbe', overrides)
    log = scratch / 'rock.log'
    env = dict(os.environ, QUEST_TEST_PRODUCT=product, QUEST_TEST_RESULTS=str(scratch))
    subprocess.run([str(game / args.player.name), '-batchmode', '-force-d3d11', '-logFile', str(log)],
                   cwd=game, env=env, check=True, timeout=150, creationflags=subprocess.CREATE_NO_WINDOW)
    text = log.read_text(encoding='utf-8', errors='replace')
    events = [s for s in text.splitlines() if s.startswith('[Rock]')]
    alpha = float(re.search(r'\[Rock\] alpha=([\d.]+)', text)[1])
    if ('[Rock] hit5 ownerHidden pausePassed' not in events or 'Exception:' in text
            or f'[Rock] survivors={int(args.baseline)} gems=1' not in events
            or not (alpha == 1 if args.baseline else .4 < alpha < .6)):
        raise ValueError(f'Unexpected rock lifetime, inspect {log}')
    receipt.update(control=args.baseline, scope='Mission 5 room_12_pl. Apply 5 x 10 damage with 0.4 s intervals. '
                   'Freeze scaled time for 3.4 real seconds at 0.4 s. Check fade at 2.5 s and pickup at 4 s. '
                   'The frames use a separate camera inside the original room.',
                   events=events, source_overrides={name: sha(src) for name, src in overrides},
                   log_sha256=sha(log), frames={f'{name}.png': sha(scratch / f'{name}.png')
                                               for name in ('intact', 'moving', 'fading', 'after')})
    (scratch / 'receipt.json').write_text(json.dumps(receipt, indent=2) + '\n', encoding='utf-8', newline='\n')
    print(events)


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    for key in ('project', 'editor', 'player', 'scratch'):
        parser.add_argument('--' + key, required=True, type=Path)
    parser.add_argument('--baseline', action='store_true', help='Expect the persistent pieces in ver. 0.15.')
    parser.add_argument('--breakable', type=Path, help='Optional single-file control override for the private driver.')
    main(parser.parse_args())
