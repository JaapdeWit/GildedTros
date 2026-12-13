namespace GildedTros.App.Updaters
{
    /// <summary>
    /// Backstage passes. Spec (GildedTrosRequirements.txt): "Backstage passes" for very interesting conferences
    /// "increases in Quality as its SellIn value approaches; Quality increases by 2 when there are 10 days or less
    /// and by 3 when there are 5 days or less but Quality drops to 0 after the conference".
    /// The thresholds use the SellIn at the start of the day (10 or less: +2, 5 or less: +3, 0 or less: concert
    /// over); see docs/OpenQuestions.md #5. Only the two exact pass names are recognized; see docs/OpenQuestions.md #1.
    /// Equivalent to the legacy sequential guarded +1 steps: the increase stops at 50 (49 → 50, -3 + 3 → 0) and a
    /// Quality above 50 is left untouched (51, 80); see docs/OpenQuestions.md #3. Like legacy, the drop to 0 after
    /// the conference also applies to out-of-range input (80 → 0, -3 → 0).
    /// </summary>
    internal sealed class BackstagePassItemUpdater : ItemUpdater
    {
        /// <summary>Spec: "Quality increases by 2 when there are 10 days or less".</summary>
        private const int DaysLeftForIncreaseByTwo = 10;

        /// <summary>Spec: "and by 3 when there are 5 days or less".</summary>
        private const int DaysLeftForIncreaseByThree = 5;

        /// <summary>
        /// Spec: "Quality drops to 0 after the conference". A literal 0 from the spec rather than MinQuality: it is a
        /// business value of its own, not the lower bound of the Quality range, and stays 0 if that bound ever changes.
        /// </summary>
        private const int QualityAfterConcert = 0;

        public override void Update(Item item)
        {
            if (SellByDatePassed(item))
            {
                item.Quality = QualityAfterConcert;
            }
            else
            {
                IncreaseQuality(item, QualityIncrease(item.SellIn));
            }

            item.SellIn--;
        }

        private static int QualityIncrease(int sellIn)
        {
            if (sellIn <= DaysLeftForIncreaseByThree)
            {
                return 3;
            }

            return sellIn <= DaysLeftForIncreaseByTwo ? 2 : 1;
        }
    }
}