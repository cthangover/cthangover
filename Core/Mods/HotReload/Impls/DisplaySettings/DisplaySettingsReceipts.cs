namespace Cthangover.Core.Mods.HotReload.Impls.DisplaySettings
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// Owner of the restore receipts that <c>settings.apply</c> issues and <c>settings.restore</c> redeems. Receipts
    /// belong to this game process and live as long as the kernel; the newest 32 are kept, a redeemed receipt is
    /// removed. The commands are stateless and share <see cref="Shared"/>. Game-thread only.
    /// </summary>
    internal sealed class DisplaySettingsReceipts
    {
        private const int Capacity = 32;

        private readonly List<DisplaySettingsReceipt> receipts = new();

        /// <summary>The kernel-lifetime receipt store.</summary>
        internal static DisplaySettingsReceipts Shared { get; } = new();

        /// <summary>Keeps <paramref name="receipt"/>, evicting the oldest when full.</summary>
        internal void Add(DisplaySettingsReceipt receipt)
        {
            if (receipts.Count == Capacity)
                receipts.RemoveAt(0);
            receipts.Add(receipt);
        }

        /// <summary>The receipt with <paramref name="id"/>, or null when it is unknown, redeemed or evicted.</summary>
        internal DisplaySettingsReceipt Find(Guid id) => receipts.Find(receipt => receipt.Id == id);

        /// <summary>Forgets a redeemed receipt.</summary>
        internal void Remove(DisplaySettingsReceipt receipt) => receipts.Remove(receipt);
    }
}
