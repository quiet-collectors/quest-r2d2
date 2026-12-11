# Isolated D3D11 graphics candidate

Status at preparation: untested in the Web Player. The candidate is a controlled comparison following the captured graphics-path native exception, not an accepted fix. The game, managed tracing bundle, Info behavior and Unity 2.x runtime stay as recorded in the experiment.

The host preparation evidence records a byte-verified copy of Flashpoint Navigator under task `work/graphics-host/browser` and a separate task-only profile. The original Flashpoint browser folder is not the deployment target. `plugin-container.exe` in that copy hosts the 32-bit Web Player. Static inspection of the actual Web Player found bare `LoadLibraryA("d3d9.dll")` in its Direct3D device initialization, making an app-local wrapper a justified experiment. Actual selection still requires a running module trace.

The pinned [official dgVoodoo 2.87.6 package](https://github.com/dege-diosg/dgVoodoo2/releases/tag/2.87.6) is retained unchanged under `tools/graphics/vendor/`. Its SHA-256 matches GitHub's published release-asset digest and its ZIP CRC checks pass. Only the original `MS/x86/D3D9.dll` and a local config are installed. The config has exactly one change from the original: `[General] OutputAPI = d3d11_fl11_0`. The supported value is documented in the package's original config. There are no system DLL replacements, driver changes or global graphics settings.

The [author's documentation](https://dege.freeweb.hu/dgVoodoo2/ReadmeGeneral/) documents local DirectX wrapping, D3D9 support and D3D11 feature level 11.0 output. Its redistribution terms permit unmodified components with a specific game/mod and require the original ZIP when redistributing the standalone component; general-purpose launcher/framework bundling is excluded. This repository keeps the complete original ZIP and uses the wrapper only for the Quest for R2-D2 experiment.

## Prepare and install

Run from the repository root, after closing the isolated browser and its plugin process:

```powershell
python .\tools\graphics\prepare_d3d11_candidate.py
python .\tools\graphics\manage_d3d11_candidate.py --mode install `
  --host-manifest .\evidence\2026-12-11\graphics-host-preparation\host-manifest.json `
  --evidence-dir .\evidence\2026-12-11\d3d11-deploy
```

The manager derives the target from `browser_copy` in the host manifest, restricts it to the task's work directory, refuses reparse points, and verifies every original copied browser file. It rejects a shared/original browser target, unknown existing graphics files, changed candidate hashes and conflicting receipts. It creates only `D3D9.dll` and `dgVoodoo.conf` inside the isolated host, with a receipt recording ownership and hashes.

Expected wrapper SHA-256: `060cb161eb7a0c608a520185f0b334db325ad71d69016bc26060c9d5b9651f7d`.

Expected local config SHA-256: `0475551fd3dea34ace41bf445e116241fba471ee27b0f703ab13bf4b97a1f617`.

## Check and runtime comparison

```powershell
python .\tools\graphics\manage_d3d11_candidate.py --mode check `
  --host-manifest .\evidence\2026-12-11\graphics-host-preparation\host-manifest.json `
  --evidence-dir .\evidence\2026-12-11\d3d11-deploy
```

This verifies the files on disk and saves `files-check.json`. Launching remains under the main investigation's SecurePlayer template. Verify the executing host path, local D3D9 DLL hash, D3D11 driver path, expected Unity runtime and diagnostic marker. Repeat the same mission click and preserve first-chance native exception evidence and the last managed checkpoints. A watermark supports wrapper activation but is insufficient on its own. Opening the briefing once is not Stage 1 completion.

An isolated profile is another difference from the original host. Before attributing improvement specifically to D3D11, compare the same isolated host/profile once with the wrapper removed. Do not mix in a different runtime family, Info response, shader rewrite, forced resolution or driver update.

## Rollback

After closing the isolated browser:

```powershell
python .\tools\graphics\manage_d3d11_candidate.py --mode rollback `
  --host-manifest .\evidence\2026-12-11\graphics-host-preparation\host-manifest.json `
  --evidence-dir .\evidence\2026-12-11\d3d11-deploy
```

The script first verifies all owned targets. If either changed, rollback refuses. Matching files are moved to a dated backup in the evidence directory; the browser copy and profile remain. No recursive deletion occurs. To install again after a completed rollback, use a fresh evidence directory so each install/rollback cycle retains its own receipt.

More research context and upstream links are in `tools/graphics/README.md`. No supported Microsoft/Intel environment flag to disable D3D9On12 was established; `ForceD3D9On12=forceoff` belongs to DDrawCompat's implementation, not the Web Player or Windows environment.
