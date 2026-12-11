"""Recover bitmap glyph advances and kerning directly from the two legacy archives."""
import argparse
import hashlib
import json
from pathlib import Path
import re
import sys

from native_records import asset_guid, legacy_bundle, resolve
from serialized_v6 import Cursor, SerializedFile

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE.parent / 'skin'))
from restore_skins import original_resources

GLYPH = re.compile(rb"(?m)^    index: (-?\d+)\r?\n((?:      ?[^\n]+\n|    (?:uv|vert):\r?\n)+?)    advance: ([-.\deE+]+)(?=\r?$)")


def original_fonts(game, runtime):
    packed = legacy_bundle.read(game)
    if legacy_bundle.sha(packed) != legacy_bundle.SOURCE_SHA:
        raise ValueError('Unexpected source game bundle')
    _, payload, entries, _, _ = legacy_bundle.unpack(packed)
    files = [(item['name'].lower(), SerializedFile(payload[item['offset']:item['offset'] + item['size']]))
             for item in entries if item['name'].lower().startswith('sharedassets')]
    files.append(('unity default resources', original_resources(runtime)))
    for filename, source in files:
        for path_id, (_, _, _, class_id) in source.objects.items():
            if class_id == 128:
                yield filename, path_id, source, source.object(path_id)


def corrected_yaml(data, source):
    glyphs = {row['index']: row['width'] for row in source['m_CharacterRects']}
    found = set()

    def advance(match):
        code = int(match[1])
        if code not in glyphs or code in found:
            raise ValueError(f'Unexpected or duplicate glyph {code} in {source["m_Name"]}')
        found.add(code)
        width = glyphs[code]
        if float(match[3]) not in (0, width):
            raise ValueError(f'Conflicting glyph advance for {code} in {source["m_Name"]}')
        return match[0][:match.start(3) - match.start()] + format(width, '.9g').encode()

    data = GLYPH.sub(advance, data)
    if len(found) != len(source['m_CharacterRects']):
        raise ValueError(f'Character rectangle count differs for {source["m_Name"]}: {len(found)}')
    return data


def readable_atlas(source, path_id, data):
    start, size, type_id, class_id = source.objects[path_id]
    assert class_id == 28
    cursor = Cursor(source.data, start)
    values = {}
    for field in source.types[type_id].children:
        if field.type == 'TypelessData':
            assert field.name == 'image data'
            length = cursor.read('I')
            raw = source.data[cursor.offset:cursor.offset + length]
            assert cursor.offset + length == start + size
            break
        values[field.name] = cursor.value(field)
    if values['m_TextureFormat'] != 1 or values['m_MipMap'] or length != values['m_Width'] * values['m_Height']:
        raise ValueError('Expected a one-level Alpha8 bitmap font texture.')
    exported = re.search(rb'(?m)^  _typelessdata: ([0-9a-f]+)\s*$', data)[1]
    if bytes.fromhex(exported.decode()) != raw or b'  m_TextureFormat: 1\n' not in data.replace(b'\r\n', b'\n'):
        raise ValueError('Exported font texture does not match its original Alpha8 pixels.')
    updated, changes = re.subn(rb'(?m)^  m_IsReadable: [01](?=\r?$)', b'  m_IsReadable: 1', data)
    if changes != 1:
        raise ValueError('Missing texture read access field.')
    return updated, hashlib.sha256(raw).hexdigest(), length


def records(project, game, runtime):
    fonts = project / 'Assets/Recovered/Font'
    paths = {}
    texture_dir = project / 'Assets/Recovered/Texture2D'
    textures = {re.search(r'(?m)^guid: ([a-f0-9]{32})$', p.read_text())[1]: p.with_suffix('')
                for p in texture_dir.glob('*.asset.meta')}
    for path in sorted(fonts.glob('*.asset')):
        guid = re.search(r'(?m)^guid: ([a-f0-9]{32})$', path.with_name(path.name + '.meta').read_text())[1]
        paths[guid] = path
    metrics, report, outputs = [], [], {}
    for filename, path_id, source_file, font in original_fonts(game, runtime):
        guid = asset_guid(filename, path_id)
        path = paths.pop(guid)
        if font['m_Name'] != path.stem or font['m_GridFont'] or font['m_PerCharacterKerning'] or font['m_Kerning'] != 1:
            raise ValueError('Unexpected font identity or metrics in ' + str(path))
        material = resolve(filename, source_file, font['m_DefaultMaterial'])['guid']
        texture = resolve(filename, source_file, font['m_Texture'])['guid']
        data = path.read_bytes()
        if any(g.encode() not in data for g in (material, texture)):
            raise ValueError('Different texture or material in ' + str(path))
        outputs[path] = corrected_yaml(data, font)
        if font['m_Texture']['m_FileID']:
            raise ValueError('Expected font texture in the same file')
        atlas_path = textures[texture]
        outputs[atlas_path], alpha_hash, alpha_bytes = readable_atlas(
            source_file, font['m_Texture']['m_PathID'], atlas_path.read_bytes())
        pairs = {}
        for item in font['m_KerningValues']:
            left, right = item['first']['first'], item['first']['second']
            if not (0 <= left <= 0x7fff and 0 <= right <= 0xffff):
                raise ValueError('Unexpected character code in kerning pair')
            key = (left << 16) | right
            if key in pairs:
                raise ValueError('Duplicate kerning pair')
            pairs[key] = item['second']
        keys = sorted(pairs)
        # Empty space has zero area; its stored vertical origin is the original pen baseline.
        space = next(row for row in font['m_CharacterRects'] if row['index'] == 32)
        if space['vert']['width'] or space['vert']['height']:
            raise ValueError('Unexpected space rectangle')
        metrics.append(dict(name=font['m_Name'], lineHeight=font['m_LineSpacing'], baseline=-space['vert']['y'],
                            keys=keys, values=[pairs[k] for k in keys]))
        report.append(dict(name=font['m_Name'], source=filename, pathID=path_id, fontGuid=guid,
                           materialGuid=material, atlasGuid=texture, alpha8Bytes=alpha_bytes, alpha8Sha256=alpha_hash,
                           glyphs=len(font['m_CharacterRects']),
                           nonzeroAdvances=sum(row['width'] != 0 for row in font['m_CharacterRects']),
                           kerningPairs=len(keys), lineHeight=font['m_LineSpacing'], spaceBaseline=-space['vert']['y']))
    if paths or len(report) != 17 or len(set(r['name'] for r in report)) != len(report):
        raise ValueError('Unexpected font coverage')
    metrics.sort(key=lambda x: x['name'])
    report.sort(key=lambda x: x['name'])
    resource = project / 'Assets/Quest/Resources/QuestBitmapFontMetrics.json'
    outputs[resource] = (json.dumps({'fonts': metrics}, ensure_ascii=True, separators=(',', ':')) + '\n').encode()
    return outputs, report


def restore_bitmap_fonts(project, game, runtime, report_dir):
    outputs, fonts = records(project, game, runtime)
    summary = {k: sum(item[k] for item in fonts) for k in ('glyphs', 'nonzeroAdvances', 'kerningPairs')}
    summary['fonts'] = len(fonts)
    outputs[report_dir / 'bitmap-fonts.json'] = (json.dumps({'summary': summary, 'fonts': fonts}, indent=2) + '\n').encode()
    for path, data in outputs.items():
        if not path.exists() or path.read_bytes() != data:
            path.parent.mkdir(parents=True, exist_ok=True)
            path.write_bytes(data)
    return summary


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--project', type=Path, default=HERE.parents[2] / 'unity-project')
    parser.add_argument('--game', type=Path, default=next((HERE.parents[2] / 'legacy/originals').glob('d66*.zip')))
    parser.add_argument('--runtime', type=Path, default=HERE.parents[2] / 'legacy/originals/UnityWebPlayer.zip')
    parser.add_argument('--report-dir', type=Path, default=HERE.parents[2] / 'manifests/recovery')
    args = parser.parse_args()
    print(json.dumps(restore_bitmap_fonts(args.project, args.game, args.runtime, args.report_dir)))
