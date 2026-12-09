namespace Cthangover.Core.Mods.HotReload
{
    using System;

    /// <summary>
    /// Names the discriminator value a polymorphic command input assumes when the request omits the discriminator
    /// field, e.g. <c>tests.results</c> reads outcomes unless <c>view</c> is given. System.Text.Json has no default
    /// derived type; the contract binder inserts this value before validation and the schema publishes it as the
    /// discriminator's <c>default</c>.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, Inherited = false)]
    public sealed class ModDevelopmentDefaultVariantAttribute : Attribute
    {
        /// <summary>Declares the discriminator value used when the request omits it.</summary>
        public ModDevelopmentDefaultVariantAttribute(string discriminator)
        {
            Discriminator = discriminator;
        }

        /// <summary>One of the <c>[JsonDerivedType]</c> discriminators declared on the same base type.</summary>
        public string Discriminator { get; }
    }
}
