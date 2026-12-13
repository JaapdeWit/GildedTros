using Xunit;

namespace GildedTros.App.Categorization
{
    /// <summary>
    /// Name → category mapping (<see cref="ItemCategorization.GetCategory"/>).
    /// Names are matched exactly and case-sensitively (decided design, see docs/OpenQuestions.md #1).
    /// Tested directly via InternalsVisibleTo: a deliberate, scoped exception to "test through the public API".
    /// </summary>
    public class ItemCategorizationTest
    {
        /// <summary>Spec (GildedTrosRequirements.txt): "'Good Wine' actually increases in Quality the older it gets".</summary>
        [Fact]
        public void GoodWine_IsCategorizedAsGoodWine()
        {
            Assert.Equal(ItemCategory.GoodWine, CategoryOf("Good Wine"));
        }

        /// <summary>Spec: "'B-DAWG Keychain', being a legendary item, never has to be sold or decreases in Quality".</summary>
        [Fact]
        public void BDawgKeychain_IsCategorizedAsLegendary()
        {
            Assert.Equal(ItemCategory.Legendary, CategoryOf("B-DAWG Keychain"));
        }

        /// <summary>Spec: "'Backstage passes' for very interesting conferences increases in Quality as its SellIn value approaches".</summary>
        [Theory]
        [InlineData("Backstage passes for Re:factor")]
        [InlineData("Backstage passes for HAXX")]
        public void KnownBackstagePasses_AreCategorizedAsBackstagePass(string name)
        {
            Assert.Equal(ItemCategory.BackstagePass, CategoryOf(name));
        }

        /// <summary>
        /// Spec: "Smelly items ('Duplicate Code', 'Long Methods', 'Ugly Variable Names') degrade in Quality twice as fast as normal items".
        /// Mapped already, but they still behave as standard items until the Smelly feature step.
        /// </summary>
        [Theory]
        [InlineData("Duplicate Code")]
        [InlineData("Long Methods")]
        [InlineData("Ugly Variable Names")]
        public void SmellyNames_AreCategorizedAsSmelly(string name)
        {
            Assert.Equal(ItemCategory.Smelly, CategoryOf(name));
        }

        /// <summary>
        /// Legacy behavior, preserved: every other name is a standard item, including near-misses,
        /// wrong case, null and "". See docs/OpenQuestions.md #1.
        /// </summary>
        [Theory]
        [InlineData("Ring of Cleansening Code")]
        [InlineData("Elixir of the SOLID")]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("good wine")]                        // wrong case
        [InlineData("Backstage passes for TAFKAL80ETC")] // not one of the known conferences
        public void OtherNames_AreCategorizedAsStandard(string name)
        {
            Assert.Equal(ItemCategory.Standard, CategoryOf(name));
        }

        private static ItemCategory CategoryOf(string name) => new Item { Name = name }.GetCategory();
    }
}
