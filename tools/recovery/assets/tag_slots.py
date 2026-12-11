"""Compact the legacy custom-tag table before Unity 6 assigns numeric player tags."""
import argparse
from pathlib import Path
import re

# Class 78, mainData. These are names by the original numeric tag minus 20000.
ORIGINAL = ('', 'DetailBig', 'Character', 'RoomRoot', 'NPC', 'Combine', 'CombineObjects', '',
            'SceneTemplate', 'GameCamera', 'RootCheckpoint', 'LevelManagers', 'RoomManagers', '',
            'Managers', 'Objective', 'DoNotCombine', '', 'GridLevelShadows', 'GridGameObject',
            'LevelParameters', 'LevelScore', '')
COMPACT = tuple(name for name in ORIGINAL if name)


def compact_tags(data):
    match = re.search(rb'(?m)^  tags:\r?\n((?:  -[^\r\n]*\r?\n)+)(?=  layers:)', data)
    if not match:
        raise ValueError('Missing custom tag list')
    table = match[1]
    names = tuple(row[3:].strip().decode() for row in table.splitlines())
    if names == COMPACT:
        return data
    if names != ORIGINAL:
        raise ValueError('TagManager differs from the original Unity 2.5.1 tag table')
    compact = re.sub(rb'(?m)^  -[ \t]*\r?\n', b'', table)
    # Layer indices are numeric throughout the scenes and must keep their holes.
    return data[:match.start(1)] + compact + data[match.end(1):]


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('project', type=Path)
    path = parser.parse_args().project / 'ProjectSettings/TagManager.asset'
    source = path.read_bytes()
    result = compact_tags(source)
    if result != source:
        path.write_bytes(result)
    print(f'{len(COMPACT)} original custom names, {len(ORIGINAL) - len(COMPACT)} empty slots removed; layers preserved.')
