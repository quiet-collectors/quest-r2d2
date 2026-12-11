# Persistent launch for this game only

For the downloadable setup program, follow the [player guide](../../README.md#flashpoint-setup).
Use its **Restore** button for installations created there. The commands below
describe the earlier external-receipt workflow on a pre-downloaded installation.

This installs the tested graphics-path candidate; it does not by itself satisfy
the gameplay acceptance criteria. The real game card keeps its existing ID,
Data Pack, original Launcher URL and original GameZIP bytes.

The installer creates:

- `D:\Flashpoint\FPSoftware\QuestR2D2\Browser`: hash-verified copy of the
  installed FPNavigator binaries, with the pinned x86 D3D9 wrapper/config.
- `D:\Flashpoint\FPSoftware\QuestR2D2\Profile`: fresh task profile with the
  original proxy/cache defaults; no existing browser history/profile is copied.
- `D:\Flashpoint\FPSoftware\FlashpointSecurePlayerConfigs\quest_r2d2_fixed.config`:
  an absolute-path host command, original Unity 2.x plugin path and the same
  temporary registry selection as the original SecurePlayer template.

On the reference PC the row helper changes only `game_data.id=158789` for game
`d66ca361-8381-2257-70e7-1157e1ef6bd2`: `applicationPath` becomes
`FPSoftware\FlashpointSecurePlayer.exe`; `launchCommand` becomes
`quest_r2d2_fixed http://files.maskofdestiny.com/LEGO/gms/download/StarWars/QuestForR2-D2.zip/QuestForR2-D2/Launcher.html`.
It backs up the exact original row and uses a checked transaction. It refuses
different metadata, an active alternate game configuration, or unknown routes.
There are no global executable mappings and no changes to other game rows.

## Install and verify

On a clean copy of this exact Flashpoint version, close Flashpoint and all of its games first. Use a **new local receipt** for a new installation; the historical receipts committed in `evidence` describe the tested machine. The process guard also detects the earlier out-of-tree diagnostic Unity host. Run from this repository root:

```powershell
python .\tools\graphics\prepare_d3d11_candidate.py
python .\tools\graphics\manage_persistent_install.py --mode install --flashpoint-root 'D:\Flashpoint' --receipt '.\work\quest-install\installation.json'
python .\tools\graphics\manage_persistent_install.py --mode check --flashpoint-root 'D:\Flashpoint' --receipt '.\work\quest-install\installation.json'
```

The first command prepares two pinned files without network access. The install
verifies all 87 source-browser hashes, the original GameZIP, the three Unity
runtime files and SecurePlayer itself. Unknown existing host/template targets
are not overwritten. Repeating install with the same installed receipt checks
the existing installation. A partial failed installation is recorded for
inspection/rollback instead of silently overwritten.

New installations use `work/graphics/d3d11-game/dgVoodoo.conf` with the DirectX watermark disabled. Its SHA-256 is `eb9e1d9e5c94404e77fc789a899ede0d02320bbc8ccc1b4c38c25d94505a7a30`. The earlier watermarked configuration had SHA-256 `0475551fd3dea34ace41bf445e116241fba471ee27b0f703ab13bf4b97a1f617`. The checker reads the `Browser/dgVoodoo.conf` entry in `immutable_files`, accepts either pinned digest, and compares it with the installed file. Historical installations can still be checked and rolled back with their own receipts. A new install requires the current configuration.

The exact-row backup is mandatory. An optional full SQLite backup can be
requested with `--database-backup '.\work\flashpoint-before-install.sqlite'`;
this uses SQLite's backup API and refuses to overwrite an existing backup.
Do not put receipts/backups inside the owned host or its rollback archive.

Start Flashpoint normally and open the existing game card. Confirm the actual
host command and loaded modules with `tools/environment/collect_processes.ps1`
or the explicit acceptance collector. Check the original HTTP response hashes
and Unity URL. A successful disk/row check does not prove which runtime loaded.

Collect Unity logs **while the game is still open**. The legacy player can
delete normal-run temporary logs when the browser closes. Keep screenshots,
live module hashes, and acceptance outcomes before closing each run. Three
cold launches, both sides/initial missions, completion and lobby return, an
offline run, and clean reapplication remain the acceptance gates.

## Roll back without deleting user data

After closing Flashpoint and the game, use **the exact receipt of the active installation**. For the new installation in the example above:

```powershell
python .\tools\graphics\manage_persistent_install.py --mode rollback --flashpoint-root 'D:\Flashpoint' --receipt '.\work\quest-install\installation.json'
```

The helper first restores only the two launch columns when the current row
matches its recorded target. The installer then moves its own host/profile and
template into `FPSoftware\QuestR2D2-backups\<timestamp>`. Profiles, logs and any
user-added files are retained. The receipt records the archive path. Repeating
rollback is safe, including an interruption between the two file moves.
Changed/unowned task templates cause a refusal for inspection rather than an
overwrite. Rollback does not restore the entire database over later user work.

On the tested machine, the first persistent installation was rolled back and replayed from the pinned inputs. Its **active** receipt is `evidence/2026-12-11/persistent-reapply/installation.json`. The earlier `persistent-install/installation.json` is retired. The temporary `quest_r2d2_graphics_host` template from T03/T04 was separately archived after C01. The first dedicated browser profile and the original full database backup were retained.
