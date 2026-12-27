"""Run mission results, medal and rank checks on a fresh diagnostic copy of the Windows player."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import re
import subprocess
import xml.etree.ElementTree as ET

from test_campaign import legacy_directory, prepare_player


# Mode, expected points record, two counters stored together, best medal,
# current result (independent of the stored medal), and final rank prefix.
CASES = (
    ('lossFirst', 6150, 0, 0, 'NONE', 'loss points=6150', 'GIFTED'),
    ('low', 6150, 91, 24, 'BRONZE', 'result points=2980 percent=69 % medal=BRONZE rank=True', 'GIFTED'),
    ('edge', 6150, 92, 24, 'SILVER', 'result points=3010 percent=70 % medal=SILVER rank=False', 'GIFTED'),
    ('notquite', 6430, 206, 24, 'SILVER', 'result points=6430 percent=94 % medal=SILVER rank=False', 'GIFTED'),
    ('gold', 6460, 207, 24, 'GOLD', 'result points=6460 percent=95 % medal=GOLD rank=False', 'GIFTED'),
    ('lossLow', 6460, 207, 24, 'GOLD', 'loss points=6150', 'GIFTED'),
    ('lossHigh', 6600, 207, 24, 'GOLD', 'loss points=6600', 'GIFTED'),
    ('faster', 6960, 207, 24, 'GOLD', 'result points=6960 percent=90 % medal=SILVER rank=False', 'GIFTED'),
    ('repeat', 6960, 207, 24, 'GOLD', 'result points=6460 percent=95 % medal=GOLD rank=False', 'GIFTED'),
    ('promote6', 6960, 207, 24, 'GOLD', 'result points=6460 percent=95 % medal=GOLD rank=True', 'TALENTED'),
    ('promote13', 6960, 207, 24, 'GOLD', 'result points=6460 percent=95 % medal=GOLD rank=True', 'EXPERIENCED'),
    ('reload', 6960, 207, 24, 'GOLD', None, 'EXPERIENCED'),
)


def main(args):
    scratch, game, product, receipt = prepare_player(args, 'ProgressProbe.cs.txt', 'ProgressProbe')
    campaign = game / 'Saves/campaign.xml'
    if campaign.exists():
        raise RuntimeError('Expected a fresh private campaign')
    receipt['scope'] = ('Anakin mission 1 with controlled counts, time, lives and exit trigger. '
                        'Game Over triggered directly. For promotions seed the other golds and '
                        'a silver replay in memory before completing the objective.')
    previous = 'won=False best=0 medal=NONE items=0 enemies=0 prefix=GIFTED'
    for mode, points, items, kills, medal, result, prefix in CASES:
        log = scratch / (mode + '.log')
        env = dict(os.environ, QUEST_TEST_PRODUCT=product, QUEST_TEST_MODE=mode)
        run = subprocess.run([str(game / args.player.name), '-batchmode', '-nographics', '-logFile', str(log)],
                             cwd=game, env=env, creationflags=subprocess.CREATE_NO_WINDOW, timeout=160)
        body = log.read_text(encoding='utf-8', errors='replace')
        lines = [s.removeprefix('[Progress] ') for s in body.splitlines() if s.startswith('[Progress] ')]
        print(mode, *lines, sep='\n', flush=True)
        won = medal != 'NONE'
        expected = f'won={won} best={points} medal={medal} items={items} enemies={kills} prefix={prefix}'
        required = ['cold ' + previous, 'PASS ' + mode]
        if result:
            required.extend([result, 'after ' + expected])
        if mode.startswith('promote') and not any(
                s.startswith('promotion visible=True prefix=' + prefix + ' title=') for s in lines):
            raise RuntimeError('Rank prefix not visible on results panel')
        if mode == 'reload' and not any(re.fullmatch(
                r'pairs=687244 justBelow70=[1-9]\d* exactly70=[1-9]\d* justBelow95=[1-9]\d* exactly95=[1-9]\d*', s)
                for s in lines):
            raise RuntimeError('Missing all-mission boundary sweep')
        if run.returncode or re.search(r'(?m)^\w+Exception:', body) or not set(required).issubset(lines):
            raise RuntimeError(f'Unexpected result, inspect {log} for {set(required) - set(lines)}')
        profile = campaign.read_bytes()
        mission = ET.fromstring(profile).find("./charPrg[@id='1']/lvl[@id='0']")
        if mission is None or tuple(int(mission.get(k)) for k in ('won', 'scr', 'ic', 'ek')) != (
                int(won), points, items, kills):
            raise RuntimeError(f'Invalid saved progress in {mode}')
        sha = hashlib.sha256(profile).hexdigest()
        if mode == 'reload' and sha != receipt['executions'][-1]['campaign_sha256']:
            raise RuntimeError('Cold read changed the portable campaign')
        receipt['executions'].append(dict(mode=mode, exit=run.returncode, observations=lines,
                                          campaign_sha256=sha, mission=mission.attrib))
        previous = expected
    if any(legacy_directory(product).glob('campaign.xml*')):
        raise RuntimeError('Test wrote to the legacy location')
    receipt['passed'] = True
    (scratch / 'progress.json').write_text(json.dumps(receipt, indent=2) + '\n', encoding='utf-8')


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ('project', 'editor', 'player', 'scratch'):
        parser.add_argument('--' + name, type=Path, required=True)
    main(parser.parse_args())
