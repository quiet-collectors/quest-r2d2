# Portable Windows saves in ver. 0.20

## Where progress lives

The Windows player uses `QuestForR2D2/Saves/campaign.xml` beside the executable. The game resolves the path from the Unity data directory even when launched through a shortcut or from another working directory. All four characters share this file. The previous valid generation is `campaign.xml.bak`. The XML format is unchanged. Windows logs and settings can still live outside the game directory.

**Move to another PC.** Close the game and copy the full `QuestForR2D2` folder to a writable location. Select the same character to check completed missions. Keep the old folder until you have verified your progress. To transfer just the campaign, back up the destination first, then supply your own complete Saves folder before first launch. Avoid mixing files from different campaigns. There is no automatic merge, network sync or account requirement. Only share a copy containing Saves if you intend to share your progress.

**From ver. 0.19 or earlier.** Close the old game. On the original PC, start the new installation as the Windows user who played the older version. On first use without a portable campaign, the game imports valid XML generations from the [legacy LocalLow directory](LOCAL_CAMPAIGN.md). The originals stay there. Launching an older version later edits its own copy. If moving directly to a new PC, copy the old XML pair to the new Saves folder before the first launch.

**From another portable installation.** Use a new installation directory. Copy the previous Saves folder beside the new executable before opening it. A portable campaign always takes precedence, including a recoverable backup. Two folders maintain independent histories. Users sharing a writable installation also share progress.

## Failure behavior

[SceneMasterFG](../unity-project/Assets/Recovered/Scripts/CSharp/SceneMasterFG.cs) starts a session before initialization. [LegoBackEnd](../unity-project/Assets/Recovered/Scripts/CSharp/LegoBackEnd.cs) uses the same directory throughout. The [store](../unity-project/Assets/Quest/Persistence/CampaignProfileStore.cs) validates files, checks write access, locks the session and imports via a flushed temporary file and a non-overwriting rename. It copies a valid primary first. With a damaged primary and a valid older backup, only the backup is imported. If both portable generations are unusable, the game stops before initialization. It never replaces them with another PC's progress. Unsupported schemas are refused.

If startup is blocked, close any running copies, keep a backup of all existing files, check write access and retry in a writable folder. Restore a known good copy into a separate installation if needed. Do not delete lock files to bypass an active session. The operating system releases the handle when a process exits.

## What was verified

- [25 file-system cases](../evidence/2026-12-27/windows-020/storage.json) and [six serialization processes](../evidence/2026-12-27/windows-020/roundtrip.json) cover absent, damaged, conflicting, locked, read-only and unsupported data, backup repair and subsequent writes.
- [Migration and relocation](../evidence/2026-12-27/windows-020/profile-update.json) and [the installed repeat](../evidence/2026-12-27/windows-020/move-installed.json) use a private copy of a two-win snapshot with scores of 12,324 and 12,878. The game starts from a different working directory, imports both generations, enters mission 3, then runs again after copying the entire folder into a Unicode path with another private identity and conflicting legacy progress.
- [Session ownership](../evidence/2026-12-27/windows-020/session-lock.json) covers simultaneous independent folders, duplicate launches in both and reopening after normal and forced shutdown. [Release DLL checks](../evidence/2026-12-27/windows-020/portable-release.json) include an obstructed saves path, damaged saves and backup selection. Successful startup processes in that test are stopped after acquiring the campaign.
- [First mission](../evidence/2026-12-27/windows-020/mission1-save-reload.json), [installed repeat](../evidence/2026-12-27/windows-020/win-installed.json) and [overtime](../evidence/2026-12-27/windows-020/overtime.json) exercise the actual win, Next and a new process reading the same XML. [Map checks](../evidence/2026-12-27/windows-020/local-map.json) cover the mission counter and Help.
- [Setup downloaded from GitHub](../evidence/2026-12-27/windows-020/downloaded-setup.json) verifies the payload, repeat installation with progress and preservation of a different installation. [Distribution manifest](../evidence/2026-12-27/windows-020/distribution.json) lists 218 files and no personal progress.

These are automated Windows tests. Profile isolation simulates a second computer under the same Windows login. No physical second PC, removable drive or complete manual campaign was tested.

## Reproduce

Build the [matching Windows project](MODERN_WINDOWS.md) first. Use a disposable directory for each run. The update test needs a private copy of a two-win profile. Keep that input outside Git. The other tests supply their own fixtures.

```powershell
$run = [guid]::NewGuid().ToString('N')
$player = 'work/build-020/QuestForR2D2.exe'
$probes = 'tools/recovery/player-probe'
$common = @('--player', $player, '--project', '../player-import-data', '--editor', '../unity-editor/unpacked/Editor/Unity.exe')
python -B tools/recovery/profile-tests/test_portable.py --scratch "work/$run-store"
python -B "$probes/test_portable_release.py" --player $player --scratch "work/$run-start"
python -B "$probes/test_profile_update.py" @common --snapshot ../profile-update-player14/seed-copy.xml --scratch "work/$run-move"
python -B "$probes/test_session_lock.py" @common --scratch "work/$run-lock"
python -B "$probes/test_campaign.py" @common --verify-next --scratch "work/$run-win"
```

The game probes use disposable product names. Only the startup check runs entirely with the shipping game DLL. Gameplay probes add diagnostics to private copies. See the [project comparison](../evidence/2026-12-27/windows-020/source-build-parity.json) and [download checks](../evidence/2026-12-27/windows-020/downloads.json).
