"""Install/check/rollback the game-specific Flashpoint D3D11 candidate.

No launch is performed. Mutations require Flashpoint and its game hosts closed.
Only a new QuestR2D2 host, its own SecurePlayer template, and the selected
game_data row are changed. Rollback archives owned files and preserves profiles.
"""
import argparse
from datetime import datetime, timezone
import hashlib
import json
from pathlib import Path
import shutil
import sqlite3
import stat
import subprocess
import sys
import xml.etree.ElementTree as ET

from prepare_d3d11_candidate import CONFIG_SHA256, DIAGNOSTIC_CONFIG_SHA256, DLL_SHA256, PERSISTENT_CANDIDATE_DIR, ROOT
from manage_game_launch import assert_closed

GAME_ID = 'd66ca361-8381-2257-70e7-1157e1ef6bd2'
PACK_NAME = GAME_ID + '-1711285296243.zip'
PACK_HASH = 'a1e36ee241918a9fd69095d0dedfc250e2d06377ef00cb21973372e79146e0d6'
TEMPLATE_NAME = 'quest_r2d2_fixed'
SECURE_PLAYER_HASH = 'fea06ab99bcf54ed6cdbf605a9a6cab75886fde2bfb7d838dc29f5b7ae035581'
RUNTIME = {
    'loader/npUnity3D32.dll': 'e09fc6910b65ae10d18e90c38853a6dabb761ed93a8b26e1370a13e56b72df6a',
    'player/2.x.x/webplayer_win.dll': 'ea8927be3a9f6f616c06f9ac896117fb5ffb4eedfabe48a82dae300a89499e7d',
    'mono/2.x.x/mono-1-vc.dll': 'eb7e470c7753ae301b75a4bf238f9951638893fc5965fce46de95d4db82c24a7',
}

def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()

def now():
    return datetime.now(timezone.utc).isoformat()

def save(path, data):
    path.parent.mkdir(parents=True, exist_ok=True)
    temporary = path.with_name(path.name + '.writing')
    if temporary.exists():
        raise ValueError(f'Unexpected interrupted metadata write: {temporary}')
    temporary.write_text(json.dumps(data, indent=2) + '\n', encoding='utf-8')
    temporary.replace(path)

def checked_child(path, root):
    path = path.absolute(); root = root.resolve()
    resolved = path.resolve()
    if resolved == root or root not in resolved.parents:
        raise ValueError(f'Path is outside its expected parent: {path}')
    for ancestor in [path, *path.parents]:
        if ancestor.exists():
            attrs = getattr(ancestor.lstat(), 'st_file_attributes', 0)
            if ancestor.is_symlink() or attrs & getattr(stat, 'FILE_ATTRIBUTE_REPARSE_POINT', 0x400):
                raise ValueError(f'Reparse point refused: {ancestor}')
    return resolved

def source_manifest():
    m = json.loads((Path(__file__).with_name('browser-source.manifest.json')).read_text(encoding='utf-8-sig'))
    if m['schema'] != 1 or m['source_relative'] != 'FPSoftware/fpnavigator-portable/Bin/flashpointnavigator':
        raise ValueError('Unexpected browser source manifest')
    for row in m['files']:
        relative = Path(row['path'])
        if relative.is_absolute() or '..' in relative.parts:
            raise ValueError('Unsafe source manifest path')
    return m

def verify_inputs(fp, candidate, browser_manifest):
    source = fp / browser_manifest['source_relative']
    for row in browser_manifest['files']:
        path = checked_child(source / row['path'], source)
        if not path.is_file() or path.stat().st_size != row['size_bytes'] or sha(path) != row['sha256']:
            raise ValueError(f'Unexpected installed browser input: {path}')
    for name, digest in {'D3D9.dll': DLL_SHA256, 'dgVoodoo.conf': CONFIG_SHA256}.items():
        if not (candidate / name).is_file() or sha(candidate / name) != digest:
            raise ValueError(f'Unexpected graphics candidate: {candidate / name}')
    verify_game_runtime(fp)
    return source

def verify_game_runtime(fp):
    secure_player = fp / 'FPSoftware/FlashpointSecurePlayer.exe'
    if not secure_player.is_file() or sha(secure_player) != SECURE_PLAYER_HASH:
        raise ValueError('SecurePlayer executable differs from the verified installation')
    pack = fp / 'Data/Games' / PACK_NAME
    if not pack.is_file() or sha(pack) != PACK_HASH:
        raise ValueError('Original active GameZIP hash mismatch')
    runtime = fp / 'FPSoftware/BrowserPlugins/UnityWebPlayer/Unity3d2.x'
    for relative, digest in RUNTIME.items():
        if not (runtime / relative).is_file() or sha(runtime / relative) != digest:
            raise ValueError(f'Original Unity runtime mismatch: {relative}')

def build_template(fp, destination):
    runtime = fp / 'FPSoftware/BrowserPlugins/UnityWebPlayer/Unity3d2.x'
    root = ET.Element('configuration'); sections = ET.SubElement(root, 'configSections')
    ET.SubElement(sections, 'section', name='flashpointSecurePlayer',
                  type='FlashpointSecurePlayer.Shared+FlashpointSecurePlayerSection, FlashpointSecurePlayer, Version=2.1.1.0, Culture=neutral, PublicKeyToken=null')
    template = ET.SubElement(ET.SubElement(ET.SubElement(root, 'flashpointSecurePlayer'), 'templates'),
                             'template', name=TEMPLATE_NAME)
    command = f'"{destination / "Browser/flashpointnavigator.exe"}" -no-remote -profile "{destination / "Profile"}" "%FP_URL%"'
    ET.SubElement(template, 'mode', name='SOFTWARE', commandLine=command)
    mods = ET.SubElement(template, 'modifications'); env = ET.SubElement(mods, 'environmentVariables')
    for key, value in {'FP_UNITY_PATH': str(runtime / 'loader'),
                       'MOZ_PLUGIN_PATH': str(runtime / 'loader'),
                       'FP_BROWSER_PLUGINS': str(fp / 'FPSoftware/BrowserPlugins'),
                       'MOZ_NO_REMOTE': '1'}.items():
        ET.SubElement(env, 'environmentVariable', name=key, value=value)
    registry = ET.SubElement(mods, 'registryStates', binaryType='SCS_32BIT_BINARY')
    for key, value in [('Directory', str(runtime)), ('UnityWebPlayerReleaseChannel', 'Stable')]:
        ET.SubElement(registry, 'registryState', type='VALUE', keyName=r'HKEY_CURRENT_USER\Software\Unity\WebPlayer',
                      valueName=key, value=value, valueKind='String')
    ET.indent(root, space='  ')
    return ET.tostring(root, encoding='utf-8', xml_declaration=True)

def write_profile(destination):
    # Reuse the task-profile defaults helper. It never reads an existing profile.
    sys.path.insert(0, str(ROOT / 'tools/environment'))
    from prepare_graphics_host import write_fresh_profile_preferences
    profile = destination / 'Profile'; profile.mkdir()
    return write_fresh_profile_preferences(profile, destination / 'Downloads')

def call_db(mode, fp, receipt):
    helper = Path(__file__).with_name('manage_game_launch.py')
    if not helper.is_file(): raise ValueError('Row-specific database helper is missing')
    command = [sys.executable, str(helper), mode, '--flashpoint', str(fp), '--receipt', str(receipt)]
    result = subprocess.run(command, capture_output=True, text=True)
    if result.stdout: print(result.stdout.strip())
    if result.returncode:
        raise ValueError(f'Database helper {mode} failed: {result.stderr.strip()}')

def receipt_targets(receipt, fp, receipt_path):
    destination = checked_child(fp / 'FPSoftware/QuestR2D2', fp)
    template = checked_child(fp / 'FPSoftware/FlashpointSecurePlayerConfigs' / (TEMPLATE_NAME + '.config'), fp)
    if receipt['schema'] != 1 or receipt['flashpoint_root'] != str(fp) or receipt['destination'] != str(destination) or receipt['template'] != str(template):
        raise ValueError('Receipt does not own the requested installation')
    if receipt['game_id'] != GAME_ID or receipt['template_name'] != TEMPLATE_NAME:
        raise ValueError('Receipt belongs to another game/template')
    if receipt['database_receipt'] != str(receipt_path.with_name('game-launch-row.json')):
        raise ValueError('Receipt points to an unexpected row journal')
    return destination, template

def verify_installed(receipt, fp, receipt_path, check_db=True):
    destination, template = receipt_targets(receipt, fp, receipt_path)
    verify_game_runtime(fp)
    expected = {'Browser/' + row['path']: row['sha256'] for row in source_manifest()['files']}
    owned = {row['path']: row['sha256'] for row in receipt['immutable_files']}
    config_hash = owned.get('Browser/dgVoodoo.conf')
    if config_hash not in (CONFIG_SHA256, DIAGNOSTIC_CONFIG_SHA256):
        raise ValueError('Receipt contains an unrecognized dgVoodoo.conf hash')
    expected.update({'Browser/D3D9.dll': DLL_SHA256, 'Browser/dgVoodoo.conf': config_hash})
    if len(owned) != len(receipt['immutable_files']) or set(owned) != set(expected) | {'Profile/user.js'}:
        raise ValueError('Receipt immutable file list differs from the intended host')
    if any(owned[key] != value for key, value in expected.items()):
        raise ValueError('Receipt changes pinned browser/wrapper hashes')
    for row in receipt['immutable_files']:
        path = checked_child(destination / row['path'], destination)
        if not path.is_file() or sha(path) != row['sha256']:
            raise ValueError(f'Installed owned file changed/missing: {path}')
    expected_template = hashlib.sha256(build_template(fp, destination)).hexdigest()
    if receipt['template_sha256'] != expected_template or not template.is_file() or sha(template) != expected_template:
        raise ValueError('Owned SecurePlayer template changed/missing')
    if check_db: call_db('check', fp, Path(receipt['database_receipt']))
    return dict(checked_utc=now(), all_owned_files_match=True, original_pack_and_runtime_match=True,
                database_checked=check_db, scope='Disk/row verification only; not a runtime or gameplay test')

def main():
    ap = argparse.ArgumentParser(description=__doc__)
    ap.add_argument('--mode', required=True, choices=['install', 'check', 'rollback'])
    ap.add_argument('--flashpoint-root', type=Path, default=Path('D:/Flashpoint'))
    ap.add_argument('--candidate-dir', type=Path, default=PERSISTENT_CANDIDATE_DIR)
    ap.add_argument('--receipt', required=True, type=Path)
    ap.add_argument('--database-backup', type=Path)
    args = ap.parse_args(); fp = args.flashpoint_root.resolve(); receipt_path = args.receipt.resolve()
    destination = checked_child(fp / 'FPSoftware/QuestR2D2', fp)
    template = checked_child(fp / 'FPSoftware/FlashpointSecurePlayerConfigs' / (TEMPLATE_NAME + '.config'), fp)
    backups = fp / 'FPSoftware/QuestR2D2-backups'
    if receipt_path.name.lower() == 'game-launch-row.json':
        raise ValueError('Installation receipt filename must differ from its companion row journal')
    if receipt_path == destination or destination in receipt_path.parents or receipt_path == template or receipt_path == backups or backups in receipt_path.parents:
        raise ValueError('Receipt must remain outside the owned host/template/rollback archive')
    if args.database_backup:
        db_backup = args.database_backup.resolve()
        if db_backup == destination or destination in db_backup.parents or db_backup == receipt_path or db_backup == receipt_path.with_name('game-launch-row.json') or db_backup == template or db_backup == backups or backups in db_backup.parents:
            raise ValueError('Full database backup must remain separate from host and journals')
    if args.mode == 'install':
        assert_closed(fp)
        if receipt_path.exists():
            receipt = json.loads(receipt_path.read_text(encoding='utf-8-sig'))
            if receipt['status'] != 'installed':
                raise ValueError('Existing receipt is incomplete/rolled back; inspect it or use rollback, not overwrite')
            print(json.dumps(verify_installed(receipt, fp, receipt_path), indent=2)); return
        if destination.exists() or template.exists():
            raise ValueError('Refusing an existing unowned QuestR2D2 directory or task template')
        manifest = source_manifest(); candidate = args.candidate_dir.resolve()
        source = verify_inputs(fp, candidate, manifest)
        db_receipt = receipt_path.with_name('game-launch-row.json')
        if db_receipt.exists(): raise ValueError('Unowned row receipt already exists')
        call_db('plan', fp, db_receipt)
        if args.database_backup:
            db_backup = args.database_backup.resolve()
            db_backup.parent.mkdir(parents=True, exist_ok=True)
            with db_backup.open('xb'): pass
            original_db = fp / 'Data/flashpoint.sqlite'
            with sqlite3.connect(original_db.as_uri() + '?mode=ro', uri=True) as db_source:
                with sqlite3.connect(str(db_backup)) as db_copy:
                    db_source.backup(db_copy)
        receipt = dict(schema=1, status='preparing_files', created_utc=now(),
                       flashpoint_root=str(fp), destination=str(destination), template=str(template),
                       template_name=TEMPLATE_NAME, game_id=GAME_ID, database_receipt=str(db_receipt),
                       destination_created_by_receipt=False, template_created_by_receipt=False,
                       immutable_files=[], profile_policy='Fresh task-only profile; preserve at rollback',
                       full_database_backup=str(args.database_backup.resolve()) if args.database_backup else None,
                       scope='Candidate integration; acceptance requires independent cold/runtime tests')
        save(receipt_path, receipt)
        try:
            destination.mkdir(); receipt['destination_created_by_receipt'] = True; save(receipt_path, receipt)
            browser = destination / 'Browser'; browser.mkdir()
            for row in manifest['files']:
                target = checked_child(browser / row['path'], browser); target.parent.mkdir(parents=True, exist_ok=True)
                shutil.copyfile(source / row['path'], target)
                if sha(target) != row['sha256']: raise ValueError('Browser changed during copy')
                receipt['immutable_files'].append(dict(path='Browser/' + row['path'], sha256=row['sha256']))
            for name, digest in {'D3D9.dll': DLL_SHA256, 'dgVoodoo.conf': CONFIG_SHA256}.items():
                target = browser / name
                if target.exists(): raise ValueError('Unexpected graphics file already exists in browser source')
                shutil.copyfile(candidate / name, target)
                if sha(target) != digest: raise ValueError('Graphics candidate changed during copy')
                receipt['immutable_files'].append(dict(path='Browser/' + name, sha256=digest))
            prefs = write_profile(destination)
            receipt['immutable_files'].append(dict(path='Profile/user.js', sha256=sha(prefs)))
            template_bytes = build_template(fp, destination)
            with template.open('xb') as f:
                receipt['template_created_by_receipt'] = True; save(receipt_path, receipt)
                f.write(template_bytes)
            receipt['template_sha256'] = hashlib.sha256(template_bytes).hexdigest()
            receipt['status'] = 'files_prepared'; save(receipt_path, receipt)
            verify_installed(receipt, fp, receipt_path, check_db=False)
            assert_closed(fp)
            call_db('install', fp, db_receipt)
            receipt['status'] = 'installed'; receipt['installed_utc'] = now(); save(receipt_path, receipt)
            print(json.dumps(verify_installed(receipt, fp, receipt_path), indent=2))
        except Exception as error:
            receipt['status'] = 'install_failed'; receipt['failure'] = str(error); save(receipt_path, receipt)
            raise
        print(f'Installed only game {GAME_ID}; receipt {receipt_path}. No game launched.'); return
    receipt = json.loads(receipt_path.read_text(encoding='utf-8-sig'))
    destination, template = receipt_targets(receipt, fp, receipt_path)
    if args.mode == 'check':
        if receipt['status'] != 'installed': raise ValueError('Receipt is not installed')
        print(json.dumps(verify_installed(receipt, fp, receipt_path), indent=2)); return
    assert_closed(fp)
    if receipt['status'] == 'rolled_back': print('Already rolled back'); return
    if template.exists() and not receipt.get('template_created_by_receipt'):
        raise ValueError('Rollback refused: template exists but this receipt did not create it')
    if destination.exists() and not receipt.get('destination_created_by_receipt'):
        raise ValueError('Rollback refused: host exists but this receipt did not create it')
    if template.exists() and 'template_sha256' in receipt and sha(template) != receipt['template_sha256']:
        raise ValueError('Rollback refused: task template changed; preserve and inspect it first')
    db_receipt = Path(receipt['database_receipt'])
    if db_receipt.exists(): call_db('rollback', fp, db_receipt)
    backup_root = checked_child(fp / 'FPSoftware/QuestR2D2-backups', fp)
    backup_root.mkdir(exist_ok=True)
    if receipt.get('rollback_backup_directory'):
        backup = checked_child(Path(receipt['rollback_backup_directory']), backup_root)
        if backup.parent != backup_root or not backup.is_dir():
            raise ValueError('Interrupted rollback archive is not the expected existing directory')
    else:
        backup = checked_child(backup_root / datetime.now(timezone.utc).strftime('%Y%m%dT%H%M%S%fZ'), backup_root)
        backup.mkdir()
        receipt['rollback_backup_directory'] = str(backup); save(receipt_path, receipt)
    # Explicitly verified absolute targets stay below this Flashpoint's own FPSoftware.
    # Directory move preserves every profile/cache/user-added file; nothing is deleted.
    if destination.exists():
        target = checked_child(backup / 'QuestR2D2', backup)
        if target.exists(): raise ValueError('Both host and rollback archive exist; refusing to overwrite either')
        destination.rename(target)
    if template.exists():
        target = checked_child(backup / template.name, backup)
        if target.exists(): raise ValueError('Both template and rollback archive exist; refusing to overwrite either')
        template.rename(target)
    receipt.update(status='rolled_back', rolled_back_utc=now(), backup_directory=str(backup))
    save(receipt_path, receipt)
    print(f'Original game launch restored; own files/profile archived at {backup}')

if __name__ == '__main__':
    main()
