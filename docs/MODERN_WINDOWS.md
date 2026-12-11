# Standalone Windows project

The original Flashpoint game passed the Stage 1 acceptance run. The standalone port targets the Unity 6000.3.30f1 Windows x64 editor and the built-in render pipeline on Direct3D 11. Use the Flashpoint game for side-by-side comparison at character selection, the lobby table, mission briefing, first mission, victory screen and return to the lobby.

## What comes from the game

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

## Verify the player

1. Start the generated executable in windowed mode with external networking disconnected. Keep the existing Flashpoint installation available as the reference.
2. Select a character, open the lobby map and select an available ship. Check the briefing, press Start, and test movement, jumps, combat, camera, sound and UI. Compare a victory, the result screen, the lobby transition and entry into another mission with the recorded Flashpoint run.
3. Exit the player completely, preserve `Player.log` and a copy of `campaign.xml`, then relaunch offline. Check that the win, score, collectibles, bought upgrades and mission unlocks match. Preserve the second log before another launch rotates it.
4. Repeat for an opposing-side character. Check that the two characters retain their respective progress. Save the build log, player version and artifact digest with these observations.

The Windows folder for the build's product settings is normally `%USERPROFILE%\AppData\LocalLow\Quest R2D2 Restoration\The Quest for R2-D2\`. The build and player checks above are separate from the reference game acceptance.
