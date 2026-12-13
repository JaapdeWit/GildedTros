using GildedTros.App.Categorization;

namespace GildedTros.App.Updaters
{
    /// <summary>
    /// Temporary: the remainder of the legacy if-tree for the categories that have not been extracted into their
    /// own updater yet (Legendary, Backstage passes). Logic and magic numbers are kept as in the original code;
    /// each category moves out in its own step, and this class is deleted after the last one.
    /// Standard, smelly and Good Wine items no longer reach this class, so their paths were removed. What remained
    /// for Legendary was a no-op (no Quality change, no SellIn decrement), hence the early return.
    /// </summary>
    internal sealed class LegacyItemUpdater : IItemUpdater
    {
        public void Update(Item item)
        {
            if (item.GetCategory() == ItemCategory.Legendary)
            {
                return;
            }

            // Backstage passes.
            if (item.Quality < 50)
            {
                item.Quality = item.Quality + 1;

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

            item.SellIn = item.SellIn - 1;

            if (item.SellIn < 0)
            {
                item.Quality = item.Quality - item.Quality;
            }
        }
    }
}