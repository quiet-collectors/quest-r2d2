"""Verify the RGBA mip levels independently against original Unity 2.x object data; requires Pillow."""
import argparse
import hashlib
import json
from pathlib import Path

from PIL import Image, __version__

from native_records import legacy_bundle
from serialized_v6 import Cursor, SerializedFile
from texture_blocks import MANIFEST, _field


def verify(game, recovered):
    root = MANIFEST.parents[2]
    evidence = json.loads((root / 'evidence/2026-12-11/stage2-script-recovery/texture-decode.json').read_text())
    records = json.loads(MANIFEST.read_text(encoding='utf-8'))
    bundle = legacy_bundle.read(game)
    if legacy_bundle.sha(bundle) != legacy_bundle.SOURCE_SHA:
        raise ValueError('Unexpected original bundle hash')
    _, payload, entries, _, _ = legacy_bundle.unpack(bundle)
    entries = {item['name'].lower(): item for item in entries}
    sources = {}
    mip_count = 0
    for relative, record in records.items():
        file, ident = evidence['records'][relative]['source_file_and_path_ids'][0]
        if file not in sources:
            item = entries[file.lower()]
            start = item['offset']
            sources[file] = SerializedFile(payload[start:start + item['size']])
        source = sources[file]
        start, length, type_id, class_id = source.objects[ident]
        assert class_id == 28
        cursor = Cursor(source.data, start)
        values = {}
        for field in source.types[type_id].children:
            if field.type == 'TypelessData':
                assert field.name == 'image data'
                size = cursor.read('I')
                raw = source.data[cursor.offset:cursor.offset + size]
                assert cursor.offset + size == start + length
                break
            values[field.name] = cursor.value(field)
        data = (recovered / relative).read_bytes()
        width, height = values['m_Width'], values['m_Height']
        fmt = values['m_TextureFormat']
        assert (width, height, fmt) == (record['width'], record['height'], record['format'])
        assert values['m_Name'] == _field(data, b'm_Name').decode('utf-8')
        assert bool(values['m_MipMap']) == (len(record['rgba_sha256_per_mip']) > 1)
        assert size == values['m_CompleteImageSize'] and hashlib.sha256(raw).hexdigest() == record['source_sha256']
        output = bytes.fromhex(_field(data, b'_typelessdata').decode('ascii'))
        assert _field(data, b'm_TextureFormat') == b'4'
        pos = output_pos = 0
        for digest in record['rgba_sha256_per_mip']:
            chunk_size = ((width + 3)//4)*((height + 3)//4)*(8 if fmt == 10 else 16)
            rgba = Image.frombytes('RGBA', (width, height), raw[pos:pos + chunk_size],
                                   'bcn', (1 if fmt == 10 else 3,)).tobytes()
            assert output[output_pos:output_pos + len(rgba)] == rgba
            assert hashlib.sha256(rgba).hexdigest() == digest
            pos += chunk_size
            output_pos += len(rgba)
            width, height = max(1, width//2), max(1, height//2)
            mip_count += 1
        assert pos == len(raw) and output_pos == len(output)
    print(f'{len(records)} original textures, {mip_count} mip levels, every RGBA byte verified with Pillow {__version__}')


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('game', type=Path)
    parser.add_argument('recovered', type=Path)
    options = parser.parse_args()
    verify(options.game, options.recovered)
