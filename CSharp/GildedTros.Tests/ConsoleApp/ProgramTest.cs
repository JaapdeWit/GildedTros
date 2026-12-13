using System;
using System.IO;
using System.Linq;
using GildedTros.ConsoleApp;
using Xunit;

namespace GildedTros.App.ConsoleApp
{
    /// <summary>End-to-end runs of the console app with <c>--days</c>. Shares the console with ApprovalTest, so not in parallel.</summary>
    [Collection(ConsoleCollection.Name)]
    public class ProgramTest
    {
        /// <summary><c>--days 1</c> prints the initial state (day 0) and the state after one day, nothing more.</summary>
        [Fact]
        public void DaysOne_PrintsDayZeroAndDayOne()
        {
            // Arrange
            var output = new StringWriter();
            Console.SetOut(output);

            // Act
            var exitCode = Program.Main(new[] { "--days", "1" });

            // Assert
            var dayHeaders = output.ToString().Split(Environment.NewLine).Where(line => line.StartsWith("-------- day ")).ToArray();
            Assert.Equal(0, exitCode);
            Assert.Equal(new[] { "-------- day 0 --------", "-------- day 1 --------" }, dayHeaders);
        }

        /// <summary>Invalid arguments: usage on stderr, exit code 1 and no simulation output.</summary>
        [Fact]
        public void InvalidDays_PrintsUsageAndReturnsOne()
        {
            // Arrange
            var output = new StringWriter();
            var errors = new StringWriter();
            Console.SetOut(output);
            Console.SetError(errors);

            // Act
            var exitCode = Program.Main(new[] { "--days", "x" });

            // Assert
            Assert.Equal(1, exitCode);
            Assert.Contains("Usage:", errors.ToString());
            Assert.Equal("", output.ToString());
        }
    }
}