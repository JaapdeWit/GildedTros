using System;
using System.Collections.Generic;
using GildedTros.App.Categorization;
using GildedTros.App.Updaters;

namespace GildedTros.App
{
    public class GildedTros
    {
        IList<Item> Items;
        public GildedTros(IList<Item> Items)
        {
            this.Items = Items;
        }

        public void UpdateQuality()
        {
            foreach (var item in Items)
            {
                ItemUpdaterFactory.For(item.GetCategory()).Update(item);
            }
        }

        /// <summary>
        /// Runs <paramref name="days"/> end-of-day updates (each one a call to <see cref="UpdateQuality()"/>).
        /// </summary>
        /// <param name="days">Number of days to simulate; <c>0</c> only reports the initial state.</param>
        /// <param name="onDayCompleted">
        /// Optional callback, invoked with day <c>0</c> for the initial state and then with the day number right after
        /// that day's update, so it sees the items as they are at the end of that day. The core stays output-agnostic:
        /// printing, logging or recording is up to the caller.
        /// </param>
        /// <remarks>
        /// A callback instead of a lazy <c>IEnumerable</c> of days: enumerating a lazy sequence would mutate the items
        /// as a hidden side effect (and partial or repeated enumeration would update a different number of days).
        /// </remarks>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="days"/> is negative.</exception>
        public void UpdateQuality(int days, Action<int> onDayCompleted = null)
        {
            if (days < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(days), days, "The number of days cannot be negative.");
            }

            onDayCompleted?.Invoke(0);
            for (var day = 1; day <= days; day++)
            {
                UpdateQuality();
                onDayCompleted?.Invoke(day);
            }
        }
    }
}