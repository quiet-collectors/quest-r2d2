"""Use the Legacy animation player for the animation clips from the original Unity 2 project."""
import re


def enable_legacy_clips(export, recovered):
    source = export / 'Assets/AnimationClip'
    clips = sorted(source.glob('*.anim'))
    if len(clips) != 100:
        raise ValueError(f'Expected the 100 original Quest clips in {source}')
    for original in clips:
        path = recovered / 'AnimationClip' / original.name
        data = path.read_bytes()
        if b'--- !u!74 &7400000' not in data:
            raise ValueError(f'Unexpected AnimationClip identity in {path}')
        match = re.findall(rb'(?m)^  m_Legacy: ([01])\r?$', data)
        if len(match) != 1:
            raise ValueError(f'Cannot identify the legacy-animation flag in {path}')
        if match[0] == b'0':
            path.write_bytes(data.replace(b'  m_Legacy: 0', b'  m_Legacy: 1', 1))
    return len(clips)
