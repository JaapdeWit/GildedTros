namespace GildedTros.App.Categorization
{
    /// <summary>
    /// Exact, case-sensitive names of items with special behavior.
    /// Any other name (including null and "") is a standard item.
    /// </summary>
    internal static class ItemNames
    {
        /// <summary>Wine that increases in Quality the older it gets.</summary>
        public const string GoodWine = "Good Wine";

        /// <summary>Legendary item: never sold and never decreases in Quality.</summary>
        public const string BDawgKeychain = "B-DAWG Keychain";

        // Only these two exact conference names are recognized as backstage passes.
        // See docs/OpenQuestions.md #1 (exact vs. prefix matching).

        /// <summary>Backstage pass for the Re:factor conference.</summary>
        public const string BackstagePassesRefactor = "Backstage passes for Re:factor";

        /// <summary>Backstage pass for the HAXX conference.</summary>
        public const string BackstagePassesHaxx = "Backstage passes for HAXX";

        /// <summary>Smelly item: degrades in Quality twice as fast as a standard item.</summary>
        public const string DuplicateCode = "Duplicate Code";

        /// <summary>Smelly item: degrades in Quality twice as fast as a standard item.</summary>
        public const string LongMethods = "Long Methods";

        /// <summary>Smelly item: degrades in Quality twice as fast as a standard item.</summary>
        public const string UglyVariableNames = "Ugly Variable Names";
    }
}
