# Session handoff

Read STATUS.md first. The original source archives and supplied research are in main, checkpoint `d028d9a11d16c8883bd41363151fdb1742f5f056`. The investigation is active, not a release.

The account is verified as quiet-collectors (GitHub ID 263242762). This checkout uses saved GCM credentials, username pinned in origin and local credential configuration. No new login or global credential change. See ENVIRONMENT_AUTH.md. Normal direct push to main is authorized; never force push.

## Baseline B01

Original Flashpoint launch, Anakin, Continue without saving, lobby table, mission 1. Ship clicked at 14:17:16.968 MSK; native crash 14:17:17.907 at mono-1-vc.dll+0xf2b3, AV 0xc0000005. The briefing/Start never appeared. Earlier 13:12:42 user run has identical module/offset. See evidence/2026-12-11 once the checkpoint is integrated.

Active Game ID is d66ca361-8381-2257-70e7-1157e1ef6bd2, activeDataId 158789, mount parameters null. Data Pack launch overrides the old game-table URL and launches `2.x http://files.maskofdestiny.com/LEGO/gms/download/StarWars/QuestForR2-D2.zip/QuestForR2-D2/Launcher.html`. Do not infer the effective URL from the stale base game row.

Proxy is 127.0.0.1:22500; real responses were checked. Configured override path is Legacy/middleware_overrides. Browser profile belongs to Flashpoint Navigator; do not delete it or PlayerPrefs.

Next: deploy diagnostic trace01 with a unique unity3d filename; full close/relaunch; inspect its markers around GuiLevelSelected.Show/reset and GridLevel.goToSelected. If no managed marker narrows the cause, capture a game-process native exception context/dump. Do not retry arbitrary Info bodies or swap runtime families without evidence.
