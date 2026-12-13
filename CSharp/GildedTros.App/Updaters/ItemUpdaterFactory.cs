using System;
using GildedTros.App.Categorization;

namespace GildedTros.App.Updaters
{
    /// <summary>Picks the updater (strategy) for an item category; the only place where categories are switched on.</summary>
    internal static class ItemUpdaterFactory
    {
        private static readonly IItemUpdater Standard = new StandardItemUpdater();
        private static readonly IItemUpdater GoodWine = new GoodWineItemUpdater();
        private static readonly IItemUpdater Legendary = new LegendaryItemUpdater();
        private static readonly IItemUpdater Legacy = new LegacyItemUpdater();

        public static IItemUpdater For(ItemCategory category) => category switch
        {
            ItemCategory.Standard => Standard,
            // Smelly items keep the legacy (standard) behavior until the Smelly feature step.
            ItemCategory.Smelly => Standard,
            ItemCategory.GoodWine => GoodWine,
            ItemCategory.Legendary => Legendary,
            // Not extracted yet: still handled by the remaining legacy if-tree.
            ItemCategory.BackstagePass => Legacy,
            _ => throw new ArgumentOutOfRangeException(nameof(category), category, "Unknown item category.")
        };
    }
}
