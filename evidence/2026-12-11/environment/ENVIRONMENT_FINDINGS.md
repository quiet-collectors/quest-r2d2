# Flashpoint baseline, 11 December 2026

## Observed installation and content

Flashpoint root is `D:\Flashpoint`, version `14.0.3 Infinity - Kingfisher`.
All three supplied ZIPs match the research manifest in SHA-256, byte length,
and ZIP CRC checks. All eight GameZIP members, including `content.json`, match.
UnityWebPlayer.zip contains 387 entries, of which 250 are files; the earlier
document's file count is therefore consistent.

Read-only SQLite inspection confirms launcher game ID
`d66ca361-8381-2257-70e7-1157e1ef6bd2`, active Data Pack ID `158789`, archive
`d66ca361-8381-2257-70e7-1157e1ef6bd2-1711285296243.zip`, and null mount parameters.
The base game row still has an old `biomediaproject` URL, while the active Data
Pack overrides it with the `files.maskofdestiny.com/.../Launcher.html` URL.
The actual launcher log confirms that the Data Pack URL is used.
SQLite was opened with `immutable=1` after sandbox read-only locking failed;
the launch log independently confirms the effective launch metadata.

`startUnity.bat 2.x URL` runs SecurePlayer template `unitywebplayer2`.
SecurePlayer is version `2.2.5.0`; its template sets `FP_UNITY_PATH` to the
installed 2.x loader and temporarily sets the Unity WebPlayer registry directory.
FPNavigator portable configuration identifies browser version `v2022.07.25`;
the browser's plugin-container executable version in WER is `5.1.0.8241`.

Game Server is listening on proxy port 22500 and Zip HTTP/API port 22501;
the legacy PHP router is on loopback port 22600. Server config is
`D:\Flashpoint\Server\proxySettings.json`. It has
`overridePaths: ["../Legacy/middleware_overrides/"]`; this override directory
did not exist at baseline. No game-specific payload/Info file was found under
the installed `Legacy/htdocs`. No prior task-specific patch was located by
the scoped file-name searches. This is not proof that no patch exists elsewhere.

## Real proxy responses

At 14:15:01 MSK, HTTP GET requests through the real loopback proxy returned 200
for Launcher.html, config.xml, trivia.xml, text.png and the unity3d URL with
its original query string. Every body hash equals the supplied original.
All responses have a `Zipsvr_filename` header naming the GameZIP member.
These are separate diagnostic HTTP probes, not proof of browser cache contents.
The live launch log also records zipped-file serving for the actual game run.
Sandbox loopback access timed out; the same read-only probe outside the sandbox
completed immediately. No HTTP body modification was performed by this agent.

## Loaded runtime and reproducible native crash

The root agent launched baseline B01 at 14:14:48–14:14:53 MSK. Live module
inspection found plugin-container PID 23928 loading loader, player and Mono
directly from `D:\Flashpoint\FPSoftware\BrowserPlugins\UnityWebPlayer\Unity3d2.x`.
All three loaded-file SHA-256 values match the research manifest. Player and
loader version is 2.6.1.31223. The GPU is Intel Iris Xe, driver 31.0.101.4502;
system d3d9.dll and d3d9on12.dll were also loaded. These module observations do
not identify the cause of the crash. Later T02 showed that PowerShell's
System32 aliases can cause 64-bit hashing of the wrong system counterpart;
see `../t02-native/T02_NATIVE_FINDINGS.md` for corrected SysWOW64 hashes.
The Unity loader/player/Mono paths are unaffected by this limitation.

The root agent clicked Anakin's first available mission ship at
14:17:16.968 MSK. Application Error event 1000 at 14:17:17.907 reports
`plugin-container.exe`, `mono-1-vc.dll`, exception `0xc0000005`, RVA `0x0000f2b3`.
WER event 1001 followed at 14:17:24.205. The plugin process exited. The root
agent observed a gray viewport and no mission card/Start button. A pre-session
user run also crashed at 13:12:42 with exactly the same module, RVA and code.

The new Unity log ends after normal object-count logging; it contains the
earlier getURLs error but no native crash trace. The native crash proves this
is more than an empty UI state. It does not prove that Info caused it.
The WER ReportArchive contains Report.wer files but no retained minidumps;
the temporary dump paths from the events no longer exist.

## Static Mono follow-up; not a diagnosis

Disassembly of the hashed original Mono at RVA `0xf2b3` is
`mov esi, dword ptr [edi + 0x8c]`. EDI was just loaded from the first function
argument. The function begins at RVA `0xf2aa`, locks the first argument with
EnterCriticalSection, searches an array of address intervals, unlocks, and
has a recursive fallback. Several callers first invoke exported
`mono_domain_get` at RVA 0x107f7. This is consistent with a domain/JIT-info
lookup, but no export or symbols establish the function's name.
It may be a secondary failure while handling an earlier exception; first-chance
registers and stack are needed to distinguish this. No runtime patch follows
from this disassembly alone.

`capture_native_crash.py` is a prepared diagnostic tool, not yet tested by
attaching at the time of this note. It requires the exact plugin-container PID
and path, preserves application exception handling, saves the first 20 access
violations' x86 contexts/stack bytes and a separate second-chance full dump.
Its structure sizes and CLI were checked. Dumps and raw process memory must
remain local and must not be committed. A debugger changes timing, so such a
run is separate from the uninstrumented acceptance runs.

## Reproducible tools

`verify_inputs.py` repeats archive/member checks with explicit input paths.
`probe_proxy.py` repeats exact GETs through loopback only and can select a
diagnostic bundle file name. `collect_processes.ps1` records only Flashpoint
processes, relevant loaded modules, GPU, the three server ports, and related
Application Error/WER events. `capture_native_crash.py --help` documents the
native collector's explicit target parameters.
