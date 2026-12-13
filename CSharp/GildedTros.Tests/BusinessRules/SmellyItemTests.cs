using Xunit;

namespace GildedTros.App.BusinessRules
{
    /// <summary>
    /// Rules for the smelly items ("Duplicate Code", "Long Methods", "Ugly Variable Names").
    /// Spec (GildedTrosRequirements.txt): "Smelly items ... degrade in Quality twice as fast as normal items".
    /// </summary>
    public class SmellyItemTests
    {
        private const string DuplicateCode = "Duplicate Code";
        private const string LongMethods = "Long Methods";
        private const string UglyVariableNames = "Ugly Variable Names";

        /// <summary>
        /// Spec: "Smelly items ... degrade in Quality twice as fast as normal items": a normal item loses 1 per day
        /// before the sell date, so a smelly item loses 2.
        /// </summary>
        [Theory]
        [InlineData(DuplicateCode, 5, 10, 4, 8)]
        [InlineData(LongMethods, 5, 10, 4, 8)]
        [InlineData(UglyVariableNames, 1, 10, 0, 8)] // last day before the sell date
        public void Smelly_QualityDecreasesByTwo_BeforeSellDate(string name, int sellIn, int quality, int expectedSellIn, int expectedQuality)
        {
            // Act
            var item = OneDay.Update(name, sellIn, quality);

            // Assert
            Assert.Equal(expectedSellIn, item.SellIn);
            Assert.Equal(expectedQuality, item.Quality);
        }

        /// <summary>
        /// Derived from the spec: "Smelly items ... degrade in Quality twice as fast as normal items" combined with
        /// "Once the sell by date has passed, Quality degrades twice as fast": a normal item loses 2 per day after
        /// the sell date, so a smelly item loses 4. See docs/OpenQuestions.md #4.
        /// </summary>
        [Theory]
        [InlineData(DuplicateCode, 0, 10, -1, 6)]     // sell date reached today
        [InlineData(LongMethods, -1, 10, -2, 6)]      // already past the sell date
        [InlineData(UglyVariableNames, 0, 10, -1, 6)]
        public void Smelly_QualityDecreasesByFour_AfterSellDate(string name, int sellIn, int quality, int expectedSellIn, int expectedQuality)
        {
            // Act
            var item = OneDay.Update(name, sellIn, quality);

            // Assert
            Assert.Equal(expectedSellIn, item.SellIn);
            Assert.Equal(expectedQuality, item.Quality);
        }

        /// <summary>Spec: "The Quality of an item is never negative", also when degrading twice as fast.</summary>
        [Theory]
        [InlineData(DuplicateCode, 5, 1)]     // -2 stops at 0
        [InlineData(LongMethods, 0, 3)]       // -4 after the sell date stops at 0
        [InlineData(UglyVariableNames, 5, 0)] // already at the minimum
        [InlineData(DuplicateCode, 0, 0)]
        public void Smelly_QualityNeverBecomesNegative(string name, int sellIn, int quality)
        {
            // Act
            var item = OneDay.Update(name, sellIn, quality);

            // Assert
            Assert.Equal(0, item.Quality);
        }

        /// <summary>Spec: "At the end of each day our system lowers both values for every item": SellIn decreases by 1.</summary>
        [Theory]
        [InlineData(DuplicateCode, 5)]
        [InlineData(LongMethods, 0)]
        [InlineData(UglyVariableNames, -1)]
        public void Smelly_SellInDecreasesByOne(string name, int sellIn)
        {
            // Act
            var item = OneDay.Update(name, sellIn, 10);

            // Assert
            Assert.Equal(sellIn - 1, item.SellIn);
        }

        /// <summary>
        /// Not in spec and not in legacy (smelly items are new): Quality above 50 is not clamped and keeps degrading
        /// twice as fast, consistent with standard items through the shared ItemUpdater guard. See docs/OpenQuestions.md #3.
        /// </summary>
        [Theory]
        [InlineData(DuplicateCode, 5, 80, 78)]
        [InlineData(LongMethods, 0, 80, 76)]       // after the sell date: -4
        [InlineData(UglyVariableNames, 5, 51, 49)]
        public void Smelly_QualityAbove50_StillDegrades(string name, int sellIn, int quality, int expectedQuality)
        {
            // Act
            var item = OneDay.Update(name, sellIn, quality);

            // Assert
            Assert.Equal(expectedQuality, item.Quality);
        }

        /// <summary>
        /// Not in spec and not in legacy (smelly items are new): an existing negative Quality is left untouched
        /// (not clamped to 0), consistent with standard items through the shared ItemUpdater guard.
        /// See docs/OpenQuestions.md #3.
        /// </summary>
        [Theory]
        [InlineData(DuplicateCode, 5, -3)]
        [InlineData(LongMethods, 0, -1)]
        public void Smelly_NegativeQuality_IsLeftUntouched(string name, int sellIn, int quality)
        {
            // Act
            var item = OneDay.Update(name, sellIn, quality);

            // Assert
            Assert.Equal(quality, item.Quality);
        }    }
}