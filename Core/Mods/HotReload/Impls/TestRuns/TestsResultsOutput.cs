namespace Cthangover.Core.Mods.HotReload.Impls.TestRuns
{
    using System.Text.Json.Serialization;

    /// <summary>
    /// Result of <c>tests.results</c>, one form per view. Derived types carry no discriminator, so each reply keeps
    /// the flat shape of the report store's records.
    /// </summary>
    [JsonDerivedType(typeof(TestsOutcomePage))]
    [JsonDerivedType(typeof(TestsTocPage))]
    [JsonDerivedType(typeof(TestsEntrySelection))]
    [JsonDerivedType(typeof(TestsEntryStatistics))]
    public abstract class TestsResultsOutput
    {
    }
}
