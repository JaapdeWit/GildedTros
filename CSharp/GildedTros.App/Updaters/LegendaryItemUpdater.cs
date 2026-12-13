namespace GildedTros.App.Updaters
{
    /// <summary>
    /// Legendary items. Spec (GildedTrosRequirements.txt): "B-DAWG Keychain, being a legendary item, never has to be
    /// sold or decreases in Quality" and "legendary items always have Quality 80".
    /// It overrides <see cref="MinQuality"/>/<see cref="MaxQuality"/> to 80 to document that invariant, but never calls
    /// the Quality helpers. Legacy behavior (not in spec), preserved: SellIn never changes, also when negative
    /// (see docs/OpenQuestions.md #7), and any input Quality is kept as is, not forced to 80
    /// (see docs/OpenQuestions.md #3).
    /// </summary>
    internal sealed class LegendaryItemUpdater : ItemUpdater
    {
        private const int LegendaryQuality = 80;

        /// <summary>
        /// Documents the spec invariant "legendary items always have Quality 80" on the instance (visible when
        /// inspecting or debugging). <see cref="Update"/> never calls the Quality helpers, so this does not change
        /// behavior: legacy input with another Quality is kept as is (see docs/OpenQuestions.md #3), and the mismatch
        /// with this range makes such invalid input visible.
        /// </summary>
        protected override int MinQuality => LegendaryQuality;

        /// <inheritdoc cref="MinQuality"/>
        protected override int MaxQuality => LegendaryQuality;

        public override void Update(Item item)
        {
            // Intentionally empty: a legendary item never has to be sold and its Quality never alters.
        }
    }
}