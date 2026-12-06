namespace Cthangover.Core.Mods.Testing
{
    using System;
    using System.Globalization;
    using System.Threading.Tasks;

    /// <summary>Keeps one run's outcomes and lifetime distinct from later runs in the same process.</summary>
    internal sealed class ModTestRun
    {
        private readonly TaskCompletionSource acknowledged = new(TaskCreationOptions.RunContinuationsAsynchronously);

        internal ModTestRun(string mode)
        {
            CreatedUtc = DateTime.UtcNow;
            Id = CreatedUtc.ToString("yyyyMMdd_HHmmss_fff", CultureInfo.InvariantCulture) + "_" +
                 Guid.NewGuid().ToString("N")[..8];
            Mode = mode;
        }

        internal string Id { get; }
        internal string Mode { get; }
        internal DateTime CreatedUtc { get; }
        internal ModTestLedger Ledger { get; } = new();
        internal bool Running { get; private set; } = true;
        internal bool Success { get; private set; }
        internal int KnownTests { get; set; }
        internal bool PlanComplete { get; set; }
        internal string Failure { get; private set; }
        internal Task Acknowledged => acknowledged.Task;
        internal ModTestReportWriter.ModTestTotals TerminalTotals { get; private set; }

        internal void Complete(bool success, string failure = null)
        {
            Success = success;
            Failure = failure;
            TerminalTotals = ModTestReportWriter.ComputeTotals(Ledger.SnapshotSuites());
            Running = false;
        }

        internal void Acknowledge() => acknowledged.TrySetResult();
    }
}
