# LEGO Star Wars: The Quest for R2-D2 — restoration

**Stage 1 accepted on 11 December 2026.** The installed Flashpoint game passed three independent cold starts, including one after rollback and reinstallation. The player then won mission 1 while disconnected, returned to the lobby and entered mission 2. The Unity log contains the victory, score, lobby load and second level start. [Acceptance evidence](evidence/2026-12-11/offline-acceptance/assessment.json)

**Windows Player 11 is available.** Extract the whole ZIP and start `QuestForR2D2.exe`. The Unity 6000.3.30f1 project contains all 27 original scenes, recovered scripts and local campaign persistence. On Intel Iris Xe, the ordinary player entered mission 1 as Anakin, used the built-in `WINNOW` to exercise victory and Next, returned to the grid and started mission 2. After closing the game and starting a new process, the map and mission card showed 1,933 points and the card showed a bronze award. The preceding Player 10 independently showed Asajj's score in the briefing after a full restart. [Download the Windows build](releases/windows/QuestForR2D2-Windows-x64.zip) · [Editable project](unity-project) · [Verification and remaining coverage](docs/STATUS.md)

Read `AGENTS.md`, `docs/STATUS.md` and `docs/SESSION_HANDOFF.md` before continuing. Original research is preserved under `evidence/original-handoff/`; statements there are historical observations or hypotheses, not current runtime verification.

The [Windows port](docs/MODERN_WINDOWS.md) targets Unity 6000.3.30f1. The recovered project includes the game's 27 scenes in build order, its editable gameplay scripts and a local campaign store. The original Flashpoint game and the modern project have separate acceptance records.

The baseline was reproduced on 2026-12-11 in Flashpoint 14.0.3. First-chance capture identified a native null read inside `dxilconv.dll` on the D3D9On12 graphics path during camera movement, before the mission briefing callback. Normal crash reporting pointed at Mono instead. On the tested Intel Iris Xe system, a dedicated browser host with an app-local x86 dgVoodoo D3D9 → D3D11 renderer avoids that failure. No system libraries, graphics driver, game bundle, backend responses or Unity runtime files are replaced. The ordinary game card uses the new host; all other game rows remain unchanged.

For installation, verification and rollback see [the per-game installer](tools/graphics/PERSISTENT_INSTALL.md). For current observed results and the active receipt see [STATUS](docs/STATUS.md) and [SESSION_HANDOFF](docs/SESSION_HANDOFF.md). Trace01 and trace02 are diagnostic variants, not the installed repair. The [manual offline test kit](tools/acceptance/README.md) records local evidence during a full playthrough.

## Original materials

The three supplied archives are preserved in `legacy/originals/` using Git LFS. Run `git lfs pull` after cloning. Their byte counts and SHA-256 values are recorded in `manifests/original-inputs.json`; the supplied research manifest is retained unchanged in `evidence/original-handoff/manifest.json`.

## Account and branch

Work is saved directly to `main` in the private repository `quiet-collectors/quest-r2d2`. Ordinary commits and pushes are authorized; force pushes are forbidden. This checkout uses saved Git Credential Manager credentials for `quiet-collectors`; see `docs/ENVIRONMENT_AUTH.md`.

## Stage 1 acceptance criteria

At least three independent cold starts must reach a controllable mission through character → lobby table → map → mission briefing → Start. Test both initially available missions and opposing-side characters where accessible, complete at least one mission and return to the lobby, and repeat without external internet. Confirm served bytes, loaded runtime and patch execution in each run, and reproduce the patch from clean originals. Disappearance of an HTTP 404 or one successful level load is insufficient.
