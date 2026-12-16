# Windows opening sequence · ver. 0.15

Anakin and Asajj appear together in the flash of light after the logo. A click during the animation jumps to the title screen. Another click starts the story crawl.

| ver. 0.14 at 0.55 s | ver. 0.15 at 0.55 s |
|---|---|
| ![The characters fill the screen before the logo](../evidence/2026-12-16/windows/control-early.png) | ![Only stars are visible](../evidence/2026-12-16/windows/early.png) |

| Before the flash | During the entrance | Title screen |
|---|---|---|
| ![Logo and R2-D2](../evidence/2026-12-16/windows/before.png) | ![The pair appear in the glow](../evidence/2026-12-16/windows/during.png) | ![Full-size characters with Click to Continue](../evidence/2026-12-16/windows/end.png) |

## What went wrong

The [recovered scene](../unity-project/Assets/Recovered/Scenes/FullGame/Splash/SplashFullGame.unity) has a single `splash_characters` texture on object 194. Its size animation (659) starts at scale (0, 0) and ends at (1, 1) over 0.75 seconds with elastic easing. The [original manager](../legacy/recovered-source/CSharp/GuiSplashManager.cs) schedules it about 4.75 seconds into the splash.

In the [ver. 0.14 control](../evidence/2026-12-16/windows/control.json), the animation read the authored 730 × 433 dimensions and applied the zero scale. The texture component then saw 0 × 0 in its own `Awake` and replaced both dimensions with the texture's native size. The next animation update shrank the already visible figures.

[GuiTexture](../unity-project/Assets/Recovered/Scripts/CSharp/GuiTexture.cs) now resolves default dimensions once. [AnimSizeFromTo](../unity-project/Assets/Recovered/Scripts/CSharp/AnimSizeFromTo.cs) requests that initialization before caching the starting size. Either component can wake first. The same conversion lives in [the script generator](../tools/recovery/scripts/port_scripts.py). The two releases have identical packed scenes, art and music. Only the game assembly and the build identifier in `boot.config` changed in the [218-file comparison](../evidence/2026-12-16/windows/build.json).

## Checks on 16 December 2026

Each measurement used a separate diagnostic process with a private profile and a real Direct3D 11 window. At the end of each rendered frame the probe recorded both the logical dimensions and the final GUI rectangle. All ordinary runs reached the title screen and continued through the story crawl to the lobby.

| Windows build and window | Hidden frames in the first 4.6 seconds | Animation active in seconds | Settled dimensions |
|---|---:|---:|---:|
| [ver. 0.14 · 960 × 600](../evidence/2026-12-16/windows/control.csv) | 0 / 544 | 4.737–5.487 | 730 × 433 |
| [ver. 0.15 · 960 × 600](../evidence/2026-12-16/windows/splash-960x600-normal.csv) | 550 / 550 | 4.737–5.487 | 730 × 433 |
| [ver. 0.15 · 1920 × 1080](../evidence/2026-12-16/windows/splash-1920x1080-normal.csv) | 533 / 533 | 4.737–5.487 | 730 × 433 |

The ver. 0.15 runs also checked every remaining frame up to the animation cue. At both [960 × 600](../evidence/2026-12-16/windows/splash-960x600.json) and [1920 × 1080](../evidence/2026-12-16/windows/splash-1920x1080.json), a second process sent the button's mouse-up event at about 0.85 seconds. The characters reached [the final pose](../evidence/2026-12-16/windows/skipped.png) immediately and both runs reached the lobby. Batch mode gave a stale GUI rectangle and a frame-buffer read error, so only windowed captures are used here.

A [separate window check](../evidence/2026-12-16/windows/window.json) used a copy installed by Windows Setup with the release game DLL intact. Only the product and company identifiers were changed to isolate the profile. The test followed the intro, selected Asajj, clicked the table and the second ship, pressed **Start** and entered the first room of mission 2.

[Anakin's mission 1 test](../evidence/2026-12-16/windows/mission1-save-reload.json) drove the objective and exit handlers, returned to the map with **Next** and reloaded 1,944 points from identical save bytes in another process. A [copy of a previous campaign](../evidence/2026-12-16/windows/profile-update.json) retained both wins and entered mission 3. These tests cover the intro and selected gameplay transitions. They do not cover a complete campaign.

## Repeat the check

Build the [Windows project](MODERN_WINDOWS.md#build-from-the-repository). Use that same project's imported compiler cache and a new scratch directory. Leave both game windows undisturbed during the capture.

```powershell
python tools/recovery/player-probe/test_splash.py --player D:\QuestBuild\QuestForR2D2.exe --project D:\QuestProject --editor D:\Unity\Editor\Unity.exe --scratch D:\QuestTests\splash01
```

Use `--width 1920 --height 1080` for the larger window. To reproduce the control, use the current test tool with the ver. 0.14 project and executable and add `--baseline`. The test saves its receipt, frame tables, logs and screenshots under the scratch directory.
