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
        private static readonly IItemUpdater BackstagePass = new BackstagePassItemUpdater();
        private static readonly IItemUpdater Smelly = new SmellyItemUpdater();

        public static IItemUpdater For(ItemCategory category) => category switch
        {
            ItemCategory.Standard => Standard,
            ItemCategory.GoodWine => GoodWine,
            ItemCategory.Legendary => Legendary,
            ItemCategory.BackstagePass => BackstagePass,
            ItemCategory.Smelly => Smelly,
            _ => throw new ArgumentOutOfRangeException(nameof(category), category, "Unknown item category.")
        };
    }
}
