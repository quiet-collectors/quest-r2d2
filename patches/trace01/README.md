# trace01 — diagnostic candidate

Build marker: `[R2D2:trace01]`.

- UnityWeb size: 12,005,124 bytes.
- UnityWeb SHA256: `0345397e75ae5bf0b7a7ad69c97d91c95c7d46900e3011a2507f2fd58dafac17`.
- CSharp DLL SHA256: `7517f0e56d30acc939e1d834cfced8df3800fa07b7a28e22a7128559f16a25eb`.
- Repeat build from the repository's original GameZIP and archived dependencies produced identical bytes.
- Rebuilt stream decodes correctly; every member other than CSharp DLL is unchanged.
- All 2,866 method bodies match original IL after removing inserted logging; runtime/references/types/fields/EH preserved.

This is instrumentation, not a fix. Consult the current STATUS and experiment log for actual Web Player results. The manifest's static candidate status records build-time validation, not later gameplay verification.

Build command: `tools/instrumentation/Build-Trace.ps1 -Marker trace01`.
