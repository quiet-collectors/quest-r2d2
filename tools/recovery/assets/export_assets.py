"""Reproduce the original Quest Web Player to editable Unity YAML export offline."""
import argparse
import hashlib
import os
from pathlib import Path
import shutil
import subprocess
import sys
import zipfile


HERE = Path(__file__).resolve().parent
REPO = HERE.parents[2]
sys.path.insert(0, str(REPO / 'tools' / 'instrumentation'))
import legacy_bundle

CORE_HASH = '563b16274bea17d3a84653579728cd3b34d39306cd60cea5e2eeb0a5b36c42be'
RUNTIME_HASH = 'e049740583e448b78e1075fef4b5d963de418060afd6b6e491dbbdb0d239ea09'
ORIGINALS = REPO / 'legacy' / 'originals'


def verify(path, expected):
    with path.open('rb') as file:
        actual = hashlib.file_digest(file, 'sha256').hexdigest()
    if actual != expected:
        raise ValueError(f'Unexpected SHA-256 for {path.name}: {actual}')


def stage(game_zip, runtime_zip, destination):
    bundle = legacy_bundle.read(game_zip)
    if legacy_bundle.sha(bundle) != legacy_bundle.SOURCE_SHA:
        raise ValueError('The game archive must contain the original verified UnityWeb bundle')
    verify(runtime_zip, RUNTIME_HASH)
    managed = destination / 'Managed'
    managed.mkdir(parents=True)
    (destination / 'Quest.unity3d').write_bytes(bundle)
    (destination / 'Quest.html').write_text('<html></html>\n', encoding='ascii')
    _, payload, members, _, _ = legacy_bundle.unpack(bundle)
    for member in members:
        name = member['name']
        if name.endswith('.dll') and Path(name).name == name:
            start = member['offset']
            (managed / name).write_bytes(payload[start:start + member['size']])
    with zipfile.ZipFile(runtime_zip) as archive:
        engine = 'UnityWebPlayer/Unity3d2.x/player/2.x.x/Data/'
        for name in archive.namelist():
            if name.startswith(engine + 'lib/') and name.endswith('.dll'):
                (managed / Path(name).name).write_bytes(archive.read(name))
        (managed / 'mscorlib.dll').write_bytes(archive.read(
            'UnityWebPlayer/Unity3d2.x/mono/2.x.x/Data/lib/mscorlib.dll'))
        (destination / 'unity default resources').write_bytes(archive.read(engine + 'unity default resources'))


def run(scratch, game_zip, runtime_zip):
    scratch = scratch.resolve()
    scratch.mkdir(parents=True, exist_ok=False)
    archive = HERE / 'vendor' / 'utiny-core-20609ce2.zip'
    verify(archive, CORE_HASH)
    source = scratch / 'source'
    with zipfile.ZipFile(archive) as upstream:
        upstream.extractall(source)
    # git apply also works on an extracted source tree without a Git repository.
    git_env = {**os.environ, 'GIT_CEILING_DIRECTORIES': str(source.parent)}
    patch = str(HERE / 'utiny-2.5.patch')
    subprocess.run(['git', 'apply', '--whitespace=nowarn', patch], cwd=source, check=True, env=git_env)
    subprocess.run(['git', 'apply', '--reverse', '--check', patch], cwd=source, check=True, env=git_env)
    project = scratch / 'harness'
    project.mkdir()
    (project / 'NuGet.Config').write_text(
        '<configuration><packageSources><clear /></packageSources></configuration>\n', encoding='utf-8')
    for name in ('Ripper.csproj', 'ExportGame.cs'):
        shutil.copyfile(HERE / name, project / name)
    stage(game_zip, runtime_zip, scratch / 'input')
    env = {**os.environ, 'DOTNET_CLI_HOME': str(scratch), 'DOTNET_SKIP_FIRST_TIME_EXPERIENCE': '1',
           'DOTNET_CLI_TELEMETRY_OPTOUT': '1'}
    subprocess.run(['dotnet', 'build', str(project / 'Ripper.csproj'), '-c', 'Release',
                    '-p:UTinySource=' + str(source), '-o', str(scratch / 'bin')], check=True, env=env)
    with (scratch / 'export.log').open('wb') as log:
        subprocess.run(['dotnet', str(scratch / 'bin' / 'Ripper.dll'), str(scratch / 'input'),
                        str(scratch / 'export')], check=True, env=env, stdout=log, stderr=subprocess.STDOUT)
    print(scratch / 'export')


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('scratch', type=Path, help='new working directory for build and raw export')
    parser.add_argument('--game', type=Path, default=ORIGINALS / 'd66ca361-8381-2257-70e7-1157e1ef6bd2-1711285296243.zip')
    parser.add_argument('--runtime', type=Path, default=ORIGINALS / 'UnityWebPlayer.zip')
    args = parser.parse_args()
    run(args.scratch, args.game, args.runtime)
