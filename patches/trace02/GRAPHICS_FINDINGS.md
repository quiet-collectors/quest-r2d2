# Graphics investigation after native T02 capture

The runtime team captured the initiating access violation in `dxilconv.dll` about 0.3 seconds after the ship click, before the briefing's 0.5-second timer. The older `mono-1-vc.dll + 0xf2b3` Windows event was a secondary failure while handling that exception. Refer to the native-capture evidence for precise addresses, stack and timing.

## First transition frames: observed IL

- `AnimCameraPosition.goToSection(8)` chooses serialized `LevelSelectedSource/Target`, starts the tween; its Update interpolates the camera source and target positions and calls `Transform.LookAt`.
- `GuiLevelGridManager.hideContents` starts ship withdrawal and GUI fade. `GridLevel.Update` interpolates local position; rotation and scale also interpolate only when `animatingToSelected` is true.
- `AnimColorFromTo.Update` interpolates `GuiObject.color`. `GuiTexture.GuiDraw` ultimately calls `GUI.DrawTexture`.
- These methods do not explicitly switch Shader/Material programs. A newly visible surface or changing render state can require native shader work; the precise triggering material is still unknown.

The lobby scene is `level1` (serialized names include LobbySceneManager and LevelSelection). The original resources contain a custom `Glass` shader with a `vs_1_1` D3D9 vertex program plus fixed-function texture-combine state, as well as a matching OpenGL program. Other custom programs include LightsaberHalo and FX/Diamond. Their presence identifies candidates, **not** the failing shader. No shader was edited.

## Actual 2.x runtime: observed binary evidence

The inspected `player/2.x.x/webplayer_win.dll` has original SHA256 `ea8927be3a9f6f616c06f9ac896117fb5ffb4eedfabe48a82dae300a89499e7d` and image base `0x10000000`.

- RVA `0x9aa12` pushes the bare string `d3d9.dll`; RVA `0x9aa1c` calls IAT `0x1032b210`, resolved as KERNEL32 `LoadLibraryA`. It then resolves `Direct3DCreate9` through `GetProcAddress`. This supports testing an application-local D3D9 wrapper in a separate host; loading still has to be confirmed in the real process.
- The DLL contains actual OpenGL code and the message `Forcing OpenGL`. RVA `0x90095` reads a selector at VA `0x103a7d14`, initially -1. Zero follows the OpenGL creation branch; otherwise automatic D3D initialization is used with an OpenGL fallback if initialization fails.
- Only one absolute reference to that selector was found, the read above. No `-force-opengl` string or demonstrated command-line/embed setter was found in the active 2.x binary. The literal `opengl` near RVA `0x35b49c` belongs to the shader parser, not a confirmed launch parameter. A public force flag is therefore **not established**. Strings in the co-located 3.x DLL must not be attributed to loaded 2.x.

No active runtime, renderer configuration or DLL was modified during this inspection. The default recommendation is the isolated, reversible graphics-path experiment prepared by the main investigation, with actual loaded-module and renderer verification.

`tools/instrumentation/inspect_runtime_graphics.py` reproduces the pinned-DLL strings/import/disassembly evidence. It requires the already pinned pefile/capstone versions. It reads binaries without executing them.
