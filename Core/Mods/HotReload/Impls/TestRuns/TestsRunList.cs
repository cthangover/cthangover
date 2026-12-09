namespace Cthangover.Core.Mods.HotReload.Impls.TestRuns
{
    /// <summary>Retained runs, newest first.</summary>
    public sealed class TestsRunList : TestsListOutput
    {
        /// <summary>Run summaries on this page.</summary>
        public TestRunStatus[] Runs { get; init; }
    }
}
