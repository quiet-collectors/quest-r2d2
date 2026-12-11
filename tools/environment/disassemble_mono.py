"""Read the baseline Mono crash region and its direct-call references; never execute it."""
import argparse, hashlib, json, pathlib, struct
import capstone
import pefile

EXPECTED = 'eb7e470c7753ae301b75a4bf238f9951638893fc5965fce46de95d4db82c24a7'

def main():
    ap = argparse.ArgumentParser(description=__doc__)
    ap.add_argument('--mono', required=True, type=pathlib.Path)
    ap.add_argument('--out', required=True, type=pathlib.Path)
    a = ap.parse_args(); data = a.mono.read_bytes()
    if hashlib.sha256(data).hexdigest() != EXPECTED:
        raise SystemExit('Refusing unexpected Mono binary: these RVAs apply only to the baseline hash.')
    pe = pefile.PE(data=data); md = capstone.Cs(capstone.CS_ARCH_X86, capstone.CS_MODE_32)
    a.out.mkdir(parents=True, exist_ok=True)
    rows = []
    for ins in md.disasm(pe.get_data(0xf2aa, 160), 0xf2aa):
        marker = ' <== crash RVA' if ins.address == 0xf2b3 else ''
        rows.append(f'{ins.address:08x}  {ins.bytes.hex():18} {ins.mnemonic:8} {ins.op_str}{marker}')
    (a.out / 'mono-f2b3-disassembly.txt').write_text('\n'.join(rows), encoding='utf-8')
    refs = []
    for section in pe.sections:
        if not section.Characteristics & 0x20000000:
            continue
        code = section.get_data(); base = section.VirtualAddress
        for i in range(len(code)-5):
            if code[i] == 0xe8 and base+i+5+struct.unpack_from('<i', code, i+1)[0] == 0xf2aa:
                refs.append(dict(rva=hex(base+i), raw_offset=hex(section.PointerToRawData+i),
                                 before=code[max(0,i-24):i+8].hex()))
    (a.out / 'mono-f2aa-xrefs.json').write_text(json.dumps(refs, indent=2), encoding='utf-8')
    print('\n'.join(rows)); print(f'{len(refs)} candidate direct call references')

if __name__ == '__main__':
    main()
