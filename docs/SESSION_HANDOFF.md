# Session handoff

Read STATUS.md first. The original source archives and supplied research are in main, checkpoint `d028d9a11d16c8883bd41363151fdb1742f5f056`. The investigation is active, not a release.

The account is verified as quiet-collectors (GitHub ID 263242762). This checkout uses saved GCM credentials, username pinned in origin and local credential configuration. No new login or global credential change. See ENVIRONMENT_AUTH.md. Normal direct push to main is authorized; never force push.

## Baseline B01

Original Flashpoint launch, Anakin, Continue without saving, lobby table, mission 1. Ship clicked at 14:17:16.968 MSK; native crash 14:17:17.907 at mono-1-vc.dll+0xf2b3, AV 0xc0000005. The briefing/Start never appeared. Earlier 13:12:42 user run has identical module/offset. See evidence/2026-12-11 once the checkpoint is integrated.

Active Game ID is d66ca361-8381-2257-70e7-1157e1ef6bd2, activeDataId 158789, mount parameters null. Data Pack launch overrides the old game-table URL and launches `2.x http://files.maskofdestiny.com/LEGO/gms/download/StarWars/QuestForR2-D2.zip/QuestForR2-D2/Launcher.html`. Do not infer the effective URL from the stale base game row.

Proxy is 127.0.0.1:22500; real responses were checked. Configured override path is Legacy/middleware_overrides. Browser profile belongs to Flashpoint Navigator; do not delete it or PlayerPrefs.

T01 has now run: unique URL and trace markers verified; ship click 14:36:56.959, same Mono crash 14:36:57.782. Synchronous selection/section/camera methods return, but neither GuiLevelSelected.Show overload logs ENTER. See STATUS/EXPERIMENTS and trace01-runtime/unity.log. Current diagnostic deployment receipt is evidence/2026-12-11/trace01-deploy/receipt.json; its rollback restores original ZIP serving without touching the archive/profile.

T02 completed: first AV is dxilconv.dll+0x34855 (ECX=0, read0x34) on graphics worker, with d3d9on12 in ordered frame chain. Click14:40:49.613 → AV14:40:49.909 MSK. Earlier Mono fault likely secondary (inference). Full dump stays local work/environment/t02-native; narrow findings in repository. Trace02 scheduler candidate retained, NOT deployed.

T03 passed the failing transition once: local dgVoodoo2.87.6 x86 D3D9→D3D11 FL11.0, unchanged Unity runtime+trace01. Card, Start, level, jump/pause work; backend getURLs error persists. Module hashes/renderer verified. New isolated profile is another difference from baseline. See STATUS/EXPERIMENTS for times and evidence. This is not acceptance.

Trace01 was rolled back at 14:55:11 MSK. T04 ran the original bundle from the active ZIP with the isolated D3D11 host. Anakin/mission 1 reached the card and playable level again. Flashpoint's server remained running between T03 and T04. The checkpoint through T03 is `085b2a712e626cd7c2919b4f5c9e8b8fd884ceb5`.

## Persistent installation and C01

The game entry now launches `FPSoftware/FlashpointSecurePlayer.exe` with template `quest_r2d2_fixed` and the original Launcher URL. Only the two launch columns in `game_data.id=158789` changed. The host resides in `D:/Flashpoint/FPSoftware/QuestR2D2`. The full database backup path is in `evidence/2026-12-11/persistent-install/installation.json`, and `game-launch-row.json` backs up the exact row. See `tools/graphics/PERSISTENT_INSTALL.md` for install/check/rollback and `docs/FLASHPOINT_GAME_LAUNCH.md` for normal launch by UUID.

C01 passed after a full cold restart from the ordinary Flashpoint entry. Asajj/mission 2 ship click at 15:11:04 MSK reached the briefing. Start at 15:11:14 entered a playable level and jump/pause responded. Original ZIP delivery and Unity modules, local wrapper and D3D11 are verified in `evidence/2026-12-11/cold-c01/runtime-check.json`. At 15:12:51 MSK the retired diagnostic template was moved to the backup specified in `persistent-install/retired-t03-template.json`.

Disposable fixture rollback and clean reapplication reproduced the asset hashes and exact launch row. C01 is one of three required cold runs. Continue with Anakin/mission 1, mission completion and return to lobby, offline verification and remaining cold runs. Capture the Unity log while the game is open with `tools/environment/capture_acceptance.py`. The active backend still returns 404 for Info. Stage 2 awaits the full Stage 1 acceptance result.
