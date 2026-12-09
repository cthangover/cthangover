namespace Cthangover.Core.Mods.HotReload
{
    using System;
    using System.Text.Json.Nodes;
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Mods.HotReload.Contracts;

    /// <summary>
    /// Base class of a typed development command. The request arguments (the flat request minus its transport
    /// fields) are validated against <typeparamref name="TInput"/> and bound before <see cref="ExecuteAsync"/> runs;
    /// any mismatch — unknown field, missing required field, wrong type, value outside a declared range — refuses the
    /// call with every problem listed, and the body never sees the request. The returned
    /// <typeparamref name="TOutput"/> is serialized with the protocol's snake_case conventions.
    /// <para>
    /// Describe the contract on the types: <c>[JsonRequired]</c> or <c>required</c> for mandatory members,
    /// property initializers for defaults, <c>System.ComponentModel.DataAnnotations</c> <c>[Range]</c>,
    /// <c>[MinLength]</c>, <c>[MaxLength]</c>, <c>[RegularExpression]</c> for limits, <c>[Description]</c> for
    /// documentation, enums for closed string sets, and <c>[JsonPolymorphic]</c>/<c>[JsonDerivedType]</c> for an
    /// input whose discriminator selects different arguments. The type graph must be acyclic, use settable
    /// properties, and must not declare the envelope names (see <see cref="ModDevelopmentProtocol.EnvelopeFields"/>);
    /// read the operation id from <see cref="ModDevelopmentContext.OperationId"/> instead. A polymorphic
    /// <typeparamref name="TOutput"/> may declare derived types without discriminators to keep its JSON shape flat.
    /// </para>
    /// <para>
    /// Exceptions from the body reach the caller: <see cref="ModDevelopmentRefusalException"/> as a refusal with its
    /// own stable <c>code</c>, <see cref="ArgumentException"/> and <see cref="InvalidOperationException"/> as refusals
    /// (<c>command_rejected</c>) with their message, anything else as a failure with its type and message (and a
    /// logged stack). Write messages that tell the caller what to change. To answer <c>ok:false</c> with structured
    /// diagnostics instead, set <see cref="ModDevelopmentContext.Succeeded"/> to false and return the typed output.
    /// </para>
    /// </summary>
    public abstract class ModDevelopmentCommand<TInput, TOutput> : ModDevelopmentCommand where TInput : class
    {
        /// <summary>Creates the shared instance; commands need a public parameterless constructor.</summary>
        protected ModDevelopmentCommand()
        {
        }

        /// <inheritdoc />
        public sealed override Type InputType => typeof(TInput);

        /// <inheritdoc />
        public sealed override Type OutputType => typeof(TOutput);

        /// <summary>Runs on the game thread with validated input. Keep per-call state in locals or the context.</summary>
        public abstract Task<TOutput> ExecuteAsync(TInput input, ModDevelopmentContext context, CancellationToken token);

        internal sealed override async Task<JsonNode> InvokeAsync(ModDevelopmentCommandRegistration registration,
            JsonObject request, ModDevelopmentContext context, CancellationToken token)
        {
            var input = registration.Bind<TInput>(request);
            var output = await ExecuteAsync(input, context, token);
            return registration.Serialize(output, typeof(TOutput));
        }
    }
}
