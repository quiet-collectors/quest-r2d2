"""Exercise startup of the shipping Windows DLL in a disposable product identity."""
import argparse
from hashlib import sha256
import json
from pathlib import Path
import subprocess
import time

from test_campaign import copy_test_player, legacy_directory


def main(player, scratch):
    player, scratch = player.resolve(), scratch.resolve()
    scratch.mkdir(parents=True, exist_ok=False)
    game = scratch / 'Игра с пробелами'
    product = copy_test_player(player, game)
    legacy = legacy_directory(product)
    legacy.mkdir(parents=True, exist_ok=False)
    portable = game / 'Saves'
    dll = Path(player.stem + '_Data/Managed/Assembly-CSharp.dll')
    original = (player.parent / dll).read_bytes()
    if (game / dll).read_bytes() != original:
        raise RuntimeError('Test must use the release assembly')
    seed = (Path(__file__).resolve().parents[3] / 'evidence/2026-12-11/stage2-player'
            / 'player11-objective-save-reload/campaign.xml').read_bytes()
    old = legacy / 'campaign.xml'
    backup = legacy / 'campaign.xml.bak'
    local = portable / 'campaign.xml'
    fallback = portable / 'campaign.xml.bak'
    runs = []

    def launch(name, blocked):
        log = scratch / (name + '.log')
        proc = subprocess.Popen([str(game / player.name), '-batchmode', '-nographics', '-logFile', str(log)],
                                cwd=scratch, creationflags=subprocess.CREATE_NO_WINDOW)
        try:
            if blocked:
                proc.wait(timeout=100)
            else:
                deadline = time.monotonic() + 100
                while time.monotonic() < deadline and proc.poll() is None:
                    if log.exists() and b'Loading XML file from parameter' in log.read_bytes():
                        break
                    time.sleep(.1)
                else:
                    raise RuntimeError(f'No startup in {name}')
        finally:
            if proc.poll() is None:
                proc.terminate()
                proc.wait(timeout=30)
        raw = log.read_bytes()
        initialized = b'Loading XML file from parameter' in raw
        if ((b'[CampaignSession] blocked' in raw) != blocked or
                (b'[CampaignSession] acquired' in raw) == blocked or
                initialized == blocked or (blocked and proc.returncode != 19) or
                (scratch / 'Saves').exists()):
            raise RuntimeError(f'Wrong startup result in {name}')
        runs.append(dict(case=name, initialized=initialized, blocked=blocked,
                         log_sha256=sha256(raw).hexdigest()))

    damaged = b'<damaged'
    old.write_bytes(damaged)
    backup.write_bytes(seed)
    portable.write_bytes(b'not a directory')
    launch('unavailable-folder', True)
    if portable.read_bytes() != b'not a directory':
        raise RuntimeError('Folder conflict was overwritten')
    portable.rename(scratch / 'obstruction')
    launch('legacy-backup', False)
    if local.exists() or fallback.read_bytes() != seed:
        raise RuntimeError('Legacy backup was not imported intact')
    local.write_bytes(damaged)
    launch('portable-recovery', False)
    if local.read_bytes() != damaged or fallback.read_bytes() != seed:
        raise RuntimeError('Portable recovery rewrote the files on open')
    fallback.write_bytes(damaged)
    launch('broken-portable-valid-legacy', True)
    if (local.read_bytes() != damaged or fallback.read_bytes() != damaged or
            old.read_bytes() != damaged or backup.read_bytes() != seed):
        raise RuntimeError('Bad files or legacy sources changed')
    receipt = dict(original_game_assembly_sha256=sha256(original).hexdigest(), executions=runs,
                   status='PASS', scope='Release DLL, private company/product, synthetic XML. '
                   'Successful processes stopped after startup marker. Blocked copies exit with code 19.')
    (scratch / 'receipt.json').write_text(json.dumps(receipt, indent=2) + '\n', encoding='utf-8')
    print('Passed', [r['case'] for r in runs])


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--player', required=True, type=Path)
    parser.add_argument('--scratch', required=True, type=Path)
    main(**vars(parser.parse_args()))
