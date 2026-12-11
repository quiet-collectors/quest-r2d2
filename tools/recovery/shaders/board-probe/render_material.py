"""Switch only the map shader in the same D3D11 render using the original mesh, material and textures."""
import argparse
import os
from pathlib import Path
import shutil
import subprocess


HERE = Path(__file__).resolve().parent
REPO = HERE.parents[3]


def render(editor, scratch):
    scratch.mkdir(parents=True, exist_ok=False)
    project = scratch / "project"
    assets = project / "Assets"
    board = assets / "Board"
    board.mkdir(parents=True)
    (assets / "Editor").mkdir()
    (project / "Packages").mkdir()
    (project / "ProjectSettings").mkdir()
    source = REPO / "unity-project"
    shutil.copyfile(source / "ProjectSettings/ProjectVersion.txt", project / "ProjectSettings/ProjectVersion.txt")
    (project / "Packages/manifest.json").write_text('{"dependencies":{}}\n', encoding="utf-8")
    for rel in ("Mesh/Cylinder03.asset", "Material/projector-grid.mat", "Texture2D/hollogram_grid.asset",
                "Texture2D/ background.asset", "Shader/Illumin-Diffuse.shader"):
        asset = source / "Assets/Recovered" / rel
        shutil.copyfile(asset, board / asset.name)
        shutil.copyfile(str(asset) + ".meta", board / (asset.name + ".meta"))
    shader = (board / "Illumin-Diffuse.shader").read_text(encoding="utf-8")
    old = 'Shader "QuestR2D2/Builtins/Self-Illumin/Diffuse"'
    vertex_pass = (HERE.parent / "Illumin-Diffuse-VertexPass.txt").read_text(encoding="utf-8")
    if shader.count(old) != 1 or shader.count(vertex_pass + "\n") != 1:
        raise ValueError("Unexpected map shader source")
    previous = shader.replace(vertex_pass + "\n", "").replace(old, 'Shader "QuestR2D2/Diagnostic/FixedBoard"')
    (assets / "FixedBoard.shader").write_text(previous, encoding="utf-8")
    shutil.copyfile(HERE / "RenderRealBoard.cs.txt", assets / "Editor/RenderRealBoard.cs")
    log = scratch / "vertex.log"
    subprocess.run([str(editor), "-batchmode", "-quit", "-force-d3d11", "-projectPath", str(project),
                    "-executeMethod", "RenderRealBoard.Check", "-logFile", str(log)],
                   env=dict(os.environ, QUEST_VERTEX_PROBE=str(scratch)), check=True, timeout=360,
                   creationflags=subprocess.CREATE_NO_WINDOW)
    lines = [line for line in log.read_text(encoding="utf-8", errors="replace").splitlines()
             if line.startswith("[Map vertex]")]
    if len(lines) != 2 or not (scratch / "vertex.png").is_file() or not (scratch / "surface.png").is_file():
        raise RuntimeError("The material comparison did not finish")
    print("\n".join(lines))


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("editor", type=Path)
    parser.add_argument("scratch", type=Path)
    args = parser.parse_args()
    render(args.editor.resolve(), args.scratch.resolve())
