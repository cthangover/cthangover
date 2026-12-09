namespace Cthangover.Core.Mods.HotReload.Impls.NodeMotion
{
    using System;
    using System.Text.Json;
    using System.Text.Json.Nodes;
    using Cthangover.Core.Mods.HotReload.Contracts;
    using Godot;

    /// <summary>
    /// Converts JSON request values to the native type a node property declares, and the arithmetic the motion
    /// commands need. The input contracts accept any JSON for a value (its type depends on the property), so this is
    /// where a value of the wrong shape is refused, naming the field, the property, its type and the expected shape.
    /// </summary>
    internal static class NodePropertyValues
    {
        /// <summary>The declared type of a writable property; refuses unknown and read-only properties.</summary>
        internal static Variant.Type WritableType(Node node, string name)
        {
            foreach (var property in node.GetPropertyList())
            {
                if (property["name"].AsString() != name)
                    continue;

                var usage = (PropertyUsageFlags)property["usage"].AsInt64();
                if ((usage & PropertyUsageFlags.ReadOnly) != 0)
                    throw new ArgumentException($"field 'property' received \"{name}\", a read-only property of {node.GetPath()}; choose a writable property.");
                return (Variant.Type)property["type"].AsInt32();
            }

            throw new ArgumentException($"field 'property' received \"{name}\", which {node.GetPath()} ({node.GetType().Name}) does not have; list its properties with node.inspect list_properties=true.");
        }

        /// <summary>Reads <paramref name="json"/> (from <paramref name="field"/>) as a value of <paramref name="type"/>.</summary>
        internal static Variant Read(JsonNode json, Variant.Type type, string field)
        {
            return type switch
            {
                Variant.Type.Bool => Kind(json, field, type, JsonValueKind.True, JsonValueKind.False) ? json.GetValue<bool>() : default,
                Variant.Type.Int => Integer(json, field, type),
                Variant.Type.Float => Number(json, field, type),
                Variant.Type.String => Text(json, field, type),
                Variant.Type.StringName => new StringName(Text(json, field, type)),
                Variant.Type.NodePath => new NodePath(Text(json, field, type)),
                Variant.Type.Vector2 => Vector2Value(Coordinates(json, 2, field, type)),
                Variant.Type.Vector3 => Vector3Value(Coordinates(json, 3, field, type)),
                Variant.Type.Vector4 => Vector4Value(Coordinates(json, 4, field, type)),
                Variant.Type.Color => ColorValue(Coordinates(json, 4, field, type)),
                Variant.Type.Quaternion => Rotation(Coordinates(json, 4, field, type), field),
                _ => throw new ArgumentException($"field '{field}': properties of type {type} cannot be written by the node commands; supported are bool, int, float, string, StringName, NodePath, Vector2/3/4, Color and Quaternion."),
            };
        }

        /// <summary>True for the property types <c>node.tween</c> can interpolate.</summary>
        internal static bool CanTween(Variant.Type type) => type is Variant.Type.Float or Variant.Type.Int
            or Variant.Type.Vector2 or Variant.Type.Vector3 or Variant.Type.Vector4 or Variant.Type.Color
            or Variant.Type.Quaternion;

        /// <summary>True for the property types <c>node.sine</c> can oscillate.</summary>
        internal static bool CanOscillate(Variant.Type type) => type is Variant.Type.Float
            or Variant.Type.Vector2 or Variant.Type.Vector3 or Variant.Type.Vector4;

        /// <summary><paramref name="from"/> moved by <paramref name="sign"/> times <paramref name="delta"/>.</summary>
        internal static Variant Offset(Variant from, Variant delta, int sign) => from.VariantType switch
        {
            Variant.Type.Float => from.AsDouble() + sign * delta.AsDouble(),
            Variant.Type.Vector2 => from.AsVector2() + sign * delta.AsVector2(),
            Variant.Type.Vector3 => from.AsVector3() + sign * delta.AsVector3(),
            Variant.Type.Vector4 => from.AsVector4() + sign * delta.AsVector4(),
            _ => throw new ArgumentException("Sine motion needs a float or vector property."),
        };

        private static bool Kind(JsonNode json, string field, Variant.Type type, params JsonValueKind[] kinds)
        {
            var kind = json is JsonValue ? json.GetValueKind() : json is JsonArray ? JsonValueKind.Array : JsonValueKind.Object;
            if (Array.IndexOf(kinds, kind) >= 0)
                return true;
            throw new ArgumentException($"field '{field}' received {ModDevelopmentInputValidator.Preview(json)}, but the property has type {type} and needs {Expected(type)}.");
        }

        private static long Integer(JsonNode json, string field, Variant.Type type)
        {
            Kind(json, field, type, JsonValueKind.Number);
            return json.AsValue().TryGetValue<long>(out var number) ? number
                : throw new ArgumentException($"field '{field}' received {ModDevelopmentInputValidator.Preview(json)}, but the property has type Int and needs a whole number within 64 bits.");
        }

        private static double Number(JsonNode json, string field, Variant.Type type)
        {
            Kind(json, field, type, JsonValueKind.Number);
            var number = json.GetValue<double>();
            return double.IsFinite(number) ? number
                : throw new ArgumentException($"field '{field}' received {ModDevelopmentInputValidator.Preview(json)}, which is not a finite number.");
        }

        private static string Text(JsonNode json, string field, Variant.Type type)
        {
            Kind(json, field, type, JsonValueKind.String);
            return json.GetValue<string>();
        }

        private static float[] Coordinates(JsonNode json, int count, string field, Variant.Type type)
        {
            if (json is not JsonArray array || array.Count != count)
                throw new ArgumentException($"field '{field}' received {ModDevelopmentInputValidator.Preview(json)}, but the property has type {type} and needs {Expected(type)}.");

            var components = new float[count];
            for (var index = 0; index < count; index++)
            {
                var component = array[index];
                if (component is not JsonValue value || value.GetValueKind() != JsonValueKind.Number)
                    throw new ArgumentException($"field '{field}[{index}]' received {ModDevelopmentInputValidator.Preview(component)}; every component of {type} must be a number.");
                components[index] = (float)value.GetValue<double>();
                if (!float.IsFinite(components[index]))
                    throw new ArgumentException($"field '{field}[{index}]' received {ModDevelopmentInputValidator.Preview(component)}, which exceeds the finite 32-bit float range of Godot coordinates.");
            }
            return components;
        }

        private static string Expected(Variant.Type type) => type switch
        {
            Variant.Type.Bool => "true or false",
            Variant.Type.Int => "a whole number",
            Variant.Type.Float => "a number",
            Variant.Type.String or Variant.Type.StringName or Variant.Type.NodePath => "a string",
            Variant.Type.Vector2 => "an array of 2 numbers",
            Variant.Type.Vector3 => "an array of 3 numbers",
            Variant.Type.Vector4 => "an array of 4 numbers",
            Variant.Type.Color => "an array of 4 numbers (r, g, b, a)",
            Variant.Type.Quaternion => "an array of 4 numbers (x, y, z, w)",
            _ => "a supported value",
        };

        private static Vector2 Vector2Value(float[] a) => new(a[0], a[1]);

        private static Vector3 Vector3Value(float[] a) => new(a[0], a[1], a[2]);

        private static Vector4 Vector4Value(float[] a) => new(a[0], a[1], a[2], a[3]);

        private static Color ColorValue(float[] a) => new(a[0], a[1], a[2], a[3]);

        private static Quaternion Rotation(float[] a, string field)
        {
            var rotation = new Quaternion(a[0], a[1], a[2], a[3]);
            var length = rotation.LengthSquared();
            if (!float.IsFinite(length) || length < 1e-10f)
                throw new ArgumentException($"field '{field}': a rotation quaternion needs a finite, nonzero length.");
            return rotation.Normalized();
        }
    }
}
