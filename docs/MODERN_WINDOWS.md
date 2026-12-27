# Standalone Windows project

The original Flashpoint game passed the Stage 1 acceptance run. The standalone port targets the Unity 6000.3.30f1 Windows x64 editor and the built-in render pipeline on Direct3D 11. Use the Flashpoint game for side-by-side comparison at character selection, the lobby table, mission briefing, first mission, victory screen and return to the lobby.

## Windows ver. 0.22

See [the audit fixes and checks](WINDOWS_022.md). Regenerate from the same recovered source tree. The Windows changes are applied after the ver. 0.19 transformations.

## Windows ver. 0.21

[Rank verification](APPRENTICE.md) covers the promotion after winning mission 1, the priority of higher ranks and loading existing profiles. Only the second mission 5 condition in `CharacterProgress` changed. Reproduce the fix with `port_scripts.py` and keep the original Web Player files intact.

## Windows ver. 0.20

The Windows game reads and writes `Saves` beside the executable. See [upgrade and transfer checks](WINDOWS_020.md). Keep the session guard generated through `port_windows19.py`, the offline backend template and the persistence store synchronized with the import.

## Windows ver. 0.19

[Windows checks](WINDOWS_019.md) cover the campaign session lock, droid health and kill credit, pause input, REHEAL and the offline map. Regenerate with `port_scripts.py`, which uses `port_windows19.py` and `port_pause19.py`. The [save guide (Russian PDF)](../output/pdf/Quest-R2D2-Saves-RU.pdf) covers local backup and transfer.

## Windows ver. 0.18

The [time bonus checks](TIME_BONUS.md) compare the original, previous and current game assemblies and exercise the win screen across a restart. The sole Unity project change is the zero floor in `ScoreManager.GetTimeScore`. The [portable ZIP](../releases/windows/README.md) and [downloaded installer](../evidence/2026-12-27/windows-018/downloaded-setup.json) contain the same 218 files.

## Windows ver. 0.17

See the [audio tests](AUDIO_PAUSE.md) for the controls and in-game measurements. The only modified game scripts are `SoundManager` and `GuiPauseManager`. Both match the [inputs to the Unity build](../evidence/2026-12-27/windows-017/source-build-parity.json). The [portable ZIP](../releases/windows/README.md) and [downloaded installer](../evidence/2026-12-27/windows-017/downloaded-setup.json) provide the same game files.

## Windows ver. 0.16

[Combat and debris checks](COMBAT_AND_DEBRIS.md) cover interrupted saber animations, the dash hit, all four heroes and 40 variants of breakable objects. Keep the [source changes](../evidence/2026-12-27/windows-017/source-build-parity.json) synchronized with the script generator. The [portable ZIP](../releases/windows/README.md) and the [downloaded Windows installer](../evidence/2026-12-27/windows/downloaded-setup.json) contain the same 218 files.

## Windows ver. 0.15

The [opening sequence](OPENING_SEQUENCE.md) now keeps the character art at zero size until the original elastic entrance. Both the full animation and early skip reached the lobby on Direct3D 11. The [installed game](../evidence/2026-12-16/windows/window.json) reached the first playable room of Asajj's second mission. The [portable ZIP](../releases/windows/README.md) and [setup checks](../evidence/2026-12-16/windows/windows-setup.json) cover the same 218 files.

## Windows ver. 0.14

Windows ver. 0.14 restores the blue grid beneath the planet map, a single projected player shadow, the original flying bricks after a computer breaks, and music when an enemy enters combat. The unmodified release GUI reached Anakin's map, opened the briefing, started mission 1 and paused in the room. A private copy of the user's campaign loaded both prior wins and opened mission 3. An independent mission 1 test won, used Next to return to the grid, and reloaded 1,941 points in a fresh process. [Release GUI](../evidence/2026-12-11/player14/playable-window.json) · [Map and briefing](HOLOGRAPHIC_MAP.md) · [Shadow measurement](../evidence/2026-12-11/player14/shadow-measurement.json) · [Brick motion](../evidence/2026-12-11/player14/debris.json) · [Combat mix](../evidence/2026-12-11/player14/combat-music.json) · [Existing campaign](../evidence/2026-12-11/player14/profile-update.json) · [Save and reload](../evidence/2026-12-11/player14/mission1-save-reload.json)

## What comes from the game

The normal ver. 0.11 GUI reached the original Anakin victory result with score 1,933 after the built-in `WINNOW` command. Next returned to the map and Start opened mission 2. Its local campaign still contained the Asajj mission 2 score from the earlier cold test. After process exit and relaunch, the map displayed 1,933 and Anakin’s mission 1 briefing displayed the same best score and a bronze award. The two campaign snapshots were byte-identical. The user subsequently finished two missions during ordinary disconnected play and saw the saved wins again after restarting. [User playthrough](../evidence/2026-12-11/player12/user-playthrough.json). The complete Windows ZIP has 218 verified members including the two-session test kit. [Cold mission card](../evidence/2026-12-11/stage2-player/build11-anakin-cold-read-1933.png) · [Two-process GUI record](../evidence/2026-12-11/stage2-player/player11-gui-two-process.json) [Windows release](../releases/windows/README.md) · [First GUI process log](../evidence/2026-12-11/stage2-player/build11-anakin-run1.txt) · [First GUI process campaign](../evidence/2026-12-11/stage2-player/build11-ui-test-campaign.xml)

The original scene build order begins with `PreloaderFullGame`. The project contains 27 scenes, including lobby and results scenes and individual level rooms. The recovered C# scripts and six translated UnityScript classes are bound by the serialized MonoScript identity from the bundle. Audio includes the original Ogg payloads, and `StreamingAssets/Quest` holds the original English configuration, trivia and title image. The original managed source export is in `legacy/recovered-source`. See [script recovery](SCRIPT_RECOVERY.md) and [audio recovery](AUDIO_RECOVERY.md).

Twelve ellipsoid particle emitters in the original bundle each had a renderer and animator. The modern adapter restores these on their original owning objects, using the original materials, size and life ranges, velocities and five color keys. The four character-selection fields point directly to the restored emitters in the lobby. Position sampling, random forces and tangent motion approximate legacy engine behavior. Visual timing and blending require a comparison in the running player. The serialized input records are in `manifests/recovery/legacy-particles.json`.

The local campaign service drives the original loading and result callbacks. Independent process checks cover all four character profiles, level progress, inventory, upgrades, unlocks, score, backup recovery and a subsequent load. See [local campaign storage and verification](LOCAL_CAMPAIGN.md).

The [asset recovery report](ASSET_RECOVERY.md) covers the original component fields and the reproducible scene conversion. The [shader report](SHADER_RECOVERY.md) covers 81 shader identities, the 20 shaders referenced by materials and the two transition effects. The cross-file and local reference audit counted 1,012,737 references. In 196 source components the script reference was already empty. Their original payloads are catalogued separately. In the actual Unity Editor, the first Windows compilation produced and loaded all three assemblies.

## Build from the repository

On Windows, use an activated Unity 6000.3.30f1 editor with Windows standalone build support. The exact editor installer digest and revision are in `manifests/recovery/editor.json`. Open the project by selecting the directory containing `Assets`, `Packages` and `ProjectSettings`. To build from the repository root, run:

```powershell
./tools/recovery/build_windows.ps1 -UnityEditor 'C:\path\to\6000.3.30f1\Editor\Unity.exe'
```

The command uses a new directory under `work` for each output and retains its batch log as `work/editor-build-*.log`. The build starts at the game's original preloader and fixes the initial window to 750 × 500. Distribute the complete generated directory together, including `QuestForR2D2.exe`, `QuestForR2D2_Data`, `UnityPlayer.dll` and the Mono runtime. The player runs without the editor.

## Build from the source ZIP

The earlier ver. 0.11 source ZIP underwent a fresh Unity 6000.3.30f1 build after importing all 16,505 assets. The 27 packed scenes and executable matched ver. 0.11 byte-for-byte. The ver. 0.14 source ZIP has 33,773 CRC- and SHA-verified files, and all 44 files changed since that earlier archive match the actual ver. 0.14 build inputs. [ver. 0.11 clean build](../evidence/2026-12-11/clean-source-zip/verified.json) · [ver. 0.14 source parity](../evidence/2026-12-11/player14/source-build-parity.json)

The [ver. 0.22 source ZIP](../evidence/2026-12-28/windows-022/source-archive.json) has 33,773 verified members. The ten updated scripts match the [imported build project](../evidence/2026-12-28/windows-022/parity.json).

Extract the archive into a writable directory. Its project root is the `QuestForR2D2` folder containing `Assets`, `Packages` and `ProjectSettings`. From the Git checkout, the same wrapper accepts an extracted project:

```powershell
./tools/recovery/build_windows.ps1 -ProjectPath 'C:\Projects\QuestForR2D2'
```

With just the extracted source and an activated Unity 6000.3.30f1 editor with Windows build support, the following PowerShell command calls the build method included in the ZIP. Replace the sample paths and choose a new output directory. The log parent directory must exist.

```powershell
$editor = "$env:ProgramFiles\Unity\Hub\Editor\6000.3.30f1\Editor\Unity.exe"
& $editor -batchmode -nographics -quit -projectPath 'C:\Projects\QuestForR2D2' -buildTarget Win64 -executeMethod QuestR2D2.EditorTools.QuestWindowsBuild.Build -questOutput 'C:\Projects\QuestForR2D2-ver-0.11' -logFile 'C:\Projects\QuestForR2D2-ver-0.11.log'
```

## Verify the player

The preceding ver. 0.10 GUI run on Intel Iris Xe reached Asajj's mission 2 loss screen and displayed a best score of 60 on the mission card after a full restart. A separate instrumented Windows test of ver. 0.11 drove Anakin's real mission 1 objective, advanced through the victory screen's Next action, reached the lobby grid and reloaded score 1,944 and the win flag in a second process. That test used a private profile and no rendered graphics. [Cold GUI read](../evidence/2026-12-11/stage2-player/build10-asajj-cold-read-60.png) · [ver. 0.11 diagnostic results and limits](../evidence/2026-12-11/stage2-player/player11-objective-save-reload/receipt.json)

1. Start the generated executable in windowed mode with external networking disconnected. Keep the existing Flashpoint installation available as the reference.
2. Select a character, open the lobby map and select an available ship. Check the briefing, press Start, and test movement, jumps, combat, camera, sound and UI. Compare a victory, the result screen, the lobby transition and entry into another mission with the recorded Flashpoint run.
3. Exit the player completely, preserve `Player.log` and a copy of `campaign.xml`, then relaunch offline. Check that the win, score, collectibles, bought upgrades and mission unlocks match. Preserve the second log before another launch rotates it.
4. Repeat for an opposing-side character. Check that the two characters retain their respective progress. Save the build log, player version and artifact digest with these observations.

The current campaign is in `Saves` beside the executable. The legacy path under LocalLow still holds Unity logs and may contain older campaign files. [Portable transfer guide](WINDOWS_020.md)
