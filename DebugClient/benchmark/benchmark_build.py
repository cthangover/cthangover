"""Verify the development core and reference contract before launching a benchmark."""

import hashlib
import os
from pathlib import Path
import re
import sys


BUILD_INPUTS = ("Cthangover.csproj", "Directory.Build.props", "Directory.Build.targets", "global.json")
HASH = re.compile(r"[0-9a-f]{64}", re.IGNORECASE | re.ASCII)


class StaleBenchmarkBase(RuntimeError):
    """The build output does not match the project the wrapper would launch."""


def digest(path: Path) -> str:
    with path.open("rb") as stream:
        return hashlib.file_digest(stream, "sha256").hexdigest()


def verify_benchmark_core(project: Path) -> str:
    """Return the verified implementation version or fail before creating a game PID."""
    output = project / ".godot/mono/temp/bin/Debug"
    try:
        implementation, platform, *rows = (output / "core-build-receipt.sha256").read_text(
            encoding="utf-8-sig"
        ).splitlines()
        if platform != ("windows" if os.name == "nt" else "unix"):
            raise ValueError("the core was built for a different platform")
        if not HASH.fullmatch(implementation):
            raise ValueError("invalid core build receipt")
        receipt = {}
        for row in rows:
            fingerprint, relative = row.split("|", 1)
            path = relative.replace("\\", "/")
            if not HASH.fullmatch(fingerprint) or path in receipt:
                raise ValueError("invalid source fingerprint")
            receipt[path] = fingerprint.lower()
        source_paths = {*BUILD_INPUTS, *(path.relative_to(project).as_posix()
                                       for path in (project / "Core").rglob("*.cs") if path.is_file())}
        if source_paths != receipt.keys():
            path = min(source_paths ^ receipt.keys())
            raise ValueError(f"source list changed ({path})")
        for path in sorted(source_paths):
            if digest(project / path) != receipt[path]:
                raise ValueError(f"source changed ({path})")
        contract = output / "mod_reference_assemblies/core"
        pair = (contract / "contract.sha256").read_text(encoding="utf-8-sig").splitlines()
        implementation = implementation.lower()
        if (len(pair) != 2 or pair[0].lower() != implementation
                or digest(output / "Cthangover.dll") != implementation
                or digest(contract / "Cthangover.dll") != pair[1].lower()):
            raise ValueError("the core implementation or reference DLL changed")
        return implementation
    except (OSError, ValueError) as error:
        reason = " ".join(str(error).split())
        raise StaleBenchmarkBase(f"Benchmark base is stale; rebuild it before launch ({reason}).") from None


def checked_main(entry) -> int:
    """Keep freshness failures to one actionable line in every wrapper CLI."""
    try:
        return entry()
    except StaleBenchmarkBase as error:
        print(error, file=sys.stderr)
        return 2
