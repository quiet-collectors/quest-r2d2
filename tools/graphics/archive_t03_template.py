"""Archive only the superseded diagnostic SecurePlayer template after C01 verification."""
import argparse
from datetime import datetime, timezone
import hashlib
import json
from pathlib import Path

from manage_game_launch import assert_closed, reject_reparse, write_json

REPO = Path(__file__).resolve().parents[2]
DEFAULT_RECEIPT = REPO / 'evidence/2026-12-11/graphics-host-preparation/template-install.json'
EXPECTED = 'c0b33b399045e0097b96cf98a44549e407e2bd2b8a765bc8c337d8c4c453a1d7'
NAME = 'quest_r2d2_graphics_host.config'


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('mode', choices=['plan', 'archive'])
    parser.add_argument('--flashpoint', type=Path, default=Path(r'D:\Flashpoint'))
    parser.add_argument('--install-receipt', type=Path, default=DEFAULT_RECEIPT)
    args = parser.parse_args()
    root = args.flashpoint.absolute()
    source = root / 'FPSoftware/FlashpointSecurePlayerConfigs' / NAME
    backup_root = root / 'FPSoftware/QuestR2D2-backups'
    reject_reparse(source)
    reject_reparse(backup_root)
    receipt = json.loads(args.install_receipt.read_text(encoding='utf-8-sig'))
    if Path(receipt['target']).absolute() != source or receipt['sha256'].lower() != EXPECTED:
        parser.exit(1, 'ERROR: receipt does not identify the pinned T03 template\n')
    if not source.is_file() or sha(source) != EXPECTED:
        parser.exit(1, 'ERROR: installed T03 template absent/changed; no action\n')
    print(json.dumps({'source': str(source), 'sha256': EXPECTED, 'backup_root': str(backup_root),
                      'would_archive': True}, indent=2))
    if args.mode == 'plan':
        return
    assert_closed(root)
    stamp = datetime.now(timezone.utc).strftime('%Y%m%dT%H%M%S%fZ')
    directory = backup_root / ('retired-t03-template-' + stamp)
    directory.mkdir(parents=True, exist_ok=False)
    stored = directory / NAME
    if sha(source) != EXPECTED:
        parser.exit(1, 'ERROR: source changed after preflight; no action\n')
    source.rename(stored)
    if sha(stored) != EXPECTED:
        parser.exit(1, 'ERROR: backup verification failed\n')
    result = {'archived_utc': datetime.now(timezone.utc).isoformat(), 'source': str(source),
              'backup': str(stored), 'sha256': EXPECTED, 'install_receipt': str(args.install_receipt),
              'untouched_persistent_template': 'quest_r2d2_fixed.config'}
    write_json(directory / 'archive-receipt.json', result)
    print(json.dumps(result, indent=2))


if __name__ == '__main__':
    main()
