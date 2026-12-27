"""Drive the real mission-1 objective, results screen, save and second-process load in a headless player copy."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import re
import shutil
import subprocess
import uuid
import xml.etree.ElementTree as ET


def legacy_directory(product):
    if not re.fullmatch(r'QuestTest[0-9a-f]{10}', product):
        raise ValueError('Expected an isolated test product')
    return Path.home() / 'AppData/LocalLow/Quest R2D2 Integration' / product


def isolate_identity(data, previous=None):
    product = ('QuestTest' + uuid.uuid4().hex)[:len('The Quest for R2-D2')]
    if legacy_directory(product).exists():
        raise RuntimeError('Diagnostic product already in use')
    # Unity uses these cooked settings for its LocalLow directory, registry namespace
    # and crash reporter identity. Replace only this new player's equal-length strings.
    replacements = [((previous or 'The Quest for R2-D2').encode(), product.encode())]
    if previous is None:
        replacements.append((b'Quest R2D2 Restoration', b'Quest R2D2 Integration'))
    for path in (data / 'app.info', data / 'globalgamemanagers'):
        content = path.read_bytes()
        for old, new in replacements:
            if len(new) != len(old) or content.count(old) != 1:
                raise ValueError(f'Unexpected product metadata in {path}')
            content = content.replace(old, new)
        if content.count(b'Quest R2D2 Integration') != 1:
            raise ValueError('Company name isolation failed')
        path.write_bytes(content)
    return product


def copy_test_player(player, game):
    # Never inherit a portable campaign from the supplied installation.
    shutil.copytree(player.resolve().parent, game,
                    ignore=lambda root, names: [n for n in names if n.casefold() == 'saves'])
    return isolate_identity(game / (player.stem + '_Data'))


def prepare_player(args, probe_file, entry_point, sources=()):
    scratch, project = args.scratch.resolve(), args.project.resolve()
    scratch.mkdir(parents=True, exist_ok=False)
    game = scratch / 'player'
    product = copy_test_player(args.player, game)
    data = game / (args.player.stem + '_Data')
    assembly = 'Assembly-CSharp.dll'
    response, = (project / 'Library/Bee/artifacts').glob('*P.dag/Assembly-CSharp.rsp')
    text = response.read_text(encoding='utf-8-sig')
    text, n = re.subn(r'^-out:.*$', '-out:"' + (scratch / assembly).as_posix() + '"', text, flags=re.M)
    assert n == 1
    text = re.sub(r'^-refout:.*$', '', text, flags=re.M)
    relative = 'Assets/Recovered/Scripts/CSharp/SceneMasterFG.cs'
    original = (project / relative).read_text(encoding='utf-8-sig')
    start = 'private void Start()\n\t{'
    assert original.count(start) == 1 and text.count(relative) == 1
    method = Path(__file__).with_name(probe_file).read_text(encoding='utf-8')
    (scratch / 'SceneMasterFG.cs').write_text(original.replace(start, method + '\n\t' + start +
        '\n\t\tStartCoroutine(' + entry_point + '());'), encoding='utf-8')
    text = text.replace(relative, (scratch / 'SceneMasterFG.cs').as_posix())
    # -nographics supplies no native font material. Keep the original font
    # metrics and layout, omitting only its unavailable atlas on the Null device.
    font = 'Assets/Quest/QuestBitmapText.cs'
    face = (project / font).read_text(encoding='utf-8-sig')
    atlas = 'Atlas = QuestBitmapFontData.TintAtlas(font);'
    assert face.count(atlas) == 1 and text.count(font) == 1
    face = face.replace(atlas, 'Atlas = SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null ? null : QuestBitmapFontData.TintAtlas(font);')
    (scratch / 'QuestBitmapText.cs').write_text(face, encoding='utf-8')
    text = text.replace(font, (scratch / 'QuestBitmapText.cs').as_posix())
    for relative, replacement in sources:
        assert text.count(relative) == 1, relative
        text = text.replace(relative, replacement.resolve().as_posix())
    rsp = scratch / 'diagnostic.rsp'
    rsp.write_text(text, encoding='utf-8')
    compiler, = (args.editor.resolve().parent / 'Data/DotNetSdkRoslyn').rglob('csc.dll')
    with (scratch / 'compile.log').open('wb') as stream:
        subprocess.run(['dotnet', str(compiler), '/noconfig', '@' + str(rsp), '@' + str(response) + '2'],
                       cwd=project, stdout=stream, stderr=subprocess.STDOUT, check=True)
    shutil.copyfile(scratch / assembly, data / 'Managed' / assembly)
    receipt = {'original_exe_sha256': hashlib.sha256(args.player.read_bytes()).hexdigest(),
               'original_game_assembly_sha256': hashlib.sha256((args.player.parent / data.name / 'Managed' / assembly).read_bytes()).hexdigest(),
               'original_globalgamemanagers_sha256': hashlib.sha256((args.player.parent / data.name / 'globalgamemanagers').read_bytes()).hexdigest(),
               'diagnostic_assembly_sha256': hashlib.sha256((scratch / assembly).read_bytes()).hexdigest(),
               'profile_product': product, 'executions': []}
    return scratch, game, product, receipt


def check_overtime(receipt):
    win, reload = receipt['executions']
    result = re.search(r'\[CampaignTest\] overtime timer=(\S+) bonus=(-?\d+) lives=(\d+) crystals=(\d+) total=(-?\d+)',
                       '\n'.join(win['observations']))
    loaded = re.search(r'\[CampaignTest\] read won=True score=(-?\d+)', '\n'.join(reload['observations']))
    if not result or not loaded:
        raise RuntimeError('Missing overtime results or second-process score')
    timer = result[1]
    bonus, lives, crystals, total = map(int, result.groups()[1:])
    saved = int(receipt['anakin_mission_1']['scr'])
    reloaded = int(loaded[1])
    # One small and one large crystal give at least (2 + 5) * 15 points.
    passed = (timer == '00:00' and bonus == 0 and lives > 0 and crystals >= 105
              and lives + crystals == total == saved == reloaded)
    return dict(timer=timer, bonus=bonus, life_points=lives, crystal_points=crystals,
                total=total, saved=saved, reloaded=reloaded, passed=passed)


def main(args):
    scratch, game, product, receipt = prepare_player(args, 'CampaignProbe.cs.txt', 'CampaignProbe')
    verify_rank = getattr(args, 'verify_rank', False)
    verify_next = args.verify_next or args.overtime or verify_rank
    receipt['verify_next'] = verify_next
    receipt['render_shadows'] = args.render_shadows
    for mode in ('win', 'reload'):
        env = dict(os.environ, QUEST_TEST_MODE=mode, QUEST_TEST_PRODUCT=product, QUEST_TEST_RESULTS=str(scratch),
                   QUEST_TEST_NEXT='1' if verify_next else '0',
                   QUEST_TEST_RANK='1' if verify_rank else '0',
                   QUEST_TEST_OVERTIME='1' if args.overtime else '0',
                   QUEST_TEST_SHADOWS='1' if args.render_shadows else '0')
        log = scratch / (mode + '.log')
        graphics = ['-force-d3d11'] if args.render_shadows else ['-nographics']
        result = subprocess.run([str(game / args.player.name), '-batchmode', *graphics, '-logFile', str(log)],
                                cwd=game, env=env, timeout=180, creationflags=subprocess.CREATE_NO_WINDOW)
        body = log.read_text(encoding='utf-8', errors='replace')
        lines = [s for s in body.splitlines() if s.startswith('[CampaignTest]')]
        exceptions = re.findall(r'(?m)^\w+Exception:[^\n]*\n(?:  at [^\n]*\n)+', body)
        if verify_next and mode == 'win' and (not any('Next returned to scene=' in s for s in lines) or
                                              any('GuiResultsWinManager.' in e for e in exceptions)):
            raise RuntimeError(f'Results navigation failed; inspect {log}')
        print('\n'.join(lines), flush=True)
        if result.returncode or '[CampaignTest] PASS ' + mode not in lines:
            raise RuntimeError(f'{mode} did not complete; inspect {log}')
        receipt['executions'].append({'mode': mode, 'exit': result.returncode, 'observations': lines,
                                      'exception_first_frames': sorted({e.splitlines()[1].split(' [0x')[0].strip() for e in exceptions})})
    a = (scratch / 'after-win.xml').read_bytes()
    if a != (scratch / 'after-reload.xml').read_bytes() or a != (game / 'Saves/campaign.xml').read_bytes():
        raise RuntimeError('Portable save differs from the win or cold reload')
    if any(legacy_directory(product).glob('campaign.xml*')):
        raise RuntimeError('A fresh win unexpectedly wrote a legacy profile')
    receipt.update(save_location='Saves/campaign.xml', legacy_profile_written=False)
    mission = ET.fromstring(a).find("charPrg[@id='1']/lvl[@id='0']")
    assert mission is not None and mission.get('won') == '1' and int(mission.get('scr')) > 0
    receipt.update(identical_profile_bytes=True, profile_sha256=hashlib.sha256(a).hexdigest(),
                   anakin_mission_1=mission.attrib)
    if verify_rank:
        win, reload = receipt['executions']
        checks = {
            'fresh_initiate': '[CampaignTest] rank win=INITIATE' in win['observations'],
            'results_promotion': ('[CampaignTest] promotion flag4=True visible=True name=APPRENTICE warriorIcon=True'
                                  in win['observations']),
            'cold_apprentice': '[CampaignTest] rank reload=APPRENTICE' in reload['observations'],
        }
        receipt['rank'] = checks
    if args.overtime:
        receipt['overtime'] = check_overtime(receipt)
    (scratch / 'receipt.json').write_text(json.dumps(receipt, indent=2) + '\n', encoding='utf-8')
    if verify_rank and not all(checks.values()):
        raise RuntimeError(f'Unexpected mission 1 rank or promotion panel: {checks}')
    if args.overtime and not receipt['overtime']['passed']:
        raise RuntimeError(f"Overtime score mismatch: {receipt['overtime']}")


if __name__ == '__main__':
    p = argparse.ArgumentParser(description=__doc__)
    for name in ('project', 'editor', 'player', 'scratch'):
        p.add_argument('--' + name, type=Path, required=True)
    p.add_argument('--verify-next', action='store_true', help='Exercise the original results animations, Next and lobby return.')
    p.add_argument('--verify-rank', action='store_true', help='Check INITIATE, the APPRENTICE unlock and icon, Next and cold reload.')
    p.add_argument('--overtime', action='store_true', help='Simulate a mission over 20 minutes and check the results, Next and reloaded score.')
    p.add_argument('--render-shadows', action='store_true', help='Capture the real room camera on D3D11 with and without the player shadow.')
    main(p.parse_args())
