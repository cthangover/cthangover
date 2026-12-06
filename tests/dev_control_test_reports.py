"""Exercise the process-owned test report protocol in a disposable game."""

import argparse
import base64
import hashlib
import json
from pathlib import Path
import sys
import time
from uuid import uuid4

sys.path.insert(0, str(Path(__file__).resolve().parents[1] / "DebugClient"))
from dev_control import PipeSession, PipeUnavailable, request

FIXTURE = """
using System.Text.Json.Nodes;
using Cthangover.Core.Mods.Testing;

public static class ReportProbeTests
{
    [ModTest("report/memory", LiveSafe = true)]
    private static void Produce(ModTestContext context)
    {
        using var step = context.Reports.BeginStep("measure");
        context.Log("report probe log");
        ModAssert.True(context.Reports.Metric("frame", 16.25, "ms", maximum: 12));
        ModAssert.True(context.Reports.Series("samples", new[] { "ms" },
            new JsonArray(new JsonArray(4), new JsonArray(9), new JsonArray(16))));
        ModAssert.True(context.Reports.Blob("sample", new byte[] { 1, 2, 3, 4 }, "application/octet-stream"));
        var image = new byte[600 * 1024];
        for (var index = 0; index < image.Length; index++) image[index] = (byte)(index % 251);
        ModAssert.True(context.Reports.Blob("large-sample", image, "application/octet-stream"));
    }

    [ModTest("report/process-only")]
    private static void RequiresFreshProcess() { }
}
"""

MOD = "test_report_probe"


def install(profile):
    mod = profile / "cthangover/mods" / MOD
    (mod/"tests").mkdir(parents=True, exist_ok=True)
    (mod/"manifest.json").write_text(json.dumps({
        "id": MOD, "name": "Report channel fixture", "version": "1.0.0",
        "fixture": True, "test_sources": ["tests/*.cs"],
    }), encoding="utf-8")
    (mod/"tests/ReportProbeTests.cs").write_text(FIXTURE, encoding="utf-8")


def call(pid, command, **arguments):
    payload = {"command": command, "operation_id": str(uuid4()), **arguments}
    deadline = time.monotonic() + 40
    while time.monotonic() < deadline:
        try:
            result = request(pid, payload, connect_timeout=1)
            time.sleep(.1)
            return result
        except (PipeUnavailable, ConnectionResetError):
            time.sleep(.2)
    raise RuntimeError(f"No reply for {command}")


def result(pid, command, **arguments):
    reply = call(pid, command, **arguments)
    assert reply["ok"], reply
    return reply["result"]


def run(pid, startup):
    if not startup:
        assert not call(pid, "tests.run", suite=MOD)["ok"]
        catalogue = result(pid, "tests.list", suite=MOD)
        assert any(test["name"] == "report/memory" and test["live_safe"] for test in catalogue["tests"])
        run_id = result(pid, "tests.run", suite=MOD, filter="report/memory")["run_id"]
    else:
        run_id = None
    status = {}
    deadline = time.monotonic() + 30
    while time.monotonic() < deadline:
        status = result(pid, "tests.status", **({"run_id": run_id} if run_id else {}))
        if status["state"] == "completed":
            break
        time.sleep(.12)

    assert status["state"] == "completed" and status["success"] and status["passed"] == 1, status
    run_id = status["run_id"]
    outcomes = result(pid, "tests.results", run_id=run_id)
    assert [entry["test"] for entry in outcomes["outcomes"]] == ["report/memory"], outcomes
    headers = result(pid, "tests.results", run_id=run_id, view="toc")
    assert len(headers["entries"]) == 4, headers
    by_name = {entry["name"]: entry for entry in headers["entries"]}
    assert by_name["frame"]["violates"] and by_name["frame"]["step"] == "measure", headers
    stats = result(pid, "tests.results", run_id=run_id, view="aggregate", id=by_name["samples"]["id"], column="ms")
    assert stats["count"] == 3 and stats["min"] == 4 and stats["max"] == 16, stats
    blob = by_name["sample"]
    chunk = result(pid, "tests.attachment", run_id=run_id, id=blob["id"], sha256=blob["sha256"], offset=1, length=2)
    assert chunk["bytes"] == "AgM=" and chunk["next_offset"] == 3, chunk
    large = by_name["large-sample"]
    with PipeSession(pid, timings=True) as channel:
        selection = channel.request({"command": "tests.results", "run_id": run_id, "view": "toc"})
        assert selection["ok"] and selection["connection_open"], selection
        assert "dispatch_ms" in selection["transport_timing"], selection
        selected = {"command": "tests.attachment", "run_id": run_id, "id": large["id"], "sha256": large["sha256"]}
        first = channel.request({**selected, "offset": 0, "length": 512 * 1024})
        assert first["ok"] and first["connection_open"], first
        data = first["result"]
        assert data["next_offset"] == 512 * 1024 and "encoding_ms" in data
        tail = channel.read_report(pid, {**selected, "offset": data["next_offset"], "length": 512 * 1024})
        raw = base64.b64decode(data["bytes"]) + base64.b64decode(tail["bytes"])
        assert hashlib.sha256(raw).hexdigest() == large["sha256"].lower()
        assert tail["next_offset"] is None and channel.opens == 1
    time.sleep(.2)
    assert result(pid, "tests.results.ack", run_id=run_id)["acknowledged"]
    assert not call(pid, "tests.results", run_id=run_id)["ok"]
    close = result(pid, "app.quit")
    assert close["accepted"] and close["lost"] == [], close
    return {"startup": startup, "run": status, "metrics": len(headers["entries"]), "shutdown": close["code"]}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--pid", type=int)
    parser.add_argument("--profile", type=Path)
    parser.add_argument("--startup", action="store_true")
    args = parser.parse_args()
    if args.profile:
        install(args.profile)
    if args.pid:
        print(json.dumps(run(args.pid, args.startup)), flush=True)


if __name__ == "__main__":
    main()
