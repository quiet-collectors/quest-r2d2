"""Exercise the offline completion record, map click and Start button."""
import argparse
import json
import os
from pathlib import Path
import subprocess

from test_campaign import prepare_player


def main(args):
    scratch, game, product, receipt = prepare_player(args, 'RecordProbe.cs.txt', 'RecordProbe')
    for mode, device in [('null', '-nographics'), ('render', '-force-d3d11')]:
        log = scratch / (mode + '.log')
        env = dict(os.environ, QUEST_TEST_MODE=mode, QUEST_TEST_PRODUCT=product)
        subprocess.run([str(game / args.player.name), '-batchmode', device, '-logFile', str(log)],
                       cwd=game, env=env, timeout=160, check=True)
        messages = [line for line in log.read_text(errors='replace').splitlines() if '[Check]' in line]
        if not messages or messages[-1] != '[Check] done' or len(messages) != 16:
            raise RuntimeError(messages)
        if mode == 'render' and not any('renderer=Direct3D11' in m for m in messages):
            raise RuntimeError('Direct3D 11 missing')
        receipt['executions'].append(dict(mode=mode, observations=messages))
        print(mode, messages[-4:], flush=True)
    (scratch / 'receipt.json').write_text(json.dumps(receipt, indent=2)+'\n', encoding='utf-8')


if __name__ == '__main__':
    p = argparse.ArgumentParser(description=__doc__)
    for key in ('project', 'editor', 'player', 'scratch'):
        p.add_argument('--' + key, type=Path, required=True)
    main(p.parse_args())
