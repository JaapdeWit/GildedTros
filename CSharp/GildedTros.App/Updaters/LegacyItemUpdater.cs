namespace GildedTros.App.Updaters
{
    /// <summary>
    /// Temporary: the remainder of the legacy if-tree for the last category that has not been extracted into its
    /// own updater yet (Backstage passes). Logic and magic numbers are kept as in the original code; this class is
    /// deleted when Backstage passes are extracted. All other categories have their own updater, so their paths
    /// (and the category checks) were removed.
    /// </summary>
    internal sealed class LegacyItemUpdater : IItemUpdater
    {
        public void Update(Item item)
        {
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