"""Restore Unity AudioClip files from uTinyRipper's mislabeled Ogg exports."""
import argparse
import array
from collections import Counter
import hashlib
import json
from pathlib import Path
import re
import struct
import subprocess
import sys


def crc_table():
    table = []
    for value in range(256):
        value <<= 24
        for _ in range(8):
            value = ((value << 1) ^ (0x04c11db7 if value & 0x80000000 else 0)) & 0xffffffff
        table.append(value)
    return table


CRC_TABLE = crc_table()


def inspect_vorbis(data):
    offset = 0
    pages = 0
    serial = None
    channels = rate = frames = 0
    while offset < len(data):
        if data[offset:offset+5] != b'OggS\x00' or offset + 27 > len(data):
            raise ValueError('Invalid Ogg page header')
        flags = data[offset+5]
        granule, page_serial, sequence, checksum = struct.unpack_from('<QIII', data, offset + 6)
        body = offset + 27 + data[offset+26]
        end = body + sum(data[offset+27:body])
        if end > len(data) or sequence != pages:
            raise ValueError('Incomplete Ogg page or sequence gap')
        if pages == 0:
            packet = data[body:end]
            if not flags & 2 or len(packet) != 30 or packet[:11] != b'\x01vorbis\0\0\0\0':
                raise ValueError('Expected one Vorbis I identification header on the first Ogg page')
            channels, rate = struct.unpack_from('<BI', packet, 11)
            serial = page_serial
        if page_serial != serial or bool(flags & 4) != (end == len(data)):
            raise ValueError('Expected one complete Ogg logical stream')
        page = bytearray(data[offset:end]); page[22:26] = bytes(4)
        crc = 0
        for byte in page:
            crc = ((crc << 8) & 0xffffffff) ^ CRC_TABLE[(crc >> 24) ^ byte]
        if crc != checksum:
            raise ValueError('Invalid Ogg page checksum')
        pages += 1
        offset = end
        frames = granule
    if not channels or not rate or frames in (0, 0xffffffffffffffff):
        raise ValueError('Missing Vorbis channels, rate or final sample position')
    return {'pages': pages, 'channels': channels, 'sample_rate_hz': rate,
            'sample_frames': frames, 'duration_seconds': round(frames / rate, 6)}


def importer_meta(source_meta):
    original = source_meta.read_text(encoding='utf-8-sig')
    match = re.search(r'^guid: ([0-9a-f]{32})$', original, flags=re.MULTILINE)
    if not match or '\nNativeFormatImporter:\n' not in original or '\n  mainObjectFileID: 8300000\n' not in original:
        raise ValueError(f'Unexpected exported AudioClip metadata in {source_meta}')
    guid = match.group(1)
    # Preserve the exported GUID/labels. Replace only the incorrect native importer.
    header, native = original.split('NativeFormatImporter:\n', 1)
    external, settings = native.split('  mainObjectFileID: 8300000\n', 1)
    if external.strip() != 'externalObjects: {}':
        raise ValueError(f'Unexpected mapped external objects: {source_meta}')
    audio = '''AudioImporter:
  externalObjects: {}
  serializedVersion: 8
  defaultSettings:
    serializedVersion: 2
    loadType: 0
    sampleRateSetting: 0
    sampleRateOverride: 44100
    compressionFormat: 0
    quality: 1
    conversionMode: 0
    preloadAudioData: 1
  platformSettingOverrides: {}
  forceToMono: 0
  normalize: 0
  loadInBackground: 0
  ambisonic: 0
  preloadAudioData: 1
'''
    return guid, (header + audio + settings).encode('utf-8')


def decoded_pcm(path, executable, channels):
    command = [str(executable), '-hide_banner', '-nostdin', '-v', 'error', '-xerror', '-i', str(path),
               '-map', '0:a:0', '-c:a', 'pcm_s16le', '-f', 's16le', 'pipe:1']
    pcm = subprocess.run(command, check=True, stdout=subprocess.PIPE).stdout
    samples = array.array('h'); samples.frombytes(pcm)
    if sys.byteorder == 'big': samples.byteswap()
    peak = max(map(abs, samples), default=0)
    if not peak or len(samples) % channels:
        raise ValueError(f'Expected audible, whole PCM frames in {path}')
    return {'decoded_sample_frames': len(samples) // channels, 'peak_s16': peak,
            'pcm_s16le_sha256': hashlib.sha256(pcm).hexdigest()}


def restore_audio(source, destination, ffmpeg=None):
    source, destination = Path(source).resolve(), Path(destination).resolve()
    if source == destination or source in destination.parents or destination in source.parents:
        raise ValueError('Use separate nonoverlapping source and destination trees')
    inputs = sorted(source.rglob('*.fsb'))
    if not inputs:
        raise ValueError('No exported .fsb clips found in ' + str(source))
    outputs = []
    records = []
    guids = set()
    for path in inputs:
        relative = path.relative_to(source)
        raw = path.read_bytes()
        info = inspect_vorbis(raw)
        guid, metadata = importer_meta(path.with_name(path.name + '.meta'))
        if guid in guids:
            raise ValueError('Duplicate AudioClip GUID: ' + guid)
        guids.add(guid)
        target = destination / relative.with_suffix('.ogg')
        if (destination / relative).exists() or (destination / (str(relative) + '.meta')).exists():
            raise ValueError('Skip exported .fsb and .fsb.meta when staging the destination: ' + str(relative))
        for out, content in ((target, raw), (target.with_name(target.name + '.meta'), metadata)):
            if out.exists() and out.read_bytes() != content:
                raise ValueError('Different existing output: ' + str(out))
            outputs.append((out, content))
        record = {'path': relative.with_suffix('.ogg').as_posix(), 'guid': guid,
                  'encoded_bytes': len(raw), 'sha256': hashlib.sha256(raw).hexdigest(), **info}
        if ffmpeg:
            record.update(decoded_pcm(path, ffmpeg, info['channels']))
        records.append(record)
    for out, content in outputs:
        if not out.exists():
            out.parent.mkdir(parents=True, exist_ok=True)
            with out.open('xb') as stream: stream.write(content)
    return {'format': 'Ogg Vorbis I', 'clips': len(records), 'unique_guids': len(guids),
            'total_duration_seconds': round(sum(x['duration_seconds'] for x in records), 6),
            'channel_counts': dict(Counter(x['channels'] for x in records)),
            'sample_rates': dict(Counter(x['sample_rate_hz'] for x in records)),
            'decoder': subprocess.check_output([ffmpeg, '-version'], text=True).splitlines()[0] if ffmpeg else None,
            'files': records}


if __name__ == '__main__':
    cli = argparse.ArgumentParser(description=__doc__)
    cli.add_argument('source', type=Path, help='exported Assets tree, recursively scanned for .fsb')
    cli.add_argument('destination', type=Path, help='separate staged Assets tree')
    cli.add_argument('--report', type=Path)
    cli.add_argument('--decode-with', metavar='FFMPEG', help='also validate each clip by decoding it to PCM')
    args = cli.parse_args()
    result = restore_audio(args.source, args.destination, args.decode_with)
    if args.report:
        args.report.parent.mkdir(parents=True, exist_ok=True)
        args.report.write_text(json.dumps(result, indent=2, ensure_ascii=False) + '\n', encoding='utf-8')
    print(json.dumps({key: value for key, value in result.items() if key != 'files'}, indent=2))
