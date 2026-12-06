"""Populate and verify the assembly cache using the exported game's own compiler."""

import argparse
import json
import os
from pathlib import Path
import re
import shutil
import subprocess
import tempfile
import time


DIRECTORY = "prebuilt_mod_assemblies"
RECEIPT = "RELEASE_MOD_CACHE "
ARTIFACT = re.compile(r"[a-zA-Z0-9_.-]+_[0-9a-f]{16}\.dll")


def run(export, launcher, temporary, name, mode, selection):
    profile = temporary / (mode + "-" + name)
    environment = {
        key: value for key, value in os.environ.items()
        if not key.startswith("CTHANGOVER_TEST_")
    }
    environment["CTHANGOVER_DATA_HOME"] = str(profile)
    environment["CTHANGOVER_RELEASE_MOD_CACHE"] = mode
    started = time.monotonic()
    process = subprocess.run(
        [*launcher, "--headless", "--", "--no-hot-reload", selection],
        cwd=export, env=environment, stdout=subprocess.PIPE, stderr=subprocess.STDOUT,
        encoding="utf-8", errors="replace", timeout=240, check=False,
    )
    receipts = [line.split(RECEIPT, 1)[1] for line in process.stdout.splitlines()
                if line.startswith(RECEIPT)]
    if process.returncode or len(receipts) != 1:
        raise RuntimeError(f"{mode} {selection} failed with code {process.returncode}\n{process.stdout}")
    result = json.loads(receipts[0])
    rows = result["rows"]
    if not result["valid"] or result["mode"] != mode or not rows:
        raise RuntimeError(f"Invalid cache receipt for {mode} {selection}: {result}")
    artifacts = set()
    for row in rows:
        artifact = row["artifact"]
        if not ARTIFACT.fullmatch(artifact):
            raise RuntimeError(f"Invalid release assembly name: {artifact}")
        artifacts.add(artifact)
    print(f"{mode} {selection}: {len(artifacts)} signatures in {time.monotonic() - started:.2f} s")
    return artifacts, profile / "cthangover" / "mod_cache" / "assemblies"


def verify(export, launcher, temporary, selections, expected):
    bundle = export / DIRECTORY
    supplied = {file.name for file in bundle.glob("*.dll")}
    if not supplied:
        raise RuntimeError(f"No shipped assembly cache in {bundle}")
    for name in supplied:
        if not ARTIFACT.fullmatch(name) or not (bundle / name).with_suffix(".pdb").is_file():
            raise RuntimeError(f"Incomplete or invalid shipped pair: {name}")
    seen = set()
    for name, argument in selections:
        actual, _ = run(export, launcher, temporary, name, "verify", argument)
        if not actual.issubset(supplied) or (expected is not None and actual != expected[name]):
            raise RuntimeError(f"Unexpected cache signatures for {argument}: {sorted(actual ^ supplied)}")
        seen.update(actual)
    if supplied != seen:
        raise RuntimeError(f"Unverified signatures in {bundle}: {sorted(supplied - seen)}")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("export", type=Path)
    parser.add_argument("rid", choices=("linux-x64", "win-x64"))
    parser.add_argument("--verify-only", action="store_true")
    parser.add_argument("--launcher-prefix", action="append", default=[],
                        help="One argument of a command prefix for running the target-platform launcher")
    options = parser.parse_args()
    export = options.export.resolve(strict=True)
    name = "cthangover.exe" if options.rid == "win-x64" else "cthangover.x86_64"
    launcher = [*options.launcher_prefix, str(export / name)]
    # Frontend selection and all-mods can yield different keys for an optional dependency.
    selections = (("frontend", "--frontend"), ("all", "--all-mods"))
    with tempfile.TemporaryDirectory(prefix="release-assemblies-") as directory:
        temporary = Path(directory)
        if options.verify_only:
            verify(export, launcher, temporary, selections, expected=None)
            return
        bundle = export / DIRECTORY
        if bundle.exists():
            raise RuntimeError(f"Assembly staging directory already exists: {bundle}")
        staged = temporary / DIRECTORY
        staged.mkdir()
        expected = {}
        for profile, argument in selections:
            names, cache = run(export, launcher, temporary, profile, "prepare", argument)
            expected[profile] = names
            for name in names:
                for artifact in (cache / name, (cache / name).with_suffix(".pdb")):
                    shutil.copyfile(artifact, staged / artifact.name)
        shutil.copytree(staged, bundle)
        try:
            verify(export, launcher, temporary, selections, expected)
        except (RuntimeError, OSError, subprocess.SubprocessError):
            shutil.rmtree(bundle)
            raise


if __name__ == "__main__":
    main()
