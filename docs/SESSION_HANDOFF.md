# Session handoff

The game is installed in Flashpoint with its original game ZIP and Unity Web Player 2.x. Three independent cold starts reached the mission card and playable level. The remaining Stage 1 task is to verify a victory, return to the lobby and launch another mission during a disconnected session. Begin with `docs/STATUS.md`. Stage 2 starts after the Stage 1 criteria pass.

## Current installation

The active game ID is `d66ca361-8381-2257-70e7-1157e1ef6bd2`. Flashpoint uses `game_data.id=158789` for the actual launch. The two launch fields select `FPSoftware/FlashpointSecurePlayer.exe` and template `quest_r2d2_fixed` with the original Launcher.html URL. The host lives in `D:/Flashpoint/FPSoftware/QuestR2D2`. Its fresh profile points at Flashpoint's loopback proxy on port 22500. Keep the existing profiles and PlayerPrefs.

Between C02 and C03, the first live installation was rolled back and its original row checked. The first host/profile was archived under `D:/Flashpoint/FPSoftware/QuestR2D2-backups/20261211T121713222426Z`. The freshly extracted vendor files and original source browser produced the same 90 immutable file hashes and template hash. C03 used that reapplied host. The comparison and both row states are recorded in `evidence/2026-12-11/persistent-reapply/reproducibility.json` and `after-rollback.json` in the same folder.

The **current receipt** is `evidence/2026-12-11/persistent-reapply/installation.json`. Its sibling `game-launch-row.json` backs up the active row. For an installation check from the repository root, run:

```powershell
python tools/graphics/manage_persistent_install.py --mode check --flashpoint-root 'D:\Flashpoint' --receipt 'evidence/2026-12-11/persistent-reapply/installation.json'
```

The previous `persistent-install/installation.json` is marked rolled back. It records the initial full database backup. The retired T03 diagnostic template is recorded in `persistent-install/retired-t03-template.json`. The original game archive and Unity runtime were hash-verified on each cold run.

The requested display preference sets `[DirectX] dgVoodooWatermark=false` in the game host's `Browser/dgVoodoo.conf`. C01–C03 used the earlier configuration with the watermark enabled. The current installation receipt at the path above contains the new configuration hash. `evidence/2026-12-11/watermark-off/configuration.json` records both configuration hashes and the receipt hashes before and after the edit.

The persistent check passed and visual inspection confirmed a clear bottom-right corner through character selection, lobby/map, briefing and playable Anakin mission 1. The game used the dgVoodoo D3D11 path in plugin PID 5256. See `evidence/2026-12-11/watermark-off/runtime.json`.

## Cold gameplay observations

All times below are Moscow local time on 2026-12-11. Each run's `runtime-check.json` confirms the local D3D9 wrapper and D3D11 renderer, the original loaded Unity modules and five original payloads delivered from the mounted game ZIP.

| Run | Character/mission | Observations | Evidence |
| --- | --- | --- | --- |
| C01 | Asajj, mission 2 | Ship at 15:11:04. Start at 15:11:14. Level, jump and pause responded. | `evidence/2026-12-11/cold-c01` |
| C02 | Anakin, mission 1 | Ship at 15:15:19.910. Start at 15:15:29.870. Briefing, level, jump and pause observed. | `evidence/2026-12-11/cold-c02` |
| C03 | Anakin, mission 1 | First cold run after clean reapplication. Ship at 15:24:09.395. Start at 15:25:54.669. Z jumped and P paused. Abandoning from pause returned to the map. | `evidence/2026-12-11/cold-c03` |

C03's Unity log records `SceneMasterFG:ReturnToLobby()` under the pause-menu callback after **Abandon Mission → Yes**. From the map in the same session, Anakin selected mission 2 at 15:27:36.997 and pressed Start at 15:28:08.005. Its tutorial and level appeared, and pause responded. The game and Flashpoint were closed. The remaining run requires a post-victory return and another mission start while offline.

## Next session with the player

1. Close Flashpoint and all game windows, disconnect external network connections, then double-click `Start-Offline-Test.cmd` in the delivered `Проверка-игры` folder. Keep the capture window open.
2. If the launcher opens Home, select the existing **The Quest for R2-D2** card and press **Play**. The kit requests this ordinary game entry through `flashpoint://run/d66ca361-8381-2257-70e7-1157e1ef6bd2`. C02 demonstrated the Home fallback.
3. Choose **Continue without saving** and Anakin. At the lobby table, open the map, select mission 1, press **Start**, achieve victory and return to the lobby. Start another available mission and verify movement/jump. Preserve screenshots of victory and lobby if available.
4. Close the game and Flashpoint. Wait for the collector, then reconnect. Record the character, missions, victory, lobby and second mission observations with the results directory. A failed step and its last successful predecessor are valuable observations.

The kit stores reports in `Результаты/<timestamp>` beside the launch script. Review `session.json`, `local-responses.json`, `game/capture.json`, the copied Unity log and module snapshot. Adapter and route counts support the player's account of the offline interval. The result requires both the observations and the technical evidence. Sources and packaging command are in `tools/acceptance/README.md`. The local capture window uses UTF-8 for paths with Cyrillic characters.

## Diagnostic history

B01 reproduced the gray screen before the briefing. T01 showed the ship and section-selection logic returned before the scheduled mission card callback. T02 captured a native null read in `dxilconv.dll+0x34855` on the D3D9On12 worker about 0.296 s after the click. A native stack and shader comparison associate this with the legacy Glass rendering path. The earlier Mono crash is plausibly a secondary failure during exception reporting. See `evidence/2026-12-11/t02-native` and `t02-shader` beside it.

T03 passed the transition with traced game scripts and the local dgVoodoo 2.87.6 x86 D3D9 → D3D11 FL11.0 wrapper. T04 passed with original game bytes after trace01 rollback. The encoded XML endpoint `Info` still returned 404 during successful online runs, and the original game offered Continue without saving. The launch experiments and timing are in `docs/EXPERIMENTS.md`. Any work on offline saves and the modern Windows project follows Stage 1 acceptance.

## Repository access

The repository is `quiet-collectors/quest-r2d2`, branch `main`. Saved GCM authorization was verified for quiet-collectors, GitHub ID 263242762. This checkout pins the username in its remote and local credential settings. Use the existing noninteractive authorization and normal direct pushes as instructed in `AGENTS.md` and `docs/ENVIRONMENT_AUTH.md`. The source archives and supplied research were first published in checkpoint `d028d9a11d16c8883bd41363151fdb1742f5f056`.
