using GildedTros.App.Categorization;

namespace GildedTros.App.Updaters
{
    /// <summary>
    /// Temporary: the remainder of the legacy if-tree for the categories that have not been extracted into their
    /// own updater yet (Good Wine, Legendary, Backstage passes). Logic and magic numbers are kept as in the
    /// original code; each category moves out in its own step, and this class is deleted after the last one.
    /// The standard-item paths were removed: standard (and smelly) items no longer reach this class.
    /// </summary>
    internal sealed class LegacyItemUpdater : IItemUpdater
    {
        public void Update(Item item)
        {
            var category = item.GetCategory();

            if (category == ItemCategory.GoodWine
                || category == ItemCategory.BackstagePass)
            {
                if (item.Quality < 50)
                {
                    item.Quality = item.Quality + 1;

                    if (category == ItemCategory.BackstagePass)
                    {
                        if (item.SellIn < 11)
                        {
                            if (item.Quality < 50)
                            {
                                item.Quality = item.Quality + 1;
                            }
                        }

                        if (item.SellIn < 6)
                        {
                            if (item.Quality < 50)
                            {
                                item.Quality = item.Quality + 1;
                            }
                        }
                    }
                }
            }

            if (category != ItemCategory.Legendary)
            {
                item.SellIn = item.SellIn - 1;
            }

            if (item.SellIn < 0)
            {
                if (category == ItemCategory.GoodWine)
                {
                    if (item.Quality < 50)
                    {
                        item.Quality = item.Quality + 1;
                    }
                }
                else if (category == ItemCategory.BackstagePass)
                {
                    item.Quality = item.Quality - item.Quality;
                }
            }
        }
    }
}
