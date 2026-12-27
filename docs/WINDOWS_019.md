# Windows ver. 0.19 verification

This release covers findings 1–6 and 8 in the [ver. 0.18 audit (Russian PDF)](../output/pdf/Quest-R2D2-Windows-018-Audit-RU.pdf). The [original observations](STATUS.md#follow-up-audit-of-the-released-windows-game) remain available for comparison. The APPRENTICE rank in item 7 and the separate ×3 label are unchanged. Flashpoint retains its existing installer.

## What changed and what ran

| Finding | Windows behavior and checks | Build | Installed copy |
| --- | --- | --- | --- |
| 1 · Concurrent saves | One process holds the campaign. A second launch from the same directory or another installation exited before loading. Both clean and forced exits released the handle. A seeded win with 1,944 points retained the same file identity, bytes and timestamp. | [Five launches](../evidence/2026-12-27/windows-019/session-lock.json) | [Repeat](../evidence/2026-12-27/windows-019/session-installed.json) |
| 2 · Droid health | Damage is capped against the configured starting health. A 20-point hit was checked on 158 ordinary enemies, 33 stronger enemies and six allies across both factions. A 400 HP ally kept 380 HP. | [Room samples](../evidence/2026-12-27/windows-019/battle-health.json) | [Repeat](../evidence/2026-12-27/windows-019/battle-installed.json) |
| 3 · Friendly losses | Each mission 3 control ended at 0% enemy completion with 17 hostiles alive. Four hostile deaths each gave one kill, one drop and 75 points. Repeated damage did not double count. | [Both sides](../evidence/2026-12-27/windows-019/battle-health.json) | [Repeat](../evidence/2026-12-27/windows-019/battle-installed.json) |
| 4 · Paused combos | Pausing clears pending key sequences. Right, Right, X during a paused attack caused no dash or displacement. The live sequence still triggered a dash. | [Input traces](../evidence/2026-12-27/windows-019/pause-input.json) | [Repeat](../evidence/2026-12-27/windows-019/pause-installed.json) |
| 5 · Resume key | Code entry blocks P while typing. Closing the panel automatically restores P. Retrying an invalid code still works. | [Code entry](../evidence/2026-12-27/windows-019/pause-input.json) | [Repeat](../evidence/2026-12-27/windows-019/pause-installed.json) |
| 6 · REHEAL | Three uses restored health to 100. The fourth left 87 HP and displayed REHEAL LIMIT REACHED. The existing limit is unchanged. | [Four attempts](../evidence/2026-12-27/windows-019/pause-input.json) | [Repeat](../evidence/2026-12-27/windows-019/pause-installed.json) |
| 8 · Galaxy map | The counter replaces the frozen round with wins for the selected hero. A fresh campaign showed 0 / 15. Simulated wins produced 2 / 15 and 15 / 15. All five tooltips and Help were checked. The mission clock is separate. | [D3D11](../evidence/2026-12-27/windows-019/local-map.json) | [Repeat](../evidence/2026-12-27/windows-019/map-installed.json) |

[Fresh map](../evidence/2026-12-27/windows-019/map-0.png) · [Galaxy Map Help](../evidence/2026-12-27/windows-019/map-help.png)

## Save location and scope

The Windows build still passes Unity's local profile path to [CampaignProfileStore](../unity-project/Assets/Quest/Persistence/CampaignProfileStore.cs). The game's `IsLoggedIn` flag follows successful local initialization. No Microsoft service is in the [load or save path](../unity-project/Assets/Recovered/Scripts/CSharp/LegoBackEnd.cs). Each Windows user has a separate profile. Keep older builds closed when playing.

- [Local service test](../evidence/2026-12-27/windows-019/save-dispatch.json) ran three desktop CLR processes with stubbed Unity paths. Only OS and temp-directory environment variables were present. Copying the XML to the second folder preserved 12,349 points. Both PlayerPrefs methods were defined to throw if invoked.
- [Portable experiment](../evidence/2026-12-27/windows-019/save-portable.json) explicitly supplied a writable Saves directory beside a test program. Moving only the primary and backup to a second directory retained 12,349 and 5,310 points. The released game does not look there. [Backup repair and invalid-file checks](../evidence/2026-12-27/windows-019/save-roundtrip.json) covered all 60 slots.
- These tests did not switch the host Windows sign-in, disconnect networking or run from USB. See the [Russian backup and transfer guide](../output/pdf/Quest-R2D2-Saves-RU.pdf).

## Regression checks

The [existing campaign snapshot](../evidence/2026-12-27/windows-019/profile-update.json) retained 12,324 and 12,878 points and entered mission 3. A [short mission](../evidence/2026-12-27/windows-019/mission1-save-reload.json) returned through Next and reloaded after a cold start. The [overtime test](../evidence/2026-12-27/windows-019/overtime.json) and [installed repeat](../evidence/2026-12-27/windows-019/overtime-installed.json) each saved and reloaded 855 points with simulated elapsed time. Other checks covered [two intro paths](../evidence/2026-12-27/windows-019/intro.json), [audio and pause](../evidence/2026-12-27/windows-019/audio-pause.json) and [36 combo cases across four characters](../evidence/2026-12-27/windows-019/facing.json).

The first [destruction sweep](../evidence/2026-12-27/windows-019/forced-unload.json) stopped at a pending objective sound callback after the driver forcibly unloaded a room. It bypassed the audio cleanup used in normal room changes. The [unchanged driver on retry](../evidence/2026-12-27/windows-019/breakables-retry.json) passed. The [revised driver](../evidence/2026-12-27/windows-019/breakables.json) calls the same `SoundManager.FadeOutAll` as `SwitchToNextRoom` before jumping. It verified 1,408 effects across both sides, with no survivors. Game audio code did not change. This failure was observed during forced transitions. Its occurrence in ordinary play remains unverified.

## Reproduction

Use a matching [Unity import and build](MODERN_WINDOWS.md) and new scratch folders. The tests compile instrumented copies with separate product identities. The second installation in the contention check restores the release game DLL. Only disposable child processes are stopped. Input is simulated, mission objectives are automated and the tests do not represent a manual playthrough of all levels.

```powershell
$probeRoot = 'tools/recovery/player-probe'
$player = 'work/build-019/QuestForR2D2.exe'
$editor = '../unity-editor/unpacked/Editor/Unity.exe'
$project = '../player-import-data'
$run = [guid]::NewGuid().ToString('N')
foreach ($test in 'session_lock','battle_health','pause_input','local_map','breakables') {
    python -B "$probeRoot/test_$test.py" --player $player --editor $editor --project $project --scratch "work/$run-$test"
    if ($LASTEXITCODE -ne 0) { throw $test }
}
```

Repeat with an installed executable and a fresh run ID. Compare the original DLL hash in each receipt against the [distribution](../evidence/2026-12-27/windows-019/distribution.json). The [project comparison](../evidence/2026-12-27/windows-019/source-build-parity.json) covers 932 regenerated files, all nine changed game scripts and the unchanged character progression script. The [installer tests](../evidence/2026-12-27/windows-019/downloaded-setup.json) verify 218 files, a Unicode install path, repeat installation and preservation of a different copy.
