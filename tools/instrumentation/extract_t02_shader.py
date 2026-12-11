"""Extract only the DXBC converter input recorded in T02, then disassemble it.

This never starts the game, executes shader code, or exports general dump memory.
Windows D3DDisassemble translates the shader bytecode into text only.
"""
import argparse
import bisect
import ctypes
import hashlib
import json
import mmap
import os
from pathlib import Path
import struct

ADDRESS = 0x2613C1F8
LENGTH = 0x36C
EXPECTED = 'd2116953a69a8e0933a505b658714e54905332625386cc0dccd91ed5eec970e2'
FRAMES = [0xDDDEC34, 0xDDDECAC, 0xDDDED6C]


def disassemble(blob):
    dll_path = Path(os.environ['SystemRoot']) / 'System32' / 'd3dcompiler_47.dll'
    compiler = ctypes.WinDLL(str(dll_path))
    compiler.D3DDisassemble.argtypes = [ctypes.c_void_p, ctypes.c_size_t, ctypes.c_uint,
                                      ctypes.c_char_p, ctypes.POINTER(ctypes.c_void_p)]
    compiler.D3DDisassemble.restype = ctypes.c_long
    source = ctypes.create_string_buffer(blob)
    result = ctypes.c_void_p()
    status = compiler.D3DDisassemble(source, len(blob), 0, None, ctypes.byref(result))
    if status < 0:
        raise RuntimeError(f'D3DDisassemble HRESULT 0x{status & 0xffffffff:08x}')
    vtable = ctypes.cast(result, ctypes.POINTER(ctypes.POINTER(ctypes.c_void_p))).contents
    get_buffer = ctypes.WINFUNCTYPE(ctypes.c_void_p, ctypes.c_void_p)(vtable[3])
    get_size = ctypes.WINFUNCTYPE(ctypes.c_size_t, ctypes.c_void_p)(vtable[4])
    release = ctypes.WINFUNCTYPE(ctypes.c_ulong, ctypes.c_void_p)(vtable[2])
    try:
        text = ctypes.string_at(get_buffer(result), get_size(result)).rstrip(b'\0').decode('utf-8')
    finally:
        release(result)
    return text, dict(path=str(dll_path), sha256=hashlib.sha256(dll_path.read_bytes()).hexdigest())


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('dump', type=Path)
    parser.add_argument('output', type=Path)
    args = parser.parse_args()
    args.output.mkdir(parents=True, exist_ok=True)
    with args.dump.open('rb') as file, mmap.mmap(file.fileno(), 0, access=mmap.ACCESS_READ) as data:
        assert data[:4] == b'MDMP', 'Not a minidump'
        count, directory = struct.unpack_from('<II', data, 8)
        memory = None
        for i in range(count):
            kind, _, rva = struct.unpack_from('<III', data, directory + i * 12)
            if kind == 9:
                memory = rva
        assert memory is not None, 'Requires Memory64List'
        count, offset = struct.unpack_from('<QQ', data, memory)
        regions = []
        for i in range(count):
            address, length = struct.unpack_from('<QQ', data, memory + 16 + i * 16)
            regions.append((address, length, offset))
            offset += length
        regions.sort()
        starts = [item[0] for item in regions]

        def read(address, length):
            i = bisect.bisect_right(starts, address) - 1
            assert i >= 0, 'Unmapped address'
            start, size, offset = regions[i]
            assert address + length <= start + size, 'Cross-region read'
            offset += address - start
            return data[offset:offset + length]

        frames = []
        for address in FRAMES:
            words = struct.unpack('<9I', read(address, 36))
            pair_index = 3 if address == 0xDDDED6C else 2
            assert words[pair_index:pair_index + 2] == (ADDRESS, LENGTH), 'Input frame mismatch'
            frames.append(dict(ebp=hex(address), next_ebp=hex(words[0]), return_address=hex(words[1]),
                               input_pointer=hex(words[pair_index]), input_length=words[pair_index+1],
                               pointer_argument_offset=hex(pair_index * 4)))
        blob = read(ADDRESS, LENGTH)
        digest = hashlib.sha256(blob).hexdigest()
        assert digest == EXPECTED, 'Unexpected shader input'
        # Candidate companion: present in lower native stack frames alongside the
        # pixel shader. This association is not a proven pipeline-state mapping.
        vertex = read(0x25EC7070, 1412)
        vertex_digest = hashlib.sha256(vertex).hexdigest()
        assert vertex_digest == '2a06e2dbd7b35022690c36e9c2dbd79eb051aa81589fc4e3bf872bed30b8d024'
        dump_digest = hashlib.sha256(data).hexdigest()
    text, compiler = disassemble(blob)
    vertex_text, _ = disassemble(vertex)
    (args.output / 'converter-input.ps_5_0.dxbc').write_bytes(blob)
    (args.output / 'converter-input.ps_5_0.asm').write_text(text, encoding='utf-8')
    (args.output / 'stack-associated.vs_5_0.dxbc').write_bytes(vertex)
    (args.output / 'stack-associated.vs_5_0.asm').write_text(vertex_text, encoding='utf-8')
    manifest = dict(status='Observed input pointer/length in three T02 converter frames; material identity unknown',
                    dump_sha256=dump_digest, dump_size=args.dump.stat().st_size,
                    shader_address=hex(ADDRESS), shader_size=LENGTH, shader_sha256=digest,
                    converter_frames=frames, disassembler=compiler,
                    stack_associated_vertex=dict(address=hex(0x25EC7070), size=len(vertex),
                                                 sha256=vertex_digest, pipeline_association_proven=False))
    (args.output / 'converter-input-manifest.json').write_text(json.dumps(manifest, indent=2), encoding='utf-8')
    print(json.dumps(manifest, indent=2))
    print(text)
    print(vertex_text)


if __name__ == '__main__':
    main()
