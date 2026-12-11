"""Verify an existing Anakin campaign and start mission 3 in a new player profile."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import re
import shutil
import subprocess
import xml.etree.ElementTree as ET

from test_campaign import prepare_player


def main(args):
    source = args.snapshot.resolve(strict=True)
    original = source.read_bytes()
    user_hash = hashlib.sha256(original).hexdigest()
    char = ET.fromstring(original).find("charPrg[@id='1']")
    scores = []
    for level in ('0', '1'):
        info = char.find(f"lvl[@id='{level}']")
        if info is None or info.get('won') != '1':
            raise ValueError('This test requires completed Anakin missions 1 and 2.')
        scores.append(int(info.get('scr')))
    scratch, game, product, receipt = prepare_player(args, 'ProfileUpdateProbe.cs.txt', 'ProfileUpdateProbe')
    seed = scratch / 'seed-copy.xml'
    shutil.copyfile(source, seed)
    assert seed.read_bytes() == original
    log = scratch / 'upgrade.log'
    env = dict(os.environ, QUEST_TEST_PRODUCT=product, QUEST_TEST_SEED=str(seed),
               QUEST_TEST_SCORE1=str(scores[0]), QUEST_TEST_SCORE2=str(scores[1]))
    proc = subprocess.run([str(game / args.player.name), '-batchmode', '-nographics', '-logFile', str(log)],
                          cwd=game, env=env, timeout=110, creationflags=subprocess.CREATE_NO_WINDOW)
    body = log.read_text(encoding='utf-8', errors='replace')
    lines = [line for line in body.splitlines() if line.startswith('[CampaignUpdate]')]
    frames = re.findall(r'(?m)^\w+Exception:[^\n]*\n\s*at ([^\r\n]+?)(?: \[0x|\r?$)', body)
    receipt.update(input_snapshot_sha256=user_hash, input_snapshot_unchanged=source.read_bytes() == original,
                   expected_scores=scores, observations=lines, exit=proc.returncode,
                   exception_first_frames={frame: frames.count(frame) for frame in sorted(set(frames))},
                   log_sha256=hashlib.sha256(log.read_bytes()).hexdigest())
    print('\n'.join(lines))
    (scratch / 'receipt.json').write_text(json.dumps(receipt, indent=2) + '\n', encoding='utf-8')
    if (proc.returncode or '[CampaignUpdate] PASS' not in lines or not receipt['input_snapshot_unchanged']
            or any('ExplodeLoop.' in frame for frame in frames)):
        raise RuntimeError(f'Inspect {log}')


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    for key in ('project', 'editor', 'player', 'scratch', 'snapshot'):
        parser.add_argument('--' + key, type=Path, required=True)
    main(parser.parse_args())
