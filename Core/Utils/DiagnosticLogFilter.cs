namespace Cthangover.Core.Utils
{
    using System;
    using System.Globalization;
    using System.Text.RegularExpressions;
    using Cthangover.Core.Mods.HotReload.Impls.Journal;

    /// <summary>
    /// Prepares the selectors of one validated <see cref="LogSelectionInput"/> once, so evaluation never touches the
    /// request or the ring. The contract binder has already enforced kinds, lengths and nonnegative bounds; this
    /// class adds the rules it cannot express — timestamp syntax, bound order and a regular expression the
    /// non-backtracking engine accepts — and refuses them naming the field and the received value.
    /// </summary>
    internal sealed class DiagnosticLogFilter
    {
        private static readonly TimeSpan MatchBudget = TimeSpan.FromMilliseconds(20);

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

        internal DiagnosticLogFilter(LogSelectionInput selection)
        {
            exactLevel = selection.Level;
            minimum = selection.MinLevel;
            category = selection.Category;
            mod = selection.Mod;
            code = selection.Code;
            missing = selection.Missing;
            contains = selection.Contains;
            operation = selection.OperationIdFilter;
            run = selection.RunId;
            test = selection.TestId;
            step = selection.StepId;
            firstFrame = selection.MinFrame;
            lastFrame = selection.MaxFrame;
            firstTime = Time("from_utc", selection.FromUtc);
            lastTime = Time("to_utc", selection.ToUtc);
            if (firstFrame > lastFrame)
                throw new ArgumentException($"field 'min_frame' received {firstFrame}, which exceeds max_frame {lastFrame}; the lower bound must not exceed the upper bound.");
            if (firstTime > lastTime)
                throw new ArgumentException($"field 'from_utc' received \"{selection.FromUtc}\", which is later than to_utc \"{selection.ToUtc}\"; the lower bound must not exceed the upper bound.");
            if (selection.Regex != null)
                regex = Compile(selection.Regex);
        }

        /// <summary>The expression as sent, for refusals raised while matching.</summary>
        internal string Expression => regex?.ToString();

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

        private static Regex Compile(string expression)
        {
            try
            {
                return new Regex(expression, RegexOptions.NonBacktracking | RegexOptions.CultureInvariant, MatchBudget);
            }
            catch (NotSupportedException error)
            {
                throw new ArgumentException($"field 'regex' received \"{expression}\", which needs backtracking (for example a backreference or lookaround); the journal matches with the non-backtracking engine only.", error);
            }
            catch (ArgumentException error)
            {
                throw new ArgumentException($"field 'regex' received \"{expression}\", which is not a valid .NET regular expression: {error.Message}", error);
            }
        }

        private static bool Equal(string wanted, string actual, StringComparison comparison)
            => wanted == null || string.Equals(wanted, actual, comparison);

        private static bool MatchesField(DiagnosticLogRecord record, string name, string wanted)
            => wanted == null || (record.Fields != null && record.Fields.TryGetValue(name, out var value)
                && value is string actual && string.Equals(wanted, actual, StringComparison.OrdinalIgnoreCase));

        private static DateTimeOffset? Time(string field, string text)
        {
            if (text == null)
                return null;
            return DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var time)
                ? time : throw new ArgumentException($"field '{field}' received \"{text}\", which is not an ISO 8601 timestamp such as 2026-12-08T10:15:00Z.");
        }
    }
}
