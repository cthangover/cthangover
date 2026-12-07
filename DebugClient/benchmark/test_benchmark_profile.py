"""Filesystem contracts for the external shared benchmark profile."""

import json
import io
from contextlib import redirect_stderr
import os
from pathlib import Path
import subprocess
import tempfile
import unittest
from unittest.mock import patch

from benchmark_build import BUILD_INPUTS, checked_main, digest, verify_benchmark_core
from benchmark_profile import BenchmarkProfile, CACHE_DIRECTORIES, DEFAULT_WARM_PROFILE


class BenchmarkProfileTests(unittest.TestCase):
    def setUp(self):
        temporary = tempfile.TemporaryDirectory()
        self.addCleanup(temporary.cleanup)
        self.temp = Path(temporary.name).resolve()
        self.store = self.temp / DEFAULT_WARM_PROFILE / "cthangover" / "mod_cache"
        (self.store / "assets3d").mkdir(parents=True)
        self.marker = self.temp / ".lock" / "review-owner"
        self.marker.parent.mkdir()
        self.marker.write_text("benchmark 1 nonce", encoding="utf-8")
        self.addCleanup(patch.stopall)
        patch("benchmark_profile.tempfile.gettempdir", return_value=str(self.temp)).start()
        self.source = self.temp / "Core" / "Example.cs"
        self.source.parent.mkdir()
        self.source.write_bytes(b"fixture source")
        for name in BUILD_INPUTS:
            (self.temp / name).write_bytes(b"fixture input")
        self.output = self.temp / ".godot/mono/temp/bin/Debug"
        contract = self.output / "mod_reference_assemblies/core"
        contract.mkdir(parents=True)
        self.implementation = self.output / "Cthangover.dll"
        self.implementation.write_bytes(b"implementation")
        self.reference = contract / "Cthangover.dll"
        self.reference.write_bytes(b"reference")
        (contract / "contract.sha256").write_text(f"{digest(self.implementation)}\n{digest(self.reference)}\n")
        self.build_receipt = self.output / "core-build-receipt.sha256"
        platform = "windows" if os.name == "nt" else "unix"
        hashes = [f"{digest(self.temp / name)}|{name}" for name in (*BUILD_INPUTS, "Core/Example.cs")]
        self.build_receipt.write_text("\n".join([digest(self.implementation), platform, *hashes]) + "\n")

    def test_isolate_outputs_and_keep_the_same_cache_next_run(self):
        (self.store / "assets3d" / "sample").write_text("shared")
        first = BenchmarkProfile(self.marker, preset="ultra")
        with first:
            self.assertEqual(first.seed, self.store)
            private_cache = first.data / "mod_cache" / "assets3d"
            private_cache.mkdir()
            preset = json.loads((first.data / "mod_settings" / "graphics3d_base.json").read_text())
            self.assertEqual(preset["preset"], "graphics3d/ultra")
            (first.data / "report-scratch.json").write_text("private")
            (private_cache / "sample").write_text("private")
            first_run = first.root
            totals = first.overlay_usage()
            self.assertEqual(totals["files"], 3)
            self.assertEqual(totals["native_log_bytes"], 0)
            self.assertEqual(totals["model_cache_bytes"], 7)
        self.assertFalse(first_run.exists())
        self.assertEqual((self.store / "assets3d" / "sample").read_text(), "shared")
        original = self.store.parent / "saves" / "existing-save.json"
        original.parent.mkdir()
        original.write_text("existing benchmark fixture")

        with BenchmarkProfile(self.marker) as second:
            self.assertNotEqual(first_run, second.root)
            self.assertFalse((second.data / "report-scratch.json").exists())
            self.assertFalse((second.data / "mod_cache" / "assets3d" / "sample").exists())
            self.assertEqual((second.seed / "assets3d" / "sample").read_text(), "shared")
            self.assertFalse((second.data / "saves").exists())
        self.assertEqual(original.read_text(), "existing benchmark fixture")

    def test_checks_fence_and_preserves_a_running_overlay(self):
        profile = BenchmarkProfile(self.marker)
        with self.assertRaisesRegex(RuntimeError, "is still alive"):
            with profile:
                private = profile.root
                with patch("benchmark_profile.subprocess.Popen") as start:
                    process = start.return_value
                    process.poll.return_value = None
                    process.pid = 29182
                    profile.launch("godot.exe", self.temp, ["--run-tests"],
                                   engine_arguments=("--windowed", "--resolution", "1600x900"), report_wait=60)
                    command = start.call_args.args[0]
                    separator = command.index("--")
                    self.assertIn("1600x900", command[:separator])
                    self.assertIn("--window-resolution=1600x900", command[separator + 1:])
                    self.assertIn("--test-results-in-memory", command)
                    self.assertIn("--test-report-wait=60", command)
                    self.assertIn("--development-control", command)
                    self.assertIn("--test-log-files=off", command)
                    self.assertEqual(start.call_args.kwargs["env"]["APPDATA"], str(private / "roaming"))
                    self.assertEqual(start.call_args.kwargs["env"]["CTHANGOVER_READONLY_CACHE"], str(self.store))
                    self.assertEqual(start.call_args.kwargs["stdout"], subprocess.DEVNULL)
        self.assertTrue(private.exists())
        receipt = self.marker.with_name(self.marker.name + ".benchmark-process.json")
        self.assertEqual(json.loads(receipt.read_text())["pid"], 29182)
        profile.process.poll.return_value = 0
        profile.__exit__(None, None, None)
        self.assertFalse(private.exists())
        self.assertFalse(receipt.exists())

    def test_cold_profile_cannot_populate_shared_cache(self):
        with BenchmarkProfile(self.marker, cache_directories=()) as cold:
            private = cold.root
            cache = cold.data / "mod_cache" / "assets3d"
            cache.mkdir()
            (cache / "sample").write_text("private")
        self.assertFalse(private.exists())
        self.assertFalse((self.store / "assets3d" / "sample").exists())

    def test_explicit_conditioning_moves_complete_pairs_and_leaves_existing_keys(self):
        with BenchmarkProfile(self.marker) as profile:
            local = profile.data / "mod_cache"
            assembly = local / "assemblies" / "mod_0123456789abcdef.dll"
            assembly.parent.mkdir()
            assembly.write_bytes(b"assembly")
            assembly.with_suffix(".pdb").write_bytes(b"symbols")
            (assembly.parent / "other_0123456789abcdef.dll").write_bytes(b"incomplete")
            page = local / "assets3d-pages" / ("a" * 64)
            page.parent.mkdir()
            page.write_bytes(b"new")
            old_page = self.store / "assets3d-pages" / page.name
            old_page.parent.mkdir()
            old_page.write_bytes(b"old")
            with patch("benchmark_profile.subprocess.Popen") as start:
                process = start.return_value
                process.pid = 29183
                process.poll.return_value = None
                profile.launch("godot.exe", self.temp, ())
                with self.assertRaisesRegex(RuntimeError, "stopped process"):
                    profile.populate_seed()
                process.poll.return_value = 0
                self.assertEqual(profile.populate_seed(), 15)
            self.assertEqual(old_page.read_bytes(), b"old")
            self.assertFalse(assembly.exists())
            self.assertEqual((self.store / "assemblies" / assembly.name).read_bytes(), b"assembly")
            self.assertFalse((self.store / "assemblies" / "other_0123456789abcdef.dll").exists())

    def test_changed_lease_never_launches(self):
        with BenchmarkProfile(self.marker) as profile:
            self.marker.write_text("other owner", encoding="utf-8")
            with patch("benchmark_profile.subprocess.Popen") as start:
                with self.assertRaisesRegex(RuntimeError, "lease no longer"):
                    profile.launch("godot.exe", self.temp, ())
                start.assert_not_called()

    def test_receipt_requires_matching_sources_and_both_libraries(self):
        self.assertEqual(verify_benchmark_core(self.temp), digest(self.implementation))
        extra = self.source.with_name("New.cs")
        extra.write_bytes(b"an untracked input")
        self.assertRejectedBeforeLaunch("source list changed")
        extra.unlink()
        for path, error in ((self.source, "source changed"), (self.implementation, "DLL changed"),
                            (self.reference, "DLL changed"), (self.build_receipt, "core-build-receipt")):
            with self.subTest(path=path):
                original = path.read_bytes()
                if path == self.build_receipt:
                    path.unlink()
                else:
                    path.write_bytes(b"changed")
                self.assertRejectedBeforeLaunch(error)
                path.write_bytes(original)

    def assertRejectedBeforeLaunch(self, reason):
        with BenchmarkProfile(self.marker) as profile, patch("benchmark_profile.subprocess.Popen") as start:
            errors = io.StringIO()
            with redirect_stderr(errors):
                result = checked_main(lambda: profile.launch("godot.exe", self.temp, ()))
            self.assertEqual(result, 2)
            self.assertEqual(len(errors.getvalue().splitlines()), 1)
            self.assertIn("Benchmark base is stale; rebuild it before launch", errors.getvalue())
            self.assertIn(reason, errors.getvalue())
            start.assert_not_called()
            self.assertIsNone(profile.receipt)

    def test_native_entries_are_protected_and_do_not_count_as_private_writes(self):
        if os.name != "nt" and os.geteuid() == 0:
            self.skipTest("Root is not subject to read-only file permissions")
        engine = self.temp / "godot.exe"
        engine.write_bytes(b"engine")
        with patch("benchmark_profile.subprocess.Popen") as start:
            start.return_value.poll.return_value = 0
            start.return_value.pid = 29184
            with BenchmarkProfile(self.marker, condition_native=True) as prime:
                prime.launch(engine, self.temp, ())
                native = prime.data / "vulkan" / "pipelines.forward_plus.test.cache"
                native.parent.mkdir()
                native.write_bytes(b"driver")
                terrain = prime.data / "mod_cache" / "terrain" / "meshes" / ("a" * 64 + ".bin")
                terrain.parent.mkdir(parents=True)
                terrain.write_bytes(b"mesh")
                terrain.with_suffix(".bin.sha256").write_bytes(b"receipt")
                self.assertEqual(prime.populate_seed(), 17)
                cached = prime.native_seed / "vulkan" / native.name
                before = cached.stat().st_mtime_ns
            with BenchmarkProfile(self.marker) as warm:
                warm.launch(engine, self.temp, ())
                mounted = warm.data / "vulkan" / cached.name
                self.assertTrue(mounted.samefile(cached))
                with self.assertRaises(PermissionError):
                    mounted.write_bytes(b"driver refused")
                self.assertEqual(warm.overlay_usage()["vulkan_cache_bytes"], 0)
                self.assertEqual(warm.overlay_usage()["vulkan_seed_bytes"], 6)
            self.assertFalse(mounted.exists())
            self.assertEqual(cached.stat().st_mtime_ns, before)
            self.assertEqual(cached.read_bytes(), b"driver")
            self.assertTrue((self.store / "terrain" / "meshes" / terrain.name).is_file())
            cached.chmod(0o600)

    def test_only_cache_directories_can_be_mounted(self):
        with self.assertRaisesRegex(ValueError, "Only these cache"):
            BenchmarkProfile(self.marker, cache_directories=("saves",))


if __name__ == "__main__":
    unittest.main()
