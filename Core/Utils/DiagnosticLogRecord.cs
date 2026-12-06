namespace Cthangover.Core.Utils
{
    using System;
    using System.Collections.Generic;
    using System.Text.Json;
    using System.Text.Json.Nodes;

    /// <summary>Owned diagnostic data safe to retain across mod unload and inspect on a worker.</summary>
    internal sealed record DiagnosticLogRecord(long Sequence, DateTimeOffset Utc, long? Frame, LogLevel Level,
        string Category, string SourceMod, string Message, IReadOnlyDictionary<string, object> Fields,
        string OperationId, string RunId, string TestId, string StepId, bool Late, string ExceptionType,
        string TopFrame, bool Truncated, int ChargedBytes)
    {
        internal JsonObject ToJson()
        {
            var result = new JsonObject
            {
                ["seq"] = Sequence,
                ["utc"] = Utc,
                ["frame"] = Frame,
                ["level"] = Level.ToString().ToLowerInvariant(),
                ["category"] = Category,
                ["mod"] = SourceMod,
                ["message"] = Message,
                ["operation_id"] = OperationId,
                ["run_id"] = RunId,
                ["test_id"] = TestId,
                ["step_id"] = StepId,
                ["late"] = Late,
                ["truncated"] = Truncated
            };
            if (Fields != null)
                result["fields"] = JsonSerializer.SerializeToNode(Fields);
            if (ExceptionType != null)
                result["exception"] = new JsonObject { ["type"] = ExceptionType, ["top_frame"] = TopFrame };
            return result;
        }

        internal JsonObject ToSummary() => new()
        {
            ["seq"] = Sequence,
            ["utc"] = Utc,
            ["level"] = Level.ToString().ToLowerInvariant(),
            ["category"] = Category,
            ["mod"] = SourceMod,
            ["message"] = Limit(Message, 256)
        };

        internal static string Limit(string text, int limit)
        {
            if (text == null || text.Length <= limit)
                return text;
            return text[..(char.IsHighSurrogate(text[limit - 1]) ? limit - 1 : limit)];
        }
    }
}
