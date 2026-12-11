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
