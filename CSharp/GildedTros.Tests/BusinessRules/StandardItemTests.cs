using Xunit;

namespace GildedTros.App.BusinessRules
{
    /// <summary>Rules for ordinary items (any name without special behavior).</summary>
    public class StandardItemTests
    {
        private const string StandardItem = "Elixir of the SOLID";

        /// <summary>
        /// Spec (GildedTrosRequirements.txt): "At the end of each day our system lowers both values for every item".
        /// </summary>
        [Theory]
        [InlineData(10, 20, 9, 19)] // well before the sell date
        [InlineData(1, 20, 0, 19)]  // last day before the sell date
        public void Standard_SellInAndQualityDecreaseByOne_BeforeSellDate(int sellIn, int quality, int expectedSellIn, int expectedQuality)
        {
            // Act
            var item = OneDay.Update(StandardItem, sellIn, quality);

            // Assert
            Assert.Equal(expectedSellIn, item.SellIn);
            Assert.Equal(expectedQuality, item.Quality);
        }

        /// <summary>
        /// Spec: "Once the sell by date has passed, Quality degrades twice as fast".
        /// The sell date has passed when SellIn is 0 or less at the start of the day.
        /// </summary>
        [Theory]
        [InlineData(0, 20, -1, 18)]  // sell date reached today
        [InlineData(-1, 20, -2, 18)] // already past the sell date
        public void Standard_QualityDegradesTwiceAsFast_AfterSellDate(int sellIn, int quality, int expectedSellIn, int expectedQuality)
        {
            // Act
            var item = OneDay.Update(StandardItem, sellIn, quality);

            // Assert
            Assert.Equal(expectedSellIn, item.SellIn);
            Assert.Equal(expectedQuality, item.Quality);
        }

        /// <summary>Spec: "The Quality of an item is never negative".</summary>
        [Theory]
        [InlineData(5, 0, 0)] // already 0 before the sell date
        [InlineData(0, 1, 0)] // would drop by 2 after the sell date, stops at 0
        [InlineData(0, 0, 0)] // already 0 after the sell date
        public void Standard_QualityNeverDropsBelowZero(int sellIn, int quality, int expectedQuality)
        {
            // Act
            var item = OneDay.Update(StandardItem, sellIn, quality);

            // Assert
            Assert.Equal(expectedQuality, item.Quality);
        }

        /// <summary>
        /// Legacy behavior (not in spec), preserved: Quality above 50 is not clamped; it keeps degrading normally.
        /// See docs/OpenQuestions.md #3.
        /// </summary>
        [Theory]
        [InlineData(5, 51, 50)]
        [InlineData(5, 80, 79)]
        [InlineData(0, 80, 78)] // after the sell date: twice as fast
        public void Standard_QualityAbove50_StillDegradesNormally(int sellIn, int quality, int expectedQuality)
        {
            // Act
            var item = OneDay.Update(StandardItem, sellIn, quality);

            // Assert
            Assert.Equal(expectedQuality, item.Quality);
        }

        /// <summary>
        /// Legacy behavior (not in spec), preserved: an existing negative Quality is left untouched (not clamped to 0).
                /// See docs/OpenQuestions.md #3.
        /// </summary>
        [Theory]
        [InlineData(5, -3)]
        [InlineData(0, -1)]
        public void Standard_NegativeQuality_IsLeftUntouched(int sellIn, int quality)
        {
            // Act
            var item = OneDay.Update(StandardItem, sellIn, quality);

            // Assert
            Assert.Equal(quality, item.Quality);
        }

        /// <summary>
        /// Accepted deviation (not in spec): at SellIn int.MinValue the sell date is judged passed at the start of the
        /// day, so Quality degrades by 2, and SellIn then wraps to int.MaxValue (unchecked arithmetic). The original code
        /// decremented first and saw int.MaxValue (not passed), so it degraded by only 1 on this single day. Accepted
        /// because it takes about 2.1 billion days to get there. See docs/OpenQuestions.md #6.
        /// </summary>
        [Fact]
        public void Standard_SellInAtIntMinValue_DegradesTwiceAndWrapsToIntMaxValue()
        {
            // Act
            var item = OneDay.Update(StandardItem, int.MinValue, 20);

            // Assert
            Assert.Equal(int.MaxValue, item.SellIn);
            Assert.Equal(18, item.Quality);
        }    }
}
