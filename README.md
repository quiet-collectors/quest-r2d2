# LEGO Star Wars: The Quest for R2-D2 — restoration

Status: investigation in progress. This repository does **not** yet contain a verified fix or a modern Windows build.

Stage 1 restores the original Unity Web Player game in Flashpoint. The reported failure occurs after clicking an available ship on the mission map, before the mission briefing and its Start button appear. Stage 2 begins only after Stage 1 is verified; it will recover an editable Unity project and a standalone Windows build with local saves.

Read `AGENTS.md`, `docs/STATUS.md` and `docs/SESSION_HANDOFF.md` before continuing. Original research is preserved under `evidence/original-handoff/`; statements there are historical observations or hypotheses, not current runtime verification.

## Original materials

The three supplied archives are preserved in `legacy/originals/` using Git LFS. Run `git lfs pull` after cloning. Their byte counts and SHA-256 values are recorded in `manifests/original-inputs.json`; the supplied research manifest is retained unchanged in `evidence/original-handoff/manifest.json`.

## Account and branch

Work is saved directly to `main` in the private repository `quiet-collectors/quest-r2d2`. Ordinary commits and pushes are authorized; force pushes are forbidden. This checkout uses saved Git Credential Manager credentials for `quiet-collectors`; see `docs/ENVIRONMENT_AUTH.md`.

## Required Stage 1 verification

At least three independent cold starts must reach a controllable mission through character → lobby table → map → mission briefing → Start. Test both initially available missions and opposing-side characters where accessible, complete at least one mission and return to the lobby, and repeat without external internet. Confirm served bytes, loaded runtime and patch execution in each run, and reproduce the patch from clean originals. Disappearance of an HTTP 404 or one successful level load is insufficient.
