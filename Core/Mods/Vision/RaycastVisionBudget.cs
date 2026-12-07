namespace Cthangover.Core.Mods.Vision
{
    using System;
    using System.Diagnostics;
    using System.Threading;

    /// <summary>A shared, monotonic deadline for the world and canvas stages of a request.</summary>
    internal sealed class RaycastVisionBudget : IDisposable
    {
        internal const double SearchMilliseconds = 8;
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
