"""Summarize saved crash contexts. Stack matches are candidates, not an unwound trace."""
import argparse, json, pathlib, struct
import capstone

def main():
    ap = argparse.ArgumentParser(description=__doc__)
    ap.add_argument('capture', type=pathlib.Path)
    a = ap.parse_args(); rows = []
    md = capstone.Cs(capstone.CS_ARCH_X86, capstone.CS_MODE_32)
    for path in sorted(a.capture.glob('*/report.json')):
        r = json.loads(path.read_text(encoding='utf-8')); reg = r.get('registers', {})
        eip = int(reg.get('eip','0'),16); esp = int(reg.get('esp','0'),16)
        def locate(addr):
            for m in r['modules']:
                if m['base'] <= addr < m['base'] + m['size']:
                    return f"{m['name']}+0x{addr-m['base']:x}"
            return None
        row = dict(capture=path.parent.name, exception=r['exception'], registers=reg,
                   fault_module=locate(eip), instructions=[], stack_module_candidates=[])
        instructions = path.parent / 'instruction-region.bin'
        if instructions.exists():
            for ins in md.disasm(instructions.read_bytes()[64:], eip):
                row['instructions'].append(f'{ins.address:08x} {ins.bytes.hex()} {ins.mnemonic} {ins.op_str}')
                if len(row['instructions']) == 16: break
        stack = path.parent / 'stack.bin'
        if stack.exists():
            data = stack.read_bytes()
            for i,(value,) in enumerate(struct.iter_unpack('<I',data[:min(len(data)//4*4,4096)])):
                module = locate(value)
                if module:
                    row['stack_module_candidates'].append(dict(stack_address=hex(esp+i*4),value=hex(value),module=module))
            ebp = int(reg.get('ebp', '0'), 16); seen = set(); chain = []
            while esp <= ebp <= esp + len(data)-8 and ebp not in seen and len(chain) < 100:
                seen.add(ebp); previous, ret = struct.unpack_from('<II', data, ebp-esp)
                chain.append(dict(ebp=hex(ebp), previous=hex(previous), return_address=hex(ret), module=locate(ret)))
                if previous <= ebp: break
                ebp = previous
            row['ebp_frame_chain'] = chain
        rows.append(row)
    (a.capture / 'analysis.json').write_text(json.dumps(rows, indent=2), encoding='utf-8')
    print(json.dumps(rows, indent=2))

if __name__ == '__main__':
    main()
