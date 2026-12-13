using Xunit;

namespace GildedTros.App.Updaters
{
    /// <summary>
    /// Shared Quality rules of <see cref="ItemUpdater"/>, tested through a small test-only subclass
    /// (via InternalsVisibleTo). Standard-item behavior itself is covered through the public API in BusinessRules.
    /// </summary>
    public class ItemUpdaterTest
    {
        /// <summary>Spec (GildedTrosRequirements.txt): "The Quality of an item is never more than 50".</summary>
        [Theory]
        [InlineData(0, 1)]
        [InlineData(49, 50)] // reaches the maximum
        [InlineData(50, 50)] // already at the maximum: unchanged
        public void IncreaseQuality_AddsOne_UpToMaximumOf50(int quality, int expectedQuality)
        {
            // Arrange
            var item = new Item { Quality = quality };

            // Act
            new TestUpdater().Increase(item);

            // Assert
            Assert.Equal(expectedQuality, item.Quality);
        }

        /// <summary>
        /// Legacy behavior (not in spec), preserved: a Quality above 50 is left untouched, not clamped.
        /// See docs/OpenQuestions.md #3.
        /// </summary>
        [Fact]
        public void IncreaseQuality_AboveMaximum_IsLeftUntouched()
        {
            // Arrange
            var item = new Item { Quality = 51 };

            // Act
            new TestUpdater().Increase(item);

            // Assert
            Assert.Equal(51, item.Quality);
        }

        /// <summary>Spec: "The Quality of an item is never negative".</summary>
        [Theory]
        [InlineData(50, 49)]
        [InlineData(1, 0)] // reaches the minimum
        [InlineData(0, 0)] // already at the minimum: unchanged
        public void DecreaseQuality_SubtractsOne_DownToMinimumOf0(int quality, int expectedQuality)
        {
            // Arrange
            var item = new Item { Quality = quality };

            // Act
            new TestUpdater().Decrease(item);

            // Assert
            Assert.Equal(expectedQuality, item.Quality);
        }

        /// <summary>
        /// Legacy behavior (not in spec), preserved: a negative Quality is left untouched, not clamped.
        /// See docs/OpenQuestions.md #3.
        /// </summary>
        [Fact]
        public void DecreaseQuality_BelowMinimum_IsLeftUntouched()
        {
            // Arrange
            var item = new Item { Quality = -3 };

            // Act
            new TestUpdater().Decrease(item);

            // Assert
            Assert.Equal(-3, item.Quality);
        }

        /// <summary>
        /// Spec: "Once the sell by date has passed, Quality degrades twice as fast".
        /// The sell date has passed when SellIn is 0 or less at the start of the day.
        /// </summary>
        [Theory]
        [InlineData(1, false)] // last day before the sell date
        [InlineData(0, true)]  // sell date reached today
        [InlineData(-1, true)]
        public void SellByDatePassed_WhenSellInIsZeroOrLess(int sellIn, bool expected)
        {
            // Arrange
            var item = new Item { SellIn = sellIn };

            // Act
            var passed = TestUpdater.Passed(item);

            // Assert
            Assert.Equal(expected, passed);
        }

        /// <summary>
        /// Design (extensibility): a category with a different Quality range overrides MaxQuality/MinQuality,
        /// and the shared helpers respect it, so the rule stays with its category.
        /// </summary>
        [Theory]
        [InlineData(50, 51)]   // above the default maximum of 50
        [InlineData(99, 100)]  // reaches the custom maximum
        [InlineData(100, 100)] // already at the custom maximum: unchanged
        public void IncreaseQuality_RespectsOverriddenMaximum(int quality, int expectedQuality)
        {
            // Arrange
            var item = new Item { Quality = quality };

            // Act
            new TestUpdater(maxQuality: 100).Increase(item);

            // Assert
            Assert.Equal(expectedQuality, item.Quality);
        }

        /// <summary>
        /// Spec: "The Quality of an item is never more than 50". An increase by more than 1 is applied as
        /// guarded steps, so it stops at the maximum instead of overshooting.
        /// </summary>
        [Theory]
        [InlineData(10, 12)]
        [InlineData(49, 50)] // second step would exceed the maximum: stops at 50
        public void IncreaseQualityByAmount_StopsAtMaximumOf50(int quality, int expectedQuality)
        {
            // Arrange
            var item = new Item { Quality = quality };

            // Act
            new TestUpdater().Increase(item, 2);

            // Assert
            Assert.Equal(expectedQuality, item.Quality);
        }

        /// <summary>
        /// Spec: "The Quality of an item is never negative". A decrease by more than 1 is applied as
        /// guarded steps, so it stops at the minimum instead of going negative.
        /// </summary>
        [Theory]
        [InlineData(10, 8)]
        [InlineData(1, 0)] // second step would go below the minimum: stops at 0
        public void DecreaseQualityByAmount_StopsAtMinimumOf0(int quality, int expectedQuality)
        {
            // Arrange
            var item = new Item { Quality = quality };

            // Act
            new TestUpdater().Decrease(item, 2);

            // Assert
            Assert.Equal(expectedQuality, item.Quality);
        }

        /// <summary>
        /// Legacy behavior (not in spec), preserved: out-of-range values are never clamped, also not
        /// when changing by more than 1 (51 stays 51 on increase, -3 stays -3 on decrease).
        /// See docs/OpenQuestions.md #3.
        /// </summary>
        [Fact]
        public void QualityByAmount_OutOfRange_IsLeftUntouched()
        {
            // Arrange
            var aboveMaximum = new Item { Quality = 51 };
            var belowMinimum = new Item { Quality = -3 };
            var updater = new TestUpdater();

            // Act
            updater.Increase(aboveMaximum, 2);
            updater.Decrease(belowMinimum, 2);

            // Assert
            Assert.Equal(51, aboveMaximum.Quality);
            Assert.Equal(-3, belowMinimum.Quality);
        }

        /// <summary>Test-only updater exposing the protected helpers, with an optional custom maximum.</summary>
        private sealed class TestUpdater : ItemUpdater
        {
            private readonly int? _maxQuality;

            public TestUpdater(int? maxQuality = null) => _maxQuality = maxQuality;

            protected override int MaxQuality => _maxQuality ?? base.MaxQuality;

            public override void Update(Item item) { }

            public void Increase(Item item) => IncreaseQuality(item);

            public void Increase(Item item, int amount) => IncreaseQuality(item, amount);

            public void Decrease(Item item) => DecreaseQuality(item);

            public void Decrease(Item item, int amount) => DecreaseQuality(item, amount);

            public static bool Passed(Item item) => SellByDatePassed(item);
        }
    }
}
