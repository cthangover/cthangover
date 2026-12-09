namespace Cthangover.Core.Mods.HotReload.Impls.Errors
{
    using System;
    using System.Text.Json.Serialization;

    /// <summary>
    /// One buffered warning or error record. Unlike the rest of the protocol its members are PascalCase and
    /// <see cref="Level"/> is the numeric <c>LogLevel</c> (2 warning, 3 error): the feed has always serialized its
    /// records with default options and clients read those names, so the explicit names keep the reply unchanged.
    /// </summary>
    public sealed class ErrorFeedEntry
    {
        /// <summary>Monotonic record number, stable across pulls.</summary>
        [JsonPropertyName("Sequence")]
        public long Sequence { get; init; }

        /// <summary>UTC time of the log call.</summary>
        [JsonPropertyName("Time")]
        public DateTimeOffset Time { get; init; }

        /// <summary>Logger category, e.g. MODS_COMPILE.</summary>
        [JsonPropertyName("Category")]
        public string Category { get; init; }

        /// <summary>Numeric <c>LogLevel</c>: 2 warning, 3 error.</summary>
        [JsonPropertyName("Level")]
        public int Level { get; init; }

        /// <summary>Message text, truncated at 4000 characters.</summary>
        [JsonPropertyName("Message")]
        public string Message { get; init; }

        /// <summary>Mod of a structured compiler diagnostic, or null.</summary>
        [JsonPropertyName("Mod")]
        public string Mod { get; init; }

        /// <summary>Compiler diagnostic id such as CS0103, or null.</summary>
        [JsonPropertyName("Code")]
        public string Code { get; init; }

        /// <summary>Source file of a compiler diagnostic, or null.</summary>
        [JsonPropertyName("File")]
        public string File { get; init; }

        /// <summary>One-based source line, or null.</summary>
        [JsonPropertyName("Line")]
        public int? Line { get; init; }

        /// <summary>One-based source column, or null.</summary>
        [JsonPropertyName("Column")]
        public int? Column { get; init; }
    }
}
