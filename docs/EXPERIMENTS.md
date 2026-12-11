# Experiments

## B01 — original game, runtime baseline

2026-12-11 14:14–14:17 MSK. No source, runtime or backend changes. Real proxy responses and loaded modules match supplied manifests. Backend getURLs error; continue without saving succeeds. Anakin → lobby → map → first ship causes native crash within one second, gray rectangle, no briefing/Start. Event 1000 identifies mono-1-vc.dll+0xf2b3, 0xc0000005. Earlier user event at 13:12:42 has the same signature.

Result: **failure reproduced**, with new native crash evidence. This rules out a purely intact-but-hidden UI for this run. It does not identify the faulty managed method or prove that Info is unrelated indirectly.

## T01 — managed trace (prepared)

Instrumentation only, not a fix. Preserve original game assets and runtime, add entry/exit and call-site markers around the mission briefing transition. Unique unity3d URL and emitted marker must prove execution. Pending deployment/run.
