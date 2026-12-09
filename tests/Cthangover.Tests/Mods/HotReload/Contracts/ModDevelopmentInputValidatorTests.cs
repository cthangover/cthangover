namespace Cthangover.Tests.Mods.HotReload.Contracts
{
    using System.Linq;
    using System.Text.Json.Nodes;
    using Cthangover.Core.Mods.HotReload.Contracts;
    using Cthangover.Tests.Mods.HotReload.Contracts.Fixtures;

    /// <summary>Strict argument checks report every problem with the field path, the value and the broken rule.</summary>
    public sealed class ModDevelopmentInputValidatorTests
    {
        private static readonly System.Text.Json.JsonSerializerOptions Options = ModDevelopmentProtocol.CreateOptions();

        private static string[] Problems(string json, System.Type type)
            => ModDevelopmentInputValidator.Validate(JsonNode.Parse(json)!.AsObject(), type, Options).ToArray();

        [Fact]
        public void ValidArguments_HaveNoProblems()
        {
            var problems = Problems("""{"name":"a","limit":50,"offset":0,"mode":"slow_motion","tags":["x"],"nested":{"depth":9}}""", typeof(ProbeInput));
            Assert.True(problems.Length == 0, "Every value is inside its declared contract: " + string.Join(" | ", problems));
        }

        [Fact]
        public void OutOfRange_NamesFieldValueAndLimit()
        {
            var problems = Problems("""{"name":"a","limit":500}""", typeof(ProbeInput));
            Assert.True(problems.Length == 1, "Only the limit breaks the contract: " + string.Join(" | ", problems));
            Assert.True(problems[0].StartsWith("invalid value 500 for field 'limit': maximum allowed is 50", System.StringComparison.Ordinal),
                "A range refusal must state the value, the field and the maximum, got: " + problems[0]);
        }

        [Fact]
        public void BelowMinimum_NamesTheMinimum()
        {
            var problems = Problems("""{"name":"a","limit":0}""", typeof(ProbeInput));
            Assert.True(problems.Single().StartsWith("invalid value 0 for field 'limit': minimum allowed is 1", System.StringComparison.Ordinal),
                "Zero is below the declared minimum of one, got: " + string.Join(" | ", problems));
        }

        [Fact]
        public void UnknownField_ListsAcceptedFields()
        {
            var problems = Problems("""{"name":"a","limt":5}""", typeof(ProbeInput));
            Assert.True(problems.Single() == "unknown field 'limt': accepted fields are limit, mode, name, nested, offset, tags",
                "A misspelt field must be refused with the accepted names so the caller can correct it, got: " + string.Join(" | ", problems));
        }

        [Fact]
        public void MissingRequiredField_NamesFieldAndType()
        {
            var problems = Problems("""{"limit":5}""", typeof(ProbeInput));
            Assert.True(problems.Single() == "missing required field 'name' (string)",
                "The required name is absent, got: " + string.Join(" | ", problems));
        }

        [Fact]
        public void WrongType_NamesExpectedAndReceivedKind()
        {
            var problems = Problems("""{"name":"a","limit":"ten"}""", typeof(ProbeInput));
            Assert.True(problems.Single() == "invalid type for field 'limit': expected integer, received string \"ten\"",
                "A string for an integer member is a type error, got: " + string.Join(" | ", problems));
        }

        [Fact]
        public void SeveralProblems_AreAllReported()
        {
            var problems = Problems("""{"limit":99,"mode":"turbo","tags":["a","b","c","d"],"nested":{"depth":10,"x":1},"extra":true}""", typeof(ProbeInput));
            Assert.True(problems.Length == 7, "Missing name, unknown extra, limit, mode, tags count, nested depth and nested x are seven problems: " + string.Join(" | ", problems));
            Assert.Contains("unknown field 'nested.x': accepted fields of 'nested' are depth", problems);
            Assert.Contains(problems, problem => problem.StartsWith("invalid value 10 for field 'nested.depth': maximum allowed is 9", System.StringComparison.Ordinal));
            Assert.Contains("invalid value \"turbo\" for field 'mode': allowed values are fast, slow_motion", problems);
            Assert.Contains(problems, problem => problem.Contains("field 'tags': it has 4 items, the maximum allowed is 3", System.StringComparison.Ordinal));
        }

        [Fact]
        public void ArrayElements_ReportTheirIndex()
        {
            var problems = Problems("""{"name":"a","tags":["ok",7]}""", typeof(ProbeInput));
            Assert.True(problems.Single() == "invalid type for field 'tags[1]': expected string, received number 7",
                "The second tag is a number, got: " + string.Join(" | ", problems));
        }

        [Fact]
        public void IntegerWidth_IsChecked()
        {
            var problems = Problems("""{"name":"a","offset":3000000000}""", typeof(ProbeInput));
            Assert.True(problems.Single() == "invalid value 3000000000 for field 'offset': expected an integer between -2147483648 and 2147483647",
                "The offset does not fit a 32-bit integer, got: " + string.Join(" | ", problems));
        }

        [Fact]
        public void NullForOptionalMember_CountsAsAbsent_ButNotForRequired()
        {
            Assert.True(Problems("""{"name":"a","tags":null}""", typeof(ProbeInput)).Length == 0, "A null optional member is treated as omitted");
            var problems = Problems("""{"name":null}""", typeof(ProbeInput));
            Assert.True(problems.Single() == "invalid value null for field 'name': the field is required (string)",
                "Null cannot satisfy a required member, got: " + string.Join(" | ", problems));
        }

        [Fact]
        public void Polymorphic_UnknownDiscriminator_ListsAllowedValues()
        {
            var problems = Problems("""{"area":"tree"}""", typeof(AreaInput));
            Assert.True(problems.Single() == "invalid value \"tree\" for field 'area': allowed values are node, mod",
                "An unknown area must list the declared variants, got: " + string.Join(" | ", problems));
        }

        [Fact]
        public void Polymorphic_ValidatesOnlyTheSelectedVariant()
        {
            var problems = Problems("""{"area":"mod","path":"/root","mod":"Bad Id"}""", typeof(AreaInput));
            Assert.Contains("unknown field 'path': accepted fields are area, limit, mod", problems);
            Assert.Contains(problems, problem => problem.StartsWith("invalid value \"Bad Id\" for field 'mod': the value must match the pattern", System.StringComparison.Ordinal));
            Assert.True(problems.Length == 2, "path belongs to the node variant and the mod id breaks its pattern: " + string.Join(" | ", problems));
        }

        [Fact]
        public void Polymorphic_MissingDiscriminator_IsReported()
        {
            var problems = Problems("""{"path":"/root"}""", typeof(AreaInput));
            Assert.True(problems.Single() == "missing required field 'area' (string, one of: node, mod)",
                "Without the binder's default the validator itself requires the discriminator, got: " + string.Join(" | ", problems));
        }

        [Fact]
        public void PinnedEnumName_IsAcceptedAndPolicyNameRefused()
        {
            Assert.Empty(Problems("""{"modes":["filtered-support","reuse_contacts"]}""", typeof(RenamedModeInput)));
            var problems = Problems("""{"modes":["filtered_support"]}""", typeof(RenamedModeInput));
            Assert.True(problems.Single() == "invalid value \"filtered_support\" for field 'modes[0]': allowed values are plain, filtered-support, reuse_contacts",
                "A member pinned by JsonStringEnumMemberName answers only to its pinned name, got: " + string.Join(" | ", problems));
        }

        [Fact]
        public void PinnedEnumName_BindsThroughTheProtocolConverter()
        {
            var bound = System.Text.Json.JsonSerializer.Deserialize<RenamedModeInput>("""{"modes":["filtered-support","plain"]}""", Options);
            Assert.Equal(new[] { RenamedMode.FilteredSupport, RenamedMode.Plain }, bound!.Modes);
        }
    }
}
