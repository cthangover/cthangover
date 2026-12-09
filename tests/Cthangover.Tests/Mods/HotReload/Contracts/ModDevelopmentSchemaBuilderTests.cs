namespace Cthangover.Tests.Mods.HotReload.Contracts
{
    using System.Linq;
    using System.Text.Json.Nodes;
    using Cthangover.Core.Mods.HotReload.Contracts;
    using Cthangover.Tests.Mods.HotReload.Contracts.Fixtures;

    /// <summary>Schemas are generated from the contract types and carry the limits the binder enforces.</summary>
    public sealed class ModDevelopmentSchemaBuilderTests
    {
        private static JsonObject Build(System.Type type, bool defaults = true)
            => new ModDevelopmentSchemaBuilder(ModDevelopmentProtocol.CreateOptions(), defaults).Build(type).AsObject();

        [Fact]
        public void FlatInput_PublishesNamesRequiredRangesDefaultsAndDescriptions()
        {
            var schema = Build(typeof(ProbeInput));
            var properties = schema["properties"]!.AsObject();
            Assert.True(schema["additionalProperties"]?.GetValue<bool>() == false, "Strict inputs forbid unknown members in the schema too: " + schema.ToJsonString());
            Assert.True(schema["required"]!.AsArray().Select(item => item!.GetValue<string>()).SequenceEqual(new[] { "name" }),
                "Only name is required: " + schema.ToJsonString());
            Assert.True(properties["limit"]!["minimum"]!.GetValue<double>() == 1 && properties["limit"]!["maximum"]!.GetValue<double>() == 50,
                "The [Range(1, 50)] of limit must appear as minimum/maximum: " + properties["limit"]!.ToJsonString());
            Assert.True(properties["limit"]!["default"]!.GetValue<int>() == 30, "The property initializer is the published default: " + properties["limit"]!.ToJsonString());
            Assert.True(properties["mode"]!["default"]!.GetValue<string>() == "fast", "Enum defaults use wire names: " + properties["mode"]!.ToJsonString());
            Assert.True(properties["tags"]!["maxItems"]!.GetValue<int>() == 3, "[MaxLength] on an array is maxItems: " + properties["tags"]!.ToJsonString());
            Assert.True(properties["name"]!["description"]!.GetValue<string>() == "Name echoed back.", "[Description] flows into the schema: " + properties["name"]!.ToJsonString());
            Assert.True(properties["nested"]!["properties"]!["depth"]!["maximum"]!.GetValue<double>() == 9, "Nested limits are published as well: " + schema.ToJsonString());
        }

        [Fact]
        public void PolymorphicInput_IsAnyOfWithConstDiscriminators_AndDefaultVariant()
        {
            var schema = Build(typeof(AreaInput));
            var variants = schema["anyOf"]!.AsArray();
            var areas = variants.Select(variant => variant!["properties"]!["area"]!["const"]!.GetValue<string>()).ToArray();
            Assert.True(areas.SequenceEqual(new[] { "node", "mod" }), "Each derived type is one anyOf branch selected by its discriminator: " + schema.ToJsonString());
            Assert.True(variants[0]!["required"]!.AsArray().Any(item => item!.GetValue<string>() == "path"), "The node branch requires path: " + schema.ToJsonString());
            Assert.True(variants[1]!["properties"]!["mod"]!["pattern"]!.GetValue<string>() == "^(?:[a-z_]{1,16})$",
                "[RegularExpression] becomes an anchored pattern: " + schema.ToJsonString());
            Assert.True(schema["properties"]!["area"]!["default"]!.GetValue<string>() == "node",
                "The declared default variant is published on the discriminator: " + schema.ToJsonString());
            Assert.False(schema["required"]?.AsArray().Any(item => item!.GetValue<string>() == "area") ?? false,
                "A defaulted discriminator is not required: " + schema.ToJsonString());
        }

        [Fact]
        public void Output_DoesNotPublishDefaults()
        {
            var schema = Build(typeof(ProbeOutput), defaults: false);
            Assert.True(schema["properties"]!["mode"]!["default"] == null, "Outputs are always written, so a default would mislead: " + schema.ToJsonString());
        }
    }
}
