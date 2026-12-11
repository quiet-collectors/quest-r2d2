"""Read scene roots, tags and spawn objects in a diagnostic copy of a real built Mono player."""
import argparse
from pathlib import Path
import re
import shutil
import subprocess
import uuid


METHOD = """
    private IEnumerator InspectCookedRoom(string room)
    {
        yield return UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(room);
        yield return null;
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        Debug.Log("[Room probe] scene=" + scene.name + " loaded=" + scene.isLoaded);
        foreach (var root in scene.GetRootGameObjects())
        {
            Debug.Log("[Room probe] root=" + root.name + " tag=" + root.tag + " active=" + root.activeInHierarchy +
                " SideActivator=" + (root.GetComponent<SideActivator>() != null));
            foreach (Transform tr in root.GetComponentsInChildren<Transform>(true))
                if (tr.name.StartsWith("EntitySpawnPoint"))
                    Debug.Log("[Room probe] spawn=" + tr.name + " active=" + tr.gameObject.activeInHierarchy +
                        " tag=" + tr.gameObject.tag + " root=" + root.name);
        }
        foreach (string t in new[] {"RoomRoot","RoomManagers","LevelManagers","Player","SceneTemplate"})
        {
            var matches = GameObject.FindGameObjectsWithTag(t);
            Debug.Log("[Room probe] find=" + t + " count=" + matches.Length);
        }
        Application.Quit();
    }
"""


def main(args):
    scratch, project = args.scratch.resolve(), args.project.resolve()
    if not re.fullmatch(r"room_\d+_(sp|pl)", args.room):
        raise ValueError("Expected an original room name")
    scratch.mkdir(parents=True, exist_ok=False)
    game = scratch / "player"
    shutil.copytree(args.player.resolve().parent, game)
    if args.matrix:
        # Isolate application preferences and LocalLow even if a future component
        # queries the profile during scene deserialization.
        data_dir = game / (args.player.stem + "_Data")
        product = ("Matrix" + uuid.uuid4().hex)[:len("The Quest for R2-D2")].encode()
        for path in (data_dir / "app.info", data_dir / "globalgamemanagers"):
            content = path.read_bytes()
            for old, new in ((b"The Quest for R2-D2", product), (b"Quest R2D2 Restoration", b"Quest R2D2 Integration")):
                if len(old) != len(new) or content.count(old) != 1:
                    raise ValueError("Unexpected diagnostic product identity")
                content = content.replace(old, new)
            path.write_bytes(content)
    assembly = "Assembly-CSharp.dll"
    response, = (project / "Library/Bee/artifacts").glob("*P.dag/Assembly-CSharp.rsp")
    text = response.read_text(encoding="utf-8-sig")
    text, n = re.subn(r'^-out:.*$', '-out:"' + (scratch / assembly).as_posix() + '"', text, flags=re.M)
    assert n == 1
    text = re.sub(r'^-refout:.*$', '', text, flags=re.M)
    relative = "Assets/Recovered/Scripts/CSharp/SceneMasterFG.cs"
    master = (project / relative).read_text(encoding="utf-8-sig")
    start = "private void Start()\n\t{"
    assert master.count(start) == 1 and text.count(relative) == 1
    method = METHOD
    invoke = 'InspectCookedRoom("' + args.room + '")'
    prefix, success = "[Room probe]", "[Room probe] find=RoomRoot"
    if args.mesh:
        method = Path(__file__).with_name("mesh_strip_probe.cs.txt").read_text(encoding="utf-8")
        invoke = "InspectLobbyStrip()"
        prefix, success = "[Mesh probe]", "[Mesh probe] PASS"
        relative_mesh = "Assets/Recovered/Scripts/CSharp/MeshCombineUtility.cs"
        restored = Path(__file__).resolve().parents[3] / "unity-project" / relative_mesh
        if text.count(relative_mesh) != 1:
            raise ValueError("MeshCombineUtility was not found in the Player response file")
        text = text.replace(relative_mesh, restored.as_posix())
    if args.matrix:
        method = Path(__file__).with_name("mission_matrix.cs.txt").read_text(encoding="utf-8")
        invoke = "InspectMissionMatrix()"
        prefix, success = "[Matrix", "[Matrix] PASS"
    master = master.replace(start, method + "\n\t" + start +
        '\n        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-questProbeRoom") >= 0)' +
        '\n        { StartCoroutine(' + invoke + '); return; }')
    (scratch / "SceneMasterFG.cs").write_text(master, encoding="utf-8")
    (scratch / "diagnostic.rsp").write_text(text.replace(relative, (scratch / "SceneMasterFG.cs").as_posix()), encoding="utf-8")
    compiler, = (args.editor.resolve().parent / "Data/DotNetSdkRoslyn").rglob("csc.dll")
    with (scratch / "compile.log").open("wb") as stream:
        subprocess.run(["dotnet", str(compiler), "/noconfig", "@" + str(scratch / "diagnostic.rsp"),
                        "@" + str(response) + "2"], cwd=project, stdout=stream, stderr=subprocess.STDOUT, check=True)
    shutil.copyfile(scratch / assembly, game / (args.player.stem + "_Data") / "Managed" / assembly)
    result = subprocess.run([str(game / args.player.name), "-batchmode", "-nographics", "-questProbeRoom",
                             "-logFile", str(scratch / "probe.log")], cwd=game, timeout=360 if args.matrix else 100)
    log = (scratch / "probe.log").read_text(encoding="utf-8", errors="replace")
    for line in log.splitlines():
        if line.startswith(prefix) or "Exception:" in line:
            print(line)
    if result.returncode or success not in log:
        raise RuntimeError("Probe did not complete")


if __name__ == "__main__":
    p = argparse.ArgumentParser(description=__doc__)
    for name in ("project", "editor", "player", "scratch"):
        p.add_argument("--" + name, type=Path, required=True)
    p.add_argument("--room", default="room_8_sp")
    p.add_argument("--mesh", action="store_true", help="Verify original lobby triangle-strip combination in a headless copy.")
    p.add_argument("--matrix", action="store_true", help="Load all campaign rooms and inspect both sides' authored variants.")
    main(p.parse_args())
