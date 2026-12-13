using GildedTros.ConsoleApp;
using Xunit;

namespace GildedTros.App.ConsoleApp
{
    /// <summary>
    /// The console option <c>--days N</c>: how many days to simulate. Not in the spec; added so the demo can run for
    /// any number of days. Without arguments the app behaves exactly as before (30 days).
    /// </summary>
    public class CommandLineOptionsTest
    {
        /// <summary>No arguments: the original 30 days, so the default run is unchanged.</summary>
        [Fact]
        public void NoArguments_DefaultsTo30Days()
        {
            // Act
            var ok = CommandLineOptions.TryParseDays(new string[0], out var days, out var error);

            // Assert
            Assert.True(ok);
            Assert.Equal(30, days);
            Assert.Null(error);
        }

        /// <summary>A whole number of days >= 0 is accepted, as <c>--days N</c> or <c>--days=N</c>.</summary>
        [Theory]
        [InlineData(new[] { "--days", "5" }, 5)]
        [InlineData(new[] { "--days", "0" }, 0)] // only the initial state (day 0) is printed
        [InlineData(new[] { "--days=10" }, 10)]
        public void ValidDays_AreParsed(string[] args, int expectedDays)
        {
            // Act
            var ok = CommandLineOptions.TryParseDays(args, out var days, out var error);

            // Assert
            Assert.True(ok);
            Assert.Equal(expectedDays, days);
            Assert.Null(error);
        }

        /// <summary>Invalid input is rejected with a reason, so the app can print usage instead of simulating.</summary>
        [Theory]
        [InlineData(new[] { "--days", "-1" }, "cannot be negative")] // the core rejects negative days
        [InlineData(new[] { "--days", "x" }, "not a whole number")]
        [InlineData(new[] { "--days=" }, "not a whole number")]
        [InlineData(new[] { "--days" }, "Missing value")]
        [InlineData(new[] { "--weeks", "2" }, "Unknown argument")]
        public void InvalidArguments_AreRejectedWithAReason(string[] args, string expectedReason)
        {
            // Act
            var ok = CommandLineOptions.TryParseDays(args, out _, out var error);

            // Assert
            Assert.False(ok);
            Assert.Contains(expectedReason, error);
        }
    }
}