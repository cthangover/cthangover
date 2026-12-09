namespace Cthangover.Core.Mods.HotReload.Impls.TestRuns
{
    /// <summary>No test run has been started in this process.</summary>
    public sealed class TestsIdleStatus : TestsStatusOutput
    {
        /// <summary>Always <c>idle</c>.</summary>
        public string State { get; init; } = "idle";
    }
}
