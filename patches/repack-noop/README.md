# Container no-op control

Status: diagnostic control, not a repair. No managed DLL or scene/resource payload was modified. Only compression and streaming compressed-byte boundaries were regenerated.

- Size: 12,008,966 bytes.
- SHA256: `30caf4c001d316a6cb8ecf30dca975dc89ae52ae49375e86220c120c31232504`.
- All 61 uncompressed member payloads are byte-identical to the original game.

Build with `tools/instrumentation/Build-Trace.ps1 -Marker trace01 -IncludeNoop`, or call `legacy_bundle.py ORIGINAL.zip OUTPUT.unity3d --lzma PATH_TO_SDK_LZMA_EXE` without `--dll`.

Use to distinguish container/recompression behavior from code instrumentation if the diagnostic bundle fails to load. Actual Web Player test results belong in the experiment log.
