# Game script recovery and Unity 6 port

The original bundle contains two managed game binaries. The recovery tool unpacks the verified GameZIP, checks each binary and gives ILSpy the matching 2.x player and Mono reference assemblies from the verified UnityWebPlayer.zip. No installed Flashpoint files are needed.

| Bundle entry | Assembly identity (simple name) | Top-level types | All types, including nested | Method definitions | Exported C# files |
|---|---|---:|---:|---:|---:|
| Assembly - CSharp.dll | c7123d452d066408a96ee4bbe9d233ae | 451 | 500 | 2,952 | 450 |
| Assembly - UnityScript.dll | eba9dc3acbb3a431f86d8b60d20f4fca | 6 | 8 | 28 | 7 |

Each file count includes an assembly metadata file. The C# exporter groups the generic and non-generic ArrayStack declarations into one file. It inlines the compiler's PrivateImplementationDetails static data into code that uses it. Its type and nested types remain in the identity index. For UnityScript, the derived C# preserves the compiled program and its Boo iterator. The original source-language spelling, comments and project GUIDs are unavailable in these binaries.

`legacy/recovered-source` holds the direct ILSpy export. Its manifest records the input SHA-256 values, tool version and MVIDs. Each assembly's identity index includes the original metadata token, type, enclosing type, base type, serialized-field candidates, source filename and normalized source hash. Public or attributed fields in that index are candidates for comparison with real serialized component records. The scene exporter determines which fields the original assets actually contain.

## Reproduce the original-source export

Run on Windows from the repository root with Python 3.10+, .NET 8 runtime and the system .NET Framework 4 compiler. On the first run the tool downloads ILSpy command line 9.1.0.7988 to the local work directory and checks its SHA-512 against the NuGet catalog digest. The repository already contains the pinned Cecil package used only to read metadata. A predownloaded package works offline with `--package <path-to-nupkg>`. [ILSpy package](https://www.nuget.org/packages/ilspycmd/9.1.0.7988)

```powershell
python tools/recovery/scripts/recover_sources.py --out work/recovered-script-check
```

The destination must be new. Compare `manifest.json`, both identity indexes and their recorded LF-normalized hashes with `legacy/recovered-source`. Binary inputs come exclusively from the original archives. The instrumented Stage 1 assemblies have different hashes and are excluded by these checks.

## Generate the project scripts

```powershell
python tools/recovery/scripts/port_scripts.py --out work/unity6-script-check
```

The same generator produced `unity-project/Assets/Recovered/Scripts`. Its source is the hashed legacy snapshot. It first applies the local campaign and file-loading adapter in `tools/recovery/offline`, then updates Unity APIs. The two original assemblies both declare FPSWalker and SmoothFollow. A separate assembly definition isolates the six UnityScript classes under their original assembly name. The C# gameplay classes compile with the project's Windows file, persistence and particle adapters.

The MonoScript GUID is the lowercase hexadecimal MD5 of the UTF-8 bytes of `quest-r2d2:script:<original DLL filename>:<class name>`. The scene exporter writes those GUIDs into the recovered component references. The port contains 449 C# files and six UnityScript-derived C# files. It also generates nine embedded image-effect shaders and one reconstructed camera transition shader as Resources assets. See `docs/SHADER_RECOVERY.md`.

| Original API or compiler pattern | Port implementation |
|---|---|
| Component shortcuts such as renderer, animation, camera and light | Typed GetComponent lookups. Raycast hit collider and rigidbody fields keep their original meaning. |
| Old IL constructors and struct-by-address initialization | Explicit field assignments and implicit C# base constructors. |
| Boo coroutine in DragRigidbody | C# iterator with the original input condition, drag changes, joint targeting and cleanup. |
| Mesh triangle strips and second UV set | Modern triangle lists, preserving source submesh indices, transformed normals/tangents, both UV channels and colors. |
| Shader source strings passed to the Material constructor | Shader assets generated from the original embedded ShaderLab. Materials load their shaders from Resources, retaining the original blend settings. |
| Original ParticleEmitter references and calls | Serialized QuestLegacyEmitter adapter with the original emit property and Emit method. |
| Web Player scene stream progress, LoadLevel and loadedLevelName | Availability of bundled build scenes, SceneManager.LoadScene and active scene name. The original transition state machine still selects scenes. |
| Strings data component | The legacy class had System.Object as base, static methods and zero instance fields. Five serialized MonoBehaviours referenced it. The port makes the class an attachable MonoBehaviour and preserves its static lookup table. |
| SoundList's R-key development command | The optional soundlist.xml is opened only when present. The 103 authored sound settings remain available in the standalone install. |
| GuiDropDown and GuiTileableTexture during scene serialization | Gameplay initialization runs in play mode. The tile builder copies rows from the readable ten-pixel interference texture, including partial edges. |
| TileFloorBorderWall editor preview | The UV preview runs during editing and gameplay. Player builds skip the edit-mode mesh clone while serializing scenes. |
| Map shadows | The animator finds all mesh renderers under its own GridLevelShadows container, including inactive children. The lobby contains the original L1 through L15 shadow meshes and the shadows_grid material. |
| Same-frame button press and release | Picker3D delivers MouseUp and ends the drag when both button flags arrive together. Character selection, the lobby table and the mission grid consume MouseUp. Seven controlled frames can be replayed with `tools/recovery/scripts/check_picker.ps1`. |
| Legacy animation | The asset finalizer enables Legacy playback on all 100 original AnimationClip assets. Unity 6 can then bind the clips to the existing Animation components. |
| Bitmap text | GuiLabel, buttons, boxes, input fields and text measurements use the original 17 font atlases through QuestBitmapText. Glyph quads, advances and kerning determine placement, wrapping and alignment. The text field retains native editing and keyboard focus. |

To check the generated code without starting Unity, use the actual editor's UnityEngine module directory, the .NET Standard 2.1 reference assemblies, and the .NET SDK Roslyn compiler. The check emits separate assemblies, SARIF diagnostics and logs into a new local directory. Replace the three paths below with those on the build machine.

```powershell
python tools/recovery/scripts/check_unity_compile.py --scripts unity-project/Assets/Recovered/Scripts --unity-refs 'C:\Unity\6000.3.30f1\Editor\Data\Managed\UnityEngine' --editor-refs 'C:\Unity\6000.3.30f1\Editor\Data\Managed' --framework-refs 'C:\refs\netstandard2.1' --csc 'C:\Program Files\dotnet\sdk\10.0.405\Roslyn\bincore\csc.dll' --out work/verify-game-scripts
```

An independent clean run reproduced all 460 raw files and all 932 generated script, shader, assembly-definition and metadata files. Roslyn compiled the 6 UnityScript-derived source files, 454 main-assembly sources and 1 editor build script against the official Windows editor modules with zero errors. Warnings and tool hashes are recorded in `evidence/2026-12-11/stage2-script-recovery/validation.json`. The Unity Editor imports scenes, validates serialized component references, compiles shaders for the Windows target and builds the player. The resulting executable still needs a gameplay run for rendering, input, mission transitions and save/load verification.
