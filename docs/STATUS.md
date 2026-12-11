# Status — 2026-12-11

Stage 1 is **not fixed**. Stage 2 has not started.

## Runtime observation: baseline B01

On the user's Windows machine, the original game was launched through Flashpoint 14.0.3 Infinity. Anakin → continue → lobby table → map → mission 1 ship reproduced the gray screen before the briefing or Start button.

- Ship click: 2026-12-11 14:17:16.968 Europe/Moscow (11:17:16.968 UTC).
- Windows Application Error 1000: 14:17:17.907, plugin-container.exe, exception `0xc0000005`, `mono-1-vc.dll + 0xf2b3`.
- Gray screen observed and captured at 14:17:30.162.
- An earlier user run at 13:12:42 crashed at the same module offset. This establishes a repeatable native crash; the underlying managed method is still unknown.
- The backend error appeared before character selection and was bypassed using the game's Continue without saving button. Its relationship to the crash remains unproven.

## Verified inputs and environment

All three supplied ZIPs match the supplied SHA-256 manifest and pass ZIP CRC checks. Actual proxy responses for Launcher.html, config.xml, trivia.xml, text.png and the original unity3d match the source hashes; response headers identify ZIP serving. The real loaded loader/player/mono paths are under `D:\Flashpoint\FPSoftware\BrowserPlugins\UnityWebPlayer\Unity3d2.x`, with expected hashes. No runtime substitution was made.

## Current next experiment

Prepare an instrumented copy of the original managed assembly and UnityWeb stream, preserving other assets. Serve it through the configured override path with a unique filename, verify real HTTP bytes and log markers, and repeat the same ship click to locate the last executed method. Diagnostic code is not a repair.

## Acceptance remaining

Three cold successful starts, both initially available missions and opposing-side characters, one completed mission and return to lobby, offline test, and clean-copy reproducibility all remain unpassed.
