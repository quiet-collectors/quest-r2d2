"""Compile recovered Unity C# against supplied real API reference assemblies using Roslyn."""
import argparse
import subprocess
from pathlib import Path

ROOT = Path(__file__).resolve().parents[3]


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--scripts", type=Path, required=True)
    parser.add_argument("--unity-refs", type=Path, required=True)
    parser.add_argument("--framework-refs", type=Path, required=True)
    parser.add_argument("--editor-refs", type=Path, help="Editor's Managed directory (also compile editor scripts)")
    parser.add_argument("--csc", type=Path, required=True, help="Roslyn csc.dll")
    parser.add_argument("--out", type=Path, required=True, help="A fresh build directory")
    a = parser.parse_args()
    if not (a.unity_refs / "UnityEngine.CoreModule.dll").is_file() or not (a.framework_refs / "netstandard.dll").is_file():
        parser.error("Supply Unity's managed module directory and the NET Standard reference directory")
    a.out.mkdir(parents=True, exist_ok=False)
    references = sorted(a.unity_refs.glob("UnityEngine*.dll")) + sorted(a.framework_refs.glob("*.dll"))
    def quoted(path):
        return '"' + str(path.resolve()) + '"'
    failures = 0
    groups = [("UnityScript", "eba9dc3acbb3a431f86d8b60d20f4fca"), ("CSharp", "Assembly-CSharp")]
    if a.editor_refs:
        groups.append(("Editor", "Assembly-CSharp-Editor"))
    for family, output in groups:
        sources = sorted((a.scripts / family).rglob("*.cs"))
        group_refs = list(references)
        if family == "CSharp":
            sources += sorted(p for p in (ROOT / "unity-project/Assets/Quest").rglob("*.cs")
                              if "Editor" not in p.parts)
        if family == "Editor":
            sources = sorted(p for p in (ROOT / "unity-project/Assets").rglob("*.cs") if "Editor" in p.parts)
            editor_assemblies = {p.name: p for p in a.editor_refs.glob("UnityEditor*.dll")}
            editor_assemblies.update({p.name: p for p in a.unity_refs.glob("UnityEditor*.dll")})
            group_refs.extend(editor_assemblies.values())
            group_refs.append(a.out / "Assembly-CSharp.dll")
        flags = ["/nologo", "/nostdlib+", "/target:library", "/langversion:9", "/unsafe+", "/optimize+",
                 "/out:" + quoted(a.out / (output + ".dll")), "/errorlog:" + quoted(a.out / (family + ".sarif"))]
        flags.extend("/reference:" + quoted(ref) for ref in group_refs)
        flags.extend(quoted(source) for source in sources)
        rsp = a.out / (family + ".rsp")
        rsp.write_text("\n".join(flags) + "\n", encoding="utf-8-sig")
        with (a.out / (family + ".log")).open("w", encoding="utf-8") as log:
            result = subprocess.run(["dotnet", str(a.csc), "/noconfig", "@" + str(rsp.resolve())],
                                    stdout=log, stderr=subprocess.STDOUT)
        failures += bool(result.returncode)
        print(f"{family}: {len(sources)} sources; Roslyn exit {result.returncode}")
    raise SystemExit(int(bool(failures)))


if __name__ == "__main__":
    main()
