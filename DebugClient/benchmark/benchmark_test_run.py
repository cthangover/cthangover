#!/usr/bin/env python3
"""Run startup tests on the leased host and return only the selected protocol metadata."""

from __future__ import annotations

import argparse
import json
from pathlib import Path
import os
import subprocess
import sys
import time
import uuid

from benchmark_build import checked_main
from benchmark_profile import BenchmarkProfile, CACHE_DIRECTORIES, GRAPHICS_PRESETS, TEST_REPORT_MODES

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))


def request(client, pid, command, **arguments):
    payload = {"command": command, **arguments}
    result = subprocess.run(
        [sys.executable, "-B", str(client), "--pid", str(pid), "--connect-timeout", "2", "raw", "-"],
        input=json.dumps(payload),
        encoding="utf-8",
        env={**os.environ, "PYTHONIOENCODING": "utf-8"},
        capture_output=True,
        timeout=10,
    )
    if not result.stdout:
        raise OSError(result.stderr.strip() or f"DebugHost client exited {result.returncode}")
    reply = json.loads(result.stdout)
    if not reply.get("ok"):
        raise RuntimeError(reply.get("error") or reply.get("result") or "DebugHost rejected the request")
    return reply["result"]


def wait_for_report(client, process, seconds):
    deadline = time.monotonic() + seconds
    status = None
    while time.monotonic() < deadline:
        if process.poll() is not None:
            raise RuntimeError(f"Godot exited {process.returncode} before delivering a test report.")
        try:
            status = request(client, process.pid, "tests.status")
        except (OSError, ValueError, subprocess.TimeoutExpired):
            # The pipe can open after startup or be briefly unavailable during test
            # compilation. Do not retry a rejected command after a protocol reply.
            time.sleep(1)
            continue
        if status["state"] == "completed":
            return status
        time.sleep(1)
    last_progress = json.dumps(status, ensure_ascii=True) if status is not None else "unavailable"
    raise TimeoutError(f"No completed in-memory test report within the host block. Last progress: {last_progress}")


def report_pages(client, pid, run_id, view, rows, cursor_key, *, channel=None):
    cursor = 0
    while cursor is not None:
        fields = {"run_id": run_id, "view": view, "limit": 30, cursor_key: cursor}
        page = (channel.read_report(pid, {"command": "tests.results", **fields})
                if channel is not None else request(client, pid, "tests.results", **fields))
        yield from page[rows]
        next_cursor = page.get("next")
        if next_cursor is not None and next_cursor <= cursor:
            raise RuntimeError(f"The {view} cursor failed to advance.")
        cursor = next_cursor


def close_owned_after_report(client, process):
    if process.poll() is not None:
        return process.returncode
    operation = str(uuid.uuid4())
    try:
        receipt = request(client, process.pid, "app.quit", operation_id=operation)
    except (OSError, ValueError, subprocess.TimeoutExpired) as error:
        # Legacy startup may close on its own after acknowledgement. If it stays
        # live, recover the original operation instead of sending a second request.
        try:
            return process.wait(timeout=8)
        except subprocess.TimeoutExpired:
            receipt = request(client, process.pid, "operation.status", operation_id=operation)
            if not receipt.get("response", {}).get("result", {}).get("accepted", False):
                raise RuntimeError("The original shutdown operation did not confirm acceptance.") from error
    if "accepted" in receipt and not receipt["accepted"]:
        raise RuntimeError("The game refused normal app.quit.")
    try:
        return process.wait(timeout=20)
    except subprocess.TimeoutExpired as error:
        if process.poll() is None:
            process.kill()
        process.wait(timeout=12)
        raise TimeoutError(f"Owned benchmark PID {process.pid} exceeded the acknowledged shutdown timeout.") from error


def arguments():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--lease-marker", type=Path, required=True)
    parser.add_argument("--project", type=Path, required=True)
    parser.add_argument("--engine", type=Path, required=True)
    cache = parser.add_mutually_exclusive_group()
    cache.add_argument("--warm-profile", type=Path)
    cache.add_argument("--cold", action="store_true", help="Use private caches and delete them after exit.")
    parser.add_argument("--populate-cache", action="store_true", help="Publish new immutable keys after this conditioning run.")
    parser.add_argument("--export-report", action="store_true", help="Enable temporary file export for a paired measurement.")
    parser.add_argument("--snapshot", type=Path)
    parser.add_argument("--preset", default="high", choices=GRAPHICS_PRESETS)
    parser.add_argument("--game", required=True)
    parser.add_argument("--fixture", required=True)
    parser.add_argument("--suite", required=True)
    selection = parser.add_mutually_exclusive_group()
    selection.add_argument("--filter")
    selection.add_argument("--filter-file", type=Path)
    parser.add_argument("--report-wait", type=int, default=60)
    parser.add_argument("--run-timeout", type=int, default=310)
    parser.add_argument("--logs", default="off", choices=TEST_REPORT_MODES)
    parser.add_argument("--native-log", type=Path)
    parser.add_argument("--toc", action="store_true", help="Include attachment metadata, without blobs.")
    parser.add_argument("--sheet", type=Path, help="Build one JPEG from selected report attachments.")
    parser.add_argument("--shot", action="append", default=[], help="Exact name of an image attachment for --sheet.")
    parser.add_argument("--resume-blocked", action="store_true",
                        help="After isolation is lost, retry only blocked cases in a fresh owned test process.")
    args = parser.parse_args()
    if args.cold and args.populate_cache:
        parser.error("--populate-cache requires a shared seed")
    if args.sheet and not 1 <= len(args.shot) <= 12 or args.shot and not args.sheet:
        parser.error("--sheet requires 1–12 --shot selections")
    if args.sheet and args.resume_blocked:
        parser.error("Choose a single run when collecting selected images")
    return args


def run_once(args, selection, run_timeout):
    game = [
        f"--game={args.game}", "--new", f"--itest={args.fixture}", "--run-tests",
        f"--mod={args.suite}", "--no-hot-reload",
    ]
    if selection:
        game.append(f"--test-filter={selection}")
    if args.export_report:
        game.append("--test-report-export")
    client = args.project / "DebugClient" / "dev_control.py"
    if not client.is_file():
        raise ValueError(f"Missing DebugHost client: {client}")

    directories = () if args.cold else CACHE_DIRECTORIES
    with BenchmarkProfile(args.lease_marker, warm_profile=args.warm_profile, preset=args.preset,
                          cache_directories=directories, condition_native=args.populate_cache) as profile:
        if args.snapshot:
            profile.mount_snapshots(args.snapshot)
        process = profile.launch(
            args.engine,
            args.project,
            game,
            engine_arguments=("--windowed", "--resolution", "1440x900", "res://scenes/menu/launcher.tscn"),
            report_wait=args.report_wait,
            logs=args.logs,
            native_log=args.native_log,
        )
        report = None
        try:
            status = wait_for_report(client, process, run_timeout)
            run_id = status["run_id"]
            from dev_control import PipeSession

            with PipeSession(process.pid) as channel:
                outcomes = list(report_pages(client, process.pid, run_id, "outcomes", "outcomes", "offset",
                                             channel=channel))
                report = {"status": status, "outcomes": outcomes}
                if args.toc:
                    report["toc"] = list(report_pages(client, process.pid, run_id, "toc", "entries", "after",
                                                       channel=channel))
                if args.sheet:
                    from report_sheet import image_attachments

                    chunk_size = 512 * 1024 if channel.supports_large_chunks else 32 * 1024
                    pictures = list(image_attachments(channel.read_report, process.pid, run_id, set(args.shot),
                                                      chunk_size=chunk_size))
            if args.sheet:
                from report_sheet import write_sheet

                if {name for name, _ in pictures} != set(args.shot):
                    raise ValueError("The report does not contain every selected image")
                write_sheet(pictures, args.sheet)
            # The caller-side copy survives acknowledging the process-local report.
            acknowledgement = request(
                client, process.pid, "tests.results.ack", run_id=run_id, operation_id=str(uuid.uuid4())
            )
            if not acknowledgement["acknowledged"]:
                raise RuntimeError(f"Mod-test report {run_id} was not released.")
        finally:
            try:
                code = close_owned_after_report(client, process)
            finally:
                if report is not None:
                    summary = {"status": report.pop("status")}
                    if process.poll() is not None:
                        summary["private_profile_before_cleanup"] = profile.overlay_usage()
                        summary["core_version"] = profile.core_version
                        summary["process_exit"] = process.returncode
                        if args.populate_cache and process.returncode == 0:
                            summary["seed_published_bytes"] = profile.populate_seed()
                    report = {**summary, **report}
        return report, code


def blocked_cases(outcomes):
    return [case["test"] for case in outcomes
            if case["status"] == "error" and (case.get("message") or "").startswith("not run: environment invalid")]


def merge_continuation(report, continuation):
    blocked = set(blocked_cases(report["outcomes"]))
    recovered = {case["test"]: case for case in continuation["outcomes"] if case["test"] in blocked}
    report["outcomes"] = [recovered.get(case["test"], case) for case in report["outcomes"]]
    status = report["status"]
    status["passed"] = sum(case["status"] == "passed" for case in report["outcomes"])
    status["skipped"] = sum(case["status"] == "skipped" for case in report["outcomes"])
    status["failed"] = len(report["outcomes"]) - status["passed"] - status["skipped"]
    status["success"] = status["failed"] == 0
    report.setdefault("continuations", []).append(continuation)


def main():
    args = arguments()
    selection = args.filter_file.read_text(encoding="utf-8-sig").strip() if args.filter_file else args.filter
    deadline = time.monotonic() + args.run_timeout
    report, code = run_once(args, selection, args.run_timeout)
    if args.resume_blocked:
        blocked = blocked_cases(report["outcomes"])
        while blocked:
            remaining = int(deadline - time.monotonic())
            if remaining <= 5:
                break
            continuation, code = run_once(args, ",".join(blocked), remaining)
            merge_continuation(report, continuation)
            after = blocked_cases(report["outcomes"])
            if len(after) >= len(blocked):
                break
            blocked = after
    print(json.dumps(report, ensure_ascii=True), flush=True)
    return 0 if report["status"]["success"] and code == 0 else 1


if __name__ == "__main__":
    raise SystemExit(checked_main(main))
