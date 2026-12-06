from pathlib import Path
import sys
import unittest
from unittest.mock import Mock, patch

import benchmark_live_run as wrapper


class BenchmarkLiveRunTests(unittest.TestCase):
    def test_return_to_menu_uses_scene_instance_even_if_logical_name_is_unchanged(self):
        process = Mock(pid=21640)
        process.poll.return_value = None
        game = {"scene_instance": 3, "scene": "ognishchanin_wilderness"}
        menu = {"scene_instance": 7, "scene": "ognishchanin_wilderness"}
        with patch.object(wrapper, "request", side_effect=[game, {}, game, menu]) as request, \
                patch.object(wrapper.time, "sleep"):
            wrapper.return_to_menu(Path("client"), process)
        self.assertEqual(request.call_args_list[1].args[2], "scene.switch")
        self.assertEqual(request.call_args_list[1].kwargs["scene"], "mainmenu")

    def test_pins_providers_and_passes_additional_mods_to_the_game(self):
        argv = ["benchmark", "--lease-marker", "marker", "--project", ".", "--engine", "godot",
                "--driver", "route.py", "--cold", "--snapshot", "pinned", "--with-mods", "flora,terrain"]
        with (
            patch.object(sys, "argv", argv),
            patch.object(wrapper, "BenchmarkProfile") as profile,
            patch.object(wrapper, "wait_scene"),
            patch.object(wrapper, "close_owned_after_report", return_value=0),
            patch.object(wrapper.subprocess, "run", return_value=Mock(returncode=0)),
        ):
            active = profile.return_value.__enter__.return_value
            active.overlay_usage.return_value = {"bytes": 0}
            active.core_version = "core-version"
            self.assertEqual(wrapper.main(), 0)
        self.assertEqual(profile.call_args.kwargs["cache_directories"], ())
        active.mount_snapshots.assert_called_once_with(Path("pinned"))
        self.assertIn("--with-mods=flora,terrain", active.launch.call_args.args[2])
