# Status — 2026-12-11

Stage 1 acceptance is in progress. One of three cold launches of the persistent repair passed the ship → briefing → playable mission route. Stage 2 awaits full Stage 1 acceptance.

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

## Original bundle and persistent repair

T04 repeated the same Anakin/mission1 route with the **original game bundle** after trace01 rollback. Actual ZIP responses, original URL and runtime hashes were checked. Card15:00:40 MSK (click15:00:32.958), Start15:00:47.718, level/jump succeeded. Backend error and nonfatal WigDisabler NRE remain. This is a second positive route, but Flashpoint server was not restarted between T03/T04, so neither substitutes for the final three cold integrated tests.

The persistent host was installed at 15:08:24 MSK. The installer verified the game ZIP, Unity runtime and 87 browser source files, then created the game-specific host and SecurePlayer template `quest_r2d2_fixed`. The active data row 158789 now launches that template and the original Launcher URL. A local full database backup and exact-row receipt precede the update. See `evidence/2026-12-11/persistent-install` and `tools/graphics/PERSISTENT_INSTALL.md`.

## First cold launch C01

After all Flashpoint processes closed, the ordinary Flashpoint entry launched the persistent host. Asajj selected the mission 2 ship at 15:11:04 MSK, saw the briefing and pressed Start at 15:11:14. The level loaded and jump/pause inputs responded. Captures in `evidence/2026-12-11/cold-c01` show the map, briefing, level, jump and pause.

Plugin PID 7872 ran from `D:/Flashpoint/FPSoftware/QuestR2D2/Browser`. Its loaded wrapper and all three original Unity modules matched the pinned hashes. The renderer reported dgVoodoo on Intel Iris Xe and D3D11 was loaded. The proxy delivered all five expected payloads from the original ZIP. The missing Info endpoint still returned 404.

After C01 closed, the diagnostic template was archived at 15:12:51 MSK. The archived bytes matched the original T03 receipt. In a separate rolled-back test fixture, fresh extraction from the vendor ZIP and reinstallation reproduced all 90 immutable file hashes, the template hash and the expected active row. See `evidence/2026-12-11/persistent-install-validation/clean-reapplication.json`.

## Acceptance remaining

Two further cold launches, mission completion and return to lobby, and an offline run remain. T04 covered Anakin/mission 1 in the original game on the temporary host. C01 covered Asajj/mission 2 on the persistent host. Repeat Anakin on the persistent host and collect the completion route. The clean fixture confirmed reproducible installation on disk. A live clean reapplication followed by another cold launch can also verify the resulting game behavior.
