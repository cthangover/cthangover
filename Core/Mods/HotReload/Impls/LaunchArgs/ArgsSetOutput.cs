namespace Cthangover.Core.Mods.HotReload.Impls.LaunchArgs
{
    using System.Text.Json.Serialization;

    /// <summary>Result of <c>args.set</c>: the new state and, when the list changed, the previous effective list.</summary>
    public sealed class ArgsSetOutput : LaunchArgsState
    {
        /// <summary>The effective user arguments before the change; omitted when the list was already equal.</summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string[] PreviousUserArgs { get; set; }
    }
}
