using System.Collections.Generic;
using GildedTros.App.Categorization;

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
            for (var i = 0; i < Items.Count; i++)
            {
                if (Items[i].Name != ItemNames.GoodWine 
                    && Items[i].Name != ItemNames.BackstagePassesRefactor
                    && Items[i].Name != ItemNames.BackstagePassesHaxx)
                {
                    if (Items[i].Quality > 0)
                    {
                        if (Items[i].Name != ItemNames.BDawgKeychain)
                        {
                            Items[i].Quality = Items[i].Quality - 1;
                        }
                    }
                }
                else
                {
                    if (Items[i].Quality < 50)
                    {
                        Items[i].Quality = Items[i].Quality + 1;

                        if (Items[i].Name == ItemNames.BackstagePassesRefactor
                        || Items[i].Name == ItemNames.BackstagePassesHaxx)
                        {
                            if (Items[i].SellIn < 11)
                            {
                                if (Items[i].Quality < 50)
                                {
                                    Items[i].Quality = Items[i].Quality + 1;
                                }
                            }

                            if (Items[i].SellIn < 6)
                            {
                                if (Items[i].Quality < 50)
                                {
                                    Items[i].Quality = Items[i].Quality + 1;
                                }
                            }
                        }
                    }
                }

                if (Items[i].Name != ItemNames.BDawgKeychain)
                {
                    Items[i].SellIn = Items[i].SellIn - 1;
                }

                if (Items[i].SellIn < 0)
                {
                    if (Items[i].Name != ItemNames.GoodWine)
                    {
                        if (Items[i].Name != ItemNames.BackstagePassesRefactor
                            && Items[i].Name != ItemNames.BackstagePassesHaxx)
                        {
                            if (Items[i].Quality > 0)
                            {
                                if (Items[i].Name != ItemNames.BDawgKeychain)
                                {
                                    Items[i].Quality = Items[i].Quality - 1;
                                }
                            }
                        }
                        else
                        {
                            Items[i].Quality = Items[i].Quality - Items[i].Quality;
                        }
                    }
                    else
                    {
                        if (Items[i].Quality < 50)
                        {
                            Items[i].Quality = Items[i].Quality + 1;
                        }
                    }
                }
            }
        }
    }
}
