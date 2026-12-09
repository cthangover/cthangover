namespace Cthangover.Core.Mods.HotReload.Contracts
{
    using System;
    using System.Text.Json;
    using System.Text.Json.Nodes;

    /// <summary>
    /// One registered command with everything computed at registration: owner, declared availability, the input and
    /// output schemas, and the serializer options of its registration batch. The options are owned by the batch and
    /// leave with it, so no kernel object keeps a mod type's serializer metadata after the mod unloads.
    /// </summary>
    public sealed class ModDevelopmentCommandRegistration
    {
        internal ModDevelopmentCommandRegistration(string owner, ModDevelopmentCommand command, JsonSerializerOptions options,
            JsonNode inputSchema, JsonNode outputSchema)
        {
            Owner = owner;
            Command = command;
            Name = command.Name;
            Description = command.Description;
            Availability = command.Availability;
            RequiresConfirmedReply = command.RequiresConfirmedReply;
            Options = options;
            InputSchema = inputSchema;
            OutputSchema = outputSchema;
        }

        /// <summary>Empty for kernel commands, otherwise the owning mod id (the request's <c>provider</c>).</summary>
        public string Owner { get; }

        /// <summary>The shared command instance.</summary>
        public ModDevelopmentCommand Command { get; }

        /// <summary>The command name as registered.</summary>
        public string Name { get; }

        /// <summary>The short description as registered.</summary>
        public string Description { get; }

        /// <summary>The availability declared at registration.</summary>
        public ModDevelopmentAvailability Availability { get; }

        /// <summary>The reply-delivery requirement declared at registration (see <see cref="ModDevelopmentCommand.RequiresConfirmedReply"/>).</summary>
        public bool RequiresConfirmedReply { get; }

        /// <summary>JSON schema of the arguments.</summary>
        public JsonNode InputSchema { get; }

        /// <summary>JSON schema of the result.</summary>
        public JsonNode OutputSchema { get; }

        /// <summary>How messages name the command: <c>name</c> or <c>name (provider owner)</c>.</summary>
        public string Label => Owner.Length == 0 ? Name : Name + " (provider " + Owner + ")";

        /// <summary>The exact request that describes this command, quoted in refusals.</summary>
        public string DescribeRequest
        {
            get
            {
                var request = new JsonObject { ["command"] = "describe", ["name"] = Name };
                if (Owner.Length != 0)
                    request["mod"] = Owner;
                return request.ToJsonString();
            }
        }

        internal JsonSerializerOptions Options { get; }

        /// <summary>Validates the request's arguments and binds them; throws <see cref="ModDevelopmentInputException"/>.</summary>
        internal TInput Bind<TInput>(JsonObject request)
        {
            var arguments = ModDevelopmentProtocol.Arguments(request);
            ModDevelopmentContractInspector.ApplyDefaultVariant(arguments, typeof(TInput), Options);
            var problems = ModDevelopmentInputValidator.Validate(arguments, typeof(TInput), Options);
            if (problems.Count != 0)
                throw new ModDevelopmentInputException(Label, DescribeRequest, problems);
            try
            {
                return (TInput)arguments.Deserialize(typeof(TInput), Options);
            }
            catch (JsonException error)
            {
                throw new ModDevelopmentInputException(Label, DescribeRequest, new[] { error.Message });
            }
        }

        /// <summary>Serializes a result with the batch options.</summary>
        internal JsonNode Serialize(object value, Type type) => JsonSerializer.SerializeToNode(value, type, Options);
    }
}
