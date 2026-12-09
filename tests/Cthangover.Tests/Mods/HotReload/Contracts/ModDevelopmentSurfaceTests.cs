namespace Cthangover.Tests.Mods.HotReload.Contracts
{
    using System.Linq;
    using System.Reflection;
    using Cthangover.Core.Mods.HotReload;
    using Cthangover.Core.Mods.HotReload.Impls.Catalog;

    /// <summary>
    /// The public surface left after the untyped command path was removed: commands receive bound input, so the
    /// per-call context carries only envelope values, and every contract publishes schemas without a kind marker.
    /// </summary>
    public sealed class ModDevelopmentSurfaceTests
    {
        [Fact]
        public void Context_ExposesOnlyEnvelopeValuesAndTheOutcome()
        {
            var members = typeof(ModDevelopmentContext).GetMembers(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .Where(member => member is PropertyInfo or MethodInfo { IsSpecialName: false })
                .Select(member => member.Name).OrderBy(name => name, System.StringComparer.Ordinal).ToArray();
            Assert.True(members is ["IoTiming", "MarkChanged", "OperationId", "Succeeded", "Tree"],
                "Arguments arrive bound to the typed input, so the raw request and its string readers are no longer public: "
                + string.Join(", ", members));
        }

        [Fact]
        public void Kernel_DeclaresNoUntypedCommandInterface()
        {
            var kernel = typeof(ModDevelopmentCommand).Assembly;
            Assert.True(kernel.GetType("Cthangover.Core.Mods.HotReload.IModDevelopmentCommand") == null
                && kernel.GetType("Cthangover.Core.Mods.HotReload.LegacyModDevelopmentCommandAdapter") == null,
                "Mods register commands only as ModDevelopmentCommand subclasses; the untyped interface and its adapter are gone");
        }

        [Fact]
        public void DescribeContract_HasNoContractKindOrNote()
        {
            var names = typeof(CommandContract).GetProperties().Select(property => property.Name).ToArray();
            Assert.True(!names.Contains("Contract") && !names.Contains("Note") && names.Contains("InputSchema") && names.Contains("OutputSchema"),
                "Every command is typed, so describe publishes both schemas and no longer marks a contract kind: " + string.Join(", ", names));
        }
    }
}
