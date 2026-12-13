using System.Collections.Generic;
using Xunit;

namespace GildedTros.App
{
    public class GildedTrosTest
    {
        /// <summary>
        /// Spec: "At the end of each day our system lowers both values for every item": one UpdateQuality call updates
        /// every item in the list, each by its own rules, and never changes an item's Name.
        /// </summary>
        [Fact]
        public void UpdateQuality_UpdatesEveryItemByItsOwnRules_AndKeepsNames()
        {
            // Arrange
            var items = new List<Item>
            {
                new Item { Name = "Elixir of the SOLID", SellIn = 5, Quality = 10 },
                new Item { Name = "Good Wine", SellIn = 5, Quality = 10 },
                new Item { Name = "B-DAWG Keychain", SellIn = 5, Quality = 80 },
                new Item { Name = "Backstage passes for HAXX", SellIn = 5, Quality = 10 },
                new Item { Name = "Duplicate Code", SellIn = 5, Quality = 10 }
            };
            var app = new GildedTros(items);

            // Act
            app.UpdateQuality();

            // Assert
            AssertItem(items[0], "Elixir of the SOLID", 4, 9);
            AssertItem(items[1], "Good Wine", 4, 11);
            AssertItem(items[2], "B-DAWG Keychain", 5, 80);
            AssertItem(items[3], "Backstage passes for HAXX", 4, 13);
            AssertItem(items[4], "Duplicate Code", 4, 8);
        }

        private static void AssertItem(Item item, string name, int sellIn, int quality)
        {
            Assert.Equal(name, item.Name);
            Assert.Equal(sellIn, item.SellIn);
            Assert.Equal(quality, item.Quality);
        }
    }
}