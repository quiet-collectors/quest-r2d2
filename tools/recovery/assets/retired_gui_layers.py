"""Remove Unity's retired native GUILayer from six original cameras.

The original contains no GUIText or GUITexture components and the game scripts
never address GUILayer. The 6000.3.30f1 player builder rejects these camera
components when it loads the scenes. The game's IMGUI scripts remain attached.
"""
import argparse
from pathlib import Path
import re


def remove_gui_layers(recovered):
    edits = []
    count = 0
    for path in sorted((recovered / 'Scenes').rglob('*.unity')):
        original = path.read_bytes()
        if b'--- !u!92 ' not in original:
            continue
        docs = re.split(rb'(?m)(?=^--- !u!)', original)
        by_id = {}
        obsolete = []
        for index, doc in enumerate(docs):
            m = re.match(rb'^--- !u!(\d+) &(-?\d+)', doc)
            if m:
                by_id[m[2]] = (index, m[1])
                if m[1] == b'92':
                    obsolete.append((m[2], index))
        for file_id, index in obsolete:
            go = re.search(rb'(?m)^  m_GameObject: \{fileID: (-?\d+)\}', docs[index])[1]
            owner, cls = by_id[go]
            if cls != b'1':
                raise ValueError('Invalid GUI Layer owner in ' + str(path))
            ptr = b'{fileID: ' + file_id + b'}'
            if original.count(ptr) != 1:
                raise ValueError(f'GUI Layer {file_id!r} has additional inbound references in {path}')
            pattern = rb'(?m)^  - component: ' + re.escape(ptr) + rb'\r?\n'
            docs[owner], changed = re.subn(pattern, b'', docs[owner])
            if changed != 1:
                raise ValueError('GUILayer is missing from its owner: ' + str(path))
            docs[index] = b''
            count += 1
        edits.append((path, b''.join(docs)))
    if count not in (0, 6):
        raise ValueError(f'Expected all six known GUI Layers or an already migrated project; found {count}')
    for path, data in edits:
        path.write_bytes(data)
    return {'removed_native_gui_layers': count, 'modified_scenes': [p.relative_to(recovered).as_posix() for p, _ in edits]}


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('recovered', type=Path, help='Assets/Recovered of the project')
    print(remove_gui_layers(parser.parse_args().recovered))
