"""Check the offline mission counter, map help and hover labels in a rendered Windows player copy."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import re
import subprocess

from test_campaign import prepare_player


def check_observations(lines):
    if not lines or lines[-1] != 'PASS':
        raise ValueError('Map probe did not complete')
    counts = [s for s in lines if s.startswith('MISSIONS=')]
    if counts != [f'MISSIONS={n} / 15 timeUnitsHidden=True' for n in (0, 2, 15)]:
        raise ValueError(f'Unexpected map counters: {counts}')
    labels = dict(s.split('=', 1) for s in lines[:-1] if not s.startswith('MISSIONS='))
    if any(re.search(r'\b(ROUND|ROUNDS|GLOBAL|DAYS)\b', text.upper()) for text in labels.values()):
        raise ValueError('Old round or global score copy still present')
    for key, side in [('LS', 'LIGHT'), ('DS', 'DARK')]:
        for stat, term in [('SCORE', 'SCORE'), ('PERC', 'SHARE')]:
            text = labels[f'{key}_GLOBAL_{stat}']
            if not all(word in text for word in ('LOCAL', side, term)):
                raise ValueError(f'Incorrect map tooltip: {text}')
    if not all(word in labels['ROUND_TIME'] for word in ('MISSIONS', 'CHARACTER')):
        raise ValueError('Missing per-character tooltip')
    if not all(word in labels['HELP'] for word in ('MISSION', 'CHARACTER', 'LOCAL')):
        raise ValueError('Missing local mission help')


def main(args):
    scratch, game, product, receipt = prepare_player(args, 'LocalMapProbe.cs.txt', 'LocalMapProbe')
    env = dict(os.environ, QUEST_TEST_PRODUCT=product, QUEST_TEST_RESULTS=str(scratch))
    log = scratch / 'map.log'
    run = subprocess.run([str(game / args.player.name), '-force-d3d11', '-screen-fullscreen', '0',
                          '-screen-width', '960', '-screen-height', '600', '-logFile', str(log)],
                         cwd=game, env=env, timeout=180, creationflags=subprocess.CREATE_NO_WINDOW)
    raw = log.read_bytes()
    lines = raw.decode('utf-8', errors='replace').splitlines()
    if run.returncode or any(re.match(r'^\w*Exception:', s) for s in lines):
        raise RuntimeError(f'Map probe failed. Inspect {log}')
    observations = [s.removeprefix('[LocalMap] ') for s in lines if s.startswith('[LocalMap] ')]
    check_observations(observations)
    images = {}
    for tag in ('0', 'help', '2', '15'):
        path = scratch / f'map-{tag}.png'
        png = path.read_bytes()
        if not png.startswith(b'\x89PNG\r\n\x1a\n'):
            raise ValueError(f'Invalid frame: {path.name}')
        images[path.name] = hashlib.sha256(png).hexdigest()
    if len(set(images.values())) != len(images):
        raise ValueError('Duplicate map frames')
    receipt['scope'] = ('D3D11, fresh profile, menu and hover handlers. First map reads actual initial state. '
                        'Later counters use synthetic SetLevelWon and forceRefreshGrid. PNGs for visual review.')
    receipt['executions'].append(dict(exit=run.returncode, observations=observations, png_sha256=images,
                                      log_sha256=hashlib.sha256(raw).hexdigest()))
    (scratch / 'receipt.json').write_text(json.dumps(receipt, indent=2) + '\n', encoding='utf-8', newline='\n')
    print(*observations, sep='\n')


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    for key in ('project', 'editor', 'player', 'scratch'):
        parser.add_argument('--' + key, type=Path, required=True)
    main(parser.parse_args())
