# Workspace-local Unity Editor payload

The project targets Unity 6000.3.30f1 for Windows x64, revision `2fdaaa454674`. The signed offline installer and its verification values are recorded in `manifests/recovery/editor.json`. A regular installation of that version is suitable for the build.

The recovery session independently extracted the same official files into its workspace. This helper reads the local installer using Python 3.11 or later. It checks the SHA-256 of both the installer and the vendored reader, interprets the installer's output path instructions and writes the `Editor/` payload into a fresh directory. It produces a path, length and SHA-256 receipt alongside `Editor/`. The licensed Unity Editor uses its normal licensing client when launched.

```powershell
python tools/recovery/editor/unpack_editor.py <UnitySetup64-6000.3.30f1.exe> <fresh-directory>
```

Add `--managed-only` for the 296 original files under `Editor/Data/Managed/`. The complete installer contains 50,269 distinct Editor files after resolving the saved output-directory variable in recursive file records. The Unity release uses a solid NSISBI archive with independent 2 MiB LZMA chunks. The helper is pinned to this exact installer.

The MIT-licensed archive reader in `vendor/nsis.py` is the unmodified upstream file at commit `6a243dc6eb41396efbe9e42bd9b31ebec747f3ca`. Its copyright and license are in `vendor/LICENSE`. [Pinned reader source](https://github.com/Producdevity/portmaster-unity-toolkit/blob/6a243dc6eb41396efbe9e42bd9b31ebec747f3ca/convert/pmunity/nsis.py)
