namespace Cthangover.Core.Mods.HotReload.Impls.TestRuns
{
    using System.Text.Json.Serialization;

    /// <summary>
    /// Result of <c>tests.list</c>: a suite page, a case page or a run list. Derived types carry no discriminator,
    /// so each reply keeps its flat historical shape.
    /// </summary>
    [JsonDerivedType(typeof(TestsSuitePage))]
    [JsonDerivedType(typeof(TestsCasePage))]
    [JsonDerivedType(typeof(TestsRunList))]
    public abstract class TestsListOutput
    {
    }
}
