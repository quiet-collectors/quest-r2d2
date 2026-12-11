"""Render a source-data reference sheet from the original bitmap Font and Alpha8 atlases."""
import argparse
import json
from pathlib import Path
import re

from PIL import Image

from bitmap_fonts import HERE, original_fonts
from native_records import resolve
from serialized_v6 import Cursor


def atlas_pixels(source, path_id):
    offset, size, type_id, class_id = source.objects[path_id]
    assert class_id == 28
    cursor = Cursor(source.data, offset)
    values = {}
    for field in source.types[type_id].children:
        if field.type == 'TypelessData':
            assert field.name == 'image data'
            length = cursor.read('I')
            pixels = source.data[cursor.offset:cursor.offset + length]
            assert cursor.offset + length == offset + size
            break
        values[field.name] = cursor.value(field)
    width, height = values['m_Width'], values['m_Height']
    assert values['m_TextureFormat'] == 1 and len(pixels) >= width * height
    return Image.frombytes('L', (width, height), pixels[:width * height]).transpose(Image.Transpose.FLIP_TOP_BOTTOM), pixels


def reference(game, runtime, project, output):
    texture_dir = project / 'Assets/Recovered/Texture2D'
    textures = {re.search(r'(?m)^guid: ([0-9a-f]+)$', meta.read_text())[1]: meta.with_suffix('')
                for meta in texture_dir.glob('*.asset.meta')}
    samples = {'12TrajanProBoldKerned200': 'The Quest for R2-D2', '20pt-TradeGothicBoldExt': 'Continue without saving'}
    sheet = Image.new('L', (360, 76))
    checked = []
    for filename, _, source, font in original_fonts(game, runtime):
        pointer = font['m_Texture']
        assert pointer['m_FileID'] == 0
        guid = resolve(filename, source, pointer)['guid']
        atlas, pixels = atlas_pixels(source, pointer['m_PathID'])
        exported = re.search(rb'(?m)^  _typelessdata: ([0-9a-f]+)\s*$', textures[guid].read_bytes())[1]
        assert bytes.fromhex(exported.decode()) == pixels
        checked.append(guid)
        name = font['m_Name']
        if name not in samples:
            continue
        glyphs = {row['index']: row for row in font['m_CharacterRects']}
        kern = {(item['first']['first'], item['first']['second']): item['second'] for item in font['m_KerningValues']}
        x = 4
        top = 5 if name.startswith('12') else 36
        previous = None
        for char in samples[name]:
            code = ord(char)
            glyph = glyphs[code]
            x += kern.get((previous, code), 0)
            uv, vert = glyph['uv'], glyph['vert']
            left, bottom = round(atlas.width * uv['x']), round(atlas.height * uv['y'])
            w, h = round(atlas.width * uv['width']), round(atlas.height * uv['height'])
            assert (w, h) == (vert['width'], -vert['height'])
            if w and h:
                pixels = atlas.crop((left, atlas.height - (bottom + h), left + w, atlas.height - bottom))
                sheet.paste(255, (round(x + vert['x']), round(top - vert['y']),
                                  round(x + vert['x']) + w, round(top - vert['y']) + h), pixels)
            x += glyph['width']
            previous = code
        assert x < sheet.width
    assert len(checked) == len(set(checked)) == 17
    output.parent.mkdir(parents=True, exist_ok=True)
    sheet.save(output)
    print(json.dumps({'source_alpha8_atlases_byte_identical': len(checked), 'reference_lines': len(samples)}))


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    repo = HERE.parents[2]
    parser.add_argument('--project', type=Path, default=repo / 'unity-project')
    parser.add_argument('--game', type=Path, default=repo / 'legacy/originals/d66ca361-8381-2257-70e7-1157e1ef6bd2-1711285296243.zip')
    parser.add_argument('--runtime', type=Path, default=repo / 'legacy/originals/UnityWebPlayer.zip')
    parser.add_argument('output', type=Path)
    args = parser.parse_args()
    reference(args.game, args.runtime, args.project, args.output)
