"""Extract Editor payloads from the verified Unity 6000.3.30f1 offline installer."""
import argparse
import hashlib
import json
from pathlib import Path, PurePosixPath
import struct
import sys

HERE = Path(__file__).resolve().parent
INSTALLER_SHA = '9e41080552187a8d3cc4534e00b7df1b008c5a081b0f011f596a4ae0054d3b4a'
READER_SHA = 'a1f93abead5a80405ca979c622b6b8214c6d581d7e1fb11bbfffdfee2bbd4d99'
ENGINE_FILES = 50269


def sha(path):
    with path.open('rb') as src:
        return hashlib.file_digest(src, 'sha256').hexdigest()


def records(archive):
    if not (archive.solid and archive.chunked and archive.entsize == 36):
        raise ValueError('Different installer layout')
    start, count = archive.blocks[2]
    directory = '$PLUGINSDIR'
    saved = None
    result = {}
    for i in range(count):
        op, *p = struct.unpack_from('<9I', archive.h, start + i * archive.entsize)
        if op == 11 and p[1]:
            value = archive.string(p[0]).replace('\\', '/').rstrip('/')
            if value.startswith('$_OUTDIR'):
                if saved is None:
                    raise ValueError('Uninitialized File /r output path')
                value = saved + value[len('$_OUTDIR'):]
            directory = value
        elif op == 27 and p[0] == 31:
            if archive.string(p[1]) != '$OUTDIR' or p[2] or p[3]:
                raise ValueError('Unexpected $_OUTDIR assignment')
            saved = directory
        elif op == 20:
            name = archive.string(p[1]).replace('\\', '/')
            source = name if name.startswith('$') and '/' in name else directory + '/' + name
            if not source.startswith('$INSTDIR/Editor/'):
                if not source.startswith(('$PLUGINSDIR/', '$TEMP/', '$OUTDIR/')):
                    raise ValueError(f'Unexpected non-Editor target {source}')
                continue
            relative = PurePosixPath(source.removeprefix('$INSTDIR/'))
            if relative.is_absolute() or any(part in ('..', '.') or ':' in part or '$' in part for part in relative.parts):
                raise ValueError(f'Unsafe output path {relative}')
            key = str(relative).casefold()
            offset = p[2] | p[3] << 32
            if key in result and result[key][1] != offset:
                raise ValueError(f'Conflicting file records for {relative}')
            result[key] = (str(relative), offset)
    if len(result) != ENGINE_FILES:
        raise ValueError(f'Expected {ENGINE_FILES} Editor files, got {len(result)}')
    return sorted(result.values(), key=lambda entry: entry[1])


def unpack(installer, out, managed_only):
    vendor = HERE / 'vendor'
    if sha(installer) != INSTALLER_SHA or sha(vendor / 'nsis.py') != READER_SHA:
        raise ValueError('Installer or NSIS reader SHA-256 mismatch')
    sys.path.insert(0, str(vendor))
    import nsis
    archive = nsis.Nsis(str(installer.resolve()))
    try:
        entries = records(archive)
        if managed_only:
            entries = [e for e in entries if e[0].startswith('Editor/Data/Managed/')]
        out.mkdir(parents=True, exist_ok=False)
        report = []
        for idx, (rel, offset) in enumerate(entries, 1):
            dst = out / rel
            dst.parent.mkdir(parents=True, exist_ok=True)
            size = struct.unpack('<Q', archive._stream(offset, 8))[0]
            cursor, remaining = offset + 8, size
            if size > archive.usize - cursor:
                raise ValueError(f'Invalid record length for {rel}')
            digest = hashlib.sha256()
            with dst.open('xb') as f:
                while remaining:
                    page, within = divmod(cursor, nsis.CHUNK)
                    block = archive._chunk(page)[within:within + remaining]
                    if not block:
                        raise ValueError(f'Short installer data for {rel}')
                    f.write(block)
                    digest.update(block)
                    cursor += len(block)
                    remaining -= len(block)
            report.append({'path': rel, 'size': size, 'sha256': digest.hexdigest()})
            if idx % 2000 == 0:
                print(f'{idx}/{len(entries)} files', flush=True)
        (out / 'extracted-manifest.json').write_text(json.dumps(report, indent=2) + '\n', encoding='utf-8')
        print(f'{len(report)} files extracted to {out.resolve()}')
    finally:
        archive.close()


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('installer', type=Path)
    parser.add_argument('out', type=Path, help='fresh directory for Editor and the extraction receipt')
    parser.add_argument('--managed-only', action='store_true', help='extract only the 296 original managed files')
    args = parser.parse_args()
    unpack(args.installer, args.out, args.managed_only)
