"""Compare matching Windows Player renders with the archived Flashpoint C03 capture."""
import argparse
from hashlib import sha256
import json
from pathlib import Path

import numpy as np
from PIL import Image


def image(path, crop=None):
    with Image.open(path) as source:
        rgb = source.convert("RGB")
        if crop:
            rgb = rgb.crop(crop)
        if rgb.size != (750, 500):
            raise ValueError(f"Unexpected game viewport size in {path}")
        return np.asarray(rgb, dtype=np.int16)


def compare(before, after, flashpoint):
    ref = image(flashpoint, (255, 115, 1005, 615))
    old = image(before / "map.png")
    new = image(after / "map.png")
    old_without = image(before / "without-grid.png")
    # Exclude the rim, all foreground geometry and any naturally black
    # scenery: an old black pixel must change when just the grid is hidden.
    surface = np.all(old == 0, axis=2) & np.any(old != old_without, axis=2)
    if int(surface.sum()) < 50_000:
        raise ValueError("The baseline map did not reproduce a black tabletop")
    report = {
        "viewport_pixels": [750, 500],
        "flashpoint_c03_crop_xyxy": [255, 115, 1005, 615],
        "mask": "strictly black ver. 0.11 pixel changed by disabling only the grid Renderer in the same frame",
        "selected_pixels": int(surface.sum()),
        "renders": {},
    }
    for label, pixels, path in (("player11", old, before / "map.png"),
                                ("candidate", new, after / "map.png"),
                                ("flashpoint", ref, flashpoint)):
        board = pixels[surface]
        r, g, b = board.T
        is_blue = (b >= 150) & (b - r >= 35) & (b - g >= 15)
        report["renders"][label] = {
            "file_sha256": sha256(path.read_bytes()).hexdigest(),
            "blue_pixels_in_mask": int(is_blue.sum()),
            "blue_percent_in_mask": round(100 * float(is_blue.mean()), 2),
            "median_rgb_in_mask": np.median(board, axis=0).tolist(),
            "mean_absolute_channel_error_to_flashpoint": round(float(np.abs(board - ref[surface]).mean()), 3),
        }
    for label, directory in (("player11", before), ("candidate", after)):
        log = (directory / "player.log").read_text(encoding="utf-8", errors="replace")
        report["renders"][label]["player_markers"] = [s for s in log.splitlines() if s.startswith("[Board probe]")]
    return report


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("before", "after", "flashpoint_c03", "output"):
        parser.add_argument(name, type=Path)
    parser.add_argument("--require-visible", action="store_true",
                        help="fail if fewer than 85%% of measured board pixels are blue")
    args = parser.parse_args()
    result = compare(args.before, args.after, args.flashpoint_c03)
    args.output.parent.mkdir(exist_ok=True, parents=True)
    args.output.write_text(json.dumps(result, indent=2) + "\n", encoding="utf-8")
    print(json.dumps(result["renders"], indent=2))
    if args.require_visible and result["renders"]["candidate"]["blue_percent_in_mask"] < 85:
        raise SystemExit("The candidate did not render the blue board across the measured area.")
