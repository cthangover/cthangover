from pathlib import Path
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
