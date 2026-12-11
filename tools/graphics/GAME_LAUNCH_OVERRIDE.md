# Game-specific launch row helper

`manage_game_launch.py` is the database part of the persistent host installer.
It does not install a browser, template, graphics wrapper or profile. Run it only
after the host installer verifies those files. No live database change was made
during its preparation.

The pinned game is `d66ca361-8381-2257-70e7-1157e1ef6bd2`. Its
`game.activeDataId` selects the local data row (158789 on the reference machine).
The helper verifies the full original row, allowing the local ID and checked pack
location and availability to vary. It refuses alternate active configurations.
For the already downloaded reference pack it changes two columns.

| Column | Original | Installed |
| --- | --- | --- |
| applicationPath | `FPSoftware\startUnity.bat` | `FPSoftware\FlashpointSecurePlayer.exe` |
| launchCommand prefix | `2.x` | `quest_r2d2_fixed` |

For a pack supplied by Setup, the helper verifies the local file hash and registers
`presentOnDisk=1` and the pack filename in `path` as needed. Its receipt preserves
the exact original values. The game uses the original files.maskofdestiny.com Launcher URL.

```powershell
python tools/graphics/manage_game_launch.py plan --flashpoint D:\Flashpoint --receipt work/persistent/db-receipt.json
python tools/graphics/manage_game_launch.py closed-check --flashpoint D:\Flashpoint --receipt work/persistent/db-receipt.json
python tools/graphics/manage_game_launch.py install --flashpoint D:\Flashpoint --receipt work/persistent/db-receipt.json
python tools/graphics/manage_game_launch.py check --flashpoint D:\Flashpoint --receipt work/persistent/db-receipt.json
python tools/graphics/manage_game_launch.py rollback --flashpoint D:\Flashpoint --receipt work/persistent/db-receipt.json
```

`plan` and `check` open SQLite read-only and do not write receipts. `closed-check`
does not open the database. Install and rollback refuse a running process whose
executable resides under Flashpoint, and an out-of-tree plugin-container using
Flashpoint's Unity3d2.x loader. An unreadable executable path for a likely
Flashpoint host also refuses the operation. Processes are never terminated.

The receipt is an exact-row backup, not a backup of the full Flashpoint database.
It is flushed before the SQLite transaction commits. A prepared receipt supports
recovery if the process stops between receipt creation and final status writing.
`BEGIN IMMEDIATE` and an exact-row precondition guard both updates. Rollback
requires the owned installed row to match in every field and restores only the
changed columns. It refuses to overwrite later user edits. Repeated install
or rollback is accepted only when the corresponding row already matches.

Validation on 2026-12-11: disposable SQLite fixture passed install, check,
idempotent install, modified-row rollback refusal, rollback, idempotent rollback,
exact original restoration and preservation of an unrelated row. Live read-only
plan confirmed the baseline; live process guard confirmed no Flashpoint processes
at 12:02:36 UTC. These checks do not prove a successful game launch.
