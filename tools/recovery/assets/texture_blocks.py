"""Expand the original BC1/BC3 block rows into cropped, bottom-first Unity RGBA32 mip levels."""
import hashlib
import json
from pathlib import Path
import re
import struct


def decode_level(encoded, width, height, fmt):
    if fmt not in (10, 12):
        raise ValueError(f'Unsupported Unity texture format {fmt}')
    step = 8 if fmt == 10 else 16
    columns = (width + 3) // 4
    rows = (height + 3) // 4
    if len(encoded) != columns * rows * step:
        raise ValueError('Unexpected compressed level size')
    pixels = bytearray(width * height * 4)
    for row in range(rows):
        for column in range(columns):
            block = (row * columns + column) * step
            first, second, rgb_bits = struct.unpack_from('<HHI', encoded, block + step - 8)
            colors = []
            for value in (first, second):
                r, g, b = value >> 11, (value >> 5) & 63, value & 31
                colors.append(((r << 3) | (r >> 2), (g << 2) | (g >> 4), (b << 3) | (b >> 2)))
            if first > second or fmt == 12:
                colors.extend(tuple((a*k + b*(3-k))//3 for a,b in zip(colors[0],colors[1])) for k in (2,1))
            else:
                colors.extend([tuple((a+b)//2 for a,b in zip(*colors)), (0,0,0)])
            if fmt == 12:
                a, b = encoded[block:block+2]
                if a > b:
                    alphas = [a,b] + [(a*k+b*(7-k))//7 for k in range(6,0,-1)]
                else:
                    alphas = [a,b] + [(a*k+b*(5-k))//5 for k in range(4,0,-1)] + [0,255]
                alpha_bits = int.from_bytes(encoded[block+2:block+8], 'little')
            for y in range(min(4, height - row * 4)):
                for x in range(min(4, width - column * 4)):
                    sample = y*4 + x
                    color = (rgb_bits >> (2*sample)) & 3
                    if fmt == 12:
                        alpha = alphas[(alpha_bits >> (3*sample)) & 7]
                    else:
                        alpha = 0 if color == 3 and first <= second else 255
                    index = ((row*4 + y)*width + column*4 + x)*4
                    pixels[index:index+4] = (*colors[color], alpha)
    return bytes(pixels)


MANIFEST = Path(__file__).resolve().parents[3] / 'manifests/recovery/unaligned-block-textures.json'


def _field(data, name):
    match = re.search(rb'(?m)^  ' + name + rb': ([^\r\n]+)', data)
    if not match:
        raise ValueError(f'Missing Texture2D field {name!r}')
    return match[1]


def expand_unaligned_textures(recovered):
    records = json.loads(MANIFEST.read_text(encoding='utf-8'))
    pending = {}
    for relative, record in records.items():
        path = recovered / relative
        data = path.read_bytes()
        width, height = record['width'], record['height']
        fmt = int(_field(data, b'm_TextureFormat'))
        if (int(_field(data, b'm_Width')), int(_field(data, b'm_Height'))) != (width, height):
            raise ValueError(f'Unexpected dimensions in {path}')
        raw = bytes.fromhex(_field(data, b'_typelessdata').decode('ascii'))
        if any(int(_field(data, field)) != len(raw) for field in (b'm_CompleteImageSize', b'image data')):
            raise ValueError(f'Unexpected stored length in {path}')
        hashes = record['rgba_sha256_per_mip']
        original_format = record['format']
        if fmt == original_format:
            if hashlib.sha256(raw).hexdigest() != record['source_sha256']:
                raise ValueError(f'Unexpected original pixels in {path}')
            expected_mips = record['exported_mips']
        elif fmt == 4:
            expected_mips = len(hashes)
        else:
            raise ValueError(f'Unexpected format {fmt} in {path}')
        if int(_field(data, b'm_MipCount')) != expected_mips:
            raise ValueError(f'Unexpected mip count in {path}')
        pos = 0
        rgba = bytearray()
        for expected_hash in hashes:
            if fmt == 4:
                size = width * height * 4
                level = raw[pos:pos + size]
            else:
                size = ((width + 3)//4) * ((height + 3)//4) * (8 if fmt == 10 else 16)
                level = decode_level(raw[pos:pos + size], width, height, fmt)
            if hashlib.sha256(level).hexdigest() != expected_hash:
                raise ValueError(f'RGBA level digest mismatch in {path} at {width} x {height}')
            if fmt != 4:
                rgba.extend(level)
            pos += size
            width, height = max(1, width//2), max(1, height//2)
        if pos != len(raw):
            raise ValueError(f'Trailing or incomplete original mip in {path}')
        if fmt == 4:
            continue
        for field, value in ((b'm_TextureFormat', 4), (b'm_CompleteImageSize', len(rgba)),
                             (b'image data', len(rgba)), (b'm_MipCount', len(hashes)),
                             (b'_typelessdata', rgba.hex())):
            data = re.sub(rb'(?m)^(  ' + field + rb': )[^\r\n]+',
                          lambda m: m[1] + str(value).encode('ascii'), data, count=1)
        pending[path] = data
    for path, data in pending.items():
        path.write_bytes(data)
    return len(records)


if __name__ == '__main__':
    import argparse
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('recovered', type=Path)
    print(expand_unaligned_textures(parser.parse_args().recovered))
