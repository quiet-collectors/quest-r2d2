"""Render the existing Lobby map in an isolated copy of a cooked Windows player."""
import argparse
import os
from pathlib import Path
import re
import shutil
import subprocess
import uuid


def compile_probe(project, editor, scratch):
    response, = (project / "Library/Bee/artifacts").glob("*P.dag/Assembly-CSharp.rsp")
    args = response.read_text(encoding="utf-8-sig")
    assembly = scratch / "Assembly-CSharp.dll"
    args, count = re.subn(r"^-out:.*$", '-out:"' + assembly.as_posix() + '"', args, flags=re.M)
    if count != 1:
        raise ValueError("Unexpected compiler response")
    args = re.sub(r"^-refout:.*$", "", args, flags=re.M)
    relative = "Assets/Recovered/Scripts/CSharp/SceneMasterFG.cs"
    source = (project / relative).read_text(encoding="utf-8-sig")
    start = "private void Start()\n\t{"
    if source.count(start) != 1 or args.count(relative) != 1:
        raise ValueError("Unknown startup script")
    methods = Path(__file__).with_name("BoardProbe.cs.txt").read_text(encoding="utf-8")
    injected = scratch / "SceneMasterFG.cs"
    injected.write_text(source.replace(start, methods + "\n\t" + start +
                                       "\n\t\tStartCoroutine(RenderOriginalBoard());"), encoding="utf-8")
    rsp = scratch / "probe.rsp"
    rsp.write_text(args.replace(relative, injected.as_posix()), encoding="utf-8")
    compiler, = (editor.parent / "Data/DotNetSdkRoslyn").rglob("csc.dll")
    with (scratch / "compile.log").open("wb") as log:
        subprocess.run(["dotnet", str(compiler), "/noconfig", "@" + str(rsp), "@" + str(response) + "2"],
                       cwd=project, stdout=log, stderr=subprocess.STDOUT, check=True)
    return assembly


def capture(project, editor, player, scratch):
    scratch.mkdir(parents=True, exist_ok=False)
    assembly = compile_probe(project, editor, scratch)
    game = scratch / "player"
    shutil.copytree(player.parent, game)
    data = game / (player.stem + "_Data")
    product = ("GridProbe" + uuid.uuid4().hex)[:len("The Quest for R2-D2")]
    for path in (data / "app.info", data / "globalgamemanagers"):
        content = path.read_bytes()
        for old, new in ((b"The Quest for R2-D2", product.encode()),
                         (b"Quest R2D2 Restoration", b"Quest R2D2 Integration")):
            if len(old) != len(new) or content.count(old) != 1:
                raise ValueError("Unexpected original player product identity")
            content = content.replace(old, new)
        path.write_bytes(content)
    shutil.copyfile(assembly, data / "Managed/Assembly-CSharp.dll")
    env = dict(os.environ, QUEST_BOARD_PRODUCT=product, QUEST_BOARD_OUTPUT=str(scratch))
    subprocess.run([str(game / player.name), "-batchmode", "-force-d3d11", "-screen-width", "750",
                    "-screen-height", "500", "-screen-fullscreen", "0", "-logFile", str(scratch / "player.log")],
                   cwd=game, env=env, check=True, timeout=180, creationflags=subprocess.CREATE_NO_WINDOW)
    log = (scratch / "player.log").read_text(encoding="utf-8", errors="replace")
    if "[Board probe] PASS" not in log:
        raise RuntimeError("The camera did not render the original map")
    print("\n".join(line for line in log.splitlines() if "[Board probe]" in line))


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("editor", "compiled_project", "player", "scratch"):
        parser.add_argument(name, type=Path)
    p = parser.parse_args()
    capture(p.compiled_project.resolve(), p.editor.resolve(), p.player.resolve(), p.scratch.resolve())
