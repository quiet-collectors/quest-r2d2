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
