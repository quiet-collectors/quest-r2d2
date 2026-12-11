"""Run the recovered BackEnd and Grid with the port's local service, outside Unity."""
import json
import os
from pathlib import Path
import shutil
import subprocess
import sys
import tempfile

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[2]
sys.path.insert(0, str(HERE.parent / "profile-tests"))
import run as originals

def main():
    scratch = Path(tempfile.mkdtemp(prefix="callback-test-", dir=ROOT / "work"))
    (scratch / (originals.ASSEMBLY_NAME + ".dll")).write_bytes(originals.original_assembly())
    source = ROOT / "legacy/recovered-source/CSharp"
    fx = Path(os.environ["WINDIR"]) / "Microsoft.NET/Framework/v4.0.30319"
    dotnet = Path(shutil.which("dotnet"))
    sdk = subprocess.check_output([dotnet, "--version"], text=True).strip()
    csc = [str(dotnet), str(dotnet.parent / "sdk" / sdk / "Roslyn/bincore/csc.dll"), "/nologo", "/nostdlib", "/noconfig"]
    refs = ["/r:" + str(fx / (name + ".dll")) for name in ("mscorlib", "System", "System.Core", "System.Xml", "System.Xml.Linq")]
    (scratch / "UnityServices.cs").write_text("""namespace UnityEngine {
        public class MonoBehaviour {}
        public static class Application { public static string persistentDataPath {get {return System.Environment.CurrentDirectory;}} }
        public static class Time { public static float realtimeSinceStartup {get {return 1f;}} }
        public static class Mathf { public static float Floor(float n) {return (float)System.Math.Floor(n);} }
        public static class PlayerPrefs {
            public static string GetString(string k,string fallback) {throw new System.InvalidOperationException("Unexpected legacy branch");}
            public static void SetString(string k,string v) {throw new System.InvalidOperationException("Unexpected legacy branch");}
        }
        public static class Debug {
            public static void Log(object x) {} public static void LogError(object x) {System.Console.WriteLine(x);}
            public static void LogWarning(object x) {System.Console.WriteLine(x);}
        }
    }""", encoding="utf-8")
    subprocess.run(csc + refs + ["/target:library", "/out:UnityEngine.dll", "UnityServices.cs"], cwd=scratch, check=True)
    shutil.copyfile(HERE / "LegoBackEnd.cs.txt", scratch / "LegoBackEnd.cs")
    subprocess.run(csc + refs + ["/platform:x86", "/out:Check.exe", "/nowarn:0436,0414",
        "/r:" + originals.ASSEMBLY_NAME + ".dll", "/r:UnityEngine.dll", "LegoBackEnd.cs",
        str(originals.STORE), str(source / "BackEnd.cs"), str(source / "Grid.cs"),
        str(source / "Strings.cs"), str(HERE / "CheckDispatch.cs")],
        cwd=scratch, check=True)
    for phase in ("save", "reload"):
        subprocess.run([scratch / "Check.exe", phase], cwd=scratch, check=True)
    print(json.dumps({"result": "PASS", "processes": 2, "includes": ["original campaign assembly",
        "recovered BackEnd and Grid", "queued local callbacks", "actual file store"],
        "scope": "Desktop CLR, simulated frame ticks, no graphical player or mission playthrough"}))

if __name__ == "__main__":
    main()
