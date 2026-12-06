"""Check app.quit's acknowledgement and refusal on a process owned by the test runner."""

import argparse
import json
from pathlib import Path
import sys
import time
from uuid import uuid4

sys.path.insert(0, str(Path(__file__).resolve().parents[1] / "DebugClient"))
from dev_control import PipeUnavailable, request

FIXTURE = """
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using Cthangover.Core.Bootstrap;
using Cthangover.Core.Mods.Host;
using Cthangover.Core.Utils;
using Godot;

public sealed class QuitProbe : IDebugRuntimeScript
{
    public Task<JsonNode> RunAsync(DebugScriptContext context, CancellationToken token)
    {
        var probe = new Node { Name = "QuitProbe" };
        probe.SetMeta("content", "unsaved draft");
        context.Tree.Root.AddChild(probe);
        if (__DIRTY__)
        {
            var registration = UnsavedState.Register(() => "Quit fixture draft");
            probe.TreeExited += registration.Dispose;
        }
        ApplicationExit.Preparing += MarkCleanup;
        return Task.FromResult<JsonNode>(Describe(probe));
    }

    private static async Task MarkCleanup(SceneTree tree)
    {
        await tree.ToSignal(tree, SceneTree.SignalName.ProcessFrame);
        GameLogger.Log("QUIT_TEST", "Normal application cleanup reached");
    }

    private static JsonObject Describe(Node node) => new()
    {
        ["id"] = node.GetInstanceId(), ["content"] = node.GetMeta("content").AsString()
    };
}
"""

READ_FIXTURE = """
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using Cthangover.Core.Mods.Host;
using Godot;

public sealed class ReadQuitProbe : IDebugRuntimeScript
{
    public Task<JsonNode> RunAsync(DebugScriptContext context, CancellationToken token)
    {
        var probe = context.Tree.Root.GetNode<Node>("QuitProbe");
        return Task.FromResult<JsonNode>(new JsonObject
        {
            ["id"] = probe.GetInstanceId(), ["content"] = probe.GetMeta("content").AsString()
        });
    }
}
"""


def wait_for_host(pid):
    end = time.monotonic() + 80
    while time.monotonic() < end:
        try:
            answer = request(pid, {"command": "status"}, connect_timeout=1)
            if answer["ok"]:
                return
        except (PipeUnavailable, ConnectionResetError):
            time.sleep(.2)
    raise RuntimeError(f"Development host for fixture PID {pid} did not start")


def send(pid, payload):
    """Wait for the previous one-response pipe instance to be retired."""
    time.sleep(.2)
    return request(pid, payload)


def fixture(pid, source):
    answer = send(pid, {"command": "script.run", "source": source, "operation_id": str(uuid4())})
    assert answer["ok"], answer
    return answer["result"]["value"]


def run(pid, mode):
    if mode == "disabled":
        try:
            request(pid, {"command": "app.quit", "operation_id": str(uuid4())}, connect_timeout=3)
        except PipeUnavailable:
            return {"blocked": True}
        raise AssertionError("The disabled development endpoint accepted a connection")

    wait_for_host(pid)
    initial = fixture(pid, FIXTURE.replace("__DIRTY__", "true" if mode == "dirty" else "false"))
    refusal = None
    if mode == "dirty":
        refusal = send(pid, {"command": "app.quit", "operation_id": str(uuid4())})
        assert not refusal["ok"] and refusal["result"]["code"] == "unsaved_state", refusal
        assert refusal["result"]["unsaved"] == ["Quit fixture draft"] and refusal["result"]["lost"] == [], refusal
        assert fixture(pid, READ_FIXTURE) == initial, "The refusal changed the live fixture"

    operation = str(uuid4())
    command = {"command": "app.quit", "operation_id": operation}
    if mode == "dirty":
        command["destroy_unsaved_data_and_accept_loss"] = True
    acknowledgement = send(pid, command)
    assert acknowledgement["ok"] and acknowledgement["result"]["accepted"], acknowledgement
    assert acknowledgement["result"]["operation_id"] == operation, acknowledgement
    assert acknowledgement["result"]["lost"] == (["Quit fixture draft"] if mode == "dirty" else []), acknowledgement
    return {"acknowledgement": acknowledgement, "refusal": refusal, "initial": initial}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--pid", required=True, type=int)
    parser.add_argument("--mode", required=True, choices=["clean", "dirty", "disabled"])
    args = parser.parse_args()
    print(json.dumps(run(args.pid, args.mode), ensure_ascii=False), flush=True)


if __name__ == "__main__":
    main()
