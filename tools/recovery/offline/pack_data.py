"""Extract the original launch-time resources for the Windows player."""
import hashlib
from pathlib import Path
from zipfile import ZipFile

ROOT = Path(__file__).resolve().parents[3]
PACK = ROOT / "legacy/originals/d66ca361-8381-2257-70e7-1157e1ef6bd2-1711285296243.zip"
DEST = ROOT / "unity-project/Assets/StreamingAssets/Quest"
PREFIX = "content/files.maskofdestiny.com/lego/gms/download/starwars/questforr2-d2.zip/questforr2-d2/"
HASHES = {
    "config.xml": "747c66e2f6033ffbd995428148a63fd64197d02bfe8bc39fa231bbc1312ae418",
    "trivia.xml": "628ba2bbfbc75150b41b8db58d016e255f7fe31826f39465a3ed4967ae74620a",
    "text.png": "06796c7715216646c51455ca69a28257493bed9449dbe28ca49dc1f2b834ea28",
}

def main():
    with ZipFile(PACK) as pack:
        names = {path.lower(): path for path in pack.namelist()}
        verified = {}
        for name, digest in HASHES.items():
            contents = pack.read(names[PREFIX + name])
            if hashlib.sha256(contents).hexdigest() != digest:
                raise ValueError(f"{name} differs from the verified Flashpoint response")
            verified[name] = contents
        DEST.mkdir(exist_ok=True, parents=True)
        for name, data in verified.items():
            target = DEST / name
            if target.exists() and target.read_bytes() != data:
                raise ValueError(f"Existing resource differs: {target}")
            target.write_bytes(data)
    print("Verified and packaged config.xml, trivia.xml and text.png.")

if __name__ == "__main__":
    main()
