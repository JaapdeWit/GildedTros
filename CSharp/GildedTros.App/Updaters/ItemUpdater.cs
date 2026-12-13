using System;

namespace GildedTros.App.Updaters
{
    /// <summary>
    /// Base class for the category updaters, holding the Quality rules they share.
    /// <see cref="MinQuality"/> and <see cref="MaxQuality"/> are the defaults for all categories; a future category
    /// with a different range overrides them, so that rule lives with its category instead of in a central rule class.
    /// The legendary item overrides both to 80 to document its invariant ("legendary items always have Quality 80"),
    /// but its Quality never changes, so its updater does not call the Quality helpers.
    /// Design: each strategy expresses its own algorithm in <see cref="Update"/>; this base class only owns the
    /// Quality range and the guarded helpers. Overrides are for limits, not behavior. A parameter/data-driven model
    /// (e.g. a "quality delta per day" table) was rejected because backstage passes and the legendary item do not fit it.
    /// </summary>
    internal abstract class ItemUpdater : IItemUpdater
    {
        /// <summary>Spec (GildedTrosRequirements.txt): "The Quality of an item is never negative".</summary>
        protected virtual int MinQuality => 0;

        /// <summary>Spec: "The Quality of an item is never more than 50".</summary>
        protected virtual int MaxQuality => 50;

        public abstract void Update(Item item);

        /// <summary>
        /// Increases Quality by <paramref name="amount"/>, capped at <see cref="MaxQuality"/> (Math.Min).
        /// The guard (only when Quality is below the maximum) preserves the legacy behavior (not in spec):
        /// no clamping, so a Quality already above the maximum (e.g. 51 or 80) is left untouched.
        /// See docs/OpenQuestions.md #3. The guard also prevents overflow for a Quality near int.MaxValue.
        /// </summary>
        protected void IncreaseQuality(Item item, int amount = 1)
        {
            if (item.Quality < MaxQuality)
            {
                item.Quality = Math.Min(item.Quality + amount, MaxQuality);
            }
        }

        /// <summary>
        /// Decreases Quality by <paramref name="amount"/>, floored at <see cref="MinQuality"/> (Math.Max).
        /// The guard (only when Quality is above the minimum) preserves the legacy behavior (not in spec):
        /// no clamping, so a negative Quality (e.g. -3) is left untouched.
        /// See docs/OpenQuestions.md #3. The guard also prevents overflow for a Quality near int.MinValue.
        /// </summary>
        protected void DecreaseQuality(Item item, int amount = 1)
        {
            if (item.Quality > MinQuality)
            {
                item.Quality = Math.Max(item.Quality - amount, MinQuality);
            }
        }

        /// <summary>
        /// Spec: "Once the sell by date has passed, Quality degrades twice as fast".
        /// Evaluated on the SellIn at the start of the day (before the decrement): passed when SellIn is 0 or less.
        /// Known deviation: for SellIn == int.MinValue the legacy code overflowed instead; see docs/OpenQuestions.md #6.
        /// </summary>
        protected static bool SellByDatePassed(Item item) => item.SellIn <= 0;
    }
}
