# Session handoff

## Distribution

The public Windows release uses the Git tag `ver.0.22`. Windows Setup displays `The Quest for R2-D2 (ver. 0.22)`. Follow [AGENTS.md](../AGENTS.md) for version labels. Both full [asset downloads](../evidence/2026-12-28/windows-022/downloads.json) matched the tested installers. The [Windows setup check](../evidence/2026-12-28/windows-022/windows-setup.json) includes 218 files, repeat installation and preservation of a different copy.

Share the [release page](https://github.com/quiet-collectors/quest-r2d2/releases/latest) or [installation guide](../README.md). The [release notes](../releases/ver.0.22.md) cover both installers. Flashpoint Setup is identical to the previous release. See [packaging commands](../tools/release/README.md) and [original Flashpoint checks](../evidence/2026-12-11/installers/verification.json). The next portability check is a second PC with a clean Infinity 14.0.3 catalog.

The original live installation passed a read-only check after the row helpers changed. Keep using `evidence/2026-12-11/persistent-reapply/installation.json` there. GUI installations use `FPSoftware/QuestR2D2-install` under the selected root. The installer verifies the active pack by UUID and original metadata across different local database IDs and refuses unrelated existing hosts.

## Gameplay reference

Stage 1 is accepted. Three independent cold starts, clean reinstallation, both starting sides and an offline victory → lobby → second mission all passed on the user's Windows machine. Use the existing Flashpoint game as the playability reference while recovering the Unity project, standalone Windows build and local saves. Begin with [STATUS](STATUS.md).

## Modern Windows project

Windows ver. 0.22 covers the [14 Windows findings](WINDOWS_022.md). Reproduce from the checkout on D. Use work/build-022 with the matching ../player-import-data. Use disposable products only. Preserve independent points and best winning counts in the existing save format. No automatic restoration of previously lost medals is possible from a record that no longer contains them. Next, test an ordinary campaign through the last mission, especially deflection balance and the visibility of the local mission record at different resolutions. Keep Flashpoint unchanged.

Windows ver. 0.21 awards APPRENTICE for a win in mission 1. See [rank checks](APPRENTICE.md) for the library comparison, the promotion panel and the upgrade test. Mission 2 alone keeps INITIATE. Do not convert existing saves or lower an earned rank.

Windows ver. 0.20 uses the `Saves` directory next to the executable. [Verification](WINDOWS_020.md) covers first-launch import, portability, the shipping DLL and corruption handling. Keep portable data out of packaged builds. Preserve existing files in local outputs during updates and leave legacy XML in place. Avoid deleting an entire installation to replace binaries. A quick-start [Russian PDF](../output/pdf/Quest-R2D2-Portable-Saves-RU.pdf) covers updates from both layouts. A physical second PC remains untested.

Windows ver. 0.19 covers findings 1–6 and 8 from the [ver. 0.18 follow-up report](../output/pdf/Quest-R2D2-Windows-018-Audit-RU.pdf). See the [original observations](STATUS.md#follow-up-audit-of-the-released-windows-game) and [new tests](WINDOWS_019.md). At that point #7 was still open. The separate ×3 question remains open.

Preserve the live campaign. Use a separate product identity and a copy of the earlier [two-win snapshot](../evidence/2026-12-11/player12/user-playthrough.json) for upgrade checks. That snapshot has SHA-256 `b024d600138f56326f6cf57d002cfd3acb6ee71e5df301004558320f4017f3cb`. The live file has advanced since the snapshot. [ver. 0.21](../evidence/2026-12-27/windows-021/profile-update.json) loaded the earlier wins of 12,324 and 12,878 and opened mission 3. The live file stayed unchanged during these checks.

Windows ver. 0.18 changes the third finding by request. The original game and ver. 0.17 deducted time points past 20 minutes. Keep the clock and the original fractional rounding. Clamp only the bonus. Use the [reproduction commands](TIME_BONUS.md) with the matching import. Both [the build](../evidence/2026-12-27/windows-018/overtime.json) and [an installed copy](../evidence/2026-12-27/windows-018/overtime-installed.json) retained 855 points after restart. The [previous control](../evidence/2026-12-27/windows-018/overtime-previous.json) retained 847. The elapsed time was simulated. A useful manual follow-up is to spend over 20 minutes exploring a later level and check the win breakdown.

Windows ver. 0.17 fixes the first two findings, the lost combat cue and stale ambience volume. For [repeatable tests](AUDIO_PAUSE.md) use separate players and the matching import. The first draft retained an objective callback when abandoning a room. The final build drops it only when leaving the room. A useful further check is a manual comparison in a later planetary encounter with different speakers or headphones.

Windows ver. 0.16 fixes the interrupted spin and lingering debris. See [reproduction commands](COMBAT_AND_DEBRIS.md) and the [installed sweep](../evidence/2026-12-27/windows/breakables-installed.json). The original and corrected controls both hit the test droid. The [Russian report](../output/pdf/Quest-R2D2-Additional-Findings-RU.pdf) documents the original audio and scoring observations. The next useful gameplay check is an ordinary jump and dash against a group on a slope. The controlled reproduction worked on level ground. Keep user recordings and personal saves outside Git.

Windows ver. 0.15 restores [the timed character entrance](OPENING_SEQUENCE.md). Keep `GuiTexture.EnsureInitialSize` and its call from `AnimSizeFromTo` in sync with `tools/recovery/scripts/port_scripts.py`. Use the windowed `test_splash.py` for the full intro and early skip. Batch mode produced stale GUI geometry. The release DLL was also exercised in a [private copy of the installed game](../evidence/2026-12-16/windows/window.json) through Asajj's mission 2 tutorial.

The [Windows Git LFS ZIP](../evidence/2026-12-28/windows-022/distribution.json) contains 218 verified files, is 84,730,291 bytes and has SHA-256 `fef5aa1280d2707e01742183cf664052df6e79ac96e396169b45c82d20980255`. The [editable project ZIP](../evidence/2026-12-28/windows-022/source-archive.json) in `outputs/Проект-Unity` is 58,745,036 bytes, contains 33,773 files and has SHA-256 `24ef0d4c542842c4f44df9801b1d8224d4b59330fdf23b0a22f36146f33d9c12`. The ten updated scripts at source commit `829bceac42f4393f84145995d9967288b0e4c155` [match the import and regeneration](../evidence/2026-12-28/windows-022/parity.json).

The stage 2 checkout is `unity-project`, targeting Unity 6000.3.30f1 revision `2fdaaa454674`. The modern Windows build command and player acceptance route are in [MODERN_WINDOWS](MODERN_WINDOWS.md). The editor and Windows Mono player modules have been obtained from the archive digest in `manifests/recovery/editor.json`. The current user's official licensing client lists Unity Personal and editor/headless entitlements. Real player verification requires the executable, surrounding data and a win followed by a full restart and campaign reload.

## Windows build workspace

The earlier ver. 0.11 source archive passed a clean Unity 6000.3.30f1 build. The rebuilt executable and all 27 packed scenes matched ver. 0.11. The source ZIP build instructions also apply to ver. 0.22. [Clean build instructions](MODERN_WINDOWS.md#build-from-the-source-zip)

The local editor is `../unity-editor/unpacked/Editor/Unity.exe` relative to this checkout. `../player-import-data` is the isolated Editor import copy. The first Windows build attempt with the full compiler runtime logs to `work/editor-build-20261211-191534-248.log`. Its target is `../standalone-test-01`. The real editor compiled and loaded the UnityScript, main game and Editor assemblies. For import errors use the Unity log and the exact asset path. The earlier attempts and editor archive checks are recorded in `evidence/2026-12-11/stage2-editor`. Compare game acceptance to `bcba129` and the managed-code checkpoint `960c5b5`.

The asset checkpoint is `4f62bb8`. The next scene repair removes six class-92 camera components when regenerating the preloader, splash, lobby, mission-complete and game-over scenes. The editor payload audit found all 50,269 expected files, compared all 296 managed files with a second extraction and checked key executables against the signed installer. The extractor and its receipt are in `tools/recovery/editor` and `evidence/2026-12-11/stage2-editor/editor-payload.json`. Build attempts following the scene repair should also check CPU readability of `screen_interference`.

The first successful Win64 player came from the editor run logged in `work/editor-build-20261211-194046-537.log`. Launching `../standalone-test-03/QuestForR2D2.exe` displayed the original logo and the opening scroll on Iris Xe. Its player log confirmed the splash and grid-status transitions and captured font and animation errors. Compare subsequent builds with the compact launch receipt. The source also contains the editor-generated package lock and player settings, the CPU-readable GUI tile and the mip-verified texture conversion. Follow later player-run evidence for mission and save acceptance. [Startup markers and build hashes](../evidence/2026-12-11/stage2-editor/first-player-startup.json)

Windows ver. 0.3 reached the character-selection screen. The captured diagnostic ray at Anakin returned no hit. Confirm that a click selects a character and advances into the lobby in the next Windows test. The next source snapshot restores the 17 original bitmap atlases, marks 100 clips for legacy animation and updates selection-shadow renderer lookup. Keep the original Flashpoint rendering available for comparison. [Build 03 capture](../evidence/2026-12-11/stage2-player/build03-character-selection.png)

The collider restoration and managed picker updates follow the observed selection miss. Reproduce collider settings with `tools/recovery/assets/legacy_colliders.py`; verify the isolated picker with `pwsh -File tools/recovery/scripts/check_picker.ps1`. Windows ver. 0.6 provided title and character-selection captures before the latest Alpha8 tint adjustment. Use `tools/acceptance-standalone` for two-session save and offline evidence. Optional diagnostic probes belong in separate scratch builds. [Collider records](../manifests/recovery/legacy-colliders.json) · [ver. 0.6 capture](../evidence/2026-12-11/stage2-player/build06-character-selection.png)

The editable source ZIP in the shared workspace, `outputs/Проект-Unity/QuestForR2D2-6000.3.30f1-source.zip`, was refreshed from the clean `4b55eb4` project. Its SHA-256 is `ee70d7926616fde80d0b15a90274e381186d082f305fe2cf8ae055c6b39150de`. The archive contains 33,756 distinct verified members, including the editor-generated player settings and package lock. For another refresh, pass this commit and digest to `tools/recovery/refresh_project_zip.py` and use a new receipt path. [Verified source archive](../evidence/2026-12-11/stage2-player/source-archive-4b55eb4.json)

Windows ver. 0.7 opened the mission briefing and accepted Start. Room initialization then failed when the packed tag table identified the room root as NPC. The tag-slot conversion reproduces the source tag identities on every one of the 4,130 tagged objects in ver. 0.9. Use the clean ver. 0.9 Windows candidate for the next gameplay check. The packed-scene comparator can replay the tag verification. [Packed-tag audit](../evidence/2026-12-11/stage2-player/build09-packed-tags.json)

Windows ver. 0.9 reached normal Anakin mission 1 movement, jump and pause. A later source ZIP refresh included the corrected tag table from `2f4a9db` and produced SHA-256 `3851c5b9247fae76194adaa0212e8e3d2e23120fa0a494bee6ccfde47721bf0c` across 33,756 verified members. This commit and digest are the baseline for refreshing the archive after the lobby mesh-combiner fix. [ver. 0.9 source receipt](../evidence/2026-12-11/stage2-player/source-archive-2f4a9db.json)

The ver. 0.10 candidate is `releases/windows/QuestForR2D2-Windows-x64.zip` in Git LFS. Its SHA-256 is `3a8fc28771588fefd1016fe8cafa4759480396d79422fce6c2105b71c2c415ee`; the same local file is available under `outputs/Windows/`. The workspace source ZIP now represents project commit `9fca2c1` with SHA-256 `f22b54d7a7df1aa3dd4fa0120e6239996ef2f839702d50b2fa57c02adf6bb400`. All 33,756 source members passed CRC and SHA-256 checks after updating the mesh combiner. [Player contents](../evidence/2026-12-11/stage2-player/player10-distribution.json) · [Source archive receipt](../evidence/2026-12-11/stage2-player/source-archive-9fca2c1.json)

Windows ver. 0.10 persisted Asajj's mission 2 score 60 across two normal GUI processes. The previous and next process used the same campaign XML SHA-256 `5599b1547b07a8025a45cca4ae6935ac8b0ec47486693ef1376799d2a82ad5af`. The real result was a loss using the original `LOSENOW` command, and the next mission card showed the same best score. An isolated diagnostic player also round-tripped a win. The normal victory screen's Next action requires a separate ver. 0.11 check. [GUI save](../evidence/2026-12-11/stage2-player/build10-asajj-test-campaign.xml) · [Cold card](../evidence/2026-12-11/stage2-player/build10-asajj-cold-read-60.png) · [Diagnostic win](../evidence/2026-12-11/stage2-player/player09-objective-save-reload.json)

## Installed host and game card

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

C03's Unity log records `SceneMasterFG:ReturnToLobby()` under the pause-menu callback after **Abandon Mission → Yes**. From the map in the same session, Anakin selected mission 2 at 15:27:36.997 and pressed Start at 15:28:08.005. Its tutorial and level appeared, and pause responded. The game and Flashpoint were closed. The subsequent offline run completed the post-victory route.

## Offline session and Stage 2 handoff

The player reported winning mission 1, entering mission 2 and closing with the red button while disconnected. Review `evidence/2026-12-11/offline-acceptance/assessment.json`. It identifies the six original files, all five verified ZIP responses, the original Unity runtime and the local D3D11 graphics path. The Unity log shows the first level, a win with score 12349, lobby loading from the win screen, and a different level starting in the same process. Three zero-physical-adapter samples accompany the player's offline report. The two retained IPv4 default routes leave external reachability unmeasured.

Preserve the accepted Flashpoint deployment during Stage 2. Compare the modern candidate with original mission selection, briefing, controls, victory and return to lobby. Local saves across full restarts require a separate Stage 2 validation. The offline capture kit can be rebuilt from `tools/acceptance` for later comparisons.

## Diagnostic history

B01 reproduced the gray screen before the briefing. T01 showed the ship and section-selection logic returned before the scheduled mission card callback. T02 captured a native null read in `dxilconv.dll+0x34855` on the D3D9On12 worker about 0.296 s after the click. A native stack and shader comparison associate this with the legacy Glass rendering path. The earlier Mono crash is plausibly a secondary failure during exception reporting. See `evidence/2026-12-11/t02-native` and `t02-shader` beside it.

T03 passed the transition with traced game scripts and the local dgVoodoo 2.87.6 x86 D3D9 → D3D11 FL11.0 wrapper. T04 passed with original game bytes after trace01 rollback. The encoded XML endpoint `Info` still returned 404 during successful online runs, and the original game offered Continue without saving. The launch experiments and timing are in `docs/EXPERIMENTS.md`. Any work on offline saves and the modern Windows project follows Stage 1 acceptance.

## Repository access

The repository is `quiet-collectors/quest-r2d2`, branch `main`. Saved GCM authorization was verified for quiet-collectors, GitHub ID 263242762. This checkout pins the username in its remote and local credential settings. Use the existing noninteractive authorization and normal direct pushes as instructed in `AGENTS.md` and `docs/ENVIRONMENT_AUTH.md`. The source archives and supplied research were first published in checkpoint `d028d9a11d16c8883bd41363151fdb1742f5f056`.
