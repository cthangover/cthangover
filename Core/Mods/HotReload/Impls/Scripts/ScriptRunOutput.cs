namespace Cthangover.Core.Mods.HotReload.Impls.Scripts
{
    using System.Text.Json.Nodes;
    using System.Text.Json.Serialization;

    /// <summary>
    /// Result of <c>script.run</c>, present whether or not the script ran: <c>ok</c> is true only for
    /// <see cref="Stage"/> <c>completed</c>; any other stage (<c>disabled</c>, <c>compile</c>, <c>transition</c>,
    /// <c>entry</c>, <c>execute</c>, <c>timeout</c>, <c>cancelled</c>) answers <c>ok:false</c> with this result.
    /// <see cref="Value"/> is a <see cref="JsonNode"/> because it is whatever JSON the script returns.
    /// </summary>
    public sealed class ScriptRunOutput
    {
        /// <summary>How far the script got.</summary>
        public string Stage { get; set; }

        /// <summary>The script's detached JSON result; null unless completed.</summary>
        public JsonNode Value { get; set; }

        /// <summary>Compiler errors and warnings.</summary>
        public ScriptDiagnostic[] Diagnostics { get; set; }

        /// <summary><c>collected</c>, <c>pending</c> or <c>not_loaded</c>: whether the temporary assembly was collected.</summary>
        public string Unload { get; set; }

        /// <summary>Why the script did not complete; omitted on completion.</summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string Error { get; set; }
    }
}
