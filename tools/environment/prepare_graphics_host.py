"""Prepare an isolated copy of the installed browser, without launching or deploying it.

Copies only fpnav Bin/flashpointnavigator; never copies User or Backups.
The generated SecurePlayer template stays in the destination until explicitly installed.
No graphics wrapper is installed by this script.
"""
import argparse, datetime, hashlib, json, pathlib, shutil, xml.etree.ElementTree as ET

def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()

def write_fresh_profile_preferences(profile, downloads):
    """Reproduce installed portable defaults without reading a user profile."""
    user_js = profile / 'user.js'
    if user_js.exists():
        raise SystemExit('Refusing to overwrite an existing profile/user.js.')
    downloads.mkdir(parents=True, exist_ok=True)
    prefs = {
        'network.proxy.type': 1,
        'network.proxy.http': '127.0.0.1', 'network.proxy.http_port': 22500,
        'network.proxy.ssl': '127.0.0.1', 'network.proxy.ssl_port': 22500,
        'network.proxy.ftp': '127.0.0.1', 'network.proxy.ftp_port': 22500,
        'network.proxy.socks': '127.0.0.1', 'network.proxy.socks_port': 22500,
        'network.proxy.share_proxy_settings': True,
        'browser.cache.disk.enable': False,
        'browser.cache.disk.parent_directory': str(profile.resolve()),
        'browser.download.lastDir': str(downloads.resolve()),
        'browser.shell.checkDefaultBrowser': False,
        'browser.taskbar.lists.enabled': False,
        'browser.startup.page': 0,
    }
    lines = ['// Task-only fresh profile; values reproduced from installed FPNavigator defaults/ini.',
             '// No user profile, history, cookies, passwords or graphics preferences were copied.']
    lines += [f'user_pref({json.dumps(key)}, {json.dumps(value)});' for key, value in prefs.items()]
    user_js.write_text('\n'.join(lines) + '\n', encoding='utf-8')
    return user_js

def main():
    ap = argparse.ArgumentParser(description=__doc__)
    ap.add_argument('--flashpoint', required=True, type=pathlib.Path)
    ap.add_argument('--out', required=True, type=pathlib.Path)
    ap.add_argument('--template-name', default='quest_r2d2_graphics_host')
    a = ap.parse_args(); fp = a.flashpoint.resolve(); out = a.out.resolve()
    src = fp / 'FPSoftware/fpnavigator-portable/Bin/flashpointnavigator'
    if not (src / 'flashpointnavigator.exe').is_file():
        raise SystemExit('Installed browser executable is missing.')
    if out.exists():
        raise SystemExit('Refusing to overwrite an existing host directory; choose a fresh task path.')
    if out == src or src in out.parents or fp in out.parents:
        raise SystemExit('Destination must be separate from the installed Flashpoint tree.')
    out.mkdir(parents=True)
    browser = out / 'browser'; shutil.copytree(src, browser)
    profile = out / 'profile'; defaults = browser / 'defaults/profile'
    if defaults.is_dir():
        shutil.copytree(defaults, profile)
        profile_source = str(src / 'defaults/profile')
    else:
        profile.mkdir()
        profile_source = 'fresh empty directory; no installed defaults/profile exists'
    profile_prefs = write_fresh_profile_preferences(profile, out / 'downloads')
    unity = fp / 'FPSoftware/BrowserPlugins/UnityWebPlayer/Unity3d2.x'
    root = ET.Element('configuration')
    sections = ET.SubElement(root, 'configSections')
    ET.SubElement(sections, 'section', name='flashpointSecurePlayer',
                  type='FlashpointSecurePlayer.Shared+FlashpointSecurePlayerSection, FlashpointSecurePlayer, Version=2.1.1.0, Culture=neutral, PublicKeyToken=null')
    templates = ET.SubElement(ET.SubElement(root, 'flashpointSecurePlayer'), 'templates')
    template = ET.SubElement(templates, 'template', name=a.template_name)
    command = f'"{browser / "flashpointnavigator.exe"}" -no-remote -profile "{profile}" "%FP_URL%"'
    ET.SubElement(template, 'mode', name='SOFTWARE', commandLine=command)
    mods = ET.SubElement(template, 'modifications'); env = ET.SubElement(mods, 'environmentVariables')
    for key, value in {'FP_UNITY_PATH': str(unity / 'loader'),
                       'MOZ_PLUGIN_PATH': str(unity / 'loader'),
                       'FP_BROWSER_PLUGINS': str(fp / 'FPSoftware/BrowserPlugins'),
                       'MOZ_NO_REMOTE': '1'}.items():
        ET.SubElement(env, 'environmentVariable', name=key, value=value)
    registry = ET.SubElement(mods, 'registryStates', binaryType='SCS_32BIT_BINARY')
    for key, value in [('Directory', str(unity)), ('UnityWebPlayerReleaseChannel', 'Stable')]:
        ET.SubElement(registry, 'registryState', type='VALUE',
                      keyName=r'HKEY_CURRENT_USER\Software\Unity\WebPlayer', valueName=key,
                      value=value, valueKind='String')
    ET.indent(root, space='  ')
    config = out / (a.template_name + '.config')
    ET.ElementTree(root).write(config, encoding='utf-8', xml_declaration=True)
    rows = []
    for p in sorted(browser.rglob('*')):
        if p.is_file():
            rel = p.relative_to(browser); original = src / rel
            copied_hash = sha(p); source_hash = sha(original)
            rows.append(dict(relative_path=str(rel), size_bytes=p.stat().st_size,
                             sha256=copied_hash, source_sha256=source_hash, matches=copied_hash == source_hash))
    manifest = dict(prepared_at=datetime.datetime.now().astimezone().isoformat(),
                    status='PREPARED ONLY: not launched, no wrapper installed, template not deployed',
                    browser_source=str(src), browser_copy=str(browser), profile=str(profile),
                    profile_source=profile_source, template=str(config), template_sha256=sha(config),
                    profile_preferences=str(profile_prefs), profile_preferences_sha256=sha(profile_prefs),
                    browser_files=rows)
    (out / 'host-manifest.json').write_text(json.dumps(manifest, indent=2), encoding='utf-8')
    if not all(row['matches'] for row in rows):
        raise SystemExit('Browser copy hash mismatch.')
    print(json.dumps({key: value for key, value in manifest.items() if key != 'browser_files'}, indent=2))
    print(f'{len(rows)} browser files copied and hash-verified; no User/Backups profiles copied.')

if __name__ == '__main__':
    main()
