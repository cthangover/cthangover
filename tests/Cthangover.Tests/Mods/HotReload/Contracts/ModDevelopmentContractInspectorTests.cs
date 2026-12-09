namespace Cthangover.Tests.Mods.HotReload.Contracts
{
    using System.Linq;
    using System.Text.Json.Nodes;
    using Cthangover.Core.Mods.HotReload;
    using Cthangover.Core.Mods.HotReload.Contracts;
    using Cthangover.Tests.Mods.HotReload.Contracts.Fixtures;

    /// <summary>Registration-time checks reject contracts that could never be honoured at call time.</summary>
    public sealed class ModDevelopmentContractInspectorTests
    {
        private static string[] Inspect(ModDevelopmentCommand command)
            => ModDevelopmentContractInspector.Inspect(command, ModDevelopmentProtocol.CreateOptions()).ToArray();

        [Fact]
        public void ValidCommands_PassInspection()
        {
            Assert.True(Inspect(new ProbeCommand()).Length == 0, "The flat probe contract is valid: " + string.Join(" | ", Inspect(new ProbeCommand())));
            Assert.True(Inspect(new AreaCommand()).Length == 0, "The polymorphic probe contract is valid: " + string.Join(" | ", Inspect(new AreaCommand())));
        }

        [Fact]
        public void MutableField_IsRejectedWithItsName()
        {
            var problem = Inspect(new StatefulCommand()).Single();
            Assert.True(problem.Contains("StatefulCommand: instance field 'calls' (Int32) is mutable", System.StringComparison.Ordinal),
                "A call counter is per-call state in a shared instance, got: " + problem);
        }

        [Fact]
        public void ReadonlyCollectionField_IsRejected()
        {
            var problem = Inspect(new CollectingCommand()).Single();
            Assert.True(problem.Contains("instance field 'seen' holds a collection", System.StringComparison.Ordinal),
                "A readonly list still accumulates across calls, got: " + problem);
        }

        [Fact]
        public void RecursiveInput_IsRejectedWithTheCyclePath()
        {
            var problem = Inspect(new RecursiveCommand()).Single();
            Assert.True(problem.Contains("input type graph is recursive: RecursiveInput -> RecursiveInput.children[]", System.StringComparison.Ordinal),
                "The cycle path must lead from the root through children back to the type, got: " + problem);
        }

        [Fact]
        public void ReservedEnvelopeName_IsRejected()
        {
            var problem = Inspect(new ReservedCommand()).Single();
            Assert.True(problem.Contains("declares the reserved envelope name 'operation_id'", System.StringComparison.Ordinal),
                "operation_id belongs to the envelope and would be stripped before binding, got: " + problem);
        }

        [Fact]
        public void DefaultVariant_IsInsertedOnlyWhenMissing()
        {
            var options = ModDevelopmentProtocol.CreateOptions();
            var missing = new JsonObject { ["path"] = "/root" };
            ModDevelopmentContractInspector.ApplyDefaultVariant(missing, typeof(AreaInput), options);
            Assert.True(missing["area"]?.GetValue<string>() == "node", "An omitted area takes the declared default variant");

            var explicitArea = new JsonObject { ["area"] = "mod" };
            ModDevelopmentContractInspector.ApplyDefaultVariant(explicitArea, typeof(AreaInput), options);
            Assert.True(explicitArea["area"]?.GetValue<string>() == "mod", "An explicit area is never replaced");
        }
    }
}
