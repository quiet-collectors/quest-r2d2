"""Attach to one explicitly named Flashpoint x86 plugin-container and save its crash.

No registry changes, no process launch, no injection. Debugging changes timing;
keep this run separate from uninstrumented acceptance runs. Dumps stay local.
Run with 64-bit Python on 64-bit Windows. Ctrl+C detaches without killing target.
"""
import argparse
import ctypes as C
from ctypes import wintypes as W
import datetime
import json
import pathlib
import struct
import time

P = C.c_void_p
ULONG_PTR = C.c_size_t

class EXCEPTION_RECORD(C.Structure):
    _fields_ = [('code', W.DWORD), ('flags', W.DWORD), ('record', P),
                ('address', P), ('count', W.DWORD), ('information', ULONG_PTR * 15)]

class EXCEPTION_DEBUG_INFO(C.Structure):
    _fields_ = [('record', EXCEPTION_RECORD), ('first_chance', W.DWORD)]

class DEBUG_UNION(C.Union):
    _fields_ = [('exception', EXCEPTION_DEBUG_INFO), ('raw', C.c_byte * 160)]

class DEBUG_EVENT(C.Structure):
    _fields_ = [('code', W.DWORD), ('pid', W.DWORD), ('tid', W.DWORD), ('u', DEBUG_UNION)]

class MODULEENTRY32W(C.Structure):
    _fields_ = [('dwSize', W.DWORD), ('th32ModuleID', W.DWORD),
                ('th32ProcessID', W.DWORD), ('GlblcntUsage', W.DWORD),
                ('ProccntUsage', W.DWORD), ('modBaseAddr', P),
                ('modBaseSize', W.DWORD), ('hModule', P),
                ('szModule', W.WCHAR * 256), ('szExePath', W.WCHAR * 260)]

def now():
    return datetime.datetime.now().astimezone().isoformat()

def main():
    ap = argparse.ArgumentParser(description=__doc__)
    ap.add_argument('--pid', type=int, required=True)
    ap.add_argument('--out', type=pathlib.Path, required=True)
    ap.add_argument('--expected-exe', type=pathlib.Path, required=True)
    ap.add_argument('--timeout-seconds', type=int, default=600)
    ap.add_argument('--first-chance-limit', type=int, default=20)
    args = ap.parse_args()
    if C.sizeof(P) != 8:
        raise SystemExit('Use 64-bit Python; this collector captures WOW64 x86 contexts.')
    assert C.sizeof(EXCEPTION_RECORD) == 152
    assert C.sizeof(DEBUG_EVENT) == 176
    k = C.WinDLL('kernel32', use_last_error=True)
    dbg = C.WinDLL('dbghelp', use_last_error=True)
    signatures = {
        'OpenProcess': ([W.DWORD, W.BOOL, W.DWORD], P),
        'OpenThread': ([W.DWORD, W.BOOL, W.DWORD], P),
        'CloseHandle': ([P], W.BOOL),
        'QueryFullProcessImageNameW': ([P, W.DWORD, W.LPWSTR, C.POINTER(W.DWORD)], W.BOOL),
        'IsWow64Process': ([P, C.POINTER(W.BOOL)], W.BOOL),
        'DebugActiveProcess': ([W.DWORD], W.BOOL),
        'DebugActiveProcessStop': ([W.DWORD], W.BOOL),
        'DebugSetProcessKillOnExit': ([W.BOOL], W.BOOL),
        'WaitForDebugEvent': ([C.POINTER(DEBUG_EVENT), W.DWORD], W.BOOL),
        'ContinueDebugEvent': ([W.DWORD, W.DWORD, W.DWORD], W.BOOL),
        'Wow64GetThreadContext': ([P, P], W.BOOL),
        'ReadProcessMemory': ([P, P, P, C.c_size_t, C.POINTER(C.c_size_t)], W.BOOL),
        'CreateToolhelp32Snapshot': ([W.DWORD, W.DWORD], P),
        'Module32FirstW': ([P, C.POINTER(MODULEENTRY32W)], W.BOOL),
        'Module32NextW': ([P, C.POINTER(MODULEENTRY32W)], W.BOOL),
        'CreateFileW': ([W.LPCWSTR, W.DWORD, W.DWORD, P, W.DWORD, W.DWORD, P], P),
    }
    for name, (at, rt) in signatures.items():
        fn = getattr(k, name); fn.argtypes = at; fn.restype = rt
    dbg.MiniDumpWriteDump.argtypes = [P, W.DWORD, P, W.DWORD, P, P, P]
    dbg.MiniDumpWriteDump.restype = W.BOOL
    def checked(value, name):
        if not value:
            raise C.WinError(C.get_last_error(), name)
        return value
    process = checked(k.OpenProcess(0x410 | 0x40, False, args.pid), 'OpenProcess')
    attached = False
    pending = None
    try:
        name = C.create_unicode_buffer(32768); count = W.DWORD(len(name))
        checked(k.QueryFullProcessImageNameW(process, 0, name, C.byref(count)), 'QueryFullProcessImageNameW')
        actual = pathlib.Path(name.value).resolve()
        if actual != args.expected_exe.resolve() or actual.name.lower() != 'plugin-container.exe':
            raise SystemExit(f'Refusing unexpected executable: {actual}')
        wow = W.BOOL()
        checked(k.IsWow64Process(process, C.byref(wow)), 'IsWow64Process')
        if not wow.value:
            raise SystemExit('Refusing non-WOW64 target; collector expects x86 plugin.')
        args.out.mkdir(parents=True, exist_ok=True)
        events_path = args.out / 'debug-events.jsonl'
        def emit(obj):
            obj['time'] = now()
            with events_path.open('a', encoding='utf-8') as f:
                f.write(json.dumps(obj) + '\n')
            print(json.dumps(obj), flush=True)
        def memory(addr, n):
            buffer = C.create_string_buffer(n); got = C.c_size_t()
            k.ReadProcessMemory(process, P(addr), buffer, n, C.byref(got))
            return buffer.raw[:got.value]
        def modules():
            snap = k.CreateToolhelp32Snapshot(0x8 | 0x10, args.pid)
            if snap in (None, C.c_void_p(-1).value):
                return []
            rows = []; entry = MODULEENTRY32W(); entry.dwSize = C.sizeof(entry)
            try:
                ok = k.Module32FirstW(snap, C.byref(entry))
                while ok:
                    rows.append(dict(name=entry.szModule, path=entry.szExePath,
                                     base=entry.modBaseAddr, size=entry.modBaseSize))
                    ok = k.Module32NextW(snap, C.byref(entry))
            finally:
                k.CloseHandle(snap)
            return rows
        def capture(event, label, dump=False):
            out = args.out / label; out.mkdir(exist_ok=True)
            report = dict(pid=event.pid, tid=event.tid, time=now(), modules=modules())
            record = event.u.exception.record
            report['exception'] = dict(code=hex(record.code), address=hex(record.address or 0),
                                       first_chance=event.u.exception.first_chance,
                                       information=list(record.information)[:min(record.count, 15)])
            th = k.OpenThread(0x48, False, event.tid)
            if th:
                try:
                    context = C.create_string_buffer(716)
                    struct.pack_into('<I', context, 0, 0x1003F)
                    if k.Wow64GetThreadContext(th, context):
                        raw = context.raw; (out / 'wow64-context.bin').write_bytes(raw)
                        regs = {reg: struct.unpack_from('<I', raw, offset)[0]
                                for reg, offset in [('edi',156),('esi',160),('ebx',164),
                                ('edx',168),('ecx',172),('eax',176),('ebp',180),
                                ('eip',184),('eflags',192),('esp',196)]}
                        report['registers'] = {key: hex(val) for key, val in regs.items()}
                        stack = memory(regs['esp'], 65536)
                        (out / 'stack.bin').write_bytes(stack)
                        report['stack_size'] = len(stack)
                        report['stack_dwords'] = [hex(v[0]) for v in struct.iter_unpack('<I', stack[:len(stack)//4*4])][:1024]
                        (out / 'instruction-region.bin').write_bytes(memory(max(regs['eip']-64, 0), 256))
                    else:
                        report['context_error'] = C.get_last_error()
                finally:
                    k.CloseHandle(th)
            if dump:
                # Full memory dump stays local. Exception/context is recorded separately
                # because the target has a WOW64 context and this debugger is native x64.
                fh = k.CreateFileW(str((out / 'crash.dmp').resolve()), 0x40000000, 0, None, 2, 0x80, None)
                if fh not in (None, C.c_void_p(-1).value):
                    try:
                        report['dump_ok'] = bool(dbg.MiniDumpWriteDump(process, args.pid, fh,
                                                                      0x2 | 0x20 | 0x800 | 0x1000 | 0x20000,
                                                                      None, None, None))
                        if not report['dump_ok']:
                            report['dump_error'] = C.get_last_error()
                    finally:
                        k.CloseHandle(fh)
            (out / 'report.json').write_text(json.dumps(report, indent=2), encoding='utf-8')
            emit(dict(event='captured', directory=str(out), exception=report['exception'],
                      registers=report.get('registers'), dump_ok=report.get('dump_ok')))
        checked(k.DebugActiveProcess(args.pid), 'DebugActiveProcess')
        attached = True
        checked(k.DebugSetProcessKillOnExit(False), 'DebugSetProcessKillOnExit')
        emit(dict(event='attached', pid=args.pid, executable=str(actual)))
        deadline = time.monotonic() + args.timeout_seconds
        first_chance_count = 0
        while time.monotonic() < deadline:
            event = DEBUG_EVENT()
            if not k.WaitForDebugEvent(C.byref(event), 1000):
                error = C.get_last_error()
                if error == 121:
                    continue
                raise C.WinError(error)
            pending = event
            status = 0x10002  # DBG_CONTINUE for debugger events / initial breakpoint.
            if event.code == 1:
                er = event.u.exception.record
                emit(dict(event='exception', pid=event.pid, tid=event.tid,
                          code=hex(er.code), address=hex(er.address or 0),
                          first_chance=event.u.exception.first_chance,
                          information=list(er.information)[:min(er.count, 15)]))
                if er.code not in (0x80000003, 0x4000001F):
                    status = 0x80010001  # Leave exception handling to the application.
                if event.u.exception.first_chance and er.code == 0xC0000005:
                    first_chance_count += 1
                    if first_chance_count <= args.first_chance_limit:
                        capture(event, f'first-chance-{first_chance_count:02d}-tid-{event.tid}')
                if not event.u.exception.first_chance:
                    capture(event, 'unhandled', dump=True)
                    checked(k.ContinueDebugEvent(event.pid, event.tid, status), 'ContinueDebugEvent')
                    pending = None
                    break
            elif event.code == 3:  # CREATE_PROCESS_DEBUG_EVENT file handle
                handle = C.cast(C.byref(event.u), C.POINTER(P))[0]
                if handle: k.CloseHandle(handle)
            elif event.code == 6:  # LOAD_DLL_DEBUG_EVENT file handle
                handle = C.cast(C.byref(event.u), C.POINTER(P))[0]
                if handle: k.CloseHandle(handle)
            elif event.code == 5:
                emit(dict(event='process_exited', pid=event.pid))
            checked(k.ContinueDebugEvent(event.pid, event.tid, status), 'ContinueDebugEvent')
            pending = None
            if event.code == 5:
                break
        else:
            emit(dict(event='timeout_detach'))
    finally:
        if pending is not None:
            k.ContinueDebugEvent(pending.pid, pending.tid, 0x80010001 if pending.code == 1 else 0x10002)
        if attached:
            k.DebugActiveProcessStop(args.pid)
        k.CloseHandle(process)

if __name__ == '__main__':
    main()
