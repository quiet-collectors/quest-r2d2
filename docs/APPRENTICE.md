# APPRENTICE in Windows ver. 0.21

The Windows game now awards **APPRENTICE** for winning **mission 1** with a character. Mission 2 can be played first and does not trigger this award. When you load a previous campaign the game reads your wins and displays the eligible rank automatically. A higher rank still takes priority.

## Milestones

| Mission won | English title |
| --- | --- |
| No qualifying win | INITIATE |
| 1 | APPRENTICE |
| 3 | KNIGHT |
| 5 | COMMANDER |
| 7 | GENERAL |
| 9 | MASTER |
| 13 | GRAND MASTER |

The game checks the highest qualifying mission number first. Gold medals still determine the separate GIFTED, TALENTED or EXPERIENCED prefix. This release keeps the original art and text.

## What changed

The [original rank method](../legacy/recovered-source/CSharp/CharacterProgress.cs#L396-L423) checks mission 5 twice. The first check returns COMMANDER. The second check, for the internal string key `WARRIOR` displayed as APPRENTICE, can never succeed. The [Windows method](../unity-project/Assets/Recovered/Scripts/CSharp/CharacterProgress.cs#L396-L423) changes only that second condition to mission 1. This threshold was chosen for the Windows port. The original developers' intended threshold is unknown.

The [source comparison](../evidence/2026-12-27/windows-021/source-build-parity.json) checks the one changed game script against the project used for the build. The [generator](../tools/recovery/scripts/port_scripts.py) checks the exact branch before applying the change. The original Web Player game and Flashpoint installer remain unchanged.

## Checks

- [Three game libraries](../evidence/2026-12-27/windows-021/ranks.json). A desktop CLR test calls the actual rank method and unlock rules with the original string table. It checks 32,768 win combinations per character, 131,072 per library. Each library has 92 states reachable under the standard mission rules. Original 1.7.3c and Windows ver. 0.20 give zero APPRENTICE results. Windows ver. 0.21 gives three reachable results per hero, twelve in all. They correspond to wins in mission 1 alone, missions 1 and 2, or missions 1, 2 and 4. Higher titles match across every case.
- [Mission 1](../evidence/2026-12-27/windows-021/mission1.json) and [installed repeat](../evidence/2026-12-27/windows-021/mission1-installed.json). A private player starts at INITIATE, completes the objective, triggers the exit, checks the visible promotion panel and its assigned badge, and returns to the map with Next. A new process reloads APPRENTICE with the same winning score. The two scores survive a restart at 1,944 and 855 respectively. The installed test simulates a finish after 20 minutes and checks that the time bonus stays at zero.
- [Existing campaign](../evidence/2026-12-27/windows-021/profile-update.json). A private two-win snapshot loads with the original scores of 12,324 and 12,878. The GIFTED APPRENTICE label and badge are checked before entering mission 3, then checked again after the test game is copied to another folder. The test checks the original and backup XML files for changes and uses two isolated product identities on the same PC.
- [Opening sequence](../evidence/2026-12-27/windows-021/splash.json). Both the normal and skipped introductions reach the lobby in Direct3D 11. The artwork starts hidden in both runs.

These are automated checks. The mission drivers run instrumented copies. The rank comparison uses the original and released game assemblies directly. No full manual campaign is claimed.

## Reproduction

Use [matching Windows builds](MODERN_WINDOWS.md) and fresh scratch directories. Provide a separate copy of an earlier two-win Anakin profile for the last command and keep that file outside Git.

```powershell
$probe = 'tools/recovery/player-probe'
$player = 'work/build-021/QuestForR2D2.exe'
$common = @('--player', $player, '--project', '../player-import-data', '--editor', '../unity-editor/unpacked/Editor/Unity.exe')
$run = [guid]::NewGuid().ToString('N')
python -B "$probe/test_ranks.py" --previous work/build-020/QuestForR2D2.exe --current $player --scratch "work/$run-ranks"
python -B "$probe/test_splash.py" @common --scratch "work/$run-splash"
python -B "$probe/test_campaign.py" @common --verify-rank --scratch "work/$run-win"
python -B "$probe/test_profile_update.py" @common --verify-rank --snapshot ../profile-update-player14/seed-copy.xml --scratch "work/$run-move"
```

Repeat the campaign check with the installed executable and `--overtime`. The [installer verification](../evidence/2026-12-27/windows-021/downloaded-setup.json) covers repeat installation and preserving existing portable progress. See the [save transfer instructions](WINDOWS_020.md) for upgrading.
