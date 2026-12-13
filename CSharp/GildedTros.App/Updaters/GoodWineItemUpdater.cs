namespace GildedTros.App.Updaters
{
    /// <summary>
    /// Good Wine. Spec (GildedTrosRequirements.txt): "Good Wine actually increases in Quality the older it gets"
    /// and "The Quality of an item is never more than 50".
    /// </summary>
    internal sealed class GoodWineItemUpdater : ItemUpdater
    {
        public override void Update(Item item)
        {
            // Legacy behavior (not in spec), preserved: +2 per day once the sell by date has passed.
            // See docs/OpenQuestions.md #2.
            IncreaseQuality(item, SellByDatePassed(item) ? 2 : 1);
            item.SellIn--;
        }
    }
}