namespace Cthangover.Core.Mods.HotReload
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Reflection;
    using System.Reflection.Metadata;
    using System.Reflection.PortableExecutable;
    using System.Text.Json;
    using Cthangover.Core.Mods.Pipeline;
    using Cthangover.Core.Settings;
    using Cthangover.Core.Utils;

    /// <summary>
    /// An opt-in version contract for carrying mod-owned save slots through one scene rebuild.
    /// Mod writers may include transient state while <see cref="IsTransferring"/> is true.
    /// </summary>
    public static class ModLiveSceneTransfer
    {
        /// <summary>Assembly metadata key for the version of a mod's live transfer state.</summary>
        public const string VersionKey = "Cthangover.LiveSceneTransfer";
        private const int MaxBytes = 128 * 1024 * 1024;
        private const string SourceName = "__live_reload";

        /// <summary>True on the scene thread while collecting or applying the transient state slots.</summary>
        public static bool IsTransferring { get; private set; }

        internal static void RequireCompatible(ModReloadPreparation prepared, IReadOnlyList<string> unloading)
        {
            var oldVersions = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var record in ModAssemblyLoader.Records(unloading))
                foreach (var assembly in record.Assemblies)
                    foreach (var metadata in assembly.GetCustomAttributes<AssemblyMetadataAttribute>())
                        if (metadata.Key == VersionKey) AddVersion(oldVersions, record.ModId, metadata.Value);

            var newVersions = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var affected = new HashSet<string>(unloading, StringComparer.OrdinalIgnoreCase);
            if (prepared.Compiled != null)
                foreach (var artifact in prepared.Compiled)
                    if (affected.Contains(artifact.ModId)) ReadVersions(newVersions, artifact.ModId, artifact.ArtifactPath);
            if (prepared.Precompiled != null)
                foreach (var (mod, path) in prepared.Precompiled)
                    if (affected.Contains(mod)) ReadVersions(newVersions, mod, path);

            foreach (var mod in unloading)
            {
                if (!oldVersions.TryGetValue(mod, out var oldVersion)
                    || !newVersions.TryGetValue(mod, out var newVersion) || oldVersion != newVersion)
                    throw new InvalidOperationException($"Live scene transfer version unavailable or incompatible for '{mod}'.");
            }
        }

        private static void ReadVersions(Dictionary<string, string> versions, string mod, string path)
        {
            using var stream = File.OpenRead(path);
            using var image = new PEReader(stream);
            var metadata = image.GetMetadataReader();
            foreach (var handle in metadata.GetAssemblyDefinition().GetCustomAttributes())
            {
                var attribute = metadata.GetCustomAttribute(handle);
                if (attribute.Constructor.Kind != HandleKind.MemberReference) continue;
                var reference = metadata.GetMemberReference((MemberReferenceHandle)attribute.Constructor);
                if (reference.Parent.Kind != HandleKind.TypeReference) continue;
                var type = metadata.GetTypeReference((TypeReferenceHandle)reference.Parent);
                if (!metadata.StringComparer.Equals(type.Name, nameof(AssemblyMetadataAttribute))
                    || !metadata.StringComparer.Equals(type.Namespace, "System.Reflection")) continue;
                var arguments = metadata.GetBlobReader(attribute.Value);
                if (arguments.ReadUInt16() != 1 || arguments.ReadSerializedString() != VersionKey) continue;
                AddVersion(versions, mod, arguments.ReadSerializedString());
            }
        }

        private static void AddVersion(Dictionary<string, string> versions, string mod, string version)
        {
            if (string.IsNullOrWhiteSpace(version) || version.Length > 64 || !versions.TryAdd(mod, version))
                throw new InvalidOperationException($"Invalid or duplicate live scene transfer version for '{mod}'.");
        }

        internal static byte[] Capture()
        {
            IsTransferring = true;
            try
            {
                var data = JsonSerializer.SerializeToUtf8Bytes(
                    SaveService.BuildPackage(SourceName, requireComplete: true), JsonOptionsProvider.WriteCompactOptions);
                if (data.Length > MaxBytes)
                    throw new InvalidOperationException("Live scene transfer exceeds the 128 MiB package limit.");
                return data;
            }
            finally { IsTransferring = false; }
        }

        internal static string[] Restore(byte[] data)
        {
            IsTransferring = true;
            try
            {
                var package = JsonSerializer.Deserialize<SavePackage>(data, JsonOptionsProvider.ReadOptions);
                if (package == null || !SaveService.ApplyPackage(package, SourceName))
                    throw new InvalidOperationException("The live scene package could not be restored.");
                var accepted = SaveService.LastLoadDormancy.Live;
                var owners = new List<string>(package.ModData.Keys);
                owners.Sort(StringComparer.Ordinal);
                var rejected = new List<string>();
                foreach (var owner in owners)
                    if (owner != SavePackage.CoreSlotKey && !accepted.ContainsKey(owner)) rejected.Add(owner);
                if (rejected.Count != 0)
                    throw new InvalidOperationException("Live transfer slots were rejected: " + string.Join(", ", rejected));
                return owners.ToArray();
            }
            finally { IsTransferring = false; }
        }
    }
}
