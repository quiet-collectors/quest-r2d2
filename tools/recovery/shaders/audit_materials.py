"""Verify exported shader GUIDs, materials, queue migration and clean shader reapplication."""
import argparse
from collections import Counter
import hashlib
import json
from pathlib import Path
import re
import shutil
import tempfile

from port_shaders import HERE, PACKAGE_SHA256, port, prepare


def guid(path):
    match = re.search(r"^guid: ([a-f0-9]{32})$", Path(str(path) + ".meta").read_text(), re.M)
    if not match:
        raise ValueError(f"No Unity GUID for {path}")
    return match[1]


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--assets", required=True, type=Path)
    parser.add_argument("--original", required=True, type=Path, help="Untouched asset export (directory containing Shader)")
    parser.add_argument("--out", required=True, type=Path)
    args = parser.parse_args()
    if prepare(args.assets):
        raise ValueError("The integrated shader directory still requires porting")
    mapped = json.loads((HERE / "builtin-source-map.json").read_text())
    shader_dir = args.assets / "Shader"
    original = args.original / "Shader"
    shader_ids = {guid(path): path.name for path in shader_dir.glob("*.shader")}
    if shader_ids != {guid(path): path.name for path in original.glob("*.shader")}:
        raise ValueError("Shader GUIDs differ from the original export")
    with tempfile.TemporaryDirectory() as temp:
        scratch = Path(temp)
        shutil.copytree(original, scratch / "Shader")
        port(scratch)
        for name in mapped:
            if (scratch / "Shader" / name).read_bytes() != (shader_dir / name).read_bytes():
                raise ValueError(f"Different source after clean reapplication: {name}")
    counts = Counter()
    queues = Counter()
    for path in args.assets.rglob("*.mat"):
        data = path.read_text(encoding="utf-8-sig")
        ref = re.search(r"^  m_Shader: \{fileID: 4800000, guid: (\w+),", data, re.M)
        if not ref or ref[1] not in shader_ids:
            raise ValueError(f"Unresolved material shader: {path}")
        counts[shader_ids[ref[1]]] += 1
        queues[re.search(r"^  m_CustomRenderQueue: (-?\d+)", data, re.M)[1]] += 1
    sources = {}
    for name in sorted(mapped):
        text = (shader_dir / name).read_text(encoding="utf-8-sig")
        if re.search(r'SubProgram\s+"(?:d3d9|opengl)|\bProgram\s+""', text):
            raise ValueError("Original precompiled GPU program left in " + name)
        sources[name] = dict(shader_guid=guid(shader_dir / name), material_count=counts[name],
                             sha256_lf=hashlib.sha256(text.encode("utf-8")).hexdigest(),
                             implementation=mapped[name]["implementation"])
    report = dict(official_release="Unity 6000.3.30f1", builtin_package_sha256=PACKAGE_SHA256,
                  original_shader_guids_preserved=len(shader_ids), shaders_reproduced_from_clean_export=len(mapped),
                  material_count=sum(counts.values()), referenced_distinct_shaders=len(counts),
                  material_queues=dict(queues), assets=sources,
                  scope="Serialized material bindings and reproducible sources. Rendering needs player verification.")
    args.out.parent.mkdir(parents=True, exist_ok=True)
    args.out.write_text(json.dumps(report, indent=2) + "\n", encoding="utf-8", newline="\n")
    print("Materials:", sum(counts.values()), "shader GUIDs:", len(shader_ids), "used:", len(counts), "queues:", dict(queues))


if __name__ == "__main__":
    main()
