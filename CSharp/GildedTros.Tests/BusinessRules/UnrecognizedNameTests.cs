using Xunit;

namespace GildedTros.App.BusinessRules
{
    /// <summary>
    /// Names that do not exactly match a special item behave like standard items.
    /// Decided design (AGENTS.md): exact, case-sensitive name matching; unknown, null and "" names are standard.
    /// </summary>
    public class UnrecognizedNameTests
    {
        /// <summary>
        /// Legacy behavior, preserved: the special rules only apply to exact names, so near-misses,
        /// wrong case, null and "" degrade like any standard item (-1 before, -2 after the sell date).
                /// See docs/OpenQuestions.md #1.
        /// </summary>
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("good wine")]                        // wrong case
        [InlineData("b-dawg keychain")]                  // wrong case
        [InlineData("Backstage passes for TAFKAL80ETC")] // not one of the known conferences
        public void UnrecognizedName_BehavesLikeStandardItem(string name)
        {
            // Act
            var beforeSellDate = OneDay.Update(name, 5, 20);
            var afterSellDate = OneDay.Update(name, 0, 20);

            // Assert
            Assert.Equal(4, beforeSellDate.SellIn);
            Assert.Equal(19, beforeSellDate.Quality);
            Assert.Equal(-1, afterSellDate.SellIn);
            Assert.Equal(18, afterSellDate.Quality);
        }
    }
}
