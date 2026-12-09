namespace Cthangover.Core.Mods.HotReload.Contracts
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using System.Text.Json;
    using System.Text.Json.Nodes;
    using System.Text.Json.Serialization;

    /// <summary>
    /// Classifies CLR types the way the contract layer treats them on the wire. System.Text.Json describes objects
    /// and collections through <c>JsonTypeInfo</c>, but every scalar is the opaque kind <c>None</c>; the binder,
    /// the registration checks and the error messages need to know which JSON kind a scalar expects, so that one
    /// classification is shared by all of them.
    /// </summary>
    public static class ModDevelopmentJsonTypes
    {
        private static readonly HashSet<Type> Integers = new()
        {
            typeof(byte), typeof(sbyte), typeof(short), typeof(ushort), typeof(int), typeof(uint), typeof(long), typeof(ulong),
        };

        private static readonly HashSet<Type> Reals = new() { typeof(float), typeof(double), typeof(decimal) };

        private static readonly HashSet<Type> OutputLeaves = new()
        {
            typeof(char), typeof(Guid), typeof(DateTime), typeof(DateTimeOffset), typeof(TimeSpan), typeof(byte[]), typeof(object),
        };

        /// <summary>True for an integral CLR number.</summary>
        public static bool IsInteger(Type type) => Integers.Contains(type);

        /// <summary>True for a floating or decimal CLR number.</summary>
        public static bool IsReal(Type type) => Reals.Contains(type);

        /// <summary>True for a JSON tree type that accepts any value of its kind (<c>JsonNode</c> family, <c>JsonElement</c>).</summary>
        public static bool IsJsonTree(Type type) => typeof(JsonNode).IsAssignableFrom(type) || type == typeof(JsonElement);

        /// <summary>A scalar the input binder can validate exactly: string, boolean, number, enum or JSON tree.</summary>
        public static bool IsInputLeaf(Type type)
            => type == typeof(string) || type == typeof(bool) || IsInteger(type) || IsReal(type) || type.IsEnum || IsJsonTree(type);

        /// <summary>A type that output serialization writes as one JSON value and the graph walk need not enter.</summary>
        public static bool IsOutputLeaf(Type type) => IsInputLeaf(type) || OutputLeaves.Contains(type);

        /// <summary>Strips <see cref="Nullable{T}"/>.</summary>
        public static Type Underlying(Type type) => Nullable.GetUnderlyingType(type) ?? type;

        /// <summary>
        /// The wire names of an enum in value order: a member's <see cref="JsonStringEnumMemberNameAttribute"/> when it
        /// declares one (the protocol's <see cref="JsonStringEnumConverter"/> honours it too, e.g. for hyphenated names),
        /// otherwise its snake_case name.
        /// </summary>
        public static string[] EnumNames(Type type)
            => Enum.GetNames(type).Select(name => type.GetField(name)?.GetCustomAttribute<JsonStringEnumMemberNameAttribute>()?.Name
                ?? JsonNamingPolicy.SnakeCaseLower.ConvertName(name)).ToArray();

        /// <summary>Inclusive bounds of an integral CLR type.</summary>
        public static (decimal Minimum, decimal Maximum) IntegerBounds(Type type)
        {
            if (type == typeof(byte)) return (byte.MinValue, byte.MaxValue);
            if (type == typeof(sbyte)) return (sbyte.MinValue, sbyte.MaxValue);
            if (type == typeof(short)) return (short.MinValue, short.MaxValue);
            if (type == typeof(ushort)) return (ushort.MinValue, ushort.MaxValue);
            if (type == typeof(int)) return (int.MinValue, int.MaxValue);
            if (type == typeof(uint)) return (uint.MinValue, uint.MaxValue);
            if (type == typeof(long)) return (long.MinValue, long.MaxValue);
            return (ulong.MinValue, ulong.MaxValue);
        }

        /// <summary>The expectation phrase used in error messages, e.g. <c>integer</c> or <c>one of: texture, shader</c>.</summary>
        public static string Describe(Type type)
        {
            var underlying = Underlying(type);
            if (underlying == typeof(string)) return "string";
            if (underlying == typeof(bool)) return "boolean";
            if (IsInteger(underlying)) return "integer";
            if (IsReal(underlying)) return "number";
            if (underlying.IsEnum) return "string, one of: " + string.Join(", ", EnumNames(underlying));
            if (typeof(JsonObject).IsAssignableFrom(underlying)) return "object";
            if (typeof(JsonArray).IsAssignableFrom(underlying)) return "array";
            if (IsJsonTree(underlying)) return "any JSON value";
            var element = ElementType(underlying);
            return element != null ? "array of " + Describe(element) : "object";
        }

        /// <summary>The element type of an array or generic sequence, or null for anything else.</summary>
        public static Type ElementType(Type type)
        {
            if (type == typeof(string)) return null;
            if (type.IsArray) return type.GetElementType();
            var sequence = type.IsGenericType && type.GetGenericTypeDefinition() == typeof(IEnumerable<>)
                ? type : type.GetInterfaces().FirstOrDefault(IsGenericSequence);
            return sequence?.GetGenericArguments()[0];
        }

        private static bool IsGenericSequence(Type type) => type.IsGenericType && type.GetGenericTypeDefinition() == typeof(IEnumerable<>);
    }
}
