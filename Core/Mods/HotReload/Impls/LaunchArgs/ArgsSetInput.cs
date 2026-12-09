namespace Cthangover.Core.Mods.HotReload.Impls.LaunchArgs
{
    using System.ComponentModel;
    using System.Text.Json.Serialization;

    /// <summary>Arguments of <c>args.set</c>.</summary>
    public sealed class ArgsSetInput
    {
        /// <summary>The complete new effective user argument list.</summary>
        [JsonRequired]
        [Description("The complete new effective user argument list, one complete argument per string (e.g. \"--game=demo\"); no NUL characters.")]
        public string[] Arguments { get; init; }
    }
}
