# Status — 2026-12-11

All three cold launches of the installed graphics repair passed ship selection → mission card → Start → playable level. Asajj entered mission 2 and Anakin entered mission 1. C03 succeeded after a live rollback and fresh reinstallation. Stage 1 still requires a recorded mission victory, return to the lobby after that victory and launch of another mission while disconnected from the Internet. Stage 2 awaits those results.

## Runtime observation: baseline B01

On the user's Windows machine, the original game was launched through Flashpoint 14.0.3 Infinity. Anakin → continue → lobby table → map → mission 1 ship reproduced the gray screen before the briefing or Start button.

- Ship click: 2026-12-11 14:17:16.968 Europe/Moscow (11:17:16.968 UTC).
- Windows Application Error 1000: 14:17:17.907, plugin-container.exe, exception `0xc0000005`, `mono-1-vc.dll + 0xf2b3`.
- Gray screen observed and captured at 14:17:30.162.
- An earlier user run at 13:12:42 crashed at the same module offset. T02 subsequently identified the initiating graphics fault.
- The backend error appeared before character selection and was bypassed using the game's Continue without saving button. Its relationship to the crash remains unproven.

## Verified inputs and environment

All three supplied ZIPs match the supplied SHA-256 manifest and pass ZIP CRC checks. Actual proxy responses for Launcher.html, config.xml, trivia.xml, text.png and the original unity3d match the source hashes; response headers identify ZIP serving. The real loaded loader/player/mono paths are under `D:\Flashpoint\FPSoftware\BrowserPlugins\UnityWebPlayer\Unity3d2.x`, with expected hashes. No runtime substitution was made.

## Runtime observation: T01

Trace01 was installed through the verified override mechanism. Both HTTP responses match the receipt, and the Unity log confirms `quest-r2d2-trace01.unity3d` and `[R2D2:trace01]` execution. Loaded runtime hashes remain original. Anakin → mission 1 ship at 14:36:56.959 MSK crashed at 14:36:57.782 with the same Mono offset and AV as B01.

`selectLevel`, `goToSection(8)`, camera setup and the synchronous `showSection` scheduling returned. There is **no ENTER marker for either GuiLevelSelected.Show overload**. The crash is before the registered Show entry marker, not a demonstrated failure inside reset. The browser displayed “The Unity Player plugin has crashed.” See `evidence/2026-12-11/trace01-runtime`.

## Runtime observation: T02

The first-chance debugger found a native null read in **SysWOW64/dxilconv.dll+0x34855**, 0.296 seconds after the ship click (14:40:49.613 → 14:40:49.909 MSK). Its frame chain runs through D3D12Core → d3d9on12 → d3d9. This precedes the 0.5-second scheduled mission-card callback. The previous Mono crash is plausibly secondary exception reporting, not established faulty game logic. The backend remains unchanged. See `evidence/2026-12-11/t02-native/T02_NATIVE_FINDINGS.md`. Raw memory/dump stays local.

Three native stack frames identify the same 876-byte pixel shader as the converter input. Its texture multiplication and the associated vertex program match the original `Glass` shader. The exact material instance and reason for the converter's null read remain inferences. See `evidence/2026-12-11/t02-shader/README.md`.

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

## C02 and C03

| Cold launch | Character and mission | Ship click (MSK) | Start (MSK) | Observed result |
| --- | --- | --- | --- | --- |
| C02 | Anakin, mission 1 | 15:15:19.910 | 15:15:29.870 | Briefing displayed, level loaded, jump and pause responded. |
| C03 | Anakin, mission 1 | 15:24:09.395 | 15:25:54.669 | Briefing displayed after fresh installation. Z jumped and P opened pause. Leaving the mission from pause returned to the map. |

Each `runtime-check.json` records the game's original ZIP, five ZIP-backed HTTP payloads, original loaded Unity modules, local wrapper hash and active D3D11 renderer. The plugin PIDs were 22388 in C02 and 3348 in C03. The `live` directories hold the Unity logs and module snapshots. Screenshots show the card, level and input response. The C03 `SceneMasterFG:ReturnToLobby()` call came from the pause menu. The remaining return-to-lobby criterion follows a mission victory. See `evidence/2026-12-11/cold-c02` and `evidence/2026-12-11/cold-c03`.

In that same C03 session, after **Abandon Mission → Yes**, Anakin selected mission 2 at 15:27:36.997 and pressed Start at 15:28:08.005. Its tutorial and level appeared, and pause responded. This verifies a second mission launch after abandonment in an online session. Victory and the corresponding offline route remain pending. The game and Flashpoint were closed afterward.

## Live rollback and clean reapplication

Between C02 and C03 the actual installation was rolled back. The original active launch row was checked at 15:17:28 MSK. The first host/profile was preserved at `D:/Flashpoint/FPSoftware/QuestR2D2-backups/20261211T121713222426Z`. A fresh extraction of the pinned dgVoodoo ZIP and the original browser files produced the same 90 immutable file hashes and template SHA-256 `64bd7f7758f70202c408c0aac09c0c2afe83734b3f261ea0534e3d1e843417a5`. The reapplied installation was checked at 15:18:50 MSK. C03 then exercised it through the ordinary game entry. See `evidence/2026-12-11/persistent-reapply/reproducibility.json`.

**Current installation receipt:** `evidence/2026-12-11/persistent-reapply/installation.json`. Its adjacent `game-launch-row.json` owns the current row restoration. The older `persistent-install/installation.json` records the completed first rollback.

## Watermark preference

At 15:44:43 MSK, `dgVoodooWatermark` in `[DirectX]` of the game host's `Browser/dgVoodoo.conf` changed from `true` to `false`. Its new SHA-256 is `eb9e1d9e5c94404e77fc789a899ede0d02320bbc8ccc1b4c38c25d94505a7a30`. The C01–C03 records reflect the earlier configuration with the watermark enabled. The active installation receipt is `evidence/2026-12-11/persistent-reapply/installation.json`. The separate before/after record is `evidence/2026-12-11/watermark-off/configuration.json`.

In the next launch, the bottom-right corner was clear on character selection, in the lobby and map, on the mission 1 briefing and in playable Anakin mission 1 after Start and Continue. The persistent installation check passed. The Unity log named the dgVoodoo renderer on Intel Iris Xe, and plugin PID 5256 loaded the pinned game-local D3D9 wrapper and D3D11. See `evidence/2026-12-11/watermark-off/runtime.json`.

## Remaining acceptance run

Close the game and Flashpoint, disconnect external network connections and double-click `Start-Offline-Test.cmd` in the delivered `Проверка-игры` folder. If Flashpoint displays Home, select **The Quest for R2-D2** and press **Play**. Choose **Continue without saving**, play as Anakin, complete mission 1, return to the lobby and start another available mission. Record the second mission and its controls. Close the game and wait for the capture to finish before reconnecting. The kit writes the Unity log, modules, ZIP response hashes and adapter/route counts in `Результаты/<timestamp>`. Record the player's observation of the offline interval and victory along with those files. Kit sources and packaging instructions are in `tools/acceptance`.

Live tests covered normal play without saving in missions 1 and 2. All other missions, characters beyond Anakin and Asajj, other modes and cross-session progress remain untested.
