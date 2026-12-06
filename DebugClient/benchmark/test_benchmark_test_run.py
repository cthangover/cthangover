"""Protocol paging and close path without starting Godot."""

from pathlib import Path
import subprocess
import unittest
from unittest.mock import Mock, patch

import benchmark_test_run as wrapper


class BenchmarkReportTests(unittest.TestCase):
    def test_consumes_outcomes_over_two_pages_without_an_artifact_fetch(self):
        client = Path("dev_control.py")
        with patch.object(wrapper, "request", side_effect=[
            {"outcomes": [{"test": "test/first"}], "next": 1},
            {"outcomes": [{"test": "test/second"}], "next": None},
        ]) as request:
            rows = list(wrapper.report_pages(client, 17, "fixture", "outcomes", "outcomes", "offset"))
        self.assertEqual([row["test"] for row in rows], ["test/first", "test/second"])
        self.assertEqual(
            [call.kwargs["offset"] for call in request.call_args_list],
            [0, 1],
        )
        self.assertTrue(all(call.args[2] == "tests.results" for call in request.call_args_list))

    def test_non_advancing_cursor_is_not_replayed(self):
        with patch.object(wrapper, "request", return_value={"entries": [], "next": 0}):
            with self.assertRaisesRegex(RuntimeError, "cursor failed"):
                list(wrapper.report_pages(Path("fake.py"), 17, "fixture", "toc", "entries", "after"))

    def test_close_only_starts_normal_shutdown(self):
        process = Mock(pid=17)
        process.poll.return_value = None
        process.wait.return_value = 0
        with patch.object(wrapper, "request", return_value={"accepted": True}) as request:
            self.assertEqual(wrapper.close_owned_after_report(Path("fake.py"), process), 0)
        self.assertEqual(request.call_args.args[2], "app.quit")
        self.assertEqual(set(request.call_args.kwargs), {"operation_id"})
        process.kill.assert_not_called()

    def test_refusal_never_terminates_the_process(self):
        process = Mock(pid=17)
        process.poll.return_value = None
        with patch.object(wrapper, "request", return_value={"accepted": False}):
            with self.assertRaisesRegex(RuntimeError, "refused"):
                wrapper.close_owned_after_report(Path("fake.py"), process)
        process.kill.assert_not_called()

    def test_acknowledged_exit_timeout_cleans_up_but_reports_failure(self):
        process = Mock(pid=17)
        process.poll.return_value = None
        process.wait.side_effect = [subprocess.TimeoutExpired("game", 20), 1]
        with patch.object(wrapper, "request", return_value={"accepted": True}):
            with self.assertRaisesRegex(TimeoutError, "acknowledged shutdown timeout"):
                wrapper.close_owned_after_report(Path("fake.py"), process)
        process.kill.assert_called_once_with()

    def test_deadline_reports_the_case_that_was_still_running(self):
        process = Mock(pid=17)
        process.poll.return_value = None
        progress = {"state": "running", "current": {"test": "lake/optics"}}
        with patch.object(wrapper, "request", return_value=progress), \
                patch.object(wrapper.time, "monotonic", side_effect=[0, 0, 2]), \
                patch.object(wrapper.time, "sleep"):
            with self.assertRaisesRegex(TimeoutError, "lake/optics"):
                wrapper.wait_for_report(Path("fake.py"), process, 1)

    def test_isolated_continuation_keeps_original_timeout_and_replaces_only_blocked_cases(self):
        timeout = {"test": "case/timeout", "status": "timeout"}
        blocked = {"test": "case/next", "status": "error",
                   "message": "not run: environment invalid after timeout or cancellation of case/timeout"}
        recovered = {"test": "case/next", "status": "passed"}
        report = {"status": {"success": False}, "outcomes": [timeout, blocked]}
        continuation = {"outcomes": [recovered]}
        self.assertEqual(wrapper.blocked_cases(report["outcomes"]), ["case/next"])
        wrapper.merge_continuation(report, continuation)
        self.assertEqual(report["outcomes"], [timeout, recovered])
        self.assertEqual((report["status"]["passed"], report["status"]["failed"]), (1, 1))
        self.assertEqual(report["continuations"], [continuation])
        self.assertFalse(report["status"]["success"])


if __name__ == "__main__":
    unittest.main()
