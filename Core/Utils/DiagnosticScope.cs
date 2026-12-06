namespace Cthangover.Core.Utils
{
    using System;
    using System.Threading;

    /// <summary>Correlates diagnostics across awaits without retaining a test, mod assembly, or scene object.</summary>
    public sealed class DiagnosticScope : IDisposable
    {
        private static readonly AsyncLocal<DiagnosticScope> Ambient = new();
        private readonly DiagnosticScope parent;
        private int closed;

        internal static DiagnosticScope Current => Ambient.Value;
        internal string SourceMod { get; }
        internal string OperationId { get; }
        internal string RunId { get; }
        internal string TestId { get; }
        internal string StepId { get; }
        internal bool Late => Volatile.Read(ref closed) != 0 || parent?.Late == true;

        private DiagnosticScope(string sourceMod, string operationId, string runId, string testId, string stepId)
        {
            parent = Ambient.Value;
            SourceMod = sourceMod ?? parent?.SourceMod;
            OperationId = operationId ?? parent?.OperationId;
            RunId = runId ?? parent?.RunId;
            TestId = testId ?? parent?.TestId;
            StepId = stepId ?? parent?.StepId;
        }

        /// <summary>Starts a scope whose unspecified identity fields are inherited from its caller.</summary>
        public static IDisposable Enter(string sourceMod = null, string operationId = null, string runId = null,
            string testId = null, string stepId = null)
        {
            var scope = new DiagnosticScope(sourceMod, operationId, runId, testId, stepId);
            Ambient.Value = scope;
            return scope;
        }

        /// <summary>Restores the parent in this flow and marks escaped work as late.</summary>
        public void Dispose()
        {
            Interlocked.Exchange(ref closed, 1);
            if (ReferenceEquals(Ambient.Value, this))
                Ambient.Value = parent;
        }
    }
}
