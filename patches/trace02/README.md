# trace02 — scheduler diagnostic candidate, not deployed

Built after T01 showed a complete synchronous ship-selection return without any GuiLevelSelected.Show entry. It adds delayed-callback logging while preserving every original call, delay and delegate.

- Build: `tools/instrumentation/Build-Trace.ps1 -Marker trace02 -Scheduler`.
- Bundle SHA256: `8b55ad168dc10dd17d678eb046171c98e64dfd3b22bf03d125a089e5903ce779`.
- Bundle size: 11,995,627 bytes.
- DLL SHA256: `38e48219fe0b88925775737245722b3aae92e188912a957ae6ab6b6b4f0b9033`.
- 45 instrumented methods; all 2866 method bodies passed normalized-IL preservation verification.
- The 60 untargeted payloads remain byte-identical to the original.

The native T02 capture subsequently identified an earlier graphics-library access violation (dxilconv.dll), about 0.3 seconds after ship selection. Therefore this candidate was retained for evidence and was **not deployed**. The graphics path takes priority. Absence of Show entry was not proof that the scheduler itself was broken.

The actual scheduled briefing path is IntervalEx.SetInterval(0.5, GuiLevelSelected.Show(object,int)), then CustomTimerEx.UpdateTimer -> TimerElapsedEx.Invoke(this,param). Concurrent Unity Invoke callbacks are GuiLevelGridManager.OnHidden (0.5s, sets obj.visible=false), hideLevelGridGUI (0.5s, empty body), and onLevelsHidden (0.75s, disables grid visibility). The transition calls hideContents twice and thus schedules more than one OnHidden/onLevelsHidden pair. Earlier TimerElapsedEx callbacks had already completed successfully in T01.
