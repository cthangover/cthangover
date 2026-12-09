namespace Cthangover.Core.Mods.HotReload.Impls.TestRuns
{
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;

    /// <summary>Arguments of <c>tests.run</c>; the envelope must also carry a UUID <c>operation_id</c>.</summary>
    public sealed class TestsRunInput
    {
        /// <summary>The suite to run.</summary>
        [JsonRequired]
        [MinLength(1)]
        [Description("Suite id to run; only cases marked LiveSafe run in an existing session.")]
        public string Suite { get; init; }

        /// <summary>Optional case glob.</summary>
        [Description("Optional case glob.")]
        public string Filter { get; init; }
    }
}
