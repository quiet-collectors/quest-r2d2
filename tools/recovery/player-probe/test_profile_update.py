"""Migrate two Anakin wins and verify mission 3 again after relocating the portable game."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import re
import shutil
import subprocess
import xml.etree.ElementTree as ET

from test_campaign import isolate_identity, legacy_directory, prepare_player


def verify_pair(folder, primary, backup):
    if ((folder / 'campaign.xml').read_bytes() != primary or
            (folder / 'campaign.xml.bak').read_bytes() != backup):
        raise RuntimeError(f'Unexpected profile contents in {folder}')


def play(args, scratch, game, product, scores, mode):
    log = scratch / (mode + '.log')
    env = dict(os.environ, QUEST_TEST_PRODUCT=product, QUEST_TEST_SCORE1=str(scores[0]),
               QUEST_TEST_SCORE2=str(scores[1]))
    display = ['-batchmode', '-nographics']
    if args.verify_rank:
        frame = scratch / (mode + '.png')
        env['QUEST_TEST_APPRENTICE_FRAME'] = str(frame)
        display = ['-force-d3d11', '-screen-fullscreen', '0', '-screen-width', '960', '-screen-height', '600']
    proc = subprocess.run([str(game / args.player.name), *display, '-logFile', str(log)],
                          cwd=scratch, env=env, timeout=150, creationflags=subprocess.CREATE_NO_WINDOW)
    body = log.read_text(encoding='utf-8', errors='replace')
    lines = [line for line in body.splitlines() if line.startswith('[CampaignUpdate]')]
    frames = re.findall(r'(?m)^\w+Exception:[^\n]*\n\s*at ([^\r\n]+?)(?: \[0x|\r?$)', body)
    print(mode, *lines, sep='\n', flush=True)
    if proc.returncode or '[CampaignUpdate] PASS' not in lines or frames:
        raise RuntimeError(f'Inspect {log}')
    if (scratch / 'Saves').exists():
        raise RuntimeError('Save folder was created relative to the current directory')
    row = dict(mode=mode, observations=lines, exit=proc.returncode, exception_first_frames={},
               log_sha256=hashlib.sha256(log.read_bytes()).hexdigest())
    if args.verify_rank:
        if not any(' APPRENTICE warriorIcon=True' in line for line in lines):
            raise RuntimeError('Missing Apprentice label or icon')
        row['frame_sha256'] = hashlib.sha256(frame.read_bytes()).hexdigest()
    return row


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
    # Seed only a fresh, isolated legacy directory before the first Awake.
    legacy = legacy_directory(product)
    legacy.mkdir(parents=True, exist_ok=False)
    backup = (Path(__file__).resolve().parents[3] / 'evidence/2026-12-11/stage2-player'
              / 'player11-objective-save-reload/campaign.xml').read_bytes()
    if original == backup:
        raise ValueError('The backup must differ from the primary campaign')
    (legacy / 'campaign.xml').write_bytes(original)
    (legacy / 'campaign.xml.bak').write_bytes(backup)
    receipt['executions'].append(play(args, scratch, game, product, scores, 'upgrade'))
    verify_pair(legacy, original, backup)
    verify_pair(game / 'Saves', original, backup)

    # A different product name gives the copied game a distinct LocalLow folder,
    # simulating a second computer where a conflicting single-win campaign exists.
    moved = scratch / 'Копия игры'
    shutil.copytree(game, moved)
    second = isolate_identity(moved / (args.player.stem + '_Data'), product)
    other_legacy = legacy_directory(second)
    other_legacy.mkdir(parents=True, exist_ok=False)
    (other_legacy / 'campaign.xml').write_bytes(backup)
    receipt['executions'].append(play(args, scratch, moved, second, scores, 'relocated'))
    verify_pair(legacy, original, backup)
    verify_pair(game / 'Saves', original, backup)
    verify_pair(moved / 'Saves', original, backup)
    if (source.read_bytes() != original or (other_legacy / 'campaign.xml').read_bytes() != backup or
            (other_legacy / 'campaign.xml.bak').exists()):
        raise RuntimeError('Unexpected change to a source campaign')
    receipt.update(input_snapshot_sha256=user_hash, input_snapshot_unchanged=True,
                   backup_sha256=hashlib.sha256(backup).hexdigest(), expected_scores=scores,
                   primary_and_backup_identical=True, distinct_working_directory=True,
                   transferred_with_game=True, conflicting_legacy_unchanged=True,
                   scope='Two isolated Unity products under one Windows login, simulated second PC.')
    (scratch / 'receipt.json').write_text(json.dumps(receipt, indent=2) + '\n', encoding='utf-8')


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--verify-rank', action='store_true',
                        help='Check the rendered Anakin rank on a snapshot with only missions 1 and 2 won.')
    for key in ('project', 'editor', 'player', 'scratch', 'snapshot'):
        parser.add_argument('--' + key, type=Path, required=True)
    main(parser.parse_args())
