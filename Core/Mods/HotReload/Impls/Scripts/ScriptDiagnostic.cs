namespace Cthangover.Core.Mods.HotReload.Impls.Scripts
{
    using System.Text.Json.Serialization;

    /// <summary>One compiler error or warning of a debug script; the location is omitted when it lies outside the source.</summary>
    public sealed class ScriptDiagnostic
    {
        /// <summary><c>error</c> or <c>warning</c>.</summary>
        public string Severity { get; init; }

        /// <summary>Compiler diagnostic id, e.g. CS0103.</summary>
        public string Code { get; init; }

        /// <summary>Compiler message, clipped.</summary>
        public string Message { get; init; }

        /// <summary>Source file name.</summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string File { get; init; }

        /// <summary>One-based line.</summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? Line { get; init; }

        /// <summary>One-based column.</summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? Column { get; init; }
    }
}
