# Launch the normal game entry

For this installed Flashpoint 14.0.3 Infinity, use the entry's own shortcut URL:

```powershell
Start-Process -FilePath 'D:\Flashpoint\Launcher\Flashpoint.exe' -WorkingDirectory 'D:\Flashpoint\Launcher' -ArgumentList 'flashpoint://run/d66ca361-8381-2257-70e7-1157e1ef6bd2'
```

The URL identifies the ordinary game row. It does not specify a runtime,
game URL, browser, template or command override. Start with all Flashpoint and
game host processes closed when recording a cold test. Dispatch to an already
open Launcher is valid for normal play, but is not a cold test.

Verified by **read-only inspection** on 2026-12-11, without launching a game in
this inspection:

- Installed `Launcher/resources/app.asar` SHA-256
  `7ee9f5f36ce2ec0dc4b253ab25c7f39e217864895843c488dfe563db72ada0c9`;
  its `package.json` reports 14.0.3. Flashpoint root version is 14.0.3 Infinity.
- Windows `HKCR\flashpoint\shell\open\command` is
  `"D:\Flashpoint\Launcher\Flashpoint.exe" "%1"`. The protocol key has
  `URL Protocol`. No registration was changed.
- `build/main/index.js` parses a `flashpoint://` argument. `build/main/Main.js`
  also forwards a second Windows instance's `flashpoint://` argument to the
  running window. The renderer context menu builds `flashpoint://run/<uuid>`.
- In `build/window/index.bundle.js`, the `run` case fetches the selected game
  row, selects it and calls `onGameLaunch(game.id, null)`. In
  `build/back/responses.js` the launcher resolves the game and active data;
  `build/back/GameLauncher.js` uses `gameData.applicationPath` and
  `gameData.launchCommand` when active data exists. The database helper changes
  only those columns of the original active data row 158789 for this game.

In live cold runs C02 and C03 this command opened Flashpoint Home. Opening the
game's ordinary card and choosing Play (or double-clicking its tile) launched
the expected persistent host. Do this if Home is all that appears; there is no
need to paste the original game URL into a browser. The per-run evidence in
`evidence/2026-12-11/cold-c0{1,2,3}` records the mount, loaded modules and renderer.
The upstream [Flashpoint FAQ](https://flashpointarchive.org/faq) documents CLIFp
as an alternative for creating shortcuts; CLIFp is not needed for this installed
Launcher's native `run` handler.

## Retire the earlier diagnostic template

After the persistent host was verified in C01 and **all Flashpoint processes have
exited**, inspect and then archive the superseded T03 template:

```powershell
python tools/graphics/archive_t03_template.py plan
python tools/graphics/archive_t03_template.py archive
```

Only `quest_r2d2_graphics_host.config` is moved, after comparing its exact path
and SHA-256 with the T03 installation receipt and pinned hash. The same-volume
backup under `FPSoftware/QuestR2D2-backups/retired-t03-template-<UTC>/` retains
the original bytes and an archive receipt. `quest_r2d2_fixed.config`, the
persistent browser/profile and the Flashpoint game database are not modified.
Preparation checked `plan` only; read the actual archive receipt for execution.
