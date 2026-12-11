# Experiments

## B01 — original game, runtime baseline

2026-12-11 14:14–14:17 MSK. No source, runtime or backend changes. Real proxy responses and loaded modules match supplied manifests. Backend getURLs error; continue without saving succeeds. Anakin → lobby → map → first ship causes native crash within one second, gray rectangle, no briefing/Start. Event 1000 identifies mono-1-vc.dll+0xf2b3, 0xc0000005. Earlier user event at 13:12:42 has the same signature.

Result: **failure reproduced**, with new native crash evidence. This rules out a purely intact-but-hidden UI for this run. It does not identify the faulty managed method or prove that Info is unrelated indirectly.

## T01 — managed trace (executed, crash reproduced)

Instrumentation only, not a fix. Original assets/runtime preserved. Bundle SHA256 `0345397e75ae5bf0b7a7ad69c97d91c95c7d46900e3011a2507f2fd58dafac17`. HTTP Check passed after full Flashpoint restart; log confirms unique URL and executed markers. Ship click 14:36:56.959 MSK, native crash 14:36:57.782, same Mono+0xf2b3 AV. Both synchronous selection/section methods exited; neither Show overload recorded entry. Mission card and Start not reached. Backend still DONE_ERROR. Unlike B01, floor textures rendered in this run; that visual difference did not prevent the crash and has no established cause.

## T02 — first-chance native capture (executed)

Same trace01, browser page reload, new plugin process. Debugger changes timing; this is diagnosis, not an acceptance/cold-start run. Click 14:40:49.613 MSK; first-chance AV 14:40:49.909 in dxilconv.dll+0x34855, reading 0x34 with ECX=0. Ordered frame-pointer chain: dxilconv → D3D12Core → d3d12 → D3D12Core → d3d9on12 → d3d9. Passed exceptions unchanged, saved final dump locally. See t02-native findings. This supports testing graphics compatibility; it does not yet prove a repair.

## T03 — isolated D3D11 graphics candidate (positive diagnostic run)

Original Unity runtime and trace01; copied identical browser binaries, new dedicated profile, app-local x86 dgVoodoo 2.87.6 D3D9.dll. Config changes only OutputAPI from bestavailable to d3d11_fl11_0. The separate host/profile is an isolation difference; repeat without wrapper if needed to distinguish it. Verify the app-local module and active renderer, then exercise the same ship/card transition. No global DLL/driver changes.

Launched14:51:00.981 MSK, SecurePlayer18080/browser21724/plugin20224. Same Anakin/mission1. Click14:53:03.295; card and Start observed14:53:11.135; Start14:53:23.380; tutorial/level loaded and jump/pause inputs responded. Actual wrapper path/hash, D3D11 and original Unity module hashes confirmed. No d3d9on12/dxilconv/D3D12 in module snapshot. Log records renderer dgVoodoo, both Show overloads, StartButtonHandle and OnLevelStart. Backend getURLs error remains. WigDisabler.checkTexture/OnEnable managed NullReference is also present, nonfatal in this run. Mission completion not tested; no acceptance credit yet. Trace01 rollback14:55:11 MSK restores original ZIP delivery for the next comparison.

## T04 — original game with D3D11 (positive diagnostic run)

All game host processes from T03 closed, same isolated browser/profile launched14:57:41.558 MSK. Flashpoint server stayed running. Before launch, all five actual proxy responses matched originals and identified ZIP serving; bundle SHA cb4157615a08588bb553348d3ab644fcd1df848fd10f965c2e650d99c1a50271. Unity log references original bundle, no trace markers. App-local wrapper/D3D11 and original Unity module hashes confirmed for plugin10560.

Continue without saving → Anakin → table → map → mission1 ship15:00:32.958. Card/Start observed15:00:40.799; Start15:00:47.718; level and jump succeeded. Backend getURLs error and nonfatal WigDisabler NRE also occur in original. No completion/offline claim. On normal close Unity removed the live log; its pre-close copy is retained. Future acceptance capture must run while the game is active. See `evidence/2026-12-11/t04-runtime`.

## Persistent install and C01 — first cold launch

At 15:08:24 MSK the installer finished setting up the game-specific host and its SecurePlayer template. The full database backup path and exact game data row receipt are recorded in `evidence/2026-12-11/persistent-install`. The ordinary game entry selected the active data row and the original Launcher URL.

After a full Flashpoint restart, Asajj opened the table and map, selected the mission 2 ship at 15:11:04 MSK, saw the briefing and pressed Start at 15:11:14. The level loaded and jump/pause input responded. C01 screenshots and the live log document these steps. The runtime summary records five matching source payloads, original game ZIP and Unity module hashes, and the x86 D3D9 wrapper loaded by `QuestR2D2/Browser/plugin-container.exe` PID 7872. D3D11 was active. Info returned 404. Count this as cold run 1 of 3 through playable level. Mission completion, return to lobby and offline acceptance remain open.

The T03 temporary template was archived after the full process guard passed at session close. A separate clean fixture reapplication started from an original row after rollback, regenerated the wrapper/configuration from the official ZIP and verified all 90 immutable files, the template and the target row against the first fixture install. Its validation is in `evidence/2026-12-11/persistent-install-validation/clean-reapplication.json`.

## C02 — second independent cold start

The host/server from C01 closed. Starting the launcher via its run URI at 15:13:08 MSK opened the home screen; the ordinary game card was double-clicked at 15:13:57.789. It launched the installed per-game host and original ZIP. Anakin → table → mission 1 ship at 15:15:19.910 → briefing → Start at 15:15:29.870 → playable level; jump and pause input responded. Plugin PID 22388, new Unity log, unchanged Unity modules/app-local D3D9/D3D11 and all five ZIP-backed HTTP hashes documented in `evidence/2026-12-11/cold-c02`. The earlier temporary T03 template was already retired. All game processes and Flashpoint closed after the observation. No mission victory/offline claim.

## Note on acceptance evidence

The original bundle has no trace markers. Runtime identity for the final tests is established by its Unity Datafile URL, matching original bytes served by the mounted ZIP, the three original loaded Unity module hashes, the app-local wrapper path/hash, D3D11 presence and the Unity renderer string. Screenshots and gameplay input separately establish the observed route. An `OnLevelStart` log alone cannot prove victory or offline operation.

## Live rollback, clean reinstallation and C03

After C02, with Flashpoint closed, rollback restored the original row and archived the per-game host, profile and template. The wrapper was extracted again from the pinned release archive; the host was rebuilt from the checked originals. The two installations matched for all 90 immutable file hashes and the launch template. The current install and comparison are in `evidence/2026-12-11/persistent-reapply`; the earlier `persistent-install/installation.json` is a historical receipt.

C03 began without a running launcher, game or server. This also exercised the user's offline-test kit **with the network still connected**. The first rehearsal stopped before launching Flashpoint because the Python child could not print a Cyrillic file path; after fixing UTF-8 output, rehearsal v2 completed normally. The standard Flashpoint card opened an entirely new game process (plugin PID 3348). At 15:24:09.395 MSK Anakin selected mission 1; the briefing showed “Deactivate the sensor array!” and Start. Start at 15:25:54.669 opened the tutorial and a playable level; Z jumped and P paused the game.

In the same session, choosing Abandon Mission and confirming Yes returned to the mission map. The original Unity log includes the corresponding `SceneMasterFG:ReturnToLobby` stack. Mission 2 was selected at 15:27:36.997; its briefing read “Get rid of all the droids!” Start at 15:28:08.005 opened a different level, where the pause control responded. The game and launcher then closed normally. These were **two playable mission entries in one session, without a victory**. See `evidence/2026-12-11/cold-c03` and `kit-online-rehearsal`. The offline capture below subsequently exercised the post-victory route.

## Final offline playthrough and Stage 1 acceptance

Session `20261211-180542-321744`, 18:05:42–18:14:22 MSK, began with all Flashpoint processes closed. The player reports disconnecting, winning mission 1, entering mission 2 and closing the game with the red close button. The session recorded normal game-process exit. The earlier `180456` directory contains only a pre-launch fragment and contributes no gameplay evidence.

The log records two different rooms in order. `room_8_sp` started, the game invoked `LoadMissionComplete()`, the win score was 12349, and the win-results screen invoked `LoadLobby()`. Then `room_4_sp` loaded and `OnLevelStart` ran again. The only `WigDisabler` null reference in the log preceded a successful level start. The `getURLs` error persisted. PID 15024 loaded the original three Unity components and the pinned app-local wrapper plus D3D11. Independent comparison against the archived inputs confirmed each Unity component and wrapper hash and each of the five files served by the mounted ZIP.

The kit sampled zero up physical adapters, two IPv4 default routes and zero IPv6 default routes before launch, after host observation and at the end. This supports the player's offline report. A direct external reachability test was outside this capture. The previous C03 online rehearsal remains classified separately.

**Stage 1 accepted.** The six preserved files and their independent checks are in `evidence/2026-12-11/offline-acceptance`. Normal no-save gameplay in missions 1 and 2 is the accepted scope. The next deliverables are the editable Unity project, standalone Windows build and local save functionality.

## Standalone ver. 0.11, two ordinary GUI sessions

The Windows x64 release ran on Intel Iris Xe using D3D11. In the first process the original `WINNOW` command brought Anakin's first mission to the victory screen with 1,933 points. Next returned to the grid, and the next mission's Start opened the room. In the second process the Republic grid and Anakin's first mission card displayed 1,933, and the card displayed the bronze award. The XML was byte-identical across process exit and retained Asajj's previous score. The tester restored the initially empty campaign location after archiving the three files created by the run. [GUI record, screenshots and XML hashes](../evidence/2026-12-11/stage2-player/player11-gui-two-process.json)

An independent instrumented build of ver. 0.11 drove the mission objective, continued to the lobby and read its winning score in a fresh process. To close the normal standalone offline acceptance criterion, complete a mission by gameplay with the physical network disconnected, then verify the saved score in a second disconnected GUI process. [Diagnostic objective and reload](../evidence/2026-12-11/stage2-player/player11-objective-save-reload/receipt.json) · [Network sample from the ordinary GUI test](../evidence/2026-12-11/stage2-player/build11-runtime-network-sample.json)

## ver. 0.14 acceptance and ver. 0.11 offline reference

During ordinary offline play on ver. 0.11, Anakin completed two missions and both scores remained visible when the game restarted. The user's campaign stayed byte-identical across the two processes. The distributed ver. 0.14 executable passed a rendered map → briefing → Start → gameplay test. Its isolated tests reloaded a newly earned winning score and started mission 3 using a private copy of the user's campaign. Separate lighting, audio and animation tests measured the restored map, one shadow, original debris motion and combat-music output. [User's two sessions](../evidence/2026-12-11/player12/user-playthrough.json) · [Release GUI](../evidence/2026-12-11/player14/playable-window.json) · [ver. 0.14 results](STATUS.md)

The route driver opened every authored room along all 30 faction/mission routes. It observed each hero's spawn and sampled gameplay after loading. On ver. 0.12 it identified repeated exceptions in RandomColor and Combiner. After their corrections, all 86 room starts on ver. 0.14 completed without a logged managed exception. [Route test scope and counts](../evidence/2026-12-11/player14/routes/summary.json) · [Combiner reproduction and repair](../evidence/2026-12-11/player13/combiner-grid.json)
