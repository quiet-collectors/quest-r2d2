"""Measure the footprint of one projector from two same-frame D3D11 camera renders."""
import argparse
import hashlib
import json
from pathlib import Path
from PIL import Image, ImageChops


def measure(directory):
    pair = [directory / name for name in ('room-control.png', 'room-shadow.png')]
    with Image.open(pair[0]) as control, Image.open(pair[1]) as shadow:
        width, height = control.size
        difference = ImageChops.subtract(control.convert('RGB'), shadow.convert('RGB'))
    mask = bytearray(max(pixel) >= 4 for pixel in difference.getdata())
    regions = []
    for seed, active in enumerate(mask):
        if not active:
            continue
        stack = [seed]
        mask[seed] = 0
        left, top, right, bottom = width, height, 0, 0
        area = 0
        while stack:
            current = stack.pop()
            y, x = divmod(current, width)
            left, top = min(left, x), min(top, y)
            right, bottom = max(right, x), max(bottom, y)
            area += 1
            for dx, dy in ((-1, 0), (1, 0), (0, -1), (0, 1)):
                nx, ny = x + dx, y + dy
                if 0 <= nx < width and 0 <= ny < height:
                    neighbour = ny * width + nx
                    if mask[neighbour]:
                        mask[neighbour] = 0
                        stack.append(neighbour)
        if area >= 45:
            regions.append({'pixels': area, 'bounds': [left, top, right, bottom]})
    return {'size': [width, height], 'minimumChannelDarkening': 4, 'minimumArea': 45,
            'connectedRegions': regions, 'sha256': {p.name: hashlib.sha256(p.read_bytes()).hexdigest() for p in pair}}


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('directory', type=Path)
    print(json.dumps(measure(parser.parse_args().directory), indent=2))
