"""Port two legacy programmable passes, retaining material GUIDs and properties."""
import argparse
from hashlib import sha256
from pathlib import Path

HERE = Path(__file__).resolve().parent
PROGRAMS = {
    "Glass.shader": "e8514427d781aa5b9c73d8d5003da1e38424a7ba19175a6de541af96b7f41133",
    "LightSaberHalo.shader": "91cdcabfc145c9341915052f48e6d4ec693cd019bc2289a8ba7171e6f9321351",
}

def port(assets):
    edits = []
    for name, original in PROGRAMS.items():
        matches = list(assets.rglob(name))
        if len(matches) != 1:
            raise ValueError(f"Expected one {name}, found {len(matches)}")
        target = matches[0]
        prior = target.read_text(encoding="utf-8-sig")
        replacement = (HERE / (name + ".txt")).read_text(encoding="utf-8")
        if prior == replacement:
            continue
        if sha256(prior.encode()).hexdigest() != original:
            raise ValueError(f"Unexpected exported source for {target}")
        edits.append((target, replacement))
    for target, replacement in edits:
        target.write_bytes(replacement.encode())
    return len(edits)

if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("assets", type=Path)
    print("Ported shaders:", port(parser.parse_args().assets))
