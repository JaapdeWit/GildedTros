namespace GildedTros.App.Updaters
{
    /// <summary>Strategy that applies one end-of-day update (SellIn and Quality) to an item of a single category.</summary>
    internal interface IItemUpdater
    {
        void Update(Item item);
    }
}
