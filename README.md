# LEGO Star Wars: The Quest for R2-D2 — restoration

Status: the **installed Flashpoint graphics fix passed three independent cold starts**, including one after rollback and reinstallation from clean inputs. The original game opened the mission briefing and entered a controllable level with Anakin (mission 1) and Asajj (mission 2). A victory, the subsequent return to the lobby and play without an internet connection still need confirmation. No modern Windows build has been started.

Stage 1 restores the original Unity Web Player game in Flashpoint. The reported failure occurs after clicking an available ship on the mission map, before the mission briefing and its Start button appear. Stage 2 begins only after Stage 1 is verified; it will recover an editable Unity project and a standalone Windows build with local saves.

Read `AGENTS.md`, `docs/STATUS.md` and `docs/SESSION_HANDOFF.md` before continuing. Original research is preserved under `evidence/original-handoff/`; statements there are historical observations or hypotheses, not current runtime verification.

The baseline was reproduced on 2026-12-11 in Flashpoint 14.0.3. First-chance capture identified a native null read inside `dxilconv.dll` on the D3D9On12 graphics path during camera movement, before the mission briefing callback. Normal crash reporting pointed at Mono instead. On the tested Intel Iris Xe system, a dedicated browser host with an app-local x86 dgVoodoo D3D9 → D3D11 renderer avoids that failure. No system libraries, graphics driver, game bundle, backend responses or Unity runtime files are replaced. The ordinary game card uses the new host; all other game rows remain unchanged.

For installation, verification and rollback see [the per-game installer](tools/graphics/PERSISTENT_INSTALL.md). For current observed results and the active receipt see [STATUS](docs/STATUS.md) and [SESSION_HANDOFF](docs/SESSION_HANDOFF.md). Trace01 and trace02 are diagnostic variants, not the installed repair. The [manual offline test kit](tools/acceptance/README.md) records local evidence during a full playthrough.

## Original materials

The three supplied archives are preserved in `legacy/originals/` using Git LFS. Run `git lfs pull` after cloning. Their byte counts and SHA-256 values are recorded in `manifests/original-inputs.json`; the supplied research manifest is retained unchanged in `evidence/original-handoff/manifest.json`.

## Account and branch

Work is saved directly to `main` in the private repository `quiet-collectors/quest-r2d2`. Ordinary commits and pushes are authorized; force pushes are forbidden. This checkout uses saved Git Credential Manager credentials for `quiet-collectors`; see `docs/ENVIRONMENT_AUTH.md`.

## Required Stage 1 verification

At least three independent cold starts must reach a controllable mission through character → lobby table → map → mission briefing → Start. Test both initially available missions and opposing-side characters where accessible, complete at least one mission and return to the lobby, and repeat without external internet. Confirm served bytes, loaded runtime and patch execution in each run, and reproduce the patch from clean originals. Disappearance of an HTTP 404 or one successful level load is insufficient.
