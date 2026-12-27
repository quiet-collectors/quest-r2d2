# Building the Windows and Flashpoint installers

Both downloads use the same Windows Forms entry point in [Setup.cs](Setup.cs). The selected payload determines which controls appear. Each installer verifies its embedded ZIP before extraction. Players can use [the release page](https://github.com/quiet-collectors/quest-r2d2/releases/latest).

## Build on Windows x64

The distribution manifest's `build` field is the Windows version label. For a new release, point `WIN_MANIFEST` in the builder at its verified distribution and use the form `ver. 0.20` with the new build number. The builder derives the file version, title, first-install message and repeat-install message from that field. Use the same label in the README and release notes. Omit the space for the Git tag (`ver.0.20`), its release note filename and the two download URLs.

Use the repository with Git LFS content available, Python 3.13.7 and the Windows .NET Framework 4.8.1 compiler. Get the [official Python 3.13.7 Windows embeddable package (64-bit)](https://www.python.org/downloads/release/python-3137/) and save it under `work` in the repository. The build verifies SHA-256 `f6cca216a359be84797cabb54149ce5e062afb16cc7567eb7fc51cacb2d86b65` and includes its license in the Flashpoint payload.

Run from the repository root.

```powershell
git lfs pull
python tools/release/build_installers.py --python-zip work/python-3.13.7-embed-amd64.zip --output work/dist
```

The Windows payload is the [verified ver. 0.20 ZIP](../../evidence/2026-12-27/windows-020/distribution.json). Setup stages it beside the final folder and moves the complete directory into place. A second installation checks every expected file. A differing installation needs another parent folder. A new Windows install starts with an empty `Saves` folder. Existing saves and extra files must survive setup checks. Do not package a previously played folder.

Flashpoint Setup carries the original game ZIP, the pinned graphics files, the installation helpers and a temporary Python runtime. It uses the selected local copy of Flashpoint Navigator, SecurePlayer and Unity Web Player. The user's profile, local database and earlier installation receipts belong to that machine and stay outside the package. For browser and wrapper versions see [the installation guide](../../README.md#tested-versions).

## Check a build

```powershell
python tools/release/check_windows_install.py --setup work/dist/QuestForR2D2-Windows-Setup.exe --scratch work/setup-check --report work/setup-check.json
python tools/graphics/test_flashpoint_setup.py work/dist/QuestForR2D2-Flashpoint-Setup.exe --flashpoint D:\Flashpoint --workspace work/qa
```

Use a fresh scratch path and report filename. The Windows check runs Setup in a Unicode folder, matches every installed file against the manifest, verifies a repeat install and confirms that a different copy stays untouched. The Flashpoint test reads components from the supplied directory, builds isolated fixtures with synthetic databases and exercises install, repeat install, rollback and refusal of a custom launch command. Use a short writable workspace path on Windows.

The [ver. 0.20 notes](../../releases/ver.0.20.md) record the exact uploaded hashes. Compiling again can change executable hashes. Verify the resulting payload and refresh the receipt for each new release. Store installers as GitHub release assets, with build scripts, evidence and documentation on `main`.

The ver. 0.20 release reuses the verified Flashpoint installer. The [download check](../../evidence/2026-12-27/windows-020/downloads.json) covers both files. The [Windows setup check](../../evidence/2026-12-27/windows-020/windows-setup.json) covers first installation, repeat installation and preservation of a different copy.

## Flashpoint ownership and rollback

Setup records its state in `FPSoftware\QuestR2D2-install\setup.json` and stores per-run exact-row and host receipts below that directory. The active database ID comes from the game's UUID. Setup verifies the original metadata and launch command before registering a missing pack. Restore reverses the recorded fields, archives the browser and profile in `FPSoftware\QuestR2D2-backups` and moves a setup-supplied game pack into the corresponding receipt directory. A pre-existing pack remains in `Data\Games`.

Older installations with an external receipt use [their original command-line rollback](../graphics/PERSISTENT_INSTALL.md). The GUI refuses to take over a host without its own matching receipt.
