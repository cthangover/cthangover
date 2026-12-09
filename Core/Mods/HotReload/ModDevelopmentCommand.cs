namespace Cthangover.Core.Mods.HotReload
{
    using System;
    using System.Text.Json.Nodes;
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Mods.HotReload.Contracts;
    using Godot;

    /// <summary>
    /// The registry-facing shape of one development command: exactly one <see cref="Name"/>, a short
    /// <see cref="Description"/>, the declared <see cref="Availability"/> and the CLR types describing its input and
    /// output. Implement a command through <see cref="ModDevelopmentCommand{TInput, TOutput}"/>; this base cannot be
    /// derived outside the kernel, which keeps the "one class, one command, typed contract" rule structural.
    /// <para>
    /// Instances are created once — kernel commands at boot, mod commands when their assembly registers — and are
    /// shared by every call, so the registry rejects mutable instance state at registration (see
    /// <see cref="ModDevelopmentContractInspector"/>). Per-call state lives in <see cref="ModDevelopmentContext"/>.
    /// The registry caches <see cref="Availability"/> and the generated schemas at registration; later changes of
    /// these values are not observed.
    /// </para>
    /// </summary>
    public abstract class ModDevelopmentCommand
    {
        private protected ModDevelopmentCommand()
        {
        }

        /// <summary>The command name, unique within its owner (the kernel or one mod id).</summary>
        public abstract string Name { get; }

        /// <summary>One or two sentences shown by <c>commands</c>; arguments are described by the input schema.</summary>
        public abstract string Description { get; }

        /// <summary>When the command may run besides the quiet state; read once at registration.</summary>
        public virtual ModDevelopmentAvailability Availability => ModDevelopmentAvailability.None;

        /// <summary>
        /// True when the command's effect must follow a reply the caller is known to have received — e.g.
        /// <c>app.quit</c>, whose acknowledgement would be lost if the process exited first. The host then admits the
        /// request only from a transport that confirms the complete reply was written and flushed (otherwise it refuses
        /// with <c>reply_confirmation_required</c> before the command runs), and calls <see cref="CompleteAfterReply"/>
        /// once a successful (<c>ok:true</c>) reply has been confirmed. Read once at registration.
        /// </summary>
        public virtual bool RequiresConfirmedReply => false;

        /// <summary>The CLR type the request arguments bind to.</summary>
        public abstract Type InputType { get; }

        /// <summary>The CLR type of the result.</summary>
        public abstract Type OutputType { get; }

        /// <summary>
        /// Carries out the part of the command that must wait for its reply: called by the host on the game thread
        /// after the transport confirmed delivery of a successful reply, and only for commands declaring
        /// <see cref="RequiresConfirmedReply"/>. When delivery is not confirmed in time the host skips the call and
        /// logs it, so the process stays as the reply described it. Keep it short and free of per-call state.
        /// </summary>
        public virtual void CompleteAfterReply(SceneTree tree)
        {
        }

        /// <summary>Binds the request, runs the command and returns its detached JSON result.</summary>
        internal abstract Task<JsonNode> InvokeAsync(ModDevelopmentCommandRegistration registration, JsonObject request,
            ModDevelopmentContext context, CancellationToken token);
    }
}
