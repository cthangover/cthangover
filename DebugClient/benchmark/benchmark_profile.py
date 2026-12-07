"""One leased benchmark cache and disposable user data for an owned Godot process.

The caller holds the shared Windows host lease, checks for another Godot window,
and closes the owned game through DebugHost before leaving the profile.
"""

from __future__ import annotations

import filecmp
import hashlib
import json
import os
from pathlib import Path
import re
import shutil
import stat
import subprocess
import tempfile
from benchmark_build import verify_benchmark_core
from benchmark_native_cache import detach_readonly_link


CACHE_DIRECTORIES = ("assemblies", "test_assemblies", "assets3d", "assets3d-pages", "terrain")
NATIVE_DIRECTORIES = ("shader_cache", "vulkan")
DEFAULT_WARM_PROFILE = "cthangover-ognishchanin-startup-profile-20261202"
GRAPHICS_PRESETS = ("low", "medium", "high", "ultra")
TEST_REPORT_MODES = ("all", "errors", "off")


def is_reparse(path: Path) -> bool:
    info = path.lstat()
    return stat.S_ISLNK(info.st_mode) or bool(
        getattr(info, "st_file_attributes", 0) & stat.FILE_ATTRIBUTE_REPARSE_POINT
    )


def real_directory(path: Path) -> Path:
    if is_reparse(path) or not path.is_dir():
        raise ValueError(f"Expected a real directory, got {path}")
    return path.resolve(strict=True)


def junction(target: Path, source: Path) -> None:
    if os.name == "nt":
        # PowerShell quotes paths as arguments to New-Item, without shell interpolation.
        environment = dict(os.environ, CTH_BENCHMARK_LINK=str(target), CTH_BENCHMARK_TARGET=str(source))
        subprocess.run(
            [
                "powershell.exe", "-NoProfile", "-NonInteractive", "-Command",
                "$ErrorActionPreference='Stop'; "
                "New-Item -ItemType Junction -Path $env:CTH_BENCHMARK_LINK "
                "-Target $env:CTH_BENCHMARK_TARGET | Out-Null",
            ],
            env=environment,
            check=True,
        )
    else:
        target.symlink_to(source, target_is_directory=True)


def detach_junction(target: Path, source: Path) -> None:
    if not is_reparse(target) or target.resolve(strict=True) != source:
        raise RuntimeError(f"Refusing to delete an unexpected cache mount: {target}")
    if os.name == "nt":
        os.rmdir(target)
    else:
        target.unlink()


class BenchmarkProfile:
    """Isolate session state and reuse the existing benchmark model/assembly cache."""

    def __init__(
        self,
        lease_marker: Path,
        *,
        warm_profile: Path | None = None,
        preset: str = "high",
        cache_directories: tuple[str, ...] = CACHE_DIRECTORIES,
        condition_native: bool = False,
    ) -> None:
        self.lease_marker = lease_marker
        self.warm_profile = warm_profile
        if preset not in GRAPHICS_PRESETS:
            raise ValueError(f"Unknown graphics preset: {preset}")
        self.preset = preset
        if len(set(cache_directories)) != len(cache_directories) or any(
            name not in CACHE_DIRECTORIES for name in cache_directories
        ):
            raise ValueError(f"Only these cache directories may be shared: {CACHE_DIRECTORIES}")
        self.cache_directories = cache_directories
        self.condition_native = condition_native
        self.mounts: list[tuple[Path, Path]] = []
        self.root: Path | None = None
        self.data: Path | None = None
        self.process: subprocess.Popen | None = None
        self.receipt: Path | None = None
        self.seed: Path | None = None
        self.native_seed: Path | None = None
        self.native_links: dict[Path, Path] = {}

    def _lease(self) -> str:
        # Keep ownership with the caller; this wrapper never creates/releases the host lease.
        if (self.lease_marker.parent.name != ".lock" or is_reparse(self.lease_marker.parent)
                or is_reparse(self.lease_marker)):
            raise ValueError("A regular marker inside the shared .lock is required.")
        token = self.lease_marker.read_text(encoding="utf-8").strip()
        if not token:
            raise ValueError("The host lease marker is empty.")
        return token

    def __enter__(self) -> BenchmarkProfile:
        if self.root is not None or self.process is not None:
            raise RuntimeError("One BenchmarkProfile object owns one process.")
        self._lease_token = self._lease()
        home = Path(tempfile.gettempdir()).resolve(strict=True)
        store = None
        if self.cache_directories:
            warm = self.warm_profile or (home / DEFAULT_WARM_PROFILE)
            if not warm.is_absolute() or warm.parent.resolve(strict=True) != home:
                raise ValueError("Choose a dedicated benchmark profile directly under OS TEMP.")
            warm.mkdir(exist_ok=True)
            data_home = real_directory(warm) / "cthangover"
            data_home.mkdir(exist_ok=True)
            store = real_directory(data_home) / "mod_cache"
            store.mkdir(exist_ok=True)
            store = real_directory(store)
            for name in self.cache_directories:
                shared = store / name
                if shared.exists():
                    real_directory(shared)

        self.root = Path(tempfile.mkdtemp(prefix="cthangover-benchmark-run-", dir=home))
        self.data = self.root / "roaming" / "cthangover"
        try:
            caches = self.data / "mod_cache"
            caches.mkdir(parents=True)
            preset = f"graphics3d/{self.preset}"
            settings = self.data / "mod_settings"
            settings.mkdir()
            (settings / "graphics3d_base.json").write_text(
                json.dumps({"preset": preset, "state": json.dumps({"Preset": preset})}),
                encoding="utf-8",
            )
            self.seed = store
            (self.root / "local").mkdir()
            (self.root / "temp").mkdir()
            return self
        except BaseException:
            self._cleanup()
            raise

    def mount_snapshots(self, source: Path) -> None:
        """Mount caller-pinned mod providers into this run without copying them."""
        if self.data is None or self.process is not None:
            raise RuntimeError("Pin providers inside the profile before launching Godot.")
        store = real_directory(source)
        target = self.data / "mods"
        target.mkdir(exist_ok=True)
        for directory in sorted(store.iterdir()):
            if not directory.is_dir():
                continue
            provider = real_directory(directory)
            if not (provider / "manifest.json").is_file():
                raise ValueError(f"No manifest in pinned provider: {provider}")
            mount = target / provider.name
            junction(mount, provider)
            self.mounts.append((mount, provider))

    def launch(
        self,
        executable: str | Path,
        project: Path,
        user_arguments: list[str] | tuple[str, ...],
        *,
        engine_arguments: list[str] | tuple[str, ...] = ("--windowed",),
        report_wait: int | None = None,
        logs: str = "off",
        native_log: Path | None = None,
        stdout=subprocess.DEVNULL,
        stderr=subprocess.DEVNULL,
    ) -> subprocess.Popen:
        """Launch once; reports remain in-game. An optional native log is caller-owned."""
        if self.root is None or self.data is None:
            raise RuntimeError("Enter the benchmark profile before launch.")
        if self.process is not None:
            raise RuntimeError("Use a new private overlay for the next process.")
        if self._lease() != self._lease_token:
            raise RuntimeError("The host lease no longer belongs to this run.")
        if logs not in TEST_REPORT_MODES:
            raise ValueError(f"Unknown managed log mode: {logs}")
        if "--" in engine_arguments or "--" in user_arguments or any(
            arg.split("=", 1)[0] in ("--path", "--log-file") for arg in engine_arguments
        ):
            raise ValueError("The wrapper owns the project and native-log arguments.")

        self.core_version = verify_benchmark_core(project)
        command = [str(executable), "--path", str(project), *engine_arguments]
        if native_log is not None:
            command.extend(("--log-file", str(native_log)))
        command.extend(("--", *user_arguments))
        if "--windowed" in engine_arguments and "--resolution" in engine_arguments:
            resolution = engine_arguments[engine_arguments.index("--resolution") + 1]
            command.append(f"--window-resolution={resolution}")
        if report_wait is not None:
            if type(report_wait) is not int or not 1 <= report_wait <= 600:
                raise ValueError("The report wait must be between 1 and 600 seconds.")
            owned = {"--test-results-in-memory", "--test-report-wait", "--test-log-files", "--no-development-control"}
            switches = {arg.split("=", 1)[0] for arg in user_arguments}
            if switches & owned:
                raise ValueError("The wrapper owns in-memory test reporting and requires DebugHost.")
            if "--development-control" not in switches:
                command.append("--development-control")
            command.extend(
                ("--test-results-in-memory", f"--test-report-wait={report_wait}", f"--test-log-files={logs}")
            )
        # Windows and Linux Godot both attach the project custom user directory
        # to their platform-specific base. Clear the inherited TestRunner context:
        # partial test metadata incorrectly binds this standalone launch.
        environment = {key: value for key, value in os.environ.items()
                       if not key.startswith("CTHANGOVER_TEST_") and key != "CTHANGOVER_READONLY_CACHE"}
        if self.seed is not None:
            environment["CTHANGOVER_READONLY_CACHE"] = str(self.seed)
        environment.update(
            APPDATA=str(self.root / "roaming"),
            LOCALAPPDATA=str(self.root / "local"),
            XDG_DATA_HOME=str(self.root / "roaming"),
            XDG_CACHE_HOME=str(self.root / "local"),
            CTHANGOVER_DATA_HOME=str(self.root / "roaming"),
            TEMP=str(self.root / "temp"),
            TMP=str(self.root / "temp"),
            TMPDIR=str(self.root / "temp"),
        )
        self._mount_native_seed(Path(executable))
        receipt = self.lease_marker.with_name(self.lease_marker.name + ".benchmark-process.json")
        # A pending record fences the gap between creating the game and publishing
        # its PID. The lease verifier retains the lock on an uncertain live process.
        with receipt.open("x", encoding="utf-8") as stream:
            json.dump({"state": "starting", "launcher": os.getpid()}, stream)
        self.receipt = receipt
        self.process = subprocess.Popen(command, cwd=project, env=environment, stdout=stdout, stderr=stderr)
        receipt.write_text(json.dumps({"state": "started", "pid": self.process.pid}), encoding="utf-8")
        return self.process

    def _mount_native_seed(self, executable: Path) -> None:
        if self.seed is None or not executable.is_file() or (os.name != "nt" and os.geteuid() == 0):
            return
        binary = executable.resolve()
        signature = binary.stat()
        revision = (str(binary), signature.st_size, signature.st_mtime_ns)
        # Godot also validates the Vulkan blob against its device, driver and pipeline UUID.
        key = hashlib.sha256(repr(revision).encode()).hexdigest()[:24]
        self.native_seed = self.seed / "native-rd" / key
        if self.condition_native or not self.native_seed.exists():
            return
        real_directory(self.native_seed.parent)
        real_directory(self.native_seed)
        for category in NATIVE_DIRECTORIES:
            directory = self.native_seed / category
            for entry in native_entries(directory):
                if entry.stat().st_mode & stat.S_IWRITE:
                    continue
                private = self.data / category / entry.relative_to(directory)
                private.parent.mkdir(parents=True, exist_ok=True)
                os.link(entry, private)
                self.native_links[private] = entry

    def _populate_native_seed(self) -> int:
        if self.native_seed is None:
            return 0
        count = 0
        for category in NATIVE_DIRECTORIES:
            directory = self.data / category
            for entry in native_entries(directory):
                if entry in self.native_links:
                    continue
                destination = self.native_seed / category / entry.relative_to(directory)
                store = self.seed
                for part in destination.parent.relative_to(self.seed).parts:
                    store /= part
                    store.mkdir(exist_ok=True)
                    real_directory(store)
                if destination.exists():
                    if (is_reparse(destination) or not destination.is_file()
                            or filecmp.cmp(entry, destination, shallow=False)):
                        continue
                    detach_readonly_link(destination)
                size = entry.stat().st_size
                entry.rename(destination)
                destination.chmod(stat.S_IREAD if os.name == "nt" else 0o400)
                count += size
        return count

    def populate_seed(self) -> int:
        """Teach the seed new immutable keys after an explicitly requested conditioning run."""
        if self.seed is None or self.data is None or self.process is None or self.process.poll() is None:
            raise RuntimeError("Cache conditioning requires a stopped process and an active warm profile.")
        if self._lease() != self._lease_token:
            raise RuntimeError("The host lease no longer belongs to this run.")
        source = self.data / "mod_cache"
        count = 0
        for category in self.cache_directories:
            local = source / category
            if not local.is_dir() or is_reparse(local):
                continue
            for path in local.rglob("*"):
                if path.is_symlink() or not path.is_file() or is_reparse(path):
                    continue
                if any(is_reparse(parent) for parent in path.parents if parent != local and local in parent.parents):
                    continue
                pair = cache_artifacts(category, path)
                if not pair or any(not item.is_file() or is_reparse(item) for item in pair):
                    continue
                targets = [self.seed / category / item.relative_to(local) for item in pair]
                # An existing payload is immutable. A leftover unpublished sidecar
                # is also left for the owner to inspect instead of being overwritten.
                if any(item.exists() or item.is_symlink() for item in targets):
                    continue
                for item, target in zip(pair, targets):
                    directory = self.seed
                    for part in target.parent.relative_to(self.seed).parts:
                        directory /= part
                        directory.mkdir(exist_ok=True)
                        real_directory(directory)
                    size = item.stat().st_size
                    item.rename(target)
                    count += size
        return count + self._populate_native_seed()

    def overlay_usage(self) -> dict[str, int]:
        """Count private files only, leaving the shared caches out of the scan."""
        if self.root is None:
            raise RuntimeError("The benchmark profile has already been removed.")
        totals = {"files": 0, "bytes": 0, "native_log_bytes": 0, "managed_log_bytes": 0, "report_bytes": 0,
                  "capture_bytes": 0, "assembly_cache_bytes": 0, "model_cache_bytes": 0, "page_cache_bytes": 0,
                  "terrain_cache_bytes": 0, "shader_cache_bytes": 0, "vulkan_cache_bytes": 0,
                  "shader_seed_bytes": 0, "vulkan_seed_bytes": 0}
        for path, target in self.native_links.items():
            field = "shader_seed_bytes" if "shader_cache" in path.relative_to(self.data).parts else "vulkan_seed_bytes"
            totals[field] += target.stat().st_size
        for path, folders, files in os.walk(self.root):
            directory = Path(path)
            folders[:] = [name for name in folders if not is_reparse(directory / name)]
            for name in files:
                file = directory / name
                if file in self.native_links or is_reparse(file):
                    continue
                size = file.stat().st_size
                totals["files"] += 1
                totals["bytes"] += size
                parts = file.relative_to(self.root).parts
                if name.startswith("godot") and name.endswith(".log") and directory.name == "logs":
                    totals["native_log_bytes"] += size
                elif name.startswith("cthangover") and ".log" in name:
                    totals["managed_log_bytes"] += size
                elif "mod_tests" in parts:
                    totals["report_bytes"] += size
                elif "mod_cache" in parts[:-1]:
                    category = parts[parts.index("mod_cache") + 1]
                    if category in ("assemblies", "test_assemblies"):
                        totals["assembly_cache_bytes"] += size
                    elif category == "assets3d":
                        totals["model_cache_bytes"] += size
                    elif category == "assets3d-pages":
                        totals["page_cache_bytes"] += size
                    elif category == "terrain":
                        totals["terrain_cache_bytes"] += size
                elif file.suffix.lower() in (".png", ".jpg", ".jpeg") and "mod_test_sandbox" in parts:
                    totals["capture_bytes"] += size
                elif "shader_cache" in parts:
                    totals["shader_cache_bytes"] += size
                elif "vulkan" in parts:
                    totals["vulkan_cache_bytes"] += size
        return totals

    def _cleanup(self) -> None:
        if self.root is None:
            return
        if is_reparse(self.root) or not self.root.is_dir():
            raise RuntimeError(f"Refusing to delete an unexpected profile: {self.root}")
        while self.mounts:
            detach_junction(*self.mounts[-1])
            self.mounts.pop()
        for path, target in self.native_links.items():
            if is_reparse(path) or not path.samefile(target):
                raise RuntimeError(f"Refusing to delete an unexpected native cache link: {path}")
            detach_readonly_link(path)
        self.native_links.clear()
        shutil.rmtree(self.root)
        self.root = None

    def __exit__(self, _type, _value, _traceback) -> None:
        if self.process is not None and self.process.poll() is None:
            raise RuntimeError(
                f"Owned benchmark PID {self.process.pid} is still alive; keeping temporary data at {self.root}."
            )
        self._cleanup()
        if self.receipt is not None and self._lease() == self._lease_token:
            self.receipt.unlink()
            self.receipt = None


def cache_artifacts(category: str, path: Path) -> tuple[Path, ...]:
    if category in ("assemblies", "test_assemblies") and path.suffix == ".dll":
        if re.search(r"_[a-f0-9]{16}\.dll$", path.name, re.IGNORECASE):
            return path.with_suffix(".pdb"), path
        if category == "assemblies" and re.search(r"_dll_[a-f0-9]{16}_.*\.dll$", path.name, re.IGNORECASE):
            return (path,)
    if category == "assets3d" and re.fullmatch(r"[a-f0-9]{64}\.scn", path.name, re.IGNORECASE):
        return path.with_suffix(".scn.json"), path
    if category == "assets3d-pages" and re.fullmatch(r"[a-f0-9]{64}", path.name, re.IGNORECASE):
        return (path,)
    if category == "terrain" and re.fullmatch(r"[a-f0-9]{64}\.(bin|mask|png)", path.name, re.IGNORECASE):
        if path.parent.name == "biome_surface" and path.suffix == ".mask":
            return (path,)
        if (path.parent.name, path.suffix) in (("meshes", ".bin"), ("impostors", ".png")):
            return path.with_suffix(path.suffix + ".sha256"), path
    return ()


def native_entries(directory: Path):
    if not directory.exists():
        return
    real_directory(directory)
    for path, folders, files in os.walk(directory):
        current = Path(path)
        folders[:] = [name for name in folders if not is_reparse(current / name)]
        for name in files:
            entry = current / name
            if name.endswith(".cache") and not is_reparse(entry) and entry.is_file():
                yield entry
