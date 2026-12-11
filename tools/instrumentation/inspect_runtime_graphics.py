"""Read-only graphics selector evidence for the pinned Unity Web Player 2.x DLL.

Dependencies: pefile==2024.8.26, capstone==5.0.9 (also pinned by tools/environment).
No DLL is loaded as executable code. Output is strings, imports and disassembly.
"""
import argparse, hashlib, json, pathlib, re, struct
import pefile
import capstone

EXPECTED = 'ea8927be3a9f6f616c06f9ac896117fb5ffb4eedfabe48a82dae300a89499e7d'

def main():
    ap = argparse.ArgumentParser(description=__doc__)
    ap.add_argument('dll', type=pathlib.Path)
    ap.add_argument('output', type=pathlib.Path)
    a = ap.parse_args()
    b = a.dll.read_bytes()
    if hashlib.sha256(b).hexdigest() != EXPECTED:
        raise SystemExit('Unexpected DLL SHA256; fixed RVAs must not be used.')
    a.output.mkdir(parents=True, exist_ok=True)
    pe = pefile.PE(data=b)
    base = pe.OPTIONAL_HEADER.ImageBase
    strings = []
    for m in re.finditer(rb'[\x20-\x7e]{4,}', b):
        s = m.group().decode('ascii')
        if any(t in s.lower() for t in ('opengl', 'force-', 'd3d9.dll', 'direct3d', 'commandline')):
            strings.append(dict(file_offset=hex(m.start()), rva=hex(pe.get_rva_from_offset(m.start())), text=s))
    imports = []
    for d in pe.DIRECTORY_ENTRY_IMPORT:
        for i in d.imports:
            if i.address in (0x1032b210, 0x1032b214, 0x1032b104):
                imports.append(dict(va=hex(i.address), dll=d.dll.decode(), name=i.name.decode()))
    value_offset = pe.get_offset_from_rva(0x3a7d14)
    report = dict(sha256=EXPECTED, image_base=hex(base), strings=strings, imports=imports,
        open_gl_selector=dict(va='0x103a7d14', file_offset=hex(value_offset), original_value=struct.unpack_from('<i',b,value_offset)[0],
        absolute_pointer_references=[hex(m.start()) for m in re.finditer(re.escape(struct.pack('<I',0x103a7d14)),b)]))
    (a.output/'runtime-graphics.json').write_text(json.dumps(report,indent=2),encoding='utf-8')
    md=capstone.Cs(capstone.CS_ARCH_X86,capstone.CS_MODE_32)
    lines=[]
    for name,rva,size in [('device-selection',0x90095,128),('d3d9-load-library',0x9aa08,128)]:
        lines.append('\n'+name)
        for i in md.disasm(pe.get_data(rva,size),base+rva):
            lines.append(f'{i.address:08x}  {i.mnemonic:8} {i.op_str}')
    (a.output/'runtime-graphics-disassembly.txt').write_text('\n'.join(lines),encoding='utf-8')
    print('Pinned 2.x DLL inspected without execution; evidence written to',a.output)

if __name__=='__main__':main()
