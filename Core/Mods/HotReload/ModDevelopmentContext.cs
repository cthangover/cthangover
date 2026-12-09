namespace Cthangover.Core.Mods.HotReload
{
    using System.Text.Json.Nodes;
    using Godot;

    /// <summary>
    /// Per-call state of one development command, created by the registry for each request and borrowed by the
    /// command only while it executes. Command instances are shared and stateless, so everything a call needs to
    /// remember — the outcome flag, whether it changed the process — lives here. Commands receive their arguments
    /// already bound to their typed input; the context carries only the envelope values a command may need.
    /// </summary>
    public sealed class ModDevelopmentContext
    {
        internal ModDevelopmentContext(SceneTree tree, JsonObject request)
        {
            Tree = tree;
            OperationId = request["operation_id"] is JsonValue operation && operation.TryGetValue<string>(out var id) ? id : null;
            IoTiming = request["io_timing"] is JsonValue timing && timing.TryGetValue<bool>(out var enabled) && enabled;
        }

        /// <summary>The active game tree; null only in unit tests.</summary>
        public SceneTree Tree { get; }

        /// <summary>The envelope's normalized operation UUID (validated by the transport), or null when absent.</summary>
        public string OperationId { get; }

        /// <summary>The envelope asked for transport/encoding timings on local report reads (<c>io_timing</c>).</summary>
        public bool IoTiming { get; }

        /// <summary>True when the command succeeded. Rejections can supply structured diagnostics as their result.</summary>
        public bool Succeeded { get; set; } = true;

        internal bool Changed { get; private set; }

        /// <summary>
        /// Marks that the command committed a change of the game or process state, so the response advances the
        /// process revision. Call it only for a real state mutation (a scene switch, an applied setting, a reload).
        /// Diagnostic bookkeeping — journal bookmarks (<c>log.mark</c>) and similar records kept only to help a client
        /// read diagnostics later — is not a state change and must not call it. A command declared available during
        /// a test run must not call it either: the reply then reports a contract violation.
        /// </summary>
        public void MarkChanged() => Changed = true;
    }
}
