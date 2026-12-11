"""Launch this installed Flashpoint game and record local acceptance evidence."""
import argparse
from datetime import datetime, timezone
import hashlib
import http.client
import json
from pathlib import Path
import struct
import subprocess
import sys
import time

HERE = Path(__file__).resolve().parent
GAME_ID = 'd66ca361-8381-2257-70e7-1157e1ef6bd2'
FP = Path('D:/Flashpoint')
HOST = FP / 'FPSoftware/QuestR2D2/Browser'
LAUNCHER = FP / 'Launcher/Flashpoint.exe'
ORIGIN = 'files.maskofdestiny.com'
RESOURCE_PATH = '/LEGO/gms/download/StarWars/QuestForR2-D2.zip/QuestForR2-D2/'
QUERY = '?config=config.xml&starWarText=text.png&trivia=trivia.xml&be=Info&retUrl=&obiwanURL=&anakinURL=&asajjURL=&dookuURL='
BUNDLE = 'LegoStarWars-QuestForR2D2-1.7.3c-en.unity3d'
ORIGINALS = {
    'Launcher.html': (1036, '424f0926eafecc2e22b68ceccaa0e8a477c4102d028cdf9bb7f9b47220f8b81c'),
    'config.xml': (25202, '747c66e2f6033ffbd995428148a63fd64197d02bfe8bc39fa231bbc1312ae418'),
    'trivia.xml': (10482, '628ba2bbfbc75150b41b8db58d016e255f7fe31826f39465a3ed4967ae74620a'),
    'text.png': (51728, '06796c7715216646c51455ca69a28257493bed9449dbe28ca49dc1f2b834ea28'),
    BUNDLE: (12107567, 'cb4157615a08588bb553348d3ab644fcd1df848fd10f965c2e650d99c1a50271'),
}


def now():
    return datetime.now(timezone.utc).isoformat()


def write_json(path, value):
    path.write_text(json.dumps(value, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')


def powershell_json(command):
    result = subprocess.run(['powershell.exe', '-NoProfile', '-NonInteractive', '-Command',
                             "$ErrorActionPreference='Stop'; " + command],
                            capture_output=True, timeout=20, check=True)
    return json.loads(result.stdout.decode('utf-8-sig'))


def closed_counts():
    # Filter inside PowerShell so only counts leave the query.
    return powershell_json(r"""
    $fp = 'D:\Flashpoint\'
    $known = @('Flashpoint.exe','FlashpointSecurePlayer.exe','Flashpoint Game Server.exe','flashpointnavigator.exe','plugin-container.exe')
    $processes = @(Get-CimInstance Win32_Process)
    $active = @($processes | Where-Object {
        ($_.ExecutablePath -and $_.ExecutablePath.StartsWith($fp,[StringComparison]::OrdinalIgnoreCase)) -or
        ($_.Name -eq 'plugin-container.exe' -and $_.CommandLine -like '*D:\Flashpoint\FPSoftware\BrowserPlugins\UnityWebPlayer\Unity3d2.x\loader\npUnity3D32.dll*') })
    $unknown = @($processes | Where-Object { $_.Name -in $known -and !$_.ExecutablePath })
    [pscustomobject]@{active_flashpoint_processes=$active.Count; matching_paths_unavailable=$unknown.Count} | ConvertTo-Json -Compress
    """)


def network_snapshot(when):
    snapshot = dict(captured_utc=now(), phase=when)
    try:
        counts = powershell_json(r"""
        $physical = @(Get-NetAdapter -Physical | Where-Object Status -eq 'Up')
        $routes = @(Get-NetRoute -PolicyStore ActiveStore | Where-Object {
            $_.DestinationPrefix -in @('0.0.0.0/0','::/0') -and $_.State -ne 'Dead' })
        [pscustomobject]@{up_physical_adapter_count=$physical.Count; default_ipv4_route_count=@($routes | Where-Object AddressFamily -eq IPv4).Count; default_ipv6_route_count=@($routes | Where-Object AddressFamily -eq IPv6).Count} | ConvertTo-Json -Compress
        """)
        snapshot.update(counts)
    except (OSError, ValueError, subprocess.SubprocessError) as error:
        snapshot['snapshot_unavailable'] = type(error).__name__
    return snapshot


def probe_one(name):
    size_expected, hash_expected = ORIGINALS[name]
    suffix = QUERY if name == BUNDLE else ''
    url = 'http://' + ORIGIN + RESOURCE_PATH + name + suffix
    expected_member = ('content/' + ORIGIN + RESOURCE_PATH + name).lower()
    connection = http.client.HTTPConnection('127.0.0.1', 22500, timeout=5)
    try:
        connection.request('GET', url, headers={'Host': ORIGIN, 'Connection': 'close',
                                               'User-Agent': 'Quest-R2D2-Local-Acceptance'})
        response = connection.getresponse()
        digest = hashlib.sha256()
        size = 0
        while chunk := response.read(64 * 1024):
            size += len(chunk)
            if size > size_expected + 65536:
                raise ValueError(f'Ответ на {name} превышает ожидаемый размер.')
            digest.update(chunk)
        member = response.getheader('Zipsvr_filename')
        sha256 = digest.hexdigest()
        return dict(time_utc=now(), name=name, status=response.status, sha256=sha256, size=size,
                    expected_size=size_expected, expected_sha256=hash_expected, zipsvr_filename=member,
                    original_matches=response.status == 200 and sha256 == hash_expected and size == size_expected,
                    zip_member_matches=(member or '').lower() == expected_member)
    finally:
        connection.close()


def probe_mount(output):
    rows = []
    for name in ORIGINALS:
        try:
            rows.append(probe_one(name))
        except (OSError, ValueError, http.client.HTTPException) as error:
            rows.append(dict(time_utc=now(), name=name, error=str(error)))
    matched = all(row.get('original_matches') and row.get('zip_member_matches') for row in rows)
    write_json(output / 'local-responses.json', dict(loopback_endpoint='127.0.0.1:22500',
                all_original_hashes_and_zip_members_match=matched, responses=rows))
    return matched


def verify_kit():
    manifest = json.loads((HERE / 'manifest.json').read_text(encoding='utf-8'))
    for name, digest in manifest['files'].items():
        if Path(name).name != name or hashlib.sha256((HERE / name).read_bytes()).hexdigest() != digest:
            raise RuntimeError(f'Не совпадает файл комплекта {name}.')
    if struct.calcsize('P') != 8 or sys.version_info < (3, 8):
        raise RuntimeError('Для сборщика нужен 64-разрядный Python 3.8 или новее.')


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--dry-run', action='store_true', help='verify kit files and syntax without launching or polling')
    args = parser.parse_args()
    verify_kit()
    if args.dry_run:
        for name in ['capture_acceptance.py', 'snapshot_modules.py', 'run_offline.py']:
            source = (HERE / name).read_text(encoding='utf-8')
            compile(source, name, 'exec')
        print('Файлы комплекта и синтаксис Python проверены. Режим dry-run выполнен.')
        return
    if sys.platform != 'win32' or not LAUNCHER.is_file() or not (HOST / 'plugin-container.exe').is_file():
        raise RuntimeError('Не найдена установленная игра в D:\\Flashpoint или её отдельный хост QuestR2D2.')
    counts = closed_counts()
    if any(counts.values()):
        raise RuntimeError('Закрой Flashpoint и окна его игр, затем снова запусти этот файл.')
    stamp = datetime.now().strftime('%Y%m%d-%H%M%S-%f')
    output = HERE / 'Результаты' / stamp
    output.mkdir(parents=True, exist_ok=False)
    capture = output / 'game'
    state = dict(started_utc=now(), cold_process_check=counts, network=[network_snapshot('before_launch')],
                 launch_uri='flashpoint://run/' + GAME_ID, local_http_verified=False)
    summary = output / 'session.json'
    write_json(summary, state)
    print(f'Папка текущей проверки: {output}', flush=True)
    print('Если откроется только библиотека Flashpoint, открой карточку The Quest for R2-D2 и нажми Play.', flush=True)
    command = [sys.executable, '-X', 'utf8', '-u', str(HERE / 'capture_acceptance.py'), '--host', str(HOST),
               '--out', str(capture), '--minutes', '120', '--label', 'manual-offline']
    collector = subprocess.Popen(command)
    observed = False
    try:
        ready_deadline = time.monotonic() + 15
        journal = capture / 'events.jsonl'
        while not journal.exists() and collector.poll() is None and time.monotonic() < ready_deadline:
            time.sleep(.2)
        if not journal.exists() or collector.poll() is not None:
            raise RuntimeError('Сборщик не смог начать запись. Проверь сообщения в окне.')
        subprocess.Popen([str(LAUNCHER), state['launch_uri']], cwd=str(LAUNCHER.parent))
        state['launch_requested_utc'] = now()
        launch_time = time.monotonic()
        reminder_shown = False
        next_probe = 0
        attempts = 0
        while collector.poll() is None:
            elapsed = time.monotonic() - launch_time
            if not observed:
                observed = '"event": "game_process_observed"' in journal.read_text(encoding='utf-8')
                if observed:
                    state['host_observed_utc'] = now()
                    state['network'].append(network_snapshot('host_observed'))
                    write_json(summary, state)
                elif elapsed > 240:
                    raise RuntimeError('За 4 минуты игровой хост не появился. Закрой Flashpoint и повтори запуск.')
                elif elapsed > 20 and not reminder_shown:
                    print('Если видна библиотека, открой The Quest for R2-D2 и нажми Play.', flush=True)
                    reminder_shown = True
            # A newly copied Quest-specific Unity log means the player has requested
            # this game's URL. Only then query its known members through loopback.
            if observed and not state['local_http_verified'] and attempts < 3 and time.monotonic() >= next_probe and any(capture.glob('log_*.txt')):
                attempts += 1
                state['local_http_verified'] = probe_mount(output)
                state['http_attempts'] = attempts
                write_json(summary, state)
                next_probe = time.monotonic() + 20
            time.sleep(2)
        if collector.returncode:
            raise RuntimeError(f'Сборщик завершился с кодом {collector.returncode}.')
        result = json.loads((capture / 'capture.json').read_text(encoding='utf-8'))
        state['capture_stop_reason'] = result['reason']
        if not result['observed_pids'] or result['reason'] != 'observed_game_closed':
            raise RuntimeError('Сбор завершён до обычного закрытия игровой сессии. Папка результатов сохранена.')
        print('Сбор завершён. Верни сеть и сообщи результат прохождения и путь к этой папке.', flush=True)
        if not state['local_http_verified'] or not result['module_snapshots'] or not result['logs']:
            print('Часть технических подтверждений отсутствует. Сохрани папку для разбора.', flush=True)
    except BaseException as error:
        state['interrupted'] = str(error) or type(error).__name__
        raise
    finally:
        if collector.poll() is None:
            collector.terminate()
            collector.wait(timeout=10)
        state['network'].append(network_snapshot('capture_end'))
        state['ended_utc'] = now()
        write_json(summary, state)


if __name__ == '__main__':
    try:
        main()
    except (Exception, KeyboardInterrupt) as error:
        print('Проверка прервана. ' + (str(error) or type(error).__name__), file=sys.stderr, flush=True)
        sys.exit(1)
