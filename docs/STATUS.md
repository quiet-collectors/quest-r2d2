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

## Runtime observation: T01

Trace01 was installed through the verified override mechanism. Both HTTP responses match the receipt, and the Unity log confirms `quest-r2d2-trace01.unity3d` and `[R2D2:trace01]` execution. Loaded runtime hashes remain original. Anakin → mission 1 ship at 14:36:56.959 MSK crashed at 14:36:57.782 with the same Mono offset and AV as B01.

`selectLevel`, `goToSection(8)`, camera setup and the synchronous `showSection` scheduling returned. There is **no ENTER marker for either GuiLevelSelected.Show overload**. The crash is before the registered Show entry marker, not a demonstrated failure inside reset. The browser displayed “The Unity Player plugin has crashed.” See `evidence/2026-12-11/trace01-runtime`.

## Runtime observation: T02

The first-chance debugger found a native null read in **SysWOW64/dxilconv.dll+0x34855**, 0.296 seconds after the ship click (14:40:49.613 → 14:40:49.909 MSK). Its frame chain runs through D3D12Core → d3d9on12 → d3d9. This precedes the 0.5-second scheduled mission-card callback. The previous Mono crash is plausibly secondary exception reporting, not established faulty game logic. The backend remains unchanged. See `evidence/2026-12-11/t02-native/T02_NATIVE_FINDINGS.md`. Raw memory/dump stays local.

## Runtime observation: T03

The isolated app-local dgVoodoo 2.87.6 x86 D3D9 → D3D11 FL11.0 host passed the previously crashing transition. Ship click14:53:03.295 MSK; mission1 card/Start visible14:53:11.135. Start14:53:23.380 loaded the level; Anakin reacted to jump and pause input. Loaded-module inspection confirms the pinned local wrapper, D3D11 and unchanged Unity hashes; d3d9on12/dxilconv/D3D12 were absent. The Unity log confirms the dgVoodoo renderer and all Show/Start/OnLevelStart markers. The getURLs backend error remains, so fixing it was not required for this successful transition.

This is **one positive diagnostic run**, not acceptance. It uses trace01 and a fresh isolated browser profile. A managed WigDisabler.checkTexture/OnEnable NullReference occurs during level initialization without preventing play; origin/impact remains unresolved. See `evidence/2026-12-11/t03-runtime`.

## Current next experiment

Trace01 override has been rolled back (receipt retained); the original ZIP is untouched. Repeat with the original game bundle, then test a persistent game-specific Flashpoint launch configuration. No system DLL or global driver changes. Trace02 remains undeployed. The extracted native shader bytecode strongly suggests legacy Glass/fixed-function translation, but the exact material/PSO remains unproven.

## Acceptance remaining

Three cold successful starts, both initially available missions and opposing-side characters, one completed mission and return to lobby, offline test, and clean-copy reproducibility all remain unpassed.
