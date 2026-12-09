namespace Cthangover.Core.Mods.HotReload.Contracts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Globalization;
    using System.Linq;
    using System.Reflection;
    using System.Text.Json;
    using System.Text.Json.Nodes;
    using System.Text.Json.Schema;

    /// <summary>
    /// Generates the JSON schema of a command input or output once, at registration. System.Text.Json's
    /// <see cref="JsonSchemaExporter"/> supplies the structure — snake_case members, <c>required</c>,
    /// <c>additionalProperties:false</c> under strict options, enums, and <c>anyOf</c> with a <c>const</c>
    /// discriminator for polymorphic types. This builder adds what the exporter does not read: descriptions from
    /// <see cref="DescriptionAttribute"/>, the data-annotation limits the binder enforces, defaults read from a
    /// freshly constructed instance, and the declared default variant of a polymorphic input.
    /// </summary>
    public sealed class ModDevelopmentSchemaBuilder
    {
        private readonly JsonSerializerOptions options;
        private readonly bool defaults;
        private readonly Dictionary<Type, object> prototypes = new();

        /// <summary>
        /// Creates a builder bound to one registration's serializer options. <paramref name="defaults"/> publishes
        /// member defaults, which only inputs have: an output member is always written.
        /// </summary>
        public ModDevelopmentSchemaBuilder(JsonSerializerOptions options, bool defaults)
        {
            this.options = options;
            this.defaults = defaults;
        }

        /// <summary>Returns the detached schema of <paramref name="type"/>.</summary>
        public JsonNode Build(Type type)
        {
            var exporter = new JsonSchemaExporterOptions { TransformSchemaNode = Transform };
            return options.GetJsonSchemaAsNode(type, exporter);
        }

        private JsonNode Transform(JsonSchemaExporterContext context, JsonNode schema)
        {
            if (schema is not JsonObject node)
                return schema;

            var property = context.PropertyInfo;
            if (property == null)
            {
                Describe(node, context.TypeInfo.Type);
                DefaultVariant(node, context.TypeInfo.Type);
                return node;
            }

            var attributes = property.AttributeProvider;
            var description = Attribute<DescriptionAttribute>(attributes)?.Description;
            if (!string.IsNullOrWhiteSpace(description))
                node["description"] = description;

            var type = ModDevelopmentJsonTypes.Underlying(property.PropertyType);
            var range = Attribute<RangeAttribute>(attributes);
            if (range != null)
            {
                node["minimum"] = Number(range.Minimum);
                node["maximum"] = Number(range.Maximum);
            }

            var sequence = ModDevelopmentJsonTypes.ElementType(type) != null;
            var minimum = Attribute<MinLengthAttribute>(attributes);
            if (minimum != null)
                node[sequence ? "minItems" : "minLength"] = minimum.Length;
            var maximum = Attribute<MaxLengthAttribute>(attributes);
            if (maximum != null && maximum.Length >= 0)
                node[sequence ? "maxItems" : "maxLength"] = maximum.Length;
            var pattern = Attribute<RegularExpressionAttribute>(attributes);
            if (pattern != null)
                node["pattern"] = "^(?:" + pattern.Pattern + ")$";

            var prototype = defaults ? Prototype(property.DeclaringType) : null;
            var value = prototype == null ? null : property.Get?.Invoke(prototype);
            if (value != null)
                node["default"] = JsonSerializer.SerializeToNode(value, property.PropertyType, options);
            return node;
        }

        private static void Describe(JsonObject node, Type type)
        {
            var description = type.GetCustomAttribute<DescriptionAttribute>()?.Description;
            if (!string.IsNullOrWhiteSpace(description))
                node["description"] = description;
        }

        private void DefaultVariant(JsonObject node, Type type)
        {
            var declared = type.GetCustomAttribute<ModDevelopmentDefaultVariantAttribute>();
            var polymorphism = options.GetTypeInfo(type).PolymorphismOptions;
            if (declared == null || polymorphism == null)
                return;

            var discriminator = polymorphism.TypeDiscriminatorPropertyName;
            if (node["required"] is JsonArray required)
            {
                var remaining = required.Select(item => item?.GetValue<string>()).Where(name => name != discriminator).ToArray();
                node["required"] = new JsonArray(remaining.Select(name => (JsonNode)name).ToArray());
            }

            node["properties"] = new JsonObject
            {
                [discriminator] = new JsonObject { ["type"] = "string", ["default"] = declared.Discriminator },
            };
        }

        private object Prototype(Type type)
        {
            if (type == null || type.IsAbstract || type.GetConstructor(Type.EmptyTypes) == null)
                return null;
            if (!prototypes.TryGetValue(type, out var prototype))
                prototypes[type] = prototype = Activator.CreateInstance(type);
            return prototype;
        }

        private static T Attribute<T>(ICustomAttributeProvider attributes) where T : Attribute
            => attributes?.GetCustomAttributes(typeof(T), true).OfType<T>().FirstOrDefault();

        private static JsonNode Number(object bound) => JsonValue.Create(Convert.ToDouble(bound, CultureInfo.InvariantCulture));
    }
}
