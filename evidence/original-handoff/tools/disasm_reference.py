from pathlib import Path
import sys, json
ROOT=Path(__file__).parent
sys.path.insert(0,str(ROOT/'vendor'))
import dnfile
from dncil.cil.body.reader import read_method_body_from_bytes
from dncil.clr.token import Token
pe=dnfile.dnPE(str(ROOT/'internal'/'Assembly - CSharp.dll'))
owners={}
for t in pe.net.mdtables.TypeDef.rows:
    tn=str(t.TypeName)
    for r in t.MethodList+t.FieldList:
        owners[id(r.row)]=tn

def name(row):
    if hasattr(row,'TypeName'):return str(row.TypeNamespace)+'.'+str(row.TypeName)
    if hasattr(row,'Name'):
        p=owners.get(id(row),'')
        if hasattr(row,'Class'):
            p=name(row.Class.row)
        return p+'::'+str(row.Name)
    return type(row).__name__

def token(t):
    if t.table==0x70:
        return repr(pe.net.user_strings.get(t.rid).value)
    tab=pe.net.mdtables.tables.get(t.table)
    if not tab or not 1<=t.rid<=len(tab.rows):return str(t)
    return name(tab.rows[t.rid-1])

def body(m):
    if not m.Rva:return []
    return read_method_body_from_bytes(pe.get_data(m.Rva,65536)).instructions

def display(i):
    op=i.operand
    if isinstance(op,Token):op=token(op)
    return f'{i.offset:04x} {i.opcode.name:15} {"" if op is None else op}'

if __name__=='__main__':
    patterns=sys.argv[1:]
    for m in pe.net.mdtables.MethodDef.rows:
        n=name(m)
        if any(p in n for p in patterns):
            print('\nMETHOD',n,'RVA',hex(m.Rva),'signature',m.Signature.value.hex())
            for i in body(m):print(display(i))
