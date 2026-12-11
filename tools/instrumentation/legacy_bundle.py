"""Read/repack the exact Quest R2D2 UnityWeb v1 container. No game code execution."""
import argparse, hashlib, json, lzma, pathlib, struct, zipfile, subprocess, tempfile
SOURCE_SHA='cb4157615a08588bb553348d3ab644fcd1df848fd10f965c2e650d99c1a50271'
DLL_SHA='65dd546e2f7b6c50818484b9e285c184a7223824dc5023949402a142c8ea196d'
def sha(b): return hashlib.sha256(b).hexdigest()
def read(path):
    b=pathlib.Path(path).read_bytes()
    if b[:2]==b'PK':
        with zipfile.ZipFile(path) as z:
            matches=[n for n in z.namelist() if n.endswith('.unity3d')]
            if len(matches)!=1: raise ValueError('Expected exactly one unity3d')
            b=z.read(matches[0])
    return b
def unpack(b):
    assert b.startswith(b'UnityWeb\0')
    pos=9
    version=struct.unpack_from('>I',b,pos)[0];pos+=4
    assert version==1
    for _ in range(2): pos=b.index(0,pos)+1
    header_fields=pos
    minimum,hs,download,count=struct.unpack_from('>IIII',b,pos);pos+=16
    stages=[struct.unpack_from('>II',b,pos+i*8) for i in range(count)]
    assert count==27 and hs==260 and b[hs-1]==0
    d=lzma.decompress(b[hs:],format=lzma.FORMAT_ALONE)
    assert len(d)==stages[-1][1]
    pos=4; entries=[]
    for _ in range(struct.unpack_from('>I',d)[0]):
        end=d.index(0,pos);name=d[pos:end].decode();pos=end+1
        off,size=struct.unpack_from('>II',d,pos)
        entries.append(dict(name=name,offset=off,size=size,directory_offset=pos));pos+=8
        assert off+size<=len(d)
    return bytearray(b[:hs]),d,entries,stages,header_fields
def replace(b,replacement,lzma_exe):
    header,d,entries,stages,hf=unpack(b)
    e=next(e for e in entries if e['name']=='Assembly - CSharp.dll')
    assert sha(d[e['offset']:e['offset']+e['size']])==DLL_SHA
    # Keep every later serialized asset byte-identical and preserve 16-byte alignment.
    delta=((len(replacement)+15)//16)*16-e['size']
    assert e['size']%16==0
    out=bytearray(d[:e['offset']]+replacement+b'\0'*((-len(replacement))%16)+d[e['offset']+e['size']:])
    for v in entries:
        off=v['offset']+(delta if v['offset']>e['offset'] else 0)
        size=len(replacement) if v is e else v['size']
        struct.pack_into('>II',out,v['directory_offset'],off,size)
    # SDK file encoder records the known length and omits the EOS marker,
    # matching the original old Web Player stream. Python's encoder emits EOS.
    with tempfile.TemporaryDirectory(dir=pathlib.Path(lzma_exe).resolve().parent) as tmp:
        raw=pathlib.Path(tmp)/'input.bin';compressed=pathlib.Path(tmp)/'output.lzma'
        raw.write_bytes(out)
        subprocess.run([str(pathlib.Path(lzma_exe).resolve()),'e',str(raw),str(compressed),'-d23','-fb128','-mt1'],check=True,creationflags=getattr(subprocess,'CREATE_NO_WINDOW',0))
        packed=compressed.read_bytes()
    assert struct.unpack_from('<Q',packed,5)[0]==len(out)
    # Preserve all 27 streaming levels. A boundary is conservatively rounded up
    # to the next 256 compressed bytes that decode to its uncompressed endpoint.
    targets=[u+delta for c,u in stages]
    decomp=lzma.LZMADecompressor(format=lzma.FORMAT_ALONE); produced=0;idx=0;newst=[]
    for start in range(0,len(packed),256):
        end=min(start+256,len(packed));produced+=len(decomp.decompress(packed[start:end]))
        while idx<len(targets) and produced>=targets[idx]: newst.append((end,targets[idx]));idx+=1
    assert produced==len(out) and len(newst)==27
    newst[-1]=(len(packed),len(out))
    struct.pack_into('>I',header,hf,len(header)+newst[0][0])
    for i,(c,u) in enumerate(newst):struct.pack_into('>II',header,hf+16+i*8,c,u)
    result=bytes(header)+packed
    _,verify,ve,_,_=unpack(result)
    assert verify==out
    for old,new in zip(entries,ve):
        content=verify[new['offset']:new['offset']+new['size']]
        assert content==(replacement if old is e else d[old['offset']:old['offset']+old['size']])
    return result
def main():
    p=argparse.ArgumentParser();p.add_argument('input');p.add_argument('output');p.add_argument('--dll');p.add_argument('--lzma',default=str(pathlib.Path(__file__).parent/'lzma-sdk/bin/lzma.exe'));p.add_argument('--extract',action='store_true');a=p.parse_args()
    b=read(a.input)
    if sha(b)!=SOURCE_SHA:raise ValueError('Unexpected original unity3d SHA-256')
    h,d,entries,stages,hf=unpack(b)
    out=pathlib.Path(a.output)
    if a.extract:
        out.mkdir(parents=True,exist_ok=True)
        for e in entries:
            if pathlib.PurePosixPath(e['name']).name!=e['name']:raise ValueError('Unsafe member')
            (out/e['name']).write_bytes(d[e['offset']:e['offset']+e['size']])
    else:
        assembly=next(e for e in entries if e['name']=='Assembly - CSharp.dll')
        replacement=pathlib.Path(a.dll).read_bytes() if a.dll else d[assembly['offset']:assembly['offset']+assembly['size']]
        result=replace(b,replacement,a.lzma);out.write_bytes(result)
        _,rd,re,rs,_=unpack(result)
        manifest={'status':'DIAGNOSTIC CANDIDATE; NOT VERIFIED IN WEB PLAYER','input_sha256':sha(b),'output_sha256':sha(result),'output_size':len(result),'dll_sha256':sha(replacement),'streaming_stages':rs,'files':[dict(name=e['name'],size=e['size'],sha256=sha(rd[e['offset']:e['offset']+e['size']])) for e in re]}
        out.with_suffix(out.suffix+'.manifest.json').write_text(json.dumps(manifest,indent=2))
        print(json.dumps({k:v for k,v in manifest.items() if k not in ('files','streaming_stages')},indent=2))
if __name__=='__main__':main()
