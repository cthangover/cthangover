"""Verify that the route client reads only selected evidence through DebugHost."""

import importlib.util
from pathlib import Path
import unittest
from unittest.mock import patch


source = Path(__file__).resolve().parents[1] / "DebugClient/wilderness_route.py"
spec = importlib.util.spec_from_file_location("wilderness_route", source)
route = importlib.util.module_from_spec(spec)
spec.loader.exec_module(route)


class RouteReportTests(unittest.TestCase):
    def test_reads_route_and_station_documents_then_releases_run(self):
        requests = []

        def debug(pid, request):
            requests.append((pid, request))
            if request["command"] == "tests.results.ack":
                return {"acknowledged": True}
            if request["view"] == "toc":
                return {"entries": [{"kind": "json", "name": "station", "id": 8},
                                    {"kind": "blob", "name": "preview", "id": 9},
                                    {"kind": "json", "name": "route", "id": 12}]}
            return {"truncated": False, "data": {8: {"station": "marsh"}, 12: {"preset": "high"}}[request["id"]]}

        with patch.object(route, "debug", side_effect=debug):
            result = route.route_report(101, "run-1")

        self.assertEqual(result, {"preset": "high", "stations": [{"station": "marsh"}]})
        self.assertEqual([request.get("id") for _, request in requests], [None, 8, 12, None])
        self.assertEqual(requests[-1], (101, {"command": "tests.results.ack", "run_id": "run-1"}))

    def test_reentry_advances_journal_cursor_even_when_a_page_is_empty(self):
        rows = [
            {"next": 5},
            {},
            {"history_truncated": False, "through": 30, "next": 18, "has_more": True, "entries": []},
            {"history_truncated": False, "through": 30, "next": 30, "has_more": False, "entries": [
                {"message": '{"phase":"scene.loading_hidden"}'},
                {"message": '{"phase":"scene.entry_frames"}'},
                {"message": '{"phase":"terrain.background_scatter"}'},
            ]},
        ]
        with patch.object(route, "debug", side_effect=rows) as debug:
            result = route.reenter(101)

        self.assertEqual(len(result), 3)
        request = debug.call_args.args[1]
        self.assertEqual((request["since"], request["through"]), (18, 30))


if __name__ == "__main__":
    unittest.main()
