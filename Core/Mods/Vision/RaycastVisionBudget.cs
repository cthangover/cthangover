namespace Cthangover.Core.Mods.Vision
{
    using System;
    using System.Diagnostics;
    using System.Threading;

    /// <summary>A shared, monotonic deadline for the world and canvas stages of a request.</summary>
    internal sealed class RaycastVisionBudget : IDisposable
    {
        // Warm queries over a dense forest view finish in 2-3 ms; 8 ms was spent on compilation alone by the first
        // two queries of a process (10-12 ms in the core walk, then 5-9 ms in the terrain provider). 24 ms keeps a
        // warm query far from the cap and bounds it at under two 60 Hz frames on the main thread; the first query
        // of a process may repeat once (RaycastVisionService.Cast). Nothing runs between queries.
        internal const double SearchMilliseconds = 24;
        internal const double RequestMilliseconds = 200;
        private readonly long started = Stopwatch.GetTimestamp();
        private readonly CancellationToken cancellation;
        private readonly CancellationTokenSource deadline;

        internal RaycastVisionBudget(CancellationToken cancellation)
        {
            this.cancellation = cancellation;
            deadline = CancellationTokenSource.CreateLinkedTokenSource(cancellation);
            deadline.CancelAfter(TimeSpan.FromMilliseconds(RequestMilliseconds));
        }

        internal CancellationToken Token => deadline.Token;
        internal bool DeadlineCancelled => deadline.IsCancellationRequested && !cancellation.IsCancellationRequested;
        internal void MarkExpired() => TimedOut = true;
        public void Dispose() => deadline.Dispose();
        internal double ElapsedMilliseconds => Stopwatch.GetElapsedTime(started).TotalMilliseconds;
        internal bool TimedOut { get; private set; }

        internal void Check()
        {
            cancellation.ThrowIfCancellationRequested();
            if (ElapsedMilliseconds < SearchMilliseconds) return;
            TimedOut = true;
            throw new Expired();
        }

        internal sealed class Expired : Exception { }
    }
}
