using Xunit;

namespace GildedTros.App.ConsoleApp
{
    /// <summary>Tests that redirect <see cref="System.Console"/> run in this collection, so never in parallel.</summary>
    [CollectionDefinition(Name)]
    public class ConsoleCollection
    {
        public const string Name = "Console";
    }
}