namespace GildedTros.App.Updaters
{
    /// <summary>
    /// Standard items. Spec (GildedTrosRequirements.txt): "At the end of each day our system lowers both values
    /// for every item" and "Once the sell by date has passed, Quality degrades twice as fast".
    /// </summary>
    internal sealed class StandardItemUpdater : ItemUpdater
    {
        public override void Update(Item item)
        {
            // Spec: "Once the sell by date has passed, Quality degrades twice as fast".
            DecreaseQuality(item, SellByDatePassed(item) ? 2 : 1);
            item.SellIn--;
        }
    }
}
