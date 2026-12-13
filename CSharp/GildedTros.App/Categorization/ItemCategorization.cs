namespace GildedTros.App.Categorization
{
    /// <summary>Maps an item to its behavioral <see cref="ItemCategory"/>; the only place where item names are interpreted.</summary>
    internal static class ItemCategorization
    {
        /// <summary>
        /// Returns the category of <paramref name="item"/> based on its exact, case-sensitive name.
        /// Any other name (unknown, null, "" or wrong case) is <see cref="ItemCategory.Standard"/>.
        /// Exact matching is a decision to confirm with the PO: see docs/OpenQuestions.md #1.
        /// </summary>
        /// <remarks>
        /// Recommendation: give <see cref="Item"/> an explicit <c>Category</c> property, set where items are created
        /// (the data source), instead of deriving behavior from the display name. Discuss this with the Item class
        /// owner (QA); from a QA perspective:
        /// - Name matching is fragile: a typo, different casing or a new "Backstage passes for X" silently falls
        ///   back to Standard and gets the wrong Quality, a bug that QA has to find.
        /// - An explicit category can be verified per item, and invalid values become visible instead of defaulting silently.
        /// - New item variants become data instead of code changes, which lowers regression risk.
        /// - Behavior becomes deterministic and auditable: the category on the item explains its rules.
        /// Until then, "Item must not change" is a hard requirement, so this mapping is a temporary measure that keeps
        /// the legacy behavior (exact, case-sensitive names; unknown → Standard). It is internal on purpose: it can
        /// later be replaced by <c>item.Category</c> with a mechanical call-site change, without breaking any public API.
        /// </remarks>
        public static ItemCategory GetCategory(this Item item) => item.Name switch
        {
            ItemNames.GoodWine => ItemCategory.GoodWine,
            ItemNames.BDawgKeychain => ItemCategory.Legendary,
            ItemNames.BackstagePassesRefactor or ItemNames.BackstagePassesHaxx => ItemCategory.BackstagePass,
            ItemNames.DuplicateCode or ItemNames.LongMethods or ItemNames.UglyVariableNames => ItemCategory.Smelly,
            _ => ItemCategory.Standard
        };
    }
}
