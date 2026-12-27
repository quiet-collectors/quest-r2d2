"""Test pause, combat input and cheat feedback in a disposable Windows player."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import subprocess
import tempfile

from test_campaign import prepare_player


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ('project', 'editor', 'player', 'scratch'):
        parser.add_argument('--' + name, type=Path, required=True)
    args = parser.parse_args()
    reads = (
        ('Options.cs', 'Input.GetButtonDown("Pause")', 'SceneMasterFG.ConsumePauseInput()'),
        ('KeyCombo.cs', 'Input.GetKeyDown(comboKeys[currentKey])', 'SceneMasterFG.SimulatedDown(comboKeys[currentKey])'),
    )
    parent = args.scratch.resolve().parent
    parent.mkdir(parents=True, exist_ok=True)
    with tempfile.TemporaryDirectory(dir=parent) as tmp:
        replacements = []
        for name, old, new in reads:
            relative = 'Assets/Recovered/Scripts/CSharp/' + name
            text = (args.project / relative).read_text(encoding='utf-8-sig')
            if text.count(old) != 1:
                raise ValueError(f'Unexpected input read in {relative}')
            local = Path(tmp) / name
            local.write_text(text.replace(old, new), encoding='utf-8')
            replacements.append((relative, local))
        scratch, game, product, receipt = prepare_player(
            args, 'PauseInputProbe.cs.txt', 'PauseInputProbe', replacements)

    log = scratch / 'game.log'
    run = subprocess.run([str(game / args.player.name), '-batchmode', '-nographics', '-logFile', str(log)],
                         cwd=game, env=dict(os.environ, QUEST_TEST_PRODUCT=product),
                         timeout=300, creationflags=subprocess.CREATE_NO_WINDOW)
    lines = log.read_text(encoding='utf-8', errors='replace').splitlines()
    observations = [line for line in lines if line.startswith('[PauseInput]')]
    exceptions = [line for line in lines if 'Exception:' in line]
    print(*observations, *exceptions, sep='\n')
    receipt['executions'].append(dict(exit=run.returncode, observations=observations, exception_count=len(exceptions),
                                      log_sha256=hashlib.sha256(log.read_bytes()).hexdigest()))
    (scratch / 'receipt.json').write_text(json.dumps(receipt, indent=2) + '\n', encoding='utf-8')
    if run.returncode or exceptions or '[PauseInput] PASS' not in observations:
        raise RuntimeError(f'Pause input test failed, see {log}')


if __name__ == '__main__':
    main()
