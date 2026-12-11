# T02: primary access violation in the graphics conversion worker

## Observed experiment

T02 reused diagnostic trace01 and added the native debugger as its one new
factor. The collector attached at 14:38:38.303 MSK to x86 plugin-container
PID 3272, parent browser PID 9544. The root agent clicked the mission ship at
14:40:49.613. At 14:40:49.909, thread 3100 raised its first access violation.
It was passed back to the application unchanged. The next reported exception
was the same second-chance violation. The collector saved the context/stack
and a full process dump, then allowed normal termination.

The debugger can change exception-filter behavior and timing. T02 is a
diagnostic run, not an acceptance test and not proof of a fix.

## Primary fault

Exception: `0xc0000005`, read from address `0x34`.
Instruction pointer: `0x5bbc4855`, module `dxilconv.dll+0x34855`.
Instruction: `mov ecx, dword ptr [ecx + 0x34]`.
Register ECX is zero. This is a concrete native null-pointer read.

The loaded module path from the Toolhelp32 module snapshot is
`C:\WINDOWS\SysWOW64\dxilconv.dll`, file version `101.9.2602.1360`, SHA-256
`c68acb9f3fedf1d17e0d62e3c1813c72613223c1b224a3f4f6a698374c92c1bf`.

Following the saved x86 EBP frame chain yields 27 frames ending at the thread
startup functions. The module sequence is:

`dxilconv.dll -> D3D12Core.dll -> d3d12.dll -> D3D12Core.dll -> d3d9on12.dll -> d3d9.dll -> KERNEL32.DLL -> ntdll.dll`.

The saved `ebp-chain.json` contains exact addresses. This follows frame pointers;
it is stronger than the separate arbitrary stack-value/module matches, but
does not provide symbolized function names or source-level arguments.

## Relation to previous failures

B01 and T01 reported `mono-1-vc.dll+0xf2b3` in Windows Error Reporting. Static
analysis shows that fault dereferences a domain-like first argument in a
JIT-info lookup. T02 instead captures the first failure in the graphics worker.
The graphics worker having no current Mono domain is a plausible explanation
for a secondary failure in Mono's unhandled-exception reporting path.
This secondary-failure explanation is an inference; B01 itself was not under
a first-chance debugger. T02 directly establishes that this diagnostic build
can crash in DXIL conversion before mission card display.

The trace01 game bundle changes diagnostic logging, not shader resources.
The unchanged Info request still fails earlier in startup. The crash trace now
supports a controlled comparison of graphics paths; changing backend responses
alone is not the most informative next experiment.

## System-module hash correction

The earlier PowerShell `Get-Process -Module` snapshot exposed some WOW64 module
paths using `System32` aliases. Hashing such an alias from a native 64-bit shell
may hash the 64-bit counterpart. Therefore treat the earlier *system DLL*
hashes in `modules-live.json` as path-resolution-limited. Its Unity loader,
player and Mono hashes remain valid because those paths are outside Windows
redirected directories. T02 Toolhelp32 paths explicitly identify SysWOW64 and
the corrected hashes below are obtained from those explicit paths:

| File | Version | SHA-256 |
| --- | --- | --- |
| SysWOW64/dxilconv.dll | 101.9.2602.1360 | c68acb9f3fedf1d17e0d62e3c1813c72613223c1b224a3f4f6a698374c92c1bf |
| SysWOW64/d3d9on12.dll | 10.0.26100.10068 | 0c6457f27e1ebe09239a3c8dfc0c76b9a966fffa870d6763bc8debb5f26eea1d |
| SysWOW64/d3d9.dll | 10.0.26100.9818 | da332f721a59dc73f8fdb32acd6755dd0ddae726f78342d8d73c32b14abb21e5 |

## Retained material

The full dump and raw stack/context/instruction bytes remain in local
`work/environment/t02-native/`. They are not committed. The repository receives
only this summary, the ordered exception journal, selected module metadata,
decoded fault instructions/registers, and the narrow frame chain. No repair
has been applied by the environment agent.
