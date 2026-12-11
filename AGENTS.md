# Project instructions

User request: restore the original LEGO Star Wars: The Quest for R2-D2, preserving its game content and behavior.

- Read `docs/STATUS.md` and `docs/SESSION_HANDOFF.md` first. Continue from recorded results.
- Work on Stage 1 (Flashpoint stability) until its runtime acceptance criteria pass. Do not substitute a modern port for an unfinished diagnosis.
- The ship click opens the mission briefing. Room loading begins only after Start. `Info` is the encoded XML backend endpoint; its 404 is not a proven cause of the gray screen.
- Label evidence as observation, inference, hypothesis, candidate patch or verified in game. Supplied IL and response examples are static research, not a verified repair.
- Preserve original archives and user data. Change one substantial factor per experiment. Record dates, steps, hashes, served HTTP bodies, active ZIP/mount, cache behavior, loaded runtime paths and game logs.
- Never claim success from menu display, successful compilation, missing errors or a single level load. Stage 1 requires three cold starts, both initially available missions/opposing-side characters where accessible, one completed mission and return to lobby, an offline run, and reproducible application to clean originals.
- Repository: `https://github.com/quiet-collectors/quest-r2d2`, branch `main`. User authorizes normal commits and direct pushes. Do not force push or discard existing changes. Verify the remote commit after each meaningful checkpoint.
- Saved local HTTPS authorization is GCM for `quiet-collectors`, verified via GitHub `/user` as ID `263242762`. Preserve the username in this checkout's remote and local credential setting. Do not change global credential helpers or run a fresh login. Use process-local `GCM_INTERACTIVE=Never` and `GIT_TERMINAL_PROMPT=0` when unattended; GCM may require execution outside the restricted sandbox to access Windows credentials.
- Do not print tokens or store them in files, remotes or Git config. Git author names and PATH do not select access accounts.
- Git LFS is configured locally. Keep supplied archives under `legacy/originals/` and obey `.gitattributes`; verify upload and a fresh clone before saying binary materials are saved remotely.
- Keep tools, candidate patches, manifests, useful logs and failed experiments. Exclude credentials, browser profiles, caches, Unity Library/Temp and unrelated personal data.
- Maintain `docs/STATUS.md` and `docs/SESSION_HANDOFF.md` at checkpoints. Record tested facts, unresolved hypotheses, negative results, exact commands and next experiment.
- User speaks Russian and prefers informal «ты» and they/them (они/их). Avoid gendered past tense when addressing them.
