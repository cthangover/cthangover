namespace Cthangover.Core.Mods.HotReload.Contracts
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text.Json;
    using System.Text.Json.Nodes;
    using System.Text.Json.Serialization;
    using System.Text.Json.Serialization.Metadata;

    /// <summary>
    /// Wire conventions of the development protocol shared by every typed command: snake_case members and enum
    /// values, a flat request in which transport fields sit beside the command arguments, and strict input.
    /// <para>
    /// Serializer options are deliberately created per registration batch, never held in a kernel static: an options
    /// instance caches the metadata of every type it touched, so options shared with a mod would keep that mod's
    /// <c>AssemblyLoadContext</c> alive after unload. Each batch also gets its own
    /// <see cref="DefaultJsonTypeInfoResolver"/> instance, which keeps System.Text.Json from pooling the batch's
    /// metadata cache with another options instance of equal configuration.
    /// </para>
    /// </summary>
    public static class ModDevelopmentProtocol
    {
        /// <summary>
        /// Transport fields of the flat request envelope (see <c>DebugHost</c>, <c>DebugHostBus</c>, the local pipe
        /// and the MCP adapter). They are removed before arguments bind, and an input type may not declare them.
        /// </summary>
        public static IReadOnlyCollection<string> EnvelopeFields { get; } = new HashSet<string>(StringComparer.Ordinal)
        {
            "command", "provider", "operation_id", "client", "keep_connection", "io_timing",
        };

        /// <summary>Creates options owned by one registration batch. They are dropped with the batch.</summary>
        public static JsonSerializerOptions CreateOptions()
        {
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
                Converters = { new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseLower, allowIntegerValues: false) },
                UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
                AllowOutOfOrderMetadataProperties = true,
                RespectRequiredConstructorParameters = true,
                TypeInfoResolver = new DefaultJsonTypeInfoResolver(),
            };
            options.MakeReadOnly();
            return options;
        }

        /// <summary>Returns a detached copy of the request without its envelope fields: the command arguments.</summary>
        public static JsonObject Arguments(JsonObject request)
        {
            var arguments = new JsonObject();
            foreach (var (name, value) in request)
            {
                if (!EnvelopeFields.Contains(name))
                    arguments[name] = value?.DeepClone();
            }
            return arguments;
        }
    }
}
