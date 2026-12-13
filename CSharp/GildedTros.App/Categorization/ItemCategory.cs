namespace GildedTros.App.Categorization
{
    /// <summary>Behavioral category of an item; determines how its SellIn and Quality change each day.</summary>
    internal enum ItemCategory
    {
        /// <summary>Quality decreases by 1 per day, by 2 after the sell date.</summary>
        Standard,

        /// <summary>Quality increases the older it gets.</summary>
        GoodWine,

        /// <summary>Never sold and never decreases in Quality.</summary>
        Legendary,

        /// <summary>Quality increases as the conference approaches and drops to 0 afterwards.</summary>
        BackstagePass,

        /// <summary>Degrades in Quality twice as fast as a standard item.</summary>
        Smelly
    }
}
