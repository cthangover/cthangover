namespace Cthangover.Core.Mods.HotReload.Impls.Nodes
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using System.Text.Json;
    using System.Text.Json.Nodes;
    using Godot;

    /// <summary>
    /// Resolves live nodes by path and reads explicitly requested Godot properties and managed instance fields into
    /// detached JSON. Shared by <c>node.inspect</c>, <c>inspect</c> (<c>area=node</c> with a path) and the
    /// <c>node.*</c> motion commands, which report the property value they leave behind. Godot-bound; no command
    /// logic. The request limits (64 names) are enforced by the input contracts before this runs.
    /// </summary>
    internal static class NodeSnapshotReader
    {
        private const int TextLimit = 4096;
        private const int ChildLimit = 128;

        /// <summary>Snapshot of the node at <paramref name="nodePath"/> with the requested properties and fields.</summary>
        internal static NodeSnapshot Read(SceneTree tree, string nodePath, string[] wanted, bool listProperties, string[] fields)
        {
            var node = Resolve(tree, nodePath);
            var properties = new JsonObject();
            List<NodePropertyDescriptor> propertyList = null;
            if (wanted != null || listProperties)
            {
                var available = new HashSet<string>(StringComparer.Ordinal);
                if (listProperties)
                    propertyList = new List<NodePropertyDescriptor>();
                foreach (var property in node.GetPropertyList())
                {
                    var name = property["name"].AsString();
                    available.Add(name);
                    if (listProperties)
                        propertyList.Add(new NodePropertyDescriptor
                        {
                            Name = name, Type = ((Variant.Type)property["type"].AsInt32()).ToString(), Usage = property["usage"].AsInt32(),
                        });
                }

                foreach (var name in wanted ?? Array.Empty<string>())
                {
                    if (!available.Contains(name))
                        throw new ArgumentException($"field 'properties' names \"{name}\", which node {node.GetPath()} ({node.GetType().Name}) does not have; send list_properties=true to see its property names.");
                    properties[name] = Value(node.Get(name));
                }
            }

            return new NodeSnapshot
            {
                Path = node.GetPath().ToString(),
                Id = node.GetInstanceId(),
                Type = node.GetType().FullName,
                Children = node.GetChildren().Take(ChildLimit).Select(child => child.Name.ToString()).ToArray(),
                Properties = properties,
                Fields = ReadFields(node, fields),
                PropertyList = propertyList?.ToArray(),
            };
        }

        /// <summary>The node at the absolute or root-relative <paramref name="nodePath"/>; refuses a missing node.</summary>
        internal static Node Resolve(SceneTree tree, string nodePath)
        {
            using var path = new NodePath(nodePath);
            return tree.Root.GetNodeOrNull(path)
                ?? throw new ArgumentException($"field 'path' received \"{nodePath}\", which resolves to no node in the live tree; find paths with inspect area=node query=<part of a name>.");
        }

        /// <summary>A Godot value as detached JSON: scalars as JSON, math types as text, containers and objects as summaries.</summary>
        internal static JsonNode Value(Variant value)
        {
            switch (value.VariantType)
            {
                case Variant.Type.Nil: return null;
                case Variant.Type.Bool: return JsonValue.Create(value.AsBool());
                case Variant.Type.Int: return JsonValue.Create(value.AsInt64());
                case Variant.Type.Float when double.IsFinite(value.AsDouble()): return JsonValue.Create(value.AsDouble());
                case Variant.Type.Array: return new JsonObject { ["type"] = "Array", ["count"] = value.AsGodotArray().Count };
                case Variant.Type.Dictionary: return new JsonObject { ["type"] = "Dictionary", ["count"] = value.AsGodotDictionary().Count };
                case Variant.Type.Object:
                    return value.AsGodotObject() is Node node
                        ? new JsonObject { ["type"] = node.GetType().FullName, ["path"] = node.IsInsideTree() ? node.GetPath().ToString() : null }
                        : new JsonObject { ["type"] = value.AsGodotObject()?.GetType().FullName };
                case Variant.Type.String:
                case Variant.Type.StringName:
                case Variant.Type.NodePath:
                case Variant.Type.Vector2:
                case Variant.Type.Vector3:
                case Variant.Type.Vector4:
                case Variant.Type.Color:
                case Variant.Type.Transform2D:
                case Variant.Type.Transform3D:
                    return JsonValue.Create(Clip(value.AsString()));
                default: return new JsonObject { ["type"] = value.VariantType.ToString() };
            }
        }

        private static JsonObject ReadFields(Node node, string[] names)
        {
            var result = new JsonObject();
            foreach (var name in names ?? Array.Empty<string>())
            {
                FieldInfo field = null;
                for (var type = node.GetType(); type != null && type.Assembly != typeof(Node).Assembly; type = type.BaseType)
                {
                    field = type.GetField(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
                    if (field != null)
                        break;
                }

                if (field == null)
                    throw new ArgumentException($"field 'fields' names \"{name}\", which is not a managed instance field of {node.GetType().FullName} or its managed base types (field names are case-sensitive).");
                result[name] = ManagedValue(field.GetValue(node));
            }
            return result;
        }

        private static JsonNode ManagedValue(object value)
        {
            return value switch
            {
                null => null,
                string text => JsonValue.Create(Clip(text)),
                bool or int or uint or long or ulong or short or ushort or byte or sbyte or decimal => JsonSerializer.SerializeToNode(value),
                float number when float.IsFinite(number) => JsonValue.Create(number),
                double number when double.IsFinite(number) => JsonValue.Create(number),
                Enum enumeration => JsonValue.Create(enumeration.ToString()),
                Node node => new JsonObject { ["type"] = node.GetType().FullName, ["path"] = node.IsInsideTree() ? node.GetPath().ToString() : null },
                System.Collections.ICollection collection => new JsonObject { ["type"] = value.GetType().FullName, ["count"] = collection.Count },
                _ => new JsonObject { ["type"] = value.GetType().FullName },
            };
        }

        private static string Clip(string text) => text.Length > TextLimit ? text[..TextLimit] : text;
    }
}
