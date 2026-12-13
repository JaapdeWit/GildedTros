using System;
using System.Collections.Generic;
using Xunit;

namespace GildedTros.App
{
    /// <summary>
    /// <see cref="GildedTros.UpdateQuality(int, Action{int})"/>: runs several end-of-day updates and reports each day.
    /// Spec: "At the end of each day our system lowers both values for every item"; the multi-day method is one such
    /// update per day, with day 0 as the initial state.
    /// </summary>
    public class UpdateQualityMultiDayTests
    {
        private static Item StandardItem() => new Item { Name = "Elixir of the SOLID", SellIn = 2, Quality = 10 };

        /// <summary>The callback reports day 0 (initial state) and then every simulated day, in order.</summary>
        [Fact]
        public void Callback_IsInvokedForDayZeroThroughN_InOrder()
        {
            // Arrange
            var app = new GildedTros(new List<Item> { StandardItem() });
            var days = new List<int>();

            // Act
            app.UpdateQuality(3, day => days.Add(day));

            // Assert
            Assert.Equal(new[] { 0, 1, 2, 3 }, days);
        }

        /// <summary>
        /// N days equal N end-of-day updates. Spec: standard items lose 1 per day, 2 once the sell by date has passed:
        /// SellIn 2 / Quality 10 → day 1: 1/9, day 2: 0/8, day 3: -1/6.
        /// </summary>
        [Fact]
        public void ThreeDays_EqualThreeSingleDayUpdates()
        {
            // Arrange
            var multiDay = StandardItem();
            var singleDay = StandardItem();
            var singleDayApp = new GildedTros(new List<Item> { singleDay });

            // Act
            new GildedTros(new List<Item> { multiDay }).UpdateQuality(3);
            singleDayApp.UpdateQuality();
            singleDayApp.UpdateQuality();
            singleDayApp.UpdateQuality();

            // Assert
            Assert.Equal(-1, multiDay.SellIn);
            Assert.Equal(6, multiDay.Quality);
            Assert.Equal(singleDay.SellIn, multiDay.SellIn);
            Assert.Equal(singleDay.Quality, multiDay.Quality);
        }

        /// <summary>The callback sees the items as they are at the end of that day; day 0 is the initial state.</summary>
        [Fact]
        public void Callback_SeesTheStateOfThatDay()
        {
            // Arrange
            var item = StandardItem();
            var app = new GildedTros(new List<Item> { item });
            var qualityPerDay = new List<int>();

            // Act
            app.UpdateQuality(3, _ => qualityPerDay.Add(item.Quality));

            // Assert
            Assert.Equal(new[] { 10, 9, 8, 6 }, qualityPerDay);
        }

        /// <summary>Zero days reports only the initial state and does not update anything.</summary>
        [Fact]
        public void ZeroDays_DoesNotUpdate()
        {
            // Arrange
            var item = StandardItem();
            var app = new GildedTros(new List<Item> { item });
            var days = new List<int>();

            // Act
            app.UpdateQuality(0, day => days.Add(day));

            // Assert
            Assert.Equal(new[] { 0 }, days);
            Assert.Equal(2, item.SellIn);
            Assert.Equal(10, item.Quality);
        }

        /// <summary>A negative number of days is a caller error, not "no update".</summary>
        [Fact]
        public void NegativeDays_Throws()
        {
            // Arrange
            var app = new GildedTros(new List<Item> { StandardItem() });

            // Act + Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => app.UpdateQuality(-1));
        }
    }
}