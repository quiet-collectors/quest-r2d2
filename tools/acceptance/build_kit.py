"""Build the portable Windows acceptance kit from versioned source files."""
import argparse
import hashlib
import json
from pathlib import Path

SOURCE = Path(__file__).resolve().parent
ENVIRONMENT = SOURCE.parent / 'environment'


def build(output):
    output.mkdir(parents=True, exist_ok=True)
    inputs = [SOURCE / 'Start-Offline-Test.cmd', SOURCE / 'run_offline.py', SOURCE / 'Инструкция.txt',
              SOURCE / 'README.md', ENVIRONMENT / 'capture_acceptance.py', ENVIRONMENT / 'snapshot_modules.py']
    manifest = dict(schema=1, purpose='Portable Quest for R2-D2 acceptance evidence capture', files={})
    for path in inputs:
        data = path.read_bytes()
        if path.suffix.lower() == '.cmd':
            data = data.replace(b'\r\n', b'\n').replace(b'\n', b'\r\n')
        dest = output / path.name
        if dest.exists() and dest.read_bytes() != data:
            raise RuntimeError(f'Existing kit differs at {dest}. Choose an empty output directory.')
        if not dest.exists():
            dest.write_bytes(data)
        manifest['files'][path.name] = hashlib.sha256(data).hexdigest()
    value = json.dumps(manifest, ensure_ascii=False, indent=2) + '\n'
    dest = output / 'manifest.json'
    if dest.exists() and dest.read_text(encoding='utf-8') != value:
        raise RuntimeError('Existing manifest differs. Choose an empty output directory.')
    dest.write_text(value, encoding='utf-8')


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('output', type=Path)
    build(parser.parse_args().output)
