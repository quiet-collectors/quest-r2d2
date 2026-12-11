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

Trace01 override rolled back14:55:11 MSK; original source ZIP remains intact. App-local wrapper stays in work/graphics-host/browser. Separate SecurePlayer template installed at D:/Flashpoint/FPSoftware/FlashpointSecurePlayerConfigs/quest_r2d2_graphics_host.config, hash/receipt in graphics-host-preparation. Existing Flashpoint game entry still launches original host until the planned game-specific persistent integration is applied. Agents are preparing guarded host+DB install/check/rollback (NOT yet installed). Next: original game test, persistent launch integration, repeat cold runs. No global DLL/driver changes. Native shader extraction in t02-shader points to Glass/fixed-function mismatch, exact material still unknown. Published prior checkpoint `9d926b58aa39d33e9330b42e56db20f52218e55d`; new findings await commit.
