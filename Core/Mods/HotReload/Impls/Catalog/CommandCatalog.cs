namespace Cthangover.Core.Mods.HotReload.Impls.Catalog
{
    using System.Collections.Generic;
    using Cthangover.Core.Mods.HotReload.Contracts;

    /// <summary>Projects registrations into catalogue rows for <c>commands</c> and <c>describe</c>; no command logic.</summary>
    internal static class CommandCatalog
    {
        /// <summary>The catalogue row of <paramref name="registration"/>.</summary>
        internal static CommandRow Row(ModDevelopmentCommandRegistration registration) => new()
        {
            Owner = registration.Owner,
            Name = registration.Name,
            Description = registration.Description,
            Availability = Availability(registration.Availability),
        };

        /// <summary>The wire names of the declared availability flags.</summary>
        internal static string[] Availability(ModDevelopmentAvailability availability)
        {
            var names = new List<string>();
            if (availability.HasFlag(ModDevelopmentAvailability.DuringTestRun))
                names.Add("during_test_run");
            if (availability.HasFlag(ModDevelopmentAvailability.DuringTransition))
                names.Add("during_transition");
            return names.ToArray();
        }
    }
}
