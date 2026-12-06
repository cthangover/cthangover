namespace Cthangover.Core.Utils
{
    using System;
    using System.Globalization;
    using System.Text.Json.Nodes;
    using System.Text.RegularExpressions;

    /// <summary>Parses bounded journal selectors once so evaluation never mutates the request or the ring.</summary>
    internal sealed class DiagnosticLogFilter
    {
        private readonly LogLevel? exactLevel;
        private readonly LogLevel? minimum;
        private readonly string category;
        private readonly string mod;
        private readonly string code;
        private readonly string missing;
        private readonly string contains;
        private readonly string operation;
        private readonly string run;
        private readonly string test;
        private readonly string step;
        private readonly long? firstFrame;
        private readonly long? lastFrame;
        private readonly DateTimeOffset? firstTime;
        private readonly DateTimeOffset? lastTime;
        private readonly Regex regex;

        internal DiagnosticLogFilter(JsonObject request)
        {
            exactLevel = ParseLevel(request, "level");
            minimum = ParseLevel(request, "min_level");
            category = String(request, "category");
            mod = String(request, "mod");
            code = String(request, "code");
            missing = String(request, "missing", 512);
            contains = String(request, "contains", 512);
            operation = String(request, "operation_id_filter");
            run = String(request, "run_id");
            test = String(request, "test_id");
            step = String(request, "step_id");
            firstFrame = Number(request, "min_frame");
            lastFrame = Number(request, "max_frame");
            firstTime = Time(request, "from_utc");
            lastTime = Time(request, "to_utc");
            if (firstFrame > lastFrame || firstTime > lastTime)
                throw new ArgumentException("The lower log bound must not exceed the upper bound.");
            var expression = String(request, "regex", 256);
            if (expression != null)
            {
                try
                {
                    regex = new Regex(expression, RegexOptions.NonBacktracking | RegexOptions.CultureInvariant,
                        TimeSpan.FromMilliseconds(20));
                }
                catch (NotSupportedException error)
                {
                    throw new ArgumentException("The regular expression needs unsupported backtracking.", error);
                }
            }
        }

        internal bool Matches(DiagnosticLogRecord record) =>
            (!exactLevel.HasValue || exactLevel == record.Level)
            && (!minimum.HasValue || minimum <= record.Level)
            && Equal(category, record.Category, StringComparison.OrdinalIgnoreCase)
            && Equal(mod, record.SourceMod, StringComparison.OrdinalIgnoreCase)
            && MatchesField(record, "code", code)
            && MatchesField(record, "missing", missing)
            && Equal(operation, record.OperationId, StringComparison.OrdinalIgnoreCase)
            && Equal(run, record.RunId, StringComparison.Ordinal)
            && Equal(test, record.TestId, StringComparison.Ordinal)
            && Equal(step, record.StepId, StringComparison.Ordinal)
            && (!firstFrame.HasValue || record.Frame >= firstFrame)
            && (!lastFrame.HasValue || record.Frame <= lastFrame)
            && (!firstTime.HasValue || record.Utc >= firstTime)
            && (!lastTime.HasValue || record.Utc <= lastTime)
            && (contains == null || record.Message.Contains(contains, StringComparison.OrdinalIgnoreCase))
            && (regex == null || regex.IsMatch(record.Message));

        internal static long? Number(JsonObject request, string field)
        {
            if (request[field] == null)
                return null;
            if (request[field] is JsonValue value)
            {
                if (value.TryGetValue<long>(out var number) && number >= 0)
                    return number;
                if (value.TryGetValue<int>(out var small) && small >= 0)
                    return small;
            }
            throw new ArgumentException(field + " must be a nonnegative integer.");
        }

        internal static string String(JsonObject request, string field, int maximum = 128)
        {
            if (request[field] == null)
                return null;
            return request[field] is JsonValue value && value.TryGetValue<string>(out var text)
                && !string.IsNullOrEmpty(text) && text.Length <= maximum ? text
                : throw new ArgumentException(field + " must be a nonempty string of at most " + maximum + " characters.");
        }

        internal static bool Boolean(JsonObject request, string field)
        {
            if (request[field] == null)
                return false;
            return request[field] is JsonValue value && value.TryGetValue<bool>(out var flag) ? flag
                : throw new ArgumentException(field + " must be a boolean.");
        }

        private static bool Equal(string wanted, string actual, StringComparison comparison)
            => wanted == null || string.Equals(wanted, actual, comparison);

        private static bool MatchesField(DiagnosticLogRecord record, string name, string wanted)
            => wanted == null || (record.Fields != null && record.Fields.TryGetValue(name, out var value)
                && value is string actual && string.Equals(wanted, actual, StringComparison.OrdinalIgnoreCase));

        private static LogLevel? ParseLevel(JsonObject request, string field)
        {
            var text = String(request, field);
            if (text == null)
                return null;
            return Enum.TryParse<LogLevel>(text, true, out var level) && level.ToString().Equals(text, StringComparison.OrdinalIgnoreCase)
                ? level : throw new ArgumentException(field + " must be debug, message, warning, or error.");
        }

        private static DateTimeOffset? Time(JsonObject request, string field)
        {
            var text = String(request, field, 48);
            if (text == null)
                return null;
            return DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var time)
                ? time : throw new ArgumentException(field + " must be an ISO 8601 timestamp.");
        }
    }
}
