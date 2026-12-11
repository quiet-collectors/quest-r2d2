# Local campaign for the Windows port

In the normal Player 11 GUI, Anakin won mission 1 using the game's own `WINNOW`, returned to the map with Next and started mission 2. The campaign XML records `charPrg id="1"`, `lvl id="0"`, `won="1"`, `scr="1933"`. Asajj's separate character slot retained score 60. The first saved XML SHA-256 is `f86dfe9aeca40a70ed5d52ce184bd1299321058133ed24d96e3a280b31543f13`. [GUI victory result](../evidence/2026-12-11/stage2-player/build11-anakin-win-result.png) · [Saved campaign](../evidence/2026-12-11/stage2-player/build11-ui-test-campaign.xml)

The unmodified Player 10 release executable saved Asajj's mission 2 score and read it again after process exit. The first run showed four collected crystals on the HUD, followed by Mission Failed and score 60 after the built-in `LOSENOW` command. The new process displayed “YOUR BEST SCORE 60” on her mission card. The captured XML contains `charPrg id="2"` / `lvl id="1"` with `won="0" scr="60" bt="0" ic="2" ek="0"`. Both snapshots had SHA-256 `5599b1547b07a8025a45cca4ae6935ac8b0ec47486693ef1376799d2a82ad5af`. [GUI result](../evidence/2026-12-11/stage2-player/build10-asajj-result-60.png) · [Score after relaunch](../evidence/2026-12-11/stage2-player/build10-asajj-cold-read-60.png) · [Saved campaign](../evidence/2026-12-11/stage2-player/build10-asajj-test-campaign.xml)

An isolated two-process Player 11 test exercised the other result path. The diagnostic driver reached the original mission 1 objective, the victory screen showed 1,944 for Anakin, and Next returned to the grid in the lobby. A fresh process read the win flag and score 1,944. Both exited with code 0 and produced identical profile bytes. The driver supplied its own inputs and ran on Unity's Null graphics device. [Test scope and observations](../evidence/2026-12-11/stage2-player/player11-objective-save-reload/receipt.json) · [Winning campaign XML](../evidence/2026-12-11/stage2-player/player11-objective-save-reload/campaign.xml)

The port sends the original menu callbacks through a local service in place of the historical LEGO endpoint. The recovered game still owns the win calculation, unlock rules, upgrade costs and profile XML. The Flashpoint reference installation uses its original game code.

The service loads and saves `campaign.xml` under Unity's `Application.persistentDataPath`. The Windows build script sets the company to `Quest R2D2 Restoration` and product to `The Quest for R2-D2`, giving the usual location `%USERPROFILE%\AppData\LocalLow\Quest R2D2 Restoration\The Quest for R2-D2\`. The Windows player still needs a real save/load playtest to confirm the path it uses. The XML retains four characters, their upgrades and unspent bricks, and each character's fifteen mission records. The game records wins, best score, collected brick, item count and enemies defeated. A new campaign uses the default skills and unlocks from the recovered `PlayerSession.Clear()`.

The file's root is `playerPrg` with `schemaVersion="1"`. Loading also accepts the game's complete unversioned XML. To export, close the player and copy `campaign.xml`. To import, close the player, keep a copy of the existing campaign directory, and put the exported file in that directory as `campaign.xml`. The local score list aggregates the saved campaign's best scores. The light and dark sides of the personal map use the saved scores of completed missions for each side.

Saving writes a temporary file in the same directory, flushes it and replaces the previous file. The previous valid generation becomes `campaign.xml.bak`. If the main file is damaged, loading tries that backup. The next write retains the damaged bytes separately and preserves the valid backup. When both files are invalid or the schema is unsupported, saving reports a failure and preserves the files.

Two reproducible checks from the repository root use Windows, Python, .NET Framework 4.x and the installed .NET SDK.

```powershell
python tools/recovery/profile-tests/run.py
python tools/recovery/offline/test_dispatch.py
```

The first test runs the original game assembly in six separate processes. It checks all 60 level slots, upgrades, mission unlocking, backup repair and refusal to overwrite two damaged profiles. The second test compiles the recovered `BackEnd` and `Grid` with the port's local service, drives its update callback, saves a simulated victory and starts a new process. It checks the stored win and score, personal grid totals, scoreboard slots and cancellation. These checks use a test Unity interface for frame timing, logging and paths. The end-to-end Windows verification requires a victory in the standalone player, full exit and a disconnected relaunch with the same progress.
