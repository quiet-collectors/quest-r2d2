"""Use the Unity 6 built-in shader sources and port the game's custom passes in place."""
import argparse
from hashlib import sha256
import io
import json
from pathlib import Path
import re
import zipfile

HERE = Path(__file__).resolve().parent
PACKAGE = HERE / "vendor/builtin_shaders-6000.3.30f1.zip"
PACKAGE_SHA256 = "30487baadac85f049dd1db5220cb97498eca316e5add1e6734c8fdeebcb8f43a"
DECLARATION = re.compile(r'^\s*Shader\s+"[^"]+"', re.M | re.I)


def prepare(assets):
    source_map = json.loads((HERE / "builtin-source-map.json").read_text(encoding="utf-8"))
    directory = Path(assets) / "Shader"
    if set(source_map) != {p.name for p in directory.glob("*.shader")}:
        raise ValueError(f"Expected the exact set of exported Quest shaders in {directory}")
    package = PACKAGE.read_bytes()
    if sha256(package).hexdigest() != PACKAGE_SHA256:
        raise ValueError("Unexpected Unity 6000.3.30f1 built-in shader archive")
    with zipfile.ZipFile(io.BytesIO(package)) as outer:
        inner = outer.read("build/BuiltinShaders/builtin_shaders.zip")
    edits = []
    with zipfile.ZipFile(io.BytesIO(inner)) as release:
        for name, row in source_map.items():
            path = directory / name
            before = path.read_text(encoding="utf-8-sig")
            variant = row["implementation"]
            previous_generated = []
            if variant == "official-builtin" or name == "Camera-DepthTexture.shader":
                member = row.get("source_in_package", "DefaultResourcesExtra/Internal-DepthNormalsTexture.shader")
                source = release.read(member).decode("utf-8-sig").replace("\r\n", "\n")
                # The material keeps its original GUID. A unique ShaderLab name
                # prevents shadowing Unity's own named fallback and UsePass targets.
                new_name = "QuestR2D2/Builtins/" + row["original_name"]
                after, count = DECLARATION.subn('Shader "' + new_name + '"', source, count=1)
                if count != 1:
                    raise ValueError(f"Missing shader declaration: {member}")
                if name == "Illumin-Diffuse.shader":
                    # In 2.x the Self-Illumin/VertexLit BASE combiner used
                    # _BumpMap alpha. At alpha=1 its half-grey constant times
                    # DOUBLE emits the original _MainTex RGB, independently
                    # of the diffuse tint. The sole game material for this
                    # shader (projector-grid) has black diffuse and full alpha.
                    previous_generated.append(after)
                    old = "o.Emission = c.rgb * tex2D(_Illum, IN.uv_Illum).a;"
                    if after.count(old) != 1 or after.count('_Illum') != 5:
                        raise ValueError("Unexpected self-illumination shader layout")
                    after = after.replace(old, "o.Emission = tex.rgb * tex2D(_Illum, IN.uv_Illum).a;")
                    after = after.replace('_Illum', '_BumpMap')
                    previous_generated.append(after)
                    insertion = "    LOD 200\n"
                    if after.count(insertion) != 1:
                        raise ValueError("Unexpected self-illumination shader LOD")
                    vertex_pass = (HERE / "Illumin-Diffuse-VertexPass.txt").read_text(encoding="utf-8")
                    after = after.replace(insertion, insertion + vertex_pass + "\n")
                if name == "Camera-DepthTexture.shader":
                    # The game's D3D9 replacement writes view-space depth/far
                    # to every output channel. Use the modern foliage variants
                    # and alpha cutouts from the matching Unity replacement pass.
                    old = "return EncodeDepthNormal (i.nz.w, i.nz.xyz);"
                    if after.count(old) != 10:
                        raise ValueError("Unexpected depth pass layout")
                    after = after.replace(old, "return i.nz.wwww;")
            elif variant == "hlsl-port":
                after = (HERE / (name + ".txt")).read_text(encoding="utf-8")
            elif variant == "original-fixed-function":
                after = before
            else:
                raise ValueError(f"Unknown shader variant {variant}")
            original_hash = sha256(before.encode()).hexdigest()
            if (original_hash != row["source_sha256_lf"] and before not in previous_generated
                    and (before != after or variant == "original-fixed-function")):
                raise ValueError(f"Unexpected shader contents for {path.name}")
            if before != after:
                edits.append((path, after))
    return edits


def port(assets):
    edits = prepare(assets)
    for path, replacement in edits:
        path.write_text(replacement, encoding="utf-8", newline="\n")
    return len(edits)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("assets", type=Path, help="Recovered assets tree containing the Shader directory")
    print("Ported shaders:", port(parser.parse_args().assets))
