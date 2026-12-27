"""Exercise session exclusion and recovery in two isolated Windows installations."""
import argparse
from contextlib import contextmanager
import hashlib
import json
import os
from pathlib import Path
import shutil
import subprocess
import time
import xml.etree.ElementTree as ET

from test_campaign import legacy_directory, prepare_player


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def main(args):
    scratch, game, product, receipt = prepare_player(args, 'SessionProbe.cs.txt', 'SessionProbe')
    # A different installation, identical private identity, unmodified release assembly.
    other = scratch / 'other'
    shutil.copytree(game, other)
    data = Path(args.player.stem + '_Data')
    assembly = data / 'Managed' / 'Assembly-CSharp.dll'
    shutil.copyfile(args.player.parent / assembly, other / assembly)
    receipt['other_game_assembly_sha256'] = digest(other / assembly)
    if receipt['other_game_assembly_sha256'] != receipt['original_game_assembly_sha256']:
        raise RuntimeError('Release assembly mismatch')
    for name in ('app.info', 'globalgamemanagers'):
        if digest(game / data / name) != digest(other / data / name):
            raise RuntimeError('The two test installations must share the same identity')

    # A synthetic win from the automated objective test, never a live profile.
    seed = (Path(__file__).resolve().parents[3] / 'evidence/2026-12-11/stage2-player'
            / 'player11-objective-save-reload/campaign.xml')
    mission = ET.parse(seed).find("charPrg[@id='1']/lvl[@id='0']")
    if mission.get('won') != '1' or int(mission.get('scr')) <= 0:
        raise ValueError('Expected a victorious test campaign')
    receipt.update(profile_sha256=digest(seed), expected_score=int(mission.get('scr')))
    for folder in (game, other):
        (folder / 'Saves').mkdir()
        shutil.copyfile(seed, folder / 'Saves/campaign.xml')

    @contextmanager
    def launch(mode, folder):
        log = scratch / (mode + '.log')
        env = dict(os.environ, QUEST_TEST_MODE=mode, QUEST_TEST_PRODUCT=product,
                   QUEST_TEST_RESULTS=str(scratch),
                   QUEST_TEST_SCORE=mission.get('scr'))
        proc = subprocess.Popen([str(folder / args.player.name), '-batchmode', '-nographics', '-logFile', str(log)],
                                cwd=folder, env=env, creationflags=subprocess.CREATE_NO_WINDOW)
        try:
            yield proc
        finally:
            if proc.poll() is None:
                proc.terminate()
                proc.wait(timeout=30)

        lines = log.read_text(encoding='utf-8', errors='replace').splitlines()
        init = any(s.startswith('Loading XML file from parameter') for s in lines)
        acquired = any(s.startswith('[CampaignSession] acquired') for s in lines)
        blocked = any(s.startswith('[CampaignSession] blocked') for s in lines)
        probe = [s for s in lines if s.startswith('[SessionProbe]')]
        exceptions = [s for s in lines if 'Exception:' in s]
        record = dict(mode=mode, installation=folder.name, exit=proc.returncode, acquired=acquired,
                      blocked=blocked, initialized=init, observations=probe, exception_count=len(exceptions),
                      log_sha256=digest(log))
        print(json.dumps(record), flush=True)
        receipt['executions'].append(record)
        if mode.startswith('duplicate'):
            passed = blocked and not acquired and not init and not probe and proc.returncode == 19
        elif mode == 'independent':
            # The other copy runs the untouched assembly, stopped after the contention check.
            passed = acquired and not blocked and init and not probe
        else:
            normal = '[SessionProbe] normal exit' in probe and proc.returncode == 0
            passed = (acquired and not blocked and init and
                      f"[SessionProbe] won=True score={mission.get('scr')}" in probe and
                      (proc.returncode != 0 if mode == 'after-exit' else normal))
        if not passed or exceptions:
            raise RuntimeError(f'Unexpected session outcome, inspect {log}')

    def await_owner(mode, proc):
        ready = scratch / (mode + '.ready')
        deadline = time.monotonic() + 120
        while not ready.is_file():
            if proc.poll() is not None or time.monotonic() >= deadline:
                raise RuntimeError(f'{mode} failed to reach the lobby, inspect {mode}.log')
            time.sleep(.1)
        profile = Path(ready.read_text(encoding='utf-8-sig')).resolve()
        if profile != (game / 'Saves').resolve():
            raise RuntimeError('Profile isolation failed')
        if not (profile / 'campaign.session.lock').is_file():
            raise RuntimeError('Missing session lock')
        return profile

    def snapshot(profile):
        save = profile / 'campaign.xml'
        info = save.stat()
        if digest(save) != receipt['profile_sha256'] or (profile / 'campaign.xml.bak').exists():
            raise RuntimeError('Campaign changed or unexpectedly rotated')
        return info.st_ino, info.st_mtime_ns

    try:
        with launch('owner', game) as owner:
            profile = await_owner('owner', owner)
            initial = snapshot(profile)
            with launch('duplicate-same', game) as duplicate:
                duplicate.wait(timeout=60)
            if owner.poll() is not None or snapshot(profile) != initial:
                raise RuntimeError('Second instance disturbed the owner or rewrote the save')
            # Separate folders no longer share a lock. Verify both can be open,
            # but each still rejects a second process using its own Saves folder.
            other_initial = snapshot(other / 'Saves')
            with launch('independent', other) as independent:
                log = scratch / 'independent.log'
                deadline = time.monotonic() + 60
                while not log.is_file() or 'Loading XML file from parameter' not in log.read_text(
                        encoding='utf-8', errors='replace'):
                    if independent.poll() is not None or time.monotonic() >= deadline:
                        raise RuntimeError('Independent installation failed to start')
                    time.sleep(.1)
                with launch('duplicate-other', other) as duplicate:
                    duplicate.wait(timeout=60)
                if independent.poll() is not None or owner.poll() is not None:
                    raise RuntimeError('A running session stopped unexpectedly')
            if snapshot(other / 'Saves') != other_initial or snapshot(profile) != initial:
                raise RuntimeError('Parallel runs rewrote a campaign')
            (scratch / 'owner.stop').touch()
            owner.wait(timeout=30)

        # Reacquire after clean shutdown, then kill only our own disposable child
        # while the campaign is idle in the lobby. A third owner must still open it.
        for mode in ('after-exit', 'after-kill'):
            with launch(mode, game) as proc:
                if await_owner(mode, proc) != profile or snapshot(profile) != initial:
                    raise RuntimeError(f'Unexpected profile after restart in {mode}')
                if mode == 'after-exit':
                    proc.terminate()
                else:
                    (scratch / 'after-kill.stop').touch()
                proc.wait(timeout=30)
        if snapshot(profile) != initial:
            raise RuntimeError('Campaign changed at exit')
        if any(legacy_directory(product).glob('campaign.xml*')):
            raise RuntimeError('Portable sessions unexpectedly wrote a legacy profile')
        receipt.update(unchanged_campaign=True, independent_folders=True, passed=True)
    finally:
        (scratch / 'receipt.json').write_text(json.dumps(receipt, indent=2) + '\n', encoding='utf-8')


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    for key in ('project', 'editor', 'player', 'scratch'):
        parser.add_argument('--' + key, type=Path, required=True)
    main(parser.parse_args())
