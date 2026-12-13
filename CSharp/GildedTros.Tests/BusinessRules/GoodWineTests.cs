using Xunit;

namespace GildedTros.App.BusinessRules
{
    /// <summary>Rules for "Good Wine".</summary>
    public class GoodWineTests
    {
        private const string GoodWine = "Good Wine";

        /// <summary>Spec (GildedTrosRequirements.txt): "'Good Wine' actually increases in Quality the older it gets".</summary>
        [Theory]
        [InlineData(2, 0, 1, 1)]
        [InlineData(1, 10, 0, 11)] // last day before the sell date
        public void GoodWine_QualityIncreasesByOne_BeforeSellDate(int sellIn, int quality, int expectedSellIn, int expectedQuality)
        {
            // Act
            var item = OneDay.Update(GoodWine, sellIn, quality);

            // Assert
            Assert.Equal(expectedSellIn, item.SellIn);
            Assert.Equal(expectedQuality, item.Quality);
        }

        /// <summary>
        /// Legacy behavior (not in spec), preserved: after the sell date Good Wine increases by 2 per day.
                /// See docs/OpenQuestions.md #2.
        /// </summary>
        [Theory]
        [InlineData(0, 10, -1, 12)]  // sell date reached today
        [InlineData(-1, 10, -2, 12)] // already past the sell date
        public void GoodWine_QualityIncreasesTwiceAsFast_AfterSellDate(int sellIn, int quality, int expectedSellIn, int expectedQuality)
        {
            // Act
            var item = OneDay.Update(GoodWine, sellIn, quality);

            // Assert
            Assert.Equal(expectedSellIn, item.SellIn);
            Assert.Equal(expectedQuality, item.Quality);
        }

        /// <summary>Spec: "The Quality of an item is never more than 50".</summary>
        [Theory]
        [InlineData(5, 50, 50)] // already at the maximum
        [InlineData(0, 49, 50)] // +2 after the sell date stops at 50
        [InlineData(0, 50, 50)]
        public void GoodWine_QualityNeverIncreasesAbove50(int sellIn, int quality, int expectedQuality)
        {
            // Act
            var item = OneDay.Update(GoodWine, sellIn, quality);

            // Assert
            Assert.Equal(expectedQuality, item.Quality);
        }

        /// <summary>
        /// Legacy behavior (not in spec), preserved: Quality above 50 is left untouched (not clamped).
        /// See docs/OpenQuestions.md #3.
        /// </summary>
        [Theory]
        [InlineData(5, 51)]
        [InlineData(0, 80)]
        public void GoodWine_QualityAbove50_IsLeftUntouched(int sellIn, int quality)
        {
            // Act
            var item = OneDay.Update(GoodWine, sellIn, quality);

            // Assert
            Assert.Equal(quality, item.Quality);
        }

        /// <summary>
        /// Legacy behavior (not in spec), preserved: a negative Quality still increases normally.
        /// See docs/OpenQuestions.md #3.
        /// </summary>
        [Theory]
        [InlineData(5, -3, -2)]
        [InlineData(0, -1, 1)] // +2 after the sell date
        public void GoodWine_NegativeQuality_StillIncreases(int sellIn, int quality, int expectedQuality)
        {
            // Act
            var item = OneDay.Update(GoodWine, sellIn, quality);

            // Assert
            Assert.Equal(expectedQuality, item.Quality);
        }
    }
}
