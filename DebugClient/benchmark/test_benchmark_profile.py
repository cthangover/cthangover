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
        first = BenchmarkProfile(self.marker, preset="ultra")
        with first:
            for name in CACHE_DIRECTORIES:
                self.assertEqual((first.data / "mod_cache" / name).resolve(), self.store / name)
            preset = json.loads((first.data / "mod_settings" / "graphics3d_base.json").read_text())
            self.assertEqual(preset["preset"], "graphics3d/ultra")
            (first.data / "report-scratch.json").write_text("private")
            (first.data / "mod_cache" / "assets3d" / "sample").write_text("shared")
            first_run = first.root
            totals = first.overlay_usage()
            self.assertEqual(totals["files"], 2)
            self.assertEqual(totals["native_log_bytes"], 0)
        self.assertFalse(first_run.exists())
        self.assertEqual((self.store / "assets3d" / "sample").read_text(), "shared")
        original = self.store.parent / "saves" / "existing-save.json"
        original.parent.mkdir()
        original.write_text("existing benchmark fixture")

        with BenchmarkProfile(self.marker) as second:
            self.assertNotEqual(first_run, second.root)
            self.assertFalse((second.data / "report-scratch.json").exists())
            self.assertEqual((second.data / "mod_cache" / "assets3d" / "sample").read_text(), "shared")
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
