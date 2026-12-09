namespace Cthangover.Core.Mods.HotReload.Impls.TestRuns
{
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;

    /// <summary>Arguments of <c>tests.results.ack</c>.</summary>
    public sealed class TestsAcknowledgeInput
    {
        /// <summary>The run whose report is released; explicit, so a newer run is never released by accident.</summary>
        [JsonRequired]
        [MinLength(1)]
        [Description("Run id whose consumed report and attachments are released.")]
        public string RunId { get; init; }
    }
}
