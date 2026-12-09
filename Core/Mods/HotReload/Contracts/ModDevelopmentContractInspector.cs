namespace Cthangover.Core.Mods.HotReload.Contracts
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using System.Text.Json;
    using System.Text.Json.Nodes;
    using System.Text.Json.Serialization.Metadata;

    /// <summary>
    /// Registration-time checks of a command's shape, so that a broken contract fails when its assembly registers
    /// rather than on some later call:
    /// <list type="bullet">
    /// <item>a nonblank name without whitespace and a nonblank description;</item>
    /// <item>no per-call state: every instance field of the command class (auto-property backing fields included)
    /// must be <c>readonly</c> and must not hold an array or <see cref="IEnumerable"/> (string excepted) — the
    /// instance is shared by all calls;</item>
    /// <item>an input type that is a JSON object (or a polymorphic object with string discriminators), whose
    /// top-level members avoid the envelope names, whose properties are settable, and whose scalars are kinds the
    /// binder validates exactly;</item>
    /// <item>acyclic input and output type graphs — a recursive type cannot be described as a finite schema.</item>
    /// </list>
    /// Each problem names the offending type and member or the full cycle path.
    /// </summary>
    public static class ModDevelopmentContractInspector
    {
        /// <summary>Returns every problem of <paramref name="command"/>; empty when it may register.</summary>
        public static List<string> Inspect(ModDevelopmentCommand command, JsonSerializerOptions options)
        {
            var problems = new List<string>();
            if (string.IsNullOrWhiteSpace(command.Name) || command.Name.Any(char.IsWhiteSpace))
                problems.Add($"the name {(command.Name == null ? "null" : "'" + command.Name + "'")} must be nonblank and contain no whitespace");
            if (string.IsNullOrWhiteSpace(command.Description))
                problems.Add("the description is empty; describe the command in one or two sentences");
            InspectFields(command.GetType(), problems);

            if (command.InputType != null)
                InspectInput(command.InputType, options, problems);
            if (command.OutputType != null)
                Walk(command.OutputType, command.OutputType.Name, new List<(Type, string)>(), new HashSet<Type>(), false, options, problems);
            return problems;
        }

        /// <summary>
        /// Inserts the declared default discriminator (<see cref="ModDevelopmentDefaultVariantAttribute"/>) of a
        /// polymorphic input when the request omits it.
        /// </summary>
        public static void ApplyDefaultVariant(JsonObject arguments, Type type, JsonSerializerOptions options)
        {
            var declared = type.GetCustomAttribute<ModDevelopmentDefaultVariantAttribute>();
            var polymorphism = declared == null ? null : options.GetTypeInfo(type).PolymorphismOptions;
            if (polymorphism != null && arguments[polymorphism.TypeDiscriminatorPropertyName] == null)
                arguments[polymorphism.TypeDiscriminatorPropertyName] = declared.Discriminator;
        }

        private static void InspectFields(Type type, List<string> problems)
        {
            for (var current = type; current != null && current != typeof(ModDevelopmentCommand); current = current.BaseType)
            {
                if (current.IsGenericType && current.GetGenericTypeDefinition() == typeof(ModDevelopmentCommand<,>))
                    break;
                const BindingFlags Declared = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
                foreach (var field in current.GetFields(Declared))
                {
                    var name = field.Name.StartsWith('<') && field.Name.Contains(">k__BackingField", StringComparison.Ordinal)
                        ? "auto-property '" + field.Name[1..field.Name.IndexOf('>')] + "'"
                        : "field '" + field.Name + "'";
                    if (!field.IsInitOnly)
                        problems.Add($"{current.FullName}: instance {name} ({field.FieldType.Name}) is mutable; command instances are shared by all calls, so make it readonly or keep per-call state in ModDevelopmentContext");
                    if (field.FieldType != typeof(string) && (field.FieldType.IsArray || typeof(IEnumerable).IsAssignableFrom(field.FieldType)))
                        problems.Add($"{current.FullName}: instance {name} holds a collection ({field.FieldType.Name}); collections in a shared command instance become per-call state, keep them in locals or ModDevelopmentContext");
                }
            }
        }

        private static void InspectInput(Type input, JsonSerializerOptions options, List<string> problems)
        {
            JsonTypeInfo info;
            try
            {
                info = options.GetTypeInfo(input);
            }
            catch (Exception error) when (error is InvalidOperationException or NotSupportedException or ArgumentException)
            {
                problems.Add($"input type {input.FullName} cannot be serialized: {error.Message}");
                return;
            }

            if (info.Kind != JsonTypeInfoKind.Object)
            {
                problems.Add($"input type {input.FullName} must be a class with properties (a JSON object), not {info.Kind}");
                return;
            }

            var variants = info.PolymorphismOptions?.DerivedTypes.Select(derived => derived.DerivedType).ToArray() ?? new[] { input };
            var discriminator = info.PolymorphismOptions?.TypeDiscriminatorPropertyName;
            if (discriminator != null && ModDevelopmentProtocol.EnvelopeFields.Contains(discriminator))
                problems.Add($"input type {input.FullName} uses the reserved envelope name '{discriminator}' as its discriminator; reserved names: {string.Join(", ", ModDevelopmentProtocol.EnvelopeFields)}");
            foreach (var derived in info.PolymorphismOptions?.DerivedTypes ?? Enumerable.Empty<JsonDerivedType>())
            {
                if (derived.TypeDiscriminator is not string)
                    problems.Add($"input type {input.FullName}: derived type {derived.DerivedType.FullName} needs a string discriminator so requests can select it");
            }

            var declared = input.GetCustomAttribute<ModDevelopmentDefaultVariantAttribute>();
            if (declared != null && !(info.PolymorphismOptions?.DerivedTypes.Any(derived => Equals(derived.TypeDiscriminator, declared.Discriminator)) ?? false))
                problems.Add($"input type {input.FullName} declares the default variant '{declared.Discriminator}', which is not one of its [JsonDerivedType] discriminators");

            foreach (var variant in variants)
            {
                foreach (var property in options.GetTypeInfo(variant).Properties)
                {
                    if (ModDevelopmentProtocol.EnvelopeFields.Contains(property.Name))
                        problems.Add($"input type {variant.FullName} declares the reserved envelope name '{property.Name}'; reserved names: {string.Join(", ", ModDevelopmentProtocol.EnvelopeFields)} (read the operation id from ModDevelopmentContext.OperationId)");
                }
            }

            Walk(input, input.Name, new List<(Type, string)>(), new HashSet<Type>(), true, options, problems);
        }

        private static void Walk(Type declared, string member, List<(Type Type, string Member)> stack, HashSet<Type> verified,
            bool input, JsonSerializerOptions options, List<string> problems)
        {
            var type = ModDevelopmentJsonTypes.Underlying(declared);
            if (input ? ModDevelopmentJsonTypes.IsInputLeaf(type) : ModDevelopmentJsonTypes.IsOutputLeaf(type))
                return;

            var cycle = stack.FindIndex(entry => entry.Type == type);
            if (cycle >= 0)
            {
                var path = stack.Skip(cycle).Select(entry => entry.Member).Append(member);
                problems.Add($"{(input ? "input" : "output")} type graph is recursive: {string.Join(" -> ", path)} returns to {type.FullName}; contracts must be acyclic");
                return;
            }

            if (!verified.Add(type))
                return;

            JsonTypeInfo info;
            try
            {
                info = options.GetTypeInfo(type);
            }
            catch (Exception error) when (error is InvalidOperationException or NotSupportedException or ArgumentException)
            {
                problems.Add($"type {type.FullName} at '{member}' cannot be serialized: {error.Message}");
                return;
            }

            if (info.Kind == JsonTypeInfoKind.Enumerable)
            {
                Walk(info.ElementType, member + "[]", stack, verified, input, options, problems);
                return;
            }

            stack.Add((type, member));
            switch (info.Kind)
            {
                case JsonTypeInfoKind.Dictionary:
                    if (input)
                        problems.Add($"input member '{member}' is a dictionary ({type.Name}); declare a class with named properties instead");
                    else
                        Walk(info.ElementType, member + "{}", stack, verified, false, options, problems);
                    break;
                case JsonTypeInfoKind.Object:
                    foreach (var derived in info.PolymorphismOptions?.DerivedTypes ?? Enumerable.Empty<JsonDerivedType>())
                    {
                        if (derived.DerivedType != type)
                            Walk(derived.DerivedType, member + "<" + (derived.TypeDiscriminator ?? derived.DerivedType.Name) + ">", stack, verified, input, options, problems);
                    }

                    foreach (var property in info.Properties)
                    {
                        if (input && property.Set == null)
                            problems.Add($"input type {type.FullName}: property '{property.Name}' has no setter, so a request could never set it");
                        Walk(property.PropertyType, type.Name + "." + property.Name, stack, verified, input, options, problems);
                    }
                    break;
                default:
                    if (input)
                        problems.Add($"input member '{member}' has type {type.FullName}, which the contract binder cannot validate; use string, boolean, a number, an enum, a class, an array or JsonNode");
                    break;
            }
            stack.RemoveAt(stack.Count - 1);
        }
    }
}
