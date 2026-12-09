namespace Cthangover.Core.Mods.HotReload.Impls.Runtime
{
    using System.Text.Json.Nodes;
    using System.Text.Json.Serialization;

    /// <summary>
    /// Result of <c>runtime.inspect</c> and <c>inspect</c> with <c>area=runtime</c>: the status plus game time and,
    /// when a slot was requested, that save slot's detached state. <see cref="State"/> is a <see cref="JsonNode"/>
    /// because its content is whatever the owning mod saves — genuinely open-ended.
    /// </summary>
    public sealed class RuntimeSnapshot : RuntimeStatus
    {
        /// <summary>Game time in minutes, or null when no game runtime exists.</summary>
        public long? GameMinute { get; set; }

        /// <summary>The requested save slot id; omitted when none was requested.</summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string Slot { get; set; }

        /// <summary>The slot's detached state (optionally narrowed to selected top-level fields); omitted without a slot.</summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public JsonNode State { get; set; }
    }
}
