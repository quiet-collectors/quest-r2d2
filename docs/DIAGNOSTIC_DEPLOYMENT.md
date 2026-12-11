# Diagnostic override deployment

`tools/deploy-diagnostic.ps1` prepares an experiment, not a verified repair. It does not modify the source GameZIP, runtime DLLs, launcher database, browser profile or PlayerPrefs.

The inspected installation uses `D:\Flashpoint\Server\proxySettings.json` with `overridePaths: ["../Legacy/middleware_overrides/"]` and proxy port `22500`. The script resolves override paths relative to `Server`, confirms the intended override directory is configured and refuses reparse points. It does not silently enable or edit the server configuration. The subsequent HTTP check verifies actual serving, because disk configuration alone does not establish the running server's state.

## Install after inspection

Prepare the instrumented UnityWeb bundle and its SHA-256 first. Use a fresh tag for each distinct bundle. Fully close the game and its browser before installing; restart the associated Flashpoint server/environment before the next test. The script does not stop processes for you.

```powershell
& .\tools\deploy-diagnostic.ps1 -Mode Install `
  -BundlePath '.\work\build\quest-r2d2-trace01.unity3d' `
  -ExpectedSha256 '<64 hexadecimal characters from the build manifest>' `
  -Tag trace01 -FlashpointRoot 'D:\Flashpoint'
```

Add `-WhatIf` for a preflight preview without installation. `-EvidenceDir` can select an explicit evidence directory; the default is the repository's ignored `work\deploy\<tag>`. Files created there include `receipt.json`, `Launcher.original.html` and `Launcher.expected.html`.

Install checks the active source GameZIP SHA-256 against `a1e36ee241918a9fd69095d0dedfc250e2d06377ef00cb21973372e79146e0d6`, reads and verifies the original Launcher directly from that ZIP, and changes only its two occurrences of the bundle filename. All launch parameters, including `be=Info`, remain unchanged. The two deployed files are:

```text
Legacy/middleware_overrides/files.maskofdestiny.com/LEGO/gms/download/StarWars/QuestForR2-D2.zip/QuestForR2-D2/Launcher.html
Legacy/middleware_overrides/files.maskofdestiny.com/LEGO/gms/download/StarWars/QuestForR2-D2.zip/QuestForR2-D2/quest-r2d2-<tag>.unity3d
```

An existing different Launcher or bundle causes refusal before writing either target. An identical existing file is recorded as pre-existing and is not owned by the new receipt. Repeating an installed receipt is allowed only when its files and hashes still match. A rolled-back or failed tag cannot be reused for a different build; inspect the receipt or choose a new tag.

## Verify the bytes actually served

After relaunching the fixed Flashpoint environment:

```powershell
& .\tools\deploy-diagnostic.ps1 -Mode Check -Tag trace01 `
  -FlashpointRoot 'D:\Flashpoint'
```

The check uses an explicit HTTP loopback proxy, defaulting to `127.0.0.1:<proxyPort>` from the configuration. It requests the original Launcher URL and the unique bundle URL with the original query parameters. Redirects are disabled. HTTP status, headers, body length, body SHA-256 and the body itself are saved under `work\deploy\<tag>\http-<UTC timestamp>\`. Both responses must be HTTP 200 with the receipt's hashes. An optional `-ProxyUrl` must remain a loopback HTTP address.

This verifies the proxy's responses only. It does not prove that Unity has executed the diagnostic assembly. Confirm the unique diagnostic marker in a new Unity log, the expected loaded runtime modules, and the same character → table → map → ship route. Preserve the last markers and Windows error timestamp. Do not clear the user's browser profile or saves to make the test pass.

## Roll back only this experiment

Close the game/browser, then:

```powershell
& .\tools\deploy-diagnostic.ps1 -Mode Rollback -Tag trace01 `
  -FlashpointRoot 'D:\Flashpoint'
```

Rollback checks every owned target before moving anything. A changed target makes it refuse. Hash-matching files created by the receipt are moved into `work\deploy\<tag>\rollback-<UTC timestamp>\`; pre-existing identical files are left untouched. There is no recursive deletion. Restart the game/server environment and verify the original Launcher and bundle responses again. Retain the receipt and backup as evidence.

When a non-default `-EvidenceDir` or `-ReceiptPath` was used for installation, pass the same values for Check/Rollback. The receipt must be inside EvidenceDir and must match the requested tag and Flashpoint root.

## Verification scope

Fixture checks passed on 2026-12-11 in a separate filesystem tree under repository `work/`: first install, repeated matching install, exact preservation of Launcher except its two filenames, refusal to overwrite an unknown Launcher, refusal to roll back a modified owned Launcher, and successful rollback with both backup hashes verified. An independent loopback proxy fixture also confirmed both absolute request URLs (including the original bundle query), HTTP 200 checks, response hashes and evidence output.

The HTTP fixture was run using PowerShell 7 (`pwsh`). A first attempt to start it using Windows PowerShell 5.1 was blocked by that host's execution policy before the script ran; no policy was changed. Such fixture tests validate deployment safeguards; they do not count as a Flashpoint runtime test or a game fix.
