namespace Cthangover.Core.Mods.HotReload.Impls.TestRuns
{
    using System.ComponentModel;
    using System.Text.Json.Serialization;

    /// <summary>
    /// Arguments of <c>tests.results</c>. <c>view</c> selects what is read and therefore which arguments and limits
    /// apply; it defaults to <c>outcomes</c>.
    /// </summary>
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "view")]
    [JsonDerivedType(typeof(TestsOutcomesQuery), "outcomes")]
    [JsonDerivedType(typeof(TestsTocQuery), "toc")]
    [JsonDerivedType(typeof(TestsEntryQuery), "entry")]
    [JsonDerivedType(typeof(TestsAggregateQuery), "aggregate")]
    [ModDevelopmentDefaultVariant("outcomes")]
    public abstract class TestsResultsInput
    {
        /// <summary>The run to read; the latest run when omitted.</summary>
        [Description("Run id; the latest run when omitted.")]
        public string RunId { get; init; }
    }
}
