# T02 converter input: Glass shader evidence

## Observed in the native dump

The immutable T02 full dump has SHA256 `7b1c04524c4e13032125c83e3b51e0219fd9d32b2798eed751903f8a4e601a00`. Three consecutive converter frames contain the pointer/length pair `0x2613c1f8`, `0x36c` (876 bytes). The first two contain the pair at EBP+8/+12; the caller frame returning to D3D12Core contains it at EBP+12/+16. Exact frame addresses and return addresses are in `converter-input-manifest.json`. This identifies the DXBC input being handled by the crashing converter substantially more directly than a search for shader strings.

Only that shader and a stack-associated vertex shader are extracted here. No general memory, browser profile or process dump is included. Microsoft `D3DDisassemble` was used to translate bytecode into text; shaders were not executed.

The pixel shader is `ps_5_0`, SHA256 `d2116953a69a8e0933a505b658714e54905332625386cc0dccd91ed5eec970e2`. It declares `dcl_input_ps linear v3.xy`, then copies `v3.xyzw`, divides UV by the copied W component, samples a texture, and multiplies it by a clamped constant color. The read of components beyond the declared XY input is a concrete suspicious detail for subsequent converter diagnosis. This observation alone does not establish a specification violation or the exact internal cause of the null dereference.

## Strong static association with the original Glass shader

A 1412-byte `vs_5_0` blob at `0x25ec7070` is referenced in the lower native stack alongside the pixel shader. Its SHA256 is `2a06e2dbd7b35022690c36e9c2dbd79eb051aa81589fc4e3bf872bed30b8d024`.

Its arithmetic matches the original serialized `Glass` shader's `vs_1_1` program: four matrix dot products, reciprocal of c5.x, the same multiply/multiply-add sequence, reciprocal of c4.x, copied vertex color, and two TEXCOORD outputs X/Y. The translated registers r10/r11 correspond to original r1/r0; original cN corresponds to cb0[N]. Additional instructions initialize registers, implement reciprocal handling and adjust viewport coordinates. The original source is preserved at `patches/trace02/graphics-evidence/sharedassets2.assets.shader-4150216.txt`.

The source's fixed-function `Combine texture * constant, texture * constant` also agrees with the pixel shader's sampled texture/constant multiplication. This strongly associates the captured compilation with Glass, but the material instance and exact pipeline-state object have not been independently mapped. No shader was patched and no runtime outcome is claimed here.

The camera transition starts drawing new views before the scheduled mission-card callback. This is consistent with the earlier native crash time, but the precise surface entering view remains unobserved. The isolated renderer experiment remains the next runtime test.

## Reproduce the extraction

On 64-bit Windows with Python 3 and the system D3D compiler:

```powershell
python tools/instrumentation/extract_t02_shader.py <local-T02-crash.dmp> work/t02-shader
```

The tool reads the dump only, verifies all three input-frame pairs and both shader hashes, and emits the two narrow bytecode blobs, their textual disassemblies and a manifest. It requires the exact recorded T02 dump; it is deliberately not a generic memory exporter. Compiler DLL path/hash are recorded. The source dump stays outside Git.
