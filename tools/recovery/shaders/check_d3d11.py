"""Compile the hand-ported shader passes for Windows D3D11. Requires Windows x64."""
import argparse
import ctypes
import hashlib
import io
import json
from pathlib import Path
import re
import zipfile

from port_shaders import PACKAGE, PACKAGE_SHA256

PTR = ctypes.c_void_p
UINT = ctypes.c_uint
HRESULT = ctypes.c_long


def consume_blob(blob):
    if not blob.value:
        return b""
    vtable = ctypes.cast(blob, ctypes.POINTER(ctypes.POINTER(PTR))).contents
    pointer = ctypes.WINFUNCTYPE(PTR, PTR)(vtable[3])
    size = ctypes.WINFUNCTYPE(ctypes.c_size_t, PTR)(vtable[4])
    release = ctypes.WINFUNCTYPE(UINT, PTR)(vtable[2])
    try:
        return ctypes.string_at(pointer(blob), size(blob))
    finally:
        release(blob)


def compile_source(path, entry, profile):
    compiler = ctypes.WinDLL("d3dcompiler_47.dll").D3DCompileFromFile
    compiler.argtypes = [ctypes.c_wchar_p, PTR, PTR, ctypes.c_char_p, ctypes.c_char_p,
                         UINT, UINT, ctypes.POINTER(PTR), ctypes.POINTER(PTR)]
    compiler.restype = HRESULT
    code = PTR()
    errors = PTR()
    # Standard file includes search the source directory. Compile only the
    # source and include files in the local, pinned Unity release.
    result = compiler(str(path.resolve()), None, PTR(1), entry.encode(), profile.encode(),
                      1 << 12, 0, ctypes.byref(code), ctypes.byref(errors))  # legacy half globals as float
    diagnostics = consume_blob(errors).decode(errors="replace").rstrip("\0\r\n")
    bytecode = consume_blob(code)
    if result < 0:
        raise ValueError(f"{path.name} {entry} {profile}: {diagnostics}")
    return {"entry": entry, "profile": profile, "bytecode_bytes": len(bytecode),
            "bytecode_sha256": hashlib.sha256(bytecode).hexdigest(),
            "warning_count": diagnostics.lower().count("warning ")}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--assets", required=True, type=Path, help="Assets/Recovered")
    parser.add_argument("--work", required=True, type=Path, help="Fresh working directory")
    parser.add_argument("--out", required=True, type=Path)
    args = parser.parse_args()
    args.work.mkdir(parents=True, exist_ok=False)
    data = PACKAGE.read_bytes()
    if hashlib.sha256(data).hexdigest() != PACKAGE_SHA256:
        raise ValueError("Unexpected built-in shader package")
    with zipfile.ZipFile(io.BytesIO(data)) as archive:
        inner = archive.read("build/BuiltinShaders/builtin_shaders.zip")
    with zipfile.ZipFile(io.BytesIO(inner)) as archive:
        for member in archive.namelist():
            if member.startswith("CGIncludes/") and not member.endswith("/"):
                name = Path(member).relative_to("CGIncludes")
                output = args.work / name
                output.parent.mkdir(exist_ok=True, parents=True)
                output.write_bytes(archive.read(member))
    names = ["Glass", "LightSaberHalo", "ShadowProjection", "diamond shader",
             "Shadow-ScreenBlur", "Camera-DepthTexture", "Particle Multiply", "Particle Add",
             "Particle AddSmooth", "Particle Alpha Blend", "Particle Premultiply Blend", "Font"]
    sources = [args.assets / "Shader" / (name + ".shader") for name in names]
    sources.append(args.assets / "Scripts/CSharp/Resources/QuestImageEffects/TransitionPlane.shader")
    results = {}
    for shader in sources:
        text = shader.read_text(encoding="utf-8-sig")
        common = "\n".join(re.findall(r"\bCGINCLUDE\b(.*?)\bENDCG\b", text, re.S))
        programs = re.findall(r"\bCGPROGRAM\b(.*?)\bENDCG\b", text, re.S)
        if not programs:
            raise ValueError(f"No HLSL programs in {shader.name}")
        results[shader.name] = []
        for i, program in enumerate(programs):
            entries = re.findall(r"^\s*#pragma\s+(vertex|fragment)\s+(\w+)", program, re.M)
            if len(entries) != 2:
                raise ValueError(f"Expected a vertex and fragment program: {shader.name} pass {i}")
            variants = [()] + ([("FOG_LINEAR",)] if "multi_compile_fog" in program else [])
            if "multi_compile_particles" in program:
                variants += [v + ("SOFTPARTICLES_ON",) for v in variants]
            for variant in variants:
                label = "+".join(variant) or "default"
                path = args.work / f"{shader.stem}-{i}-{label}.hlsl"
                defines = "#define SHADER_API_D3D11 1\n#define SHADER_TARGET 40\n#define UNITY_VERSION 600030\n"
                defines += "".join(f"#define {keyword} 1\n" for keyword in variant)
                prelude = '#include "HLSLSupport.cginc"\n#include "UnityShaderVariables.cginc"\n'
                body = re.sub(r"^\s*#pragma[^\r\n]*", "", common + "\n" + program, flags=re.M)
                for stage, entry in entries:
                    phase = "VERTEX" if stage == "vertex" else "FRAGMENT"
                    path.write_text(defines + f"#define SHADER_STAGE_{phase} 1\n" + prelude + body, encoding="utf-8")
                    result = compile_source(path, entry, "vs_4_0" if stage == "vertex" else "ps_4_0")
                    results[shader.name].append(dict(shader_pass=i, variant=label, **result))
    args.out.parent.mkdir(parents=True, exist_ok=True)
    report = {"compiler": "Windows d3dcompiler_47.dll, shader model 4.0", "unity": "6000.3.30f1",
              "scope": "HLSL entry points for the hand ports and selected used built-ins, including the authored fade. Default, linear fog and soft-particle variants where used. No ShaderLab/editor import or visual assertion.",
              "results": results}
    args.out.write_text(json.dumps(report, indent=2) + "\n", encoding="utf-8", newline="\n")
    print("Compiled", sum(map(len, results.values())), "HLSL programs from", len(results), "shaders")


if __name__ == "__main__":
    main()
