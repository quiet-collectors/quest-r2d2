"""Use the shader-defined render queue for Unity 2.x materials that predate queue overrides."""
from pathlib import Path
import re


FIELD = re.compile(rb'(?m)^  m_CustomRenderQueue: (-?\d+)\r?$')


def restore_queues(recovered):
    seen = 0
    for path in recovered.rglob('*.mat'):
        data = path.read_bytes()
        fields = FIELD.findall(data)
        if fields not in ([b'0'], [b'-1']):
            raise ValueError(f'Unexpected render queue in {path}: {fields}')
        if fields == [b'0']:
            path.write_bytes(data.replace(b'm_CustomRenderQueue: 0', b'm_CustomRenderQueue: -1', 1))
        seen += 1
    return seen
