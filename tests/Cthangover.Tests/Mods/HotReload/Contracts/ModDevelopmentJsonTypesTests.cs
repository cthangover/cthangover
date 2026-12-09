namespace Cthangover.Tests.Mods.HotReload.Contracts
{
    using Cthangover.Core.Mods.HotReload.Contracts;
    using Cthangover.Tests.Mods.HotReload.Contracts.Fixtures;

    /// <summary>The wire classification of CLR types shared by the validator, the schemas and the messages.</summary>
    public sealed class ModDevelopmentJsonTypesTests
    {
        [Fact]
        public void EnumNames_AreSnakeCaseInValueOrder()
        {
            Assert.True(ModDevelopmentJsonTypes.EnumNames(typeof(ProbeMode)) is ["fast", "slow_motion"],
                "Without attributes every member is named by the protocol's snake_case policy, in value order: "
                + string.Join(", ", ModDevelopmentJsonTypes.EnumNames(typeof(ProbeMode))));
        }

        [Fact]
        public void EnumNames_HonourJsonStringEnumMemberName()
        {
            var names = ModDevelopmentJsonTypes.EnumNames(typeof(RenamedMode));
            Assert.True(names is ["plain", "filtered-support", "reuse_contacts"],
                "A pinned member name replaces the snake_case name, the others keep the policy: " + string.Join(", ", names));
        }

        [Fact]
        public void Describe_ListsPinnedEnumNames()
        {
            Assert.Equal("string, one of: plain, filtered-support, reuse_contacts", ModDevelopmentJsonTypes.Describe(typeof(RenamedMode)));
        }
    }
}
