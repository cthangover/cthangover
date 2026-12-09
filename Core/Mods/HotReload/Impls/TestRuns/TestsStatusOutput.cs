namespace Cthangover.Core.Mods.HotReload.Impls.TestRuns
{
    using System.Text.Json.Serialization;

    /// <summary>
    /// Result of <c>tests.status</c>: either the idle marker or a run status. The derived types carry no
    /// discriminator, so the reply keeps its flat historical shape while the schema lists both forms.
    /// </summary>
    [JsonDerivedType(typeof(TestsIdleStatus))]
    [JsonDerivedType(typeof(TestRunStatus))]
    public abstract class TestsStatusOutput
    {
    }
}
