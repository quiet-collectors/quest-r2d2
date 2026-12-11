# Repository access — 2026-12-11

The private repository `quiet-collectors/quest-r2d2` was empty at inspection: default branch `main`, branches `[]`, size `0`, push permission available. No existing history or user changes were replaced.

Two saved access paths were checked once:

- Connected GitHub tool returned login `quiet-collectors`, numeric ID `263242762`. The connector supports repository reads and text changes, but does not provide the Git LFS binary transfer required here.
- Git 2.51.0.windows.1 uses the existing `manager` credential helper (Git Credential Manager). `gh` was not on PATH. `GH_TOKEN` and `GITHUB_TOKEN` were absent. With interactive login disabled, GCM retrieved the already saved `quiet-collectors` credential; an HTTPS `/user` call using that credential solely in process memory returned the same login and ID.

Windows credential enumeration failed inside the restricted sandbox with access denied. The authorized command outside that sandbox succeeded. This was an execution-permission limitation, not missing credentials. No login, new key or account-selection window was needed.

## Checkout-local configuration

```text
origin = https://quiet-collectors@github.com/quiet-collectors/quest-r2d2.git
credential.https://github.com.username = quiet-collectors
user.name = quiet-collectors
user.email = 263242762+quiet-collectors@users.noreply.github.com
```

No separate push URL is configured. The author identity is explicitly separate from the verified access identity. Global Git settings, other projects and saved accounts were not changed. `credential.useHttpPath` was not added, and `gh auth setup-git` was not run.

For unattended Git commands in this task, use process-local PowerShell environment settings:

```powershell
$env:GCM_INTERACTIVE = 'Never'
$env:GIT_TERMINAL_PROMPT = '0'
git fetch origin
git push origin main
```

If the sandbox blocks access to GCM again, repeat the authorized command with the normal Windows user credential store available; do not start a new login. Never print `git credential fill` output. The initial identity check captured it in memory, used it for `/user`, then cleared the references.

## Large files

Git LFS 3.7.0 is installed. `git lfs install --local` installed hooks for this checkout, and `.gitattributes` selects all `legacy/originals/*.zip` before their first `git add`. `UnityWebPlayer.zip` is 126,216,435 bytes, above GitHub's ordinary Git limit.

The publication record will state whether all LFS objects were uploaded and verified in a fresh clone. A local LFS object or pointer alone does not prove remote availability.
