namespace Cthangover.Core.Mods.HotReload.Impls.Journal
{
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using Cthangover.Core.Utils;

    /// <summary>
    /// The interval and selectors shared by <c>log.summary</c> and <c>log.query</c>, exactly the fields
    /// <see cref="DiagnosticLogFilter"/> and <see cref="DiagnosticLogQuery"/> read. Every bound applies together:
    /// <c>since</c>, <c>mark</c> and <c>min_seq</c> raise the exclusive lower sequence, <c>through</c> and
    /// <c>max_seq</c> lower the inclusive upper one. The class is not abstract so the schema builder can read the
    /// <c>max_bytes</c> default from a fresh instance; it is never bound as an input of its own.
    /// <para>
    /// Limits mirror the journal: identities are stored up to 128 characters, structured string fields and message
    /// filters up to 512, bookmark names up to 64. Cross-field rules the binder cannot express (a lower bound above
    /// its upper bound, an unparsable timestamp, a regular expression that needs backtracking, an unknown bookmark)
    /// are refused by the query with the field and received value.
    /// </para>
    /// </summary>
    public class LogSelectionInput
    {
        private const string Sequence = "9223372036854775807";

        /// <summary>Exclusive lower sequence: the cursor, normally the previous page's <c>next</c>.</summary>
        [Range(typeof(long), "0", Sequence)]
        [Description("Exclusive lower sequence; send the previous page's next here while has_more is true.")]
        public long? Since { get; init; }

        /// <summary>Inclusive upper sequence; reuse the first page's <c>through</c> to page a fixed interval.</summary>
        [Range(typeof(long), "0", Sequence)]
        [Description("Inclusive upper sequence; reuse the returned through on later pages. Defaults to the latest record.")]
        public long? Through { get; init; }

        /// <summary>A bookmark created by <c>log.mark</c>, used as a lower bound.</summary>
        [MinLength(1)]
        [MaxLength(64)]
        [Description("Bookmark name from log.mark; records after it.")]
        public string Mark { get; init; }

        /// <summary>Inclusive lower sequence.</summary>
        [Range(typeof(long), "0", Sequence)]
        [Description("Inclusive lower sequence.")]
        public long? MinSeq { get; init; }

        /// <summary>Inclusive upper sequence.</summary>
        [Range(typeof(long), "0", Sequence)]
        [Description("Inclusive upper sequence.")]
        public long? MaxSeq { get; init; }

        /// <summary>Exact severity.</summary>
        [Description("Exact severity.")]
        public LogLevel? Level { get; init; }

        /// <summary>Minimum severity.</summary>
        [Description("Minimum severity.")]
        public LogLevel? MinLevel { get; init; }

        /// <summary>Case-insensitive exact category.</summary>
        [MinLength(1)]
        [MaxLength(128)]
        [Description("Case-insensitive exact category, e.g. MODS_COMPILE.")]
        public string Category { get; init; }

        /// <summary>Case-insensitive exact source mod.</summary>
        [MinLength(1)]
        [MaxLength(128)]
        [Description("Case-insensitive exact source mod id.")]
        public string Mod { get; init; }

        /// <summary>Case-insensitive exact structured field <c>code</c>.</summary>
        [MinLength(1)]
        [MaxLength(128)]
        [Description("Case-insensitive exact value of the structured field code; records without it do not match.")]
        public string Code { get; init; }

        /// <summary>Case-insensitive exact structured field <c>missing</c>.</summary>
        [MinLength(1)]
        [MaxLength(512)]
        [Description("Case-insensitive exact value of the structured field missing; records without it do not match.")]
        public string Missing { get; init; }

        /// <summary>Case-insensitive message substring.</summary>
        [MinLength(1)]
        [MaxLength(512)]
        [Description("Case-insensitive substring of the message.")]
        public string Contains { get; init; }

        /// <summary>Case-sensitive .NET regular expression evaluated without backtracking.</summary>
        [MinLength(1)]
        [MaxLength(256)]
        [Description("Case-sensitive .NET regular expression on the message; non-backtracking engine, 20 ms per record.")]
        public string Regex { get; init; }

        /// <summary>The operation id a record was written under (not the envelope's own <c>operation_id</c>).</summary>
        [MinLength(1)]
        [MaxLength(128)]
        [Description("Exact operation id the records were written under; the envelope operation_id identifies this request instead.")]
        public string OperationIdFilter { get; init; }

        /// <summary>Exact test run id.</summary>
        [MinLength(1)]
        [MaxLength(128)]
        [Description("Exact test run id.")]
        public string RunId { get; init; }

        /// <summary>Exact test case id.</summary>
        [MinLength(1)]
        [MaxLength(128)]
        [Description("Exact test case id.")]
        public string TestId { get; init; }

        /// <summary>Exact test step id.</summary>
        [MinLength(1)]
        [MaxLength(128)]
        [Description("Exact test step id.")]
        public string StepId { get; init; }

        /// <summary>Inclusive lower engine frame; records without a frame are excluded.</summary>
        [Range(typeof(long), "0", Sequence)]
        [Description("Inclusive lower engine frame; records without a frame are excluded.")]
        public long? MinFrame { get; init; }

        /// <summary>Inclusive upper engine frame; records without a frame are excluded.</summary>
        [Range(typeof(long), "0", Sequence)]
        [Description("Inclusive upper engine frame; records without a frame are excluded.")]
        public long? MaxFrame { get; init; }

        /// <summary>Inclusive lower UTC time, ISO 8601.</summary>
        [MinLength(1)]
        [MaxLength(48)]
        [Description("Inclusive lower time, ISO 8601; without an offset it is read as UTC.")]
        public string FromUtc { get; init; }

        /// <summary>Inclusive upper UTC time, ISO 8601.</summary>
        [MinLength(1)]
        [MaxLength(48)]
        [Description("Inclusive upper time, ISO 8601; without an offset it is read as UTC.")]
        public string ToUtc { get; init; }

        /// <summary>UTF-8 byte budget of the whole result.</summary>
        [Range(4096, 131072)]
        [Description("UTF-8 byte budget of the result.")]
        public int MaxBytes { get; init; } = 131072;
    }
}
