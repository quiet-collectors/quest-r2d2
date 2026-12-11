# Quest for R2-D2 scoped graphics experiment

Status: graphics-path candidate with positive runtime observations; see STATUS for outstanding acceptance tests. Preparation tools leave Flashpoint unchanged. `manage_persistent_install.py` explicitly installs a separate QuestR2D2 host/template and changes only the selected game's two launch fields. It does not replace Windows DLLs, drivers, or the shared browser/Unity runtime. At launch, SecurePlayer performs the same temporary Unity registry selection as the original template.

The diagnostic investigation reported a first-chance access violation in `dxilconv.dll` while using D3D9On12. The experiment changes the graphics implementation used by the same legacy Web Player; it must keep the game bytes, Info behavior, character and mission route fixed. See the current STATUS and experiment log for runtime evidence.

## Verified upstream package and offline preparation

The original unmodified [dgVoodoo 2.87.6 release](https://github.com/dege-diosg/dgVoodoo2/releases/tag/2.87.6) is archived in `vendor/dgVoodoo2_87_6.zip`. The release asset is 9,244,362 bytes. Its SHA-256 matches GitHub's published asset digest: `9afa493396feec7108f42a2d97661eef96bbaac5addf0dfb5cfbc3001cd76a0a`. ZIP CRC and all member hashes were checked; see the adjacent manifest. The author's website indexed a later 2.87.7 release at inspection, while the official GitHub release list exposed 2.87.6. This candidate deliberately pins the verified 2.87.6 asset.

Prepare without network or installation:

```powershell
python .\tools\graphics\prepare_d3d11_candidate.py
```

Fresh game installations read two prepared files from `work/graphics/d3d11-game/`.

- `D3D9.dll`, the original `MS/x86/D3D9.dll`, PE machine `0x014c`, 482,816 bytes, SHA-256 `060cb161eb7a0c608a520185f0b334db325ad71d69016bc26060c9d5b9651f7d`.
- `dgVoodoo.conf` selects `[General] OutputAPI = d3d11_fl11_0` and `[DirectX] dgVoodooWatermark = false`. Its 21,964 bytes have SHA-256 `eb9e1d9e5c94404e77fc789a899ede0d02320bbc8ccc1b4c38c25d94505a7a30`.

The original package lists `d3d11_fl11_0` as a supported value. The diagnostic T03/T04 host and initial persistent installation used the same output API with the vendor's visible watermark. To reproduce that earlier configuration, pass `--diagnostic-watermark` to the preparation script. It writes `work/graphics/d3d11-candidate/` and checks configuration SHA-256 `0475551fd3dea34ace41bf445e116241fba471ee27b0f703ab13bf4b97a1f617`. Persistent installation checks use the exact configuration hash in the installation receipt and recognize both pinned versions.

The preparation script checks archive/member hashes and refuses to replace an unknown existing output. It does not choose a host directory or install either output. This is intentionally a specific Quest for R2-D2 experiment, not a general wrapper bundled into Flashpoint.

## Installation boundary and verification

For persistent game-specific install/check/rollback commands and their exact scope, see [PERSISTENT_INSTALL.md](PERSISTENT_INSTALL.md). The installer requires Flashpoint and related game hosts closed, verifies all input hashes, and refuses unknown existing targets. Rollback restores the two launch fields and archives the task host/profile without deleting data.

The actual 2.x `webplayer_win.dll` device initialization was statically observed to call `LoadLibraryA("d3d9.dll")` then resolve `Direct3DCreate9`. This supports testing an application-local x86 wrapper, but actual loaded-module paths must establish that it was selected. In NPAPI the relevant host is `plugin-container.exe`; the standalone Flashpoint launcher is not the renderer.

Use the isolated game-specific host directory prepared by the main investigation, with the local DLL and configuration together. The author's documentation specifies config lookup from the wrapper directory before executable/global locations. Keep the same game and runtime bytes and test the same route. Confirm the local wrapper path/hash and a D3D11 path in the process modules, preserve the native exception trace, and record the managed checkpoint sequence. A watermark is supporting evidence, not a replacement for module verification. Compare once against the unchanged baseline and retain a hash-guarded rollback. Do not copy wrappers into Windows system directories.

## Research findings and primary sources

No public, supported process environment variable for forcing native D3D9 in the installed Windows/Intel stack was established. Microsoft's documented mechanism is the application API `Direct3DCreate9On12(Ex)` with `D3D9ON12_ARGS.Enable9On12`; this is not a switch accepted by a 2009 Web Player. [Microsoft specification](https://microsoft.github.io/DirectX-Specs/d3d/TranslationLayerResourceInterop.html), [Microsoft implementation overview](https://github.com/microsoft/D3D9On12).

`ForceD3D9On12=forceoff` exists in DDrawCompat's own configuration, not as a system environment variable. Its implementation hooks the adapter query and, on a missing DX9 UMD, tries `igd9trinity32.dll` beside the DX12 driver. It is not a verified direct substitution for this native D3D9 NPAPI application. [Setting definition](https://github.com/narzoul/DDrawCompat/blob/master/DDrawCompat/Config/Settings/ForceD3D9On12.h), [implementation](https://github.com/narzoul/DDrawCompat/blob/master/DDrawCompat/D3dDdi/KernelModeThunks.cpp).

dgVoodoo's author documents Windows D3D9 support, local DirectX installation, D3D11 feature level 11.0 output and WARP as a separate alternative. The selected candidate uses D3D11 hardware output only; WARP would be a separate experiment. [Author's manual](https://dege.freeweb.hu/dgVoodoo2/ReadmeGeneral/).

DXVK remains another candidate, but its own Windows page says Windows use is not officially supported and describes limited Intel Windows driver testing. It also warns that application-specific absolute DLL loading can bypass a local wrapper. This is why the first selected alternative here is dgVoodoo's explicit D3D11 path. [DXVK Windows documentation](https://github.com/doitsujin/dxvk/wiki/Windows).

## Redistribution

The author's manual permits unmodified individual components with a specific game/mod and requires the complete unmodified ZIP when redistributing dgVoodoo as a standalone component. It does not permit bundling into general-purpose launchers/frameworks for multiple applications. Preserve the original ZIP and attribution, keep this use game-specific, and do not distribute a modified dgVoodoo DLL. The changed configuration is separately identified by its hash. [Author's redistribution terms](https://dege.freeweb.hu/dgVoodoo2/ReadmeGeneral/#redistribution).
