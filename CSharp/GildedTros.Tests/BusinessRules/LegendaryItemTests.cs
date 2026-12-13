using Xunit;

namespace GildedTros.App.BusinessRules
{
    /// <summary>Rules for the legendary "B-DAWG Keychain".</summary>
    public class LegendaryItemTests
    {
        private const string Keychain = "B-DAWG Keychain";

        /// <summary>
        /// Spec (GildedTrosRequirements.txt): "'B-DAWG Keychain', being a legendary item, never has to be sold or
        /// decreases in Quality" and "legendary items always have Quality 80".
        /// SellIn never changes, also when negative: see docs/OpenQuestions.md #7.
        /// </summary>
        [Theory]
        [InlineData(5, 80)]
        [InlineData(0, 80)]
        [InlineData(-1, 80)]
        public void Keychain_SellInAndQualityNeverChange(int sellIn, int quality)
        {
            // Act
            var item = OneDay.Update(Keychain, sellIn, quality);

            // Assert
            Assert.Equal(sellIn, item.SellIn);
            Assert.Equal(quality, item.Quality);
        }

        /// <summary>
        /// Legacy behavior (not in spec), preserved: the Keychain keeps whatever Quality it has;
        /// nothing forces it to 80. See docs/OpenQuestions.md #3.
        /// </summary>
        [Theory]
        [InlineData(5, -3)]
        [InlineData(5, 0)]
        [InlineData(5, 51)]
        [InlineData(-1, 49)]
        public void Keychain_KeepsAnyQuality_NotForcedTo80(int sellIn, int quality)
        {
            // Act
            var item = OneDay.Update(Keychain, sellIn, quality);

            // Assert
            Assert.Equal(sellIn, item.SellIn);
            Assert.Equal(quality, item.Quality);
        }
    }
}
