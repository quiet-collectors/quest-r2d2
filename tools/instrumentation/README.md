# Legacy mission transition instrumentation

Status: diagnostic candidate, not a game repair. No runtime, save, backend or scene logic is replaced.

`Build-Trace.ps1` verifies the original GameZIP and pinned tool packages, extracts the original UnityWeb v1 stream, adds balanced `Debug.Log` calls to 28 methods, and rebuilds the container. Run from PowerShell on Windows with Python 3, .NET Framework 4 and 7-Zip already installed:

```powershell
.\tools\instrumentation\Build-Trace.ps1 -Marker trace01 -IncludeNoop
```

For trace02, which additionally observes delayed callback dispatch without changing it:

```powershell
.\tools\instrumentation\Build-Trace.ps1 -Marker trace02 -Scheduler
```

The scheduler mode covers 45 methods. `CustomTimerEx.UpdateTimer` logs only immediately before/after an actually due delegate invocation, not every frame. It also records timer registration/cleanup, briefing Awake/Start, delegate binding in showSection, and the simultaneous grid `Invoke` callbacks (`OnHidden`, `hideLevelGridGUI`, `onLevelsHidden`). It does not replace a delegate, skip a callback or change its delay.

Defaults use the original archive in `legacy/originals/` and place intermediate/output files in ignored `work/trace01/`. Override `-GameZip`, `-OutputDirectory` or `-SevenZip` if needed. No Flashpoint file or configuration is changed. All dependencies used to build the candidate are archived under `vendor/`; no login or network is required to rebuild.

The output DLL preserves the original type/field identities and runtime target. Method entry/exit markers cover the map click, section change, camera transition, briefing, mission image, ship tween and room-loading entry. The briefing methods additionally log before/after calls using the original IL instruction offsets. `ARG` messages are followed by a separate integer/enum log line. Markers use `[R2D2:trace01]` for the supplied candidate. There are no catch blocks hiding errors, no skipped calls, and no fabricated callback success.

The tool reads and verifies the exact original assembly SHA256 before editing. Original branches and exception boundaries are redirected to the inserted checkpoints; macros are expanded to prevent short-branch overflow. Existing method references are reused, so there is no new runtime dependency on Cecil or a diagnostic DLL. Cecil is a build-time dependency only.

`legacy_bundle.py` verifies the exact original unity3d SHA256, preserves all 61 member names/order and all 27 streaming levels, shifts later offsets for the larger DLL, and recomputes compressed stage endpoints. It decodes the final output and asserts that every payload except the targeted CSharp DLL remains byte-identical. The no-op control performs container recompression with all 61 original files unchanged.

The original uses known-size LZMA without an end marker. The official SDK encoder uses `-d23 -fb128 -mt1` (8 MiB dictionary). A preliminary Python-LZMA approach that replaced the unknown-size header failed independent decompression with `Corrupt input data`, including a 10-byte reproducer. It was rejected before any Web Player run.

Offline validation completed for trace01: the complete script rebuilt the candidate from archived inputs with identical SHA256; final UnityWeb decompression succeeds; all 60 untargeted payloads are identical; no-op rebuild preserves all 61 payloads. `VerifyInstrumentation.cs` removes the defined logging sequences in memory and compares normalized original/modified IL, branches, exception regions, runtime identity and references. All 2,866 method bodies passed. Runtime acceptance must be established separately. Logging itself can affect timing/JIT layout, so a successful diagnostic run does not establish a repair.

To deploy, use a unique unity3d filename in the established Flashpoint override directory and a correspondingly changed Launcher.html, after preserving the original launcher. Confirm HTTP response hash through the actual proxy and the build marker in a fresh Unity log. Do not copy this candidate over the original archive. Restore the original launcher/override state to roll back. The root investigation records the precise deployment and runs.

## Dependency provenance

- Mono.Cecil 0.11.6, MIT, [NuGet package](https://www.nuget.org/packages/Mono.Cecil/0.11.6), [source/license](https://github.com/jbevain/cecil/blob/0.11.6/LICENSE.txt). Archive SHA256 `d2a23832aaa948ba9a01acc42b5726e34c5f995958f1b30d45c0e7c70b3a72d5`.
- Official LZMA SDK 23.01, public domain, [SDK documentation](https://www.7-zip.org/sdk.html), [archive](https://www.7-zip.org/a/lzma2301.7z). Archive SHA256 `317dd834d6bbfd95433488b832e823cd3d4d420101436422c03af88507dd1370`; extracted `bin/lzma.exe` SHA256 `d76c9e67c23f19c039486898211551dc9e30e7b47c6f22da8a4d51064923fbcc`.

License texts and pinned archives are included. `Inspect.cs` is a small read-only Cecil disassembler for continuing local analysis; it does not execute game methods.
