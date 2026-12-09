namespace Cthangover.Core.Mods.HotReload.Contracts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Globalization;
    using System.Linq;
    using System.Reflection;
    using System.Text.Json;
    using System.Text.Json.Nodes;
    using System.Text.Json.Serialization.Metadata;
    using System.Text.RegularExpressions;

    /// <summary>
    /// Checks a request's arguments against a command's input type before anything is deserialized, and reports every
    /// problem it finds instead of stopping at the first. System.Text.Json alone throws on the first mismatch, does not
    /// know ranges, and phrases its errors in CLR terms; callers of the protocol need the full list in wire terms.
    /// <para>
    /// The checks walk the same <see cref="JsonTypeInfo"/> metadata the serializer will use, so names, required members
    /// and polymorphic variants cannot drift from the binding: unknown members (strict, like
    /// <c>JsonUnmappedMemberHandling.Disallow</c>), missing <c>[JsonRequired]</c>/<c>required</c> members, JSON kinds,
    /// integer width, enum names, discriminators, and the data annotations <see cref="RangeAttribute"/>,
    /// <see cref="MinLengthAttribute"/>, <see cref="MaxLengthAttribute"/> and <see cref="RegularExpressionAttribute"/>.
    /// A JSON <c>null</c> counts as an absent optional member. Every message names the full field path, the received
    /// value and the broken rule.
    /// </para>
    /// </summary>
    public static class ModDevelopmentInputValidator
    {
        private const int ValuePreviewLength = 80;

        /// <summary>Returns every problem of <paramref name="arguments"/> as <paramref name="type"/>; empty when it binds.</summary>
        public static List<string> Validate(JsonObject arguments, Type type, JsonSerializerOptions options)
        {
            var problems = new List<string>();
            ValidateObject(arguments, type, "", options, problems);
            return problems;
        }

        /// <summary>Formats a received value for a message, shortened to a readable preview.</summary>
        public static string Preview(JsonNode value)
        {
            var text = value?.ToJsonString() ?? "null";
            return text.Length > ValuePreviewLength ? text[..ValuePreviewLength] + "..." : text;
        }

        private static void ValidateObject(JsonObject value, Type type, string path, JsonSerializerOptions options, List<string> problems)
        {
            var info = options.GetTypeInfo(type);
            var polymorphism = info.PolymorphismOptions;
            if (polymorphism == null || polymorphism.DerivedTypes.Count == 0)
            {
                ValidateMembers(value, info, path, null, options, problems);
                return;
            }

            var discriminator = polymorphism.TypeDiscriminatorPropertyName;
            var allowed = polymorphism.DerivedTypes.Select(derived => derived.TypeDiscriminator?.ToString()).ToArray();
            var field = Join(path, discriminator);
            if (!value.TryGetPropertyValue(discriminator, out var selector) || selector == null)
            {
                problems.Add($"missing required field '{field}' (string, one of: {string.Join(", ", allowed)})");
                return;
            }

            var name = selector is JsonValue text && text.TryGetValue<string>(out var parsed) ? parsed : null;
            var variant = polymorphism.DerivedTypes.FirstOrDefault(derived => derived.TypeDiscriminator?.ToString() == name);
            if (name == null || variant.DerivedType == null)
            {
                problems.Add($"invalid value {Preview(selector)} for field '{field}': allowed values are {string.Join(", ", allowed)}");
                return;
            }

            ValidateMembers(value, options.GetTypeInfo(variant.DerivedType), path, discriminator, options, problems);
        }

        private static void ValidateMembers(JsonObject value, JsonTypeInfo info, string path, string discriminator,
            JsonSerializerOptions options, List<string> problems)
        {
            var accepted = info.Properties.Select(property => property.Name).ToList();
            if (discriminator != null)
                accepted.Insert(0, discriminator);
            foreach (var (name, _) in value)
            {
                if (!accepted.Contains(name, StringComparer.Ordinal))
                {
                    var scope = path.Length == 0 ? "accepted fields are " : $"accepted fields of '{path}' are ";
                    problems.Add($"unknown field '{Join(path, name)}': " + scope
                        + (accepted.Count == 0 ? "none" : string.Join(", ", accepted.Order(StringComparer.Ordinal))));
                }
            }

            foreach (var property in info.Properties)
            {
                var field = Join(path, property.Name);
                if (!value.TryGetPropertyValue(property.Name, out var member))
                {
                    if (property.IsRequired)
                        problems.Add($"missing required field '{field}' ({ModDevelopmentJsonTypes.Describe(property.PropertyType)})");
                    continue;
                }

                if (member == null && property.IsRequired)
                {
                    problems.Add($"invalid value null for field '{field}': the field is required ({ModDevelopmentJsonTypes.Describe(property.PropertyType)})");
                    continue;
                }

                ValidateValue(member, property.PropertyType, property.AttributeProvider, field, options, problems);
            }
        }

        private static void ValidateValue(JsonNode value, Type declared, ICustomAttributeProvider attributes, string field,
            JsonSerializerOptions options, List<string> problems)
        {
            var type = ModDevelopmentJsonTypes.Underlying(declared);
            if (value == null)
            {
                if (declared.IsValueType && Nullable.GetUnderlyingType(declared) == null)
                    problems.Add($"invalid type for field '{field}': expected {ModDevelopmentJsonTypes.Describe(type)}, received null");
                return;
            }

            if (ModDevelopmentJsonTypes.IsJsonTree(type))
            {
                if (typeof(JsonObject).IsAssignableFrom(type) && value is not JsonObject
                    || typeof(JsonArray).IsAssignableFrom(type) && value is not JsonArray)
                    WrongKind(value, type, field, problems);
                return;
            }

            if (ModDevelopmentJsonTypes.IsInputLeaf(type))
            {
                ValidateLeaf(value, type, attributes, field, problems);
                return;
            }

            var element = ModDevelopmentJsonTypes.ElementType(type);
            if (element != null)
            {
                if (value is not JsonArray array)
                {
                    WrongKind(value, type, field, problems);
                    return;
                }

                CheckLength(array.Count, "items", Preview(value), attributes, field, problems);
                for (var index = 0; index < array.Count; index++)
                    ValidateValue(array[index], element, null, field + "[" + index + "]", options, problems);
                return;
            }

            if (value is not JsonObject nested)
            {
                WrongKind(value, type, field, problems);
                return;
            }

            ValidateObject(nested, type, field, options, problems);
        }

        private static void ValidateLeaf(JsonNode value, Type type, ICustomAttributeProvider attributes, string field, List<string> problems)
        {
            var kind = value.GetValueKind();
            if (type == typeof(string))
            {
                if (kind != JsonValueKind.String)
                {
                    WrongKind(value, type, field, problems);
                    return;
                }

                var text = value.GetValue<string>();
                CheckLength(text.Length, "characters", Preview(value), attributes, field, problems);
                foreach (var pattern in Attributes<RegularExpressionAttribute>(attributes))
                {
                    var match = Regex.Match(text, pattern.Pattern);
                    if (!match.Success || match.Index != 0 || match.Length != text.Length)
                        problems.Add($"invalid value {Preview(value)} for field '{field}': the value must match the pattern {pattern.Pattern}");
                }
                return;
            }

            if (type == typeof(bool))
            {
                if (kind is not (JsonValueKind.True or JsonValueKind.False))
                    WrongKind(value, type, field, problems);
                return;
            }

            if (type.IsEnum)
            {
                var names = ModDevelopmentJsonTypes.EnumNames(type);
                if (kind != JsonValueKind.String || !names.Contains(value.GetValue<string>(), StringComparer.Ordinal))
                    problems.Add($"invalid value {Preview(value)} for field '{field}': allowed values are {string.Join(", ", names)}");
                return;
            }

            if (kind != JsonValueKind.Number)
            {
                WrongKind(value, type, field, problems);
                return;
            }

            var parsed = double.Parse(value.ToJsonString(), NumberStyles.Float, CultureInfo.InvariantCulture);
            if (ModDevelopmentJsonTypes.IsInteger(type))
            {
                var (minimum, maximum) = ModDevelopmentJsonTypes.IntegerBounds(type);
                if (!decimal.TryParse(value.ToJsonString(), NumberStyles.Float, CultureInfo.InvariantCulture, out var exact)
                    || exact != decimal.Truncate(exact))
                {
                    problems.Add($"invalid value {Preview(value)} for field '{field}': expected an integer");
                    return;
                }

                if (exact < minimum || exact > maximum)
                {
                    problems.Add($"invalid value {Preview(value)} for field '{field}': expected an integer between {minimum} and {maximum}");
                    return;
                }
            }
            else if (type == typeof(float) && Math.Abs(parsed) > float.MaxValue)
            {
                problems.Add($"invalid value {Preview(value)} for field '{field}': the number is outside the range of a 32-bit float");
                return;
            }

            foreach (var range in Attributes<RangeAttribute>(attributes))
            {
                var minimum = Convert.ToDouble(range.Minimum, CultureInfo.InvariantCulture);
                var maximum = Convert.ToDouble(range.Maximum, CultureInfo.InvariantCulture);
                var bounds = $" (allowed range {Format(range.Minimum)}..{Format(range.Maximum)})";
                if (parsed < minimum)
                    problems.Add($"invalid value {Preview(value)} for field '{field}': minimum allowed is {Format(range.Minimum)}" + bounds);
                else if (parsed > maximum)
                    problems.Add($"invalid value {Preview(value)} for field '{field}': maximum allowed is {Format(range.Maximum)}" + bounds);
            }
        }

        private static void CheckLength(int length, string unit, string preview, ICustomAttributeProvider attributes, string field,
            List<string> problems)
        {
            foreach (var minimum in Attributes<MinLengthAttribute>(attributes))
            {
                if (length < minimum.Length)
                    problems.Add($"invalid value {preview} for field '{field}': it has {length} {unit}, the minimum allowed is {minimum.Length}");
            }

            foreach (var maximum in Attributes<MaxLengthAttribute>(attributes))
            {
                if (maximum.Length >= 0 && length > maximum.Length)
                    problems.Add($"invalid value {preview} for field '{field}': it has {length} {unit}, the maximum allowed is {maximum.Length}");
            }
        }

        private static void WrongKind(JsonNode value, Type type, string field, List<string> problems)
        {
            var kind = value is JsonObject ? "object" : value is JsonArray ? "array" : value.GetValueKind() switch
            {
                JsonValueKind.String => "string",
                JsonValueKind.Number => "number",
                JsonValueKind.True or JsonValueKind.False => "boolean",
                _ => "null",
            };
            problems.Add($"invalid type for field '{field}': expected {ModDevelopmentJsonTypes.Describe(type)}, received {kind} {Preview(value)}");
        }

        private static IEnumerable<T> Attributes<T>(ICustomAttributeProvider attributes) where T : Attribute
            => attributes?.GetCustomAttributes(typeof(T), true).Cast<T>() ?? Enumerable.Empty<T>();

        private static string Format(object bound) => Convert.ToString(bound, CultureInfo.InvariantCulture);

        private static string Join(string path, string name) => path.Length == 0 ? name : path + "." + name;
    }
}
