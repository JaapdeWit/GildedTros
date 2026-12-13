using System.Collections.Generic;
using Xunit;

namespace GildedTros.App.BusinessRules
{
    /// <summary>
    /// Rules for "Backstage passes". Only the exact names "Backstage passes for Re:factor" and
    /// "Backstage passes for HAXX" are backstage passes (decided: exact name matching).
    /// See docs/OpenQuestions.md #1. Thresholds use start-of-day SellIn: see docs/OpenQuestions.md #5.
    /// </summary>
    public class BackstagePassTests
    {
        private const string Refactor = "Backstage passes for Re:factor";
        private const string Haxx = "Backstage passes for HAXX";

        /// <summary>Spec (GildedTrosRequirements.txt): backstage passes increase in Quality as SellIn approaches.</summary>
        [Theory]
        [InlineData(Refactor, 15, 20, 21)]
        [InlineData(Haxx, 11, 20, 21)] // 11 days left: still +1
        public void BackstagePass_QualityIncreasesByOne_MoreThan10DaysLeft(string name, int sellIn, int quality, int expectedQuality)
        {
            // Act
            var item = OneDay.Update(name, sellIn, quality);

            // Assert
            Assert.Equal(sellIn - 1, item.SellIn);
            Assert.Equal(expectedQuality, item.Quality);
        }

        /// <summary>Spec: "Quality increases by 2 when there are 10 days or less".</summary>
        [Theory]
        [InlineData(Refactor, 10, 20, 22)]
        [InlineData(Haxx, 6, 20, 22)]
        public void BackstagePass_QualityIncreasesByTwo_10To6DaysLeft(string name, int sellIn, int quality, int expectedQuality)
        {
            // Act
            var item = OneDay.Update(name, sellIn, quality);

            // Assert
            Assert.Equal(expectedQuality, item.Quality);
        }

        /// <summary>Spec: "[Quality increases] by 3 when there are 5 days or less".</summary>
        [Theory]
        [InlineData(Refactor, 5, 20, 23)]
        [InlineData(Haxx, 1, 20, 23)] // last day before the conference
        public void BackstagePass_QualityIncreasesByThree_5To1DaysLeft(string name, int sellIn, int quality, int expectedQuality)
        {
            // Act
            var item = OneDay.Update(name, sellIn, quality);

            // Assert
            Assert.Equal(expectedQuality, item.Quality);
        }

        /// <summary>
        /// Spec: "Quality drops to 0 after the conference" (SellIn 0 or less at the start of the day).
        /// Legacy behavior (not in spec), preserved: this also happens from a negative Quality or from 80.
                /// See docs/OpenQuestions.md #3.
        /// </summary>
        [Theory]
        [InlineData(Refactor, 0, 20)]
        [InlineData(Haxx, -1, 20)]
        [InlineData(Haxx, 0, 80)]
        [InlineData(Haxx, 0, -3)]
        public void BackstagePass_QualityDropsToZero_AfterConference(string name, int sellIn, int quality)
        {
            // Act
            var item = OneDay.Update(name, sellIn, quality);

            // Assert
            Assert.Equal(sellIn - 1, item.SellIn);
            Assert.Equal(0, item.Quality);
        }

        /// <summary>Spec: "The Quality of an item is never more than 50".</summary>
        [Theory]
        [InlineData(Refactor, 10, 49, 50)] // +2 stops at 50
        [InlineData(Haxx, 5, 48, 50)]      // +3 stops at 50
        [InlineData(Haxx, 1, 50, 50)]
        [InlineData(Refactor, 11, 50, 50)] // +1 at the maximum
        public void BackstagePass_QualityNeverIncreasesAbove50(string name, int sellIn, int quality, int expectedQuality)
        {
            // Act
            var item = OneDay.Update(name, sellIn, quality);

            // Assert
            Assert.Equal(expectedQuality, item.Quality);
        }

        /// <summary>
        /// Legacy behavior (not in spec), preserved: before the conference, Quality above 50 is left untouched.
        /// See docs/OpenQuestions.md #3.
        /// </summary>
        [Theory]
        [InlineData(Haxx, 5, 51)]
        [InlineData(Refactor, 10, 80)]
        public void BackstagePass_QualityAbove50_IsLeftUntouchedBeforeConference(string name, int sellIn, int quality)
        {
            // Act
            var item = OneDay.Update(name, sellIn, quality);

            // Assert
            Assert.Equal(quality, item.Quality);
        }

        /// <summary>
        /// Legacy behavior (not in spec), preserved: a negative Quality still increases normally.
        /// See docs/OpenQuestions.md #3.
        /// </summary>
        [Theory]
        [InlineData(Haxx, 11, -3, -2)] // +1
        [InlineData(Haxx, 10, -3, -1)] // +2
        [InlineData(Haxx, 5, -3, 0)]   // +3
        public void BackstagePass_NegativeQuality_StillIncreases(string name, int sellIn, int quality, int expectedQuality)
        {
            // Act
            var item = OneDay.Update(name, sellIn, quality);

            // Assert
            Assert.Equal(expectedQuality, item.Quality);
        }

        /// <summary>
        /// Spec: "All items have a SellIn value which denotes the number of days we have to sell the item" and
        /// "At the end of each day our system lowers both values for every item": SellIn decreases by 1 in every phase.
        /// </summary>
        [Theory]
        [InlineData(Refactor, 15)] // +1 phase
        [InlineData(Haxx, 10)]     // +2 phase
        [InlineData(Refactor, 5)]  // +3 phase
        [InlineData(Haxx, 0)]      // after the conference
        public void BackstagePass_SellInDecreasesByOne(string name, int sellIn)
        {
            // Act
            var item = OneDay.Update(name, sellIn, 20);

            // Assert
            Assert.Equal(sellIn - 1, item.SellIn);
        }

        /// <summary>
        /// Spec: Quality increases by 1, by 2 at 10 days or less, by 3 at 5 days or less, and drops to 0 after the
        /// conference. Over consecutive days from SellIn 11 / Quality 20: day 1 +1, days 2-6 +2 each, days 7-11 +3 each
        /// (= 46 on the day of the conference), then 0.
        /// </summary>
        [Theory]
        [InlineData(1, 21)]
        [InlineData(6, 31)]
        [InlineData(11, 46)]
        [InlineData(12, 0)]
        public void BackstagePass_QualityOverConsecutiveDays_FollowsTheThresholds(int days, int expectedQuality)
        {
            // Arrange
            var item = new Item { Name = Haxx, SellIn = 11, Quality = 20 };
            var app = new GildedTros(new List<Item> { item });

            // Act
            app.UpdateQuality(days);

            // Assert
            Assert.Equal(11 - days, item.SellIn);
            Assert.Equal(expectedQuality, item.Quality);
        }    }
}
