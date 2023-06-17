using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChapeauModel
{
    public static class ConvertingExtension
    {
        public static string ToDisplayString(this MenuCategory category)
        {
            switch (category)
            {
                case MenuCategory.SoftDrinks: return "Soft";
                case MenuCategory.SpiritDrinks: return "Spirit";
                case MenuCategory.CoffeeTea: return "Coffee";
                default: return category.ToString();
            }
        }

        public static string ToLongDisplayString(this MenuCategory category)
        {
            switch (category)
            {
                case MenuCategory.Beers: return "Beers on tap";
                case MenuCategory.SoftDrinks: return "Soft drinks";
                case MenuCategory.SpiritDrinks: return "Spirit drinks";
                case MenuCategory.CoffeeTea: return "Coffee/Tea";
                default: return category.ToString();
            }
        }
    }
}
