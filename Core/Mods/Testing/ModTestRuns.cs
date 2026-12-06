namespace Cthangover.Core.Mods.Testing
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    /// <summary>Keeps a small number of in-process run ledgers on the game thread.</summary>
    internal static class ModTestRuns
    {
        private const int Capacity = 4;
        private static readonly List<ModTestRun> recent = new();

        internal static ModTestRun Latest => recent.LastOrDefault();
        internal static bool IsRunning => Latest?.Running == true;

        internal static ModTestRun Start(string mode)
        {
            if (IsRunning) throw new InvalidOperationException("A test run is already active.");
            while (recent.Count >= Capacity)
            {
                ModTestDataStore.Shared.ReleaseRun(recent[0].Id);
                recent.RemoveAt(0);
            }
            var run = new ModTestRun(mode);
            recent.Add(run);
            return run;
        }

        internal static ModTestRun Find(string id) =>
            id == null ? Latest : recent.Find(run => run.Id == id);

        internal static IReadOnlyList<ModTestRun> Snapshot() => recent.ToArray();

        internal static void Acknowledge(ModTestRun run)
        {
            if (run.Running) throw new InvalidOperationException("A running test cannot be acknowledged.");
            ModTestDataStore.Shared.ReleaseRun(run.Id);
            run.Ledger.Clear();
            run.Acknowledge();
        }
    }
}
