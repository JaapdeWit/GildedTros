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
    }
}