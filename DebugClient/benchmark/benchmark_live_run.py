#!/usr/bin/env python3
"""Use one disposable profile for an existing live-game measurement driver."""

import argparse
import json
from pathlib import Path
import re
import subprocess
import sys
import time
import uuid

from benchmark_build import checked_main
from benchmark_profile import BenchmarkProfile, CACHE_DIRECTORIES, GRAPHICS_PRESETS
from benchmark_test_run import close_owned_after_report, request


def verify_window(client, pid, resolution):
    display = request(client, pid, "window.read")
    print(json.dumps({"pid": pid, "requested_window": resolution, **display}), file=sys.stderr, flush=True)
    expected = [int(size) for size in resolution.split("x")]
    if display["mode"] != "windowed" or display["window"] != expected or display["viewport"] != expected:
        raise ValueError(f"Expected windowed {resolution} for both window and viewport, got {display}.")


def wait_scene(client, process, scene, seconds):
    deadline = time.monotonic() + seconds
    status = {}
    while time.monotonic() < deadline and process.poll() is None:
        try:
            status = request(client, process.pid, "status")
            if status["scene"] == scene and status.get("scene_instance"):
                return
        except (OSError, ValueError, subprocess.TimeoutExpired):
            pass
        time.sleep(1)
    raise TimeoutError(f"Did not reach {scene}: {status.get('scene')}")


def return_to_menu(client, process):
    previous = request(client, process.pid, "status")["scene_instance"]
    request(client, process.pid, "scene.switch", scene="mainmenu", operation_id=str(uuid.uuid4()))
    deadline = time.monotonic() + 25
    while time.monotonic() < deadline and process.poll() is None:
        instance = request(client, process.pid, "status")["scene_instance"]
        if instance and instance != previous:
            return
        time.sleep(.25)
    raise TimeoutError("The menu scene instance did not replace the game scene")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--lease-marker", type=Path, required=True)
    parser.add_argument("--project", type=Path, required=True)
    parser.add_argument("--engine", type=Path, required=True)
    parser.add_argument("--resolution", default="1440x900", help="Required window client size, WIDTHxHEIGHT.")
    parser.add_argument("--game", default="ognishchanin")
    parser.add_argument("--scene", default="ognishchanin_wilderness")
    parser.add_argument("--preset", default="high", choices=GRAPHICS_PRESETS)
    parser.add_argument("--warm-profile", type=Path)
    parser.add_argument("--cold", action="store_true", help="Run without the shared cache base.")
    parser.add_argument("--snapshot", type=Path, help="Mount pinned mod providers into this disposable run.")
    parser.add_argument("--with-mods", help="Add comma-separated mod identities to the selected game.")
    parser.add_argument("--driver", type=Path, required=True)
    parser.add_argument("--ready-timeout", type=int, default=120)
    parser.add_argument("--driver-timeout", type=int, default=120)
    parser.add_argument("--populate-cache", action="store_true")
    parser.add_argument("--return-to-menu", action="store_true",
                        help="Return this disposable run to the menu after measurement before app.quit.")
    parser.add_argument("driver_args", nargs=argparse.REMAINDER)
    args = parser.parse_args()

    if args.cold and args.populate_cache:
        parser.error("A cold run has no shared cache to populate")
    if not re.fullmatch(r"[1-9][0-9]*x[1-9][0-9]*", args.resolution):
        parser.error("--resolution must be WIDTHxHEIGHT in pixels")
    client = args.project / "DebugClient" / "dev_control.py"
    directories = () if args.cold else CACHE_DIRECTORIES
    with BenchmarkProfile(args.lease_marker, warm_profile=args.warm_profile, preset=args.preset,
                          cache_directories=directories, condition_native=args.populate_cache) as profile:
        if args.snapshot:
            profile.mount_snapshots(args.snapshot)
        game = [f"--game={args.game}", "--new", "--no-hot-reload", "--development-control", "--allow-debug-scripts",
                "--test-results-in-memory", "--test-log-files=off"]
        if args.with_mods:
            game.append(f"--with-mods={args.with_mods}")
        process = profile.launch(args.engine, args.project, game,
                                 engine_arguments=("--windowed", "--resolution", args.resolution, "res://scenes/menu/launcher.tscn"))
        scene_reached = window_verified = False
        try:
            wait_scene(client, process, args.scene, args.ready_timeout)
            scene_reached = True
            verify_window(client, process.pid, args.resolution)
            window_verified = True
            extras = args.driver_args[1:] if args.driver_args[:1] == ["--"] else args.driver_args
            result = subprocess.run([sys.executable, "-B", "-X", "utf8", str(args.driver), "--pid", str(process.pid), *extras],
                                    timeout=args.driver_timeout, check=False)
        finally:
            try:
                if process.poll() is None and (args.return_to_menu or (scene_reached and not window_verified)):
                    return_to_menu(client, process)
            finally:
                code = close_owned_after_report(client, process)
            footprint = profile.overlay_usage()
            if args.populate_cache and code == 0:
                footprint["seed_published_bytes"] = profile.populate_seed()
            print(json.dumps({"profile_before_cleanup": footprint, "core_version": profile.core_version,
                              "exit": code}), file=sys.stderr, flush=True)
        return result.returncode or code


if __name__ == "__main__":
    raise SystemExit(checked_main(main))
