using System.Collections.Generic;
using GildedTros.App.Legacy;
using Xunit;

namespace GildedTros.App.Characterization
{
    /// <summary>
    /// Safety net for the refactor: the real <see cref="GildedTros"/> must behave exactly like the
    /// frozen legacy algorithm (<see cref="LegacyGildedTros"/>) for every combination of name, SellIn
    /// and Quality below, on every day of a 30-day simulation (day 1 included).
    /// Smelly items are excluded: their behavior changes intentionally in the feature step.
    /// Delete this test together with the legacy oracle once the refactor and the feature are done.
    /// </summary>
    public class LegacyEquivalenceTest
    {
        private const int SimulatedDays = 30;

        private static readonly string[] Names =
        {
            "Ring of Cleansening Code",
            "Good Wine",
            "Elixir of the SOLID",
            "B-DAWG Keychain",
            "Backstage passes for Re:factor",
            "Backstage passes for HAXX",
            null,
            "",
            "good wine",
            "Backstage passes for TAFKAL80ETC",
        };

        private static readonly int[] SellIns = { -1, 0, 1, 5, 6, 10, 11, 15 };

        private static readonly int[] Qualities = { -3, -1, 0, 1, 48, 49, 50, 51, 80 };

        public static TheoryData<string, int, int> Grid()
        {
            var data = new TheoryData<string, int, int>();
            foreach (var name in Names)
                foreach (var sellIn in SellIns)
                    foreach (var quality in Qualities)
                        data.Add(name, sellIn, quality);
            return data;
        }

        [Theory]
        [MemberData(nameof(Grid))]
        public void UpdateQuality_BehavesExactlyLikeLegacy_EveryDayFor30Days(string name, int sellIn, int quality)
        {
            // Arrange
            var actual = new Item { Name = name, SellIn = sellIn, Quality = quality };
            var expected = new Item { Name = name, SellIn = sellIn, Quality = quality };
            var app = new GildedTros(new List<Item> { actual });
            var oracle = new LegacyGildedTros(new List<Item> { expected });

            // Act: the multi-day method reports every day (day 0 = initial state); the oracle advances in lockstep.
            app.UpdateQuality(SimulatedDays, day =>
            {
                if (day > 0)
                {
                    oracle.UpdateQuality();
                }

                // Assert
                var context = $"{name ?? "<null>"}, SellIn {sellIn}, Quality {quality}, day {day}";
                AssertEqual(expected.Name, actual.Name, context, "Name");
                AssertEqual(expected.SellIn, actual.SellIn, context, "SellIn");
                AssertEqual(expected.Quality, actual.Quality, context, "Quality");
            });
        }

        private static void AssertEqual<T>(T expected, T actual, string context, string property)
        {
            if (!EqualityComparer<T>.Default.Equals(expected, actual))
            {
                Assert.Fail($"{context}: expected {property} {expected}, got {actual}");
            }
        }
    }
}
