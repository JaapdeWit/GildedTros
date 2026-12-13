using System;
using System.IO;
using System.Text;
using ApprovalTests;
using ApprovalTests.Reporters;
using GildedTros.App.ConsoleApp;
using GildedTros.ConsoleApp;
using Xunit;

namespace GildedTros.App
{
    [UseReporter(typeof(DiffReporter))]
    [Collection(ConsoleCollection.Name)]
    public class ApprovalTest
    {
        /// <summary>
        /// Acceptance test: 30 days of the Program.cs inventory, including the smelly items, match the approved target output.
        /// Spec: all rules in GildedTrosRequirements.txt, incl. "Smelly items ... degrade in Quality twice as fast as normal items"
        /// (-4 after the sell date, see docs/OpenQuestions.md #4).
        /// </summary>
        [Fact]
        public void ThirtyDays()
        {
            var fakeoutput = new StringBuilder();
            Console.SetOut(new StringWriter(fakeoutput));
            Console.SetIn(new StringReader("a\n"));

            Program.Main(new string[] { });
            var output = fakeoutput.ToString();

            Approvals.Verify(output);
        }
    }
}
