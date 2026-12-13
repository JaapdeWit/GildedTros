using System.Collections.Generic;

namespace GildedTros.App.BusinessRules
{
    /// <summary>Runs a single end-of-day update on one item through the public <see cref="GildedTros"/> API.</summary>
    internal static class OneDay
    {
        public static Item Update(string name, int sellIn, int quality)
        {
            var item = new Item { Name = name, SellIn = sellIn, Quality = quality };
            new GildedTros(new List<Item> { item }).UpdateQuality();
            return item;
        }
    }
}
