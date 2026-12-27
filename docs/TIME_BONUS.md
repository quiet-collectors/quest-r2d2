# Mission time bonus in Windows ver. 0.18

The Windows game now awards zero time points once the countdown runs out. You can finish the mission at your own pace. For a win with three lives and two crystals worth 105 points, the total stays at 855 even if you take an hour.

## What changed

The original Web Player and Windows ver. 0.17 both stopped the clock display at `00:00` but allowed the time score to become negative. We could verify that behavior in the game code. We do not know whether the original designers intended a penalty.

[ScoreManager.GetTimeScore](../unity-project/Assets/Recovered/Scripts/CSharp/ScoreManager.cs) now takes the greater of zero and the original whole-second bonus. The results screen and the saved total use that same method. This leaves the clock, rounding, life and crystal values, losses and best-score comparison intact. Past scores stay as recorded. The [port generator](../tools/recovery/scripts/port_scripts.py) applies the change when rebuilding the Windows sources. Flashpoint retains the original rule.

## Checks on 27 December 2026

[Direct calls to the three compiled assemblies](../evidence/2026-12-27/windows-018/bonus-comparison.json) covered every whole second through one hour plus ten fractional samples. All 3,611 clock readings and raw remaining times matched. The Windows bonus matched the original for every nonnegative sample.

| Elapsed | Clock | Original and ver. 0.17 | Windows ver. 0.18 |
|---|---|---:|---:|
| 19:59 | 00:01 | 1 | 1 |
| 19:59.95 | 00:01 | 0 | 0 |
| 20:00 | 00:00 | 0 | 0 |
| 20:01 | 00:00 | −1 | 0 |
| 21:00 | 00:00 | −60 | 0 |
| 60:00 | 00:00 | −2,400 | 0 |

The fractional case reflects the original rounding. The clock discards the fraction of elapsed time. The bonus discards the fraction of remaining time.

### Mission 1 in isolated Windows players

The automated test sets elapsed time to 1,205.25 seconds in a private copy and adds one small and one large crystal. The clock keeps running. The test drives the objective and exit through game code, reads the results labels, clicks Next, checks the save and starts another process. It simulates elapsed time and interactions. It does not wait twenty minutes or play the full campaign by hand.

| Run | Lives | Crystals | Time | Results | Saved | Reloaded |
|---|---:|---:|---:|---:|---:|---:|
| [ver. 0.17 control](../evidence/2026-12-27/windows-018/overtime-previous.json) | 750 | 105 | −8 | 847 | 847 | 847 |
| [ver. 0.18 build](../evidence/2026-12-27/windows-018/overtime.json) | 750 | 105 | 0 | 855 | 855 | 855 |
| [ver. 0.18 installed copy](../evidence/2026-12-27/windows-018/overtime-installed.json) | 750 | 105 | 0 | 855 | 855 | 855 |

The control failed the new zero-bonus assertion as expected. A [normal run](../evidence/2026-12-27/windows-018/mission1-save-reload.json) saved and reloaded 1,944 points. A [copy of a two-win profile](../evidence/2026-12-27/windows-018/profile-update.json) kept both scores and entered mission 3.

## Reproduction

Run from the repository root with trusted assemblies. Use the original Web Player game assembly from the verified bundle and the managed game DLLs from the two Windows distributions. The first command runs without modifying any assembly.

```powershell
./tools/recovery/player-probe/test_time_bonus.ps1 -Original $originalDll -Previous $ver017Dll -Current $ver018Dll
python tools/recovery/player-probe/test_campaign.py --player "$player" --project "$project" --editor "$editor" --scratch work/bonus-check --overtime
python tools/recovery/player-probe/test_campaign.py --player "$player" --project "$project" --editor "$editor" --scratch work/normal-check --verify-next
```

For the campaign checks, supply the path to `QuestForR2D2.exe`, its matching imported [Unity project](MODERN_WINDOWS.md) with the player compiler response files, and `Unity.exe`. Use a fresh scratch folder per run. The probe recompiles a diagnostic copy from that project's scripts with a separate product identity. To reproduce the old failure, use ver. 0.17 for both the player and the imported scripts. The unmodified distribution contains no campaign probe.
