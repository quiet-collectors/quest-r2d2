"""Observe two real NPC engagements and the music channel in an isolated Windows player."""
import argparse
import json
import os
from pathlib import Path
import subprocess

from test_campaign import prepare_player


def main(args):
    sources = []
    if args.use_repo_scripts:
        project = Path(__file__).resolve().parents[3] / 'unity-project'
        for name in ('PlayerStateMaster', 'SoundManager'):
            relative = 'Assets/Recovered/Scripts/CSharp/' + name + '.cs'
            sources.append((relative, project / relative))
    scratch, game, product, receipt = prepare_player(args, 'CombatAudioProbe.cs.txt', 'CombatAudioProbe', sources)
    log = scratch / 'combat.log'
    env = dict(os.environ, QUEST_TEST_PRODUCT=product, QUEST_TEST_MODE=args.expect)
    result = subprocess.run([str(game / args.player.name), '-batchmode', '-nographics', '-logFile', str(log)],
                            env=env, cwd=game, timeout=100, creationflags=subprocess.CREATE_NO_WINDOW)
    lines = [line for line in log.read_text(encoding='utf-8', errors='replace').splitlines() if line.startswith('[CombatAudio]')]
    print('\n'.join(lines))
    receipt.update(game_scripts='patched' if sources else 'input project', expectation=args.expect,
                   observations=lines, exit=result.returncode)
    (scratch / 'receipt.json').write_text(json.dumps(receipt, indent=2) + '\n', encoding='utf-8')
    if result.returncode or '[CombatAudio] PASS' not in lines:
        raise RuntimeError(f'Inspect {log}')


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    for key in ('project', 'editor', 'player', 'scratch'):
        parser.add_argument('--' + key, type=Path, required=True)
    parser.add_argument('--use-repo-scripts', action='store_true')
    parser.add_argument('--expect', choices=('first-muted', 'restored'), default='restored',
                        help='Use first-muted for the ver. 0.11 baseline, restored for the corrected game.')
    main(parser.parse_args())
