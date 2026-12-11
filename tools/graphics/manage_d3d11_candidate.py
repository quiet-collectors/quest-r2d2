"""Install/check/roll back two graphics files only in a prepared task-local host."""

import argparse
from datetime import datetime, timezone
import hashlib
import json
from pathlib import Path
import stat

from prepare_d3d11_candidate import ARCHIVE_SHA256, DIAGNOSTIC_CONFIG_SHA256, DLL_SHA256, ROOT

TASK_WORK = ROOT.parent.resolve()
EXPECTED = {"D3D9.dll": DLL_SHA256, "dgVoodoo.conf": DIAGNOSTIC_CONFIG_SHA256}


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def utc():
    return datetime.now(timezone.utc).isoformat()


def within(path, root):
    resolved = path.resolve()
    if resolved == root or root not in resolved.parents:
        raise ValueError(f"Path outside permitted task directory: {path}")
    for ancestor in [path, *path.parents]:
        if ancestor.exists():
            attrs = getattr(ancestor.lstat(), "st_file_attributes", 0)
            if ancestor.is_symlink() or attrs & getattr(stat, "FILE_ATTRIBUTE_REPARSE_POINT", 0x400):
                raise ValueError(f"Reparse point is not allowed: {ancestor}")
    return resolved


def save(path, record):
    path.write_text(json.dumps(record, indent=2) + "\n", encoding="utf-8")


def checked_host(manifest_path):
    manifest_path = within(manifest_path.absolute(), TASK_WORK)
    manifest = json.loads(manifest_path.read_text(encoding="utf-8-sig"))
    host = within(Path(manifest["browser_copy"]), TASK_WORK)
    source = Path(manifest["browser_source"]).resolve()
    if host.name != "browser" or host == source or source in host.parents:
        raise ValueError("Host is not an isolated browser copy")
    rows = manifest["browser_files"]
    required = {"flashpointnavigator.exe", "plugin-container.exe"}
    if not required.issubset({r["relative_path"].lower() for r in rows}):
        raise ValueError("Manifest does not include both browser and NPAPI host executables")
    for row in rows:
        relative = Path(row["relative_path"])
        if relative.is_absolute() or ".." in relative.parts:
            raise ValueError("Invalid relative path in host manifest")
        path = within(host / relative, host)
        if (row["sha256"] != row["source_sha256"] or not row["matches"] or
                not path.is_file() or path.stat().st_size != row["size_bytes"] or sha(path) != row["sha256"]):
            raise ValueError(f"Prepared host changed: {relative}")
    return host, manifest, sha(manifest_path)


def checked_receipt(path, host):
    receipt = json.loads(path.read_text(encoding="utf-8-sig"))
    if receipt["schema"] != 1 or receipt["host_directory"] != str(host):
        raise ValueError("Receipt does not match the requested host")
    if len(receipt["files"]) != 2 or {f["name"] for f in receipt["files"]} != set(EXPECTED):
        raise ValueError("Receipt has unexpected targets")
    for row in receipt["files"]:
        if row["sha256"] != EXPECTED[row["name"]] or row["path"] != str(host / row["name"]):
            raise ValueError("Receipt target/hash differs from the pinned candidate")
        within(Path(row["path"]), host)
    return receipt


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--mode", choices=["install", "check", "rollback"], required=True)
    parser.add_argument("--host-manifest", type=Path, required=True)
    parser.add_argument("--candidate-dir", type=Path, default=ROOT / "work/graphics/d3d11-candidate")
    parser.add_argument("--evidence-dir", type=Path, default=ROOT / "evidence/2026-12-11/d3d11-deploy")
    args = parser.parse_args()
    evidence = within(args.evidence_dir.absolute(), TASK_WORK)
    host, manifest, host_manifest_sha = checked_host(args.host_manifest)
    receipt_path = evidence / "receipt.json"

    if args.mode == "install":
        sources = {}
        for name, digest in EXPECTED.items():
            source = args.candidate_dir / name
            if not source.is_file() or sha(source) != digest:
                raise ValueError(f"Candidate input mismatch: {source}")
            sources[name] = source.read_bytes()
            within(host / name, host)
        if receipt_path.exists():
            receipt = checked_receipt(receipt_path, host)
            if receipt["status"] != "installed":
                raise ValueError("Existing receipt is not installed; use a new evidence directory for a new run")
            for name, digest in EXPECTED.items():
                if not (host / name).is_file() or sha(host / name) != digest:
                    raise ValueError("Installed candidate differs from the existing receipt")
            print(f"Already installed with matching receipt: {receipt_path}")
            return
        for name in EXPECTED:
            if (host / name).exists():
                raise ValueError(f"Refusing an existing unowned target: {host / name}")
        evidence.mkdir(parents=True, exist_ok=True)
        receipt = {
            "schema": 1, "status": "preparing", "created_utc": utc(),
            "host_directory": str(host), "host_manifest": str(args.host_manifest.resolve()),
            "host_manifest_sha256": host_manifest_sha, "verified_original_browser_files": len(manifest["browser_files"]),
            "source_archive_sha256": ARCHIVE_SHA256, "wrapper_version": "2.87.6",
            "output_api": "d3d11_fl11_0",
            "files": [{"name": name, "path": str(host / name), "sha256": digest,
                       "size_bytes": len(sources[name]), "created_by_receipt": False}
                      for name, digest in EXPECTED.items()],
            "scope": "Task-local host only; file verification does not establish loaded modules or game correctness",
        }
        save(receipt_path, receipt)
        try:
            for row in receipt["files"]:
                with (host / row["name"]).open("xb") as output:
                    output.write(sources[row["name"]])
                row["created_by_receipt"] = True
                save(receipt_path, receipt)
                if sha(host / row["name"]) != row["sha256"]:
                    raise ValueError("Installed file verification failed")
            receipt["status"] = "installed"
        except Exception:
            receipt["status"] = "install_failed"
            save(receipt_path, receipt)
            raise
        save(receipt_path, receipt)
        print(f"Installed only D3D9.dll and dgVoodoo.conf in {host}")
        print(f"Receipt: {receipt_path}")
        return

    receipt = checked_receipt(receipt_path, host)
    if args.mode == "check":
        if receipt["status"] != "installed":
            raise ValueError("Receipt is not installed")
        rows = [{"name": name, "sha256": sha(host / name), "matches": sha(host / name) == digest}
                for name, digest in EXPECTED.items()]
        record = {"checked_utc": utc(), "host_directory": str(host),
                  "original_browser_files_match": True, "files": rows,
                  "all_match": all(r["matches"] for r in rows),
                  "scope": "On-disk verification only; inspect running plugin-container modules separately"}
        save(evidence / "files-check.json", record)
        if not record["all_match"]:
            raise ValueError("Installed graphics file hash mismatch")
        print(json.dumps(record, indent=2))
        return

    if receipt["status"] == "rolled_back":
        print("Already rolled back")
        return
    owned = [r for r in receipt["files"] if r["created_by_receipt"]]
    for row in owned:
        path = within(Path(row["path"]), host)
        if path.exists() and (not path.is_file() or sha(path) != row["sha256"]):
            raise ValueError(f"Rollback refused: owned file changed: {path}")
    backup = within(evidence / ("rollback-" + datetime.now(timezone.utc).strftime("%Y%m%dT%H%M%S%fZ")), evidence)
    backup.mkdir()
    for row in owned:
        path = within(Path(row["path"]), host)
        if path.exists():
            if sha(path) != row["sha256"]:
                raise ValueError("File changed during rollback")
            path.rename(backup / row["name"])
    receipt.update(status="rolled_back", rolled_back_utc=utc(), backup_directory=str(backup))
    save(receipt_path, receipt)
    print(f"Moved owned, hash-matching graphics files to {backup}")


if __name__ == "__main__":
    main()
