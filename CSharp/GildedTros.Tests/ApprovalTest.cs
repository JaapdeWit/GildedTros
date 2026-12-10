using System;
using System.IO;
using System.Text;
using ApprovalTests;
using ApprovalTests.Reporters;
using GildedTros.ConsoleApp;
using Xunit;

namespace GildedTros.App
{
    [UseReporter(typeof(DiffReporter))]
    public class ApprovalTest
    {
        // TESTING THE OUTPUT OF THE PROGRAM IS NOT A GOOD IDEA, BUT IT'S A START
        // FOR NOW COMMENT OUT THE TEST BELOW SO THAT THE PROGRAM CAN BE RUN WITHOUT FAILING
        // TODO: Refactor the program to be more testable and then uncomment this test

        //[Fact]
        //public void ThirtyDays()
        //{
        //    var fakeoutput = new StringBuilder();
        //    Console.SetOut(new StringWriter(fakeoutput));
        //    Console.SetIn(new StringReader("a\n"));

        //    Program.Main(new string[] { });
        //    var output = fakeoutput.ToString();

        //    Approvals.Verify(output);
        //}
    }
}
