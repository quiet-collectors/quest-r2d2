# Game and HUD GUI skins

`restore_skins.py` reads the original `GUISkin` values and resolves the original textures and fonts in the editable export. Pass the JSON from `assets/native_records.py`, the archived Unity Web Player (or its extracted `unity default resources` file) and the raw export's `Assets` directory. The command writes both generated skins in a fresh directory.

```powershell
python tools/recovery/skin/restore_skins.py manifests/recovery/legacy-hud-skin.json legacy/originals/UnityWebPlayer.zip <export>/Assets <output>
```

| Asset | Original file | Path ID | Bytes consumed | Original object SHA-256 |
|---|---|---:|---:|---|
| HudGUISkin | sharedassets0.assets | 1319 | 7,080 | `1a5ee719d37fed1d37592aa1a902d6a57b5902e4ed3fe5e888d90d3927594046` |
| GameSkin | unity default resources | 11000 | 7,064 | `450f39a949443b0d77cfd357c5bb4ca2eadca9a8806beff3fc8ad12a8240480f` |

Both original type trees contain 20 named GUIStyle fields, an array with one custom style and GUISettings. The generator remaps the eight states of each style, retaining its color and original Texture2D references. The dependencies across both skins resolve to 26 textures and two bitmap fonts in the export. Colors and dimensions round-trip as IEEE float32. All source clip offsets are zero. Unity 6 uses `m_CustomStyles` for the older `customStyles` array. The migration selects native font size, normal face, literal text and empty high-DPI texture lists for properties introduced after Unity 2.

The original skin script points to player resource 12001, whose class is `GUISkin` and whose assembly name is `Unity Engine Special`. The modern editor's bundled `Data/Resources/unity default resources` has SHA-256 `a3c7b03555d8d770afb31b8a682cd97b8ba22261f9c4887e1f6048a6cc3ae1d0`. Its object table at byte 220684 identifies path ID 12001, offset 464 relative to the data section and length 120. That serialized MonoScript names `UnityEngine.GUISkin`. The recovered YAML uses the built-in resource GUID with this ID. All other non-null object references use the exported assets' GUIDs and actual local file IDs.

The `restore_skins` function returns a mapping from original placeholder paths to complete Unity YAML bytes. The asset integrator writes each value with suffix `.guiskin` and copies the original asset GUID and local main object ID into the corresponding metadata. The two generated payloads from export7 have SHA-256 `2483473e09c5584a546afe01c1cd12b30ddab19476026e77c40d46324ba5c597` (HudGUISkin) and `8d4bb1671ef83570823e51271f891fdfd877c287cfd109a6db8d21eabe2d7c80` (GameSkin). These are serialization checks. Visual parity requires running the recovered game.
