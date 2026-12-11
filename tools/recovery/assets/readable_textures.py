"""Keep a CPU copy of the input sampled by the original GUI interference tiler."""
from pathlib import Path


def enable_interference_pixels(recovered: Path):
    path = recovered / 'Texture2D/screen_interference.asset'
    data = path.read_bytes()
    if not all(token in data for token in (b'm_Name: screen_interference', b'm_Width: 10',
                                           b'm_Height: 10', b'm_CompleteImageSize: 400',
                                           b'm_TextureFormat: 5', b'image data: 400')):
        raise ValueError(f'Unexpected interference texture in {path}')
    original, fixed = b'  m_IsReadable: 0', b'  m_IsReadable: 1'
    if data.count(original) + data.count(fixed) != 1:
        raise ValueError(f'Unexpected CPU accessibility flags in {path}')
    if original in data:
        path.write_bytes(data.replace(original, fixed))
    return 1
