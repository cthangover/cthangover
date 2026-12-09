namespace Cthangover.Core.Mods.HotReload.Impls.TestRuns
{
    using System.ComponentModel;

    /// <summary>Arguments of <c>tests.status</c>.</summary>
    public sealed class TestsStatusInput
    {
        /// <summary>Run to report; the latest run when omitted.</summary>
        [Description("Run id; the latest run when omitted.")]
        public string RunId { get; init; }
    }
}
