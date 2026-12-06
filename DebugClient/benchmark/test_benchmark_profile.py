"""Filesystem contracts for the external shared benchmark profile."""

import json
from pathlib import Path
import subprocess
import tempfile
import unittest
from unittest.mock import patch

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
                    profile.launch("godot.exe", self.temp, ["--run-tests"], report_wait=60)
                    command = start.call_args.args[0]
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

    def test_only_cache_directories_can_be_mounted(self):
        with self.assertRaisesRegex(ValueError, "Only these cache"):
            BenchmarkProfile(self.marker, cache_directories=("saves",))


if __name__ == "__main__":
    unittest.main()
