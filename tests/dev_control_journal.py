"""Exercise the journal through a development-owned runtime with debug scripts enabled."""

import argparse
import json
from pathlib import Path
import sys
import time
from uuid import uuid4

sys.path.insert(0, str(Path(__file__).resolve().parents[1] / "DebugClient"))
from dev_control import request

SOURCE = """
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using Cthangover.Core.Mods.Host;
using Cthangover.Core.Utils;

public sealed class JournalProbe : IDebugRuntimeScript
{
    public async Task<JsonNode> RunAsync(DebugScriptContext context, CancellationToken token)
    {
        using var scope = DiagnosticScope.Enter(sourceMod: "journal_fixture", runId: "run-fixture",
            testId: "case-fixture", stepId: "step-fixture");
        GameLogger.Log("JOURNAL_TEST", "leading context");
        await Task.Yield();
        var fields = new Dictionary<string, object>
        {
            ["unit"] = "ms", ["value"] = 42, ["code"] = "fixture.slow", ["missing"] = "fixture_item"
        };
        GameLogger.LogStructured("JOURNAL_TEST", "warning sample", LogLevel.Warning, fields);
        GameLogger.LogStructured("JOURNAL_TEST", "warning sample", LogLevel.Warning, fields);
        try { ThrowProbe(); }
        catch (InvalidOperationException failure)
        {
            GameLogger.LogStructured("JOURNAL_TEST", "error sample", LogLevel.Error, exception: failure);
        }
        GameLogger.Log("JOURNAL_TEST", "trailing context");
        return JsonValue.Create("recorded");
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ThrowProbe() => throw new InvalidOperationException("test exception");
}
"""


def command(pid, command_name, **values):
    time.sleep(.2)
    reply = request(pid, {"command": command_name, **values})
    assert reply["ok"], reply
    return reply


def prove(pid):
    mark_name = "journal-" + uuid4().hex
    mark = command(pid, "log.mark", name=mark_name, operation_id=str(uuid4()))["result"]
    operation = str(uuid4())
    command(pid, "script.run", source=SOURCE, operation_id=operation)

    selector = dict(mark=mark_name, category="JOURNAL_TEST", test_id="case-fixture",
                    operation_id_filter=operation)
    before = command(pid, "status")["revision"]
    summary = command(pid, "log.summary", **selector)["result"]
    assert summary["levels"] == {"debug": 0, "message": 2, "warning": 2, "error": 1}, summary
    assert summary["top_repeated"][0]["count"] == 2, summary
    assert summary["first_errors"][0]["message"] == "error sample", summary
    assert summary["exceptions"][0]["type"] == "System.InvalidOperationException", summary
    assert "ThrowProbe" in summary["exceptions"][0]["top_frame"], summary

    page = command(pid, "log.query", **selector, regex="warning [a-z]+", max=1, context=1)["result"]
    row = page["entries"][0]
    assert page["has_more"] and page["next"] > mark["next"], page
    assert row["fields"] == {"unit": "ms", "value": 42, "code": "fixture.slow", "missing": "fixture_item"}, row
    assert row["run_id"] == "run-fixture" and row["step_id"] == "step-fixture", row
    assert row["operation_id"] == operation and row["mod"] == "journal_fixture" and not row["late"], row
    assert len({item["seq"] for item in page["context"]}) == len(page["context"]), page

    selection = dict(selector)
    selection.pop("mark")
    more = command(pid, "log.query", **selection, regex="warning [a-z]+", since=page["next"],
                   through=page["through"])["result"]
    assert len(more["entries"]) == 1 and not more["has_more"], more
    collapsed = command(pid, "log.query", **selector, level="warning", collapse=True)["result"]
    assert len(collapsed["entries"]) == 1 and collapsed["entries"][0]["count"] == 2, collapsed
    counts = command(pid, "log.query", **selector, counts_only=True)["result"]
    assert counts["matched"] == 5 and counts["categories"]["JOURNAL_TEST"] == 5, counts
    matched = command(pid, "log.query", **selector, code="FIXTURE.SLOW", missing="fixture_item")["result"]
    assert len(matched["entries"]) == 2, matched
    no_match = command(pid, "log.query", **selector, code="fixture.slow", missing="other")["result"]
    assert not no_match["entries"], no_match
    assert command(pid, "status")["revision"] == before, "Journal reads changed the host revision"

    for rejected, parameters, code, missing in (
        ("script.run", {"source": SOURCE, "mods": ["journal_missing_fixture"]},
         "debug_script.reference_mod_unloaded", "journal_missing_fixture"),
        ("scene.switch", {"scene": "journal_missing_scene"}, "scene.not_registered", "journal_missing_scene"),
    ):
        operation = str(uuid4())
        response = request(pid, {"command": rejected, "operation_id": operation, **parameters})
        assert not response["ok"], response
        outcome = command(pid, "log.query", mark=mark_name, code=code, missing=missing,
                          operation_id_filter=operation)["result"]
        assert len(outcome["entries"]) == 1, outcome
        row = outcome["entries"][0]
        assert row["fields"]["missing"] == missing, row
        if rejected == "script.run":
            assert row["mod"] == missing and row["fields"]["stage"] == "references", row
    return {"mark": mark, "levels": counts["levels"], "summary": summary, "page": page, "next_page": more}


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--pid", required=True, type=int)
    args = parser.parse_args()
    print(json.dumps(prove(args.pid), ensure_ascii=False))
