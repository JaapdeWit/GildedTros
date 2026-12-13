namespace GildedTros.App.Updaters
{
    /// <summary>
    /// Smelly items ("Duplicate Code", "Long Methods", "Ugly Variable Names").
    /// Spec (GildedTrosRequirements.txt): "Smelly items ... degrade in Quality twice as fast as normal items".
    /// Normal items lose 1 per day, and 2 once the sell by date has passed, so smelly items lose 2, and 4 after the
    /// sell date. The -4 is derived by combining this with "Once the sell by date has passed, Quality degrades twice
    /// as fast". See docs/OpenQuestions.md #4.
    /// </summary>
    internal sealed class SmellyItemUpdater : ItemUpdater
    {
        private const int DailyDegradation = 2;
        private const int DailyDegradationAfterSellDate = 4;

        public override void Update(Item item)
        {
            DecreaseQuality(item, SellByDatePassed(item) ? DailyDegradationAfterSellDate : DailyDegradation);
            item.SellIn--;
        }
    }
}