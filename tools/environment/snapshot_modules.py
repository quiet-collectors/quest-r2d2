"""Read exact Toolhelp32 module paths/hashes for one explicit game plugin process.

No debugger attach, launch, injection or registry changes. Requires 64-bit Python.
Toolhelp32 provides explicit SysWOW64 paths, avoiding System32 hash alias ambiguity.
"""
import argparse, ctypes as C, datetime, hashlib, json, pathlib, struct
from ctypes import wintypes as W

P = C.c_void_p

class MODULEENTRY32W(C.Structure):
    _fields_ = [('dwSize', W.DWORD), ('th32ModuleID', W.DWORD),
                ('th32ProcessID', W.DWORD), ('GlblcntUsage', W.DWORD),
                ('ProccntUsage', W.DWORD), ('modBaseAddr', P),
                ('modBaseSize', W.DWORD), ('hModule', P),
                ('szModule', W.WCHAR * 256), ('szExePath', W.WCHAR * 260)]

def file_version(path):
    api = C.WinDLL('version', use_last_error=True)
    api.GetFileVersionInfoSizeW.argtypes = [W.LPCWSTR, C.POINTER(W.DWORD)]
    api.GetFileVersionInfoSizeW.restype = W.DWORD
    api.GetFileVersionInfoW.argtypes = [W.LPCWSTR, W.DWORD, W.DWORD, P]
    api.VerQueryValueW.argtypes = [P, W.LPCWSTR, C.POINTER(P), C.POINTER(W.UINT)]
    ignored = W.DWORD(); size = api.GetFileVersionInfoSizeW(str(path), C.byref(ignored))
    if not size: return None
    data = C.create_string_buffer(size)
    if not api.GetFileVersionInfoW(str(path), 0, size, data): return None
    ptr = P(); length = W.UINT()
    if not api.VerQueryValueW(data, '\\', C.byref(ptr), C.byref(length)): return None
    vals = struct.unpack('<13I', C.string_at(ptr, 52)); ms, ls = vals[2:4]
    return '.'.join(map(str, (ms>>16, ms&65535, ls>>16, ls&65535)))

def inspect_file(path):
    original = path; p = pathlib.Path(path)
    # Toolhelp sometimes reports 32-bit DriverStore through a nonexistent alias.
    # DriverStore stores explicit *32 names together with the other architecture.
    if not p.is_file() and '\\syswow64\\driverstore\\' in path.lower():
        parts = path.split('\\'); parts = ['System32' if x.lower() == 'syswow64' else x for x in parts]
        p = pathlib.Path('\\'.join(parts))
    if not p.is_file(): return {'hash_error': 'reported file path not accessible'}
    data = p.read_bytes(); offset = struct.unpack_from('<I', data, 0x3c)[0]
    machine = struct.unpack_from('<H', data, offset+4)[0]
    return dict(hash_path=str(p), path_alias_adjusted=str(p).lower()!=original.lower(),
                sha256=hashlib.sha256(data).hexdigest(), size_bytes=len(data),
                pe_machine=hex(machine), file_version=file_version(p))

def main():
    ap = argparse.ArgumentParser(description=__doc__)
    ap.add_argument('--pid', required=True, type=int)
    ap.add_argument('--expected-exe', required=True, type=pathlib.Path)
    ap.add_argument('--out', required=True, type=pathlib.Path)
    a = ap.parse_args(); k = C.WinDLL('kernel32', use_last_error=True)
    k.OpenProcess.argtypes = [W.DWORD,W.BOOL,W.DWORD]; k.OpenProcess.restype=P
    k.QueryFullProcessImageNameW.argtypes=[P,W.DWORD,W.LPWSTR,C.POINTER(W.DWORD)]
    k.CloseHandle.argtypes=[P]
    k.CreateToolhelp32Snapshot.argtypes=[W.DWORD,W.DWORD];k.CreateToolhelp32Snapshot.restype=P
    k.Module32FirstW.argtypes=[P,C.POINTER(MODULEENTRY32W)]
    k.Module32NextW.argtypes=[P,C.POINTER(MODULEENTRY32W)]
    process=k.OpenProcess(0x1000,False,a.pid)
    if not process: raise C.WinError(C.get_last_error())
    try:
        buf=C.create_unicode_buffer(32768);n=W.DWORD(len(buf))
        if not k.QueryFullProcessImageNameW(process,0,buf,C.byref(n)):raise C.WinError(C.get_last_error())
        actual=pathlib.Path(buf.value).resolve()
        if actual != a.expected_exe.resolve() or actual.name.lower()!='plugin-container.exe':
            raise SystemExit(f'Refusing unexpected process: {actual}')
    finally:k.CloseHandle(process)
    snap=k.CreateToolhelp32Snapshot(0x8|0x10,a.pid)
    if snap in (None,C.c_void_p(-1).value):raise C.WinError(C.get_last_error())
    rows=[];entry=MODULEENTRY32W();entry.dwSize=C.sizeof(entry)
    try:
        ok=k.Module32FirstW(snap,C.byref(entry))
        while ok:
            if any(s in entry.szModule.lower() for s in ('unity','mono','webplayer','d3d','dxgi','dxil','igd','vulkan','dgvoodoo')):
                row=dict(name=entry.szModule,path=entry.szExePath,base=hex(entry.modBaseAddr),size=entry.modBaseSize)
                row.update(inspect_file(entry.szExePath));rows.append(row)
            ok=k.Module32NextW(snap,C.byref(entry))
    finally:k.CloseHandle(snap)
    result=dict(captured_at=datetime.datetime.now().astimezone().isoformat(),pid=a.pid,executable=str(actual),modules=rows)
    a.out.parent.mkdir(parents=True,exist_ok=True);a.out.write_text(json.dumps(result,indent=2),encoding='utf-8')
    print(json.dumps(result,indent=2))

if __name__=='__main__':main()
