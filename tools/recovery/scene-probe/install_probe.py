"""Install the Editor-only scene diagnostic in a scratch copy of the Quest project."""
import argparse
from pathlib import Path


def install(project, check_only=False):
    here = Path(__file__).resolve().parent
    production = (here.parents[2] / 'unity-project').resolve()
    root = project.resolve(strict=True)
    if production == root or production in root.parents or root in production.parents:
        raise ValueError('Use a separate scratch project copy.')
    build_settings = root / 'ProjectSettings' / 'EditorBuildSettings.asset'
    if not build_settings.is_file() or build_settings.read_bytes().count(b'path: Assets/Recovered/Scenes/') != 27:
        raise ValueError('Expected a scratch copy with the original 27 Quest scenes.')
    source = here / 'QuestSceneProbe.cs'
    target = root / 'Assets' / 'Editor' / 'QuestSceneProbe.cs'
    data = source.read_bytes()
    if target.exists() and target.read_bytes() != data:
        raise ValueError(f'Different diagnostic already exists: {target}')
    if not check_only and not target.exists():
        target.parent.mkdir(parents=True, exist_ok=True)
        with target.open('xb') as stream:
            stream.write(data)
    return target


if __name__ == '__main__':
    cli = argparse.ArgumentParser(description=__doc__)
    cli.add_argument('project', type=Path)
    cli.add_argument('--check-only', action='store_true')
    args = cli.parse_args()
    print(install(args.project, args.check_only))
